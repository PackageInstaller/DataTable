using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UICommonMonsterTips : UIBaseData
{
	public int monsterTeamGroupID { get; set; }

	public int montserId { get; set; }

	public float powerCoefficient { get; set; }

	public static UD_UICommonMonsterTips Create(int monsterTeamGroup, int montserId = 0, float powerCoefficient = 1f)
	{
		UD_UICommonMonsterTips uD_UICommonMonsterTips = ClassPool<UD_UICommonMonsterTips>.Get();
		uD_UICommonMonsterTips.monsterTeamGroupID = monsterTeamGroup;
		uD_UICommonMonsterTips.montserId = montserId;
		uD_UICommonMonsterTips.powerCoefficient = powerCoefficient;
		return uD_UICommonMonsterTips;
	}

	public override void OnPoolReset()
	{
		monsterTeamGroupID = 0;
		montserId = 0;
		powerCoefficient = 0f;
	}
}
