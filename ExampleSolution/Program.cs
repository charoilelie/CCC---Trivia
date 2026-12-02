
using System.Runtime.CompilerServices;
Random random = new Random();
Console.WriteLine("Welcome to the Trivia Game!");
int score = 0;
List<String> questions = new List<String> {
    "What is the largest planet in our solar system?",
    "In what year did World War II end?",
    "What is the chemical symbol for gold?",
    "Which country is home to the Great Barrier Reef?",
    "Who is considered the first computer programmer?"
};
string[,] options = {
    { "a. Saturn", "b. Jupiter", "c. Neptune" },
    { "a. 1943", "b. 1944", "c. 1945" },
    { "a. Au", "b. Ag", "c. Fe" },
    { "a. Brazil", "b. Australia", "c. Indonesia" },
    { "a. Alan Turing", "b. Ada Lovelace", "c. Charles Babbage" }
};
string[] answers = ["b", "c", "a", "b", "b"];

bool AskQuestion(int randIndex)
{


    Console.WriteLine(questions[randIndex]);
    for (int i = 0; i < options.GetLength(1); i++)
    {
        Console.WriteLine(options[randIndex, i]);
    }
    Console.WriteLine("Choose an option (type stop to stop)");
    String response = (Console.ReadLine() ?? "").Trim().ToLower();
    if (response == "stop")
    {
        return false;
    }

    if (response == answers[randIndex])
    {
        Console.WriteLine("Correct!");
        score++;
    }
    else
    {
        Console.WriteLine("Incorrect!");
    }
    return true;
}
List<int> integers = new List<int>();
for (int i = 0; i < questions.Count; i++)
{
    integers.Add(i);
}
while (integers.Count > 0)
{
    int position = random.Next(0, integers.Count);

    if (AskQuestion(integers[position]))
    {
        integers.RemoveAt(position);
        continue;
    }
    else
    {
        Console.WriteLine("Final Score: " + score);
        Environment.Exit(0);
    }
}
Console.WriteLine("Final Score: " + score);

// Feature 1: Display a question with answers!
// Print a question and three possible answers using Console.WriteLine().
// ex: What is the capital of France?
//     A. London
//     B. Paris
//     C. Rome

// Feature 2: Get the player's answer.
// Use Console.ReadLine() to store their answer in a variable.

// Feature 3: Check the player's answer.
// Use if/else statements to check if the answer is correct.
//Remember, this is how you use an if statement:

/*
 * 
string name = "charlie";
if (name == "charlie")
{
    Console.WriteLine("hello charlie");


}
else {
    Console.WriteLine("you are not charlie");

}

*/

// Print "Correct!" or "Incorrect!" accordingly.

// Feature 4: Add a scoring system.
// Create a score variable starting at 0.
// Add 1 for each correct answer and display the score.

// Feature 5: Add more questions.
// Create at least 5 questions and allow the player to answer them all.
// Display the final score after all questions are answered.

// Feature 6: Allow the player to quit early.
// Let the player type "stop" to end the game and display their final score.

// Feature 7: Randomize the order of questions.
// Use the Random class to select questions in a random order.
// You may need to restructure your code!

// Feature 8: Prevent questions from repeating.
// Make sure each question only appears once per game.
// Hint: Consider using a List<int> to track available questions.
