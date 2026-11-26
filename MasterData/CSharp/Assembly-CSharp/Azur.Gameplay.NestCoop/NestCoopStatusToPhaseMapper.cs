using Protocal.Cs;

namespace Azur.Gameplay.NestCoop;

public class NestCoopStatusToPhaseMapper : IStatusToPhaseMapper
{
	public virtual ENestCoopPhaseType GetPhaseByStatus(NestCoopStatus status)
	{
		return status switch
		{
			NestCoopStatus.NccsReady1 => ENestCoopPhaseType.Init, 
			NestCoopStatus.NccsReady2 => ENestCoopPhaseType.Waiting, 
			NestCoopStatus.NccsPreStart => ENestCoopPhaseType.Performance, 
			NestCoopStatus.NccsStart => ENestCoopPhaseType.Battle, 
			NestCoopStatus.NccsWin => ENestCoopPhaseType.Result, 
			NestCoopStatus.NccsLose => ENestCoopPhaseType.Result, 
			_ => ENestCoopPhaseType.None, 
		};
	}
}
