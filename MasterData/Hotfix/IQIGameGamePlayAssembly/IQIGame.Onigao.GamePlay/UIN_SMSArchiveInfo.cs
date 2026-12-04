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
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSArchiveInfo : UIBaseNode
{
	protected class UIB_UIN_SMSArchiveInfo
	{
		public ExLoopVerticalScrollRect loopScrollRect { get; protected set; }

		public GameObject replyItem { get; protected set; }

		public GameObject tpye_Reply { get; protected set; }

		public GameObject tpye_Finished { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopScrollRect", out var value);
			loopScrollRect = value;
			__binding.TryGetVariableValue<GameObject>("replyItem", out var value2);
			replyItem = value2;
			__binding.TryGetVariableValue<GameObject>("tpye_Reply", out var value3);
			tpye_Reply = value3;
			__binding.TryGetVariableValue<GameObject>("tpye_Finished", out var value4);
			tpye_Finished = value4;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForPlayerSelection_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		public UIN_SMSArchiveInfo _003C_003E4__this;

		public CancellationTokenSource cts;

		public int smsId;

		private int _003CselectedId_003E5__2;

		private UniTask<int>.Awaiter _003C_003Eu__1;

		private UniTask<CNetSms.SendResultData>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIN_SMSArchiveInfo uIN_SMSArchiveInfo = _003C_003E4__this;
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
						goto IL_015a;
					}
					uIN_SMSArchiveInfo._waitSelectionTcs = new UniTaskCompletionSource<int>();
					uIN_SMSArchiveInfo._isWaitingSelection = true;
					awaiter2 = uIN_SMSArchiveInfo._waitSelectionTcs.Task.GetAwaiter();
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
				if (!uIN_SMSArchiveInfo.IsCurrentSmsTask(cts))
				{
					result2 = -1;
				}
				else
				{
					if (!uIN_SMSArchiveInfo._isReplay)
					{
						awaiter = SMSModule.NetCore.CS_send(uIN_SMSArchiveInfo.currentReadDialog.SMSId, Singleton<SMSModule>.Instance.GetSmsSelectCount(smsId), _003CselectedId_003E5__2).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_015a;
					}
					uIN_SMSArchiveInfo.ui.tpye_Reply.SetActive(value: false);
					uIN_SMSArchiveInfo._isWaitingSelection = false;
					result2 = _003CselectedId_003E5__2;
				}
				goto end_IL_000e;
				IL_015a:
				CNetSms.SendResultData result3 = awaiter.GetResult();
				if (!uIN_SMSArchiveInfo.IsCurrentSmsTask(cts))
				{
					result2 = -1;
				}
				else if (result3.IsSuccess)
				{
					uIN_SMSArchiveInfo.ui.tpye_Reply.SetActive(value: false);
					uIN_SMSArchiveInfo._isWaitingSelection = false;
					if (uIN_SMSArchiveInfo.currentReadDialog.OptionsReward.Count > _003CselectedId_003E5__2 && uIN_SMSArchiveInfo.currentReadDialog.OptionsReward.get_Item(_003CselectedId_003E5__2) > 0)
					{
						NoticeModule.ShowFloatItemOrKeyItem(APIUISMS.SMSRewardItemCid, uIN_SMSArchiveInfo.currentReadDialog.OptionsReward.get_Item(_003CselectedId_003E5__2));
					}
					Singleton<SMSModule>.Instance.AddSmsSelect(smsId, uIN_SMSArchiveInfo.currentReadDialog.Id, _003CselectedId_003E5__2);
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

	private LoopScrollAdapter<UIN_SMSItem> _msgListAdapter;

	private ListScrollAdapter<UIN_SMSReplyItem> _replyListAdapter;

	private int _currentSmsId;

	private List<int> _smsDialogData = new List<int>();

	private CfgSMSDialog currentReadDialog;

	private bool _isReplay;

	private Action<string> _onImageClick;

	private uint _waitSmsTimer;

	private UniTaskCompletionSource<int> _waitSelectionTcs;

	private bool _isWaitingSelection;

	private bool _isStartingSms;

	private CancellationTokenSource _cts;

	protected UIB_UIN_SMSArchiveInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public bool IsReplay => _isReplay;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSArchiveInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_msgListAdapter = InitLoopScroll<UIN_SMSItem>(ui.loopScrollRect, OnSmsListCellChanged);
		_replyListAdapter = InitListScroll<UIN_SMSReplyItem>(ui.replyItem, OnSmsReplyCellChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearAll();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetData(int smsCid)
	{
		_currentSmsId = smsCid;
		_isReplay = Singleton<SMSModule>.Instance.IsSmsFinished(smsCid);
		Show();
		StartSmsList().Forget();
	}

	public void SetImageClickHandler(Action<string> onImageClick)
	{
		_onImageClick = onImageClick;
	}

	private void OnSmsListCellChanged(UIN_SMSItem cell, int index)
	{
		cell.SetData(_smsDialogData.get_Item(index), _onImageClick);
	}

	private void OnSmsReplyCellChanged(UIN_SMSReplyItem cell, int index)
	{
		cell.SetData(currentReadDialog.OptionsContents.get_Item(index), index, OnPlayerReplayed);
	}

	private async UniTask SendSmsEnd(int smsId)
	{
		if (!_isReplay)
		{
			CNetSms.CompleteResultData completeResultData = await SMSModule.NetCore.CS_complete(smsId);
			if (completeResultData.IsSuccess)
			{
				CfgSMS cfgSMS = TableCenter.sms.Get(smsId);
				if (cfgSMS != null)
				{
					NoticeModule.ShowFloatItemOrKeyItem(APIUISMS.SMSRewardItemCid, cfgSMS.Reward);
				}
				Singleton<SMSModule>.Instance.SetSmsCompleted(smsId);
				if (completeResultData.showItems.Count > 0)
				{
					NoticeModule.ShowUIItemGet(completeResultData.showItems);
				}
			}
		}
		Hide();
		MsgDispatcher.Broadcast(MsgEventType.SmsEndSpecial, _currentSmsId);
	}

	private async UniTask StartSmsList()
	{
		ClearAll();
		CancellationTokenSource cts = (_cts = new CancellationTokenSource());
		int smsId = _currentSmsId;
		try
		{
			_smsDialogData.Clear();
			CfgSMS smsCfg = TableCenter.sms.Get(smsId);
			if (!_isReplay)
			{
				_smsDialogData.AddRange(Singleton<SMSModule>.Instance.GetReadedDialogList(smsCfg.NpcId, smsId));
			}
			if (_smsDialogData.Count <= 0 && TableCenter.smsDialog.SmsIdMap.TryGetValue(smsId, out var value))
			{
				_smsDialogData.Add(value.get_Item(0));
			}
			_msgListAdapter.RefillCellsToIndex(_smsDialogData.Count, Math.Max(0, _smsDialogData.Count - 1));
			UIN_SMSArchiveInfo uIN_SMSArchiveInfo = this;
			TbCfgSMSDialog smsDialog = TableCenter.smsDialog;
			List<int> smsDialogData = _smsDialogData;
			int index = smsDialogData.Count - 1;
			uIN_SMSArchiveInfo.currentReadDialog = smsDialog.Get(smsDialogData.get_Item(index));
			while (IsCurrentSmsTask(cts) && currentReadDialog.JumpID.get_Item(0) != -1)
			{
				if (cts.IsCancellationRequested)
				{
					if (!_isReplay)
					{
						Singleton<SMSModule>.Instance.SetHistoryData(smsCfg.NpcId, smsId, currentReadDialog.Id);
					}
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
				if (!_isReplay)
				{
					Singleton<SMSModule>.Instance.SetHistoryData(smsCfg.NpcId, smsId, currentReadDialog.Id);
				}
			}
			ClearWaitTask();
			ClearWaitTimer();
			if (IsCurrentSmsTask(cts) && currentReadDialog.JumpID.get_Item(0) == -1)
			{
				if (_isReplay)
				{
					ui.tpye_Reply.SetActive(value: false);
					ui.tpye_Finished.SetActive(value: true);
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
		ui.tpye_Reply.SetActive(value: false);
		ui.tpye_Finished.SetActive(value: false);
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

	[AsyncStateMachine(typeof(_003CWaitForPlayerSelection_003Ed__40))]
	private UniTask<int> WaitForPlayerSelection(int smsId, CancellationTokenSource cts)
	{
		_003CWaitForPlayerSelection_003Ed__40 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.smsId = smsId;
		stateMachine.cts = cts;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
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
}
