using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerAddChallengeTimeUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/SurplusGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftCountText;

	[AutoBind("./Detail/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addCountText;

	[AutoBind("./Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useButton;

	[AutoBind("./Detail/Button/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImage;

	[AutoBind("./Detail/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_towerTypeText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ConfigDataItemInfo p1, int p2)
	{
		m_leftCountText.text = p2.ToString();
		if (p1 != null)
		{
			RepeatedField<int> funParams = p1.FunParams;
			int num = 1;
			if (funParams.Count > 1)
			{
				num = funParams.get_Item(1);
			}
			m_addCountText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TimeTip), num.ToString());
			StringTableId p3 = ((funParams.Count > 0 && funParams.get_Item(0) == 1) ? StringTableId.StringTableId_JiuRuTowerMainTowerTip : StringTableId.StringTableId_JiuRuTowerPropertyTowerTip);
			m_towerTypeText.text = $"{ConfigDataUtils._0024thb(p3)}{ConfigDataUtils._0024thb(StringTableId.StringTableId_SweepTip)}";
			UIUtility.SetItemIcon(m_itemImage, p1.ID, p1.ItemType);
		}
	}
}
