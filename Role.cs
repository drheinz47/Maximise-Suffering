
Define F = 7


namespace Maximise_Suffering;

public abstract class Role
{
    public PersonalSchedule personalSchedule = new();
}
public class Staff : Role
{
    public string name = "";
    public int workload;
    public float suffering;
    public List<Skill> skills = [];
    public Bedtime bedtime = new();
    public void AdjustSuffering(Job job)
    {

        float AVAILABILTY_CONST = 1;
        float DIFFICULTY_CONST = 1;
        float WORKLOAD_CONST = 1;
        float VARIETY_CONST = 1;
        float BEDTIME_CONST = 1;
        float SKILL_CONST = 1;
    }
    public void AssignJob(Job job) { personalSchedule.jobs.Add(job!); }
    public void PlaceInCorrectPosition(Job job) { }
}
public class Schedule
{
    public List<Activity> activities = new();
    public Schedule()
    {
        // will do it later
    }
}
public class PersonalSchedule
{
    public List<Job> jobs = new();
    public List<bool> freeTimeUnits = new(); //true means free
    public PersonalSchedule() : base()
    {

    }
    public void SortByDateTime()
    {
        jobs.Sort((x1, x2) => DateTime.Compare(x1.startDateTime, x2.startDateTime));
    }
}

public class Event
{
    public DateTime startOfEvent;
    public DateTime endOfEvent;
    public int timeUnitLengthInMin;
    public int totalEventLength;
    public Event()
    {
        // get date from csv and then get start time from the first active collumn and end time and date can be calculated
        // fill startOfEvent and endOfEvent
    }

}

public class Activity
{
    public int id;
    public string title;
    public DateTime startDateTime;
    //int durationInTimeUnit; possibly add it
    public int flexibilityInTimeUnit;
    public Activity(string title, DateTime startDateTime, int id)
    {
        this.id = id;
        this.title = title;
        this.startDateTime = startDateTime;
    }
}

public class Job : Activity
{
    public int difficultyRating;
    public int staffCountNeeded;
    public List<Skill> skillsNeeded = new();
    public Job(string title, DateTime startDateTime, int id) : base(title, startDateTime, id) { }
}

public class Skill
{
    string name;
    int level;
    public Skill(string name)
    {
        this.name = name;
        level = 0;
    }
    public Skill(string name, int level)
    {
        this.name = name;
        this.level = level;
    }
}
public class Bedtime()
{
    TimeOnly earliest = new();
    TimeOnly latest = new();
}

public static class Errors
{
    public static void BroadcastErrorMessage(string message)
    {
        Console.WriteLine(message);
    }
}

public static class Constants
{
    public const float AVAILABILTY_CONST = 1;
    public const float DIFFICULTY_CONST = 1;
    public const float WORKLOAD_CONST = 1;
    public const float VARIETY_CONST = 1;
    public const float BEDTIME_CONST = 1;
    public const float SKILL_CONST = 1;
}
