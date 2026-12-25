using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameEnterItemDescUIController : UIControllerBase
{
	public Action<BagItem, bool> OnItemSel;

	private BagItem m_curBagItem;

	private bool m_isSel;

	private ConfigDataTearlessGateItemInfo ConfGateItem;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGImages/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./LeftGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./LeftGroup/FontImage_Level", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fontImage_Level;

	[AutoBind("./RightGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelButton;

	[AutoBind("./StateSwitch", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateSwitch;

	[AutoBind("./LeftGroup/OccupationGroup/OccupationImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_occupationImage;

	[AutoBind("./LeftGroup/OccupationGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_occupationGroup;

	public void ShowView(BagItem p1, bool p2)
	{
		m_curBagItem = p1;
		ConfGateItem = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1.m_itemId);
		m_isSel = p2;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
		m_confirmButton.onClick.AddListener(OnConfirmCb);
		m_cancelButton.onClick.AddListener(OnCancelCb);
	}

	private void ShowInternal()
	{
		m_panelState.SetToUIStateExtra("Show");
		m_nameText.text = ConfigDataUtils._0024Shb(m_curBagItem.ItemConfig.ItemNameStrKey);
		m_descText.text = FlopGameUtils.GetArtifactDesc(m_curBagItem.m_itemId);
		m_itemCtrl.SetItemInfo(m_curBagItem);
		UIUtility.SetRareImg(m_fontImage_Level, m_curBagItem.ItemConfig.Rarity);
		m_confirmButton.SetActiveSafely(!m_isSel);
		m_cancelButton.SetActiveSafely(m_isSel);
		m_occupationGroup.SetActiveSafely(p2: false);
		if (!string.IsNullOrEmpty(ConfGateItem.Functionicon))
		{
			m_occupationGroup.SetActiveSafely(p2: true);
			m_occupationImage.sprite = AssetUtility.GetSprite(ConfGateItem.Functionicon);
		}
	}

	private void Hide()
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
		});
	}

	private void OnConfirmCb()
	{
		if (OnItemSel != null)
		{
			OnItemSel(m_curBagItem, arg2: true);
		}
		Hide();
	}

	private void OnCancelCb()
	{
		if (OnItemSel != null)
		{
			OnItemSel(m_curBagItem, arg2: false);
		}
		Hide();
	}
}
