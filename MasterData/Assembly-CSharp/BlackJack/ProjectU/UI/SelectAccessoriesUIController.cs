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
				OnHeldAccessoryToggleChanged(_1: true);
			});
			m_planButton.GetComponent<Button>().onClick.AddListener(() =>
			{
				OnPlanToggleChanged(_1: true);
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

	public void ShowSelectAccessoriesPanel(int _1, CareerType _1, InstanceBagItem[] _1, List<BagItem> _1, List<int> _1, CharacterSelectChgType _1 = CharacterSelectChgType.Change)
	{
		m_charSelectChangeType = _1;
		m_charId = _1;
		m_charCareer = _1;
		if (!m_isPanelShow)
		{
			m_selectedEquipType = CharacterEquipType.CharacterEquipType_Cuirass;
			m_isPlanMode = false;
			OnHeldAccessoryToggleChanged(_1: true);
			m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: false, delegate
			{
				m_isPanelShow = true;
			});
		}
		m_accessoryList = _1;
		m_formationCharIdList = _1;
		UpdateWearingAccessories(_1);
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

	public static bool CanAccessoryBeEquipped(int _1, CareerType _1)
	{
		return ConfigDataHelper.ConfigDataLoader.GetConfigDataEnchantmentScrollInfo(_1).Careers.Contains(_1);
	}

	private void UpdateWearingAccessories(InstanceBagItem[] _1)
	{
		m_wearingAccessories = _1;
		for (int i = 0; i < m_wearingAccessoriesCtrls.Length; i++)
		{
			WearingAccessoryUIController obj = m_wearingAccessoriesCtrls[i];
			InstanceBagItem instanceBagItem = _1[i];
			obj.UpdateWearingAccessory(i, instanceBagItem);
			obj.SelectStateSet(i == (int)m_selectedEquipType);
		}
	}

	private void UpdateShowingAccessoryList(CharacterEquipType _1)
	{
		m_showingAccessoryList.Clear();
		foreach (BagItem accessory in m_accessoryList)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(accessory.m_itemId);
			if (configDataEnchantmentScrollInfo != null && configDataEnchantmentScrollInfo.Equip == _1)
			{
				int num = 0;
				EquipSeparatorType equipSeparatorType = BattleHelper._0024xUb();
				num = ((equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow) ? GamePlay._0024nVd(equipSeparatorType, accessory.InstanceId) : GamePlay._0024whD(accessory.InstanceId));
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

	private int AccessorySorter(BagItem _1, BagItem _1)
	{
		return BagUtilty.CompareJewelryByRarityAndIdDesc(_1, _1);
	}

	private int CalcShowingCount(int _1)
	{
		if (_1 < 16)
		{
			m_accessoryLoopRect.movementType = LoopScrollRect.MovementType.Clamped;
			return 16;
		}
		m_accessoryLoopRect.movementType = LoopScrollRect.MovementType.Elastic;
		int num = _1 % 4;
		if (num != 0)
		{
			return _1 + (4 - num);
		}
		return _1;
	}

	private void UpdateAccessoryTips(CharacterEquipType _1, InstanceBagItem _1)
	{
		TryCreateAccessoryDescCtrls();
		InstanceBagItem instanceBagItem = m_wearingAccessories[(int)_1];
		if (instanceBagItem != null)
		{
			m_accessoryDescCtrl.ShowView(instanceBagItem, false, true);
			if (_1 != null)
			{
				bool flag = CanAccessoryBeEquipped(_1.m_itemId, m_charCareer);
				m_compareAccessoryDescCtrl.ShowView(_1, _1: true, flag);
			}
			else
			{
				m_compareAccessoryDescCtrl.HideView();
			}
		}
		else if (_1 != null)
		{
			bool flag2 = CanAccessoryBeEquipped(_1.m_itemId, m_charCareer);
			m_accessoryDescCtrl.ShowView(_1, _1: true, flag2);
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
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("EquipChangePanel"), m_accessoryDescRoot.transform, _1: false);
			m_accessoryDescCtrl = GameObjectUtility.AddControllerToGameObject<AccessoryDescUIController>(gameObject);
			m_accessoryDescCtrl.EventOnConfirmBtnClick += OnSelectAccessoryConfirm;
		}
		if (m_compareAccessoryDescCtrl == null)
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("EquipChangePanel"), m_compareAccessoryDescRoot.transform, _1: false);
			m_compareAccessoryDescCtrl = GameObjectUtility.AddControllerToGameObject<AccessoryDescUIController>(gameObject2);
			m_compareAccessoryDescCtrl.EventOnConfirmBtnClick += OnSelectAccessoryConfirm;
		}
	}

	private void OnAccessoryCreated(string _1, GameObject _1)
	{
		ShowingAccessoryUIController showingAccessoryUIController = GameObjectUtility.AddControllerToGameObject<ShowingAccessoryUIController>(_1);
		showingAccessoryUIController.BindFields();
		showingAccessoryUIController.InitCtrl(OnItemClick, OnItemNeedFill);
		int itemIndex = showingAccessoryUIController.ItemIndex;
		if (itemIndex < m_showingAccessoryList.Count)
		{
			InstanceBagItem instanceBagItem = m_showingAccessoryList.get_Item(itemIndex);
			int num = 0;
			num = ((BattleHelper._0024xUb() != EquipSeparatorType.EquipSeparatorType_Unknow) ? GameStaticVar.gamePlayer._0024nVd(BattleHelper._0024xUb(), instanceBagItem.InstanceId) : GamePlay._0024whD(instanceBagItem.InstanceId));
			bool flag = m_formationCharIdList.Contains(num);
			bool flag2 = m_focusItem != null && instanceBagItem.InstanceId == m_focusItem.InstanceId;
			showingAccessoryUIController.SetItem(instanceBagItem, m_charCareer, flag, flag2);
		}
		else
		{
			showingAccessoryUIController.SetEmpty();
		}
	}

	private void OnItemClick(UIControllerBase _1)
	{
		ShowingAccessoryUIController componentInParent = _1.GetComponentInParent<ShowingAccessoryUIController>();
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

	private void OnItemNeedFill(UIControllerBase _1)
	{
		ShowingAccessoryUIController showingAccessoryUIController = _1 as ShowingAccessoryUIController;
		if (!(showingAccessoryUIController == null))
		{
			int itemIndex = showingAccessoryUIController.ItemIndex;
			if (itemIndex < m_showingAccessoryList.Count)
			{
				InstanceBagItem instanceBagItem = m_showingAccessoryList.get_Item(itemIndex);
				int num = 0;
				num = ((BattleHelper._0024xUb() != EquipSeparatorType.EquipSeparatorType_Unknow) ? GameStaticVar.gamePlayer._0024nVd(BattleHelper._0024xUb(), instanceBagItem.InstanceId) : GamePlay._0024whD(instanceBagItem.InstanceId));
				bool flag = m_formationCharIdList.Contains(num);
				bool flag2 = m_focusItem != null && instanceBagItem.InstanceId == m_focusItem.InstanceId;
				showingAccessoryUIController.SetItem(instanceBagItem, m_charCareer, flag, flag2);
			}
			else
			{
				showingAccessoryUIController.SetEmpty();
			}
		}
	}

	private void OnAccessorySlotClick(CharacterEquipType _1)
	{
		if (m_selectedEquipType != _1)
		{
			m_selectedEquipType = _1;
			for (int i = 0; i < m_wearingAccessoriesCtrls.Length; i++)
			{
				m_wearingAccessoriesCtrls[i].SelectStateSet(i == (int)m_selectedEquipType);
			}
			m_focusItem = null;
			UpdateShowingAccessoryList(m_selectedEquipType);
			UpdateAccessoryTips(m_selectedEquipType, m_focusItem);
		}
	}

	private void OnSelectAccessoryConfirm(InstanceBagItem _1)
	{
		if (!CanAccessoryBeEquipped(_1.m_itemId, m_charCareer))
		{
			return;
		}
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.m_itemId);
		if (configDataEnchantmentScrollInfo == null)
		{
			return;
		}
		int num = 0;
		EquipSeparatorType equipSeparatorType = BattleHelper._0024xUb();
		num = ((equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow) ? GamePlay._0024nVd(equipSeparatorType, _1.InstanceId) : GamePlay._0024whD(_1.InstanceId));
		if (num <= 0)
		{
			OnConfirm(_1);
			return;
		}
		string arg = ConfigDataUtils._0024MGb(configDataEnchantmentScrollInfo.NameStrKey);
		IStaticActor staticActor = GamePlay._0024qmD(num);
		string arg2 = ((staticActor != null) ? ConfigDataUtils._0024MGb(staticActor._0024Old().NameStrKey) : "");
		string text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ScrollInLayed), arg, arg2);
		if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.ScrollInLayWarning))
		{
			MessageBox.Show(text, () =>
			{
				OnConfirm(_1);
			}, () =>
			{
			}, (bool flag) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.ScrollInLayWarning, !flag);
			});
		}
		else
		{
			OnConfirm(_1);
		}
	}

	private void OnConfirm(InstanceBagItem _1)
	{
		if (m_charSelectChangeType == CharacterSelectChgType.ByYourSelf)
		{
			if (EventOnSelectAccessoryConfirm != null)
			{
				EventOnSelectAccessoryConfirm(m_charId, m_selectedEquipType, _1.InstanceId);
			}
			return;
		}
		EquipSeparatorType equipSeparatorType = BattleHelper._0024xUb();
		if (equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			CharacterEquipEnchanteNetTask characterEquipEnchanteNetTask = new CharacterEquipEnchanteNetTask(m_charId, _1.InstanceId);
			characterEquipEnchanteNetTask.EventOnStop += (Task task) =>
			{
				CharacterEquipEnchanteNetTask characterEquipEnchanteNetTask2 = task as CharacterEquipEnchanteNetTask;
				if (characterEquipEnchanteNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(characterEquipEnchanteNetTask2.Result);
				}
				else if (EventOnSelectAccessoryConfirm != null)
				{
					EventOnSelectAccessoryConfirm(m_charId, m_selectedEquipType, _1.InstanceId);
				}
			};
			characterEquipEnchanteNetTask.Start();
		}
		else
		{
			new EquipSeparatorJewelryReqNetTask(equipSeparatorType, m_charId, (int)m_selectedEquipType, _1.InstanceId, _1: true).Send((EquipSeparatorJewelryReqNetTask equipSeparatorJewelryReqNetTask) =>
			{
				if (equipSeparatorJewelryReqNetTask.Result == 0)
				{
					foreach (int effectCharId in equipSeparatorJewelryReqNetTask.m_effectCharIds)
					{
						Singleton<EventManager>.Instance._0024VNb(EventID.EquipSeparatorFormationUpdateActorData, effectCharId);
					}
					if (EventOnSelectAccessoryConfirm != null)
					{
						EventOnSelectAccessoryConfirm(m_charId, m_selectedEquipType, _1.InstanceId);
					}
				}
			});
		}
		m_focusItem = null;
	}

	private void OnBgBtnClick(UIControllerBase _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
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

	private void OnHeldAccessoryToggleChanged(bool _1)
	{
		if (_1)
		{
			m_heldAccessoryButton.SetToUIStateExtra("Select");
			m_planButton.SetToUIStateExtra("UnSelect");
			m_isPlanMode = false;
			m_panelSwitchState.SetToUIStateExtra("HaveSkillGroup");
		}
	}

	private void OnPlanToggleChanged(bool _1)
	{
		if (_1)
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
			List<JewelryPlanInfo> list = GameStaticVar.gamePlayer._0024sBe(m_charId);
			m_planCtrl.UpdateView(list);
		}
	}

	private void OnApplyPlan(JewelryPlanInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		EquipSeparatorType equipSeparatorType = BattleHelper._0024xUb();
		CharacterDetailDataType characterDetailDataType = BattleHelper._0024vUb();
		if (!CustomizedCharacterUIUtility.CanApplyJewelryPlanInfo(characterDetailDataType, m_charId, _1.m_index, out var _2))
		{
			CustomizedCharacterUIUtility.HandleApplyJewelryPlanError(_2, _1);
			return;
		}
		bool flag = true;
		int[] jewelryIds = _1.m_jewelryIds;
		foreach (int num in jewelryIds)
		{
			if (num != 0 && !CharacterUtil.IsEnchantmentItemOnCharater(characterDetailDataType, num, _1.m_charId) && !CharacterUtil.HasEnoughEnchantmentItemToEquip(characterDetailDataType, num))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ConfirmAndApplyPlan(_1, equipSeparatorType);
		}
		else if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.EnchantmentInLayInApplyEnchantmentSet))
		{
			Dictionary<int, int> dictionary = ConstructAllNotEnoughEquipItemOnMinPowerChar(characterDetailDataType, _1);
			if (RemoveSameCharacterIdAsCurSelectedOne(m_charId, dictionary).Count() == 0)
			{
				ConfirmAndApplyPlan(_1, equipSeparatorType);
				return;
			}
			ChangeSetReminderUITask.StartTask(dictionary, () =>
			{
				SendApplyPlanRequest(_1, equipSeparatorType);
			});
		}
		else
		{
			ConfirmAndApplyPlan(_1, equipSeparatorType);
		}
	}

	private Dictionary<int, int> ConstructAllNotEnoughEquipItemOnMinPowerChar(CharacterDetailDataType _1, JewelryPlanInfo _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int[] jewelryIds = _1.m_jewelryIds;
		foreach (int num in jewelryIds)
		{
			if (num != 0 && !CharacterUtil.IsEnchantmentItemOnCharater(_1, num, _1.m_charId) && !CharacterUtil.HasEnoughEnchantmentItemToEquip(_1, num))
			{
				int minBattlePowerCharJewelryInfo = CustomizedCharacterUIUtility.GetMinBattlePowerCharJewelryInfo(_1, num);
				dictionary.Add(num, minBattlePowerCharJewelryInfo);
			}
		}
		return dictionary;
	}

	private IEnumerable<KeyValuePair<int, int>> RemoveSameCharacterIdAsCurSelectedOne(int _1, Dictionary<int, int> _1)
	{
		return _1.Where((KeyValuePair<int, int> keyValuePair) => keyValuePair.Value != _1);
	}

	private void ConfirmAndApplyPlan(JewelryPlanInfo _1, EquipSeparatorType _1)
	{
		MessageBox.Show(StringTableId.StringTableId_SoulSetTip5, () =>
		{
			SendApplyPlanRequest(_1, _1);
		}, () =>
		{
		});
	}

	private void SendApplyPlanRequest(JewelryPlanInfo _1, EquipSeparatorType _1)
	{
		if (_1 == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EnchantmentSetApplyReq enchantmentSetApplyReq = new EnchantmentSetApplyReq(m_charId, _1.m_index);
			enchantmentSetApplyReq.EventOnStop += (Task task) =>
			{
				EnchantmentSetApplyReq enchantmentSetApplyReq2 = task as EnchantmentSetApplyReq;
				if (enchantmentSetApplyReq2.Result == 0)
				{
					Singleton<EventManager>.Instance._0024vNb(EventID.JewelryPlanAppliedToChar);
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip4);
					if (EventOnApplyPlan != null)
					{
						EventOnApplyPlan(m_charId, _1);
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
		new EquipSeparatorJewelryPlanApplyReqNetTask(_1, m_charId, _1.m_index).Send((EquipSeparatorJewelryPlanApplyReqNetTask equipSeparatorJewelryPlanApplyReqNetTask) =>
		{
			if (equipSeparatorJewelryPlanApplyReqNetTask.Result == 0)
			{
				foreach (int effectCharId in equipSeparatorJewelryPlanApplyReqNetTask.m_effectCharIds)
				{
					Singleton<EventManager>.Instance._0024VNb(EventID.EquipSeparatorFormationUpdateActorData, effectCharId);
				}
				Singleton<EventManager>.Instance._0024VNb(EventID.EquipSeparatorFormationUpdateActorData, m_charId);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_JewelryPlanApplyNoticeTip4);
				if (EventOnApplyPlan != null)
				{
					EventOnApplyPlan(m_charId, _1);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(equipSeparatorJewelryPlanApplyReqNetTask.Result);
			}
		});
	}
}
