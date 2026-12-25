using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2UIController : UIControllerBase
{
	private List<Text> m_subTextList = new List<Text>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./DownGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankButton;

	[AutoBind("./DownGroup/TeskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionButton;

	[AutoBind("./Title/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./DownGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Title/Tit", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_subTitleRoot;

	[AutoBind("./DownGroup/AssembleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./DownGroup/AssembleButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongObj;

	[AutoBind("./DownGroup/ChiYouButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chiYouButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_subTextList.Clear();
		m_subTextList.AddRange(m_subTitleRoot.GetComponentsInChildren<Text>());
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1)
	{
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(p1);
		string subTitleName = configDataCTriditionalStyleEntryInfo.SubTitleName;
		for (int i = 0; i < m_subTextList.Count; i++)
		{
			m_subTextList.get_Item(i).SetTextSafely((i < subTitleName.Length) ? subTitleName.get_Chars(i).ToString() : string.Empty);
		}
		if (m_chuanGongObj != null)
		{
			m_chuanGongObj.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(OperationalActivityType.OperationalActivityType_CTriditionalStyle, configDataCTriditionalStyleEntryInfo.ActivityID));
		}
	}
}
