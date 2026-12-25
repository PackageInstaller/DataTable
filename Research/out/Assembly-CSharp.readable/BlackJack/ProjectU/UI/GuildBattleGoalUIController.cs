using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGoalUIController : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ScoreGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./CanGet", AutoBindAttribute.InitState.Inactive, true)]
	public Transform m_sweepTrans;

	public int AchievementId { get; private set; }

	public int BattleSceneId { get; private set; }

	public void UpdateItem(string p1, int p2, int p3)
	{
		AchievementId = p2;
		BattleSceneId = p3;
		m_descText.text = ConfigDataUtils._0024Shb(p1);
		ConfigDataGuildBattlePveAchieveInfo configDataGuildBattlePveAchieveInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattlePveAchieveInfo(p2);
		m_scoreText.text = ((configDataGuildBattlePveAchieveInfo != null) ? configDataGuildBattlePveAchieveInfo.Score.ToString() : "0");
	}
}
