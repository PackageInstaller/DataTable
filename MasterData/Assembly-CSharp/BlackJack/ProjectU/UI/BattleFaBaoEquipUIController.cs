using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoEquipUIController : UIControllerBase
{
	private readonly List<BattleFaBaoPropertyUIController> m_propertyCtrlList = new List<BattleFaBaoPropertyUIController>();

	private readonly List<PropertiesId> m_propertiesIds = new List<PropertiesId>
	{
		PropertiesId.PropertiesId_HpMax_F,
		PropertiesId.PropertiesId_Attack_F,
		PropertiesId.PropertiesId_PhysicDefend_F,
		PropertiesId.PropertiesId_Spirit_F,
		PropertiesId.PropertiesId_MagicDefend_F
	};

	private readonly List<int> m_propertiesMaxValue = new List<int>();

	private BattleFaBaoItemDetailUIController m_faBaoItemDetail;

	private readonly List<BattleFaBaoItemUIController> m_faBaoItemList = new List<BattleFaBaoItemUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_blackBGButton;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_explainButton;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/TitleGroup/First", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_first;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/TitleGroup/First/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_firstNumText;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/TitleGroup/Second", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_second;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/TitleGroup/Second/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_secondNumText;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/TitleGroup/Third", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_third;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/TitleGroup/Third/NumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_thirdNumText;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/PropertyDetail/IconGroup1", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_iconGroup1;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/PropertyDetail/IconGroup2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_iconGroup2;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/PropertyDetail/IconGroup3", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_iconGroup3;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/PropertyDetail/IconGroup4", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_iconGroup4;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/PropertyDetail/IconGroup5", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_iconGroup5;

	[AutoBind("./Detail/MagicTreasurePropertyGroup/PropertyDetail/IconGroup6", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_iconGroup6;

	[AutoBind("./Detail/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_noneGroup;

	[AutoBind("./Detail/AlreadyHaveGroup/TitleGroup/InitalMagicPowerGroup/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_initPowerValueText;

	[AutoBind("./Detail/AlreadyHaveGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_content;

	[AutoBind("./Detail/AlreadyHaveGroup/ScrollView/Viewport/Content/ItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_itemPrefab;

	[AutoBind("./DescPanel", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_descPanel;

	public event Action<IFaBaoActor> EventOnEquipButtonClick;

	public event Action<IFaBaoActor> EventOnUnloadButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propertyCtrlList.Clear();
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<BattleFaBaoPropertyUIController>(m_iconGroup1));
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<BattleFaBaoPropertyUIController>(m_iconGroup2));
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<BattleFaBaoPropertyUIController>(m_iconGroup3));
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<BattleFaBaoPropertyUIController>(m_iconGroup4));
		m_propertyCtrlList.Add(GameObjectUtility.AddControllerToGameObject<BattleFaBaoPropertyUIController>(m_iconGroup5));
		m_propertiesMaxValue.Clear();
		m_propertiesMaxValue.Add(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoHpMax));
		m_propertiesMaxValue.Add(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoPhysicAttackMax));
		m_propertiesMaxValue.Add(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoPhysicDefendMax));
		m_propertiesMaxValue.Add(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoMagicAttackMax));
		m_propertiesMaxValue.Add(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FaBaoMagicDefendMax));
		m_faBaoItemDetail = GameObjectUtility.AddControllerToGameObject<BattleFaBaoItemDetailUIController>(m_descPanel);
		m_faBaoItemDetail.EventOnClose += FaBaoItemDetailPanelCloseButtonClick;
		m_faBaoItemDetail.SetButtonClickListener("m_equipButton", FaBaoItemEquipButtonClick);
		m_faBaoItemDetail.SetButtonClickListener("m_unloadButton", FaBaoItemUnloadButtonClick);
		m_itemPrefab.SetActiveSafely(p2: false);
		SetButtonClickListener("m_explainButton", null);
		SetButtonClickListener("m_blackBGButton", null);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (BattleFaBaoPropertyUIController propertyCtrl in m_propertyCtrlList)
		{
			propertyCtrl.Clear();
		}
		m_propertyCtrlList.Clear();
		if (m_faBaoItemDetail != null)
		{
			m_faBaoItemDetail.Clear();
		}
		foreach (BattleFaBaoItemUIController faBaoItem in m_faBaoItemList)
		{
			faBaoItem.Clear();
		}
		m_faBaoItemList.Clear();
		EventOnEquipButtonClick = null;
		EventOnUnloadButtonClick = null;
	}

	public void ShowAndUpdateInfo()
	{
		UpdateTitleInfo();
		UpdateFaBaoItemInfo();
		m_mainUIState.SetToUIStateExtra("Show");
	}

	public void UpdateInfo()
	{
		UpdateTitleInfo();
		UpdateFaBaoItemInfo();
	}

	public void HidePanel(Action p1)
	{
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void UpdateTitleInfo()
	{
		int p = GameStaticVar.gamePlayer._0024ixd();
		ConfigDataFaBaoCarry configDataFaBaoCarry = ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(p);
		int p2 = 0;
		if (Singleton<BattleManager>.Instance != null && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			p2 = Singleton<BattleManager>.Instance.mainBattle._0024CEd();
		}
		FaBaoFormationSetupActor faBaoFormationSetupActor = GameStaticVar.gamePlayer._0024gxd(p2);
		bool p3 = false;
		foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
		{
			bool flag = GameStaticVar.gamePlayer._0024FTD(carrySlot.SlotId);
			int num = GameStaticVar.gamePlayer._0024gTD(carrySlot.SlotId);
			int num2 = faBaoFormationSetupActor._0024BjB(carrySlot.SlotId);
			string text = $"{num2 * 100 / 10000}%";
			p3 = num2 - faBaoFormationSetupActor._0024BjB(carrySlot.SlotId, p2: false) > 0;
			switch (carrySlot.SlotId)
			{
			case 1:
				m_first.SetActiveSafely(flag);
				if (flag)
				{
					m_first.SetToUIStateExtra((num > 0) ? "Activate" : "Inactivate");
				}
				m_firstNumText.text = text;
				break;
			case 2:
				m_second.SetActiveSafely(flag);
				if (flag)
				{
					m_second.SetToUIStateExtra((num > 0) ? "Activate" : "Inactivate");
				}
				m_secondNumText.text = text;
				break;
			case 3:
				m_third.SetActiveSafely(flag);
				if (flag)
				{
					m_third.SetToUIStateExtra((num > 0) ? "Activate" : "Inactivate");
				}
				m_thirdNumText.text = text;
				break;
			}
		}
		if (faBaoFormationSetupActor != null)
		{
			m_initPowerValueText.text = $"{faBaoFormationSetupActor._0024AjB()}/{faBaoFormationSetupActor._0024bjB()}";
			for (int i = 0; i < m_propertiesIds.Count; i++)
			{
				faBaoFormationSetupActor._0024zIB(1, m_propertiesIds.get_Item(i), p3: false, out var p4);
				int num3 = (int)(long)p4;
				faBaoFormationSetupActor._0024zIB(2, m_propertiesIds.get_Item(i), p3: false, out p4);
				int num4 = (int)(long)p4;
				faBaoFormationSetupActor._0024zIB(3, m_propertiesIds.get_Item(i), p3: false, out p4);
				int num5 = (int)(long)p4;
				m_propertyCtrlList.get_Item(i).UpdateInfo(num3, num4, num5, m_propertiesMaxValue.get_Item(i));
				Fix64 fix = faBaoFormationSetupActor._0024ajB(1, m_propertiesIds.get_Item(i));
				Fix64 fix2 = faBaoFormationSetupActor._0024ajB(2, m_propertiesIds.get_Item(i));
				Fix64 fix3 = faBaoFormationSetupActor._0024ajB(3, m_propertiesIds.get_Item(i));
				int num6 = num3 * (int)(long)fix + num4 * (int)(long)fix2 + num5 * (int)(long)fix3;
				faBaoFormationSetupActor._0024ZIB(1, m_propertiesIds.get_Item(i), out var p5);
				int p6 = (int)(long)p5;
				faBaoFormationSetupActor._0024ZIB(2, m_propertiesIds.get_Item(i), out p5);
				int p7 = (int)(long)p5;
				faBaoFormationSetupActor._0024ZIB(3, m_propertiesIds.get_Item(i), out p5);
				int p8 = (int)(long)p5;
				faBaoFormationSetupActor._0024YIB(m_propertiesIds.get_Item(i), out var _);
				m_propertyCtrlList.get_Item(i).UpdateExtra(p6, p7, p8, m_propertiesMaxValue.get_Item(i) + num6, p3);
			}
		}
	}

	private void UpdateFaBaoItemInfo()
	{
		foreach (BattleFaBaoItemUIController faBaoItem in m_faBaoItemList)
		{
			faBaoItem.Hide();
		}
		IEnumerable<IFaBaoActor> enumerable = GameStaticVar.gamePlayer._0024ytD();
		int num = 0;
		foreach (IFaBaoActor item2 in enumerable)
		{
			if (num >= m_faBaoItemList.Count)
			{
				BattleFaBaoItemUIController item = GameObjectUtility.AddControllerToGameObject<BattleFaBaoItemUIController>(GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_content));
				m_faBaoItemList.Add(item);
			}
			m_faBaoItemList.get_Item(num++).UpdateInfo(item2, EventOnFaBaoItemClick);
		}
		m_noneGroup.SetActiveSafely(m_faBaoItemList.Count == 0);
	}

	private void EventOnFaBaoItemClick(IFaBaoActor p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BattleFaBaoItemUIController faBaoItem in m_faBaoItemList)
		{
			if (p1 != faBaoItem.FaBaoActor)
			{
				faBaoItem.UpdateSelectState(p1: false);
			}
		}
		if (m_faBaoItemDetail != null)
		{
			m_faBaoItemDetail.ShowAndUpdateInfo(p1);
		}
	}

	private void FaBaoItemDetailPanelCloseButtonClick()
	{
		if (m_faBaoItemDetail != null)
		{
			m_faBaoItemDetail.HidePanel();
		}
		foreach (BattleFaBaoItemUIController faBaoItem in m_faBaoItemList)
		{
			faBaoItem.UpdateSelectState(p1: false);
		}
	}

	private void FaBaoItemEquipButtonClick(UIControllerBase p1)
	{
		BattleFaBaoItemDetailUIController battleFaBaoItemDetailUIController = p1 as BattleFaBaoItemDetailUIController;
		if (battleFaBaoItemDetailUIController != null)
		{
			if (EventOnEquipButtonClick != null)
			{
				EventOnEquipButtonClick(battleFaBaoItemDetailUIController.FaBaoActor);
			}
			FaBaoItemDetailPanelCloseButtonClick();
		}
	}

	private void FaBaoItemUnloadButtonClick(UIControllerBase p1)
	{
		BattleFaBaoItemDetailUIController battleFaBaoItemDetailUIController = p1 as BattleFaBaoItemDetailUIController;
		if (battleFaBaoItemDetailUIController != null)
		{
			if (EventOnUnloadButtonClick != null)
			{
				EventOnUnloadButtonClick(battleFaBaoItemDetailUIController.FaBaoActor);
			}
			FaBaoItemDetailPanelCloseButtonClick();
		}
	}
}
