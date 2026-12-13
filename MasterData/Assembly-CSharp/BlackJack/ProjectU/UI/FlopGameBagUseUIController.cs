using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameBagUseUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/ButtonGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_useButton;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	[AutoBind("./Detail/MiddleGroup/AlreadyHaveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_alreadyHaveGroup;

	[AutoBind("./Detail/MiddleGroup/AlreadyHaveGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./Detail/Characteristic/ScrollRect/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/MiddleGroup/Itemdummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemdummy;

	[AutoBind("./Detail/MiddleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public BagItem BagItem { get; private set; }

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView(BagItem _1)
	{
		BagItem = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemdummy.transform, null, _1: false);
	}

	private void ShowInternal()
	{
		m_nameText.text = ConfigDataUtils._0024kGb(BagItem.ItemConfig.ItemNameStrKey);
		m_descText.text = FlopGameUtils.GetArtifactDesc(BagItem.m_itemId);
		m_numText.text = BagItem.m_count.ToString();
		m_itemCtrl.SetItemInfo(BagItem, _1: false, CharacterDetailDataType.Normal);
	}
}
