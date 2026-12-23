
Person person = new Person();
Console.WriteLine(person.ToString());
person.Name = "Name";
person.Surname = "Surname";
DateTime birthday = new DateTime(2002, 12, 27);
person.Birth = birthday;
Console.WriteLine(person.ToString());




class Person
{
    private string _name;
    private string _surname;
    private System.DateTime _Birth;
    public Person(string name, string surname, DateTime birth)
    {
        _name = name;
        _surname = surname;
        _Birth = birth;
    }
    public Person()
    { 
        _name = "undefined"; 
        _surname="undefined";
        _Birth = System.DateTime.MinValue;
    }
    public string Name
    {
        get => _name;
        set
        { if (value is null) throw new ArgumentException("Имя не должно быть пустым.");
          _name = value;  
        }
    }
    public string Surname
    {
        get => _surname;
        set
        {
            if (value is null) throw new ArgumentException("Фамилия не должна быть пуста.");
            _surname = value;
        }
    }
    public System.DateTime Birth
    {
        get => _Birth;
        set
        {
            if (value > DateTime.Today) throw new ArgumentException("День рождения не может быть в будущем.");
            _Birth = value;
        }
    }
    public int BirthYear
    {
        get => _Birth.Year;
        set
        {
            //Если текущая дата 29 февраля, а новый год невисокосный сдвигаем день на 28
            int day = Math.Min(_Birth.Day, DateTime.DaysInMonth(value, _Birth.Month));
            _Birth = new DateTime(value, _Birth.Month, day);
        }
    }
    public override string ToString()
    {
        return $"Name: {_name}, Surname: {_surname}, Birthday: {_Birth.ToShortDateString()}, Years: {(int.Parse(DateTime.Today.ToString("yyyyMMdd")) - int.Parse(_Birth.ToString("yyyyMMdd"))) / 10000}.";
    }
    public virtual string ToShortString()
    {
        return $"{_surname} {_name}";
    }
}

/////////////////////////////////////////////////////////////////////////////

enum TimeFrame
{
    Year,
    TwoYears,
    Long,
    none
}
///////////////////////////////////////////////////////////////////////////

class Paper : Person 
{
    public string PublicationName//Название публикации
    { get; set; }
    public Person Author//автор
    { get; set; }
    public System.DateTime PublicationDate//дата публикации
    { get; set; }
    public Paper(string publicationName, Person author, DateTime publicationDate)
    {
        PublicationName = publicationName;
        Author = author;
        PublicationDate = publicationDate;
    }
    public Paper() 
    {
        PublicationDate = DateTime.MinValue;
        Author = new Person();
        PublicationName = "undefined";
    }
    public override string ToString()
    {
        return $"Publication date: {PublicationDate}, Publication name: {PublicationName}, Author: " + base.ToString();
    }
}

class ResearchTeam
{
    private string _ResearchName;//название темы исследования
    private string _Company;//организация
    private int _RegistrationNumber;//регистрационный номер
    private TimeFrame _ResearchDuration;//продолжительность исследований
    private Paper[] _PublicationsList;//список публикаций
    public ResearchTeam(string researchname, string company, int registrationNumber, TimeFrame researchDuration, Paper[] publicationsList)
    {
        _RegistrationNumber = registrationNumber;
        _ResearchName = researchname;
        _ResearchDuration = researchDuration;
        _Company = company;
        _PublicationsList = publicationsList;
    }
    public ResearchTeam()
    {
        _RegistrationNumber = 123456789;
        _ResearchName = "undefined";
        _ResearchDuration = TimeFrame.none;
        _Company = "undefined";
        _PublicationsList = null;
    }
    public string ResearchName
    {
        get => _ResearchName;
        set
        {
            if(value is null) throw new ArgumentException("Название не может быть пустым.");
            _ResearchName = value;
        }
    }
    public string Company
    {
        get => _Company;
        set
        {
            if (value is null) throw new ArgumentException("Название не может быть пустым");
            _Company = value;
        }
    }
    public int RegestrationNumber
    {
        get => _RegistrationNumber;
        set
        {
            if (value < 0) throw new ArgumentException("Регистрационный номер не может быть отрицательным");
            _RegistrationNumber= value;
        }
    }
    public TimeFrame ResearchDuration
    {
        get => _ResearchDuration;
        set
        {
            if (value < 0) throw new ArgumentException("Продолжительность исследований не может быть пустой");
            _ResearchDuration= value;
        }
    }
    public Paper[] PublicationsList
    {
        get => _PublicationsList;
        set
        {
           _PublicationsList = value;
        }
    } 
    public Paper LatestPublicationRef
    {
        get
        {
            if (_PublicationsList == null || _PublicationsList.Length == 0)
                return null;
            Paper latest = null;

            for (int i = 0; i < _PublicationsList.Length; i++)
            {
                if (_PublicationsList[i] == null)
                    continue;

                if (latest == null || _PublicationsList[i].PublicationDate > latest.PublicationDate)
                {
                    latest = _PublicationsList[i];
                }
            }
            return latest;
        }
    }
    public bool this[TimeFrame frame]//индексатор
    {
        get => _ResearchDuration == frame;
    }
    public void AddPapers(params Paper[] papers)
    {
        if (papers == null || papers.Length == 0)
            return;

        if (_PublicationsList == null)
        {
            _PublicationsList = papers;
            return;
        }
        int oldLength = _PublicationsList.Length;
        Paper[] newList = new Paper[oldLength + papers.Length];

        for (int i = 0; i < oldLength; i++)
            newList[i] = _PublicationsList[i];

        for (int i = 0; i < papers.Length; i++)
            newList[oldLength + i] = papers[i];
        _PublicationsList = newList;
    }
    public override string ToString()
    {
        string publications = _PublicationsList == null? "нет публикаций": string.Join("\n", _PublicationsList.Select(p => p?.ToString() ?? "null"));

        return $"ResearchName: {_ResearchName}, Company: {_Company}, " + $"RegistrationNumber: {_RegistrationNumber}, " + $"ResearchDuration: {_ResearchDuration},\n" + $"PublicationsList:\n{publications}";
    }
    public virtual string ToShortString()
    {
        return $"ResearchName: {_ResearchName}, Company: {_Company}, " + $"RegistrationNumber: {_RegistrationNumber}, " + $"ResearchDuration: {_ResearchDuration}";
    }
}