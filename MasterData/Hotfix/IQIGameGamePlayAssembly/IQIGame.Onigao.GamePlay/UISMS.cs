using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UISMS : UIBaseWindow
{
	protected class UIB_UISMS
	{
		public ExButtonBack backClose { get; protected set; }

		public ExButtonBack btnClose { get; protected set; }

		public ExLoopVerticalScrollRect soulList { get; protected set; }

		public ExToggle toggle_Like { get; protected set; }

		public ExButton button_Mail { get; protected set; }

		public ExButton button_Archive { get; protected set; }

		public ExLoopVerticalScrollRect msgList { get; protected set; }

		public GameObject startItem { get; protected set; }

		public GameObject tpye_Start { get; protected set; }

		public GameObject tpye_Reply { get; protected set; }

		public GameObject tpye_Reward { get; protected set; }

		public GameObject panel_Mail { get; protected set; }

		public GameObject panel_Archive { get; protected set; }

		public ExText mailNum { get; protected set; }

		public GameObject replyItem { get; protected set; }

		public GameObject panel_ArchiveInfo { get; protected set; }

		public ExButton button_Reward { get; protected set; }

		public ExToggle toggleSoul { get; protected set; }

		public ExToggle toggleNpc { get; protected set; }

		public GameObject panel_ImagePreview { get; protected set; }

		public ExButton button_ImagePreviewClose { get; protected set; }

		public ExRawImage image_ImagePreview { get; protected set; }

		public GameObject panel_Info { get; protected set; }

		public ExButtonBack archiveBtnClose { get; protected set; }

		public GameObject quest { get; protected set; }

		public GameObject reward { get; protected set; }

		public ExButton button_Quest { get; protected set; }

		public ExText text_QuestName { get; protected set; }

		public GameObject noMailImg { get; protected set; }

		public GameObject inProgress { get; protected set; }

		public GameObject tpye_Finished { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("backClose", out var value);
			backClose = value;
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value2);
			btnClose = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("soulList", out var value3);
			soulList = value3;
			__binding.TryGetVariableValue<ExToggle>("toggle_Like", out var value4);
			toggle_Like = value4;
			__binding.TryGetVariableValue<ExButton>("button_Mail", out var value5);
			button_Mail = value5;
			__binding.TryGetVariableValue<ExButton>("button_Archive", out var value6);
			button_Archive = value6;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("msgList", out var value7);
			msgList = value7;
			__binding.TryGetVariableValue<GameObject>("startItem", out var value8);
			startItem = value8;
			__binding.TryGetVariableValue<GameObject>("tpye_Start", out var value9);
			tpye_Start = value9;
			__binding.TryGetVariableValue<GameObject>("tpye_Reply", out var value10);
			tpye_Reply = value10;
			__binding.TryGetVariableValue<GameObject>("tpye_Reward", out var value11);
			tpye_Reward = value11;
			__binding.TryGetVariableValue<GameObject>("panel_Mail", out var value12);
			panel_Mail = value12;
			__binding.TryGetVariableValue<GameObject>("panel_Archive", out var value13);
			panel_Archive = value13;
			__binding.TryGetVariableValue<ExText>("mailNum", out var value14);
			mailNum = value14;
			__binding.TryGetVariableValue<GameObject>("replyItem", out var value15);
			replyItem = value15;
			__binding.TryGetVariableValue<GameObject>("panel_ArchiveInfo", out var value16);
			panel_ArchiveInfo = value16;
			__binding.TryGetVariableValue<ExButton>("button_Reward", out var value17);
			button_Reward = value17;
			__binding.TryGetVariableValue<ExToggle>("toggleSoul", out var value18);
			toggleSoul = value18;
			__binding.TryGetVariableValue<ExToggle>("toggleNpc", out var value19);
			toggleNpc = value19;
			__binding.TryGetVariableValue<GameObject>("panel_ImagePreview", out var value20);
			panel_ImagePreview = value20;
			__binding.TryGetVariableValue<ExButton>("button_ImagePreviewClose", out var value21);
			button_ImagePreviewClose = value21;
			__binding.TryGetVariableValue<ExRawImage>("image_ImagePreview", out var value22);
			image_ImagePreview = value22;
			__binding.TryGetVariableValue<GameObject>("panel_Info", out var value23);
			panel_Info = value23;
			__binding.TryGetVariableValue<ExButtonBack>("archiveBtnClose", out var value24);
			archiveBtnClose = value24;
			__binding.TryGetVariableValue<GameObject>("quest", out var value25);
			quest = value25;
			__binding.TryGetVariableValue<GameObject>("reward", out var value26);
			reward = value26;
			__binding.TryGetVariableValue<ExButton>("button_Quest", out var value27);
			button_Quest = value27;
			__binding.TryGetVariableValue<ExText>("text_QuestName", out var value28);
			text_QuestName = value28;
			__binding.TryGetVariableValue<GameObject>("noMailImg", out var value29);
			noMailImg = value29;
			__binding.TryGetVariableValue<GameObject>("inProgress", out var value30);
			inProgress = value30;
			__binding.TryGetVariableValue<GameObject>("tpye_Finished", out var value31);
			tpye_Finished = value31;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForPlayerSelection_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public UISMS _003C_003E4__this;

		public CancellationTokenSource cts;

		public int smsId;

		private int _003CselectedId_003E5__2;

		private UniTask<int>.Awaiter _003C_003Eu__1;

		private UniTask<CNetSms.SendResultData>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UISMS uISMS = _003C_003E4__this;
			int result2;
			try
			{
				UniTask<CNetSms.SendResultData>.Awaiter awaiter;
				UniTask<int>.Awaiter awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0130;
					}
					uISMS._waitSelectionTcs = new UniTaskCompletionSource<int>();
					uISMS._isWaitingSelection = true;
					awaiter2 = uISMS._waitSelectionTcs.Task.GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				int result = awaiter2.GetResult();
				_003CselectedId_003E5__2 = result;
				if (uISMS.IsCurrentSmsTask(cts))
				{
					awaiter = SMSModule.NetCore.CS_send(uISMS.currentReadDialog.SMSId, Singleton<SMSModule>.Instance.GetSmsSelectCount(smsId), _003CselectedId_003E5__2).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0130;
				}
				result2 = -1;
				goto end_IL_000e;
				IL_0130:
				CNetSms.SendResultData result3 = awaiter.GetResult();
				if (!uISMS.IsCurrentSmsTask(cts))
				{
					result2 = -1;
				}
				else if (result3.IsSuccess)
				{
					uISMS.ui.tpye_Reply.SetActive(value: false);
					uISMS._isWaitingSelection = false;
					if (uISMS.currentReadDialog.OptionsReward.Count > _003CselectedId_003E5__2 && uISMS.currentReadDialog.OptionsReward.get_Item(_003CselectedId_003E5__2) > 0)
					{
						NoticeModule.ShowFloatItemOrKeyItem(APIUISMS.SMSRewardItemCid, uISMS.currentReadDialog.OptionsReward.get_Item(_003CselectedId_003E5__2));
					}
					Singleton<SMSModule>.Instance.AddSmsSelect(smsId, uISMS.currentReadDialog.Id, _003CselectedId_003E5__2);
					Singleton<SMSModule>.Instance.SaveHistory();
					result2 = _003CselectedId_003E5__2;
				}
				else
				{
					result2 = -1;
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
			_003C_003Et__builder.SetResult(result2);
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
		prefabName = "UISMS",
		layer = EUILayer.Normal,
		isFullScreen = true,
		blurType = UIBlurType.All,
		blurDownSampling = 4
	};

	private LoopScrollAdapter<UIN_SMSSoulItem> _soulListAdapter;

	private LoopScrollAdapter<UIN_SMSItem> _msgListAdapter;

	private ListScrollAdapter<UIN_SMSStartItem> _startListAdapter;

	private ListScrollAdapter<UIN_SMSReplyItem> _replyListAdapter;

	private UIN_SMSMail _smsMail;

	private UIN_SMSArchive _smsArchive;

	private UIN_SMSArchiveInfo _smsArchiveInfo;

	private List<SmsSenderData> _smsSoulsData;

	private List<int> _smsDialogData;

	private List<int> _smsActiveList;

	private SmsSenderData _currentSenderData;

	private int _currentSoulType = 1;

	private bool _isRefreshingSoulOrder;

	private int _currentSmsId;

	private int _lastSmsId;

	private CfgSMSDialog currentReadDialog;

	private bool _isSendingLike;

	private bool _isHandlingSmsEndAction;

	private bool _isPlayingSmsReplay;

	private uint _waitSmsTimer;

	private UniTaskCompletionSource<int> _waitSelectionTcs;

	private bool _isWaitingSelection;

	private bool _isStartingSms;

	private CancellationTokenSource _cts;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UISMS ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UISMS();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_soulListAdapter = InitLoopScroll<UIN_SMSSoulItem>(ui.soulList, OnSoulListCellChanged);
		_soulListAdapter.InitSelector(UnitSelectType.ByExToggle, OnSoulListCellSelected);
		_msgListAdapter = InitLoopScroll<UIN_SMSItem>(ui.msgList, OnSmsListCellChanged);
		_startListAdapter = InitListScroll<UIN_SMSStartItem>(ui.startItem, OnSmsStartCellChanged);
		_replyListAdapter = InitListScroll<UIN_SMSReplyItem>(ui.replyItem, OnSmsReplyCellChanged);
		_smsMail = InitChildNode<UIN_SMSMail>(ui.panel_Mail);
		_smsArchive = InitChildNode<UIN_SMSArchive>(ui.panel_Archive);
		_smsArchiveInfo = InitChildNode<UIN_SMSArchiveInfo>(ui.panel_ArchiveInfo);
		_smsArchiveInfo.SetImageClickHandler(ShowImagePreview);
		RefreshMailNum();
		HideImagePreview();
	}

	protected override void OnShow(UIBaseData data)
	{
		Singleton<SMSModule>.Instance.SetSmsWindowOpen(isOpen: true);
		ui.panel_Info.SetActive(value: true);
		_soulListAdapter.SetActive(isActive: true);
		_smsArchiveInfo.Hide();
		if (data is UD_SMS uD_SMS)
		{
			RefreshSoulList(1, uD_SMS.npcCid);
		}
		else
		{
			RefreshSoulList(1);
		}
	}

	protected override void OnHide()
	{
		Singleton<SMSModule>.Instance.SetSmsWindowOpen(isOpen: false);
		HideImagePreview();
		_smsArchiveInfo.Hide();
		_isPlayingSmsReplay = false;
		ui.panel_Info.SetActive(value: true);
		_soulListAdapter.SetActive(isActive: true);
		ClearAll();
		Singleton<SMSModule>.Instance.SaveHistory();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.backClose.onClick.AddListener(OnClickClose);
		ui.btnClose.onClick.AddListener(OnClickClose);
		ui.archiveBtnClose.onClick.AddListener(OnClickArchiveInfoClose);
		ui.button_Mail.onClick.AddListener(OnClickSMSBtn);
		ui.button_Archive.onClick.AddListener(OnClickArchiveBtn);
		ui.toggle_Like.onValueChanged.AddListener(OnLikeToggle);
		ui.toggle_Like.funcCheckIsCanClick = CheckLikeToggleCanClick;
		ui.button_Reward.onClick.AddListener(OnClickGetReward);
		ui.button_Quest.onClick.AddListener(OnClickAcceptQuest);
		ui.toggleSoul.onValueChanged.AddListener(OnSoulToggle);
		ui.toggleNpc.funcCheckIsCanClick = CheckNpcToggleCanClick;
		ui.toggleNpc.onValueChanged.AddListener(OnNpcToggle);
		ui.button_ImagePreviewClose.onClick.AddListener(HideImagePreview);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int>(MsgEventType.SmsInsert, InsertSms);
		uiMsgDispatcher.AddListener<int>(MsgEventType.SmsNew, OnSmsStateChanged);
		uiMsgDispatcher.AddListener<int>(MsgEventType.SmsStartSpecial, PlaySpecialSms);
		uiMsgDispatcher.AddListener<int>(MsgEventType.SmsEndSpecial, EndSpecialSms);
		uiMsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, OnSmsQuestChanged);
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnSmsQuestChanged);
	}

	protected override void OnDispose()
	{
	}

	private void PlaySpecialSms(int smsId)
	{
		ui.panel_Info.SetActive(value: false);
		_smsArchiveInfo.SetData(smsId);
		_isPlayingSmsReplay = _smsArchiveInfo.IsReplay;
		_soulListAdapter.SetActive(!_isPlayingSmsReplay);
	}

	private void EndSpecialSms(int smsId)
	{
		_isPlayingSmsReplay = false;
		ui.panel_Info.SetActive(value: true);
		_soulListAdapter.SetActive(isActive: true);
		RefreshSoulListOrder();
	}

	private void OnSmsStateChanged(int smsId)
	{
		RefreshSoulListOrder();
	}

	private void OnSmsQuestChanged(List<QuestPOD> questList)
	{
		RefreshSoulListOrder();
	}

	private void OnSmsQuestChanged(QuestPOD questPod)
	{
		RefreshSoulListOrder();
	}

	private void InsertSms(int smsId)
	{
		RefreshSoulListOrder();
		if (_currentSmsId == smsId)
		{
			return;
		}
		CfgSMS cfgSMS = TableCenter.sms.Get(smsId);
		if (cfgSMS == null || _currentSenderData == null || cfgSMS.NpcId != _currentSenderData.npcId)
		{
			return;
		}
		if (_currentSmsId == -1)
		{
			_lastSmsId = 0;
		}
		else
		{
			CfgSMS cfgSMS2 = TableCenter.sms.Get(_currentSmsId);
			if (cfgSMS2 == null || (cfgSMS2.Type != 3 && !Singleton<SMSModule>.Instance.IsSmsFinished(_currentSmsId)))
			{
				return;
			}
			_lastSmsId = _currentSmsId;
		}
		ClearAll();
		currentReadDialog = null;
		foreach (SmsSenderData smsSoulsDatum in _smsSoulsData)
		{
			if (smsSoulsDatum.npcId == cfgSMS.NpcId)
			{
				_currentSenderData = smsSoulsDatum;
				break;
			}
		}
		_currentSmsId = smsId;
		StartSmsList().Forget();
	}

	private int SortSoulData(SmsSenderData soul1, SmsSenderData soul2)
	{
		if (soul1.care != soul2.care)
		{
			if (!soul1.care)
			{
				return 1;
			}
			return -1;
		}
		bool flag = Singleton<SMSModule>.Instance.HaveSmsToRead(soul1.npcId);
		bool flag2 = Singleton<SMSModule>.Instance.HaveSmsToRead(soul2.npcId);
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return soul1.npcId.CompareTo(soul2.npcId);
	}

	private void RefreshSoulList(int type, int npcId = -1)
	{
		_currentSoulType = type;
		RefillSoulList(npcId, preserveCurrentContent: false);
	}

	private void RefreshSoulListOrder()
	{
		if (!_isPlayingSmsReplay && _smsSoulsData != null)
		{
			RefillSoulList(_currentSenderData?.npcId ?? (-1), preserveCurrentContent: true);
		}
	}

	private void RefillSoulList(int selectedNpcId, bool preserveCurrentContent)
	{
		_smsSoulsData = Singleton<SMSModule>.Instance.GetSenderListByType(_currentSoulType);
		_smsSoulsData.Sort(SortSoulData);
		int startIndex = 0;
		if (selectedNpcId >= 0)
		{
			int num = _smsSoulsData.FindIndex((SmsSenderData data) => data.npcId == selectedNpcId);
			if (num >= 0)
			{
				startIndex = num;
			}
		}
		_isRefreshingSoulOrder = preserveCurrentContent && selectedNpcId >= 0;
		try
		{
			_soulListAdapter.RefillCellsToIndex(_smsSoulsData.Count, startIndex);
		}
		finally
		{
			_isRefreshingSoulOrder = false;
		}
		RefreshMailNum();
	}

	private void RefreshMailNum()
	{
		int num = ((_currentSenderData != null) ? Singleton<SMSModule>.Instance.GetSpecialSmsList(_currentSenderData.npcId).Count : 0);
		bool flag = num > 0;
		ui.mailNum.text = (flag ? num.ToString() : string.Empty);
		ui.mailNum.transform.parent.gameObject.SetActive(flag);
		ui.noMailImg.SetActive(!flag);
	}

	private async UniTask SendSmsEnd(int smsId)
	{
		CNetSms.CompleteResultData completeResultData = await SMSModule.NetCore.CS_complete(smsId);
		if (!completeResultData.IsSuccess)
		{
			return;
		}
		CfgSMS cfgSMS = TableCenter.sms.Get(smsId);
		if (cfgSMS != null)
		{
			NoticeModule.ShowFloatItemOrKeyItem(APIUISMS.SMSRewardItemCid, cfgSMS.Reward);
		}
		Singleton<SMSModule>.Instance.SetSmsCompleted(smsId);
		if (_currentSmsId == smsId)
		{
			ui.tpye_Reward.SetActive(value: false);
			SetSmsFinishedView(isFinished: true);
		}
		RefreshSoulListOrder();
		if (completeResultData.showItems.Count > 0)
		{
			NoticeModule.ShowUIItemGet(completeResultData.showItems);
		}
		if (_lastSmsId == 0)
		{
			return;
		}
		_currentSmsId = _lastSmsId;
		_lastSmsId = 0;
		int npcId = TableCenter.sms.Get(_currentSmsId).NpcId;
		if (_currentSenderData.npcId != npcId)
		{
			for (int i = 0; i < _smsSoulsData.Count; i++)
			{
				if (_smsSoulsData.get_Item(i).npcId == npcId)
				{
					_soulListAdapter.RefillCells(_smsSoulsData.Count, i);
					break;
				}
			}
		}
		else
		{
			StartSmsList().Forget();
		}
	}

	private void ShowSmsList()
	{
		SetSmsFinishedView(_currentSmsId > 0 && Singleton<SMSModule>.Instance.IsSmsFinished(_currentSmsId));
		_smsDialogData = Singleton<SMSModule>.Instance.GetReadedDialogList(_currentSenderData.npcId, _currentSmsId);
		_msgListAdapter.RefillCellsToIndex(_smsDialogData.Count, Math.Max(0, _smsDialogData.Count - 1));
	}

	private async UniTask StartSmsList()
	{
		ClearAll();
		SetSmsFinishedView(isFinished: false);
		CancellationTokenSource cts = (_cts = new CancellationTokenSource());
		SmsSenderData soulData = _currentSenderData;
		int smsId = _currentSmsId;
		try
		{
			if (soulData == null || !TableCenter.smsDialog.SmsIdMap.TryGetValue(smsId, out var value))
			{
				return;
			}
			_smsDialogData = Singleton<SMSModule>.Instance.GetReadedDialogList(soulData.npcId, smsId);
			if (_smsDialogData.Count <= 0)
			{
				_smsDialogData.Add(value.get_Item(0));
			}
			_msgListAdapter.RefillCellsToIndex(_smsDialogData.Count, Math.Max(0, _smsDialogData.Count - 1));
			UISMS uISMS = this;
			TbCfgSMSDialog smsDialog = TableCenter.smsDialog;
			List<int> smsDialogData = _smsDialogData;
			int index = smsDialogData.Count - 1;
			uISMS.currentReadDialog = smsDialog.Get(smsDialogData.get_Item(index));
			while (IsCurrentSmsTask(cts) && currentReadDialog.JumpID.get_Item(0) != -1)
			{
				if (cts.IsCancellationRequested)
				{
					Singleton<SMSModule>.Instance.SetHistoryData(soulData.npcId, smsId, currentReadDialog.Id);
					break;
				}
				ClearWaitTask();
				ClearWaitTimer();
				if (Singleton<SMSModule>.Instance.HasSelectionOptions(currentReadDialog))
				{
					ShowSelectionOptions();
					int num = await WaitForPlayerSelection(smsId, cts);
					if (!IsCurrentSmsTask(cts))
					{
						return;
					}
					if (num < 0 || num >= currentReadDialog.JumpID.Count)
					{
						continue;
					}
					currentReadDialog = TableCenter.smsDialog.Get(currentReadDialog.JumpID.get_Item(num));
				}
				else
				{
					float sMSInterval = APIUISMS.GetSMSInterval(currentReadDialog.Contents);
					_waitSmsTimer = ManagerCenter.Timer.StartOneTimer(sMSInterval);
					await _waitSmsTimer.AwaitTimer();
					if (!IsCurrentSmsTask(cts))
					{
						return;
					}
					currentReadDialog = TableCenter.smsDialog.Get(currentReadDialog.JumpID.get_Item(0));
				}
				UpdateReadStatus(currentReadDialog);
				Singleton<SMSModule>.Instance.SetHistoryData(soulData.npcId, smsId, currentReadDialog.Id);
				Singleton<SMSModule>.Instance.SaveHistory();
			}
			ClearWaitTask();
			ClearWaitTimer();
			if (currentReadDialog.JumpID.get_Item(0) == -1)
			{
				Singleton<SMSModule>.Instance.SetHistoryData(soulData.npcId, smsId, currentReadDialog.Id);
				Singleton<SMSModule>.Instance.SaveHistory();
				CfgSMS cfgSMS = TableCenter.sms.Get(smsId);
				bool flag = cfgSMS.ClaimReward.Count > 0;
				bool flag2 = cfgSMS.QuestID > 0;
				if (flag | flag2)
				{
					ui.reward.SetActive(flag);
					ui.quest.SetActive(flag2);
					ui.text_QuestName.text = ((!flag2) ? string.Empty : (TableCenter.quest.Get(cfgSMS.QuestID)?.Name ?? string.Empty));
					ui.tpye_Reward.SetActive(value: true);
					_soulListAdapter.RefreshCells();
				}
				else
				{
					await SendSmsEnd(smsId);
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (_cts == cts)
			{
				_cts = null;
				ClearWaitTask();
				ClearWaitTimer();
			}
			cts.Dispose();
		}
	}

	private bool IsCurrentSmsTask(CancellationTokenSource cts)
	{
		if (_cts == cts && cts != null)
		{
			return !cts.IsCancellationRequested;
		}
		return false;
	}

	private void ClearWaitTimer()
	{
		if (_waitSmsTimer != 0)
		{
			_waitSmsTimer.StopTimer();
			_waitSmsTimer = 0u;
		}
	}

	private void ClearWaitTask()
	{
		_waitSelectionTcs?.TrySetCanceled();
		_waitSelectionTcs = null;
		_isWaitingSelection = false;
	}

	private void ClearCts()
	{
		_cts?.Cancel();
		_cts?.Dispose();
		_cts = null;
	}

	private void ClearAll()
	{
		ClearCts();
		ClearWaitTask();
		ClearWaitTimer();
		_isStartingSms = false;
		_isSendingLike = false;
	}

	private void ShowSelectionOptions()
	{
		ui.tpye_Reply.SetActive(value: true);
		int num = 0;
		foreach (string optionsContent in currentReadDialog.OptionsContents)
		{
			if (!string.IsNullOrEmpty(optionsContent))
			{
				num++;
			}
		}
		_replyListAdapter.RefillCells(num);
	}

	[AsyncStateMachine(typeof(_003CWaitForPlayerSelection_003Ed__62))]
	private UniTask<int> WaitForPlayerSelection(int smsId, CancellationTokenSource cts)
	{
		_003CWaitForPlayerSelection_003Ed__62 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.smsId = smsId;
		stateMachine.cts = cts;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask StartReadSms(int smsId)
	{
		if (_isStartingSms)
		{
			return;
		}
		_isStartingSms = true;
		SmsSenderData soulData = _currentSenderData;
		try
		{
			CNetSms.ActiveSMSResultData activeSMSResultData = await SMSModule.NetCore.CS_activeSMS(smsId);
			if (soulData != null && _currentSenderData == soulData && activeSMSResultData.IsSuccess)
			{
				Singleton<SMSModule>.Instance.SetSmsReaded(smsId);
				_currentSmsId = smsId;
				ui.tpye_Start.SetActive(value: false);
				StartSmsList().Forget();
			}
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (_currentSenderData == soulData)
			{
				_isStartingSms = false;
			}
		}
	}

	private void OnPlayerStartSms(int optionId)
	{
		int smsId = _smsActiveList.get_Item(optionId);
		StartReadSms(smsId).Forget();
	}

	private void OnPlayerReplayed(int optionId)
	{
		if (_isWaitingSelection && _waitSelectionTcs != null)
		{
			_waitSelectionTcs.TrySetResult(optionId);
		}
	}

	private void UpdateReadStatus(CfgSMSDialog dialog)
	{
		_smsDialogData.Add(dialog.Id);
		_msgListAdapter.RefillCellsToIndex(_smsDialogData.Count, Math.Max(0, _smsDialogData.Count - 1));
	}

	private void OnSmsStartCellChanged(UIN_SMSStartItem cell, int index)
	{
		cell.SetData(_smsActiveList.get_Item(index), index, OnPlayerStartSms);
	}

	private void OnSmsReplyCellChanged(UIN_SMSReplyItem cell, int index)
	{
		cell.SetData(currentReadDialog.OptionsContents.get_Item(index), index, OnPlayerReplayed);
	}

	private void OnSoulListCellChanged(UIN_SMSSoulItem cell, int index)
	{
		cell.SetData(_smsSoulsData.get_Item(index));
	}

	private void SetSmsFinishedView(bool isFinished)
	{
		ui.inProgress.SetActive(!isFinished);
		ui.tpye_Finished.SetActive(isFinished);
	}

	private void ResetSmsShowUI()
	{
		ClearAll();
		currentReadDialog = null;
		_smsDialogData?.Clear();
		_msgListAdapter.RefillCells(0);
		SetSmsFinishedView(isFinished: false);
		ui.tpye_Reply.SetActive(value: false);
		ui.tpye_Reward.SetActive(value: false);
		if (TableCenter.smsNpc.Get(_currentSenderData.npcId).Type == 1)
		{
			ui.toggle_Like.gameObject.SetActive(value: true);
			ui.toggle_Like.SetIsOnWithoutNotify(_currentSenderData.care);
		}
		else
		{
			ui.toggle_Like.gameObject.SetActive(value: false);
		}
	}

	private void OnSoulListCellSelected(int index, UIN_SMSSoulItem cell, bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		SmsSenderData smsSenderData = _smsSoulsData.get_Item(index);
		if (_isRefreshingSoulOrder && _currentSenderData != null && _currentSenderData.npcId == smsSenderData.npcId)
		{
			_currentSenderData = smsSenderData;
			return;
		}
		_currentSenderData = smsSenderData;
		RefreshMailNum();
		_currentSmsId = Singleton<SMSModule>.Instance.GetCurrentSmsId(_currentSenderData.npcId);
		ResetSmsShowUI();
		if (_currentSmsId == -1 || Singleton<SMSModule>.Instance.IsSmsFinished(_currentSmsId))
		{
			_smsActiveList = Singleton<SMSModule>.Instance.GetActiveSmsList(_currentSenderData.npcId);
			if (_smsActiveList.Count > 0)
			{
				ui.tpye_Start.SetActive(value: true);
				_startListAdapter.RefillCells(_smsActiveList.Count);
			}
			else
			{
				ui.tpye_Start.SetActive(value: false);
				ShowSmsList();
			}
		}
		else
		{
			ui.tpye_Start.SetActive(value: false);
			StartSmsList().Forget();
		}
	}

	private void OnSmsListCellChanged(UIN_SMSItem cell, int index)
	{
		cell.SetData(_smsDialogData.get_Item(index), ShowImagePreview);
	}

	private async UniTaskVoid SendLike(bool like)
	{
		if (_isSendingLike)
		{
			return;
		}
		_isSendingLike = true;
		if (like)
		{
			if (Singleton<SMSModule>.Instance.CanCareNpc() && (await SMSModule.NetCore.CS_careSoul(_currentSenderData.npcId, like)).IsSuccess)
			{
				Singleton<SMSModule>.Instance.SetNpcCare(_currentSenderData.npcId, like);
				RefreshSoulListOrder();
			}
		}
		else if ((await SMSModule.NetCore.CS_careSoul(_currentSenderData.npcId, like)).IsSuccess)
		{
			Singleton<SMSModule>.Instance.SetNpcCare(_currentSenderData.npcId, like);
			RefreshSoulListOrder();
		}
		_isSendingLike = false;
	}

	private bool CheckLikeToggleCanClick(ExToggle toggle)
	{
		if (!toggle.isOn && !Singleton<SMSModule>.Instance.CanCareNpc())
		{
			NoticeModule.ShowNoticeNoCall(APIUISMS.Care_Full);
			return false;
		}
		return true;
	}

	private void OnLikeToggle(bool isOn)
	{
		SendLike(isOn).Forget();
	}

	private void OnSoulToggle(bool isOn)
	{
		RefreshSoulList(1);
	}

	private bool CheckNpcToggleCanClick(ExToggle toggle)
	{
		if (!Singleton<SMSModule>.Instance.HaveSenderType(2))
		{
			NoticeModule.ShowDebugFloat("没有NPC");
			return false;
		}
		return true;
	}

	private void OnNpcToggle(bool isOn)
	{
		RefreshSoulList(2);
	}

	private void ShowImagePreview(string imagePath)
	{
		if (!string.IsNullOrEmpty(imagePath))
		{
			SetRawImageTexture(ui.image_ImagePreview, imagePath);
			ui.panel_ImagePreview.SetActive(value: true);
		}
	}

	private void HideImagePreview()
	{
		ui.panel_ImagePreview.SetActive(value: false);
		SetRawImageTexture(ui.image_ImagePreview, null);
	}

	private void OnClickArchiveInfoClose()
	{
		if (!_isPlayingSmsReplay)
		{
			OnClickClose();
			return;
		}
		_smsArchiveInfo.Hide();
		_isPlayingSmsReplay = false;
		ui.panel_Info.SetActive(value: true);
		_soulListAdapter.SetActive(isActive: true);
		RefreshSoulListOrder();
		if (_currentSenderData != null)
		{
			_smsArchive.SetData(_currentSenderData.npcId, _currentSmsId);
		}
	}

	private void OnClickClose()
	{
		Close();
	}

	private void OnClickSMSBtn()
	{
		if (_currentSenderData == null)
		{
			NoticeModule.ShowNoticeNoCall(APIUISMS.DontHave_Sms);
		}
		else if (Singleton<SMSModule>.Instance.GetSpecialSmsList(_currentSenderData.npcId).Count > 0)
		{
			_smsMail.ShowView(_currentSenderData.npcId);
		}
		else
		{
			NoticeModule.ShowNoticeNoCall(APIUISMS.DontHave_Sms);
		}
	}

	private void OnClickArchiveBtn()
	{
		_smsArchive.SetData(_currentSenderData.npcId, _currentSmsId);
	}

	private void OnClickGetReward()
	{
		CompleteCurrentSms().Forget();
	}

	private async UniTask CompleteCurrentSms()
	{
		if (_isHandlingSmsEndAction)
		{
			return;
		}
		_isHandlingSmsEndAction = true;
		try
		{
			await SendSmsEnd(_currentSmsId);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			_isHandlingSmsEndAction = false;
		}
	}

	private void OnClickAcceptQuest()
	{
		AcceptCurrentSmsQuest().Forget();
	}

	private async UniTask AcceptCurrentSmsQuest()
	{
		if (_isHandlingSmsEndAction)
		{
			return;
		}
		int smsId = _currentSmsId;
		CfgSMS smsCfg = TableCenter.sms.Get(smsId);
		if (smsCfg == null || smsCfg.QuestID <= 0)
		{
			return;
		}
		_isHandlingSmsEndAction = true;
		try
		{
			if (Singleton<QuestModule>.Instance.GetQuestStatus(smsCfg.QuestID) == QuestStatusAll.NotYetAccepted)
			{
				CNetQuest.AcceptQuestResultData acceptQuestResultData = await QuestModule.NetCore.CS_acceptQuest(smsCfg.QuestID);
				if (acceptQuestResultData.IsCanceled)
				{
					return;
				}
				if (acceptQuestResultData.IsFail)
				{
					LogGame.LogError($"短信任务接取失败，服务器返回: {acceptQuestResultData.code}, smsId = {smsId}, questId = {smsCfg.QuestID}");
					return;
				}
			}
			await SendSmsEnd(smsId);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			_isHandlingSmsEndAction = false;
		}
	}
}
