using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EnchantmentSuitableCharactersUIController : UIControllerBase
{
	private CommonItemIconUIController m_iconUIcontroller;

	private List<EnchantmentScrollSuitableCharacterList> charSuitInfoList;

	public GameObjectPool<EnchantmentSuitableCharacterItemUIController> m_itemPool = new GameObjectPool<EnchantmentSuitableCharacterItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgBlackButton;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/ItemDescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_itemDescScrollView;

	[AutoBind("./Detail/ItemDescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemDescText;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./Detail/ApproachListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_approachListScrollView;

	[AutoBind("./Detail/ApproachListScrollView/Viewport/ApproachGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_approachGroup;

	[AutoBind("./Detail/ApproachListScrollView/Viewport/ApproachGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charItemPrefab;

	[AutoBind("./Detail/Tips", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tips;

	public event Action EventOnClose;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateUIController(ConfigDataItemInfo p1, ConfigDataEnchantmentScrollInfo p2)
	{
		if (p1 != null && p2 != null)
		{
			m_iconUIcontroller.SetItemInfo(p1.ItemType, p1.ID, "", p4: false);
			m_itemDescText.text = ConfigDataUtils._0024Shb(p2.DescStrKey);
			m_nameText.text = ConfigDataUtils._0024Shb(p2.NameStrKey);
			charSuitInfoList = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollSuitableCharacters(p2.ID)?.SuitableCharacterList;
			m_itemPool.Deactive();
		}
	}

	public void UpdateView()
	{
		if (charSuitInfoList == null || charSuitInfoList.Count == 0)
		{
			m_approachGroup.SetActiveSafely(p2: false);
			m_tips.SetActiveSafely(p2: true);
			return;
		}
		m_approachGroup.SetActiveSafely(p2: true);
		m_tips.SetActiveSafely(p2: false);
		for (int i = 0; i < charSuitInfoList.Count; i++)
		{
			m_itemPool.Allocate().Initialize(i, charSuitInfoList.get_Item(i));
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_iconUIcontroller = CommonItemIconUIController.CreateItemIcon(m_detail.transform, null);
		m_bgBlackButton.AddClickListener(OnClose);
		GameObjectUtility.AddControllerToGameObject<EnchantmentSuitableCharacterItemUIController>(m_charItemPrefab);
		m_itemPool.Setup(m_charItemPrefab, m_approachGroup);
		m_charItemPrefab.SetActive(value: false);
	}

	private void OnClose()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}
}
