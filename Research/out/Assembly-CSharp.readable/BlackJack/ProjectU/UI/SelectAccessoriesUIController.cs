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
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SelectAccessoriesUIController : UIControllerBase
{
	private bool m_isPanelShow;

	private bool m_isPlanMode;

	private int m_charId;

	private CareerType m_charCareer;

	private CharacterEquipType m_selectedEquipType;

	private List<int> m_formationCharIdList;

	private InstanceBagItem[] m_wearingAccessories;

	private WearingAccessoryUIController[] m_wearingAccessoriesCtrls;

	private InstanceBagItem m_focusItem;

	private List<BagItem> m_accessoryList;

	private readonly List<InstanceBagItem> m_showingAccessoryList = new List<InstanceBagItem>();

	private AccessoryDescUIController m_accessoryDescCtrl;

	private AccessoryDescUIController m_compareAccessoryDescCtrl;

	private SelectAccessoriesPlanUIController m_planCtrl;

	private CharacterSelectChgType m_charSelectChangeType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_emptyStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Detail/CarrySkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_wearingAccessoriesRoot;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_accessoryPool;

	[AutoBind("./Detail/HaveSkillGroup/SkillScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_accessoryLoopRect;

	[AutoBind("./Detail/SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_accessoryDescRoot;

	[AutoBind("/Detail/SkillDescDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_compareAccessoryDescRoot;

	[AutoBind("./Detail/TitleGroup/HaveSkillButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heldAccessoryButton;

	[AutoBind("./Detail/TitleGroup/SkillPlanButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_planButton;

	[AutoBind("./HaveSkillState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelSwitchState;

	[AutoBind("./Detail/SkillPlanGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_planPanelDummy;

	private IGamePlayer GamePlay => (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer;

	public event Action EventOnPanelClose;

	public event Action<int, CharacterEquipType, long> EventOnSelectAccessoryConfirm;

	public event Action<int, JewelryPlanInfo> EventOnApplyPlan;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_bgBtn", OnBgBtnClick);
		if (null != m_heldAccessoryButton)
		{
			m_heldAccessoryButton.GetComponent<Button>().onClick.AddListener(() =>
			{
				OnHeldAccessoryToggleChanged(p1: true);
			});
			m_planButton.GetComponent<Button>().onClick.AddListener(() =>
			{
				OnPlanToggleChanged(p1: true);
			});
		}
		int length = Enum.GetValues(typeof(CharacterEquipType)).Length;
		m_wearingAccessoriesCtrls = new WearingAccessoryUIController[length];
		for (int num = 0; num < length; num++)
		{
			Transform child = m_wearingAccessoriesRoot.GetChild(num);
			m_wearingAccessoriesCtrls[num] = GameObjectUtility.AddControllerToGameObject<WearingAccessoryUIController>(child.gameObject);
			m_wearingAccessoriesCtrls[num].EventOnAccessorySlotClick += OnAccessorySlotClick;
		}
		InitShowingAccessoryPool();
		InitPlanPanel();
	}

	public override void Clear()
	{
		base.Clear();
		if (m_accessoryDescCtrl != null)
		{
			m_accessoryDescCtrl.EventOnConfirmBtnClick -= OnSelectAccessoryConfirm;
		}
		if (m_compareAccessoryDescCtrl != null)
		{
			m_compareAccessoryDescCtrl.EventOnConfirmBtnClick -= OnSelectAccessoryConfirm;
		}
		m_selectedEquipType = CharacterEquipType.CharacterEquipType_Cuirass;
		m_isPlanMode = false;
	}

	public void ShowSelectAccessoriesPanel(int p1, CareerType p2, InstanceBagItem[] p3, List<BagItem> p4, List<int> p5, CharacterSelectChgType p6 = CharacterSelectChgType.Change)
	{
		m_charSelectChangeType = p6;
		m_charId = p1;
		m_charCareer = p2;
		if (!m_isPanelShow)
		{
			m_selectedEquipType = CharacterEquipType.CharacterEquipType_Cuirass;
			m_isPlanMode = false;
			OnHeldAccessoryToggleChanged(p1: true);
			m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false, (bool flag) =>
			{
				m_isPanelShow = true;
			});
		}
		m_accessoryList = p4;
		m_formationCharIdList = p5;
		UpdateWearingAccessories(p3);
		UpdateShowingAccessoryList(m_selectedEquipType);
		UpdateAccessoryTips(m_selectedEquipType, m_focusItem);
	}

	public void HidePanel()
	{
		m_focusItem = null;
		if (m_accessoryDescCtrl != null)
		{
			m_accessoryDescCtrl.HideView();
		}
		if (m_compareAccessoryDescCtrl != null)
		{
			m_compareAccessoryDescCtrl.HideView();
		}
	}

	public static bool CanAccessoryBeEquipped(int p1, CareerType p2)
	{
		return ConfigDataHelper.ConfigDataLoader.GetConfigDataEnchantmentScrollInfo(p1).Careers.Contains(p2);
	}

	private void UpdateWearingAccessories(InstanceBagItem[] p1)
	{
		m_wearingAccessories = p1;
		for (int i = 0; i < m_wearingAccessoriesCtrls.Length; i++)
		{
			WearingAccessoryUIController obj = m_wearingAccessoriesCtrls[i];
			InstanceBagItem p2 = p1[i];
			obj.UpdateWearingAccessory(i, p2);
			obj.SelectStateSet(i == (int)m_selectedEquipType);
		}
	}

	private void UpdateShowingAccessoryList(CharacterEquipType p1)
	{
		m_showingAccessoryList.Clear();
		foreach (BagItem accessory in m_accessoryList)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(accessory.m_itemId);
			if (configDataEnchantmentScrollInfo != null && configDataEnchantmentScrollInfo.Equip == p1)
			{
				int num = 0;
				EquipSeparatorType equipSeparatorType = BattleHelper._0024EVb();
				num = ((equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow) ? GamePlay._0024pWd(equipSeparatorType, accessory.InstanceId) : GamePlay._0024yiD(accessory.InstanceId));
				if (num <= 0 || num != m_charId)
				{
					InstanceBagItem item = new InstanceBagItem(ItemType.ItemType_EnchantmentScroll, accessory.m_itemId, accessory.InstanceId);
					m_showingAccessoryList.Add(item);
				}
			}
		}
		m_showingAccessoryList.Sort(AccessorySorter);
		bool flag = m_showingAccessoryList.Count == 0;
		m_emptyStateCtrl.SetToUIStateExtra(flag ? "Empty" : "Normal");
		if (!flag)
		{
			int totalCount = CalcShowingCount(m_showingAccessoryList.Count);
			m_accessoryLoopRect.totalCount = totalCount;
			m_accessoryLoopRect.RefillCells();
		}
	}

	private int AccessorySorter(BagItem p1, BagItem p2)
	{
		return BagUtilty.CompareJewelryByRarityAndIdDesc(p1, p2);
	}

	private int CalcShowingCount(int p1)
	{
		if (p1 < 16)
		{
			m_accessoryLoopRect.movementType = LoopScrollRect.MovementType.Clamped;
			return 16;
		}
		m_accessoryLoopRect.movementType = LoopScrollRect.MovementType.Elastic;
		int num = p1 % 4;
		if (num != 0)
		{
			return p1 + (4 - num);
		}
		return p1;
	}

	private void UpdateAccessoryTips(CharacterEquipType p1, InstanceBagItem p2)
	{
		TryCreateAccessoryDescCtrls();
		InstanceBagItem instanceBagItem = m_wearingAccessories[(int)p1];
		if (instanceBagItem != null)
		{
			m_accessoryDescCtrl.ShowView(instanceBagItem, p2: false);
			if (p2 != null)
			{
				bool p3 = CanAccessoryBeEquipped(p2.m_itemId, m_charCareer);
				m_compareAccessoryDescCtrl.ShowView(p2, p2: true, p3);
			}
			else
			{
				m_compareAccessoryDescCtrl.HideView();
			}
		}
		else if (p2 != null)
		{
			bool p4 = CanAccessoryBeEquipped(p2.m_itemId, m_charCareer);
			m_accessoryDescCtrl.ShowView(p2, p2: true, p4);
			m_compareAccessoryDescCtrl.HideView();
		}
		else
		{
			m_accessoryDescCtrl.HideView();
			m_compareAccessoryDescCtrl.HideView();
		}
	}

	private void InitShowingAccessoryPool()
	{
		PoolInfo poolInfoByName = m_accessoryPool.GetPoolInfoByName("AccessoryItem");
		GameObjectUtility.AddControllerToGameObject<ShowingAccessoryUIController>(poolInfoByName.prefab).InitCtrl(OnItemClick, OnItemNeedFill);
		m_accessoryPool.EventOnPoolObjectCreated += OnAccessoryCreated;
		m_accessoryPool.CreatePools();
		m_accessoryPool.ReturnObjectToPool(poolInfoByName.prefab);
	}

	private void TryCreateAccessoryDescCtrls()
	{
		if (m_accessoryDescCtrl == null)
		{
			GameObject p = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("EquipChangePanel"), m_accessoryDescRoot.transform, p3: false);
			m_accessoryDescCtrl = GameObjectUtility.AddControllerToGameObject<AccessoryDescUIController>(p);
			m_accessoryDescCtrl.EventOnConfirmBtnClick += OnSelectAccessoryConfirm;
		}
		if (m_compareAccessoryDescCtrl == null)
		{
			GameObject p2 = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("EquipChangePanel"), m_compareAccessoryDescRoot.transform, p3: false);
			m_compareAccessoryDescCtrl = GameObjectUtility.AddControllerToGameObject<AccessoryDescUIController>(p2);
			m_compareAccessoryDescCtrl.EventOnConfirmBtnClick += OnSelectAccessoryConfirm;
		}
	}

	private void OnAccessoryCreated(string p1, GameObject p2)
	{
		ShowingAccessoryUIController showingAccessoryUIController = GameObjectUtility.AddControllerToGameObject<ShowingAccessoryUIController>(p2);
		showingAccessoryUIController.BindFields();
		showingAccessoryUIController.InitCtrl(OnItemClick, OnItemNeedFill);
		int itemIndex = showingAccessoryUIController.ItemIndex;
		if (itemIndex < m_showingAccessoryList.Count)
		{
			InstanceBagItem instanceBagItem = m_showingAccessoryList.get_Item(itemIndex);
			int num = 0;
			num = ((BattleHelper._0024EVb() != EquipSeparatorType.EquipSeparatorType_Unknow) ? GameStaticVar.gamePlayer._0024pWd(BattleHelper._0024EVb(), instanceBagItem.InstanceId) : GamePlay._0024yiD(instanceBagItem.InstanceId));
			bool p3 = m_formationCharIdList.Contains(num);
			bool p4 = m_focusItem != null && instanceBagItem.InstanceId == m_focusItem.InstanceId;
			showingAccessoryUIController.SetItem(instanceBagItem, m_charCareer, p3, p4);
		}
		else
		{
			showingAccessoryUIController.SetEmpty();
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		ShowingAccessoryUIController componentInParent = p1.GetComponentInParent<ShowingAccessoryUIController>();
		if (componentInParent == null)
		{
			return;
		}
		foreach (GameObject item in m_accessoryLoopRect.GetActiveGameObjectListInContext())
		{
			ShowingAccessoryUIController component = item.GetComponent<ShowingAccessoryUIController>();
			if (component.InsItem != null)
			{
				component.SetCheckFrame(component.ItemIndex == componentInParent.ItemIndex);
			}
		}
		m_focusItem = componentInParent.InsItem;
		UpdateAccessoryTips(m_selectedEquipType, m_focusItem);
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		ShowingAccessoryUIController showingAccessoryUIController = p1 as ShowingAccessoryUIController;
		if (!(showingAccessoryUIController == null))
		{
			int itemIndex = showingAccessoryUIController.ItemIndex;
			if (itemIndex < m_showingAccessoryList.Count)
			{
				InstanceBagItem instanceBagItem = m_showingAccessoryList.get_Item(itemIndex);
				int num = 0;
				num = ((BattleHelper._0024EVb() != EquipSeparatorType.EquipSeparatorType_Unknow) ? GameStaticVar.gamePlayer._0024pWd(BattleHelper._0024EVb(), instanceBagItem.InstanceId) : GamePlay._0024yiD(instanceBagItem.InstanceId));
				bool p2 = m_formationCharIdList.Contains(num);
				bool p3 = m_focusItem != null && instanceBagItem.InstanceId == m_focusItem.InstanceId;
				showingAccessoryUIController.SetItem(instanceBagItem, m_charCareer, p2, p3);
			}
			else
			{
				showingAccessoryUIController.SetEmpty();
			}
		}
	}

	private void OnAccessorySlotClick(CharacterEquipType p1)
	{
		if (m_selectedEquipType != p1)
		{
			m_selectedEquipType = p1;
			for (int i = 0; i < m_wearingAccessoriesCtrls.Length; i++)
			{
				m_wearingAccessoriesCtrls[i].SelectStateSet(i == (int)m_selectedEquipType);
			}
			m_focusItem = null;
			UpdateShowingAccessoryList(m_selectedEquipType);
			UpdateAccessoryTips(m_selectedEquipType, m_focusItem);
		}
	}

	private void OnSelectAccessoryConfirm(InstanceBagItem p1)
	{
		if (!CanAccessoryBeEquipped(p1.m_itemId, m_charCareer))
		{
			return;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.m_itemId);
		if (configDataEnchantmentScrollInfo == null)
		{
			return;
		}
		int num = 0;
		EquipSeparatorType equipSeparatorType = BattleHelper._0024EVb();
		num = ((equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow) ? GamePlay._0024pWd(equipSeparatorType, p1.InstanceId) : GamePlay._0024yiD(p1.InstanceId));
		if (num <= 0)
		{
			OnConfirm(p1);
			return;
		}
		string arg = ConfigDataUtils._0024Shb(configDataEnchantmentScrollInfo.NameStrKey);
		IStaticActor staticActor = GamePlay._0024snD(num);
		string arg2 = ((staticActor != null) ? ConfigDataUtils._0024Shb(staticActor._0024Qmd().NameStrKey) : "");
		string p2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ScrollInLayed), arg, arg2);
		if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ScrollInLayWarning))
		{
			MessageBox.Show(p2, () =>
			{
				OnConfirm(p1);
			}, () =>
			{
			}, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ScrollInLayWarning, !flag);
			});
		}
		else
		{
			OnConfirm(p1);
		}
	}

	private void OnConfirm(InstanceBagItem p1)
	{
		if (m_charSelectChangeType == CharacterSelectChgType.ByYourSelf)
		{
			if (EventOnSelectAccessoryConfirm != null)
			{
				EventOnSelectAccessoryConfirm(m_charId, m_selectedEquipType, p1.InstanceId);
			}
			return;
		}
		EquipSeparatorType equipSeparatorType = BattleHelper._0024EVb();
		if (equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			CharacterEquipEnchanteNetTask characterEquipEnchanteNetTask = new CharacterEquipEnchanteNetTask(m_charId, p1.InstanceId);
			characterEquipEnchanteNetTask.EventOnStop += (Task task) =>
			{
				CharacterEquipEnchanteNetTask characterEquipEnchanteNetTask2 = task as CharacterEquipEnchanteNetTask;
				if (characterEquipEnchanteNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(characterEquipEnchanteNetTask2.Result);
				}
				else if (EventOnSelectAccessoryConfirm != null)
				{
					EventOnSelectAccessoryConfirm(m_charId, m_selectedEquipType, p1.InstanceId);
				}
			};
			characterEquipEnchanteNetTask.Start();
		}
		else
		{
			new EquipSeparatorJewelryReqNetTask(equipSeparatorType, m_charId, (int)m_selectedEquipType, p1.InstanceId, p5: true).Send((EquipSeparatorJewelryReqNetTask equipSeparatorJewelryReqNetTask) =>
			{
				if (equipSeparatorJewelryReqNetTask.Result == 0)
				{
					foreach (int effectCharId in equipSeparatorJewelryReqNetTask.m_effectCharIds)
					{
						Singleton<EventManager>.Instance._0024BOb(EventID.EquipSeparatorFormationUpdateActorData, effectCharId);
					}
					if (EventOnSelectAccessoryConfirm != null)
					{
						EventOnSelectAccessoryConfirm(m_charId, m_selectedEquipType, p1.InstanceId);
					}
				}
			});
		}
		m_focusItem = null;
	}

	private void OnBgBtnClick(UIControllerBase p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_isPanelShow = false;
			if (EventOnPanelClose != null)
			{
				EventOnPanelClose();
			}
		});
	}

	private void InitPlanPanel()
	{
		if (m_planPanelDummy != null)
		{
			m_planCtrl = GameObjectUtility.AddControllerToGameObject<SelectAccessoriesPlanUIController>(m_planPanelDummy);
			m_planCtrl.EventOnApplyPlan += OnApplyPlan;
		}
	}

	private void OnHeldAccessoryToggleChanged(bool p1)
	{
		if (p1)
		{
			m_heldAccessoryButton.SetToUIStateExtra("Select");
			m_planButton.SetToUIStateExtra("UnSelect");
			m_isPlanMode = false;
			m_panelSwitchState.SetToUIStateExtra("HaveSkillGroup");
		}
	}

	private void OnPlanToggleChanged(bool p1)
	{
		if (p1)
		{
			m_isPlanMode = true;
			m_heldAccessoryButton.SetToUIStateExtra("UnSelect");
			m_planButton.SetToUIStateExtra("Select");
			m_panelSwitchState.SetToUIStateExtra("SkillPlanGroup");
			UpdatePlanPanel();
		}
	}

	private void UpdatePlanPanel()
	{
		if (!(m_planCtrl == null))
		{
			List<JewelryPlanInfo> p = GameStaticVar.gamePlayer._0024uCe(m_charId);
			m_planCtrl.UpdateView(p);
		}
	}

	private void OnApplyPlan(JewelryPlanInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		EquipSeparatorType equipSeparatorType = BattleHelper._0024EVb();
		CharacterDetailDataType p2 = BattleHelper._0024CVb();
		if (!CustomizedCharacterUIUtility.CanApplyJewelryPlanInfo(p2, m_charId, p1.m_index, out var p3))
		{
			CustomizedCharacterUIUtility.HandleApplyJewelryPlanError(p3, p1);
			return;
		}
		bool flag = true;
		int[] jewelryIds = p1.m_jewelryIds;
		foreach (int num in jewelryIds)
		{
			if (num != 0 && !CharacterUtil.IsEnchantmentItemOnCharater(p2, num, p1.m_charId) && !CharacterUtil.HasEnoughEnchantmentItemToEquip(p2, num))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ConfirmAndApplyPlan(p1, equipSeparatorType);
		}
		else if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.EnchantmentInLayInApplyEnchantmentSet))
		{
			Dictionary<int, int> dictionary = ConstructAllNotEnoughEquipItemOnMinPowerChar(p2, p1);
			if (RemoveSameCharacterIdAsCurSelectedOne(m_charId, dictionary).Count() == 0)
			{
				ConfirmAndApplyPlan(p1, equipSeparatorType);
				return;
			}
			ChangeSetReminderUITask.StartTask(dictionary, () =>
			{
				SendApplyPlanRequest(p1, equipSeparatorType);
			});
		}
		else
		{
			ConfirmAndApplyPlan(p1, equipSeparatorType);
		}
	}

	private Dictionary<int, int> ConstructAllNotEnoughEquipItemOnMinPowerChar(CharacterDetailDataType p1, JewelryPlanInfo p2)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int[] jewelryIds = p2.m_jewelryIds;
		foreach (int num in jewelryIds)
		{
			if (num != 0 && !CharacterUtil.IsEnchantmentItemOnCharater(p1, num, p2.m_charId) && !CharacterUtil.HasEnoughEnchantmentItemToEquip(p1, num))
			{
				int minBattlePowerCharJewelryInfo = CustomizedCharacterUIUtility.GetMinBattlePowerCharJewelryInfo(p1, num);
				dictionary.Add(num, minBattlePowerCharJewelryInfo);
			}
		}
		return dictionary;
	}

	private IEnumerable<KeyValuePair<int, int>> RemoveSameCharacterIdAsCurSelectedOne(int p1, Dictionary<int, int> p2)
	{
		return p2.Where((KeyValuePair<int, int> keyValuePair) => keyValuePair.Value != p1);
	}

	private void ConfirmAndApplyPlan(JewelryPlanInfo p1, EquipSeparatorType p2)
	{
		MessageBox.Show(StringTableId.StringTableId_SoulSetTip5, () =>
		{
			SendApplyPlanRequest(p1, p2);
		}, () =>
		{
		});
	}

	private void SendApplyPlanRequest(JewelryPlanInfo p1, EquipSeparatorType p2)
	{
		if (p2 == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EnchantmentSetApplyReq enchantmentSetApplyReq = new EnchantmentSetApplyReq(m_charId, p1.m_index);
			enchantmentSetApplyReq.EventOnStop += (Task task) =>
			{
				EnchantmentSetApplyReq enchantmentSetApplyReq2 = task as EnchantmentSetApplyReq;
				if (enchantmentSetApplyReq2.Result == 0)
				{
					Singleton<EventManager>.Instance._0024bOb(EventID.JewelryPlanAppliedToChar);
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip4);
					if (EventOnApplyPlan != null)
					{
						EventOnApplyPlan(m_charId, p1);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(enchantmentSetApplyReq2.Result);
				}
			};
			enchantmentSetApplyReq.Start();
			return;
		}
		new EquipSeparatorJewelryPlanApplyReqNetTask(p2, m_charId, p1.m_index).Send((EquipSeparatorJewelryPlanApplyReqNetTask equipSeparatorJewelryPlanApplyReqNetTask) =>
		{
			if (equipSeparatorJewelryPlanApplyReqNetTask.Result == 0)
			{
				foreach (int effectCharId in equipSeparatorJewelryPlanApplyReqNetTask.m_effectCharIds)
				{
					Singleton<EventManager>.Instance._0024BOb(EventID.EquipSeparatorFormationUpdateActorData, effectCharId);
				}
				Singleton<EventManager>.Instance._0024BOb(EventID.EquipSeparatorFormationUpdateActorData, m_charId);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip4);
				if (EventOnApplyPlan != null)
				{
					EventOnApplyPlan(m_charId, p1);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(equipSeparatorJewelryPlanApplyReqNetTask.Result);
			}
		});
	}
}
