using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class NoticeModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInnerShowNotice_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NoticeResultType> _003C_003Et__builder;

		public int noticeId;

		public List<string> tempDynParams;

		private CfgNotice _003CcfgNotice_003E5__2;

		private string _003CfinalDesc_003E5__3;

		private UD_Confirm _003Cd_003E5__4;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			NoticeResultType result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0177;
				}
				if (num == 1)
				{
					goto IL_01b7;
				}
				_003CcfgNotice_003E5__2 = TableCenter.notice.Get(noticeId);
				if (_003CcfgNotice_003E5__2 == null)
				{
					result = NoticeResultType.Exception;
				}
				else
				{
					if (_003CcfgNotice_003E5__2.Type != NoticeType.Confirm || !_003CcfgNotice_003E5__2.CanBeIgnored)
					{
						goto IL_008b;
					}
					PlayerPreferenceBool noticeIgnorePreference = GetNoticeIgnorePreference(_003CcfgNotice_003E5__2.Id, GameDataCenter.PlayerData?.pid ?? 0);
					if (noticeIgnorePreference == null || !noticeIgnorePreference.Value)
					{
						goto IL_008b;
					}
					result = NoticeResultType.Confirm;
				}
				goto end_IL_0007;
				IL_017f:
				UIConfirm entityUI = ManagerCenter.UI.GetEntityUI<UIConfirm>();
				if (entityUI != null && entityUI.isActive)
				{
					_003Cd_003E5__4 = UD_Confirm.Create(_003CcfgNotice_003E5__2, _003CfinalDesc_003E5__3, null, null, null);
					goto IL_01b7;
				}
				result = NoticeResultType.CancelBySystem;
				goto end_IL_0007;
				IL_01b7:
				try
				{
					UniTask<NoticeResultType>.Awaiter awaiter2;
					if (num != 1)
					{
						awaiter2 = entityUI.PopWindow(_003Cd_003E5__4).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					result = awaiter2.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						ClassPool<UD_Confirm>.Put(_003Cd_003E5__4);
					}
				}
				goto end_IL_0007;
				IL_0177:
				awaiter.GetResult();
				goto IL_017f;
				IL_008b:
				_003CfinalDesc_003E5__3 = ((tempDynParams == null) ? _003CcfgNotice_003E5__2.Describe : FormatDynText(_003CcfgNotice_003E5__2.Describe, tempDynParams));
				switch (_003CcfgNotice_003E5__2.Type)
				{
				case NoticeType.Float:
					ManagerCenter.UI.ShowWindow<UIFloatNotice>(UD_FloatNotice.Create(_003CfinalDesc_003E5__3));
					goto case NoticeType.Runing;
				case NoticeType.Confirm:
					break;
				default:
					LogGame.LogError($"不支持的类型, by id = {noticeId} , type = {_003CcfgNotice_003E5__2.Type} ");
					goto case NoticeType.Runing;
				case NoticeType.Runing:
				case NoticeType.Chat:
					_003Cd_003E5__4 = null;
					result = NoticeResultType.None;
					goto end_IL_0007;
				}
				entityUI = ManagerCenter.UI.GetEntityUI<UIConfirm>();
				if (entityUI == null || !entityUI.isActive)
				{
					awaiter = ManagerCenter.UI.ShowWindowAsync<UIConfirm>().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0177;
				}
				goto IL_017f;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcfgNotice_003E5__2 = null;
				_003CfinalDesc_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcfgNotice_003E5__2 = null;
			_003CfinalDesc_003E5__3 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInnerShowCostConfirm_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NoticeResultType> _003C_003Et__builder;

		public int noticeCid;

		public List<string> dynParams;

		public List<int> itemCidNums;

		private UD_ConfirmItem _003Cd_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			NoticeResultType result;
			try
			{
				CfgNotice cfgNotice = default;
				if ((uint)num > 2u)
				{
					cfgNotice = TableCenter.notice.Get(noticeCid);
					string finelDesc = ((dynParams == null) ? cfgNotice.Describe : FormatDynText(cfgNotice.Describe, dynParams));
					List<int> list = ListPool<int>.Get();
					list.AddRange(itemCidNums);
					_003Cd_003E5__2 = UD_ConfirmItem.Create(cfgNotice, finelDesc, list, null, null, null);
				}
				try
				{
					UniTask<bool>.Awaiter awaiter2;
					UniTask<NoticeResultType>.Awaiter awaiter;
					BaseNoticeEntityUI baseNoticeEntityUI;
					switch (num)
					{
					default:
					{
						baseNoticeEntityUI = null;
						NoticeType type = cfgNotice.Type;
						if (type == NoticeType.ConfirmItem)
						{
							awaiter2 = ManagerCenter.UI.ShowWindowAsync<UIConfirmItem>().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_00f2;
						}
						if (type == NoticeType.ConfirmCost)
						{
							awaiter2 = ManagerCenter.UI.ShowWindowAsync<UIConfirmCost>().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_016c;
						}
						LogGame.LogError($"不支持的道具确认框类型, id = {noticeCid} , type = {cfgNotice.Type} ");
						result = NoticeResultType.None;
						goto end_IL_0065;
					}
					case 0:
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f2;
					case 1:
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_016c;
					case 2:
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_00f2:
						awaiter2.GetResult();
						baseNoticeEntityUI = ManagerCenter.UI.GetEntityUI<UIConfirmItem>();
						goto IL_01ae;
						IL_016c:
						awaiter2.GetResult();
						baseNoticeEntityUI = ManagerCenter.UI.GetEntityUI<UIConfirmCost>();
						goto IL_01ae;
						IL_01ae:
						if (baseNoticeEntityUI != null && baseNoticeEntityUI.isActive)
						{
							awaiter = baseNoticeEntityUI.PopWindow(_003Cd_003E5__2).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							break;
						}
						result = NoticeResultType.CancelBySystem;
						goto end_IL_0065;
					}
					result = awaiter.GetResult();
					end_IL_0065:;
				}
				finally
				{
					if (num < 0)
					{
						ClassPool<UD_ConfirmItem>.Put(_003Cd_003E5__2);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cd_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cd_003E5__2 = null;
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

	private static string[] _dynTextParams = new string[8];

	private static bool s_isShowingKeyItemNotice;

	private static Queue<(int, int)> s_keyItemNoticeWaitQueue = new Queue<(int, int)>();

	private static Queue<(int itemCid, int itemNum)> s_secondarySystemItemNoticeQueue = new Queue<(int, int)>();

	private static Queue<string> _rollingNoticeQueue = new Queue<string>();

	public static void ClearAll()
	{
		_rollingNoticeQueue.Clear();
		s_secondarySystemItemNoticeQueue.Clear();
	}

	public static void ShowErrorNotice(int code)
	{
		if (code > 0)
		{
			CfgErrorCode cfgErrorCode = TableCenter.errorCode.Get(code);
			string text = ((cfgErrorCode == null) ? $"ErrorCode : {code}" : cfgErrorCode.Describe);
			ManagerCenter.UI.ShowWindow<UIFloatNotice>(UD_FloatNotice.Create(text));
		}
	}

	public static void ShowDebugFloat(string text)
	{
		ManagerCenter.UI.ShowWindow<UIFloatNotice>(UD_FloatNotice.Create(text));
	}

	private static string FormatDynText(string text, List<string> dynParams)
	{
		if (dynParams == null || dynParams.Count == 0)
		{
			return text ?? string.Empty;
		}
		if (string.IsNullOrEmpty(text))
		{
			return dynParams.get_Item(0);
		}
		switch (dynParams.Count)
		{
		case 0:
			return text;
		case 1:
			return string.Format(text, dynParams.get_Item(0));
		case 2:
			return string.Format(text, dynParams.get_Item(0), dynParams.get_Item(1));
		case 3:
			return string.Format(text, dynParams.get_Item(0), dynParams.get_Item(1), dynParams.get_Item(2));
		default:
		{
			int num = Math.Min(_dynTextParams.Length, dynParams.Count);
			for (int i = 0; i < num; i++)
			{
				_dynTextParams[i] = dynParams.get_Item(i);
			}
			object[] dynTextParams = _dynTextParams;
			return string.Format(text, dynTextParams);
		}
		}
	}

	public static PlayerPreferenceBool GetNoticeIgnorePreference(int noticeId, long playerId)
	{
		DateTime serverTime = Singleton<GameServerModule>.Instance.ServerTime;
		if (playerId <= 0 || serverTime == default(DateTime))
		{
			return null;
		}
		return new PlayerPreferenceBool(string.Format("{0}{1:yyyyMMdd}_{2}_{3}", "Game_NoticeIgnored_", serverTime, playerId, noticeId));
	}

	private static void InnerShowNotice(int cfgNoticeId, Action callConfirm, Action callCancel, Action callClose, List<string> tempDynParams, Action<bool> callConfirmWithToggle = null)
	{
		CfgNotice cfgNotice = TableCenter.notice.Get(cfgNoticeId);
		if (cfgNotice.Type == NoticeType.Confirm && cfgNotice.CanBeIgnored)
		{
			PlayerPreferenceBool noticeIgnorePreference = GetNoticeIgnorePreference(cfgNotice.Id, GameDataCenter.PlayerData?.pid ?? 0);
			if (noticeIgnorePreference != null && noticeIgnorePreference.Value)
			{
				callConfirm?.Invoke();
				return;
			}
		}
		string text = ((tempDynParams == null) ? cfgNotice.Describe : FormatDynText(cfgNotice.Describe, tempDynParams));
		switch (cfgNotice.Type)
		{
		case NoticeType.Float:
			ManagerCenter.UI.ShowWindow<UIFloatNotice>(UD_FloatNotice.Create(text));
			break;
		case NoticeType.Runing:
			_rollingNoticeQueue.Enqueue(text);
			if (!ManagerCenter.UI.IsWindowShowing<UIRollingNotice>())
			{
				ManagerCenter.UI.ShowWindow<UIRollingNotice>();
			}
			break;
		case NoticeType.Confirm:
		{
			UD_Confirm data = UD_Confirm.Create(cfgNotice, text, callConfirm, callCancel, callClose);
			ManagerCenter.UI.ShowWindow<UIConfirm>(data);
			break;
		}
		default:
			LogGame.LogError($"不支持的类型, by id = {cfgNoticeId} , type = {cfgNotice.Type} ");
			break;
		case NoticeType.Chat:
			break;
		}
	}

	public static void ShowNotice(int cfgNoticeId, Action callConfirm)
	{
		InnerShowNotice(cfgNoticeId, callConfirm, null, null, null);
	}

	public static void ShowNotice(int cfgNoticeId, Action callConfirm, Action callCancel, Action callClose)
	{
		InnerShowNotice(cfgNoticeId, callConfirm, callCancel, callClose, null);
	}

	public static void ShowNotice(int cfgNoticeId, Action callConfirm, Action callCancel, Action callClose, string p1)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		InnerShowNotice(cfgNoticeId, callConfirm, callCancel, callClose, list);
		ListPool<string>.Put(list);
	}

	public static void ShowNotice(int cfgNoticeId, Action callConfirm, Action callCancel, Action callClose, string p1, string p2)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		list.Add(p2);
		InnerShowNotice(cfgNoticeId, callConfirm, callCancel, callClose, list);
		ListPool<string>.Put(list);
	}

	public static void ShowNotice(int cfgNoticeId, Action callConfirm, Action callCancel, Action callClose, string p1, string p2, string p3)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		list.Add(p2);
		list.Add(p3);
		InnerShowNotice(cfgNoticeId, callConfirm, callCancel, callClose, list);
		ListPool<string>.Put(list);
	}

	public static void ShowNotice(int cfgNoticeId, Action callConfirm, Action callCancel, Action callClose, List<string> dynTextParams)
	{
		InnerShowNotice(cfgNoticeId, callConfirm, callCancel, callClose, dynTextParams);
	}

	public static UniTask<NoticeResultType> ShowNotice(int cfgNoticeId)
	{
		return InnerShowNotice(cfgNoticeId, null);
	}

	public static UniTask<NoticeResultType> ShowNotice(int cfgNoticeId, string p1)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		UniTask<NoticeResultType> result = InnerShowNotice(cfgNoticeId, list);
		ListPool<string>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowNotice(int cfgNoticeId, string p1, string p2)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		list.Add(p2);
		UniTask<NoticeResultType> result = InnerShowNotice(cfgNoticeId, list);
		ListPool<string>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowNotice(int cfgNoticeId, string p1, string p2, string p3)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		list.Add(p2);
		list.Add(p3);
		UniTask<NoticeResultType> result = InnerShowNotice(cfgNoticeId, list);
		ListPool<string>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowNotice(int cfgNoticeId, List<string> dynTextParams)
	{
		return InnerShowNotice(cfgNoticeId, dynTextParams);
	}

	[AsyncStateMachine(typeof(_003CInnerShowNotice_003Ed__22))]
	private static UniTask<NoticeResultType> InnerShowNotice(int noticeId, List<string> tempDynParams)
	{
		_003CInnerShowNotice_003Ed__22 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<NoticeResultType>.Create();
		stateMachine.noticeId = noticeId;
		stateMachine.tempDynParams = tempDynParams;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void ShowNoticeNoCall(int cfgNoticeId)
	{
		InnerShowNotice(cfgNoticeId, null, null, null, null);
	}

	public static void ShowNoticeNoCall(int cfgNoticeId, string p1)
	{
		ShowNotice(cfgNoticeId, null, null, null, p1);
	}

	public static void ShowNoticeNoCall(int cfgNoticeId, string p1, string p2)
	{
		ShowNotice(cfgNoticeId, null, null, null, p1, p2);
	}

	public static void ShowNoticeNoCall(int cfgNoticeId, string p1, string p2, string p3)
	{
		ShowNotice(cfgNoticeId, null, null, null, p1, p2, p3);
	}

	public static void ShowNoticeNoCall(int cfgNoticeId, List<string> dynTextParams)
	{
		ShowNotice(cfgNoticeId, null, null, null, dynTextParams);
	}

	public static void ShowCostConfirm(int noticeCid, int itemCid, int itemNum, Action callConfirm)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(itemCid);
		list.Add(itemNum);
		ShowCostConfirm(noticeCid, list, callConfirm);
		ListPool<int>.Put(list);
	}

	public static void ShowCostConfirm(int noticeCid, int itemCid, int itemNum, Action callConfirm, string p1)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(itemCid);
		list.Add(itemNum);
		ShowCostConfirm(noticeCid, list, callConfirm, p1);
		ListPool<int>.Put(list);
	}

	public static void ShowCostConfirm(int noticeCid, int itemCid, int itemNum, Action callConfirm, string p1, string p2)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(itemCid);
		list.Add(itemNum);
		ShowCostConfirm(noticeCid, list, callConfirm, p1, p2);
		ListPool<int>.Put(list);
	}

	public static void ShowCostConfirm(int noticeCid, int itemCid, int itemNum, Action callConfirm, string p1, string p2, string p3)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(itemCid);
		list.Add(itemNum);
		ShowCostConfirm(noticeCid, list, callConfirm, p1, p2, p3);
		ListPool<int>.Put(list);
	}

	public static void ShowCostConfirm(int noticeCid, List<int> itemCidNums, Action callConfirm)
	{
		InnerShowCostConfirm(noticeCid, itemCidNums, callConfirm, null, null, null);
	}

	public static void ShowCostConfirm(int noticeCid, List<int> itemCidNums, Action callConfirm, string p1)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		InnerShowCostConfirm(noticeCid, itemCidNums, callConfirm, null, null, list);
		ListPool<string>.Put(list);
	}

	public static void ShowCostConfirm(int noticeCid, List<int> itemCidNums, Action callConfirm, string p1, string p2)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		list.Add(p2);
		InnerShowCostConfirm(noticeCid, itemCidNums, callConfirm, null, null, list);
		ListPool<string>.Put(list);
	}

	public static void ShowCostConfirm(int noticeCid, List<int> itemCidNums, Action callConfirm, string p1, string p2, string p3)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		list.Add(p2);
		list.Add(p3);
		InnerShowCostConfirm(noticeCid, itemCidNums, callConfirm, null, null, list);
		ListPool<string>.Put(list);
	}

	public static void ShowCostConfirm(int noticeCid, List<int> itemCidNums, Action callConfirm, List<string> dynTextParams)
	{
		InnerShowCostConfirm(noticeCid, itemCidNums, callConfirm, null, null, dynTextParams);
	}

	public static void ShowCostConfirm(int noticeCid, List<int> itemCidNums, Action callConfirm, Action callCancel, Action callClose, List<string> dynTextParams)
	{
		InnerShowCostConfirm(noticeCid, itemCidNums, callConfirm, callCancel, callClose, dynTextParams);
	}

	private static void InnerShowCostConfirm(int noticeCid, List<int> itemCidNums, Action callConfirm, Action callCancel, Action callClose, List<string> dynParams)
	{
		CfgNotice cfgNotice = TableCenter.notice.Get(noticeCid);
		string finelDesc = ((dynParams == null) ? cfgNotice.Describe : FormatDynText(cfgNotice.Describe, dynParams));
		List<int> list = ListPool<int>.Get();
		list.AddRange(itemCidNums);
		UD_ConfirmItem data = UD_ConfirmItem.Create(cfgNotice, finelDesc, list, callConfirm, callCancel, callClose);
		switch (cfgNotice.Type)
		{
		case NoticeType.ConfirmItem:
			ManagerCenter.UI.ShowWindow<UIConfirmItem>(data);
			break;
		case NoticeType.ConfirmCost:
			ManagerCenter.UI.ShowWindow<UIConfirmCost>(data);
			break;
		default:
			LogGame.LogError($"不支持的道具确认框类型, id = {noticeCid} , type = {cfgNotice.Type} ");
			break;
		}
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, int itemCid, int itemNum)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(itemCid);
		list.Add(itemNum);
		UniTask<NoticeResultType> result = ShowCostConfirm(noticeCid, list);
		ListPool<int>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, int itemCid, int itemNum, string p1)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(itemCid);
		list.Add(itemNum);
		UniTask<NoticeResultType> result = ShowCostConfirm(noticeCid, list, p1);
		ListPool<int>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, int itemCid, int itemNum, string p1, string p2)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(itemCid);
		list.Add(itemNum);
		UniTask<NoticeResultType> result = ShowCostConfirm(noticeCid, list, p1, p2);
		ListPool<int>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, int itemCid, int itemNum, string p1, string p2, string p3)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(itemCid);
		list.Add(itemNum);
		UniTask<NoticeResultType> result = ShowCostConfirm(noticeCid, list, p1, p2, p3);
		ListPool<int>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, List<int> itemCidNums)
	{
		return InnerShowCostConfirm(noticeCid, itemCidNums, null);
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, List<int> itemCidNums, string p1)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		UniTask<NoticeResultType> result = InnerShowCostConfirm(noticeCid, itemCidNums, list);
		ListPool<string>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, List<int> itemCidNums, string p1, string p2)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		list.Add(p2);
		UniTask<NoticeResultType> result = InnerShowCostConfirm(noticeCid, itemCidNums, list);
		ListPool<string>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, List<int> itemCidNums, string p1, string p2, string p3)
	{
		List<string> list = ListPool<string>.Get();
		list.Add(p1);
		list.Add(p2);
		list.Add(p3);
		UniTask<NoticeResultType> result = InnerShowCostConfirm(noticeCid, itemCidNums, list);
		ListPool<string>.Put(list);
		return result;
	}

	public static UniTask<NoticeResultType> ShowCostConfirm(int noticeCid, List<int> itemCidNums, List<string> dynTextParams)
	{
		return InnerShowCostConfirm(noticeCid, itemCidNums, dynTextParams);
	}

	[AsyncStateMachine(typeof(_003CInnerShowCostConfirm_003Ed__48))]
	private static UniTask<NoticeResultType> InnerShowCostConfirm(int noticeCid, List<int> itemCidNums, List<string> dynParams)
	{
		_003CInnerShowCostConfirm_003Ed__48 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<NoticeResultType>.Create();
		stateMachine.noticeCid = noticeCid;
		stateMachine.itemCidNums = itemCidNums;
		stateMachine.dynParams = dynParams;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void ShowNoticeFloatItem(int itemCid, int itemNum)
	{
		ManagerCenter.UI.ShowWindow<UIFloatNoticeItem>(UD_FloatNoticeItem.Create(itemCid, itemNum));
	}

	public static void ShowFloatItemOrKeyItem(int itemCid, int itemNum)
	{
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		if (!cfgItem.KeyItemDisplay)
		{
			if (cfgItem.IsVisible)
			{
				ShowNoticeFloatItem(itemCid, itemNum);
			}
		}
		else
		{
			ShowKeyItemNotice(itemCid, itemNum).Forget();
		}
	}

	public static void ShowGetItemOnSecondarySystemNoticePanel(int itemCid, int itemNum)
	{
		s_secondarySystemItemNoticeQueue.Enqueue((itemCid, itemNum));
		MsgDispatcher.Broadcast(MsgEventType.SecondarySysNoticePanel_AddItem);
	}

	internal static bool TryPeekSecondarySystemItemNotice(out (int itemCid, int itemNum) notice)
	{
		return s_secondarySystemItemNoticeQueue.TryPeek(ref notice);
	}

	internal static void RemoveSecondarySystemItemNotice()
	{
		s_secondarySystemItemNoticeQueue.Dequeue();
	}

	private static async UniTaskVoid ShowKeyItemNotice(int itemCid, int itemNum)
	{
		if (s_isShowingKeyItemNotice)
		{
			s_keyItemNoticeWaitQueue.Enqueue((itemCid, itemNum));
		}
		else
		{
			await DisplayKeyItemNoticeNow(itemCid, itemNum);
		}
	}

	private static async UniTask DisplayKeyItemNoticeNow(int itemCid, int itemNum)
	{
		s_isShowingKeyItemNotice = true;
		try
		{
			_ = 1;
			while (true)
			{
				try
				{
					UIKeyItemObtainedNotice uIKeyItemObtainedNotice = ((await ManagerCenter.UI.ShowWindowAsync<UIKeyItemObtainedNotice>(UD_UIKeyItemObtainedNotice.Create(itemCid, itemNum))) ? ManagerCenter.UI.GetInteractTaskUI<UIKeyItemObtainedNotice>() : null);
					if (uIKeyItemObtainedNotice != null)
					{
						await uIKeyItemObtainedNotice.AwaitOperation();
					}
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
				}
				if (s_keyItemNoticeWaitQueue.Count == 0)
				{
					break;
				}
				(itemCid, itemNum) = s_keyItemNoticeWaitQueue.Dequeue();
			}
		}
		finally
		{
			s_isShowingKeyItemNotice = false;
		}
	}

	public static void ShowUIItemGet(List<ItemShowPOD> list)
	{
		if (list != null && list.Count != 0)
		{
			Singleton<PopUpUIModule>.Instance.PopUpUIItemGet(UD_ItemGet.Create(list));
		}
	}

	public static UniTask ShowUIItemGetAsync(List<ItemShowPOD> list)
	{
		if (list == null || list.Count == 0)
		{
			return UniTask.CompletedTask;
		}
		return Singleton<PopUpUIModule>.Instance.PopUpUIItemGetAsync(UD_ItemGet.Create(list));
	}

	public static string GetRollingNotice()
	{
		string result = string.Empty;
		if (_rollingNoticeQueue.Count > 0)
		{
			result = _rollingNoticeQueue.Dequeue();
		}
		return result;
	}
}
