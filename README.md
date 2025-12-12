# Minimal Edit Distance - Turkish Vocabulary App

A Windows Forms application that calculates the **Minimal Edit Distance (MED)** between an input word and every word in a loaded Turkish vocabulary file. The application then displays the *closest matching suggestions* based on edit distance.

This tool is useful for:
- spell-checking,
- similarity detection,
- natural language processing,
- word correction systems,
- and general MED algorithm exploration.

---

## 🚀 Features

- Load any `.txt` vocabulary file (UTF-8 supported)
- Enter a word and find the top closest matches
- Skip identical words (no duplicates in suggestions)
- Fully implemented custom MED algorithm (insertion, deletion, substitution)
- Clean and enlarged modern UI for easier usage
- Displays:
  - distance results,
  - whether the input word exists in the dictionary,
  - total loaded vocabulary size

---

## 📷 Screenshots (optional)

You can add screenshots here if you want:

<img width="1084" height="686" alt="image" src="https://github.com/user-attachments/assets/0ee694d1-917d-4302-b67b-8c246405bfa3" />

(Just upload an image to GitHub after creating the repo.)

---

## 🧠 Minimal Edit Distance Algorithm

The app uses the classical dynamic-programming MED algorithm supporting:
- **Insertion** (cost = 1)
- **Deletion** (cost = 1)
- **Substitution** (cost = 2)

Results include the total distance and operation steps (substitute, insert, delete).

---

## 📁 Vocabulary File Example

Simply create a `.txt` file like:
merhaba
bilgisayar
programlama
örnek
mesafe
kelime

You can load any Turkish or multilingual dataset.

---

## 🛠 Technologies Used

- C# .NET Framework / WinForms
- Dynamic Programming
- UTF-8 file processing

---

## ▶ How to Run

1. Clone the repository:
git clone https://github.com/sinaares/Minimal-Edit-Distance-Turkish-Dictionary.git

2. Open `MED.sln` in Visual Studio  
3. Build and run the project  
4. Load your vocabulary file  
5. Enter a word and check the suggestions  

---

## 📌 Future Improvements (optional)

- Add Damerau-Levenshtein (transpose) support  
- Add highlight differences visually  
- Add faster search with trie or BK-tree  
- Show step-by-step edit operations  

---

## 📄 License

MIT License – free to use and modify.

---

## ✨ Author

Created by **Sina**.
