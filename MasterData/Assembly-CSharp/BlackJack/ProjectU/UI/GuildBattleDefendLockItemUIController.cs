using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendLockItemUIController : UIControllerBase
{
	private const string m_lowScoreState = "LowScore";

	private const string m_highScoreState = "HighScore";

	[AutoBind("./SecoreGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./ScoreSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreStateCtrl;

	public void UpdateItem(int p1)
	{
		ConfigDataGuildBattleDefFormationIndexInfo configDataGuildBattleDefFormationIndexInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleDefFormationIndexInfo(p1);
		bool flag = configDataGuildBattleDefFormationIndexInfo != null && configDataGuildBattleDefFormationIndexInfo.Distance >= ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GuildBattleDefendHighScore);
		m_scoreStateCtrl.SetToUIStateExtra(flag ? "HighScore" : "LowScore");
		m_scoreText.text = ((configDataGuildBattleDefFormationIndexInfo != null) ? configDataGuildBattleDefFormationIndexInfo.Distance.ToString() : "0");
	}
}
