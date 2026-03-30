# 🏗️ Condens — Wall Condensation Risk Analyzer

A Windows Forms desktop application for analyzing **interstitial condensation** in multi-layer wall constructions, based on the **Glaser method** (ISO 13788 / SR EN ISO 13788).

---

## 📋 Overview

**Condens** helps civil engineers and building physicists verify whether moisture will condense inside a wall assembly under given interior and exterior climate conditions. It computes:

- **Thermal resistance** (R) for each layer and the full wall assembly
- **Vapour diffusion resistance** (Rv) per layer
- **Temperature profile** (θ) across the wall cross-section
- **Saturation vapour pressure** (Ps) at each interface
- **Effective vapour pressure** (P) distribution through the wall
- Visual **P vs Ps graph** — condensation risk is flagged wherever P ≥ Ps

---

## ✨ Features

| Feature | Description |
|---|---|
| 🧱 Layer editor | Add / remove wall layers with thickness (d), thermal conductivity (λ), and vapour resistance factor (μ) |
| 📦 Material presets | Built-in library of 15+ common building materials (BCA, concrete, EPS, mineral wool, etc.) |
| 🌡️ Climate inputs | Interior & exterior temperature (θi, θe) and relative humidity (φi, φe) |
| 📈 OxyPlot graph | Interactive chart overlaying saturation pressure (Ps, red curve) and effective pressure (P, blue line) |
| 🔢 Results panels | Tabulated R, Rv, θ, P, and Ps values at every interface |
| ♻️ Reset / Restart | One-click reset to default example or full application restart |

---

## 🔬 Physics Background

The app implements the **steady-state Glaser method**:

**Temperature at interface i:**
```
θᵢ = θ_interior − (ΣR_1..i + Rsi) / R_total × (θ_interior − θ_exterior)
```

**Saturation vapour pressure** (Magnus formula):
```
Ps(θ) = 610.5 × exp(17.269 × θ / (237.3 + θ))   [θ ≥ 0°C]
Ps(θ) = 610.5 × exp(21.875 × θ / (265.5 + θ))   [θ < 0°C]
```

**Effective vapour pressure at interface i:**
```
Pᵢ = Pᵢ_interior − (ΣRv_1..i / Rv_total) × (P_interior − P_exterior)
```

Surface resistances used: **Rsi = 0.125 m²K/W**, **Rse = 0.042 m²K/W**

Vapour resistance per layer: **Rv = 50 × (d/100) × μ**

---

## 🚀 Getting Started

### Prerequisites

- Windows 10 / 11
- [.NET Framework 4.7.2+](https://dotnet.microsoft.com/download/dotnet-framework)
- Visual Studio 2019+ (for building from source)

### Build from Source

```bash
git clone https://github.com/YOUR_USERNAME/Condens.git
cd Condens
# Open Condens.sln in Visual Studio and press F5
```

### NuGet Dependencies

| Package | Purpose |
|---|---|
| `OxyPlot.WindowsForms` | Interactive P/Ps chart rendering |

Install via NuGet Package Manager or:
```bash
Install-Package OxyPlot.WindowsForms
```

---

## 🖥️ Usage

1. **Select a material** from the dropdown (or enter custom λ and μ values)
2. Enter the **layer thickness** in cm
3. Click **Adaugă** (Add) to append the layer to the wall assembly
4. Set interior/exterior **temperature** (°C) and **relative humidity** (%)
5. Click **Execută** (Run) to compute results
6. Read the tabulated values and inspect the **P vs Ps graph**
   - If the blue line (P) touches or exceeds the red curve (Ps) → ⚠️ condensation risk

### Built-in Example

Click the **demo button** (bottom-left) to load a 3-layer BCA / EPS / BCA wall with standard Romanian winter conditions (θi = 20°C, θe = −12°C).

---

## 📁 Project Structure

```
Condens/
├── Form1.cs          # Main form — UI logic, calculation engine, OxyPlot rendering
├── Form1.Designer.cs # Auto-generated WinForms layout
├── Program.cs        # Application entry point
├── Condens.csproj    # Project file
└── README.md
```

---

## 🧪 Example Output

For a wall: **12 cm BCA | 8 cm EPS | 8 cm BCA** at θi=20°C / θe=−12°C / φi=60% / φe=80%:

| Interface | θ (°C) | P (Pa) | Ps (Pa) |
|---|---|---|---|
| Interior surface | 19.82 | 65.64 | 2311.61 |
| Layer 1/2 | 23.10 | 310.79 | 2824.44 |
| Exterior surface | 28.63 | 561.92 | 5619.20 |

---

## 📐 Material Library

| # | Material | λ (W/mK) | μ |
|---|---|---|---|
| 1 | Cărămidă / BCA | 1.74 | 21.3 |
| 2 | BCA ușor | 0.27 | 4.2 |
| 3 | Beton armat | 0.93 | 7.1 |
| 4 | Beton simplu | 0.87 | 8.5 |
| 5 | Mortar | 0.70 | 5.3 |
| 6 | EPS (polistiren) | 0.042 | 1.1 |
| 7 | Oțel / Metal | 58.0 | ∞ |
| 8 | Lemn (conifere) | 0.17 | 10.4 |
| 9 | Lemn (foioase) | 0.23 | 11.3 |
| 10 | Cărămidă plină | 0.80 | 6.1 |
| 11 | Cărămidă GVP | 0.70 | 5.0 |
| 12 | Tencuială | 0.46 | 4.1 |
| 13 | Vată minerală | 0.30 | 4.3 |
| 14 | Vată de sticlă | 0.044 | 30 |

---

## 📚 References

- **SR EN ISO 13788:2013** — Hygrothermal performance of building components and elements
- **C107-2005** — Romanian normative for thermal performance of buildings
- Magnus formula for saturation vapour pressure

---

## 📄 License

MIT License — see [LICENSE](LICENSE) for details.

---

## 🤝 Contributing

Pull requests are welcome! For major changes, please open an issue first to discuss what you'd like to change.

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/my-feature`)
3. Commit your changes (`git commit -m 'Add some feature'`)
4. Push to the branch (`git push origin feature/my-feature`)
5. Open a Pull Request
