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
		m_itemCtrl.Add(UIUtility.AttachCommonItemIconCtrl(m_itemDummy1, true, false));
		m_itemCtrl.Add(UIUtility.AttachCommonItemIconCtrl(m_itemDummy2, true, false));
		m_itemCtrl.Add(UIUtility.AttachCommonItemIconCtrl(m_itemDummy3, true, false));
		m_itemStateCtrl.Add(m_itemDummy1.GetComponent<CommonUIStateController>());
		m_itemStateCtrl.Add(m_itemDummy2.GetComponent<CommonUIStateController>());
		m_itemStateCtrl.Add(m_itemDummy3.GetComponent<CommonUIStateController>());
	}

	public void UpdateView(int _1, ConfigDataPreviewLevelInfo _1)
	{
		CardPoolId = _1;
		LevelInfo = _1;
		if (LevelInfo == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharacterId);
		if (configDataCharacterInfo != null)
		{
			m_nameText.text = configDataCharacterInfo.Name;
			m_headIcon.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		}
		int _2 = 0;
		int _3 = 0;
		PreviewLevelUIUtility.GetPreviewLevelAchievementCount(_1, out _2, out _3);
		m_achievementRoot.SetActiveSafely(_2 > 0);
		m_achievementCount.text = _3 + "/" + _2;
		bool flag = GameStaticVar.gamePlayer._0024vWD(_1.ID);
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.FirstDropId, out var _4);
		for (int i = 0; i < m_itemCtrl.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemCtrl.get_Item(i);
			CommonUIStateController commonUIStateController = m_itemStateCtrl.get_Item(i);
			if (i < _4.Count)
			{
				commonItemIconUIController.SetActiveSafely(_1: true);
				commonItemIconUIController.SetItemInfo(_4.get_Item(i));
				commonUIStateController.SetToUIStateExtra(flag ? "Obtain" : "Item");
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(_1: false);
				commonUIStateController.SetToUIStateExtra("Empty");
			}
		}
	}
}
