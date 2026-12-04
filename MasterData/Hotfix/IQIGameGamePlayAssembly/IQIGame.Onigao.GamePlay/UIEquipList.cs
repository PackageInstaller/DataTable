using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIEquipList : UIBaseWindow
{
	protected class UIB_UIEquipList
	{
		public GameObject topLeftBack { get; protected set; }

		public ExLoopVerticalScrollRect loopScrollRect { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExText textNum { get; protected set; }

		public ExButton btnSetting { get; protected set; }

		public GameObject buttonGroupOpt { get; protected set; }

		public ExButton btnDecompose { get; protected set; }

		public ExButton btnLock { get; protected set; }

		public GameObject decomposeState { get; protected set; }

		public ExButton btnCancelDecompose { get; protected set; }

		public ExButton btnExcuteDecompose { get; protected set; }

		public GameObject toggleQuickSelected { get; protected set; }

		public ExButton btnCancelLock { get; protected set; }

		public GameObject equipFilter { get; protected set; }

		public GameObject img_Bg2 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopScrollRect", out var value2);
			loopScrollRect = value2;
			__binding.TryGetVariableValue<GameObject>("empty", out var value3);
			empty = value3;
			__binding.TryGetVariableValue<ExText>("textNum", out var value4);
			textNum = value4;
			__binding.TryGetVariableValue<ExButton>("btnSetting", out var value5);
			btnSetting = value5;
			__binding.TryGetVariableValue<GameObject>("buttonGroupOpt", out var value6);
			buttonGroupOpt = value6;
			__binding.TryGetVariableValue<ExButton>("btnDecompose", out var value7);
			btnDecompose = value7;
			__binding.TryGetVariableValue<ExButton>("btnLock", out var value8);
			btnLock = value8;
			__binding.TryGetVariableValue<GameObject>("decomposeState", out var value9);
			decomposeState = value9;
			__binding.TryGetVariableValue<ExButton>("btnCancelDecompose", out var value10);
			btnCancelDecompose = value10;
			__binding.TryGetVariableValue<ExButton>("btnExcuteDecompose", out var value11);
			btnExcuteDecompose = value11;
			__binding.TryGetVariableValue<GameObject>("toggleQuickSelected", out var value12);
			toggleQuickSelected = value12;
			__binding.TryGetVariableValue<ExButton>("btnCancelLock", out var value13);
			btnCancelLock = value13;
			__binding.TryGetVariableValue<GameObject>("equipFilter", out var value14);
			equipFilter = value14;
			__binding.TryGetVariableValue<GameObject>("img_Bg2", out var value15);
			img_Bg2 = value15;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendLockBatch_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIEquipList _003C_003E4__this;

		public int version;

		public List<long> equipIds;

		public bool isLock;

		private UniTask<CNetEquip.LockEquipResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIEquipList uIEquipList = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<CNetEquip.LockEquipResultData>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011a;
				}
				if (!uIEquipList.IsCurrentLockOperation(version))
				{
					result = false;
				}
				else
				{
					for (int num2 = equipIds.Count - 1; num2 >= 0; num2--)
					{
						long num3 = equipIds.get_Item(num2);
						if (!Singleton<ItemModule>.Instance.TryGetItem(num3, out var item) || !(item is ItemEquipmentData itemEquipmentData) || itemEquipmentData.isLock == isLock)
						{
							equipIds.RemoveAt(num2);
							uIEquipList.pendingLockStates.Remove(num3);
						}
					}
					if (equipIds.Count != 0)
					{
						awaiter = EquipmentModule.NetCore.CS_lockEquip(equipIds, isLock).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_011a;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_011a:
				CNetEquip.LockEquipResultData result2 = awaiter.GetResult();
				if (!uIEquipList.IsCurrentLockOperation(version) || !result2.IsSuccess)
				{
					result = false;
				}
				else
				{
					List<long>.Enumerator enumerator = equipIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							long current = enumerator.Current;
							uIEquipList.pendingLockStates.Remove(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEquipList",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private LoopScrollAdapter<UIN_CommonEquip> loopEquips;

	private ListScrollAdapter<UIN_CommonToggle> quickSelecteds;

	private Dictionary<long, bool> pendingLockStates = new Dictionary<long, bool>();

	private bool isSavingLocks;

	private bool isConfirmingLeave;

	private int operationVersion;

	private UIN_TopLeftBack _leftBack;

	private List<ItemEquipmentData> dataList = new List<ItemEquipmentData>(8);

	private List<ItemEquipmentData> dataCurrList = new List<ItemEquipmentData>(8);

	private HashSet<long> dataSelected = new HashSet<long>(4);

	private UIN_EquipSortAndFilter _sortAndFilterNode;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_EquipList ud => _data as UD_EquipList;

	protected UIB_UIEquipList ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIEquipList();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		loopEquips = InitLoopScroll<UIN_CommonEquip>(ui.loopScrollRect, OnEquipChanged);
		quickSelecteds = InitListScroll<UIN_CommonToggle>(ui.toggleQuickSelected, OnDecomposeQuickSelectedChanged);
		ui.btnDecompose.onClick.AddListener(OnClick2Decompose);
		ui.btnLock.onClick.AddListener(OnClickLock);
		ui.btnCancelLock.onClick.AddListener(OnClickExitLock);
		ui.btnCancelDecompose.onClick.AddListener(OnClickCancelDecompose);
		ui.btnExcuteDecompose.onClick.AddListener(OnClickExecuteDecompose);
		_leftBack = InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_leftBack.customCloseAction = OnClickBack;
		_leftBack.customHomeAction = OnClickHome;
		_sortAndFilterNode = InitChildNode<UIN_EquipSortAndFilter>(ui.equipFilter, showFollowParent: true);
		_sortAndFilterNode.Show(OnClickFilterClear);
	}

	protected override void OnShow(UIBaseData data)
	{
		ResetLockOperation();
		ui.btnCancelLock.interactable = true;
		View();
	}

	protected override void OnHide()
	{
		ResetLockOperation();
	}

	private void ResetLockOperation()
	{
		operationVersion++;
		pendingLockStates.Clear();
		isSavingLocks = false;
		isConfirmingLeave = false;
	}

	protected override UIBaseData OnGetLeaveData()
	{
		UD_EquipList uD_EquipList = UD_EquipList.NewFromPool();
		UIEquipListType viewType = ((ud.viewType != UIEquipListType.Lock) ? ud.viewType : UIEquipListType.None);
		uD_EquipList.Sync(viewType, ud.filter, ud.sort);
		return uD_EquipList;
	}

	private void OnClickFilter()
	{
		OpenUI<UIEquipListScreen>(UD_EquipListCreen.Create(ud.filter));
	}

	private void OnClickFilterClear()
	{
		ud.SetDefaultFilter();
		Refresh();
	}

	private void OnClickSort()
	{
		OpenUI<UIEquipListSort>(UD_EquipListSort.Create(ud.sort));
	}

	private void OnClick2Decompose()
	{
		ud.viewType = UIEquipListType.Decompose;
		dataSelected.Clear();
		RefreshView();
		ViewDecomposeQuickSelect();
		Singleton<ItemModule>.Instance.ReorderEquipList(dataCurrList, ud.sort, (ItemEquipmentData x, ItemEquipmentData y) =>
		{
			if (x.isLock != y.isLock)
			{
				return x.isLock.CompareTo(y.isLock);
			}
			if (x.currWearer != null != (y.currWearer != null))
			{
				if (x.currWearer == null)
				{
					return -1;
				}
				return 1;
			}
			return (x.cfgData.Quality != y.cfgData.Quality) ? (-x.cfgData.Quality.CompareTo(y.cfgData.Quality)) : 0;
		});
		RefeshDataList();
	}

	private void OnClickCancelDecompose()
	{
		ud.viewType = UIEquipListType.None;
		dataSelected.Clear();
		RefreshView();
		Singleton<ItemModule>.Instance.ReorderEquipList(dataCurrList, ud.sort);
		RefeshDataList();
	}

	private void OnClickExecuteDecompose()
	{
		if (dataSelected.Count == 0)
		{
			NoticeModule.ShowNoticeNoCall(20041);
			return;
		}
		UD_UIEquipDecompose uData = UD_UIEquipDecompose.Create().AddRange(dataSelected);
		OpenUI<UIEquipDecompose>(uData);
	}

	private void OnClickLock()
	{
		if (!isSavingLocks && !isConfirmingLeave && ud.viewType == UIEquipListType.None)
		{
			pendingLockStates.Clear();
			ud.viewType = UIEquipListType.Lock;
			RefreshView();
			RefeshDataList();
		}
	}

	private void OnClickExitLock()
	{
		if (!isSavingLocks && !isConfirmingLeave && ud.viewType == UIEquipListType.Lock)
		{
			SaveLockChanges().Forget();
		}
	}

	private void OnClickBack()
	{
		LeaveWithLockCheck(isHome: false).Forget();
	}

	private void OnClickHome()
	{
		LeaveWithLockCheck(isHome: true).Forget();
	}

	private async UniTaskVoid LeaveWithLockCheck(bool isHome)
	{
		if (isSavingLocks || isConfirmingLeave)
		{
			return;
		}
		int version = operationVersion;
		isConfirmingLeave = true;
		try
		{
			if (ud.viewType == UIEquipListType.Lock)
			{
				ReconcileLockChanges();
				if (pendingLockStates.Count > 0 && (await NoticeModule.ShowNotice(20189) != NoticeResultType.Confirm || !IsCurrentLockOperation(version)))
				{
					return;
				}
			}
			pendingLockStates.Clear();
			if (isHome)
			{
				_leftBack.Home();
			}
			else
			{
				_leftBack.CloseUI();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (IsCurrentLockOperation(version))
			{
				isConfirmingLeave = false;
			}
		}
	}

	protected override void OnDispose()
	{
		ResetLockOperation();
		_leftBack = null;
		loopEquips = null;
		quickSelecteds = null;
		ClearDataList();
		ClearFilterDataList();
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<EquipSort>(MsgEventType.EquipSort, OnMsgEquipSort);
		uiMsgDispatcher.AddListener<EquipFilter>(MsgEventType.EquipFilter, OnMsgEquipFilter);
		uiMsgDispatcher.AddListener(MsgEventType.EquipDecomposeSuccess, OnMsgEquipDecomposeSuccess);
		uiMsgDispatcher.AddListener(MsgEventType.ItemChanged, OnItemsChanged);
	}

	private void OnItemsChanged()
	{
		if (isActive && ud != null)
		{
			ClearDataList();
			InitDataList();
			dataSelected.RemoveWhere((long id) => !Singleton<ItemModule>.Instance.TryGetItem(id, out var item) || !(item is ItemEquipmentData { isLock: false } itemEquipmentData) || itemEquipmentData.currWearer != null);
			ReconcileLockChanges();
			Refresh();
		}
	}

	private void OnMsgEquipSort(EquipSort sort)
	{
		if (!(ud.sort == sort))
		{
			ud.sort = sort;
			SortDataList();
			ViewDataList();
		}
	}

	private void OnMsgEquipFilter(EquipFilter filter)
	{
		if (!(ud.filter == filter))
		{
			ud.filter = filter;
			Refresh();
		}
	}

	private void OnMsgEquipDecomposeSuccess()
	{
		View();
	}

	private void View()
	{
		ClearDataList();
		ClearFilterDataList();
		InitDataList();
		Refresh();
	}

	private void ClearDataList()
	{
		dataList.Clear();
	}

	private void InitDataList()
	{
		GameDataCenter.PlayerData.item.GetEquipList(dataList);
	}

	private void Refresh()
	{
		_sortAndFilterNode.SyncSort(ud.sort, ud.filter);
		RefreshView();
		FilterDatalist();
		SortDataList();
		ViewDataList();
		ui.textNum.text = $"{dataCurrList.Count}/{dataList.Count}";
	}

	private void RefreshView()
	{
		bool active = ud.viewType == UIEquipListType.Decompose;
		ui.decomposeState.SetActive(active);
		bool active2 = ud.viewType == UIEquipListType.None;
		ui.btnDecompose.SetActive(active2);
		ui.btnLock.SetActive(ud.viewType == UIEquipListType.None);
		ui.btnCancelLock.SetActive(ud.viewType == UIEquipListType.Lock);
		ui.img_Bg2.SetActive(ud.viewType != UIEquipListType.None);
	}

	private void ClearFilterDataList()
	{
		dataCurrList.Clear();
		dataSelected.Clear();
	}

	private void FilterDatalist()
	{
		if (ud.viewType != UIEquipListType.Decompose)
		{
			dataSelected.Clear();
		}
		dataCurrList.Clear();
		dataCurrList = Singleton<ItemModule>.Instance.LeachEquipList(dataList, ud.filter, dataCurrList);
	}

	private void SortDataList()
	{
		Singleton<ItemModule>.Instance.ReorderEquipList(dataCurrList, ud.sort);
	}

	private void ViewDataList()
	{
		int count = dataCurrList.Count;
		loopEquips.RefillCells(count, -1);
		ui.empty.SetActive(count == 0);
	}

	private void RefeshDataList()
	{
		if (dataCurrList.Count != 0)
		{
			loopEquips.RefreshCells();
		}
	}

	private void OnEquipChanged(UIN_CommonEquip item, int index)
	{
		ItemEquipmentData itemEquipmentData = dataCurrList.get_Item(index);
		bool displayedLockState = GetDisplayedLockState(itemEquipmentData);
		bool isLockSelected = (ud.viewType == UIEquipListType.Lock) & displayedLockState;
		bool selected = ud.viewType == UIEquipListType.Decompose && dataSelected.Contains(itemEquipmentData.id);
		item.Show(itemEquipmentData, index);
		item.SetLockState(displayedLockState, isLockSelected);
		item.SetSelected(selected);
		item.SetCallClickSelf(OnEquipSelected);
		item.CheckRedPoint();
	}

	public bool IsItemSelected(long itemId)
	{
		if (ud.viewType == UIEquipListType.Decompose)
		{
			return dataSelected.Contains(itemId);
		}
		return false;
	}

	private void OnEquipSelected(int index, UIN_CommonEquip item)
	{
		if (isSavingLocks || isConfirmingLeave)
		{
			return;
		}
		ItemEquipmentData itemEquipmentData = dataCurrList.get_Item(index);
		if (item == null || itemEquipmentData == null)
		{
			return;
		}
		if (ud.viewType == UIEquipListType.None)
		{
			UD_EquipInfo uD_EquipInfo = UD_EquipInfo.NewFromPool();
			uD_EquipInfo.Sync(UIEquipInfoTabType.Details, itemEquipmentData, dataCurrList);
			OpenUI<UIEquipInfo>(uD_EquipInfo);
			return;
		}
		bool isLock = itemEquipmentData.isLock;
		if ((ud.viewType == UIEquipListType.Decompose) & isLock)
		{
			NoticeModule.ShowNoticeNoCall(20040);
		}
		else if (ud.viewType == UIEquipListType.Decompose && itemEquipmentData.currWearer != null)
		{
			NoticeModule.ShowNoticeNoCall(20089);
		}
		else if (ud.viewType == UIEquipListType.Lock)
		{
			bool flag = !GetDisplayedLockState(itemEquipmentData);
			if (flag == itemEquipmentData.isLock)
			{
				pendingLockStates.Remove(itemEquipmentData.id);
			}
			else
			{
				pendingLockStates.set_Item(itemEquipmentData.id, flag);
			}
			item.SetLockState(flag, flag);
		}
		else
		{
			bool flag2 = dataSelected.Contains(itemEquipmentData.id);
			if (flag2)
			{
				dataSelected.Remove(itemEquipmentData.id);
			}
			else
			{
				dataSelected.Add(itemEquipmentData.id);
			}
			item.SetSelected(!flag2);
		}
	}

	private void ViewDecomposeQuickSelect()
	{
		quickSelecteds.RefillCells(APIUIEquip.DecomposeQuickSelectedTabs.Length);
	}

	private void OnDecomposeQuickSelectedChanged(UIN_CommonToggle item, int index)
	{
		string label = APIUIEquip.DecomposeQuickSelectedTabs[index];
		item.SetDefaultIsOn(isOn: false);
		item.SetCallOnValChanged(OnDecomposeQuickSelectedSelected);
		item.Show(index, label);
	}

	private void OnDecomposeQuickSelectedSelected(int index, bool isOn)
	{
		if (ud.viewType == UIEquipListType.Decompose)
		{
			int quality = 2 + index;
			RefreshDecomposeQuickSelected(quality, isOn);
		}
	}

	private void RefreshDecomposeQuickSelected(int quality, bool isSelected)
	{
		if (!isSelected && dataSelected.Count == 0)
		{
			return;
		}
		foreach (ItemEquipmentData dataCurr in dataCurrList)
		{
			if (!dataCurr.isLock && dataCurr.currWearer == null && dataCurr.cfgData.Quality == quality)
			{
				if (isSelected)
				{
					dataSelected.Add(dataCurr.id);
				}
				else
				{
					dataSelected.Remove(dataCurr.id);
				}
			}
		}
		loopEquips.RefreshCells();
	}

	private bool GetDisplayedLockState(ItemEquipmentData data)
	{
		if (ud.viewType == UIEquipListType.Lock && pendingLockStates.TryGetValue(data.id, out var value))
		{
			return value;
		}
		return data.isLock;
	}

	private bool IsCurrentLockOperation(int version)
	{
		if (version == operationVersion)
		{
			return isActive;
		}
		return false;
	}

	private void ReconcileLockChanges()
	{
		if (pendingLockStates.Count == 0)
		{
			return;
		}
		List<long> list = ListPool<long>.Get();
		try
		{
			foreach (KeyValuePair<long, bool> pendingLockState in pendingLockStates)
			{
				if (!Singleton<ItemModule>.Instance.TryGetItem(pendingLockState.Key, out var item) || !(item is ItemEquipmentData itemEquipmentData) || itemEquipmentData.isLock == pendingLockState.Value)
				{
					list.Add(pendingLockState.Key);
				}
			}
			foreach (long item2 in list)
			{
				pendingLockStates.Remove(item2);
			}
		}
		finally
		{
			ListPool<long>.Put(list);
		}
	}

	private async UniTaskVoid SaveLockChanges()
	{
		int version = operationVersion;
		isSavingLocks = true;
		ui.btnCancelLock.interactable = false;
		List<long> lockIds = ListPool<long>.Get();
		List<long> unlockIds = ListPool<long>.Get();
		try
		{
			ReconcileLockChanges();
			foreach (KeyValuePair<long, bool> pendingLockState in pendingLockStates)
			{
				if (pendingLockState.Value)
				{
					lockIds.Add(pendingLockState.Key);
				}
				else
				{
					unlockIds.Add(pendingLockState.Key);
				}
			}
			if (await SendLockBatch(lockIds, isLock: true, version) && await SendLockBatch(unlockIds, isLock: false, version))
			{
				pendingLockStates.Clear();
				ud.viewType = UIEquipListType.None;
				RefreshView();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ListPool<long>.Put(lockIds);
			ListPool<long>.Put(unlockIds);
			if (IsCurrentLockOperation(version))
			{
				isSavingLocks = false;
				ui.btnCancelLock.interactable = true;
				RefeshDataList();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSendLockBatch_003Ed__67))]
	private UniTask<bool> SendLockBatch(List<long> equipIds, bool isLock, int version)
	{
		_003CSendLockBatch_003Ed__67 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.equipIds = equipIds;
		stateMachine.isLock = isLock;
		stateMachine.version = version;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
