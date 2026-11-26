using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI;

public class MailStore : BaseStore
{
	private sealed class MailClaimAttempt
	{
		public byte[] RequestId;

		public bool InFlight;
	}

	private sealed class MailClaimState
	{
		public MailClaimStatus Status;

		public ulong MailId;

		public MailOperationCode Code;
	}

	private sealed class MailClaimAllOperation
	{
		public readonly HashSet<ulong> UpdateSequences = new HashSet<ulong>();

		public readonly Dictionary<ulong, MailOperationCode> SkippedResults = new Dictionary<ulong, MailOperationCode>();

		public MailClaimAllState State;

		public bool Abandoned;

		public bool TerminalNotified;

		public MailOperationCode SummaryCode;

		public bool HasPending;
	}

	private enum DeltaApplyResult
	{
		Applied,
		Ignored,
		Gap,
		Reset
	}

	private const int MailOperationClaimCapacityFull = 10;

	private readonly string _pattern = "{(.*?)}";

	private bool _delayCheckPetGetTip;

	private readonly Dictionary<ulong, MailClaimAttempt> _mailClaimAttempts = new Dictionary<ulong, MailClaimAttempt>();

	private readonly Dictionary<string, MailClaimState> _claimStates = new Dictionary<string, MailClaimState>(StringComparer.Ordinal);

	private readonly Dictionary<string, MailClaimAllOperation> _claimAllOperations = new Dictionary<string, MailClaimAllOperation>(StringComparer.Ordinal);

	private readonly HashSet<ulong> _pendingClaimAllRequestSequences = new HashSet<ulong>();

	private ulong _claimAllRequestSequence;

	private bool _mailClaimConnectionReady;

	private byte[] _deleteAllReadRequestId;

	private bool _deleteAllReadInFlight;

	private bool _deleteAllReadInProgress;

	private bool _mailPageActive;

	private bool _claimAllInProgress;

	private uint _mailPageSession;

	private readonly HashSet<ulong> _favoriteMailInFlight = new HashSet<ulong>();

	private const uint MailPageSize = 30u;

	private const uint MailSyncBatchSize = 100u;

	private const int COMMON_PET_OPS_ID = 5999999;

	private readonly Dictionary<MailListType, MailTabPageState> _mailTabStates = new Dictionary<MailListType, MailTabPageState>();

	private readonly HashSet<ulong> _deletedMailIds = new HashSet<ulong>();

	private readonly List<Action<bool>> _mailboxAlignmentCallbacks = new List<Action<bool>>();

	private ulong _mailboxVersion;

	private bool _hasMailboxVersion;

	private int _totalVisibleMailCount;

	private int _unreadMailCount;

	private int _unclaimedRewardMailCount;

	private int _favoriteMailCount;

	private uint _mailLifecycle;

	private bool _summaryLoading;

	private bool _summaryRequestedAgain;

	private bool _syncing;

	private bool _syncRequestedAgain;

	private bool _mailEventsRegistered;

	private Dictionary<ulong, MailItem> _guid2MailItemDic = new Dictionary<ulong, MailItem>();

	private Dictionary<ulong, int> _mailRedTimerIdDic = new Dictionary<ulong, int>();

	private Dictionary<ulong, int> _mailRewardExpiredTimerIdDic = new Dictionary<ulong, int>();

	public ulong CheckedMail { get; set; }

	public bool IsDeleteAllReadInProgress => _deleteAllReadInProgress;

	public bool IsMailPageActive => _mailPageActive;

	public bool IsClaimAllInProgress => _claimAllInProgress;

	public void SetMailPageActive(bool active)
	{
		if (_mailPageActive != active)
		{
			_mailPageActive = active;
			_mailPageSession++;
			if (!active)
			{
				CancelPageMailOperations();
			}
		}
	}

	private bool IsMailPageSessionActive(uint pageSession)
	{
		if (_mailPageActive)
		{
			return pageSession == _mailPageSession;
		}
		return false;
	}

	public int GetMailNumWithoutShopReward()
	{
		int num = 0;
		foreach (MailItem value in _guid2MailItemDic.Values)
		{
			TDMail mailConfig = GetMailConfig(value, "GetMailNumWithoutShopReward");
			if (mailConfig.rowOffset <= 0 || mailConfig.type != 4)
			{
				num++;
			}
		}
		return num;
	}

	public TDMail GetMailConfig(MailItem mailItem, string context)
	{
		if (mailItem == null || mailItem.m_templateId == 0)
		{
			return default;
		}
		TDMail data = TDBaseTable<TDMailTable, TDMail, int>.GetData((int)mailItem.m_templateId);
		_ = data.rowOffset;
		_ = 0;
		return data;
	}

	public bool CheckShowMail(RedDotNode node)
	{
		if (_unreadMailCount > 0 || _unclaimedRewardMailCount > 0)
		{
			return true;
		}
		foreach (MailItem value in _guid2MailItemDic.Values)
		{
			if (IsMailHasRed(value))
			{
				return true;
			}
		}
		return false;
	}

	public void ReqChangeCSProtoReadMail(MailItem mailItem, Action callback = null)
	{
		if (!_mailPageActive || mailItem == null || mailItem.m_guid == 0L)
		{
			return;
		}
		if (_deleteAllReadInProgress)
		{
			callback?.Invoke();
			return;
		}
		if (mailItem.m_read)
		{
			callback?.Invoke();
			return;
		}
		CSMailRead cSMailRead = ProtoFactory.Get<CSMailRead>();
		cSMailRead.mailId = mailItem.m_guid;
		uint lifecycle = _mailLifecycle;
		uint pageSession = _mailPageSession;
		NetManager.SendMessage(CSProtoIDType.CSProtoMailRead, cSMailRead, (int errorCode, object msgData) =>
		{
			if (lifecycle == _mailLifecycle)
			{
				if (errorCode != 0 || !(msgData is SCMailRead { code: MailOperationCode.MailOperationOk, result: not null } sCMailRead) || sCMailRead.result.code != MailOperationCode.MailOperationOk)
				{
					HandleMailOperationFailure((msgData as SCMailRead)?.code ?? MailOperationCode.MailOperationNotReady);
				}
				else
				{
					ApplyMailboxDelta(sCMailRead.delta);
					if (lifecycle == _mailLifecycle)
					{
						mailItem.m_read = true;
						EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.ReadMail, VarList.Get() < mailItem.m_guid);
						DealMailRedInfo();
						if (IsMailPageSessionActive(pageSession))
						{
							callback?.Invoke();
						}
					}
				}
			}
		});
	}

	public void ReqChangeCSProtoFetchMail(ulong mailGuid)
	{
		if (!_mailPageActive)
		{
			return;
		}
		if (mailGuid == 0L)
		{
			StartClaimAllMails();
			return;
		}
		if (!_mailClaimAttempts.TryGetValue(mailGuid, out var value))
		{
			value = new MailClaimAttempt
			{
				RequestId = CreateRandomOperationId()
			};
			_mailClaimAttempts.Add(mailGuid, value);
		}
		else if (value.InFlight)
		{
			return;
		}
		RequestClaimMails(mailGuid, value);
	}

	private void RequestClaimMails(ulong mailGuid, MailClaimAttempt attempt)
	{
		if (attempt.InFlight || !IsCurrentSingleClaimAttempt(mailGuid, attempt))
		{
			return;
		}
		attempt.InFlight = true;
		CSMailClaim cSMailClaim = ProtoFactory.Get<CSMailClaim>();
		cSMailClaim.selector = MailClaimSelector.MailClaimSelectorMailIds;
		cSMailClaim.requestId = CloneBytes(attempt.RequestId);
		cSMailClaim.mails.Add(new MailClaimTarget
		{
			mailId = mailGuid
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoMailClaim, cSMailClaim, (int errorCode, object msgData) =>
		{
			if (IsCurrentSingleClaimAttempt(mailGuid, attempt))
			{
				attempt.InFlight = false;
				if (errorCode == 0 && msgData is SCMailClaim sCMailClaim)
				{
					MergeClaimResults(sCMailClaim.results);
					ApplyMailboxDelta(sCMailClaim.delta);
					MailClaimResult mailClaimResult = FindClaimResult(sCMailClaim.results, mailGuid);
					if (mailClaimResult != null && IsTerminalClaimStatus(mailClaimResult.status))
					{
						CompleteSingleClaimAttempt(mailGuid, attempt);
					}
					else if (sCMailClaim.code != MailOperationCode.MailOperationOk && sCMailClaim.code != MailOperationCode.MailOperationNotReady)
					{
						CompleteSingleClaimAttempt(mailGuid, attempt);
					}
					if (sCMailClaim.code != MailOperationCode.MailOperationClaimBusy)
					{
						MailOperationCode code = sCMailClaim.code;
						if (code == MailOperationCode.MailOperationOk && mailClaimResult != null && mailClaimResult.status == MailClaimStatus.MailClaimStatusFailed)
						{
							code = mailClaimResult.code;
						}
						if (code == MailOperationCode.MailOperationClaimCapacityFull || code == MailOperationCode.MailOperationClaimPartialFailed || (mailClaimResult != null && mailClaimResult.status == MailClaimStatus.MailClaimStatusFailed))
						{
							ShowMailClaimFailure(code);
						}
						else if (code == MailOperationCode.MailOperationConflict || code == MailOperationCode.MailOperationNotFound)
						{
							RequestMailboxSummary();
						}
					}
				}
			}
		});
	}

	private void StartClaimAllMails()
	{
		if (_mailPageActive && _mailClaimConnectionReady && NetManager.GameConnectStatus == EGameConnectStatus.InGame && _claimAllRequestSequence != ulong.MaxValue)
		{
			ulong num = ++_claimAllRequestSequence;
			_pendingClaimAllRequestSequences.Add(num);
			CSStartMailClaimAll cSStartMailClaimAll = ProtoFactory.Get<CSStartMailClaimAll>();
			cSStartMailClaimAll.requestSeq = num;
			NetManager.SendMessage(CSProtoIDType.CSProtoStartMailClaimAll, cSStartMailClaimAll, null, isMask: false);
		}
	}

	private void OnStartMailClaimAllAck(int errorCode, SCStartMailClaimAll response)
	{
		if (!_mailClaimConnectionReady || errorCode != 0 || response == null || response.requestSeq == 0L || !_pendingClaimAllRequestSequences.Contains(response.requestSeq) || (response.code == MailOperationCode.MailOperationOk && !string.IsNullOrEmpty(response.operationId) && _claimAllOperations.TryGetValue(response.operationId, out var value) && value.Abandoned))
		{
			return;
		}
		_pendingClaimAllRequestSequences.Remove(response.requestSeq);
		if (response.code == MailOperationCode.MailOperationClaimBusy || response.code == MailOperationCode.MailOperationStartExpired)
		{
			RefreshClaimAllInProgress();
			return;
		}
		if (response.code != MailOperationCode.MailOperationOk || string.IsNullOrEmpty(response.operationId) || !IsValidClaimAllState(response.state))
		{
			RefreshClaimAllInProgress();
			return;
		}
		MailClaimAllOperation orCreateClaimAllOperation = GetOrCreateClaimAllOperation(response.operationId);
		if (!orCreateClaimAllOperation.Abandoned && !IsTerminalClaimAllState(orCreateClaimAllOperation.State))
		{
			orCreateClaimAllOperation.State = response.state;
		}
		RefreshClaimAllInProgress();
	}

	private void OnMailClaimAllUpdate(int errorCode, SCMailClaimAllUpdate response)
	{
		if (!_mailClaimConnectionReady || errorCode != 0 || response == null || string.IsNullOrEmpty(response.operationId) || response.updateSeq == 0L || !IsValidClaimAllState(response.state))
		{
			return;
		}
		MailClaimAllOperation orCreateClaimAllOperation = GetOrCreateClaimAllOperation(response.operationId);
		if (orCreateClaimAllOperation.Abandoned || !orCreateClaimAllOperation.UpdateSequences.Add(response.updateSeq))
		{
			return;
		}
		MergeClaimResults(response.results);
		MergeSkippedResults(orCreateClaimAllOperation, response.skippedResults);
		ApplyMailboxDelta(response.delta);
		if (!IsTerminalClaimAllState(orCreateClaimAllOperation.State))
		{
			orCreateClaimAllOperation.State = response.state;
		}
		if (IsTerminalClaimAllState(response.state))
		{
			orCreateClaimAllOperation.HasPending = response.hasPending;
			if (!orCreateClaimAllOperation.TerminalNotified)
			{
				orCreateClaimAllOperation.SummaryCode = response.summaryCode;
				orCreateClaimAllOperation.TerminalNotified = true;
				ShowClaimAllSummary(orCreateClaimAllOperation.SummaryCode);
			}
		}
		RefreshClaimAllInProgress();
	}

	private MailClaimAllOperation GetOrCreateClaimAllOperation(string operationId)
	{
		if (!_claimAllOperations.TryGetValue(operationId, out var value))
		{
			value = new MailClaimAllOperation();
			_claimAllOperations.Add(operationId, value);
		}
		return value;
	}

	private static bool IsValidClaimAllState(MailClaimAllState state)
	{
		if (state != MailClaimAllState.MailClaimAllStateRunning)
		{
			return IsTerminalClaimAllState(state);
		}
		return true;
	}

	private static bool IsTerminalClaimAllState(MailClaimAllState state)
	{
		if (state != MailClaimAllState.MailClaimAllStateFinished)
		{
			return state == MailClaimAllState.MailClaimAllStateInterrupted;
		}
		return true;
	}

	private void MergeSkippedResults(MailClaimAllOperation operation, IList<MailOperationResult> skippedResults)
	{
		if (skippedResults == null)
		{
			return;
		}
		for (int i = 0; i < skippedResults.Count; i++)
		{
			MailOperationResult mailOperationResult = skippedResults.get_Item(i);
			if (mailOperationResult != null && mailOperationResult.mailId != 0L)
			{
				operation.SkippedResults.set_Item(mailOperationResult.mailId, mailOperationResult.code);
			}
		}
	}

	private void ShowClaimAllSummary(MailOperationCode code)
	{
		string key;
		switch (code)
		{
		case MailOperationCode.MailOperationClaimPartialCapacityFull:
			key = "notice_mail_rewardReceive_failAll";
			break;
		case MailOperationCode.MailOperationNotReady:
		case MailOperationCode.MailOperationClaimPartialFailed:
			key = "notice_mial_receive_fail";
			break;
		case MailOperationCode.MailOperationNoClaimableReward:
			key = "notice_mail_noMail";
			break;
		default:
			return;
		}
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue(key));
	}

	private void RefreshClaimAllInProgress()
	{
		bool claimAllInProgress = false;
		foreach (MailClaimAllOperation value in _claimAllOperations.Values)
		{
			if (!value.Abandoned && value.State == MailClaimAllState.MailClaimAllStateRunning)
			{
				claimAllInProgress = true;
				break;
			}
		}
		SetClaimAllInProgress(claimAllInProgress);
	}

	private void ResetMailClaimAllSequence()
	{
		InterruptMailClaimAllConnection();
		_claimAllRequestSequence = 0uL;
		_mailClaimConnectionReady = NetManager.GameConnectStatus == EGameConnectStatus.InGame;
	}

	private void InterruptMailClaimAllConnection()
	{
		_mailClaimConnectionReady = false;
		_pendingClaimAllRequestSequences.Clear();
		foreach (MailClaimAllOperation value in _claimAllOperations.Values)
		{
			value.Abandoned = true;
		}
		_mailClaimAttempts.Clear();
		SetClaimAllInProgress(active: false);
	}

	private bool IsCurrentSingleClaimAttempt(ulong mailGuid, MailClaimAttempt attempt)
	{
		if (attempt != null && _mailClaimAttempts.TryGetValue(mailGuid, out var value))
		{
			return value == attempt;
		}
		return false;
	}

	private static bool IsTerminalClaimStatus(MailClaimStatus status)
	{
		if (status != MailClaimStatus.MailClaimStatusSucceeded)
		{
			return status == MailClaimStatus.MailClaimStatusFailed;
		}
		return true;
	}

	private void MergeClaimResults(IList<MailClaimResult> results)
	{
		if (results == null)
		{
			return;
		}
		List<ulong> list = new List<ulong>();
		List<Protocal.Cs.CommonItem> list2 = new List<Protocal.Cs.CommonItem>();
		for (int i = 0; i < results.Count; i++)
		{
			MailClaimResult mailClaimResult = results.get_Item(i);
			if (mailClaimResult == null || mailClaimResult.mailId == 0L || mailClaimResult.claimId == null || mailClaimResult.claimId.Length != 16 || (mailClaimResult.status != MailClaimStatus.MailClaimStatusPrepared && mailClaimResult.status != MailClaimStatus.MailClaimStatusProcessing && !IsTerminalClaimStatus(mailClaimResult.status)))
			{
				continue;
			}
			string key = Convert.ToBase64String(mailClaimResult.claimId);
			if (_claimStates.TryGetValue(key, out var value))
			{
				if (value.MailId != mailClaimResult.mailId || IsTerminalClaimStatus(value.Status) || mailClaimResult.status < value.Status)
				{
					continue;
				}
				value.Status = mailClaimResult.status;
				value.Code = mailClaimResult.code;
			}
			else
			{
				value = new MailClaimState
				{
					Status = mailClaimResult.status,
					MailId = mailClaimResult.mailId,
					Code = mailClaimResult.code
				};
				_claimStates.Add(key, value);
			}
			if (mailClaimResult.status == MailClaimStatus.MailClaimStatusSucceeded)
			{
				list.Add(mailClaimResult.mailId);
				list2.AddRange(CloneCommonItems(mailClaimResult.rewards?.rewards));
				if (_guid2MailItemDic.TryGetValue(mailClaimResult.mailId, out var value2))
				{
					value2.m_fetch = true;
					value2.m_read = true;
				}
			}
		}
		if (list.Count > 0)
		{
			EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.ReceiveMail, VarList.Get() < list.ToArray());
			DealMailRedInfo();
			ShowClaimRewards(list2);
		}
	}

	private void CompleteSingleClaimAttempt(ulong mailGuid, MailClaimAttempt attempt)
	{
		if (IsCurrentSingleClaimAttempt(mailGuid, attempt))
		{
			_mailClaimAttempts.Remove(mailGuid);
		}
	}

	private void SetClaimAllInProgress(bool active)
	{
		if (_claimAllInProgress != active)
		{
			_claimAllInProgress = active;
			EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailClaimAllStateChanged, VarList.Get() < active);
		}
	}

	private static MailClaimResult FindClaimResult(IList<MailClaimResult> results, ulong mailId)
	{
		if (results == null)
		{
			return null;
		}
		for (int i = 0; i < results.Count; i++)
		{
			if (results.get_Item(i) != null && results.get_Item(i).mailId == mailId)
			{
				return results.get_Item(i);
			}
		}
		return null;
	}

	private static void ShowClaimRewards(Rewards source)
	{
		if (source != null)
		{
			ShowClaimRewards(CloneCommonItems(source.rewards));
		}
	}

	private static void ShowClaimRewards(IList<Protocal.Cs.CommonItem> source)
	{
		if (source != null && source.Count != 0)
		{
			Rewards rewards = new Rewards();
			rewards.rewards.AddRange(source);
			DataUtil.OnHandleShowRewardWithShowType(0, rewards, 3);
		}
	}

	public string GetArgsDictByMailContent(string content, out Dictionary<string, object> mailDataDic)
	{
		mailDataDic = null;
		if (string.IsNullOrEmpty(content))
		{
			return content;
		}
		if (!Regex.IsMatch(content, _pattern))
		{
			return content;
		}
		mailDataDic = new Dictionary<string, object>();
		foreach (Match item in Regex.Matches(content, _pattern))
		{
			string[] array = item.Groups.get_Item(1).Value.Split('|');
			string text = array[0];
			switch (text)
			{
			case "url":
				mailDataDic.set_Item(text, (object)new MailURLData(array));
				break;
			case "web":
				mailDataDic.set_Item(text, (object)new MailWebData(array));
				break;
			case "sdk":
				mailDataDic.set_Item(text, (object)new MailSDKData(array));
				break;
			}
		}
		return Regex.Replace(content, _pattern, "");
	}

	public void CheckMailTip(uint templateId)
	{
		if (UIManager.GetPageStatus("loading") != EUIStatus.Showed && TDGameExtend.intVal(TDGameTable.GetData("KIBO_ALL_BOX_FULL_MAIL")) == (int)templateId)
		{
			if (AzurWorld.PetCatchManagerMgr.IsNestCoopPetCatch())
			{
				_delayCheckPetGetTip = true;
				return;
			}
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_kibo_box_full_mail"));
			LuaShitManager.GetTable("L_RewardManager").DoAction("showBattlePage", string.Empty, 1);
		}
	}

	public void DealMailRedInfo()
	{
		EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.RefreshMailRedInfo);
		AzurWorld.RedDotMgr.MarkDirty("Mail");
		foreach (MailItem mailItem in _guid2MailItemDic.Values)
		{
			if (mailItem.m_effecttm == 0)
			{
				continue;
			}
			if (_mailRedTimerIdDic.TryGetValue(mailItem.m_guid, out var value))
			{
				TimerMgr.instance.Stop(value);
				_mailRedTimerIdDic.Remove(mailItem.m_guid);
			}
			float num = (float)((double)(mailItem.m_effecttm + mailItem.m_createtm) - TimeUtility.NowServer) + 1f;
			if (num > 0f)
			{
				_mailRedTimerIdDic.set_Item(mailItem.m_guid, TimerMgr.instance.Once((float deltaTime) =>
				{
					_mailRedTimerIdDic.Remove(mailItem.m_guid);
					AzurWorld.RedDotMgr.MarkDirty("Mail");
				}, num));
			}
		}
	}

	public void DealMailRewardExpiredInfo()
	{
		foreach (int value in _mailRewardExpiredTimerIdDic.Values)
		{
			TimerMgr.instance.Stop(value);
		}
		_mailRewardExpiredTimerIdDic.Clear();
		foreach (MailItem value2 in _guid2MailItemDic.Values)
		{
			SetupMailRewardExpiredTimer(value2);
		}
	}

	public void SetupMailRewardExpiredTimer(MailItem mailItem)
	{
		if (mailItem.m_reward == null || mailItem.m_reward.Count == 0)
		{
			return;
		}
		bool flag = false;
		float num = 0f;
		foreach (Protocal.Cs.CommonItem item in mailItem.m_reward)
		{
			if (item.deadtime != 0)
			{
				float num2 = (float)((double)item.deadtime - TimeUtility.NowServer);
				if (num2 > 0f && (!flag || num2 < num))
				{
					flag = true;
					num = num2;
				}
			}
		}
		if (flag)
		{
			ulong guid = mailItem.m_guid;
			_mailRewardExpiredTimerIdDic.Add(guid, TimerMgr.instance.Once((float deltaTime) =>
			{
				_mailRewardExpiredTimerIdDic.Remove(guid);
				DealMailRedInfo();
				EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailRewardExpired, VarList.Get() < guid);
				GetMail(guid, out var mailItem2);
				SetupMailRewardExpiredTimer(mailItem2);
			}, num + 1f));
		}
	}

	public List<MailItem> GetAllMail()
	{
		return GetLoadedPageMails(MailListType.MailListTypeAll);
	}

	public int GetAllMailCount()
	{
		return _totalVisibleMailCount;
	}

	public List<MailItem> GetUnreadMail()
	{
		return GetLoadedPageMails(MailListType.MailListTypeUnread);
	}

	public int GetUnreadMailCount()
	{
		return _unreadMailCount;
	}

	public List<MailItem> GetCollectedMail()
	{
		return GetLoadedPageMails(MailListType.MailListTypeFavorite);
	}

	public int GetCollectedMailCount()
	{
		return _favoriteMailCount;
	}

	public void SortMail(List<MailItem> mails)
	{
		foreach (MailItem mail in mails)
		{
			mail.m_weight = 0;
			if (!mail.m_read)
			{
				mail.m_weight += 200000000;
			}
			else if (mail.m_reward != null && mail.m_reward.Count > 0 && !mail.m_fetch)
			{
				mail.m_weight += 200000000;
			}
			if (mail.m_collect)
			{
				mail.m_weight += 100000000;
			}
		}
		mails.Sort((MailItem a, MailItem b) => (a.m_weight == b.m_weight) ? b.m_createtm.CompareTo(a.m_createtm) : b.m_weight.CompareTo(a.m_weight));
	}

	public bool CheckMailEffectValid(MailItem mailItem)
	{
		if (mailItem.m_effecttm == 0)
		{
			return true;
		}
		if (mailItem.m_collect)
		{
			return true;
		}
		return (float)((double)(mailItem.m_effecttm + mailItem.m_createtm) - TimeUtility.NowServer) > 0f;
	}

	public bool CheckMailEffectValidWithoutCollect(MailItem mailItem)
	{
		if (mailItem.m_effecttm == 0)
		{
			return true;
		}
		return (float)((double)(mailItem.m_effecttm + mailItem.m_createtm) - TimeUtility.NowServer) > 0f;
	}

	public bool CheckMailEffectValidAndRefresh(ulong guid, Action callback)
	{
		if (!_guid2MailItemDic.TryGetValue(guid, out var value))
		{
			MarkAllMailTabsDirty();
			EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailTabsDirtyChanged);
			callback?.Invoke();
			return false;
		}
		if (CheckMailEffectValid(value))
		{
			return true;
		}
		_ = value.m_createtm;
		_ = value.m_effecttm;
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_mial_pass_play"));
		MarkAllMailTabsDirty();
		EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailTabsDirtyChanged);
		callback?.Invoke();
		return false;
	}

	public bool IsMailHasRed(MailItem mailItem)
	{
		if (!CheckMailEffectValid(mailItem))
		{
			return false;
		}
		bool flag = !mailItem.m_read;
		if (!flag && mailItem.m_reward != null && mailItem.m_reward.Count > 0 && mailItem.m_reward.get_Item(0) != null)
		{
			flag = !mailItem.m_fetch;
		}
		return flag;
	}

	public void ReqChangeCSProtoDelMail(ulong mailGuid)
	{
		if (!_mailPageActive)
		{
			return;
		}
		if (mailGuid == 0L)
		{
			_deleteAllReadInProgress = true;
			if (_deleteAllReadRequestId == null)
			{
				_deleteAllReadRequestId = CreateRandomOperationId();
			}
			RequestDeleteMails(null, allRead: true, _deleteAllReadRequestId);
		}
		else
		{
			RequestDeleteMails(new ulong[1] { mailGuid }, allRead: false, null);
		}
	}

	public void ReqChangeCSProtoCollectMail(ulong mailGuid, Action<bool> callback)
	{
		if (!_mailPageActive || !_guid2MailItemDic.TryGetValue(mailGuid, out var mail) || !_favoriteMailInFlight.Add(mailGuid))
		{
			callback?.Invoke(obj: false);
			return;
		}
		CSMailFavorite cSMailFavorite = ProtoFactory.Get<CSMailFavorite>();
		cSMailFavorite.mailId = mailGuid;
		bool favorite = !mail.m_collect;
		cSMailFavorite.favorite = favorite;
		uint lifecycle = _mailLifecycle;
		uint pageSession = _mailPageSession;
		NetManager.SendMessage(CSProtoIDType.CSProtoMailFavorite, cSMailFavorite, (int errorCode, object msgData) =>
		{
			if (lifecycle == _mailLifecycle)
			{
				_favoriteMailInFlight.Remove(mailGuid);
				if (errorCode != 0 || !(msgData is SCMailFavorite { code: MailOperationCode.MailOperationOk, result: not null } sCMailFavorite) || sCMailFavorite.result.code != MailOperationCode.MailOperationOk)
				{
					HandleMailOperationFailure((msgData as SCMailFavorite)?.code ?? MailOperationCode.MailOperationNotReady);
					if (IsMailPageSessionActive(pageSession))
					{
						callback?.Invoke(obj: false);
					}
				}
				else
				{
					ApplyMailboxDelta(sCMailFavorite.delta);
					if (lifecycle == _mailLifecycle)
					{
						mail.m_collect = favorite;
						EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.CollectMail, VarList.Get() < mailGuid);
						DealMailRedInfo();
						if (IsMailPageSessionActive(pageSession))
						{
							callback?.Invoke(obj: true);
						}
					}
				}
			}
		});
	}

	private void RequestDeleteMails(ulong[] mailIds, bool allRead, byte[] requestId)
	{
		if (!_mailPageActive || (allRead && _deleteAllReadInFlight))
		{
			return;
		}
		_deleteAllReadInFlight = allRead;
		CSMailDelete cSMailDelete = ProtoFactory.Get<CSMailDelete>();
		cSMailDelete.selector = ((!allRead) ? MailDeleteSelector.MailDeleteSelectorMailIds : MailDeleteSelector.MailDeleteSelectorAllRead);
		cSMailDelete.mailIds = mailIds;
		cSMailDelete.requestId = CloneBytes(requestId);
		uint lifecycle = _mailLifecycle;
		uint pageSession = _mailPageSession;
		NetManager.SendMessage(CSProtoIDType.CSProtoMailDelete, cSMailDelete, (int errorCode, object msgData) =>
		{
			if (lifecycle == _mailLifecycle && (!allRead || IsMailPageSessionActive(pageSession)))
			{
				if (allRead)
				{
					_deleteAllReadInFlight = false;
				}
				if (errorCode != 0 || !(msgData is SCMailDelete sCMailDelete))
				{
					if (allRead)
					{
						FinishDeleteAllRead(succeeded: false);
					}
				}
				else if (sCMailDelete.code != MailOperationCode.MailOperationOk)
				{
					if (allRead)
					{
						FinishDeleteAllRead(succeeded: false);
					}
					HandleMailOperationFailure(sCMailDelete.code);
				}
				else
				{
					ApplyMailboxDelta(sCMailDelete.delta);
					if (lifecycle == _mailLifecycle)
					{
						List<ulong> list = new List<ulong>();
						for (int i = 0; i < sCMailDelete.results.Count; i++)
						{
							MailOperationResult mailOperationResult = sCMailDelete.results.get_Item(i);
							if (mailOperationResult != null && mailOperationResult.code == MailOperationCode.MailOperationOk && _guid2MailItemDic.ContainsKey(mailOperationResult.mailId))
							{
								RemovePagedMail(mailOperationResult.mailId);
								list.Add(mailOperationResult.mailId);
							}
						}
						if (list.Count > 0)
						{
							EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.RemovedMail, VarList.Get() < list.ToArray());
						}
						DealMailRedInfo();
						if (allRead && sCMailDelete.hasMore)
						{
							_deleteAllReadRequestId = CreateRandomOperationId();
							RequestDeleteMails(null, allRead: true, _deleteAllReadRequestId);
						}
						else if (allRead)
						{
							FinishDeleteAllRead(succeeded: true);
						}
					}
				}
			}
		});
	}

	private void FinishDeleteAllRead(bool succeeded)
	{
		_deleteAllReadInProgress = false;
		if (succeeded)
		{
			_deleteAllReadRequestId = null;
		}
		EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.RemovedMail, VarList.Get() < Array.Empty<ulong>() < succeeded);
	}

	private void ClearMailOperationState()
	{
		_mailClaimAttempts.Clear();
		_claimStates.Clear();
		_claimAllOperations.Clear();
		_pendingClaimAllRequestSequences.Clear();
		_claimAllRequestSequence = 0uL;
		_mailClaimConnectionReady = NetManager.GameConnectStatus == EGameConnectStatus.InGame;
		_deleteAllReadRequestId = null;
		_deleteAllReadInFlight = false;
		_deleteAllReadInProgress = false;
		_favoriteMailInFlight.Clear();
		_mailPageActive = false;
		_mailPageSession++;
		SetClaimAllInProgress(active: false);
	}

	private void InvalidateMailOperationsForMailboxReset()
	{
		_deleteAllReadRequestId = null;
		_deleteAllReadInFlight = false;
		_deleteAllReadInProgress = false;
		_favoriteMailInFlight.Clear();
		_mailPageSession++;
	}

	private void CancelPageMailOperations()
	{
		bool num = CancelPendingMailPageRequests() || _deleteAllReadInProgress || _deleteAllReadInFlight;
		_deleteAllReadRequestId = null;
		_deleteAllReadInFlight = false;
		_deleteAllReadInProgress = false;
		if (num)
		{
			MarkAllMailTabsDirty();
			EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailTabsDirtyChanged);
			RequestMailboxSummary();
		}
	}

	private void ShowMailClaimFailure(MailOperationCode code)
	{
		string key = ((code == MailOperationCode.MailOperationClaimCapacityFull) ? "notice_mail_rewardReceive_fail" : "notice_mial_receive_fail");
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue(key));
	}

	private void HandleMailOperationFailure(MailOperationCode code)
	{
		if (code == MailOperationCode.MailOperationClaimCapacityFull)
		{
			ShowMailClaimFailure(code);
		}
		if (code == MailOperationCode.MailOperationConflict || code == MailOperationCode.MailOperationNotFound)
		{
			RequestMailboxSummary();
		}
	}

	private static byte[] CreateRandomOperationId()
	{
		byte[] array = new byte[16];
		using RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
		randomNumberGenerator.GetBytes(array);
		return array;
	}

	public void ReqQuestionLinkUrl(ulong mailItemGuid, Action<string> callback)
	{
		CSUint64 cSUint = ProtoFactory.Get<CSUint64>();
		cSUint.u64 = mailItemGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetQuestionLink, cSUint, (int errorCode, object msgData) =>
		{
			if (errorCode == 0 && msgData is CSGetQuestionLink cSGetQuestionLink)
			{
				callback(cSGetQuestionLink.link);
			}
		});
	}

	private void InitializePagedMailbox()
	{
		_mailLifecycle++;
		_mailboxVersion = 0uL;
		_hasMailboxVersion = false;
		_totalVisibleMailCount = 0;
		_unreadMailCount = 0;
		_unclaimedRewardMailCount = 0;
		_favoriteMailCount = 0;
		_summaryLoading = false;
		_summaryRequestedAgain = false;
		_syncing = false;
		_syncRequestedAgain = false;
		_deletedMailIds.Clear();
		_mailboxAlignmentCallbacks.Clear();
		ResetMailTabStates();
		NetManager.AddListener<SCMailboxDelta>(CSProtoIDType.SCProtoMailboxDelta, OnMailboxDeltaPushed);
		NetManager.AddListener<SCStartMailClaimAll>(CSProtoIDType.CSProtoStartMailClaimAll, OnStartMailClaimAllAck);
		NetManager.AddListener<SCMailClaimAllUpdate>(CSProtoIDType.SCProtoMailClaimAllUpdate, OnMailClaimAllUpdate);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.Reconnecting, OnMailConnectionInterrupted);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.None, OnMailConnectionInterrupted);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.InGame, OnMailAuthenticated);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnMailReconnected);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnMailReconnected);
		_mailEventsRegistered = true;
		RequestMailboxSummary();
	}

	private void ClearPagedMailbox()
	{
		_mailLifecycle++;
		if (_mailEventsRegistered)
		{
			NetManager.RemoveListener<SCMailboxDelta>(CSProtoIDType.SCProtoMailboxDelta, OnMailboxDeltaPushed);
			NetManager.RemoveListener<SCStartMailClaimAll>(CSProtoIDType.CSProtoStartMailClaimAll, OnStartMailClaimAllAck);
			NetManager.RemoveListener<SCMailClaimAllUpdate>(CSProtoIDType.SCProtoMailClaimAllUpdate, OnMailClaimAllUpdate);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.Reconnecting, OnMailConnectionInterrupted);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.None, OnMailConnectionInterrupted);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.InGame, OnMailAuthenticated);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnMailReconnected);
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnMailReconnected);
			_mailEventsRegistered = false;
		}
		_summaryLoading = false;
		_summaryRequestedAgain = false;
		_syncing = false;
		_syncRequestedAgain = false;
		_mailboxAlignmentCallbacks.Clear();
		_mailboxVersion = 0uL;
		_hasMailboxVersion = false;
		_totalVisibleMailCount = 0;
		_unreadMailCount = 0;
		_unclaimedRewardMailCount = 0;
		_favoriteMailCount = 0;
		_deletedMailIds.Clear();
		ResetMailTabStates();
	}

	public bool IsMailPageFresh(MailListType listType)
	{
		MailTabPageState mailTabState = GetMailTabState(listType);
		if (mailTabState.IsLoaded)
		{
			return !mailTabState.Dirty;
		}
		return false;
	}

	public void RequestMailFirstPage(MailListType listType, Action<MailPageLoadResult> callback, bool force = false)
	{
		if (!_mailPageActive)
		{
			return;
		}
		MailTabPageState mailTabState = GetMailTabState(listType);
		if (!mailTabState.Loading)
		{
			if (!force && mailTabState.IsLoaded && !mailTabState.Dirty)
			{
				callback?.Invoke(new MailPageLoadResult
				{
					Succeeded = true,
					ListType = listType,
					ApplyMode = MailPageApplyMode.None,
					Code = MailOperationCode.MailOperationOk,
					OldCount = mailTabState.MailIds.Count,
					NewCount = mailTabState.MailIds.Count
				});
			}
			else
			{
				RequestMailPage(mailTabState, listType, null, _hasMailboxVersion ? _mailboxVersion : 0, MailPageApplyMode.Replace, callback);
			}
		}
	}

	public void RequestNextMailPage(MailListType listType, Action<MailPageLoadResult> callback)
	{
		if (!_mailPageActive)
		{
			return;
		}
		MailTabPageState mailTabState = GetMailTabState(listType);
		if (mailTabState.IsLoaded && !mailTabState.Loading)
		{
			if (mailTabState.Dirty)
			{
				RecoverDirtyMailPage(mailTabState, listType, callback, 0);
			}
			else if (mailTabState.HasMore && mailTabState.NextCursor != null && mailTabState.NextCursor.Length != 0)
			{
				RequestMailPage(mailTabState, listType, CloneBytes(mailTabState.NextCursor), mailTabState.SnapshotVersion, MailPageApplyMode.Append, callback);
			}
		}
	}

	public List<MailItem> GetLoadedPageMails(MailListType listType)
	{
		List<MailItem> list = new List<MailItem>();
		MailTabPageState mailTabState = GetMailTabState(listType);
		for (int i = 0; i < mailTabState.MailIds.Count; i++)
		{
			if (_guid2MailItemDic.TryGetValue(mailTabState.MailIds.get_Item(i), out var value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public bool IsMailInLoadedPage(MailListType listType, ulong mailId)
	{
		return GetMailTabState(listType).MailIds.Contains(mailId);
	}

	public bool ContainsMail(ulong mailId)
	{
		return _guid2MailItemDic.ContainsKey(mailId);
	}

	public bool TryGetCachedMail(ulong mailId, out MailItem mail)
	{
		return _guid2MailItemDic.TryGetValue(mailId, out mail);
	}

	public bool ApplyMailboxDelta(MailboxDelta delta)
	{
		if (delta == null)
		{
			return false;
		}
		DeltaApplyResult deltaApplyResult = ApplyMailboxDeltaInternal(delta, notifyNewMail: false, dispatchEvents: true);
		if (deltaApplyResult == DeltaApplyResult.Gap)
		{
			MarkAllMailTabsDirty();
			EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailTabsDirtyChanged);
			RequestMailboxSync();
		}
		return deltaApplyResult == DeltaApplyResult.Applied;
	}

	private void RequestMailboxAlignment(Action<bool> callback)
	{
		if (callback != null)
		{
			_mailboxAlignmentCallbacks.Add(callback);
		}
		RequestMailboxSummary();
	}

	private void CompleteMailboxAlignment(bool succeeded)
	{
		if (_mailboxAlignmentCallbacks.Count != 0)
		{
			Action<bool>[] array = _mailboxAlignmentCallbacks.ToArray();
			_mailboxAlignmentCallbacks.Clear();
			for (int i = 0; i < array.Length; i++)
			{
				array[i]?.Invoke(succeeded);
			}
		}
	}

	private void RequestMailboxSummary()
	{
		if (_summaryLoading)
		{
			_summaryRequestedAgain = true;
			return;
		}
		_summaryLoading = true;
		_summaryRequestedAgain = false;
		uint lifecycle = _mailLifecycle;
		CSGetMailboxSummary cSGetMailboxSummary = ProtoFactory.Get<CSGetMailboxSummary>();
		cSGetMailboxSummary.knownMailboxVersion = (_hasMailboxVersion ? _mailboxVersion : 0);
		NetManager.SendMessage(CSProtoIDType.CSProtoGetMailboxSummary, cSGetMailboxSummary, (int errorCode, object msgData) =>
		{
			if (lifecycle == _mailLifecycle)
			{
				_summaryLoading = false;
				if (errorCode == 0 && msgData is SCGetMailboxSummary { code: MailOperationCode.MailOperationOk, summary: not null } sCGetMailboxSummary)
				{
					ulong mailboxVersion = sCGetMailboxSummary.summary.mailboxVersion;
					if (!_hasMailboxVersion)
					{
						ApplyMailboxSummary(sCGetMailboxSummary.summary);
						_mailboxVersion = mailboxVersion;
						_hasMailboxVersion = true;
					}
					else if (mailboxVersion > _mailboxVersion)
					{
						ApplyMailboxSummary(sCGetMailboxSummary.summary);
						RequestMailboxSync();
					}
					else if (mailboxVersion == _mailboxVersion)
					{
						ApplyMailboxSummary(sCGetMailboxSummary.summary);
					}
					EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailSummaryChanged);
					DealMailRedInfo();
					FinishSummaryRequest(succeeded: true);
				}
				else
				{
					FinishSummaryRequest(succeeded: false);
				}
			}
		});
	}

	private void FinishSummaryRequest(bool succeeded)
	{
		if (_summaryRequestedAgain)
		{
			_summaryRequestedAgain = false;
			RequestMailboxSummary();
		}
		else if (!succeeded)
		{
			CompleteMailboxAlignment(succeeded: false);
		}
		else if (!_syncing)
		{
			CompleteMailboxAlignment(succeeded: true);
		}
	}

	private void RequestMailboxSync()
	{
		if (!_hasMailboxVersion)
		{
			RequestMailboxSummary();
			return;
		}
		if (_syncing)
		{
			_syncRequestedAgain = true;
			return;
		}
		_syncing = true;
		_syncRequestedAgain = false;
		RequestMailboxSyncBatch(_mailboxVersion, _mailLifecycle);
	}

	private void RequestMailboxSyncBatch(ulong sinceVersion, uint lifecycle)
	{
		CSSyncMailbox cSSyncMailbox = ProtoFactory.Get<CSSyncMailbox>();
		cSSyncMailbox.sinceVersion = sinceVersion;
		cSSyncMailbox.maxDeltas = 100u;
		NetManager.SendMessage(CSProtoIDType.CSProtoSyncMailbox, cSSyncMailbox, (int errorCode, object msgData) =>
		{
			if (lifecycle == _mailLifecycle)
			{
				if (errorCode == 0 && msgData is SCSyncMailbox { code: MailOperationCode.MailOperationOk } sCSyncMailbox)
				{
					bool flag = false;
					for (int i = 0; i < sCSyncMailbox.deltas.Count; i++)
					{
						switch (ApplyMailboxDeltaInternal(sCSyncMailbox.deltas.get_Item(i), notifyNewMail: false, dispatchEvents: true))
						{
						case DeltaApplyResult.Reset:
							FinishMailboxSync(succeeded: false);
							return;
						case DeltaApplyResult.Gap:
							break;
						default:
							continue;
						}
						flag = true;
						break;
					}
					if (flag)
					{
						RequestMailboxSummary();
						FinishMailboxSync(succeeded: true);
					}
					else if (sCSyncMailbox.hasMore)
					{
						if (sCSyncMailbox.lastVersion <= sinceVersion)
						{
							RequestMailboxSummary();
							FinishMailboxSync(succeeded: true);
						}
						else
						{
							RequestMailboxSyncBatch(sCSyncMailbox.lastVersion, lifecycle);
						}
					}
					else if (sCSyncMailbox.mailboxVersion > _mailboxVersion)
					{
						RequestMailboxSummary();
						FinishMailboxSync(succeeded: true);
					}
					else
					{
						FinishMailboxSync(succeeded: true);
					}
				}
				else
				{
					FinishMailboxSync(succeeded: false);
				}
			}
		});
	}

	private void FinishMailboxSync(bool succeeded)
	{
		_syncing = false;
		if (_syncRequestedAgain)
		{
			_syncRequestedAgain = false;
			RequestMailboxSync();
		}
		else if (!succeeded)
		{
			CompleteMailboxAlignment(succeeded: false);
		}
		else if (!_summaryLoading)
		{
			CompleteMailboxAlignment(succeeded: true);
		}
	}

	private void RequestMailPage(MailTabPageState state, MailListType listType, byte[] cursor, ulong snapshotVersion, MailPageApplyMode applyMode, Action<MailPageLoadResult> callback, int conflictRetryCount = 0)
	{
		state.Loading = true;
		uint requestSequence = ++state.RequestSequence;
		uint lifecycle = _mailLifecycle;
		CSListMails cSListMails = ProtoFactory.Get<CSListMails>();
		cSListMails.listType = listType;
		cSListMails.cursor = cursor;
		cSListMails.limit = 30u;
		cSListMails.knownMailboxVersion = snapshotVersion;
		NetManager.SendMessage(CSProtoIDType.CSProtoListMails, cSListMails, (int errorCode, object msgData) =>
		{
			if (lifecycle == _mailLifecycle && requestSequence == state.RequestSequence)
			{
				state.Loading = false;
				if (errorCode != 0 || !(msgData is SCListMails sCListMails))
				{
					callback?.Invoke(FailedPageResult(listType, MailOperationCode.MailOperationNotReady));
				}
				else if (sCListMails.code != MailOperationCode.MailOperationOk)
				{
					if (sCListMails.code == MailOperationCode.MailOperationInvalidCursor || sCListMails.code == MailOperationCode.MailOperationConflict)
					{
						state.Dirty = true;
						state.NextCursor = null;
					}
					if (sCListMails.code == MailOperationCode.MailOperationConflict)
					{
						MarkAllMailTabsDirty();
						if (applyMode == MailPageApplyMode.Replace && (cursor == null || cursor.Length == 0) && conflictRetryCount < 1)
						{
							uint conflictLifecycle = _mailLifecycle;
							uint conflictPageSession = _mailPageSession;
							RequestMailboxAlignment((bool aligned) =>
							{
								if (conflictLifecycle == _mailLifecycle && requestSequence == state.RequestSequence && IsMailPageSessionActive(conflictPageSession))
								{
									if (!aligned)
									{
										callback?.Invoke(FailedPageResult(listType, MailOperationCode.MailOperationConflict));
									}
									else
									{
										RequestMailPage(state, listType, null, _hasMailboxVersion ? _mailboxVersion : 0, MailPageApplyMode.Replace, callback, conflictRetryCount + 1);
									}
								}
							});
							return;
						}
						RequestMailboxSummary();
					}
					callback?.Invoke(FailedPageResult(listType, sCListMails.code));
				}
				else
				{
					int count = state.MailIds.Count;
					if (applyMode == MailPageApplyMode.Replace)
					{
						state.MailIds.Clear();
					}
					bool flag = _hasMailboxVersion && sCListMails.mailboxVersion < _mailboxVersion;
					HashSet<ulong> hashSet = new HashSet<ulong>(state.MailIds);
					for (int num = 0; num < sCListMails.mails.Count; num++)
					{
						MailView mailView = sCListMails.mails.get_Item(num);
						if (mailView != null && mailView.mailId != 0L && (!flag || !_deletedMailIds.Contains(mailView.mailId)))
						{
							if (!flag || !_guid2MailItemDic.ContainsKey(mailView.mailId))
							{
								UpsertPagedMail(ConvertMailView(mailView), notifyNewMail: false);
							}
							if (hashSet.Add(mailView.mailId))
							{
								state.MailIds.Add(mailView.mailId);
							}
						}
					}
					state.NextCursor = CloneBytes(sCListMails.cursor);
					state.HasMore = sCListMails.hasMore;
					state.SnapshotVersion = ((applyMode == MailPageApplyMode.Replace) ? sCListMails.mailboxVersion : snapshotVersion);
					state.IsLoaded = true;
					state.LoadedPageCount = ((applyMode == MailPageApplyMode.Replace) ? 1 : (state.LoadedPageCount + 1));
					if (sCListMails.summary != null && (!_hasMailboxVersion || sCListMails.mailboxVersion >= _mailboxVersion))
					{
						ApplyMailboxSummary(sCListMails.summary);
					}
					if (!_hasMailboxVersion)
					{
						_mailboxVersion = sCListMails.mailboxVersion;
						_hasMailboxVersion = true;
					}
					else if (sCListMails.mailboxVersion > _mailboxVersion)
					{
						RequestMailboxSync();
					}
					state.Dirty = flag || sCListMails.mailboxVersion != _mailboxVersion;
					EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailSummaryChanged);
					DealMailRedInfo();
					DealMailRewardExpiredInfo();
					callback?.Invoke(new MailPageLoadResult
					{
						Succeeded = true,
						ListType = listType,
						ApplyMode = applyMode,
						Code = MailOperationCode.MailOperationOk,
						OldCount = count,
						NewCount = state.MailIds.Count
					});
				}
			}
		});
	}

	private void RecoverDirtyMailPage(MailTabPageState state, MailListType listType, Action<MailPageLoadResult> callback, int restartCount)
	{
		if (!_mailPageActive)
		{
			state.Loading = false;
			return;
		}
		int count = state.MailIds.Count;
		int targetPageCount = Math.Max(1, state.LoadedPageCount) + 1;
		ulong startVersion = (_hasMailboxVersion ? _mailboxVersion : 0);
		uint mailLifecycle = _mailLifecycle;
		uint mailPageSession = _mailPageSession;
		uint recoverySequence = ++state.RequestSequence;
		state.Loading = true;
		MailTabPageState staging = new MailTabPageState();
		RecoverDirtyMailPageStep(state, staging, listType, callback, count, targetPageCount, startVersion, mailLifecycle, mailPageSession, recoverySequence, restartCount);
	}

	private void RecoverDirtyMailPageStep(MailTabPageState liveState, MailTabPageState staging, MailListType listType, Action<MailPageLoadResult> callback, int oldCount, int targetPageCount, ulong startVersion, uint lifecycle, uint pageSession, uint recoverySequence, int restartCount)
	{
		if (!IsMailPageSessionActive(pageSession))
		{
			liveState.Loading = false;
			return;
		}
		bool flag = !staging.IsLoaded;
		MailPageApplyMode applyMode = (flag ? MailPageApplyMode.Replace : MailPageApplyMode.Append);
		byte[] cursor = (flag ? null : CloneBytes(staging.NextCursor));
		ulong snapshotVersion = (flag ? startVersion : staging.SnapshotVersion);
		RequestMailPage(staging, listType, cursor, snapshotVersion, applyMode, (MailPageLoadResult result) =>
		{
			if (lifecycle != _mailLifecycle || recoverySequence != liveState.RequestSequence || !IsMailPageSessionActive(pageSession))
			{
				liveState.Loading = false;
			}
			else if (result == null || !result.Succeeded)
			{
				liveState.Loading = false;
				callback?.Invoke(result ?? FailedPageResult(listType, MailOperationCode.MailOperationNotReady));
			}
			else if (staging.Dirty || staging.SnapshotVersion != _mailboxVersion)
			{
				liveState.Loading = false;
				if (restartCount < 1)
				{
					RecoverDirtyMailPage(liveState, listType, callback, restartCount + 1);
				}
				else
				{
					callback?.Invoke(FailedPageResult(listType, MailOperationCode.MailOperationConflict));
				}
			}
			else if (staging.LoadedPageCount < targetPageCount && staging.HasMore && staging.NextCursor != null && staging.NextCursor.Length != 0)
			{
				RecoverDirtyMailPageStep(liveState, staging, listType, callback, oldCount, targetPageCount, startVersion, lifecycle, pageSession, recoverySequence, restartCount);
			}
			else
			{
				liveState.MailIds.Clear();
				liveState.MailIds.AddRange(staging.MailIds);
				liveState.NextCursor = CloneBytes(staging.NextCursor);
				liveState.HasMore = staging.HasMore;
				liveState.SnapshotVersion = staging.SnapshotVersion;
				liveState.Dirty = staging.Dirty;
				liveState.IsLoaded = staging.IsLoaded;
				liveState.LoadedPageCount = staging.LoadedPageCount;
				liveState.Loading = false;
				callback?.Invoke(new MailPageLoadResult
				{
					Succeeded = true,
					ListType = listType,
					ApplyMode = MailPageApplyMode.Append,
					Code = MailOperationCode.MailOperationOk,
					OldCount = oldCount,
					NewCount = liveState.MailIds.Count
				});
			}
		});
	}

	private DeltaApplyResult ApplyMailboxDeltaInternal(MailboxDelta delta, bool notifyNewMail, bool dispatchEvents)
	{
		if (delta == null)
		{
			return DeltaApplyResult.Ignored;
		}
		if (delta.resetRequired)
		{
			ResetMailboxCache(delta.summary, delta.mailboxVersion);
			return DeltaApplyResult.Reset;
		}
		if (!_hasMailboxVersion)
		{
			return DeltaApplyResult.Gap;
		}
		if (delta.baseVersion < _mailboxVersion)
		{
			return DeltaApplyResult.Ignored;
		}
		if (delta.baseVersion > _mailboxVersion)
		{
			return DeltaApplyResult.Gap;
		}
		if (delta.mailboxVersion != delta.baseVersion + 1)
		{
			return DeltaApplyResult.Gap;
		}
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < delta.changes.Count; i++)
		{
			MailboxChange mailboxChange = delta.changes.get_Item(i);
			if (mailboxChange == null)
			{
				continue;
			}
			switch (mailboxChange.type)
			{
			case MailboxChangeType.MailboxChangeTypeUpsert:
				if (mailboxChange.mail != null)
				{
					UpsertPagedMail(ConvertMailView(mailboxChange.mail), notifyNewMail);
				}
				break;
			case MailboxChangeType.MailboxChangeTypeDelete:
				if (mailboxChange.mailId != 0L)
				{
					RemovePagedMail(mailboxChange.mailId);
					list.Add(mailboxChange.mailId);
				}
				break;
			}
		}
		_mailboxVersion = delta.mailboxVersion;
		_hasMailboxVersion = true;
		if (delta.summary != null)
		{
			ApplyMailboxSummary(delta.summary);
		}
		MarkAllMailTabsDirty();
		if (dispatchEvents)
		{
			EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailSummaryChanged);
			EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailTabsDirtyChanged);
			if (list.Count > 0)
			{
				EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.RemovedMail, VarList.Get() < list.ToArray());
			}
		}
		return DeltaApplyResult.Applied;
	}

	private void OnMailboxDeltaPushed(int errorCode, SCMailboxDelta response)
	{
		if (errorCode != 0 || response == null)
		{
			return;
		}
		if (response.capacityFullNotice)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_new_mail"));
		}
		if (response.delta != null)
		{
			DeltaApplyResult deltaApplyResult = ApplyMailboxDeltaInternal(response.delta, notifyNewMail: true, dispatchEvents: true);
			if (deltaApplyResult == DeltaApplyResult.Gap)
			{
				MarkAllMailTabsDirty();
				EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailTabsDirtyChanged);
				RequestMailboxSync();
			}
			if (deltaApplyResult == DeltaApplyResult.Applied)
			{
				DealMailRedInfo();
			}
		}
	}

	private void OnMailReconnected(EGameConnectStatus status, VarList args)
	{
		RequestMailboxSummary();
	}

	private void OnMailAuthenticated(EGameConnectStatus status, VarList args)
	{
		ResetMailClaimAllSequence();
	}

	private void OnMailConnectionInterrupted(EGameConnectStatus status, VarList args)
	{
		InterruptMailClaimAllConnection();
	}

	private void ApplyMailboxSummary(MailboxSummary summary)
	{
		if (summary != null)
		{
			_totalVisibleMailCount = SafeCount(summary.totalVisibleCount);
			_unreadMailCount = SafeCount(summary.unreadCount);
			_unclaimedRewardMailCount = SafeCount(summary.unclaimedRewardMailCount);
			_favoriteMailCount = SafeCount(summary.favoriteCount);
			AzurWorld.RedDotMgr.MarkDirty("Mail");
		}
	}

	private void ResetMailboxCache(MailboxSummary summary, ulong fallbackVersion = 0uL)
	{
		_mailLifecycle++;
		_summaryLoading = false;
		_summaryRequestedAgain = false;
		_syncing = false;
		_syncRequestedAgain = false;
		_mailboxAlignmentCallbacks.Clear();
		InvalidateMailOperationsForMailboxReset();
		_guid2MailItemDic.Clear();
		_deletedMailIds.Clear();
		StopAllMailTimers();
		ResetMailTabStates();
		ApplyMailboxSummary(summary);
		_mailboxVersion = summary?.mailboxVersion ?? fallbackVersion;
		_hasMailboxVersion = true;
		EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailSummaryChanged);
		EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailTabsDirtyChanged);
		EventAdapter<EMailEvents>.instance.Dispatch(EMailEvents.MailboxReset);
	}

	private void UpsertPagedMail(MailItem source, bool notifyNewMail)
	{
		if (source != null && source.m_guid != 0L)
		{
			bool flag = !_guid2MailItemDic.TryGetValue(source.m_guid, out var value);
			if (flag)
			{
				_guid2MailItemDic.Add(source.m_guid, source);
				value = source;
			}
			else
			{
				CopyMailItem(source, value);
			}
			if (_mailRewardExpiredTimerIdDic.TryGetValue(value.m_guid, out var value2))
			{
				TimerMgr.instance.Stop(value2);
				_mailRewardExpiredTimerIdDic.Remove(value.m_guid);
			}
			SetupMailRewardExpiredTimer(value);
			if (flag & notifyNewMail)
			{
				CheckMailTip(value.m_templateId);
			}
		}
	}

	private void RemovePagedMail(ulong mailId)
	{
		RemoveMail(mailId);
		_deletedMailIds.Add(mailId);
		if (_mailRedTimerIdDic.TryGetValue(mailId, out var value))
		{
			TimerMgr.instance.Stop(value);
			_mailRedTimerIdDic.Remove(mailId);
		}
		if (_mailRewardExpiredTimerIdDic.TryGetValue(mailId, out var value2))
		{
			TimerMgr.instance.Stop(value2);
			_mailRewardExpiredTimerIdDic.Remove(mailId);
		}
		foreach (MailTabPageState value3 in _mailTabStates.Values)
		{
			value3.MailIds.Remove(mailId);
		}
	}

	private void StopAllMailTimers()
	{
		foreach (int value in _mailRedTimerIdDic.Values)
		{
			TimerMgr.instance.Stop(value);
		}
		foreach (int value2 in _mailRewardExpiredTimerIdDic.Values)
		{
			TimerMgr.instance.Stop(value2);
		}
		_mailRedTimerIdDic.Clear();
		_mailRewardExpiredTimerIdDic.Clear();
	}

	private void MarkAllMailTabsDirty()
	{
		foreach (MailTabPageState value in _mailTabStates.Values)
		{
			value.Dirty = true;
		}
	}

	private bool CancelPendingMailPageRequests()
	{
		bool result = false;
		foreach (MailTabPageState value in _mailTabStates.Values)
		{
			if (value.Loading)
			{
				value.RequestSequence++;
				value.Loading = false;
				value.Dirty = true;
				result = true;
			}
		}
		return result;
	}

	private MailTabPageState GetMailTabState(MailListType listType)
	{
		if (!_mailTabStates.TryGetValue(listType, out var value))
		{
			value = new MailTabPageState();
			_mailTabStates.Add(listType, value);
		}
		return value;
	}

	private void ResetMailTabStates()
	{
		if (_mailTabStates.Count == 0)
		{
			_mailTabStates.Add(MailListType.MailListTypeAll, new MailTabPageState());
			_mailTabStates.Add(MailListType.MailListTypeUnread, new MailTabPageState());
			_mailTabStates.Add(MailListType.MailListTypeFavorite, new MailTabPageState());
			return;
		}
		foreach (MailTabPageState value in _mailTabStates.Values)
		{
			value.Reset();
		}
	}

	private MailItem ConvertMailView(MailView source)
	{
		string content = DecodeUtf8(source.content);
		Dictionary<string, object> mailDataDic;
		return new MailItem
		{
			m_fetch = source.claimed,
			m_senderId = DecodeUtf8(source.senderId),
			m_title = DecodeUtf8(source.title),
			m_createtm = source.createTime,
			m_businessEventTime = source.businessEventTime,
			m_effecttm = ToLegacyExpireDuration(source.createTime, source.expireTime),
			m_templateId = source.templateId,
			m_guid = source.mailId,
			m_gmId = source.gmId,
			m_read = source.read,
			m_collect = source.favorite,
			m_reward = CloneCommonItems(source.reward?.rewards),
			m_args = CloneExtraInfos(source.args),
			m_content = GetArgsDictByMailContent(content, out mailDataDic),
			m_mailDataDic = mailDataDic
		};
	}

	private static void CopyMailItem(MailItem source, MailItem target)
	{
		target.m_fetch = source.m_fetch;
		target.m_senderId = source.m_senderId;
		target.m_content = source.m_content;
		target.m_title = source.m_title;
		target.m_effecttm = source.m_effecttm;
		target.m_templateId = source.m_templateId;
		target.m_reward = source.m_reward;
		target.m_createtm = source.m_createtm;
		target.m_businessEventTime = source.m_businessEventTime;
		target.m_guid = source.m_guid;
		target.m_gmId = source.m_gmId;
		target.m_read = source.m_read;
		target.m_collect = source.m_collect;
		target.m_mailDataDic = source.m_mailDataDic;
		target.m_args = source.m_args;
		target.m_weight = source.m_weight;
	}

	private static List<Protocal.Cs.CommonItem> CloneCommonItems(IList<Protocal.Cs.CommonItem> source)
	{
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		if (source == null)
		{
			return list;
		}
		for (int i = 0; i < source.Count; i++)
		{
			Protocal.Cs.CommonItem commonItem = CloneCommonItem(source.get_Item(i));
			if (commonItem != null)
			{
				list.Add(commonItem);
			}
		}
		return list;
	}

	private static Protocal.Cs.CommonItem CloneCommonItem(Protocal.Cs.CommonItem source)
	{
		if (source == null)
		{
			return null;
		}
		Protocal.Cs.CommonItem commonItem = new Protocal.Cs.CommonItem
		{
			itemid = source.itemid,
			itemnum = source.itemnum,
			deadtime = source.deadtime,
			exts = ((source.exts == null) ? null : ((uint[])source.exts.Clone())),
			itemtype = source.itemtype,
			guid = source.guid,
			moreItemnum = source.moreItemnum,
			sortArg1 = source.sortArg1,
			sortArg2 = source.sortArg2,
			src = source.src,
			firstGet = source.firstGet,
			fullResonance = source.fullResonance
		};
		if (commonItem.itemtype == 43)
		{
			commonItem.itemtype = 3u;
			commonItem.itemid = 5999999u;
		}
		for (int i = 0; i < source.varitems.Count; i++)
		{
			Protocal.Cs.CommonItem commonItem2 = CloneCommonItem(source.varitems.get_Item(i));
			if (commonItem2 != null)
			{
				commonItem.varitems.Add(commonItem2);
			}
		}
		for (int j = 0; j < source.extContexts.Count; j++)
		{
			ExtContext extContext = source.extContexts.get_Item(j);
			if (extContext != null)
			{
				commonItem.extContexts.Add(new ExtContext
				{
					arg1 = extContext.arg1,
					arg2 = extContext.arg2,
					arg3 = extContext.arg3
				});
			}
		}
		return commonItem;
	}

	private static List<ExtraInfo> CloneExtraInfos(IList<ExtraInfo> source)
	{
		List<ExtraInfo> list = new List<ExtraInfo>();
		if (source == null)
		{
			return list;
		}
		for (int i = 0; i < source.Count; i++)
		{
			ExtraInfo extraInfo = source.get_Item(i);
			if (extraInfo != null)
			{
				list.Add(new ExtraInfo
				{
					attrId = extraInfo.attrId,
					val = extraInfo.val,
					strVal = extraInfo.strVal
				});
			}
		}
		return list;
	}

	private static uint ToLegacyExpireDuration(uint createTime, uint expireTime)
	{
		if (expireTime == 0)
		{
			return 0u;
		}
		if (expireTime > createTime)
		{
			return expireTime - createTime;
		}
		return 1u;
	}

	private static string DecodeUtf8(byte[] bytes)
	{
		if (bytes != null && bytes.Length != 0)
		{
			return Encoding.UTF8.GetString(bytes);
		}
		return string.Empty;
	}

	private static byte[] CloneBytes(byte[] bytes)
	{
		if (bytes != null && bytes.Length != 0)
		{
			return (byte[])bytes.Clone();
		}
		return null;
	}

	private static int SafeCount(uint count)
	{
		if (count <= int.MaxValue)
		{
			return (int)count;
		}
		return int.MaxValue;
	}

	private static MailPageLoadResult FailedPageResult(MailListType listType, MailOperationCode code)
	{
		return new MailPageLoadResult
		{
			Succeeded = false,
			ListType = listType,
			ApplyMode = MailPageApplyMode.None,
			Code = code
		};
	}

	public bool GetMail(ulong guid, out MailItem mailItem)
	{
		if (_guid2MailItemDic.TryGetValue(guid, out mailItem))
		{
			return false;
		}
		mailItem = new MailItem();
		return true;
	}

	public bool GetFetchMail(ulong guid)
	{
		GetMail(guid, out var mailItem);
		if (mailItem.m_reward == null || mailItem.m_reward.Count == 0)
		{
			return true;
		}
		return mailItem.m_fetch;
	}

	public override void Initialize()
	{
		ClearPagedMailbox();
		_guid2MailItemDic.Clear();
		_mailRedTimerIdDic.Clear();
		_mailRewardExpiredTimerIdDic.Clear();
		ClearMailOperationState();
		InitializePagedMailbox();
	}

	public override void Clear()
	{
		ClearPagedMailbox();
		StopAllMailTimers();
		_guid2MailItemDic.Clear();
		ClearMailOperationState();
	}

	private void RemoveMail(ulong guid)
	{
		_guid2MailItemDic.Remove(guid);
	}
}
