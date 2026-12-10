using CollectionsApp.Models;
using System.Linq;

Console.WriteLine("=== 02 - List<T> ===");
DemonstrateList();

Console.WriteLine();
Console.WriteLine("=== 03 - Queue<T> ===");
DemonstrateQueue();

Console.WriteLine();
Console.WriteLine("=== 04 - Stack<T> ===");
DemonstrateStack();

Console.WriteLine();
Console.WriteLine("=== 05 - Dictionary<TKey, TValue> ===");
DemonstrateDictionary();

static void DemonstrateList()
{
    // 1. Create a list
    List<Student> students = new();

    // 2. Add items
    students.Add(new Student(101, "Ana Lopez", 20, "Computer Science"));
    students.Add(new Student(102, "Luis Perez", 22, "Mathematics"));

    students.AddRange(
    [
        new Student(103, "Sara Kim", 21, "Physics"),
        new Student(104, "Omar Diaz", 23, "Engineering")
    ]);

    // Exercise 1: add a fifth student.
    students.Add(new Student(106, "Emma Wilson", 24, "Chemistry"));

    // 3. Read list items
    Console.WriteLine($"Student count: {students.Count}");
    Console.WriteLine($"First student: {students[0]}");
    Console.WriteLine($"Last student: {students[students.Count - 1]}");

    Console.WriteLine("All students:");
    foreach (Student student in students)
    {
        Console.WriteLine(student);
    }

    // 4. Insert and search
    students.Insert(1, new Student(105, "Mia Chen", 19, "Biology"));

    Student? computerScienceStudent =
        students.Find(student => student.Major == "Computer Science");

    if (computerScienceStudent is not null)
    {
        Console.WriteLine($"Found: {computerScienceStudent}");
    }

    // Exercise 2: print all students at least 22 years old.
    List<Student> olderStudents =
        students.FindAll(student => student.Age >= 22);

    Console.WriteLine("Students age 22 or older:");
    foreach (Student student in olderStudents)
    {
        Console.WriteLine(student);
    }

    bool hasEngineeringStudent =
        students.Exists(student => student.Major == "Engineering");

    Console.WriteLine($"Has an engineering student: {hasEngineeringStudent}");

    // 5. Sort the list
    var sortedStudents = students.OrderBy(student => student.Age).ToList();

    Console.WriteLine("Sorted by age:");
    foreach (Student student in sortedStudents)
    {
        Console.WriteLine(student);
    }

    // 6. Remove items
    students.RemoveAt(0);

    int removedCount =
        students.RemoveAll(student => student.Major == "Mathematics");

    Console.WriteLine($"Removed {removedCount} mathematics student(s).");

    // Exercise 3: remove students in the Biology major.
    int removedBiologyCount =
        students.RemoveAll(student => student.Major == "Biology");

    Console.WriteLine($"Removed {removedBiologyCount} biology student(s).");

    students.Clear();
    Console.WriteLine($"Student count after Clear: {students.Count}");
}

static void DemonstrateQueue()
{
    // 1. Create and fill the queue
    Queue<Student> registrationQueue = new();

    registrationQueue.Enqueue(new Student(201, "Ana Lopez", 20, "Computer Science"));
    registrationQueue.Enqueue(new Student(202, "Luis Perez", 22, "Mathematics"));
    registrationQueue.Enqueue(new Student(203, "Sara Kim", 21, "Physics"));

    // Exercise 1: add five students to the queue.
    registrationQueue.Enqueue(new Student(205, "Omar Diaz", 23, "Engineering"));
    registrationQueue.Enqueue(new Student(206, "Mia Chen", 19, "Biology"));

    // 2. Inspect the queue
    Console.WriteLine($"Students waiting: {registrationQueue.Count}");

    Student nextStudent = registrationQueue.Peek();
    Console.WriteLine($"Next: {nextStudent}");

    // 3. Process an item
    // Exercise 2: process the first two with Dequeue().
    for (int i = 0; i < 2; i++)
    {
        Student registeredStudent = registrationQueue.Dequeue();
        Console.WriteLine($"Registered: {registeredStudent}");
    }

    Console.WriteLine($"Students still waiting: {registrationQueue.Count}");

    // 4. Avoid exceptions with TryPeek() and TryDequeue()
    if (registrationQueue.TryPeek(out Student? studentAtFront))
    {
        Console.WriteLine($"At the front: {studentAtFront}");
    }
    else
    {
        Console.WriteLine("No students are waiting.");
    }

    // Exercise 3: print the remaining students without removing them.
    Student[] waitingStudents = registrationQueue.ToArray();
    Console.WriteLine("Remaining students (snapshot):");
    foreach (Student student in waitingStudents)
    {
        Console.WriteLine(student);
    }

    // 5. Search and copy
    Student sara = new(204, "Sara Kim", 21, "Physics");
    registrationQueue.Enqueue(sara);

    Console.WriteLine($"Sara is queued: {registrationQueue.Contains(sara)}");

    Student[] snapshot = registrationQueue.ToArray();
    Console.WriteLine("Queue snapshot:");
    foreach (Student student in snapshot)
    {
        Console.WriteLine(student);
    }

    // Exercise 4: empty the queue safely.
    while (registrationQueue.TryDequeue(out Student? currentStudent))
    {
        Console.WriteLine($"Registering: {currentStudent}");
    }

    Console.WriteLine($"Finished with {registrationQueue.Count} student(s).");

    registrationQueue.Clear();
}

static void DemonstrateStack()
{
    // 1. Create and fill the stack
    Stack<Student> recentlyViewedStudents = new();

    recentlyViewedStudents.Push(
        new Student(301, "Ana Lopez", 20, "Computer Science"));
    recentlyViewedStudents.Push(
        new Student(302, "Luis Perez", 22, "Mathematics"));
    recentlyViewedStudents.Push(
        new Student(303, "Sara Kim", 21, "Physics"));

    // 2. Inspect the top item
    Console.WriteLine($"History size: {recentlyViewedStudents.Count}");

    Student topStudent = recentlyViewedStudents.Peek();
    Console.WriteLine($"Most recently viewed: {topStudent}");

    // 3. Remove the top item
    Student removedStudent = recentlyViewedStudents.Pop();
    Console.WriteLine($"Removed from history: {removedStudent}");

    // Exercise 1: push four students onto the stack (one more here).
    Student omar = new(304, "Omar Diaz", 23, "Engineering");
    recentlyViewedStudents.Push(omar);

    // 4. Use safe operations
    if (recentlyViewedStudents.TryPeek(out Student? top))
    {
        Console.WriteLine($"Top: {top}");
    }

    // 5. Search and copy
    Console.WriteLine(
        $"Omar is in the stack: {recentlyViewedStudents.Contains(omar)}");

    Student[] history = recentlyViewedStudents.ToArray();
    Console.WriteLine("History snapshot (top to bottom):");
    foreach (Student student in history)
    {
        Console.WriteLine(student);
    }

    // Exercise 2: remove the two most recent students with Pop().
    for (int i = 0; i < 2; i++)
    {
        Student popped = recentlyViewedStudents.Pop();
        Console.WriteLine($"Removed from history: {popped}");
    }

    // Exercise 3: display the new top student with TryPeek().
    if (recentlyViewedStudents.TryPeek(out Student? newTop))
    {
        Console.WriteLine($"New top: {newTop}");
    }

    while (recentlyViewedStudents.TryPop(out Student? currentStudent))
    {
        Console.WriteLine($"Undo view of: {currentStudent}");
    }

    recentlyViewedStudents.Clear();
}

static void DemonstrateDictionary()
{
    // 1. Create a dictionary
    Dictionary<int, Student> studentsById = new();

    // 2. Add students
    studentsById.Add(
        401,
        new Student(401, "Ana Lopez", 20, "Computer Science"));

    studentsById.Add(
        402,
        new Student(402, "Luis Perez", 22, "Mathematics"));

    bool wasAdded = studentsById.TryAdd(
        402,
        new Student(402, "Different Student", 22, "Mathematics"));

    Console.WriteLine($"Added duplicate ID: {wasAdded}");

    studentsById[403] = new Student(403, "Sara Kim", 21, "Physics");

    // 3. Read students
    Student ana = studentsById[401];
    Console.WriteLine(ana);

    if (studentsById.TryGetValue(402, out Student? luis))
    {
        Console.WriteLine($"Found: {luis}");
    }
    else
    {
        Console.WriteLine("Student 402 was not found.");
    }

    // 4. Check keys and values
    Console.WriteLine(
        $"Contains student 401: {studentsById.ContainsKey(401)}");

    Console.WriteLine(
        $"Contains Ana: {studentsById.ContainsValue(ana)}");

    foreach (int studentId in studentsById.Keys)
    {
        Console.WriteLine($"Key: {studentId}");
    }

    foreach (Student student in studentsById.Values)
    {
        Console.WriteLine($"Value: {student}");
    }

    // 5. Iterate through key-value pairs
    foreach (KeyValuePair<int, Student> entry in studentsById)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }

    // 6. Update and remove items
    studentsById[403] =
        new Student(403, "Sara Kim", 22, "Data Science");

    bool wasRemoved = studentsById.Remove(402);
    Console.WriteLine($"Student 402 removed: {wasRemoved}");

    // Your turn
    studentsById[404] = new Student(404, "Omar Diaz", 23, "Engineering");
    studentsById.Add(405, new Student(405, "Mia Chen", 19, "Biology"));
    studentsById.Add(406, new Student(406, "Emma Wilson", 24, "Chemistry"));

    Console.WriteLine(
        $"Added duplicate ID 404: {studentsById.TryAdd(404, new Student(404, "Other", 20, "Physics"))}");

    studentsById[405] = new Student(405, "Mia Chen", 20, "Biotechnology");
    Console.WriteLine($"Updated: {studentsById[405]}");

    if (studentsById.TryGetValue(999, out Student? missingStudent))
    {
        Console.WriteLine($"Found: {missingStudent}");
    }
    else
    {
        Console.WriteLine("Student 999 was not found.");
    }

    Console.WriteLine($"Student 406 removed: {studentsById.Remove(406)}");

    studentsById.Clear();
    Console.WriteLine($"Dictionary count: {studentsById.Count}");
}
