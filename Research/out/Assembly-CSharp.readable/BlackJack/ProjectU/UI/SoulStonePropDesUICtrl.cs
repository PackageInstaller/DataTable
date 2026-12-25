using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Common;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStonePropDesUICtrl : UIControllerBase
{
	public enum eBottomState
	{
		None,
		Equip,
		Plan,
		Merge
	}

	private UIItemList<PropertyItemCtrl> m_PropItems = new UIItemList<PropertyItemCtrl>();

	public Action<SoulItemInfo> EventOnForgeCb;

	public Action<SoulItemInfo> EventOnRefineCb;

	public Action EventOnChangeCb;

	public Action EventOnSoulUnloadCb;

	public Action EventOnSoulInsertCb;

	public Action<int> EventOnLabelCb;

	public SoulDesIconUIController m_soulstoneItemCtrl;

	public SoulItemInfo m_curItemInfo;

	public IStaticActor m_curActor;

	public Color m_forbidJobClr = Color.red;

	public UIItemList<GetWayItem> m_getWayItems = new UIItemList<GetWayItem>();

	private string m_strDesFmt;

	public GameObjectPool<SoulStoneLabelIconUICtrl> m_iconPool = new GameObjectPool<SoulStoneLabelIconUICtrl>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./PlanText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_planText;

	[AutoBind("./PlanText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPlan;

	[AutoBind("./EquipText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipText;

	[AutoBind("./EquipText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equipTxt;

	[AutoBind("./SoulStoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goLimit;

	[AutoBind("./SoulStoneGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockstate;

	[AutoBind("./SoulStoneGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lockbtn;

	[AutoBind("./SoulStoneGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_refusestate;

	[AutoBind("./SoulStoneGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refusebtn;

	[AutoBind("./TopGorup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TopGorup/SoulIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummyObj;

	[AutoBind("./EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gojobState;

	[AutoBind("./EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_jobState;

	[AutoBind("./EquipGroup/LimitGroup/BGImages", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_jobBGRoot;

	[AutoBind("./EquipGroup/LimitGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_jobIconRoot;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_butonGroup;

	[AutoBind("./ButtonGroup/SoulForgeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_forgeButton;

	[AutoBind("./ButtonGroup/CondensedButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_condensedButton;

	[AutoBind("./ButtonGroup/SoulForgeButton/ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrowImage;

	[AutoBind("./ButtonGroup/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeButton;

	[AutoBind("./ButtonGroup/ChangeButton/Posstate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeButtonState;

	[AutoBind("./ButtonGroup/RemoveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unloadButton;

	[AutoBind("./ButtonGroup/RemoveButton/Posstate1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_removeButtonState;

	[AutoBind("./ButtonGroup/SetInButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_insertButton;

	[AutoBind("./ButtonGroup/PutInButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_putButton;

	[AutoBind("./InfoListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_propScrollRect;

	[AutoBind("./InfoListScrollView/Viewport/Content/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propDescObj;

	[AutoBind("./InfoListScrollView/Viewport/Content/PropertyGroup/PropItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propItem;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitRoot;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/Desc", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suitState;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/Desc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitStateActiveObj;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitActiveText;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/InfoItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitItem1;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/InfoItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suitItem1State;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/InfoItem1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitText1;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/InfoItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitItem2;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/InfoItem2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_suitItem2State;

	[AutoBind("./InfoListScrollView/Viewport/Content/DescGroup/InfoItem2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_suitText2;

	[AutoBind("./InfoListScrollView/Viewport/Content/GainWayGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGetWay;

	[AutoBind("./InfoListScrollView/Viewport/Content/GainWayGroup/InfoItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGetWayItemProtype;

	[AutoBind("./SoulMark/SoulGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulGroup;

	[AutoBind("./SoulMark/SoulGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_icon;

	public void ShowSoulView(WeaponInfo p1, int p2, CharacterDetailDataType p3, bool p4, bool p5, bool p6)
	{
		WeaponSlotStatus p7 = WeaponSlotStatus.Inlayed;
		SoulItemInfo soulItemInfoBySlotIndex = CharacterUtil.GetSoulItemInfoBySlotIndex(p1, p2, p3, ref p7);
		UpdateSoulBasicInfo(soulItemInfoBySlotIndex);
		UpdateLockState(soulItemInfoBySlotIndex);
		ShowSuitProp(p1, p2, p3);
		UpdateGetWay();
		m_panelState.SetToUIStateExtra("Normal");
		UpdateLabel(soulItemInfoBySlotIndex);
		m_unloadButton.SetActiveSafely(p4);
		m_removeButtonState.SetToUIStateExtra("Right");
		m_changeButtonState.SetToUIStateExtra("Right");
		m_changeButton.SetActiveSafely(p6);
		m_forgeButton.SetActiveSafely(p5);
		m_condensedButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
		if (p5)
		{
			UpdateForgeBtnState(p3);
		}
		m_insertButton.SetActiveSafely(p2: false);
	}

	public void ShowSoulView(WeaponInstanceInfo p1, int p2)
	{
		SoulItemInfo p3 = p1.SoulItemInfos[p2];
		UpdateSoulBasicInfo(p3);
		m_lockstate.SetActiveSafely(p2: false);
		UpdateLabel(p3, p2: false);
		m_refusestate.SetActiveSafely(p2: false);
		ShowSuitProp(p1, p2);
		UpdateGetWay();
		m_panelState.SetToUIStateExtra("Normal");
		m_unloadButton.SetActiveSafely(p2: false);
		m_changeButton.SetActiveSafely(p2: false);
		m_forgeButton.SetActiveSafely(p2: false);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
	}

	public void ShowSoulViewInsert(WeaponInfo p1, int p2, CharacterDetailDataType p3 = CharacterDetailDataType.Normal)
	{
		if (p1 == null)
		{
			Debug.LogError("SoulStonePropDesUICtrl::ShowSoulViewInsert  weaponInfo==null");
			return;
		}
		m_panelState.SetToUIStateExtra("NoButton");
		m_unloadButton.SetActiveSafely(p2: false);
		m_changeButton.SetActiveSafely(p2: false);
		m_forgeButton.SetActiveSafely(p2: false);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
		WeaponSlotStatus p4 = WeaponSlotStatus.Inlayed;
		SoulItemInfo soulItemInfoBySlotIndex = CharacterUtil.GetSoulItemInfoBySlotIndex(p1, p2, p3, ref p4);
		if (soulItemInfoBySlotIndex != null)
		{
			UpdateSoulBasicInfo(soulItemInfoBySlotIndex, (p4 == WeaponSlotStatus.Inlayed) ? eBottomState.Equip : eBottomState.None);
			UpdateLockState(soulItemInfoBySlotIndex);
			ShowSuitProp(p1, p2, p3);
			UpdateLabel(soulItemInfoBySlotIndex);
			UpdateGetWay();
		}
	}

	public void ShowSoulViewInsertCampare(WeaponInfo p1, int p2, CharacterDetailDataType p3, SoulItemInfo p4)
	{
		m_butonGroup.SetActiveSafely(p2: false);
		UpdateSoulBasicInfo(p4);
		UpdateLockState(p4);
		ShowSuitProp(p1, p2, p3, p4);
		UpdateGetWay();
		UpdateLabel(p4);
		m_panelState.SetToUIStateExtra("Normal");
		m_unloadButton.SetActiveSafely(p2: false);
		m_changeButton.SetActiveSafely(p2: true);
		m_changeButtonState.SetToUIStateExtra("Right");
		m_forgeButton.SetActiveSafely(p2: true);
		UpdateForgeBtnState(p3);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
	}

	public void ShowSoulViewInPlan(SoulPlanInfo p1, int p2, SoulItemInfo p3, bool p4)
	{
		m_butonGroup.SetActiveSafely(p2: false);
		UpdateSoulBasicInfo(p3, (!p4) ? eBottomState.Plan : eBottomState.None);
		UpdateLockState(p3);
		ShowSuitPropInPlan(p1, p2, p3);
		UpdateGetWay();
		UpdateLabel(p3);
		m_panelState.SetToUIStateExtra(p4 ? "Normal" : "NoButton");
		m_unloadButton.SetActiveSafely(p4);
		m_removeButtonState.SetToUIStateExtra("Middle");
		m_changeButton.SetActiveSafely(p2: false);
		m_forgeButton.SetActiveSafely(p2: false);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
	}

	public void ShowSoulViewWillInPlan(SoulPlanInfo p1, int p2, SoulItemInfo p3, bool p4)
	{
		m_butonGroup.SetActiveSafely(p2: false);
		UpdateSoulBasicInfo(p3);
		UpdateLockState(p3);
		ShowSuitPropInPlan(p1, p2, p3);
		UpdateGetWay();
		UpdateLabel(p3);
		m_panelState.SetToUIStateExtra(p4 ? "Normal" : "NoButton");
		m_unloadButton.SetActiveSafely(p2: false);
		m_changeButtonState.SetToUIStateExtra("Middle");
		m_changeButton.SetActiveSafely(p4);
		m_forgeButton.SetActiveSafely(p2: false);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
	}

	private void UpdateForgeBtnState(CharacterDetailDataType p1)
	{
		SoulIntensifyUITask.UpdateSoulLvLimit();
		if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024dVD(GameFunctionType.GameFunctionType_SoulStarUp, out var _) || p1 != CharacterDetailDataType.Normal)
		{
			CommonUIStateController component = m_forgeButton.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra("Grey");
			}
			m_forgeButton.interactable = p1 == CharacterDetailDataType.Normal;
			return;
		}
		CommonUIStateController component2 = m_forgeButton.GetComponent<CommonUIStateController>();
		if (component2 != null)
		{
			component2.SetToUIStateExtra("Normal");
		}
		m_arrowImage.SetActiveSafely(SoulIntensifyUITask.IsShowUpgrade(m_curItemInfo));
		m_forgeButton.interactable = true;
	}

	public void ShowSoulTipDesc(SoulItemInfo p1, bool p2, bool p3 = true)
	{
		m_butonGroup.SetActiveSafely(p2: false);
		m_refusestate.SetActiveSafely(p2: false);
		m_lockstate.SetActiveSafely(p2: false);
		if (p3)
		{
			UpdateLabel(p1, p2: false);
		}
		m_panelState.SetToUIStateExtra("NoButton");
		bool p4 = false;
		if (p1.AdvanceProperties == null || p1.AdvanceProperties.Count == 0)
		{
			p4 = true;
		}
		else if (p2)
		{
			UpdateLockState(p1);
			UpdateLabel(p1);
		}
		UpdateSoulBasicInfo(p1, eBottomState.None, p4);
		ShowMaxSuitProp(p1);
		UpdateGetWay();
		m_unloadButton.SetActiveSafely(p2: false);
		m_changeButton.SetActiveSafely(p2: false);
		m_forgeButton.SetActiveSafely(p2: false);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
	}

	public void ShowSoulTipsInArrange(SoulItemInfo p1)
	{
		m_butonGroup.SetActiveSafely(p2: false);
		m_refusestate.SetActiveSafely(p2: false);
		m_lockstate.SetActiveSafely(p2: false);
		UpdateLabel(p1, p2: false);
		m_panelState.SetToUIStateExtra("Normal");
		bool p2 = false;
		if (p1.AdvanceProperties == null || p1.AdvanceProperties.Count == 0)
		{
			p2 = true;
		}
		else
		{
			UpdateLockState(p1);
			UpdateLabel(p1);
		}
		UpdateSoulBasicInfo(p1, eBottomState.None, p2);
		ShowMaxSuitProp(p1);
		UpdateGetWay();
		m_unloadButton.SetActiveSafely(p2: false);
		m_changeButton.SetActiveSafely(p2: false);
		m_forgeButton.SetActiveSafely(p2: true);
		UpdateForgeBtnState(CharacterDetailDataType.Normal);
		m_condensedButton.SetActiveSafely(CharacterUIUtility.IsSoulRefineOpen());
		m_insertButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
	}

	public void ShowSoulWeaponDesc(WeaponInfo p1, int p2, CharacterDetailDataType p3, SoulItemInfo p4)
	{
		UpdateSoulBasicInfo(p4);
		UpdateLockState(p4);
		UpdateLabel(p4);
		ShowSuitProp(p1, p2, p3, p4);
		UpdateGetWay();
		m_panelState.SetToUIStateExtra("Normal");
		m_unloadButton.SetActiveSafely(p2: false);
		m_changeButton.SetActiveSafely(p2: false);
		m_forgeButton.SetActiveSafely(p2: true);
		UpdateForgeBtnState(p3);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: true);
		m_putButton.SetActiveSafely(p2: false);
	}

	public void ShowSoulTipDescMergeLeft(SoulItemInfo p1, bool p2)
	{
		m_butonGroup.SetActiveSafely(p2: false);
		m_refusestate.SetActiveSafely(p2: false);
		m_lockstate.SetActiveSafely(p2: false);
		UpdateLabel(p1);
		m_panelState.SetToUIStateExtra("Normal");
		bool p3 = false;
		if (p1.AdvanceProperties == null || p1.AdvanceProperties.Count == 0)
		{
			p3 = true;
		}
		else
		{
			UpdateLockState(p1);
		}
		UpdateSoulBasicInfo(p1, eBottomState.None, p3);
		ShowMaxSuitProp(p1);
		UpdateGetWay();
		m_unloadButton.SetActiveSafely(p2: false);
		m_forgeButton.SetActiveSafely(p2: false);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: false);
		if (!p2)
		{
			m_changeButton.SetActiveSafely(p2: false);
			m_changeButtonState.SetToUIStateExtra("Middle");
			m_putButton.SetActiveSafely(p2: true);
		}
		else
		{
			m_changeButton.SetActiveSafely(p2: true);
			m_putButton.SetActiveSafely(p2: false);
		}
	}

	public void ShowSoulTipDescMergeRight(SoulItemInfo p1, bool p2)
	{
		m_butonGroup.SetActiveSafely(p2: false);
		m_panelState.SetToUIStateExtra("Normal");
		m_refusestate.SetActiveSafely(p2: false);
		m_lockstate.SetActiveSafely(p2: false);
		UpdateLabel(p1);
		bool p3 = false;
		if (p1.AdvanceProperties == null || p1.AdvanceProperties.Count == 0)
		{
			p3 = true;
		}
		UpdateSoulBasicInfo(p1, p2 ? eBottomState.Merge : eBottomState.None, p3);
		ShowMaxSuitProp(p1);
		UpdateGetWay();
		m_unloadButton.SetActiveSafely(!p2);
		m_forgeButton.SetActiveSafely(p2: false);
		m_condensedButton.SetActiveSafely(p2: false);
		m_insertButton.SetActiveSafely(p2: false);
		m_putButton.SetActiveSafely(p2: false);
		m_changeButton.SetActiveSafely(p2: false);
		if (!p2)
		{
			m_removeButtonState.SetToUIStateExtra("Middle");
		}
	}

	private void UpdateLockState(SoulItemInfo p1)
	{
		if (p1 == null)
		{
			Debug.LogError("SoulStonePropDesUICtrl::UpdateLockState  slotInfos==null");
			return;
		}
		m_lockstate.SetActiveSafely(p2: true);
		m_lockstate.SetToUIStateExtra(p1.IsLocked ? "Lock" : "Unlock");
		bool flag = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ajD(p1.InstanceId) > 0;
		bool flag2 = !p1.IsLocked && !flag;
		m_refusestate.gameObject.SetActiveSafely(flag2);
		if (flag2)
		{
			m_refusestate.SetToUIStateExtra(p1.PreDiscard ? "Lock" : "Unlock");
		}
	}

	public void UpdateJobBar(SoulItemInfo p1)
	{
		m_gojobState.SetActiveSafely(p2: false);
	}

	private void UpdateBaseProperty(SoulItemInfo p1, bool p2)
	{
		ConfigDataItemInfo souItemData = p1.ItemConfig;
		m_propDescObj.SetActiveSafely(p2: true);
		m_PropItems.ClearItem();
		RepeatedField<CommonPropertyInfo> baseProperties = p1.Config.BaseProperties;
		Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(p1.Config.BaseGrowGroupId);
		int key = p1.Level;
		if (p2)
		{
			key = dictionary.Values.Count;
		}
		ConfigDataSoulPropertyGrowInfo configDataSoulPropertyGrowInfo = null;
		if (dictionary.ContainsKey(key))
		{
			configDataSoulPropertyGrowInfo = dictionary.get_Item(p1.Level);
		}
		for (int i = 0; i < baseProperties.Count; i++)
		{
			PropertyItemCtrl propertyItemCtrl = m_PropItems.CreateItem();
			Fix64 p3 = Fix64.One;
			if (configDataSoulPropertyGrowInfo != null)
			{
				p3 = (Fix64)configDataSoulPropertyGrowInfo.GrowCoefficient / Formula.Fix64_100;
			}
			propertyItemCtrl.ShowProp(baseProperties.get_Item(i), p3, p3: true, p4: true);
		}
		Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(p1.Level);
		IOrderedEnumerable<KeyValuePair<int, ConfigDataSoulLevelInfo>> source = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair4) => keyValuePair4.Key);
		if (configDataSoulLevelInfo != null)
		{
			if (p1.AdvanceProperties.Count > 0)
			{
				int i2;
				for (i2 = 0; i2 < p1.AdvanceProperties.Count; i2++)
				{
					PropertyItemCtrl propertyItemCtrl2 = m_PropItems.CreateItem();
					CommonPropertyInfo commonPropertyInfo = p1.AdvanceProperties.get_Item(i2);
					KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = source.FirstOrDefault((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair4) => keyValuePair4.Value.UnlockCount > i2);
					int p4 = GameStaticVar.gamePlayer._0024DjD(p1, (int)commonPropertyInfo.Id);
					if (keyValuePair.Value != null)
					{
						propertyItemCtrl2.ShowProp(commonPropertyInfo, Fix64.One, i2 < configDataSoulLevelInfo.UnlockCount, p4: true, keyValuePair.Value.ID, 0, p4);
					}
					else
					{
						propertyItemCtrl2.ShowProp(commonPropertyInfo, Fix64.One, i2 < configDataSoulLevelInfo.UnlockCount, p4: true);
					}
				}
			}
			else
			{
				KeyValuePair<int, ConfigDataSoulRarityInfo> keyValuePair2 = ConfigDataLoader.Instance.GetAllConfigDataSoulRarityInfo().FirstOrDefault((KeyValuePair<int, ConfigDataSoulRarityInfo> keyValuePair4) => keyValuePair4.Value.Rarity == souItemData.Rarity);
				if (keyValuePair2.Value != null)
				{
					int i3;
					for (i3 = 0; i3 < keyValuePair2.Value.Count; i3++)
					{
						PropertyItemCtrl propertyItemCtrl3 = m_PropItems.CreateItem();
						KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair3 = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair4) => keyValuePair4.Key).First((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair4) => keyValuePair4.Value.UnlockCount > i3);
						if (keyValuePair3.Value != null)
						{
							propertyItemCtrl3.ShowUnKnownProp(keyValuePair3.Value.ID);
						}
					}
				}
			}
		}
		m_propScrollRect.verticalNormalizedPosition = 1f;
	}

	private void UpdateSoulBasicInfo(SoulItemInfo p1, eBottomState p2 = eBottomState.None, bool p3 = false)
	{
		if (p1 == null)
		{
			Debug.LogWarning("SoulStonePropDesUICtrl::UpdateSoulBasicInfo soulItemInfo == null");
			return;
		}
		ConfigDataItemInfo itemConfig = p1.ItemConfig;
		m_soulstoneItemCtrl.ShowInfo(p1);
		m_curItemInfo = p1;
		m_nameText.text = ConfigDataUtils._0024Shb(itemConfig.ItemNameStrKey);
		m_equipText.SetActiveSafely(p2 == eBottomState.Equip);
		m_planText.SetActiveSafely(p2 == eBottomState.Merge || p2 == eBottomState.Plan);
		if (m_equipText.activeSelf)
		{
			m_equipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulInEquip);
		}
		else if (p3)
		{
			m_equipTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPreviewMaxLv);
		}
		else
		{
			m_equipTxt.text = "";
		}
		switch (p2)
		{
		case eBottomState.Plan:
			m_txtPlan.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulPlanUI1);
			break;
		case eBottomState.Merge:
			m_txtPlan.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulMergeUI1);
			break;
		}
		UpdateJobBar(p1);
		UpdateBaseProperty(p1, p3);
	}

	public void ShowMaxSuitProp(SoulItemInfo p1)
	{
		_ = GameManager.Instance.PlayerContext;
		m_suitRoot.SetActiveSafely(p2: false);
		m_suitItem1.SetActiveSafely(p2: false);
		m_suitItem2.SetActiveSafely(p2: false);
		m_suitActiveText.text = "";
		m_suitText1.text = "";
		m_suitText2.text = "";
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_itemId) == null)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSoulSuitInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulSuitInfo())
		{
			if (item.Value.Group == p1.Config.SuitGroupId)
			{
				num = item.Key;
				break;
			}
		}
		if (num > 0)
		{
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(num);
			ShowSuitData(configDataSoulSuitInfo, 0);
		}
	}

	public void ShowSuitProp(WeaponInfo p1, int p2, CharacterDetailDataType p3, SoulItemInfo p4 = null)
	{
		_ = GameManager.Instance.PlayerContext;
		KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = CustomizedCharacterUIUtility.GetStaticActor(p3, p1.CharacterId)._0024iNd();
		SoulItemInfo p5 = ((p4 != null) ? p4 : array[p2].Value);
		int p6 = 0;
		m_suitRoot.SetActiveSafely(p2: false);
		m_suitItem1.SetActiveSafely(p2: false);
		m_suitItem2.SetActiveSafely(p2: false);
		m_suitActiveText.text = "";
		m_suitText1.text = "";
		m_suitText2.text = "";
		List<SoulItemInfo> list = array.Select((KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair) => keyValuePair.Value).ToList();
		if (p4 != null)
		{
			list.set_Item(p2, p4);
		}
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(list, p5, ref p6);
		if (soulSuitProp > 0)
		{
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
			ShowSuitData(configDataSoulSuitInfo, p6);
		}
	}

	public void ShowSuitProp(WeaponInstanceInfo p1, int p2)
	{
		SoulItemInfo p3 = p1.SoulItemInfos[p2];
		int p4 = 0;
		m_suitRoot.SetActiveSafely(p2: false);
		m_suitItem1.SetActiveSafely(p2: false);
		m_suitItem2.SetActiveSafely(p2: false);
		m_suitActiveText.text = "";
		m_suitText1.text = "";
		m_suitText2.text = "";
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(p1.SoulItemInfos.ToList(), p3, ref p4);
		if (soulSuitProp > 0)
		{
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
			ShowSuitData(configDataSoulSuitInfo, p4);
		}
	}

	public void ShowSuitPropInPlan(SoulPlanInfo p1, int p2, SoulItemInfo p3 = null)
	{
		_ = GameManager.Instance.PlayerContext;
		List<SoulItemInfo> list = SoulUIUtil.ConvertSoulPlanToItems(p1);
		SoulItemInfo p4 = ((p3 != null) ? p3 : list.get_Item(p2));
		int p5 = 0;
		m_suitRoot.SetActiveSafely(p2: false);
		m_suitItem1.SetActiveSafely(p2: false);
		m_suitItem2.SetActiveSafely(p2: false);
		m_suitActiveText.text = "";
		m_suitText1.text = "";
		m_suitText2.text = "";
		if (p3 != null)
		{
			list.set_Item(p2, p3);
		}
		int soulSuitProp = SoulUIUtil.GetSoulSuitProp(list, p4, ref p5);
		if (soulSuitProp > 0)
		{
			ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulSuitProp);
			ShowSuitData(configDataSoulSuitInfo, p5);
		}
	}

	private void ShowSuitData(ConfigDataSoulSuitInfo p1, int p2)
	{
		if (p1 != null)
		{
			m_suitRoot.SetActiveSafely(p2: true);
			m_suitItem1.SetActiveSafely(p2: true);
			if (p2 <= 1)
			{
				m_suitStateActiveObj.SetActiveSafely(p2: false);
			}
			else
			{
				m_suitStateActiveObj.SetActiveSafely(p2: true);
				m_suitActiveText.gameObject.SetActiveSafely(p2: false);
			}
			SoulUIUtil.ShowSuitText(m_suitItem1State, m_suitText1, ConfigDataUtils._0024Shb(p1.TweDesStrKey), p2 >= 2);
			SoulUIUtil.ShowSuitText(m_suitItem2State, m_suitText2, ConfigDataUtils._0024Shb(p1.ThreeDesStrKey), p2 >= 3);
		}
		else
		{
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_DidNotFillIn);
			Text suitText = m_suitText1;
			string text2 = (m_suitText2.text = text + " ");
			suitText.text = text2;
		}
	}

	public void UpdateGetWay()
	{
		m_getWayItems.ClearItem();
		if (m_curItemInfo.ItemConfig.GetPathList.Count > 0)
		{
			m_goGetWay.SetActiveSafely(p2: true);
			for (int i = 0; i < m_curItemInfo.ItemConfig.GetPathList.Count; i++)
			{
				GetWayItem getWayItem = m_getWayItems.CreateItem();
				GetPathData p = m_curItemInfo.ItemConfig.GetPathList.get_Item(i);
				getWayItem.Show(p);
			}
		}
		else
		{
			m_goGetWay.SetActiveSafely(p2: false);
		}
	}

	private void UpdateLabel(SoulItemInfo p1, bool p2 = true)
	{
		m_soulGroup.SetActiveSafely(p2: true);
		m_iconPool.Deactive();
		foreach (KeyValuePair<int, ConfigDataSoulStoneLabelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSoulStoneLabelInfo())
		{
			if (item.Key != 0)
			{
				SoulStoneLabelIconUICtrl soulStoneLabelIconUICtrl = m_iconPool.Allocate(out var _);
				soulStoneLabelIconUICtrl.ShowIcon(item.Key, p1.Label == item.Key);
				if (p2)
				{
					soulStoneLabelIconUICtrl.OnLabelCb = OnLabel;
				}
				else
				{
					soulStoneLabelIconUICtrl.OnLabelCb = null;
				}
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_forgeButton.onClick.AddListener(OnForgeBtnCb);
		m_condensedButton.onClick.AddListener(OnSoulPropRefineCb);
		m_changeButton.onClick.AddListener(OnChangeBtnCb);
		m_unloadButton.OnClick.AddListener(OnUnLoadCb);
		m_insertButton.OnClick.AddListener(OnInsertCb);
		m_putButton.OnClick.AddListener(OnInsertCb);
		m_soulstoneItemCtrl = GameObjectUtility.AddControllerToGameObject<SoulDesIconUIController>(m_itemDummyObj);
		m_PropItems.Create(m_propDescObj, m_propDescObj.transform, m_propItem, 10);
		m_strDesFmt = m_suitActiveText.text;
		m_lockbtn.onClick.AddListener(OnLockSwitch);
		m_refusebtn.onClick.AddListener(OnDiscardSwitch);
		if (m_jobIconRoot.transform.childCount > 0)
		{
			Image component = m_jobIconRoot.GetChild(0).GetComponent<Image>();
			if (component != null)
			{
				m_forbidJobClr = component.color;
			}
		}
		m_getWayItems.Create(m_goGetWay, m_goGetWay.transform, m_goGetWayItemProtype, 3);
		m_iconPool.Setup(m_icon, m_soulGroup);
		m_icon.SetActiveSafely(p2: false);
	}

	private void OnForgeBtnCb()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulStarUp) && EventOnForgeCb != null)
		{
			EventOnForgeCb(m_curItemInfo);
		}
	}

	private void OnSoulPropRefineCb()
	{
		if (CharacterUIUtility.IsSoulRefineOpen(p1: true) && EventOnRefineCb != null)
		{
			EventOnRefineCb(m_curItemInfo);
		}
	}

	private void OnChangeBtnCb()
	{
		if (EventOnChangeCb != null)
		{
			EventOnChangeCb();
		}
	}

	private void OnUnLoadCb()
	{
		if (EventOnSoulUnloadCb != null)
		{
			EventOnSoulUnloadCb();
		}
	}

	private void OnInsertCb()
	{
		if (EventOnSoulInsertCb != null)
		{
			EventOnSoulInsertCb();
		}
	}

	private void OnLabel(int p1)
	{
		if (m_curItemInfo.Label == p1)
		{
			p1 = 0;
		}
		SoulArrangeCtrl_OnLabel(p1);
	}

	private void OnLockSwitch()
	{
		if (m_curItemInfo == null)
		{
			Debug.LogWarning("SoulStonePropDesUICtrl::OnLockSwitch  m_curItemInfo==null");
			return;
		}
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(m_curItemInfo.InstanceId, !m_curItemInfo.IsLocked);
		itemLockNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				if (itemLockNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState(m_curItemInfo);
					}
					if (m_curItemInfo.IsLocked)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLock);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulUnlock);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLockNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("OnLockSwitch error!");
			}
		};
		itemLockNetTask.Start();
	}

	public void OnDiscardSwitch()
	{
		ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(m_curItemInfo.InstanceId, !m_curItemInfo.PreDiscard);
		itemDiscardNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is ItemDiscardNetTask { IsNetworkError: false } itemDiscardNetTask2)
			{
				if (itemDiscardNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState(m_curItemInfo);
					}
					bool flag = false;
					if (itemDiscardNetTask2.m_isDiscard)
					{
						List<SoulPlanInfo> list = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Ube(m_curItemInfo.InstanceId);
						if (list != null && list.Count > 0)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulSetTip8), list.get_Item(0).m_name));
							flag = true;
						}
					}
					if (!flag)
					{
						TipWindowUITask.ShowTipWindow(itemDiscardNetTask2.m_isDiscard ? ConfigDataUtils._0024thb(StringTableId.StringTableId_BagDisCardTip1) : ConfigDataUtils._0024thb(StringTableId.StringTableId_BagDisCardTip2));
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemDiscardNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("OnDiscardSwith error!");
			}
		};
		itemDiscardNetTask.Start();
	}

	private void SoulArrangeCtrl_OnLabel(int p1)
	{
		ItemLabelNetTask itemLabelNetTask = new ItemLabelNetTask(m_curItemInfo.InstanceId, p1);
		itemLabelNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLabelNetTask { IsNetworkError: false } itemLabelNetTask2)
			{
				if (itemLabelNetTask2.Result == 0)
				{
					TipWindowUITask.ShowTipWindow((p1 != 0) ? StringTableId.StringTableId_SoulArrangeTip5 : StringTableId.StringTableId_SoulArrangeTip15);
					UpdateLabel(m_curItemInfo);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLabelNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		itemLabelNetTask.Start();
	}
}
