// Game state
let timer;
let tenthOfSecondsElapsed = 0;
let matchesFound = 0;
let moves = 0;
let lastCardClicked = null;
let findingMatch = false;
let isProcessing = false;

// Initialize game when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    initializeGame();
});

function initializeGame() {
    const cards = document.querySelectorAll('.card-item');
    const totalMatches = parseInt(document.getElementById('total-matches').textContent);

    // Add click handlers to all cards
    cards.forEach(card => {
        card.addEventListener('click', function() {
            handleCardClick(this);
        });
    });

    // Start timer
    startTimer();

    // Update initial display
    updateDisplay();
}

function startTimer() {
    timer = setInterval(function() {
        tenthOfSecondsElapsed++;
        const seconds = (tenthOfSecondsElapsed / 10).toFixed(1);
        document.getElementById('timer').textContent = seconds + 's';
    }, 100);
}

function stopTimer() {
    if (timer) {
        clearInterval(timer);
    }
}

async function handleCardClick(card) {
    // Prevent clicking if processing or card already matched
    if (isProcessing || card.classList.contains('matched') || card.classList.contains('revealed')) {
        return;
    }

    // Reveal the card
    card.classList.add('revealed');

    if (!findingMatch) {
        // First card clicked
        lastCardClicked = card;
        findingMatch = true;
    } else {
        // Second card clicked
        isProcessing = true;
        moves++;
        updateDisplay();

        const currentCard = card;
        const lastPairId = lastCardClicked.dataset.pairId;
        const currentPairId = currentCard.dataset.pairId;

        if (lastPairId === currentPairId && lastCardClicked !== currentCard) {
            // Match found!
            await new Promise(resolve => setTimeout(resolve, 500));

            lastCardClicked.classList.add('matched');
            lastCardClicked.classList.remove('revealed');
            currentCard.classList.add('matched');
            currentCard.classList.remove('revealed');

            matchesFound++;
            updateDisplay();

            // Check if game is complete
            const totalMatches = parseInt(document.getElementById('total-matches').textContent);
            if (matchesFound === totalMatches) {
                await completeGame();
            }
        } else {
            // No match
            await new Promise(resolve => setTimeout(resolve, 1000));

            lastCardClicked.classList.remove('revealed');
            currentCard.classList.remove('revealed');
        }

        findingMatch = false;
        lastCardClicked = null;
        isProcessing = false;

        // Update server with game state
        await updateGameState();
    }
}

function updateDisplay() {
    document.getElementById('moves').textContent = moves;
    document.getElementById('matches').textContent = matchesFound;
}

async function updateGameState() {
    const elapsedTime = tenthOfSecondsElapsed / 10;

    try {
        const response = await fetch('/Game/UpdateGameState', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify({
                gameSessionId: gameSessionId,
                matchesFound: matchesFound,
                elapsedTime: elapsedTime,
                moves: moves
            })
        });

        const data = await response.json();
        if (!data.success) {
            console.error('Failed to update game state');
        }
    } catch (error) {
        console.error('Error updating game state:', error);
    }
}

async function completeGame() {
    stopTimer();

    const elapsedTime = (tenthOfSecondsElapsed / 10).toFixed(1);

    try {
        const response = await fetch('/Game/CompleteGame', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: JSON.stringify({
                gameSessionId: gameSessionId
            })
        });

        const data = await response.json();
        if (data.success) {
            // Calculate score (simplified - actual score comes from server)
            const baseScore = 1000;
            const timeBonus = Math.max(0, baseScore - (tenthOfSecondsElapsed));
            const movePenalty = moves * 5;
            const finalScore = Math.max(100, baseScore + timeBonus - movePenalty);

            // Show victory modal
            document.getElementById('final-time').textContent = elapsedTime + 's';
            document.getElementById('final-moves').textContent = moves;
            document.getElementById('final-score').textContent = finalScore;

            const modal = new bootstrap.Modal(document.getElementById('victoryModal'));
            modal.show();
        }
    } catch (error) {
        console.error('Error completing game:', error);
    }
}

function getAntiForgeryToken() {
    const token = document.querySelector('input[name="__RequestVerificationToken"]');
    return token ? token.value : '';
}
