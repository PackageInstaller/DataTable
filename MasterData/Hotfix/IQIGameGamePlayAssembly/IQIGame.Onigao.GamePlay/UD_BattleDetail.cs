using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_BattleDetail : UIBaseData
{
	public int teamIndex;

	public int roleID;

	public override void OnPoolReset()
	{
		teamIndex = 0;
		roleID = 0;
	}

	public static UD_BattleDetail Create(int teamIndex, int roleID)
	{
		UD_BattleDetail uD_BattleDetail = ClassPool.Get<UD_BattleDetail>();
		uD_BattleDetail.teamIndex = teamIndex;
		uD_BattleDetail.roleID = roleID;
		return uD_BattleDetail;
	}
}
