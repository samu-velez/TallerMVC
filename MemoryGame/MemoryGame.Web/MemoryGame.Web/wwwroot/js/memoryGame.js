let difficulty, gridSize, pairsMatched = 0, combo = 0, score = 0, time = 0;
let timer, flippedCards = [], lockBoard = false;

function startGame(level) {
    difficulty = level;
    gridSize = level === 'Easy' ? 4 : level === 'Medium' ? 6 : 8;
    pairsMatched = 0;
    combo = 0;
    score = 0;
    time = 0;
    flippedCards = [];

    document.getElementById('menu').style.display = 'none';
    document.getElementById('gameArea').style.display = 'block';
    document.getElementById('score').textContent = 0;
    document.getElementById('time').textContent = 0;

    fetch(`/MemoryGame/GetBestScore?difficulty=${level}`)
        .then(res => res.json())
        .then(best => document.getElementById('bestScore').textContent = best);

    generateBoard();
    startTimer();
}

function getCardSize() {
    switch (gridSize) {
        case 4: return 100;
        case 6: return 85;
        case 8: return 70;
        default: return 90;
    }
}

function shuffleArray(array) {
    for (let i = array.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [array[i], array[j]] = [array[j], array[i]];
    }
    return array;
}

function generateBoard() {
    const grid = document.getElementById('grid');
    grid.innerHTML = '';
    const totalPairs = (gridSize * gridSize) / 2;

    const availableImages = 18; // número real de imágenes
    const cards = [];

    // Rellenar pares: usamos índices de imagen entre 1 y availableImages
    for (let i = 0; i < totalPairs; i++) {
        // elegimos la imagen aleatoriamente entre las disponibles
        const imageIndex = (i % availableImages) + 1; // cíclico
        cards.push(imageIndex, imageIndex);
    }

    // Mezclar con Fisher-Yates para buena aleatoriedad
    shuffleArray(cards);

    // Depuración: imprimir el array de valores (longitud y primeros 20)
    console.log('DEBUG generateBoard - totalPairs:', totalPairs, 'cards length:', cards.length);
    console.log('DEBUG generateBoard - sample cards:', cards.slice(0, Math.min(20, cards.length)));

    grid.style.gridTemplateColumns = `repeat(${gridSize}, 1fr)`;
    const size = getCardSize();

    cards.forEach((num, index) => {
        const card = document.createElement('div');
        card.className = 'card';
        card.style.width = `${size}px`;
        card.style.height = `${size}px`;
        card.style.position = 'relative';
        card.style.userSelect = 'none';

        // ASIGNAR dataset.value correctamente (el valor con el que se hará el match)
        // Lo hacemos string para ser consistente con dataset API
        card.dataset.value = String(num);
        // También asignamos un id único por carta para depuración
        card.dataset.cardIndex = String(index);

        const frontImg = document.createElement('img');
        frontImg.src = '/images/cards/back.png';
        frontImg.style.width = '100%';
        frontImg.style.height = '100%';
        frontImg.style.objectFit = 'cover';
        frontImg.style.borderRadius = '10px';

        const backImg = document.createElement('img');
        backImg.src = `/images/cards/card${num}.png`;
        backImg.onerror = () => backImg.src = '/images/cards/default.png';
        backImg.style.width = '100%';
        backImg.style.height = '100%';
        backImg.style.objectFit = 'cover';
        backImg.style.borderRadius = '10px';
        backImg.style.display = 'none';

        card.appendChild(frontImg);
        card.appendChild(backImg);

        // onclick
        card.addEventListener('click', () => flipCard(card));

        grid.appendChild(card);
    });
}

// Cronómetro
function startTimer() {
    clearInterval(timer);
    timer = setInterval(() => {
        time++;
        document.getElementById('time').textContent = time;
    }, 1000);
}

// Voltear cartas
function flipCard(card) {
    if (lockBoard) return;
    if (card.classList.contains('flipped')) return; // ya volteada

    // Evita que el usuario haga click muy rápido en más de 2 cartas
    if (flippedCards.length >= 2) return;

    const [frontImg, backImg] = card.children;
    frontImg.style.display = 'none';
    backImg.style.display = 'block';
    card.classList.add('flipped');

    // Depuración
    console.log('DEBUG flipCard - index:', card.dataset.cardIndex, 'value:', card.dataset.value);

    flippedCards.push(card);

    if (flippedCards.length === 2) {
        // small delay para permitir renderizado antes de comprobar
        setTimeout(checkMatch, 150);
    }
}

// Validar coincidencia
function checkMatch() {
    const [first, second] = flippedCards;

    // Protecciones adicionales
    if (!first || !second) {
        flippedCards = [];
        lockBoard = false;
        return;
    }

    // Evitar match con la misma carta (por doble clic)
    if (first === second) {
        console.log('DEBUG checkMatch - misma carta clickeada dos veces');
        // revertimos el flip
        const [fFront, fBack] = first.children;
        fBack.style.display = 'none';
        fFront.style.display = 'block';
        first.classList.remove('flipped');
        flippedCards = [];
        lockBoard = false;
        return;
    }

    const v1 = first.dataset.value;
    const v2 = second.dataset.value;

    console.log('DEBUG checkMatch - comparing', v1, 'vs', v2);

    lockBoard = true;

    // Comparación segura: si alguno es undefined o vacío => NO MATCH
    if (!v1 || !v2) {
        console.warn('DEBUG checkMatch - dataset missing, treating as no match');
        handleNoMatch(first, second);
        return;
    }

    // Convertir a entero para comparar (opcional)
    const val1 = parseInt(v1, 10);
    const val2 = parseInt(v2, 10);

    if (!isNaN(val1) && !isNaN(val2) && val1 === val2) {
        // MATCH
        console.log('DEBUG checkMatch - MATCH!');
        pairsMatched++;
        combo++;
        score += 100 + (combo * 20);
        updateScore();

        // marcar como matched (opcional: añadir clase para estilo/permanencia)
        first.classList.add('matched');
        second.classList.add('matched');

        // limpiar
        flippedCards = [];
        lockBoard = false;

        if (pairsMatched === (gridSize * gridSize) / 2) endGame();
    } else {
        // NO MATCH
        console.log('DEBUG checkMatch - NO MATCH');
        combo = 0;
        handleNoMatch(first, second);
    }
}

function handleNoMatch(first, second) {
    // animación de vuelta
    setTimeout(() => {
        const [front1, back1] = first.children;
        const [front2, back2] = second.children;

        back1.style.display = 'none';
        front1.style.display = 'block';
        back2.style.display = 'none';
        front2.style.display = 'block';

        first.classList.remove('flipped');
        second.classList.remove('flipped');

        flippedCards = [];
        lockBoard = false;
    }, 700);
}

function updateScore() {
    document.getElementById('score').textContent = score;
}

function endGame() {
    clearInterval(timer);

    fetch('/MemoryGame/CalculateScore', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        body: `difficulty=${difficulty}&pairsMatched=${pairsMatched}&combo=${combo}&time=${time}`
    })
        .then(res => res.json())
        .then(result => {
            showResult(result);
            fetch(`/MemoryGame/GetBestScore?difficulty=${difficulty}`)
                .then(res => res.json())
                .then(best => document.getElementById('bestScore').textContent = best);
        });
}

function showResult(result) {
    Swal.fire({
        title: '🎉 ¡Juego completado!',
        html: `
            <p><strong>Dificultad:</strong> ${result.difficulty}</p>
            <p><strong>Puntaje total:</strong> ${result.score}</p>
            <p><strong>Bonus por tiempo:</strong> +${result.bonus}</p>
            <p><strong>Tiempo:</strong> ${result.timeInSeconds}s</p>
        `,
        icon: 'success',
        confirmButtonText: 'Volver al menú',
        confirmButtonColor: '#667eea'
    }).then(() => {
        document.getElementById('menu').style.display = 'block';
        document.getElementById('gameArea').style.display = 'none';
    });
}
