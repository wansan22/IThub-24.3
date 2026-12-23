using IncidentDesk;
using Xunit;

namespace IncidentDesk.Tests;
public class ReleaseAuditTests
{
private static readonly User ReporterAlphaA = new("reporter-a", "alpha", Role.Reporter);
private static readonly User ReporterAlphaB = new("reporter-b", "alpha", Role.Reporter);
private static readonly User ResponderAlpha = new("responder-a", "alpha", Role.Responder);
private static readonly User CoordinatorAlpha = new("coordinator-a", "alpha", Role.Coordinator);
private static readonly User Auditor = new("auditor", "audit", Role.Auditor);

 [Fact]
    public void Reporter_isnot_take_incident_with_Get_from_another_author_same_Team()
    {
        User us1 = new User(1.ToString(),1.ToString(),Role.Reporter);
        User us2 = new User(2.ToString(),1.ToString(),Role.Reporter);
        IncidentDeskService service = new IncidentDeskService();
        service.Create(us1,"something1",Severity.Normal);
        service.Create(us2,"something2",Severity.Critical);
        var ex = Assert.Throws<AccessDeniedException>(() => service.Get(us2, 1));
    }


    [Fact]
    public void Reporter_list_does_not_contain_another_author_incident_in_same_team()
    {
        var desk = new IncidentDeskService();
        var ownIncident = desk.Create(ReporterAlphaA, "Own issue", Severity.Normal);
        var otherIncident = desk.Create(ReporterAlphaB, "Other author issue", Severity.Critical);

        var list = desk.List(ReporterAlphaA);

        Assert.Contains(list, item => item.Id == ownIncident.Id);
        Assert.DoesNotContain(list, item => item.Id == otherIncident.Id);
    }

    
    [Fact]
    public void Auditor_cannot_close_incident_and_incident_remains_unchanged()
    {
        var desk = new IncidentDeskService();
        var incident = desk.Create(ReporterAlphaA, "Core outage", Severity.Critical);
        desk.Assign(CoordinatorAlpha, incident.Id, ResponderAlpha);
        desk.Start(ResponderAlpha, incident.Id);

        Assert.Throws<AccessDeniedException>(() => desk.Close(Auditor, incident.Id));

        var actual = desk.Get(CoordinatorAlpha, incident.Id);
        Assert.Equal(IncidentStatus.InProgress, actual.Status);
        Assert.Equal(ResponderAlpha.Id, actual.AssignedResponderId);
    }

    
    [Fact]
    public void Reporter_cannot_rename_own_incident_when_in_progress()
    {
        var desk = new IncidentDeskService();
        var incident = desk.Create(ReporterAlphaA, "Initial title", Severity.Normal);
        desk.Assign(CoordinatorAlpha, incident.Id, ResponderAlpha);
        desk.Start(ResponderAlpha, incident.Id);

        Assert.Throws<InvalidIncidentStateException>(
            () => desk.Rename(ReporterAlphaA, incident.Id, "New title"));
    }
}

