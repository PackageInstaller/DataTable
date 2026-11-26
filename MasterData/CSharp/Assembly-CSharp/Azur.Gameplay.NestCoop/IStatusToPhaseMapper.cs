using Protocal.Cs;

namespace Azur.Gameplay.NestCoop;

public interface IStatusToPhaseMapper
{
	ENestCoopPhaseType GetPhaseByStatus(NestCoopStatus status);
}
