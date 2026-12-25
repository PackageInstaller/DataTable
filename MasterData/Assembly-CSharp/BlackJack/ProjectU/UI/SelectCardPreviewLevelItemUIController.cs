using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SelectCardPreviewLevelItemUIController : UIControllerBase
{
	private readonly List<CommonItemIconUIController> m_itemCtrl = new List<CommonItemIconUIController>();

	private readonly List<CommonUIStateController> m_itemStateCtrl = new List<CommonUIStateController>();

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./ExchangValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementRoot;

	[AutoBind("./ExchangValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementCount;

	[AutoBind("./ExchangIconGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy1;

	[AutoBind("./ExchangIconGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy2;

	[AutoBind("./ExchangIconGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy3;

	[AutoBind("./ButtonButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_combatButton;

	[AutoBind("./ExchangValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achievementButton;

	public ConfigDataPreviewLevelInfo LevelInfo { get; private set; }

	public int CardPoolId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl.Add(UIUtility.AttachCommonItemIconCtrl(m_itemDummy1, p2: true, p3: false));
		m_itemCtrl.Add(UIUtility.AttachCommonItemIconCtrl(m_itemDummy2, p2: true, p3: false));
		m_itemCtrl.Add(UIUtility.AttachCommonItemIconCtrl(m_itemDummy3, p2: true, p3: false));
		m_itemStateCtrl.Add(m_itemDummy1.GetComponent<CommonUIStateController>());
		m_itemStateCtrl.Add(m_itemDummy2.GetComponent<CommonUIStateController>());
		m_itemStateCtrl.Add(m_itemDummy3.GetComponent<CommonUIStateController>());
	}

	public void UpdateView(int p1, ConfigDataPreviewLevelInfo p2)
	{
		CardPoolId = p1;
		LevelInfo = p2;
		if (LevelInfo == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2.CharacterId);
		if (configDataCharacterInfo != null)
		{
			m_nameText.text = configDataCharacterInfo.Name;
			m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		}
		int p3 = 0;
		int p4 = 0;
		PreviewLevelUIUtility.GetPreviewLevelAchievementCount(p2, out p3, out p4);
		m_achievementRoot.SetActiveSafely(p3 > 0);
		m_achievementCount.text = p4 + "/" + p3;
		bool flag = GameStaticVar.gamePlayer._0024Ode(p2.ID);
		CommonLogicUtil.ConvertDropIdToBagItemBase(p2.FirstDropId, out var p5);
		for (int i = 0; i < m_itemCtrl.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemCtrl.get_Item(i);
			CommonUIStateController commonUIStateController = m_itemStateCtrl.get_Item(i);
			if (i < p5.Count)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p5.get_Item(i));
				commonUIStateController.SetToUIStateExtra(flag ? "Obtain" : "Item");
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
				commonUIStateController.SetToUIStateExtra("Empty");
			}
		}
	}
}
