using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldResultUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_panelState;

	[AutoBind("./Root/BattleName", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_battleName;

	[AutoBind("./Root/FlagPanel/Report/Num01", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_generalCount;

	[AutoBind("./Root/FlagPanel/Report/Num02", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_dayCount;

	[AutoBind("./Root/FlagPanel/Report/Num03", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_gridCount;

	[AutoBind("./Root/FlagPanel/Achi/Head/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_portrait;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backgroundButton;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Refresh(ConfigDataMajorBattleFieldEntryInfo p1, MajorBattleFieldRunInfo p2, int p3)
	{
		m_battleName.SetTextSafely((p1 == null) ? string.Empty : p1.BattleName);
		m_generalCount.SetTextSafely((p2 == null) ? string.Empty : (p2.CommanderCharIds.Count + p2.DeputyCharIds.Count).ToString());
		m_dayCount.SetTextSafely((p2 == null) ? string.Empty : p2.Day.ToString());
		m_gridCount.SetTextSafely((p2 == null) ? string.Empty : Enumerable.Count(p2.Grids.Values, (MajorBattleFieldGridInfo majorBattleFieldGridInfo) =>
		{
			if (majorBattleFieldGridInfo.Owner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player)
			{
				return false;
			}
			ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(majorBattleFieldGridInfo.GridId);
			return configDataMajorBattleFieldMapGridInfo != null && configDataMajorBattleFieldMapGridInfo.InitialOwner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player;
		}).ToString());
		m_portrait.gameObject.SetActiveSafely(p3 != 0);
		if (p3 != 0)
		{
			m_portrait.SetSpriteSafely(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3).GetCharacterCircleHeadIconPath());
		}
	}
}
