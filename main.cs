
using System;
using System.Threading;
using System.Windows.Forms;
using System.Text;
using System.Text.RegularExpressions;


class Question
{
    public string? name;
    public List<string>? answers;
    public Dictionary<int, bool>? correct;
    public int? limit;
}

class menuStuff
{
    public void reloadMenu(List<string> options, string? title, int selected, Dictionary<int, bool>? highlighted)
    {
        Console.Clear();
        int i = 0;
        if (title != null)
        {
            Console.WriteLine(title);
        }
        if (highlighted != null)
        {
            foreach (string opt in options)
            {
                highlighted.TryGetValue(i, out bool isHighlighted);
                if (isHighlighted)
                {
                    Console.BackgroundColor = ConsoleColor.Blue;
                    Console.Write($"\t{i + 1} : {opt}");
                    Console.BackgroundColor = ConsoleColor.Black;
                }
                else
                {
                    Console.Write($"\t{i + 1} : {opt}");
                }

                string end = i == selected ? "-> \n" : "\n";
                Console.Write(end);
                i++;
            }

        }
        else
        {
            foreach (string opt in options)
            {
                Console.Write($"\t{i + 1} : {opt}");
                string end = i == selected ? "-> \n" : "\n";
                Console.Write(end);
                i++;
            }
        }
    }

    public int loadMenu(List<string> opt, string? title, int? preselected, Dictionary<int, bool>? highlighted)
    {
        if (opt.Count == 0) { throw new Exception("This shit is fucking empty"); }
        int selected = 0;
        int increment = 0;
        if (preselected != null)
        {
            selected = preselected.Value;
        }
        // create incremental array scan


       

        while (true)
        {
            reloadMenu(opt, title, selected, highlighted);
            ConsoleKeyInfo info = Console.ReadKey();

            if (info.Key == ConsoleKey.Enter) // this is what user has selected
            {
                return selected;
            }
            else if (info.Key == ConsoleKey.DownArrow)
            {
                selected++;
                if (selected == opt.Count) { selected = 0; } // simple fucking clamp
            }
            else if (info.Key == ConsoleKey.UpArrow)
            {
                selected--;
                if (selected == -1) { selected = opt.Count - 1; } // simple fucking clamp
            }
            else if (info.Key == ConsoleKey.S)
            {
                selected = opt.Count - 1;
            }
            else if (info.Key == ConsoleKey.W)
            {
                selected = 0;
            }


        }
    }
}

class Program
{
    static List<Question> questions = new();
    static menuStuff menu = new();
    static List<string> mainMenu = new(new string[9] {
        "Create New Question",
        "Export Blooket CSV",
        "Reset Questions",
        "Edit questions",
        "Tutorial because you're dumb",
        "Test",
        "Import",
        "ChatGPTSaveMe.exe",
        "Stop program",
    });
    static List<string> testOptions = new(new string[3] {
        "Simple test",
        "Advanced test (like a real test)",
        "Back",
    });
    static StringBuilder sb = new();
    static void tryQuestions()
    {
         while (true)
        {
            int optselect = menu.loadMenu(testOptions, "Test options", null, null);
            switch (optselect)
            {
                case 0:
                    {
                        List<int> queue = new(); // random question everytime
                        Random rand = new();
                        for (int i = 0; i < questions.Count; i++)
                        {
                            queue.Add(i);
                        }

                        int getRandomI()
                        {
                            int k = rand.Next(0, queue.Count);
                            int i = queue[k];
                            queue.RemoveAt(k);
                            return i;
                        }

                        int correct = 0;
                        int wrong = 0;
                        for (int i = 0; i < questions.Count; i++)
                        {
                            Question question = questions[getRandomI()];
                            if (question == null || question.answers == null)
                            {
                                continue;
                            }

                            int selected = menu.loadMenu(question.answers, question.name, null, null);
                            if (question.correct.ContainsKey(selected))
                            {
                                Console.WriteLine("You were correct!");
                                correct++;
                            }
                            else
                            {
                                Console.WriteLine("Wrong");
                                wrong++;
                            }
                            Array correctArray = question.correct.ToArray();
                            for (int sbi = 0; i < correctArray.Length; i++)
                            {
                                var value = (correctArray.GetValue(sbi));
                                if (value != null)
                                {
                                    KeyValuePair<int, bool> s = (KeyValuePair<int, bool>)(value);
                                    Console.Write(question.answers[s.Key] + " ");
                                }
                            }
                            Console.WriteLine();
                            Console.ReadKey();
                        }

                        Console.WriteLine($"In total you got {correct} correct and {wrong} wrong, good job.");
                        Console.ReadKey();
                        break;
                    }
                case 1:
                    {
                        List<int> queue = new(); // random question everytime
                        Random rand = new();
                        List<int> queue2 = new();
                        for (int i = 0; i < questions.Count; i++)
                        {
                            queue.Add(i);
                        }

                        int getRandomI()
                        {
                            int k = rand.Next(0, queue.Count - 1);
                            int ia = queue[k];
                            queue.RemoveAt(k);
                            return ia;
                        }

                        for (int i = 0; i < questions.Count; i++)
                        {
                            queue2.Add(getRandomI());
                        }

                        List<int> answersCorrect = new List<int>();
                        Dictionary<int, Dictionary<int, bool>> selectedQAnswers = new();

                        int checkIfRight(Dictionary<int, bool> correct, Dictionary<int, bool> selected, int nOfA)
                        {
                            int nC = 0;
                            for (int i = 0; i < nOfA; i++)
                            {
                                if (correct.ContainsKey(i))
                                {
                                    nC++;
                                }
                            }
                            return nC;
                        }

                        for (int i = 0; i < questions.Count; i++)
                        {
                            Question question = questions[queue2[i]];

                            if (question == null || question.answers == null || question.name == null || question.correct == null || question.limit == null)
                            { continue; }

                            Dictionary<int, bool>? selectedAnswers;
                            if (selectedQAnswers.Count > i)
                            {
                                selectedAnswers = selectedQAnswers[i];
                            }
                            else
                            {
                                selectedAnswers = new Dictionary<int, bool>();
                                selectedQAnswers[i] = selectedAnswers;
                            }

                            int nOfA = question.answers.Count;
                            question.answers.Add("Back");
                            if (i == questions.Count - 1)
                            {
                                question.answers.Add("Done");
                            } else
                            {
                                question.answers.Add("Continue");
                            }
                                int optselect2 = 0;
                            while (true)
                            {
                                optselect2 = menu.loadMenu(question.answers, $"Question {i + 1} : {question.name}", optselect2, selectedAnswers);
                                if (optselect2 < nOfA)
                                {
                                    if (selectedAnswers.ContainsKey(optselect2))
                                    {
                                        selectedAnswers.Remove(optselect2);
                                    }
                                    else
                                    {
                                        selectedAnswers[optselect2] = true;
                                    }
                                    if (answersCorrect.Count > i)
                                    {
                                        answersCorrect[i] = checkIfRight(question.correct, selectedAnswers, nOfA);
                                    }
                                    else
                                    {
                                        answersCorrect.Add(checkIfRight(question.correct, selectedAnswers, nOfA));
                                    }
                                }
                                else if (optselect2 == nOfA && (i - 1 > -1))
                                {
                                    i-=2;
                                    break;
                                }
                                else if (optselect2 == nOfA + 1)
                                {
                                    if (i + 1 == questions.Count - 1)
                                    {
                                        // i--;
                                    }
                                    break;
                                }
                            }

                            question.answers.RemoveAt(question.answers.Count - 1);
                            question.answers.RemoveAt(question.answers.Count - 1);

                        }

                        int correct = 0;
                        int total = 0;
                        for (int i = 0; i < answersCorrect.Count; i++)
                        {
                            correct += answersCorrect[i];
                            total += questions[i].correct.Count;
                        }

                        Console.WriteLine($"\nIn total you got {correct} correct {total - correct} wrong at a total of {total} questions");
                        Console.ReadKey();
                        break;
                    }
            }
            if (optselect == 2) { break; }
        }
    }
    static string makeMagicCharacterBugfixfuckery(string n)
    {
        if (n.Contains(','))
        {
            return $"\"{n}\"";
        }
        return n;
    }
    static void parseAIquestions()
    {
        Console.WriteLine("Ay tell your ai language modal this \n");
        Console.WriteLine(@"|Your next response will be like this -> Make questions in the following format |[""Question""] : {""Answer1""}, {""Answer2""}, {""Answer3""}, {""Answer4""} : {CorrectAnswerIndexes}|
Seperate the answers with curly brackets and commas You MUST ADD curly brackets around the answers otherwise the parser will not parse them
CorrectAnswerIndexes would not be seperated via spaces or commas, instead because we use single digits you can simply put [123] for Answer 1 2 3 for being correct.
Depending on if the questions are true or false or if they only require two answers you still have to fill them in as a empty 
(for example : """") include the magic character \ for \"" as this will be parsed incorrectly if it isn't. 
Seperate each by nextlines. if I wish to include parameters such as a time limit, please at the end of the line put ""-[Integer for a limit]"" 
(For example a question true or false -> [""Is the sky blue?""] : {""Yes""}, {""No""}, {""""}, {""""} -[20] 
although this isn't needed [maybe as a special challenge question]) 
At the end of the questions add ""DONE"" to indicate to the parser that it is EOF
{} around each answer like {Answer1}, {Answer2}, {Answer3}, {Answer4} (subscripts are not allowed)|");
        Console.WriteLine("\n\nCopy this text starting | to | and paste it into the language model, from then you want to ask it to create how many questions and your preferences" +
            "\nAlso the fucking clacker will sometimes output the questions without the {} around the answers, tell it to it and make sure it does" +
            "\nFrom then on it will text out code which then you will copy and paste into here\nPress enter and it will complete\n\n");

        int questionsAdded = 0;
        int incorrectSyntax = 0;
        while (true)
        {
            string? input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
            {
                if (input == "DONE")
                {
                    break;
                }
                string questionName = "";
                int sw = 0;
                bool inQuestion = false;
                string answer = "";
                string? limitS = null;
                bool isLineSyntaxError = false;

                List<string> answers = new List<string>();
                Dictionary<int, bool> correct = new();

                void addToRespectiveParameter(int i)
                {
                    if (sw == 0)
                    {
                        questionName += input[i];
                        Console.WriteLine("0: " + questionName);
                    }
                    else if (sw == 1)
                    {

                        answer += input[i];
                        Console.WriteLine("1: " + answer);
                    }
                    else if (sw == 2)
                    {
                        Console.WriteLine(i);
                        switch (input[i])
                        {
                            case '1':
                                correct[0] = true;
                                Console.WriteLine("2: 0");
                                break;
                            case '2':
                                correct[1] = true;
                                Console.WriteLine("2: 1");
                                break;
                            case '3':
                                correct[2] = true;
                                Console.WriteLine("2: 2");
                                break;
                            case '4':
                                correct[3] = true;
                                Console.WriteLine("2: 3");
                                break;
                        }
                    }
                    else if (sw == 3)
                    {
                        if (limitS == null)
                        {
                            limitS = "";
                        }
                        limitS += input[i];
                        Console.WriteLine("3: " + limitS);
                    }
                }
                Console.BackgroundColor = ConsoleColor.Blue;
                for (int i = 0; i < input.Length; i++)
                {
                    char c = input[i];
                    if (c == '\\' && i != input.Length - 1)
                    {
                        i++;
                        addToRespectiveParameter(i);
                    }
                    else if (c == '"') { } // fuck you
                    else if (c == '}' || c == ']')
                    {
                        Console.WriteLine("OUT");
                        inQuestion = false;
                    }
                    else if (c == '{' || c == '[')
                    {
                        Console.WriteLine("IN");
                        inQuestion = true;
                    }
                    else if (c == ':' && inQuestion == false)
                    {

                        sw++;
                        Console.WriteLine("Switching gears " + sw);
                        if (sw == 1)
                        {
                            Console.WriteLine(questionName);
                        } else if (sw == 2 && answer.Length > 0)
                        {
                            Console.WriteLine("ANSWERADD ->" + answer);
                            answers.Add(answer);
                            answer = "";
                        }
                    }
                    else if (c == ',' && inQuestion == false)
                    {
                        if (answer != string.Empty)
                        {
                            Console.WriteLine("ANSWERADD ->" + answer);
                            answers.Add(answer);
                            answer = "";
                        }
                    }
                    else if (c == '-' && inQuestion == false)
                    {
                        sw=3;
                    }
                    else if (i == input.Length - 1 && (sw < 2))
                    {
                        isLineSyntaxError = true;
                        break;
                    }
                    else if (inQuestion == true)
                    {
                        addToRespectiveParameter(i);
                    }
                    else
                    {
                        Console.WriteLine("unrec char : " + c);
                    }
                }
                if (isLineSyntaxError)
                {
                    incorrectSyntax++;
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine("Incorrect Syntax");
                    Console.ResetColor();
                    continue;
                }

                Console.ResetColor();


                Question question = new();
                question.answers = answers;
                question.correct = correct;
                question.name = questionName;
                question.limit = 20;
                if (limitS != null)
                {
                    try
                    {
                        question.limit = int.Parse(limitS);
                    }
                    catch (Exception ex)
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error on limit : {ex} -> limit = {limitS}\nCheck for switching gear");
                    }
                }
                ;
                questions.Add(question);
                questionsAdded++;
            }
        }
        Console.WriteLine($"\n\nTotal of {questionsAdded} questions added and {incorrectSyntax} lines of incorrect syntax");
        Console.ReadKey();

    }
    static void createNewQuestion()
    {
        Console.Clear();
        Console.WriteLine("Whats the question dud");

        string? questionName = Console.ReadLine();
        while (string.IsNullOrEmpty(questionName) || string.IsNullOrWhiteSpace(questionName))
        {
            Console.Clear();
            Console.WriteLine("I'll fucking repeat Whats the question dud");
            questionName = Console.ReadLine();
            if (questionName == "no")
            {
                return;
            }
        }

        List<string> answers = new();
        int i;

        void reloadQuestionAnsThing()
        {
            Console.Clear();
            Console.WriteLine(questionName);
            if (i == 0)
            {
                Console.WriteLine("\tAnswers will pop up from here!");
            }
            else
            {
                int l = 0;
                foreach (string pAns_ in answers)
                {
                    l++;
                    Console.Write($"\t{l} : {pAns_}\t");
                }
            }
        }

        void edit()
        {
            Console.Write("Editing time!!!\nWhich answer to you want to edit (type number)");
            string? indexstr = Console.ReadLine();
            try
            {
                if (indexstr != null)
                    if (indexstr != null)
                    {
                        int index = int.Parse(indexstr);
                        string oldAns = answers[index - 1];
                        Console.WriteLine("What would you like to replace this with?");
                        Console.Write($"Old [{oldAns}] : New ");
                        string? newAns = Console.ReadLine();

                        if (string.IsNullOrEmpty(newAns))
                        {
                            i--;
                            answers.RemoveAt(index - 1);
                        }
                        else
                        {
                            answers[index - 1] = newAns;
                            Console.WriteLine("Edited!");
                        }
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in console! {ex}, either your fuckass didnt type a number or you typed in an index that doesn't exist or the program broke");
                Console.ReadKey();
            }
        }

        for (i = 0; i < 4; i++)
        {

            reloadQuestionAnsThing();

            Console.WriteLine($"\n\nAnswer {i + 1}? what is gonna be? if you need to rewind and edit an answer, type !E, for the question name, !Q");
            string? answer = Console.ReadLine();
            if (string.IsNullOrEmpty(answer) == true)
            {
                if (i < 2)
                {
                    Console.WriteLine("What the fuck? do you not want to create an question? fuck you!!!");
                    Console.ReadKey();
                    i--;
                    continue;
                }
                else
                {
                    break;
                }
            }

            if (answer == "!E") // edit answer with menu>??
            {
                if (answers.Count > 0)
                {
                    edit();
                }
                else
                {
                    Console.WriteLine("bro there are no answers to reset");
                    Console.ReadKey();
                }
                i--;
                continue;
            }
            else if (answer == "!Q")
            {
                Console.WriteLine("Can you type in new question name thing?");
                questionName = Console.ReadLine();
                i--;
                continue;
            }
            else
            {
                answers.Add(answer);
            }
        }

        bool _asjdklasdskljad = false;

        while (true)
        {
            reloadQuestionAnsThing();
            Console.WriteLine("\n\nSo is this it? No edits or anything?");
            if (_asjdklasdskljad == false)
            {
                Console.BackgroundColor = ConsoleColor.Blue;
                Console.Write("[I'm good]");
                Console.BackgroundColor = ConsoleColor.Black;
                Console.WriteLine(" : No I see something I gotta edit");
            }
            else
            {
                Console.Write("I'm good : ");
                Console.BackgroundColor = ConsoleColor.Blue;
                Console.WriteLine("[No I see something I gotta edit]");
                Console.BackgroundColor = ConsoleColor.Black;
            }

            ConsoleKeyInfo key = Console.ReadKey();
            if (key.Key == ConsoleKey.Enter)
            {
                if (_asjdklasdskljad == true)
                {
                    Console.WriteLine("Type Q for question name, E for editing answers");
                    ConsoleKeyInfo info = Console.ReadKey();
                    if (info.Key == ConsoleKey.Q)
                    {
                        Console.WriteLine("\nCan you type in new question name thing?");
                        questionName = Console.ReadLine();
                        continue;
                    }
                    else
                    {
                        Console.Write('\n');
                        edit();
                    }
                }
                else
                {
                    break;
                }
            }
            else if (key.Key == ConsoleKey.RightArrow)
            {
                _asjdklasdskljad = true;
            }
            else if (key.Key == ConsoleKey.LeftArrow)
            {
                _asjdklasdskljad = false;
            }
        }

        int limit = 20;
        while (true)
        {
            Console.Write("\nBtw this isn't required but you can add like a time limit (if u want) : ");
            string? limitS = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(limitS))
            {
                try
                {
                    int _limit = int.Parse(limitS);
                    _limit = Math.Clamp(_limit, 5, 100);

                    Console.WriteLine("Is this what you want? (Y/N) : ");
                    if (Console.ReadKey().Key == ConsoleKey.Y)
                    {
                        break;
                    }
                }
                catch
                {
                    Console.WriteLine("Default is 20 seconds");
                }
            }
            else { break; }
        }

        answers.Add("Done");

        Dictionary<int, bool> correct = new();

        int doneInd = answers.Count - 1;
        int selected = 0;

        while (true)
        {
            int l = menu.loadMenu(answers, $"{questionName}\nNow it's time to pick out the correct answer(s)\n", selected, correct);

            if (l == doneInd)
            {
                if (correct.Count > 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("What the fuck is wrong with you there are no correct answers you're not done");
                    Console.ReadKey();
                }
            }
            else
            {
                selected = l;
                correct.TryGetValue(l, out bool doesItExist);
                if (doesItExist) { correct.Remove(l); continue; }
                correct.Add(l, true);
            }
        }
        Console.WriteLine("We're done fucker!");
        answers.RemoveAt(answers.Count - 1);

        Question newQuestionAlert = new();

        newQuestionAlert.name = questionName;
        newQuestionAlert.answers = answers;
        newQuestionAlert.correct = correct;
        newQuestionAlert.limit = limit;
        questions.Add(newQuestionAlert);

        Console.ReadKey();
    }
    static void export()
    {

        sb.Clear();
        sb.Append(",,,,,,,,,,,\r\nQuestion #,Question Text,Answer 1,Answer 2,\"Answer 3 (Optional)\",\"Answer 4 (Optional)\",\"Time Limit (sec) (Max: 300 Seconds)\",\"Correct Answer(s) (Only Include Answer #)\",,,,\n");
        int index = 0;

        foreach (Question q in questions)
        {
            index++;
            if (q.name == null || q.answers == null || q.correct == null)
            {
                // I hate these fucking warnings
                continue;
            }
            sb.Append($"{index},{makeMagicCharacterBugfixfuckery(q.name)}");
            for (int i = 0; i < 4; i++)
            {
                {
                    try { sb.Append($",{makeMagicCharacterBugfixfuckery(q.answers[i])}"); } catch { }
                    ;
                }

            }
            sb.Append("," + q.limit + ",\"");
            foreach (var pairs in q.correct)
            {
                sb.Append((pairs.Key + 1) + ",");
            }
            sb.Remove(sb.Length - 1, 1);
            sb.Append("\",,,,\n");
        }
        Console.WriteLine(sb.ToString());
    }
    static void editQuestions()
    {
        while (true)
        {
            Console.Clear();
            if (questions.Count == 0)
            {
                Console.WriteLine("There are no questions to fucking remove dumbass!!");
                Console.ReadKey();
                return;
            }
            List<string> listOfQuestions = new List<string>();
            foreach (Question q in questions)
            {
                if (q.name == null) { Console.WriteLine("69"); Console.ReadKey(); } else listOfQuestions.Add(q.name);
            }

            listOfQuestions.Add("actually I don't wanna do anything");

            int selected_ = menu.loadMenu(listOfQuestions, "Remove a question", null, null);
            if (selected_ == listOfQuestions.Count - 1)
            {
                break;
            }
            else
            {
                Question selectedQuestion = questions[selected_];
                if (selectedQuestion.name != null && selectedQuestion.answers != null && selectedQuestion.correct != null)
                {
                    Console.Clear();
                    string title = $"{selectedQuestion.name}\n";
                    int l = 0;
                    foreach (string pAns_ in selectedQuestion.answers)
                    {
                        l++;
                        title += $"\t{l} : {pAns_}\t";
                    }
                    title += "\n";
                    List<string> editOpt = new(new string[6] { "Edit answer (like the name of them and yeah)", "Edit what answers are correct", "Edit question", "Remove question", "Set a time limit", "Done with editing" });

                    while (true)
                    {
                        int selected_2 = menu.loadMenu(editOpt, title, null, null);
                        if (selected_2 == 5)
                        {
                            break;
                        }
                        else if (selected_2 == 0)
                        {
                            int selected_3 = 0;
                            while (true)
                            {
                                Console.Clear();
                                Console.WriteLine(selectedQuestion.name + "\n");

                                for (int i = 0; i < 4; i++)
                                {
                                    if (i == selected_3)
                                    {
                                        Console.BackgroundColor = ConsoleColor.Blue;
                                        if (i >= selectedQuestion.answers.Count)
                                        {
                                            Console.Write("#####");
                                        }
                                        else
                                        {
                                            Console.Write(selectedQuestion.answers[i]);
                                        }
                                        Console.BackgroundColor = ConsoleColor.Black;
                                    }
                                    else
                                    {
                                        if (i >= selectedQuestion.answers.Count)
                                        {
                                            Console.Write("#####");
                                        }
                                        else
                                        {
                                            Console.Write(selectedQuestion.answers[i]);
                                        }
                                    }
                                    if (i != 3)
                                    {
                                        Console.Write(" : ");
                                    }
                                }

                                ConsoleKeyInfo consoleKeyInfo = Console.ReadKey();
                                if (consoleKeyInfo.Key == ConsoleKey.LeftArrow)
                                {
                                    selected_3--;
                                    if (selected_3 == -1) { selected_3 = 3; }
                                }
                                else if (consoleKeyInfo.Key == ConsoleKey.RightArrow)
                                {
                                    selected_3++;
                                    if (selected_3 == 4) { selected_3 = 0; }
                                }
                                else if (consoleKeyInfo.Key == ConsoleKey.Enter)
                                {
                                    break;
                                }
                            }
                            Console.WriteLine("\nWhat do you want to switch it to?");
                            string? newAnswer = Console.ReadLine();
                            if (string.IsNullOrEmpty(newAnswer))
                            {
                                if (selected_3 < selectedQuestion.answers.Count && selectedQuestion.answers.Count >= 3)
                                {
                                    selectedQuestion.answers.RemoveAt(selected_3);
                                    selectedQuestion.correct.TryGetValue(selected_3, out bool isCorrect);
                                    if (isCorrect) selectedQuestion.correct.Remove(selected_3);
                                }
                            }
                            else
                            {
                                if (selected_3 >= selectedQuestion.answers.Count)
                                {
                                    selectedQuestion.answers.Add(newAnswer);
                                }
                                else
                                {
                                    selectedQuestion.answers[selected_3] = (newAnswer);
                                }
                            }
                            title = $"{selectedQuestion.name}\n";
                            l = 0;
                            foreach (string pAns_ in selectedQuestion.answers)
                            {
                                l++;
                                title += $"\t{l} : {pAns_}\t";
                            }
                            title += "\n";
                        }
                        else if (selected_2 == 1)
                        {
                            selectedQuestion.answers.Add("Done");
                            int doneInd = selectedQuestion.answers.Count - 1;
                            int selected = 0;

                            while (true)
                            {
                                int _lasd = menu.loadMenu(selectedQuestion.answers, $"{selectedQuestion.name}\nNow it's time to pick out the correct answer(s)\n", selected, selectedQuestion.correct);
                                if (_lasd == doneInd)
                                {
                                    if (selectedQuestion.correct.Count > 0)
                                    {
                                        break;
                                    }
                                }
                                else
                                {
                                    selected = _lasd;
                                    selectedQuestion.correct.TryGetValue(_lasd, out bool doesItExist);
                                    if (doesItExist) { selectedQuestion.correct.Remove(_lasd); continue; }
                                    selectedQuestion.correct.Add(_lasd, true);
                                }
                            }

                            selectedQuestion.answers.RemoveAt(selectedQuestion.answers.Count - 1);
                        }
                        else if (selected_2 == 2)
                        {
                            while (true)
                            {
                                Console.WriteLine("What's the new name?");
                                string? newName = Console.ReadLine();
                                if (string.IsNullOrEmpty(newName))
                                {
                                    continue;
                                }
                                selectedQuestion.name = newName;
                                title = $"{selectedQuestion.name}\n";
                                l = 0;
                                foreach (string pAns_ in selectedQuestion.answers)
                                {
                                    l++;
                                    title += $"\t{l} : {pAns_}\t";
                                }
                                title += "\n";
                                break;
                            }
                        }
                        else if (selected_2 == 3)
                        {
                            Console.WriteLine("Confirm remove? (Y/N)");
                            if (Console.ReadKey().Key == ConsoleKey.Y)
                            {
                                questions.RemoveAt(selected_);
                                break;
                            }
                        }
                        else if (selected_2 == 4)
                        {
                            Console.Write($"Current time limit is [{selectedQuestion.limit}] : New time limit -> ");
                            string? newLimit = Console.ReadLine();
                            if (!string.IsNullOrEmpty(newLimit) && !string.IsNullOrWhiteSpace(newLimit))
                            {
                                try
                                {
                                    int _limit = int.Parse(newLimit);
                                    _limit = Math.Clamp(_limit, 5, 100);

                                    Console.WriteLine("Is this what you want? (Y/N) : ");
                                    if (Console.ReadKey().Key == ConsoleKey.Y)
                                    {
                                        break;
                                    }
                                }
                                catch
                                {
                                    Console.WriteLine("Default is 20 seconds");
                                    Console.ReadKey();
                                }
                            }
                        }
                    }
                }
            }
        }
    }
    static void help()
    {
        void t(string m)
        {
            Console.Clear();
            Console.WriteLine(m + "\n\n        Press anything to continue");
            Console.ReadKey();
        }

        t("Create new question, creates new question like in blooket except way faster");
        t("Export to export a csv file that you copy and paste into like a text document");
        t("After you paste it and than save the file, switch the file from a .txt to a .csv (check how to switch file types by like searching up a yt indian tutorial)");
        t("Then open (https://blooket.com), go into the quiz blooket creator, they should be a thing that says spreedsheet or even better if it says CSV import when you're making a new blooket");
        t("Press that and import the csv file");
        t("There you go thats how this works");
        t("Btw if you accidentally get into the question maker thing and wanna stop press enter at first and wait for i'll fucking ask again shit and say no");
    }
    static void read(string csvFile)
    {
        Console.Write(csvFile);
        string[] lines = Regex.Split(csvFile, "\n");
        Console.WriteLine(lines.Length);
        if (lines.Length <= 2)
        {
            Console.WriteLine("There are no questions");
            Console.ReadKey();
            return;
        }

        void homemadeParser()
        {
        }

        lines.GetValue(0);

        for (int i = 2; i < lines.Length; i++)
        {
            Console.WriteLine($"{i} : {lines.Length}");
            string? line = lines.GetValue(i).ToString();
            if (line == null) { continue; }

            string parameter = "";
            bool parameterIsSpecial = false;
            int parameterInd = 0;

            Question question = new();
            question.answers = new List<string>();
            question.correct = new Dictionary<int, bool>();
            question.limit = 20;

            for (int i2 = 0; i2 < line.Length; i2++)
            {
                char c = line[i2];
                if (c == '\\' && parameterIsSpecial)
                {
                    i2++;
                    if (i2 == line.Length - 1) { throw new Exception("What the fuck this is invalid syntax"); }
                    parameter += line[i2];
                }
                else if (c == '"')
                {
                    parameterIsSpecial = true;
                }
                else if (c == ',')
                {
                    Console.Write(parameter + "_");

                    if (parameter != string.Empty)
                    {
                        switch (parameterInd)
                        {
                            case 1:
                                question.name = parameter;
                                break;
                            case >= 2 and <= 5:
                                question.answers.Add(parameter);
                                break;
                            case 6:
                                question.limit = int.Parse(parameter);
                                break;
                            case >= 7:
                                question.correct[int.Parse(parameter)] = true;
                                break;

                        }
                    }

                    parameter = "";
                    parameterIsSpecial = false;



                    parameterInd++;
                }
                else
                {
                    parameter += c;
                }
            }
            questions.Add(question);
            Console.WriteLine();
        }

        Console.WriteLine("\nAbove you is details dont worry bout that");
        Console.ReadKey();

    }
    [STAThread]
    static void Main()
    {

        while (true)
        {
            int selectedP = menu.loadMenu(mainMenu, "mo's blooket thing for csv (up and down arrows)\n\n", null, null);
            if (selectedP == 0)
            {
                createNewQuestion();
            }
            else if (selectedP == 1)
            {
                Console.Clear();
                export();
                Console.ReadKey();
            }
            else if (selectedP == 2)
            {
                Console.WriteLine("Confirm remove? (Y/N)");
                if (Console.ReadKey().Key == ConsoleKey.Y)
                {
                    Console.WriteLine($"Cleared {questions.Count} questions");
                    questions.Clear();
                    Console.ReadKey();
                }

            }
            else if (selectedP == 3)
            {
                editQuestions();
            }
            if (selectedP == 4)
            {
                help();
            }
            else if (selectedP == 5)
            {
                tryQuestions();
            }
            else if (selectedP == 6)
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "csv (*.csv)|*.csv|All files (*.*)|*.*";
                    openFileDialog.InitialDirectory = "C://";
                    openFileDialog.Title = "select a fucking csv file to read";
                    openFileDialog.FilterIndex = 1;
                    openFileDialog.RestoreDirectory = true;
                    try
                    {
                        openFileDialog.ShowDialog();
                        var file = openFileDialog.OpenFile();
                        if (file != null)
                        {
                            using (StreamReader sr = new StreamReader(file))
                            {
                                read(sr.ReadToEnd());
                            }
                        }
                    }
                    catch (Exception _)
                    {

                    }
                }

            }
            else if (selectedP == 7)
            {
                parseAIquestions();
            }
            else if (selectedP == 8)
            {
                break;
            }
        }
    }
}
