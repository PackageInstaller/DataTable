using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticRoleFaceRcmd : IStatistic
{
	public string face_rcmd_detail;

	public void SetVarData(VarList vars)
	{
		face_rcmd_detail = vars.GetString(0);
	}

	public void Clear()
	{
		face_rcmd_detail = null;
	}
}
