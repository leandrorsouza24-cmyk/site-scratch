/* --- Paleta Scratch com Toque Futurista (Modo Cyber-Light/Dark) --- */
:root {
    --scratch-blue: #4C97FF;
    --scratch-blue-glow: rgba(76, 151, 255, 0.4);
    --scratch-orange: #FFAB19;
    --scratch-orange-glow: rgba(255, 171, 25, 0.4);
    --scratch-purple: #9966FF;
    --scratch-purple-glow: rgba(153, 102, 255, 0.4);
    
    --bg-dark-future: #0b111e;
    --panel-glass: rgba(255, 255, 255, 0.06);
    --panel-border: rgba(255, 255, 255, 0.1);
    --text-neon: #f0f4f8;
    --text-muted: #8a99ad;
}

/* --- Reset Global e Background Estilo Sci-Fi --- */
* {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
    font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
}

body {
    background-color: var(--bg-dark-future);
    /* Grid futurista simulado no fundo */
    background-image: 
        linear-gradient(rgba(255, 255, 255, 0.02) 1px, transparent 1px),
        linear-gradient(90deg, rgba(255, 255, 255, 0.02) 1px, transparent 1px);
    background-size: 40px 40px;
    color: var(--text-neon);
    overflow-x: hidden;
}

/* --- Header em Vidro (Glassmorphism) --- */
header {
    background: rgba(11, 17, 30, 0.75);
    backdrop-filter: blur(12px);
    -webkit-backdrop-filter: blur(12px);
    border-bottom: 1px solid var(--panel-border);
    padding: 1rem 2rem;
    position: sticky;
    top: 0;
    z-index: 1000;
}

.navbar {
    max-width: 1200px;
    margin: 0 auto;
    display: flex;
    justify-content: space-between;
    align-items: center;
}

.logo {
    font-size: 1.8rem;
    font-weight: 900;
    color: #fff;
    text-decoration: none;
    letter-spacing: 1px;
}

.logo span {
    color: var(--scratch-orange);
    text-shadow: 0 0 10px var(--scratch-orange-glow);
    margin-left: 4px;
}

.nav-links {
    display: flex;
    gap: 2rem;
    list-style: none;
}

.nav-links a {
    color: var(--text-neon);
    text-decoration: none;
    font-weight: 600;
    font-size: 0.95rem;
    position: relative;
    transition: color 0.3s;
}

.nav-links a::after {
    content: '';
    position: absolute;
    bottom: -5px;
    left: 0;
    width: 0;
    height: 2px;
    background-color: var(--scratch-blue);
    transition: width 0.3s;
    box-shadow: 0 0 8px var(--scratch-blue);
}

.nav-links a:hover {
    color: var(--scratch-blue);
}

.nav-links a:hover::after {
    width: 100%;
}

.search-bar {
    background: rgba(255, 255, 255, 0.05);
    border: 1px solid var(--panel-border);
    padding: 0.6rem 1.2rem;
    border-radius: 30px;
    color: white;
    width: 220px;
    transition: all 0.4s ease;
}

.search-bar:focus {
    width: 280px;
    outline: none;
    background: rgba(255, 255, 255, 0.1);
    border-color: var(--scratch-blue);
    box-shadow: 0 0 15px var(--scratch-blue-glow);
}

/* --- Hero Showcase --- */
.hero {
    position: relative;
    padding: 7rem 2rem;
    text-align: center;
    background: radial-gradient(circle at center, #16223f 0%, var(--bg-dark-future) 100%);
    border-bottom: 1px solid var(--panel-border);
}

.hero-content {
    max-width: 750px;
    margin: 0 auto;
    position: relative;
    z-index: 2;
}

.hero h1 {
    font-size: 3.5rem;
    font-weight: 800;
    margin-bottom: 1.5rem;
    background: linear-gradient(120deg, #fff 30%, var(--scratch-blue) 100%);
    -webkit-background-clip: text;
    -webkit-text-fill-color: transparent;
}

.hero p {
    font-size: 1.2rem;
    color: var(--text-muted);
    margin-bottom: 2.5rem;
    line-height: 1.6;
}

/* --- Botões Cibernéticos --- */
.cta-buttons {
    display: flex;
    justify-content: center;
    gap: 1.5rem;
}

.btn {
    padding: 0.9rem 2.5rem;
    border-radius: 8px;
    font-size: 1rem;
    font-weight: 700;
    text-decoration: none;
    transition: all 0.3s cubic-bezier(0.2, 0.8, 0.2, 1);
}

.btn-orange {
    background: var(--scratch-orange);
    color: #000;
    box-shadow: 0 4px 20px var(--scratch-orange-glow);
}

.btn-orange:hover {
    transform: translateY(-3px);
    box-shadow: 0 8px 25px var(--scratch-orange);
}

.btn-outline {
    background: transparent;
    color: #fff;
    border: 1px solid var(--panel-border);
    backdrop-filter: blur(5px);
}

.btn-outline:hover {
    border-color: var(--scratch-blue);
    background: var(--scratch-blue-glow);
    transform: translateY(-3px);
}

/* --- Grid de Jogos Reais --- */
main {
    max-width: 1200px;
    margin: 4rem auto;
    padding: 0 2rem;
}

.section-title {
    margin-bottom: 2rem;
    display: flex;
    justify-content: space-between;
    align-items: center;
    border-left: 4px solid var(--scratch-blue);
    padding-left: 1rem;
}

.live-badge {
    font-size: 0.75rem;
    background: rgba(46, 213, 115, 0.15);
    color: #2ed573;
    padding: 2px 8px;
    border-radius: 4px;
    margin-left: 10px;
    vertical-align: middle;
    border: 1px solid #2ed573;
}

.section-title a {