<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>My Company</title>
    <link rel="stylesheet" href="style.css">
    <link rel="icon" href="images/favicon.png">
</head>
<body>

    <!-- Header / Hero Section -->
    <header class="hero">
        <div class="container hero-content">
            <h1 class="fade-in">Welcome to My Company</h1>
            <p class="fade-in delay-1">We provide amazing products and services to help you succeed.</p>
            <a href="#contact" class="btn fade-in delay-2">Contact Us</a>
        </div>
    </header>

    <!-- Navigation -->
    <nav class="nav">
        <div class="container">
            <a href="#about">About</a>
            <a href="#services">Services</a>
            <a href="#contact">Contact</a>
        </div>
    </nav>

    <!-- About Section -->
    <section id="about" class="fade-in-section">
        <div class="container">
            <h2>About Us</h2>
            <p>We are a forward-thinking company dedicated to delivering the best solutions for our clients. Our team is passionate, creative, and innovative.</p>
            <img src="images/company.jpg" alt="Company Team">
        </div>
    </section>

    <!-- Services / Products Section -->
    <section id="services" class="fade-in-section">
        <div class="container">
            <h2>Our Services</h2>
            <div class="cards">
                <div class="card fade-in-card">
                    <img src="images/product1.jpg" alt="Product 1">
                    <h3>Product One</h3>
                    <p>High-quality product that solves your problems efficiently.</p>
                </div>
                <div class="card fade-in-card delay-1">
                    <img src="images/product2.jpg" alt="Product 2">
                    <h3>Product Two</h3>
                    <p>Innovative service to help your business grow and succeed.</p>
                </div>
                <div class="card fade-in-card delay-2">
                    <img src="images/product3.jpg" alt="Product 3">
                    <h3>Product Three</h3>
                    <p>Reliable and easy-to-use solutions tailored to your needs.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- Contact Section -->
    <section id="contact" class="fade-in-section">
        <div class="container">
            <h2>Contact Us</h2>
            <p>Reach out to us for inquiries or collaborations.</p>
            <a href="https://www.instagram.com/yourusername" target="_blank" class="btn">Follow us on Instagram</a>
        </div>
    </section>

    <!-- Footer -->
    <footer>
        <p>&copy; 2025 My Company. All rights reserved.</p>
    </footer>

    <!-- Smooth Scroll Script -->
    <script>
        document.querySelectorAll('nav a, .btn').forEach(link => {
            link.addEventListener('click', e => {
                e.preventDefault();
                document.querySelector(link.getAttribute('href')).scrollIntoView({ behavior: 'smooth' });
            });
        });

        // Fade-in on scroll
        const faders = document.querySelectorAll('.fade-in-section, .fade-in-card, .fade-in');
        const appearOptions = { threshold: 0.2, rootMargin: "0px 0px -50px 0px" };
        const appearOnScroll = new IntersectionObserver((entries, observer) => {
            entries.forEach(entry => {
                if (!entry.isIntersecting) return;
                entry.target.classList.add('appear');
                observer.unobserve(entry.target);
            });
        }, appearOptions);
        faders.forEach(fader => appearOnScroll.observe(fader));
    </script>

</body>
</html>
/* Reset */
* { margin: 0; padding: 0; box-sizing: border-box; font-family: Arial, sans-serif; }
body { background: #f9f9f9; color: #333; scroll-behavior: smooth; }

/* Container */
.container { width: 90%; max-width: 1100px; margin: auto; padding: 40px 0; }

/* Navigation */
nav.nav { background: #222; }
nav.nav .container { display: flex; justify-content: center; gap: 20px; }
nav.nav a { color: #fff; text-decoration: none; padding: 15px; transition: 0.3s; }
nav.nav a:hover { color: #ff6b6b; }

/* Hero */
.hero {
    background: url('images/hero-bg.jpg') no-repeat center center/cover;
    height: 80vh; display: flex; justify-content: center; align-items: center; text-align: center; color: #fff;
}
.hero-content h1 { font-size: 3rem; margin-bottom: 20px; }
.hero-content p { font-size: 1.2rem; margin-bottom: 30px; }
.btn { background: #ff6b6b; color: #fff; padding: 12px 25px; border-radius: 5px; font-weight: bold; text-decoration: none; transition: 0.3s; }
.btn:hover { background: #ff4c4c; transform: scale(1.05); }

/* Sections */
section { padding: 60px 0; }
section h2 { text-align: center; margin-bottom: 30px; font-size: 2rem; }

/* About */
#about img { width: 100%; margin-top: 20px; border-radius: 10px; transition: transform 0.3s; }
#about img:hover { transform: scale(1.05); }

/* Services */
.cards { display: flex; flex-wrap: wrap; gap: 20px; justify-content: center; margin-top: 20px; }
.card { background: #fff; padding: 20px; width: 300px; border-radius: 10px; box-shadow: 0px 4px 15px rgba(0,0,0,0.1); text-align: center; transition: transform 0.3s, box-shadow 0.3s; opacity: 0; }
.card img { width: 100%; border-radius: 10px; margin-bottom: 15px; transition: transform 0.3s; }
.card:hover { transform: translateY(-10px); box-shadow: 0px 8px 25px rgba(0,0,0,0.2); }
.card img:hover { transform: scale(1.05); }

/* Contact */
#contact { text-align: center; background: #333; color: #fff; padding: 60px 0; }

/* Footer */
footer { text-align: center; padding: 20px; background: #222; color: #fff; }

/* Animations */
.fade-in { opacity: 0; transform: translateY(20px); transition: all 1s ease-out; }
.fade-in.appear { opacity: 1; transform: translateY(0); }
.fade-in.delay-1 { transition-delay: 0.3s; }
.fade-in.delay-2 { transition-delay: 0.6s; }
.fade-in-card { opacity: 0; transform: translateY(20px); transition: all 0.7s ease-out; }
.fade-in-card.delay-1 { transition-delay: 0.3s; }
.fade-in-card.delay-2 { transition-delay: 0.6s; }
.fade-in-section { opacity: 0; transform: translateY(20px); transition: all 0.8s ease-out; }
.fade-in-section.appear { opacity: 1; transform: translateY(0); }

/* Responsive */
@media(max-width: 768px){
    .cards { flex-direction: column; align-items: center; }
    .hero-content h1 { font-size: 2.2rem; }
}
