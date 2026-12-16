namespace LearningPlatform.Core;

public static class SeedData
{
    public static PlatformData Create()
    {
        PlatformData data = new PlatformData();
        Learner learner = new Learner { Id = data.NextId++, Name = "Студент" };
        data.Learners.Add(learner);
        Course basics = AddCourse(data, "Основы C#", "От первой переменной до собственных методов. Небольшие шаги, практика и проверка знаний.", CourseLevel.Beginner, "blue");
        Course oop = AddCourse(data, "Объекты и классы", "Разберись с инкапсуляцией, наследованием и полиморфизмом на понятных примерах.", CourseLevel.Intermediate, "green");
        Course blazor = AddCourse(data, "Первый интерфейс на Blazor", "Компоненты, привязка данных и формы: собери интерактивную страницу на C#.", CourseLevel.Intermediate, "orange");

        Lesson first = AddLesson(data, basics, "Переменные и типы", "Как хранить данные и выбирать подходящий тип.", 8,
            "Переменная — это именованное место для значения. Тип определяет, какие значения разрешены и какие действия с ними доступны.\n\nint age = 19;\nstring name = \"Анна\";\nbool isStudent = true;\ndecimal price = 150.50m;\n\nint хранит целые числа, string — текст, bool — true или false. Для денежных величин часто используют decimal: суффикс m обозначает литерал этого типа.\n\nОператор = присваивает значение. Запись age = age + 1 увеличивает возраст на единицу. Переменную необходимо объявить перед использованием.\n\nПопробуй: создай переменную количества книг и увеличь её на два. Не путай присваивание = с проверкой равенства ==.",
            "Какой тип подходит для количества студентов? Введи название типа.", "int");
        AddLesson(data, basics, "Условия и циклы", "Управляем порядком выполнения программы.", 12,
            "Условие if выполняет блок, когда выражение возвращает true.\n\nint age = 19;\nif (age >= 18)\n{\n    Console.WriteLine(\"Совершеннолетний\");\n}\n\nВетвь else используется, если условие ложно. Операторы && и || объединяют проверки: И и ИЛИ.\n\nЦикл for повторяет действие, пока выполняется условие:\n\nfor (int i = 0; i < 3; i++)\n{\n    Console.WriteLine(i);\n}\n\nПрограмма выведет 0, 1, 2. Сначала i равно нулю, затем проверяется i < 3, выполняется тело и i увеличивается. foreach удобно применять для перебора коллекции.\n\nПопробуй: измени границу цикла так, чтобы появились числа от 0 до 4.",
            "Сколько раз выполнится тело for (int i = 0; i < 3; i++)?", "3");
        AddLesson(data, basics, "Методы и результат", "Отделяем действие и возвращаем значение.", 10,
            "Метод объединяет инструкции под одним именем. Параметры передают входные данные. Тип перед именем сообщает, что метод возвращает.\n\nint Add(int first, int second)\n{\n    return first + second;\n}\n\nint result = Add(2, 3);\n\nПосле вызова result равен 5. return передаёт результат вызывающему коду и завершает выполнение метода.\n\nvoid PrintName(string name)\n{\n    Console.WriteLine(name);\n}\n\nvoid означает отсутствие возвращаемого значения. Вывод текста на экран и возврат значения — разные действия.\n\nПопробуй: напиши метод, возвращающий произведение двух целых чисел.",
            "Какое ключевое слово возвращает результат из метода?", "return");

        AddLesson(data, oop, "Класс и объект", "Описываем сущность и создаём экземпляр.", 10,
            "Класс описывает данные и действия, а объект — конкретный экземпляр класса.\n\nclass Book\n{\n    public string Title { get; set; }\n    public void Show()\n    {\n        Console.WriteLine(Title);\n    }\n}\n\nBook book = new Book();\nbook.Title = \"Изучаем C#\";\nbook.Show();\n\nnew создаёт объект. Переменная book хранит ссылку на него. Если присвоить Book other = book, новый экземпляр не создаётся: обе переменные ссылаются на одну книгу.\n\nКонструктор вызывается при создании экземпляра и задаёт его начальное состояние. Он называется как класс и не имеет возвращаемого типа.",
            "Какое ключевое слово используется для создания объекта?", "new");
        AddLesson(data, oop, "Инкапсуляция", "Защищаем состояние объекта от неправильных изменений.", 12,
            "Инкапсуляция объединяет данные и действия и управляет доступом к ним. private разрешает доступ внутри класса, public — из другого кода.\n\npublic int Age { get; private set; }\n\nВозраст можно прочитать снаружи, но присвоить напрямую нельзя. Класс может предоставить метод с проверкой.\n\npublic void SetAge(int age)\n{\n    if (age < 0)\n        throw new ArgumentOutOfRangeException(\"age\");\n    Age = age;\n}\n\nИсключение сообщает вызывающему коду о недопустимых данных. Проверка выполняется до изменения состояния. protected разрешает доступ классу и его наследникам.\n\nВажно: get у свойства List не запрещает менять элементы коллекции — он запрещает заменить саму ссылку через это свойство.",
            "Какой модификатор ограничивает доступ только самим классом?", "private");
        AddLesson(data, oop, "Наследование и полиморфизм", "Одинаковый вызов — разное поведение.", 15,
            "Наследование позволяет производному классу использовать возможности базового.\n\nclass Animal\n{\n    public virtual void Speak() { Console.WriteLine(\"Звук\"); }\n}\nclass Dog : Animal\n{\n    public override void Speak() { Console.WriteLine(\"Гав!\"); }\n}\n\nAnimal pet = new Dog();\npet.Speak();\n\nНа экране появится Гав!: переменная объявлена как Animal, но реальный объект — Dog. Это полиморфизм. virtual разрешает переопределение, override задаёт новую реализацию.\n\nabstract-класс нельзя создать напрямую. Абстрактный метод не содержит тела: конкретный наследник обязан реализовать его. Интерфейс задаёт контракт, которому должен соответствовать класс.",
            "Какое ключевое слово переопределяет виртуальный метод?", "override");

        AddLesson(data, blazor, "Компонент Razor", "Сочетаем разметку и C# в одном компоненте.", 10,
            "Blazor позволяет создавать интерактивный веб-интерфейс с помощью компонентов Razor. Файл компонента имеет расширение .razor.\n\n@page \"/hello\"\n<h1>Привет, @name!</h1>\n\n@code {\n    string name = \"Студент\";\n}\n\nДиректива @page связывает компонент с адресом. Символ @ позволяет использовать C# в разметке. PageTitle задаёт заголовок вкладки браузера.\n\nВ этой платформе применяется Interactive Server: события обрабатываются на сервере, а интерфейс обновляется через соединение с браузером. Для интерактивности нужен работающий сервер.\n\nПопробуй: замени текст приветствия и добавь ещё один параграф.",
            "Какая директива задаёт маршрут страницы? Введи её вместе с @.", "@page");
        AddLesson(data, blazor, "События и привязка", "Реагируем на действия пользователя.", 12,
            "Событие @onclick связывает нажатие кнопки с методом компонента.\n\n<button @onclick=\"Increase\">Добавить</button>\n<p>@count</p>\n\n@code {\n    int count;\n    void Increase() { count++; }\n}\n\nПосле нажатия Blazor обрабатывает метод и обновляет отображение. Директива @bind связывает значение поля с переменной.\n\n<input @bind=\"name\" />\n<p>@name</p>\n\nПри стандартной привязке текст обновляется после изменения поля и потери фокуса. @bind:event=\"oninput\" позволяет обновлять значение при вводе каждого символа.\n\nЛямбда () => Open(id) удобна, когда обработчику нужно передать параметр. Сам метод без скобок передают, когда его нужно вызвать позже.",
            "Какая директива связывает поле ввода с переменной?", "@bind");
        AddLesson(data, blazor, "Формы и сервисы", "Проверяем ввод и отделяем работу с данными.", 15,
            "EditForm создаёт форму, связанную с моделью. DataAnnotationsValidator включает проверки атрибутов Required, StringLength и Range. OnValidSubmit вызывается только после успешной проверки.\n\n<EditForm Model=\"model\" OnValidSubmit=\"Save\">\n    <DataAnnotationsValidator />\n    <ValidationSummary />\n    <InputText @bind-Value=\"model.Title\" />\n    <button type=\"submit\">Сохранить</button>\n</EditForm>\n\nСервис отвечает за данные, компонент — за отображение и пользовательский ввод. Интерфейс описывает доступные операции, а DI передаёт нужную реализацию через @inject.\n\nВ этом проекте ILearningService описывает операции платформы, JsonLearningService сохраняет данные, а компоненты вызывают его методы. Сервер повторно проверяет данные перед сохранением.",
            "Какой компонент включает проверку атрибутов модели?", "DataAnnotationsValidator");

        AddQuestion(data, basics, "Какой тип хранит логическое значение?", "bool", "string", "decimal", 0, "bool принимает значения true и false.");
        AddQuestion(data, basics, "Что делает return в методе с результатом?", "Повторяет метод", "Возвращает значение и завершает метод", "Создаёт объект", 1, "return передаёт результат вызывающему коду и завершает метод.");
        AddQuestion(data, basics, "Сколько чисел выведет цикл for (int i = 0; i < 4; i++)?", "3", "5", "4", 2, "Цикл обработает i = 0, 1, 2, 3 — четыре итерации.");
        AddQuestion(data, basics, "Как записать число типа decimal?", "12.5m", "12.5s", "decimal(12.5)", 0, "Суффикс m указывает тип decimal для числового литерала.");
        AddQuestion(data, oop, "Что хранит переменная ссылочного типа?", "Полную копию класса", "Ссылку на объект", "Только номер строки", 1, "Переменная класса хранит ссылку на экземпляр.");
        AddQuestion(data, oop, "Что разрешает private set?", "Чтение снаружи и присваивание внутри класса", "Любое присваивание", "Только чтение даже в конструкторе", 0, "Доступ к setter ограничен самим классом, getter остаётся публичным.");
        AddQuestion(data, oop, "Для чего нужен override?", "Для создания интерфейса", "Для удаления метода", "Для переопределения унаследованного виртуального или абстрактного метода", 2, "override задаёт реализацию унаследованного метода.");
        AddQuestion(data, oop, "Можно ли создать экземпляр абстрактного класса напрямую?", "Да, всегда", "Нет", "Только через static", 1, "Создаётся экземпляр конкретного класса-наследника.");
        AddQuestion(data, blazor, "Какое расширение у компонента Razor?", ".razor", ".sql", ".ipynb", 0, "Компоненты Blazor записываются в файлах .razor.");
        AddQuestion(data, blazor, "Что делает @bind?", "Удаляет компонент", "Связывает значение поля с данными", "Открывает базу данных", 1, "Привязка синхронизирует поле и значение модели.");
        AddQuestion(data, blazor, "Когда вызывается OnValidSubmit?", "При каждом символе", "Только при ошибке", "После отправки формы с корректными данными", 2, "EditForm проверяет модель перед OnValidSubmit.");
        AddQuestion(data, blazor, "Зачем внедрять сервис через интерфейс?", "Чтобы отделить компонент от конкретного хранилища", "Чтобы убрать все классы", "Чтобы браузер писал файлы сервера напрямую", 0, "Компонент зависит от контракта, а реализацию выбирает DI.");

        data.Enrollments.Add(new Enrollment { LearnerId = learner.Id, CourseId = basics.Id, CompletedLessons = new HashSet<int> { first.Id } });
        return data;
    }

    private static Course AddCourse(PlatformData d, string title, string description, CourseLevel level, string color)
    {
        Course course = new Course { Id = d.NextId++, Title = title, Description = description, Level = level, Color = color, IsPublished = true };
        d.Courses.Add(course); return course;
    }

    private static Lesson AddLesson(PlatformData d, Course c, string title, string description, int minutes, string content, string question, string answer)
    {
        Lesson lesson = new Lesson { Id = d.NextId++, CourseId = c.Id, Title = title, Description = description, Minutes = minutes, Content = content, Position = d.Lessons.Count(l => l.CourseId == c.Id) + 1, PracticeQuestion = question, PracticeAnswer = answer };
        d.Lessons.Add(lesson); return lesson;
    }

    private static void AddQuestion(PlatformData d, Course c, string text, string a, string b, string e, int correct, string explanation)
    {
        d.Questions.Add(new Question { Id = d.NextId++, CourseId = c.Id, Text = text, Option1 = a, Option2 = b, Option3 = e, CorrectIndex = correct, Explanation = explanation });
    }
}
