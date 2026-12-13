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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(ConfigDataItemInfo _1, int _1)
	{
		m_leftCountText.text = _1.ToString();
		if (_1 != null)
		{
			RepeatedField<int> funParams = _1.FunParams;
			int num = 1;
			if (funParams.Count > 1)
			{
				num = funParams.get_Item(1);
			}
			m_addCountText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TimeTip), num.ToString());
			StringTableId stringTableId = ((funParams.Count > 0 && funParams.get_Item(0) == 1) ? StringTableId.StringTableId_JiuRuTowerMainTowerTip : StringTableId.StringTableId_JiuRuTowerPropertyTowerTip);
			m_towerTypeText.text = $"{ConfigDataUtils._0024KGb(stringTableId)}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_SweepTip)}";
			UIUtility.SetItemIcon(m_itemImage, _1.ID, _1.ItemType);
		}
	}
}
