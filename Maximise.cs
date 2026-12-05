
namespace Maximise_Suffering;

public class Maximise
{
    public List<Staff> staffList = DataInput.staffList;
    public List<Job?> jobs = DataInput.staffActivities;
    public List<Job> EliminateNull(List<Job> jobs)
    {
        List<Job> newJobs = jobs.ToList();
        newJobs.RemoveAll(i => i == null);
        return newJobs;
    }
    public List<Job> SelectStaff()
    {

        return [];
    }
    public void CalculateSuffering()
    {

    }
    public void DistributeJobs()
    {
        List<Job> newJobs = EliminateNull(jobs!);
        Staff staff = staffList[0];
        foreach (Job job in newJobs)
        {
            staff.AdjustSuffering(job);
            staff.AssignJob(job);
            staff.PlaceInCorrectPosition(job);
            staffList[0].personalSchedule.jobs.Add(job!);
        }
    }
    public void FindCandidate(Job job)
    {
        int min;
        foreach (Staff staff in staffList)
        {

        }
    }
    public void SortStaffList(List<Staff> staffList)
    {

    }
}
