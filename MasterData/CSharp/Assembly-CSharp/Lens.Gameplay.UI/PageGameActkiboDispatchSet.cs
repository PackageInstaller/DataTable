using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageGameActkiboDispatchSet")]
public class PageGameActkiboDispatchSet : Page
{
	public class SelectPetInfo
	{
		public PetData Pet;

		public bool IsSelect;

		public void Reset()
		{
			Pet = null;
			IsSelect = false;
		}
	}

	private const string BTN_CLOSE = "btn_close";

	private const string LIST_AREA = "list_area";

	private const string LIST_SET_SLOT = "list_setSlot";

	private const string LIST_REWARD = "list_reward";

	private const string BTN_START = "btn_start";

	private const string IMG_AREA = "img_area";

	private const string TXT_AREA_DES = "txt_areaDes";

	private const string LIST_ARR = "list_arr";

	private const string TXT_DISPATCH_COUNT = "txt_dispatchCount";

	private const string BTN_ON_KEY_SET = "btn_onKeySet";

	private const string GB_PET = "gb_pet";

	private const string LIST_PET_BOX = "list_petBox";

	private const string BTN_NEXT = "btn_next";

	private const string BTN_PRE = "btn_pre";

	private const string BTN_PET_EDIT_CLOSE = "btn_petEditClose";

	private const string GB_FREE_STATE = "gb_freeState";

	private const string GB_DISPATCHING_STATE = "gb_dispatchingState";

	private const string BTN_CANCEL_DISPATCH = "btn_cancelDispatch";

	private const string GB_REWARD_STATE = "gb_rewardState";

	private const string BTN_GET_REWARD = "btn_getReward";

	private const string GB_DISPATCH_EFFECT = "gb_dispatchEffect";

	private const string TXT_DISPATCHING_TIME_DES = "txt_dispatchingTimeDes";

	private const string GB_COUNT_LIMIT_STATE = "gb_countLimitState";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LGridViewBinderModuleWrap<ActDispatchSetSlotListItem> m_listSetSlot;

	private LGridViewBinderModuleWrap<ActDispatchRewardListItem> m_listReward;

	private LImageBinderWrap<string> m_imgArea;

	private LTextMeshProUGUIBinderWrap<string> m_txtAreaDes;

	private LGridViewBinderModuleWrap<ActDispatchAttListItem> m_listArr;

	private LTextMeshProUGUIBinderWrap<string> m_txtDispatchCount;

	private LButtonBinderWrap<UnityAction> m_btnOnKeySet;

	private GameObjectBinderWrapBool m_gbPet;

	private LButtonBinderWrap<UnityAction> m_btnNext;

	private LButtonBinderWrap<UnityAction> m_btnPre;

	private LButtonBinderWrap<UnityAction> m_btnPetEditClose;

	private GameObjectBinderWrapBool m_gbFreeState;

	private GameObjectBinderWrapBool m_gbDispatchingState;

	private LButtonBinderWrap<UnityAction> m_btnCancelDispatch;

	private GameObjectBinderWrapBool m_gbRewardState;

	private LButtonBinderWrap<UnityAction> m_btnGetReward;

	private GameObjectBinderWrapBool m_gbDispatchEffect;

	private LTextMeshProUGUIBinderWrap<string> m_txtDispatchingTimeDes;

	private GameObjectBinderWrapBool m_gbCountLimitState;

	private List<TDGameEventsKiboTourGroup> areaList = new List<TDGameEventsKiboTourGroup>();

	private GameActDispatchSetStore store;

	private ActDispatchAreaListItem m_currAreaItem;

	private List<ActDispatchAreaListItem> areaItemList = new List<ActDispatchAreaListItem>();

	private List<RewardData> m_rewardDataList;

	private TableComponent<ActDispatchAreaListItem> m_cellElement;

	public const int MAXT_SLOT = 6;

	private LGridView m_listArea;

	private LButton btnStart;

	private LoopListView2 petListView;

	private bool isFirstOpen;

	public const int PET_ONE_PAGE_COUNT = 30;

	private List<List<SelectPetInfo>> petPageList = new List<List<SelectPetInfo>>();

	private List<SelectPetInfo> selectPetList = new List<SelectPetInfo>();

	private TableComponent<DispatchSetCellPetBox> petBox;

	private int pageCount;

	private int curPetPageIndex;

	private ActDispatchSetSlotListItem slotItem;

	private List<SelectPetInfo> slotSelectList = new List<SelectPetInfo>();

	private bool isChange;

	private Dictionary<int, DispatchSetCellPetBox> petBoxDict = new Dictionary<int, DispatchSetCellPetBox>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_listSetSlot = new LGridViewBinderModuleWrap<ActDispatchSetSlotListItem>("list_setSlot", bind, this);
		m_listReward = new LGridViewBinderModuleWrap<ActDispatchRewardListItem>("list_reward", bind, this);
		m_imgArea = new LImageBinderWrap<string>("img_area", bind);
		m_txtAreaDes = new LTextMeshProUGUIBinderWrap<string>("txt_areaDes", bind);
		m_listArr = new LGridViewBinderModuleWrap<ActDispatchAttListItem>("list_arr", bind, this);
		m_txtDispatchCount = new LTextMeshProUGUIBinderWrap<string>("txt_dispatchCount", bind);
		m_btnOnKeySet = new LButtonBinderWrap<UnityAction>("btn_onKeySet", bind);
		m_gbPet = new GameObjectBinderWrapBool("gb_pet", bind);
		m_btnNext = new LButtonBinderWrap<UnityAction>("btn_next", bind);
		m_btnPre = new LButtonBinderWrap<UnityAction>("btn_pre", bind);
		m_btnPetEditClose = new LButtonBinderWrap<UnityAction>("btn_petEditClose", bind);
		m_gbFreeState = new GameObjectBinderWrapBool("gb_freeState", bind);
		m_gbDispatchingState = new GameObjectBinderWrapBool("gb_dispatchingState", bind);
		m_btnCancelDispatch = new LButtonBinderWrap<UnityAction>("btn_cancelDispatch", bind);
		m_gbRewardState = new GameObjectBinderWrapBool("gb_rewardState", bind);
		m_btnGetReward = new LButtonBinderWrap<UnityAction>("btn_getReward", bind);
		m_gbDispatchEffect = new GameObjectBinderWrapBool("gb_dispatchEffect", bind);
		m_txtDispatchingTimeDes = new LTextMeshProUGUIBinderWrap<string>("txt_dispatchingTimeDes", bind);
		m_gbCountLimitState = new GameObjectBinderWrapBool("gb_countLimitState", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listSetSlot.Dispose();
		m_listReward.Dispose();
		m_listArr.Dispose();
	}

	public override void Created()
	{
		store = StoreManager.GetStore<GameActDispatchSetStore>();
		m_listReward.SetOnAddAction(OnRewardUpdateItem);
		m_listSetSlot.SetOnAddAction(OnSlotUpdateItem);
		m_listArr.SetOnAddAction(OnAttUpdateItem);
		store.Clear();
		InitSelectPetList();
		ResetSlot();
		for (int i = 0; i < 6; i++)
		{
			slotSelectList.Add(new SelectPetInfo());
		}
		m_btnClose.Add = OnBtnClose;
		petBox = AddComponent<TableComponent<DispatchSetCellPetBox>>();
		btnStart = bind.Get<RectTransform>("btn_start").GetComponent<LButton>();
		m_cellElement = AddComponent<TableComponent<ActDispatchAreaListItem>>();
		m_listArea = bind.Get<RectTransform>("list_area").GetComponent<LGridView>();
		foreach (KeyValuePair<int, TDGameEventsKiboTourGroup> item in TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance())
		{
			_ = item.Value;
			areaList.Add(item.Value);
		}
		areaList.Sort((TDGameEventsKiboTourGroup a, TDGameEventsKiboTourGroup b) => a.id - b.id);
		LGridView listArea = m_listArea;
		listArea.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listArea.cellOnUseDelegate, new CellOnUseDelegate(OnAreaUpdateItem));
		m_listArea.totalCount = areaList.Count;
		m_btnOnKeySet.Add = OnOneKeySet;
		petListView = bind.Get<RectTransform>("list_petBox").GetComponent<LoopListView2>();
		petListView.OnAddHandle = OnAddPetListViewItem;
		petListView.InitListView();
		m_btnPre.Add = OnPrePage;
		m_btnNext.Add = OnNextPage;
		m_btnPetEditClose.Add = OnBtnPetEditClose;
		UpdateDispatchInfo();
		EventAdapter<GameActDispatchSetEvents>.instance.Listen(GameActDispatchSetEvents.UpdateData, OnUpdateData);
		EventAdapter<GameActDispatchSetEvents>.instance.Listen(GameActDispatchSetEvents.DispatchSucess, OnDispatchSucess);
		GotoSelectArea(GetShowAreaId());
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<GameActDispatchSetEvents>.instance.Cancel(GameActDispatchSetEvents.UpdateData, OnUpdateData);
		EventAdapter<GameActDispatchSetEvents>.instance.Cancel(GameActDispatchSetEvents.DispatchSucess, OnDispatchSucess);
	}

	private void OnDispatchSucess(GameActDispatchSetEvents id, VarList list)
	{
		m_gbDispatchEffect.Value = true;
	}

	private void OnBtnClose()
	{
		UIManager.Close("PageGameActkiboDispatchSet");
	}

	private void ResetSlot()
	{
		store.slotPetList.Clear();
		if (store.CurTourData != null && store.CurTourData.petIds != null)
		{
			store.slotPetList = store.GetPetListInIds(store.CurTourData.petIds.ToList());
			store.SortPets(store.slotPetList);
		}
	}

	private int GetShowAreaId()
	{
		List<TourGroup> travelList = store.GetTravelList();
		for (int i = 0; i < travelList.Count; i++)
		{
			if (travelList.get_Item(i).state == ActivityRewardState.ArsFinish)
			{
				return (int)travelList.get_Item(i).tourId;
			}
		}
		for (int j = 0; j < areaList.Count; j++)
		{
			if (store.GetAreaState(areaList.get_Item(j).id) < 0)
			{
				return areaList.get_Item(j).id;
			}
		}
		return areaList.get_Item(0).id;
	}

	private void OnUpdateData(GameActDispatchSetEvents id, VarList list)
	{
		foreach (ActDispatchAreaListItem areaItem in areaItemList)
		{
			if (areaItem.gameObject.activeSelf)
			{
				areaItem.Refresh();
				if (areaItem.IsSelect)
				{
					areaItem.DoClick();
				}
			}
		}
	}

	private void OnBtnPetEditClose()
	{
		m_gbPet.Value = false;
	}

	private void UpdateDispatchInfo()
	{
		m_gbRewardState.Value = false;
		m_gbDispatchingState.Value = false;
		m_gbFreeState.Value = false;
		m_gbCountLimitState.Value = false;
		string format = "<color=red>{0}</color>";
		string text = "";
		string text2 = string.Format(TDWordsTable.GetValue("notice_kibo_tour_text_10"), store.GetDispatchingCount(), store.SameTravelMaxCount);
		text = ((store.GetDispatchingCount() < store.SameTravelMaxCount) ? text2 : string.Format(format, text2));
		m_txtDispatchCount.Value = text;
		btnStart.onClick.RemoveAllListeners();
		btnStart.onClick.AddListener(OnBtnStart);
		m_btnCancelDispatch.Remove = OnCancelDisptch;
		m_btnGetReward.Remove = OnGetReward;
		m_btnCancelDispatch.Add = OnCancelDisptch;
		m_btnGetReward.Add = OnGetReward;
		if (store.GetDispatchCompleteCount() >= store.MaxTravelCount)
		{
			m_gbCountLimitState.Value = true;
			return;
		}
		switch (store.getTravelState(store.CurrAreaCfg.id))
		{
		case 1:
			m_gbRewardState.Value = true;
			break;
		case 0:
		{
			m_gbDispatchingState.Value = true;
			DateTime dateTime = TimeUtility.TimestampToLocalDateTime(store.CurTourData.endTime);
			DateTime dateTime2 = TimeUtility.TimestampToLocalDateTime(TimeUtility.NowServer);
			string key = ((dateTime.Date > dateTime2.Date) ? "notice_kibo_tour_text_8" : "notice_kibo_tour_text_9");
			m_txtDispatchingTimeDes.Value = string.Format(TDWordsTable.GetValue(key), dateTime.Hour);
			break;
		}
		default:
			m_gbFreeState.Value = true;
			break;
		}
	}

	private void OnCancelDisptch()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_kibo_tour_text_5");
		pageCommonTipParams.confirmCallback = () =>
		{
			store.SendCSKiboTourCancel(store.CurTourData.tourId);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnGetReward()
	{
		m_btnGetReward.Remove = OnGetReward;
		store.SendCSKiboTourReward(store.CurTourData.tourId);
	}

	private void OnBtnStart()
	{
		if (store.slotPetList.Count == 0)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_kibo_tour_text_3"));
			AzurWorld.PriorityQueueManager.Freeze(isFreeze: false, 1);
			return;
		}
		((Action)(() =>
		{
			if (store.slotPetList.Count < 6)
			{
				PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_kibo_tour_text_4");
				pageCommonTipParams.confirmCallback = () =>
				{
					store.TryDispatch();
				};
				GameUtil.ShowCommonTip(pageCommonTipParams);
			}
			else
			{
				store.TryDispatch();
			}
		}))();
	}

	private void OnOneKeySet()
	{
		List<PetData> petList = store.GetPetList();
		store.slotPetList.Clear();
		store.SortPets(petList);
		for (int i = 0; i < petList.Count; i++)
		{
			if (store.slotPetList.Count < 6 && !store.IsDispatching(petList.get_Item(i)))
			{
				store.slotPetList.Add(petList.get_Item(i));
			}
		}
		UpdateSlotList();
	}

	private void UpdateSlotList()
	{
		store.SortPets(store.slotPetList);
		for (int i = 0; i < slotSelectList.Count; i++)
		{
			slotSelectList.get_Item(i).Pet = ((store.slotPetList.Count > i) ? store.slotPetList.get_Item(i) : null);
		}
		m_listSetSlot.Count = slotSelectList.Count;
	}

	private void OnAreaUpdateItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0)
		{
			ActDispatchAreaListItem actDispatchAreaListItem = m_cellElement.Spawn(cell.gameObject);
			if (!areaItemList.Contains(actDispatchAreaListItem))
			{
				areaItemList.Add(actDispatchAreaListItem);
			}
			actDispatchAreaListItem.SetData(areaList.get_Item(id), id, OnSelectArea);
		}
	}

	private void GotoSelectArea(int areaId)
	{
		TDGameEventsKiboTourGroup data = TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetData(areaId);
		int index = areaList.FindIndex((TDGameEventsKiboTourGroup item) => item.id == areaId);
		store.SelectArea(data);
		m_listArea.ScrollToCell(index, 2.1474836E+09f);
		foreach (ActDispatchAreaListItem areaItem in areaItemList)
		{
			if (areaItem.gameObject.activeSelf && areaItem.Info.id == areaId)
			{
				DoSelectArea(areaItem);
			}
		}
	}

	private void OnSelectArea(ActDispatchAreaListItem item, bool isClick)
	{
		if (isClick && isChange && store.slotPetList.Count > 0 && store.GetAreaState(store.CurrAreaCfg.id) < 0)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_kibo_tour_text_2");
			pageCommonTipParams.confirmCallback = () =>
			{
				DoSelectArea(item, isClick);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			DoSelectArea(item, isClick);
		}
	}

	private void DoSelectArea(ActDispatchAreaListItem item, bool isClick = false)
	{
		bool flag = false;
		if (store.CurrAreaCfg != null && store.CurrAreaCfg.id != item.Info.id)
		{
			isChange = false;
			flag = true;
		}
		store.SelectArea(item.Info);
		if (flag)
		{
			ResetSlot();
		}
		UpdateArea();
		if (m_currAreaItem != null)
		{
			m_currAreaItem.Refresh();
		}
		m_currAreaItem = item;
		m_currAreaItem.Refresh();
	}

	private void UpdateArea()
	{
		m_txtAreaDes.Value = store.CurrAreaCfg.desc.value;
		m_imgArea.Value = store.CurrAreaCfg.icon[0];
		m_listArr.Count = store.CurrAreaCfg.element.Count;
		m_rewardDataList = DataUtil.ParseRewardConfig(store.CurrAreaCfg.reward);
		m_listReward.Count = m_rewardDataList.Count;
		UpdateSlotList();
		UpdateDispatchInfo();
	}

	private void OnRewardUpdateItem(GameObject cell, int index, bool isReload, ActDispatchRewardListItem item)
	{
		_ = cell.gameObject;
		item.SetData(m_rewardDataList.get_Item(index));
	}

	private void OnSlotUpdateItem(GameObject cell, int index, bool isReload, ActDispatchSetSlotListItem item)
	{
		_ = cell.gameObject;
		PetData pet = null;
		if (store.slotPetList != null && index < store.slotPetList.Count)
		{
			pet = store.slotPetList.get_Item(index);
		}
		SelectPetInfo selectPetInfo = slotSelectList.get_Item(index);
		selectPetInfo.Pet = pet;
		item.SetData(selectPetInfo, index, OnSlotClick);
	}

	private void OnSlotClick(ActDispatchSetSlotListItem item)
	{
		if (store.getTravelState(store.CurrAreaCfg.id) < 0)
		{
			InitPetPage();
			if (slotItem != null)
			{
				slotItem.Refresh();
			}
			slotItem = item;
			if (slotItem != null)
			{
				slotItem.Refresh();
			}
			m_gbPet.Value = true;
			petListView.SetListItemCount(pageCount);
			RefreshPetBoxs();
		}
	}

	private void InitSelectPetList()
	{
		List<PetData> list = new List<PetData>(store.GetPetList());
		for (int i = 0; i < list.Count; i++)
		{
			new List<SelectPetInfo>();
			selectPetList.Add(new SelectPetInfo());
		}
	}

	private void InitPetPage()
	{
		petPageList.Clear();
		List<PetData> list = new List<PetData>(store.GetPetList());
		store.SortPets(list, (PetData a, PetData b) =>
		{
			if (FindPet(a.guid) >= 0 && FindPet(b.guid) < 0)
			{
				return -1;
			}
			return (FindPet(a.guid) < 0 && FindPet(b.guid) >= 0) ? 1 : 0;
		});
		for (int num = 0; num < selectPetList.Count; num++)
		{
			selectPetList.get_Item(num).Pet = list.get_Item(num);
			selectPetList.get_Item(num).IsSelect = FindPet(list.get_Item(num)) >= 0;
		}
		int count = selectPetList.Count;
		pageCount = Mathf.CeilToInt((float)count * 1f / 30f);
		int num2 = 0;
		for (int num3 = 0; num3 < pageCount; num3++)
		{
			List<SelectPetInfo> list2 = new List<SelectPetInfo>();
			petPageList.Add(list2);
			for (int num4 = 0; num4 < 30; num4++)
			{
				if (num2 >= count)
				{
					break;
				}
				list2.Add(selectPetList.get_Item(num2));
				num2++;
			}
		}
	}

	private void OnAddPetListViewItem(int index, LoopListViewItem2 item)
	{
		DispatchSetCellPetBox dispatchSetCellPetBox = petBox.Spawn(item.gameObject, index);
		dispatchSetCellPetBox.SetData(petPageList.get_Item(index), index, OnClickPet);
		petBoxDict.set_Item(dispatchSetCellPetBox.gameObject.GetHashCode(), dispatchSetCellPetBox);
	}

	private void RefreshPetBoxs()
	{
		if (!isFirstOpen && petBoxDict.Count > 0)
		{
			foreach (DispatchSetCellPetBox value in petBoxDict.Values)
			{
				value.Refresh();
			}
		}
		isFirstOpen = false;
	}

	private bool FindPetCall(PetData pet, PetData pet1)
	{
		if (pet.guid == pet1.guid)
		{
			return true;
		}
		return false;
	}

	private int FindPet(PetData pet)
	{
		return store.slotPetList.FindIndex((PetData d) => d.guid == pet.guid);
	}

	private int FindPet(ulong guid)
	{
		return store.slotPetList.FindIndex((PetData d) => d.guid == guid);
	}

	private void RemovePet(PetData pet)
	{
		store.slotPetList.RemoveAt(FindPet(pet));
	}

	private void OnClickPet(PetData pet, bool isSelect)
	{
		isChange = true;
		if (isSelect)
		{
			if (FindPet(pet) < 0)
			{
				store.slotPetList.Add(pet);
			}
		}
		else
		{
			RemovePet(pet);
		}
		UpdateSlotList();
	}

	private void OnPrePage()
	{
		UpdatePage(-1);
	}

	private void OnNextPage()
	{
		UpdatePage(1);
	}

	private void UpdatePage(int step)
	{
		int num = curPetPageIndex + step;
		if (num >= 0 && num < pageCount)
		{
			curPetPageIndex = num;
			petListView.SetSnapTargetItemIndex(num);
		}
	}

	private void OnAttUpdateItem(GameObject cell, int index, bool isReload, ActDispatchAttListItem item)
	{
		_ = cell.gameObject;
		item.SetData(store.CurrAreaCfg.element.get_Item(index), index);
	}

	private void OnExitClick()
	{
	}
}
