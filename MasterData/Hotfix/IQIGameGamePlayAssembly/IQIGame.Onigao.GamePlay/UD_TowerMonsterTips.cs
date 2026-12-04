using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_TowerMonsterTips : UIBaseData
{
	public int monsterTeamGroupID { get; set; }

	public int montserId { get; set; }

	public static UD_TowerMonsterTips Create(int monsterTeamGroup, int montserId = 0)
	{
		UD_TowerMonsterTips uD_TowerMonsterTips = ClassPool<UD_TowerMonsterTips>.Get();
		uD_TowerMonsterTips.monsterTeamGroupID = monsterTeamGroup;
		uD_TowerMonsterTips.montserId = montserId;
		return uD_TowerMonsterTips;
	}

	public override void OnPoolReset()
	{
		monsterTeamGroupID = 0;
		montserId = 0;
	}
}
