using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIFriend_Application : UIBaseNode
{
	protected class UIB_UIFriend_Application
	{
		public ExLoopVerticalScrollRect loopVSRFriendApplication { get; protected set; }

		public GameObject empty { get; protected set; }

		public ExButton allClearBtn { get; protected set; }

		public ExButton allAcceptBtn { get; protected set; }

		public ExText friendApplyNum { get; protected set; }

		public ExText totalFriendApplyNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVSRFriendApplication", out var value);
			loopVSRFriendApplication = value;
			__binding.TryGetVariableValue<GameObject>("empty", out var value2);
			empty = value2;
			__binding.TryGetVariableValue<ExButton>("allClearBtn", out var value3);
			allClearBtn = value3;
			__binding.TryGetVariableValue<ExButton>("allAcceptBtn", out var value4);
			allAcceptBtn = value4;
			__binding.TryGetVariableValue<ExText>("friendApplyNum", out var value5);
			friendApplyNum = value5;
			__binding.TryGetVariableValue<ExText>("totalFriendApplyNum", out var value6);
			totalFriendApplyNum = value6;
		}
	}

	private LoopScrollAdapter<UI_FriendApplicationMould> friendCells;

	private bool _isProcessing;

	protected UIB_UIFriend_Application ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public List<FriendPOD> friendApplyList { get; set; } = new List<FriendPOD>(32);

	protected override void BeforeInit()
	{
		ui = new UIB_UIFriend_Application();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		friendCells = InitLoopScroll<UI_FriendApplicationMould>(ui.loopVSRFriendApplication, OnFriendApplyChanged);
	}

	protected override void OnShow()
	{
		ui.empty.SetActive(value: false);
		UpdateFriendCells();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.allClearBtn.AddClickEvent(OnClickAllClear);
		ui.allAcceptBtn.AddClickEvent(OnClickAllAccept);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.FriendChanged, OnFriendChanged);
	}

	protected override void OnDispose()
	{
		friendApplyList = null;
	}

	private void InitDataList()
	{
		friendApplyList.Clear();
		foreach (KeyValuePair<long, FriendPOD> friendApplyListDatum in Singleton<FriendModule>.Instance.GetFriendApplyListData())
		{
			friendApplyList.Add(friendApplyListDatum.Value);
		}
		friendApplyList.Sort(FriendModuleExtensions.CompareFriendDisplayOrder);
	}

	private void OnFriendApplyChanged(UI_FriendApplicationMould module, int arg2)
	{
		FriendPOD data = friendApplyList.get_Item(arg2);
		module.Show(data);
	}

	internal void UpdateFriendCells()
	{
		InitDataList();
		friendCells.RefillCells(friendApplyList.Count);
		ui.empty.SetActive(friendApplyList.Count == 0);
		ui.friendApplyNum.text = friendApplyList.Count.ToString();
		ui.totalFriendApplyNum.text = $"/{TableCenter.global.FriendParam.get_Item(1)}";
	}

	private void OnFriendChanged()
	{
		if (isActive)
		{
			UpdateFriendCells();
		}
	}

	private void OnClickAllAccept()
	{
		if (!_isProcessing && friendApplyList.Count != 0)
		{
			AcceptAllApplications().Forget();
		}
	}

	private async UniTaskVoid AcceptAllApplications()
	{
		SetProcessing(value: true);
		try
		{
			List<long> applicationIds = new List<long>(friendApplyList.Count);
			for (int i = 0; i < friendApplyList.Count; i++)
			{
				applicationIds.Add(friendApplyList.get_Item(i).id);
			}
			int friendCountBeforeAccept = Singleton<FriendModule>.Instance.GetFriendListData().Count;
			CNetCentralFriend.DealWithApplyResultData dealWithApplyResultData = await FriendModule.NetCore.CS_dealWithApply(applicationIds, allow: true);
			if (dealWithApplyResultData.IsCanceled)
			{
				return;
			}
			int num = dealWithApplyResultData.successIds?.Count ?? 0;
			if (num == applicationIds.Count)
			{
				NoticeModule.ShowNoticeNoCall(APIUIFriend.Notice_Accept_All_Success);
				return;
			}
			int num2 = TableCenter.global.FriendParam.get_Item(0);
			if (friendCountBeforeAccept + num >= num2)
			{
				NoticeModule.ShowNoticeNoCall(APIUIFriend.Notice_Friend_Count_Full);
			}
			else
			{
				NoticeModule.ShowNoticeNoCall(APIUIFriend.Notice_Accept_All_Partial_Fail);
			}
		}
		finally
		{
			SetProcessing(value: false);
			if (isActive)
			{
				UpdateFriendCells();
			}
		}
	}

	private void OnClickAllClear()
	{
		if (!_isProcessing && friendApplyList.Count != 0)
		{
			ClearAllApplications().Forget();
		}
	}

	private async UniTaskVoid ClearAllApplications()
	{
		SetProcessing(value: true);
		try
		{
			List<long> list = new List<long>(friendApplyList.Count);
			for (int i = 0; i < friendApplyList.Count; i++)
			{
				list.Add(friendApplyList.get_Item(i).id);
			}
			await FriendModule.NetCore.CS_dealWithApply(list, allow: false);
		}
		finally
		{
			SetProcessing(value: false);
			if (isActive)
			{
				UpdateFriendCells();
			}
		}
	}

	private void SetProcessing(bool value)
	{
		_isProcessing = value;
		ui.allClearBtn.interactable = !value;
		ui.allAcceptBtn.interactable = !value;
	}
}
