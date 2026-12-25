using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChangeSetReminderUIController : UIControllerBase
{
	private GameObjectPool<CharItemPairCtrl> m_pairPool = new GameObjectPool<CharItemPairCtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./QuitBtn", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_quitBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	[AutoBind("./Detail/MainRoot/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Detail/MainRoot/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_content;

	[AutoBind("./Detail/MainRoot/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemTemplate;

	[AutoBind("./Detail/PromptToggle", AutoBindAttribute.InitState.NotInit, false)]
	private CommonStateToggleUIController m_promptToggle;

	[AutoBind("./Detail/ButtonGroup/CoveredButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_coveredButton;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_confirmButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pairPool.Setup(m_itemTemplate, m_content);
		m_itemTemplate.SetActiveSafely(p2: false);
		m_promptToggle.Initlize();
		m_promptToggle.actionOnToggleChanged = OnToggleChanged;
	}

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_state, p1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(Dictionary<int, int> p1)
	{
		m_pairPool.Deactive();
		foreach (KeyValuePair<int, int> item in p1)
		{
			m_pairPool.Allocate().UpdateView(item.Value, item.Key);
		}
		m_titleText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_JewelryPlanApplyNoticeTip1);
		m_promptToggle.SetToggle(p1: false, p2: true);
	}

	private void OnToggleChanged(bool p1)
	{
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.EnchantmentInLayInApplyEnchantmentSet, !p1);
	}
}
