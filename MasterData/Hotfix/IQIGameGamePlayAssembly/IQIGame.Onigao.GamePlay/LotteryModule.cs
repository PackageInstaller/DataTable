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
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class LotteryModule : Singleton<LotteryModule>, CNetLottery, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDraw_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<LotteryCardPOD>> _003C_003Et__builder;

		public int lotteryCid;

		public int count;

		private CfgLottery _003CcfgLottery_003E5__2;

		private int _003CcostItemCid_003E5__3;

		private int _003CcostItemNum_003E5__4;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private UniTask<IQIGame.Onigao.Game.UIInteractResult<int>>.Awaiter _003C_003Eu__3;

		private UniTask<List<LotteryCardPOD>>.Awaiter _003C_003Eu__4;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			List<LotteryCardPOD> result;
			try
			{
				int num2;
				UniTask<NoticeResultType>.Awaiter awaiter4;
				UniTask<bool>.Awaiter awaiter3;
				UniTask<IQIGame.Onigao.Game.UIInteractResult<int>>.Awaiter awaiter2;
				UniTask<List<LotteryCardPOD>>.Awaiter awaiter;
				switch (num)
				{
				default:
					_003CcfgLottery_003E5__2 = TableCenter.lottery.Get(lotteryCid);
					_003CcostItemCid_003E5__3 = _003CcfgLottery_003E5__2.Cost.get_Item(0);
					_003CcostItemNum_003E5__4 = _003CcfgLottery_003E5__2.Cost.get_Item(1) * count;
					num2 = Singleton<ItemModule>.Instance.GetNum(_003CcostItemCid_003E5__3);
					if (num2 >= _003CcostItemNum_003E5__4)
					{
						CfgItem cfgItem = TableCenter.item.Get(_003CcostItemCid_003E5__3);
						awaiter4 = NoticeModule.ShowCostConfirm(8, _003CcostItemCid_003E5__3, _003CcostItemNum_003E5__4, cfgItem.Name).GetAwaiter();
						if (!awaiter4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						goto IL_0104;
					}
					goto IL_0127;
				case 0:
					awaiter4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0104;
				case 1:
					awaiter3 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b1;
				case 2:
					awaiter2 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0226;
				case 3:
					{
						awaiter = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0127:
					if (num2 < _003CcostItemNum_003E5__4)
					{
						awaiter3 = ManagerCenter.UI.ShowWindowAsync<UIBuyPanel>(UD_BuyPanel.Create(APIUILottery.lotteryMallMap.get_Item(lotteryCid), showItemGet: false, _003CcostItemNum_003E5__4 - num2)).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_01b1;
					}
					awaiter = Singleton<LotteryModule>.Instance.SendLottery(_003CcfgLottery_003E5__2.Id, count).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__4 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
					IL_022e:
					result = null;
					goto end_IL_0007;
					IL_0104:
					if (awaiter4.GetResult() == NoticeResultType.Confirm)
					{
						num2 = Singleton<ItemModule>.Instance.GetNum(_003CcostItemCid_003E5__3);
						goto IL_0127;
					}
					result = null;
					goto end_IL_0007;
					IL_0226:
					awaiter2.GetResult();
					goto IL_022e;
					IL_01b1:
					if (awaiter3.GetResult())
					{
						UIBuyPanel interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UIBuyPanel>();
						if (interactTaskUI != null)
						{
							awaiter2 = interactTaskUI.AwaitOperation().GetAwaiter();
							if (!awaiter2.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__3 = awaiter2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
								return;
							}
							goto IL_0226;
						}
					}
					goto IL_022e;
				}
				result = awaiter.GetResult();
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcfgLottery_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcfgLottery_003E5__2 = null;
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
	private struct _003CSendLottery_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<LotteryCardPOD>> _003C_003Et__builder;

		public int cid;

		public int count;

		public LotteryModule _003C_003E4__this;

		private UniTask<CNetLottery.LotteryResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LotteryModule lotteryModule = _003C_003E4__this;
			List<LotteryCardPOD> result2;
			try
			{
				UniTask<CNetLottery.LotteryResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_lottery(cid, count).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetLottery.LotteryResultData result = awaiter.GetResult();
				if (!result.IsSuccess)
				{
					result2 = null;
				}
				else
				{
					lotteryModule.UpdateLottery(result.lotteryPOD, result.lotteryInsureCount);
					result2 = result.cards;
				}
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

	public static CNetLottery NetCore => Singleton<LotteryModule>.Instance;

	public bool isPlayingDrawProcess { get; set; }

	private LotteryModule()
	{
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		PlayerData playerData = GameDataCenter.PlayerData;
		if (playerData.lotterys == null)
		{
			playerData.lotterys = new List<LotteryData>();
		}
		GameDataCenter.PlayerData.lotterys.Clear();
		foreach (LotteryPOD lottery in playerPOD.lotterys)
		{
			LotteryData lotteryData = new LotteryData();
			lotteryData.Update(lottery);
			GameDataCenter.PlayerData.lotterys.Add(lotteryData);
		}
		GameDataCenter.PlayerData.lotteryInsureCount = playerPOD.lotteryInsureCount;
	}

	public void GetAvailablePoolCfgList(List<CfgLottery> result)
	{
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		result.Clear();
		DateTime serverTime = Singleton<GameServerModule>.Instance.ServerTime;
		foreach (CfgLottery data in TableCenter.lottery.DataList)
		{
			DateTime dateTime = ParseBeginTime(data.BeginTime);
			DateTime dateTime2 = ParseEndTime(data.EndTime);
			if (serverTime >= dateTime && serverTime < dateTime2)
			{
				result.Add(data);
			}
		}
	}

	private DateTime ParseBeginTime(string dateStr)
	{
		if (string.IsNullOrEmpty(dateStr))
		{
			return DateTime.UnixEpoch;
		}
		if (Singleton<GameServerModule>.Instance.TryParseServerDateStr(dateStr, out var outTime))
		{
			return outTime;
		}
		LogGame.LogError("cfgLottery.BeginTime format error.");
		return DateTime.MinValue;
	}

	private DateTime ParseEndTime(string dateStr)
	{
		if (string.IsNullOrEmpty(dateStr))
		{
			return DateTime.MaxValue;
		}
		if (Singleton<GameServerModule>.Instance.TryParseServerDateStr(dateStr, out var outTime))
		{
			return outTime;
		}
		LogGame.LogError("cfgLottery.EndTime format error.");
		return DateTime.MinValue;
	}

	public void ClearModule()
	{
		GameDataCenter.PlayerData.lotterys?.Clear();
		isPlayingDrawProcess = false;
	}

	[AsyncStateMachine(typeof(_003CDraw_003Ed__13))]
	public UniTask<List<LotteryCardPOD>> Draw(int lotteryCid, int count)
	{
		_003CDraw_003Ed__13 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<LotteryCardPOD>>.Create();
		stateMachine.lotteryCid = lotteryCid;
		stateMachine.count = count;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendLottery_003Ed__14))]
	public UniTask<List<LotteryCardPOD>> SendLottery(int cid, int count)
	{
		_003CSendLottery_003Ed__14 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<List<LotteryCardPOD>>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cid = cid;
		stateMachine.count = count;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	void CNetLottery.SC_notifyLotteryUpdate(ISession session, LotteryPOD lottery)
	{
		UpdateLottery(lottery, null);
	}

	private void UpdateLottery(LotteryPOD lotteryPOD, Dictionary<int, int> lotteryInsureCount)
	{
		LotteryData lotteryData = null;
		foreach (LotteryData lottery in GameDataCenter.PlayerData.lotterys)
		{
			if (lottery.lotteryCid == lotteryPOD.lotteryCid)
			{
				lotteryData = lottery;
				break;
			}
		}
		if (lotteryData == null)
		{
			lotteryData = new LotteryData();
			GameDataCenter.PlayerData.lotterys.Add(lotteryData);
		}
		if (lotteryInsureCount != null)
		{
			GameDataCenter.PlayerData.lotteryInsureCount = lotteryInsureCount;
		}
		lotteryData.Update(lotteryPOD);
		MsgDispatcher.Broadcast(MsgEventType.LotteryDataChanged, lotteryPOD.lotteryCid);
	}
}
