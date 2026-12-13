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
		m_propertiesMaxValue.Add(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FaBaoHpMax));
		m_propertiesMaxValue.Add(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FaBaoPhysicAttackMax));
		m_propertiesMaxValue.Add(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FaBaoPhysicDefendMax));
		m_propertiesMaxValue.Add(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FaBaoMagicAttackMax));
		m_propertiesMaxValue.Add(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_FaBaoMagicDefendMax));
		m_faBaoItemDetail = GameObjectUtility.AddControllerToGameObject<BattleFaBaoItemDetailUIController>(m_descPanel);
		m_faBaoItemDetail.EventOnClose += FaBaoItemDetailPanelCloseButtonClick;
		m_faBaoItemDetail.SetButtonClickListener("m_equipButton", FaBaoItemEquipButtonClick);
		m_faBaoItemDetail.SetButtonClickListener("m_unloadButton", FaBaoItemUnloadButtonClick);
		m_itemPrefab.SetActiveSafely(_1: false);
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

	public void HidePanel(Action _1)
	{
		m_mainUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_mainUIState.SetActiveSafely(_1: false);
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void UpdateTitleInfo()
	{
		int num = GameStaticVar.gamePlayer._0024cRd();
		ConfigDataFaBaoCarry configDataFaBaoCarry = ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(num);
		int num2 = 0;
		if (Singleton<BattleManager>.Instance != null && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			num2 = Singleton<BattleManager>.Instance.mainBattle._0024YYC();
		}
		FaBaoFormationSetupActor faBaoFormationSetupActor = GameStaticVar.gamePlayer._0024aRd(num2);
		bool flag = false;
		foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
		{
			bool flag2 = GameStaticVar.gamePlayer._0024NnD(carrySlot.SlotId);
			int num3 = GameStaticVar.gamePlayer._0024onD(carrySlot.SlotId);
			int num4 = faBaoFormationSetupActor._0024HHB(carrySlot.SlotId);
			string text = $"{num4 * 100 / 10000}%";
			flag = num4 - faBaoFormationSetupActor._0024HHB(carrySlot.SlotId, _1: false) > 0;
			switch (carrySlot.SlotId)
			{
			case 1:
				m_first.SetActiveSafely(flag2);
				if (flag2)
				{
					m_first.SetToUIStateExtra((num3 > 0) ? "Activate" : "Inactivate");
				}
				m_firstNumText.text = text;
				break;
			case 2:
				m_second.SetActiveSafely(flag2);
				if (flag2)
				{
					m_second.SetToUIStateExtra((num3 > 0) ? "Activate" : "Inactivate");
				}
				m_secondNumText.text = text;
				break;
			case 3:
				m_third.SetActiveSafely(flag2);
				if (flag2)
				{
					m_third.SetToUIStateExtra((num3 > 0) ? "Activate" : "Inactivate");
				}
				m_thirdNumText.text = text;
				break;
			}
		}
		if (faBaoFormationSetupActor != null)
		{
			m_initPowerValueText.text = $"{faBaoFormationSetupActor._0024GHB()}/{faBaoFormationSetupActor._0024hHB()}";
			for (int i = 0; i < m_propertiesIds.Count; i++)
			{
				faBaoFormationSetupActor._0024fHB(1, m_propertiesIds.get_Item(i), _1: false, out var );
				int num5 = (int)(long);
				faBaoFormationSetupActor._0024fHB(2, m_propertiesIds.get_Item(i), _1: false, out );
				int num6 = (int)(long);
				faBaoFormationSetupActor._0024fHB(3, m_propertiesIds.get_Item(i), _1: false, out );
				int num7 = (int)(long);
				m_propertyCtrlList.get_Item(i).UpdateInfo(num5, num6, num7, m_propertiesMaxValue.get_Item(i));
				Fix64 fix = faBaoFormationSetupActor._0024gHB(1, m_propertiesIds.get_Item(i));
				Fix64 fix2 = faBaoFormationSetupActor._0024gHB(2, m_propertiesIds.get_Item(i));
				Fix64 fix3 = faBaoFormationSetupActor._0024gHB(3, m_propertiesIds.get_Item(i));
				int num8 = num5 * (int)(long)fix + num6 * (int)(long)fix2 + num7 * (int)(long)fix3;
				faBaoFormationSetupActor._0024FHB(1, m_propertiesIds.get_Item(i), out var _2);
				int num9 = (int)(long)_2;
				faBaoFormationSetupActor._0024FHB(2, m_propertiesIds.get_Item(i), out _2);
				int num10 = (int)(long)_2;
				faBaoFormationSetupActor._0024FHB(3, m_propertiesIds.get_Item(i), out _2);
				int num11 = (int)(long)_2;
				faBaoFormationSetupActor._0024EHB(m_propertiesIds.get_Item(i), out var _);
				m_propertyCtrlList.get_Item(i).UpdateExtra(num9, num10, num11, m_propertiesMaxValue.get_Item(i) + num8, flag);
			}
		}
	}

	private void UpdateFaBaoItemInfo()
	{
		foreach (BattleFaBaoItemUIController faBaoItem in m_faBaoItemList)
		{
			faBaoItem.Hide();
		}
		IEnumerable<IFaBaoActor> enumerable = GameStaticVar.gamePlayer._0024gnD();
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

	private void EventOnFaBaoItemClick(IFaBaoActor _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BattleFaBaoItemUIController faBaoItem in m_faBaoItemList)
		{
			if (_1 != faBaoItem.FaBaoActor)
			{
				faBaoItem.UpdateSelectState(_1: false);
			}
		}
		if (m_faBaoItemDetail != null)
		{
			m_faBaoItemDetail.ShowAndUpdateInfo(_1);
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
			faBaoItem.UpdateSelectState(_1: false);
		}
	}

	private void FaBaoItemEquipButtonClick(UIControllerBase _1)
	{
		BattleFaBaoItemDetailUIController battleFaBaoItemDetailUIController = _1 as BattleFaBaoItemDetailUIController;
		if (battleFaBaoItemDetailUIController != null)
		{
			if (EventOnEquipButtonClick != null)
			{
				EventOnEquipButtonClick(battleFaBaoItemDetailUIController.FaBaoActor);
			}
			FaBaoItemDetailPanelCloseButtonClick();
		}
	}

	private void FaBaoItemUnloadButtonClick(UIControllerBase _1)
	{
		BattleFaBaoItemDetailUIController battleFaBaoItemDetailUIController = _1 as BattleFaBaoItemDetailUIController;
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
