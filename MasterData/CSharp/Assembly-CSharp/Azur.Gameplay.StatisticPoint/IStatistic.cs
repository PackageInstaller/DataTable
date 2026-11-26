using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public interface IStatistic
{
	void SetVarData(VarList vars);

	void Clear();
}
