using MediatR;
using nue.protocol.exvs;

namespace Server.Handlers.Game;

public record LoadClassMatchQuery(Request Request) : IRequest<Response>;

/// <summary>
/// Infinite Boost / Overboost-lineage clients call MTHD_LOAD_CLASS_MATCH (6) during boot.
/// Without this handler the request was unhandled and returned ERR_SERVER ("communication error").
/// </summary>
public class LoadClassMatchQueryHandler : IRequestHandler<LoadClassMatchQuery, Response>
{
    public Task<Response> Handle(LoadClassMatchQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;

        var loadClassMatchResponse = new Response.LoadClassMatch
        {
            ConstantRate = 10,
            WinScoreCoefficient = 25000,
            ClassBaseWinPoint = 50,
            ClassBaseLosePoint = 10,
            ClassWinResultBonus = 1,
            ClassLoseResultBonus = 0,
            ClassWinBonus = 1,
            SearchRatio1 = 1,
            SearchRatio2 = 2,
            SearchRatio3 = 3,
            NextClassUpdateDate = GetNextMonday(DateTime.Today).ToString("yyyy.M.dd"),
            OverStartDate = (ulong)(DateTimeOffset.Now - TimeSpan.FromDays(10)).ToUnixTimeSeconds()
        };

        loadClassMatchResponse.ClassMatchingTimeSchedules.Add(new Response.LoadClassMatch.ClassMatchingTimeSchedule
        {
            StartAt = (ulong)(DateTimeOffset.Now - TimeSpan.FromDays(10)).ToUnixTimeSeconds(),
            EndAt = (ulong)(DateTimeOffset.Now + TimeSpan.FromDays(365)).ToUnixTimeSeconds(),
            PatternId = 1
        });

        loadClassMatchResponse.ClassMatchingPatternTables.Add(new Response.LoadClassMatch.ClassMatchingPatternTable
        {
            PatternId = 1
        });

        loadClassMatchResponse.ClassMatchingRequestTables.Add(new Response.LoadClassMatch.ClassMatchingRequest
        {
            MakeRoomFlag = true,
            MatchingTryNum = 1,
            RoomSearchId = 1,
            SeqNum = 1
        });

        return Task.FromResult(new Response
        {
            Type = request.Type,
            RequestId = request.RequestId,
            Error = Error.Success,
            load_class_match = loadClassMatchResponse
        });
    }

    private static DateTime GetNextMonday(DateTime start)
    {
        var daysToAdd = ((int)DayOfWeek.Monday - (int)start.DayOfWeek + 7) % 7;
        return start.AddDays(daysToAdd);
    }
}
