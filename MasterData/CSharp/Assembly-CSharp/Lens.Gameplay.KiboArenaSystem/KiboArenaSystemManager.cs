using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.WorldElapse;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI.Utility;
using Lens.Framework.Utility;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.KiboArenaSystem;

public class KiboArenaSystemManager : BasePlay<EKiboArenaSystemEvent>
{
	public enum ECardEffectType
	{
		AddBlood,
		SubBlood,
		AddEnergy,
		SubEnergy,
		Recover
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartAutoSummon_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ulong summonGuid;

		public KiboArenaSystemManager _003C_003E4__this;

		public CancellationToken canceltoken;

		private float _003Celapsed_003E5__2;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KiboArenaSystemManager kiboArenaSystemManager = _003C_003E4__this;
			bool result;
			try
			{
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				ulong summonGuid = this.summonGuid;
				int num2 = kiboArenaSystemManager.cardList.FindIndex((KiboDuelFormationPetInfo i) => i.guid == summonGuid);
				if (num2 == -1)
				{
					result = false;
				}
				else
				{
					if (kiboArenaSystemManager.KiboSummonTryStart(num2))
					{
						_003Celapsed_003E5__2 = 0f;
						goto IL_00f5;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00dc:
				awaiter.GetResult();
				_003Celapsed_003E5__2 += TimeManager.globalDeltaTime;
				goto IL_00f5;
				IL_00f5:
				if (_003Celapsed_003E5__2 < 1f)
				{
					if (!canceltoken.IsCancellationRequested)
					{
						awaiter = UniTask.Yield().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00dc;
					}
					result = false;
				}
				else if (canceltoken.IsCancellationRequested)
				{
					result = false;
				}
				else if (!kiboArenaSystemManager.KiBoSummonTryConfirm())
				{
					result = false;
				}
				else if (kiboArenaSystemManager.uiStateMachine._currentState is KiboArenaUIState_SwapSummon kiboArenaUIState_SwapSummon && kiboArenaSystemManager.autoSwapGuid == 0L)
				{
					kiboArenaUIState_SwapSummon.CancelSummon();
					result = false;
				}
				else
				{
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartAutoSwap_003Ed__102 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public KiboArenaSystemManager _003C_003E4__this;

		public ulong summonGuid;

		public CancellationToken canceltoken;

		public ulong targetGuid;

		private float _003Celapsed_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KiboArenaSystemManager kiboArenaSystemManager = _003C_003E4__this;
			bool result;
			try
			{
				Cysharp.Threading.Tasks.YieldAwaitable.Awaiter awaiter;
				UniTask<bool>.Awaiter awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_010d;
					}
					awaiter2 = kiboArenaSystemManager.StartAutoSummon(summonGuid, canceltoken).GetAwaiter();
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
				if (awaiter2.GetResult())
				{
					_003Celapsed_003E5__2 = 0f;
					goto IL_0126;
				}
				result = false;
				goto end_IL_000e;
				IL_0126:
				float endTime;
				if (_003Celapsed_003E5__2 < 1f)
				{
					if (!canceltoken.IsCancellationRequested)
					{
						awaiter = UniTask.Yield().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_010d;
					}
					result = false;
				}
				else if (canceltoken.IsCancellationRequested)
				{
					result = false;
				}
				else if (!(kiboArenaSystemManager.uiStateMachine._currentState is KiboArenaUIState_SwapSummon kiboArenaUIState_SwapSummon))
				{
					result = true;
				}
				else if (!AzurWorld.KiboArenaSystemMgr.CheckCanSwap(targetGuid, out endTime))
				{
					if (kiboArenaSystemManager.uiStateMachine._currentState is KiboArenaUIState_SwapSummon)
					{
						kiboArenaUIState_SwapSummon.CancelSummon();
					}
					result = false;
				}
				else if (!kiboArenaSystemManager.SwapSummonTryConfirm(targetGuid))
				{
					if (kiboArenaSystemManager.uiStateMachine._currentState is KiboArenaUIState_SwapSummon)
					{
						kiboArenaUIState_SwapSummon.CancelSummon();
					}
					result = false;
				}
				else
				{
					result = true;
				}
				goto end_IL_000e;
				IL_010d:
				awaiter.GetResult();
				_003Celapsed_003E5__2 += TimeManager.globalDeltaTime;
				goto IL_0126;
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

	public const float summonCd = 1f;

	public const float quickSummonTime = 0.18f;

	private StateMachine<EKiboArenaSystemUIState> uiStateMachine = new StateMachine<EKiboArenaSystemUIState>();

	private bool isInDuel;

	public List<KiboDuelFormationPetInfo> cardList = new List<KiboDuelFormationPetInfo>();

	public Dictionary<ulong, ArenaKiboInfo> allFormationKiboInfo = new Dictionary<ulong, ArenaKiboInfo>();

	public bool isInSummonCd;

	public Dictionary<ulong, ArenaBanState> banStateDict = new Dictionary<ulong, ArenaBanState>();

	public int quickSummonTimerId;

	public int quickSummonIndex = -1;

	private ulong recommendCardGuid;

	public bool playingCardAnimation;

	public int lastBuffTime;

	public ulong simulatorFirstGuid;

	private AzurPlayCommonDegradeItem m_degradeItem;

	private ulong autoSummonGuid;

	private ulong autoSwapGuid;

	private Vector3 autoSummonPos;

	private float autoSummonRot;

	private CancellationTokenSource autoSummonCts;

	private const float summonWaitTime = 1f;

	private const float swapWaitTime = 1f;

	private const float EFFECT_TRACK_DURATION = 1.5f;

	private readonly Dictionary<ulong, Dictionary<ECardEffectType, (bool isSustained, int timerId)>> m_effectStates = new Dictionary<ulong, Dictionary<ECardEffectType, (bool, int)>>();

	private readonly Dictionary<ulong, float> m_effectRecordMaxHp = new Dictionary<ulong, float>();

	private readonly Dictionary<ulong, Action<EAliveSpHpChangeType, int>> m_effectHandlers = new Dictionary<ulong, Action<EAliveSpHpChangeType, int>>();

	private readonly HashSet<ulong> m_effectPendingGuids = new HashSet<ulong>();

	private readonly HashSet<(ulong guid, ECardEffectType effectType)> m_effectDirtySet = new HashSet<(ulong, ECardEffectType)>();

	private bool m_isRankRewardSeasonActive;

	private EKiboArenaMode m_curKiboArenaMode = EKiboArenaMode.pve;

	private bool m_isRankMode;

	private bool m_isRankModeInited;

	private const string IS_RANK_MODE_PREFS_KEY_FORMAT = "KiboDuelArena_IsRankMode_{0}";

	private bool m_KiboArenaInvite = true;

	private bool m_loadingLevelDataMark;

	public const int KIBO_ARENA_BRANCH_TASK_ID = 206047;

	public bool isInArena
	{
		get
		{
			ProxyManager proxyCenter = AzurWorld.proxyCenter;
			if (proxyCenter == null || proxyCenter.curWorldType != EWorldType.KiboDuelArena)
			{
				return Macro.IsKiboRingSimulator;
			}
			return true;
		}
	}

	public bool isPVE => KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE;

	public EKiboArenaSystemUIState CurStateType
	{
		get
		{
			if (uiStateMachine != null)
			{
				return uiStateMachine.CurrentStateType;
			}
			return EKiboArenaSystemUIState.None;
		}
	}

	public bool isInAutoBattle { get; private set; }

	public bool mainUIShowDispatched { get; private set; }

	internal override void Init()
	{
		base.Init();
	}

	internal override void Dispose()
	{
		base.Dispose();
	}

	private void RegisterBanListener()
	{
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiBoDisableEnterBattle, OnEventBanStateChange);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiBoDisableBackCard, OnEventBanStateChange);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiBoDisableEnterBattle, OnEventBanStateChange);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiBoDisableBackCard, OnEventBanStateChange);
	}

	private void UnRegisterBanListener()
	{
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiBoDisableEnterBattle, OnEventBanStateChange);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiBoDisableBackCard, OnEventBanStateChange);
	}

	public void EnterKiboArena()
	{
		if (!isInDuel)
		{
			lastBuffTime = 0;
			isInDuel = true;
			mainUIShowDispatched = false;
			RegisterUIState();
			if (Macro.IsKiboRingSimulator)
			{
				InitCardList();
			}
			AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiBoBackToCard, OnBackToCards);
			EventAdapter<EKiboDuelAutoEvent>.GetInstance().RegisterEvent(EKiboDuelAutoEvent.Summon, OnAutoBattleSummonEvent);
			RegisterBanListener();
			InitBanState();
			RegisterRecommendListeners();
			NotifyBuffTime(0uL);
			ClearEffectTracking();
			InitEffectTracking();
		}
	}

	public void ExitKiboArena()
	{
		lastBuffTime = 0;
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiBoBackToCard, OnBackToCards);
		EventAdapter<EKiboDuelAutoEvent>.GetInstance().UnregisterEvent(EKiboDuelAutoEvent.Summon, OnAutoBattleSummonEvent);
		isInDuel = false;
		uiStateMachine?.Dispose();
		cardList?.Clear();
		banStateDict.Clear();
		isInAutoBattle = false;
		autoSummonGuid = 0uL;
		autoSwapGuid = 0uL;
		EnableAutoBattle(b: false);
		StopAutoSummon();
		StoreManager.GetStore<KiboArenaStore>().ClearData();
		UnRegisterBanListener();
		UnRegisterRecommendListeners();
		recommendCardGuid = 0uL;
		ClearQuickSummonTimer();
		ClearEffectTracking();
		playingCardAnimation = false;
		mainUIShowDispatched = false;
	}

	public void OnAcceptKiboDuelPvpReStart(int playerId, string playerName)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("playerId", playerId);
		luaTable.Set("title", TDWordsTable.GetValue("ui_kiboDuel_89"));
		luaTable.Set("content", string.Format(TDWordsTable.GetValue("ui_kiboDuel_79"), playerName));
		luaTable.Set("showMode", 1);
		UIManager.Open<PageKiboDuelReStartWaiting>(ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
	}

	private void RegisterUIState()
	{
		uiStateMachine.AddState(new KiboArenaUIState_InitPick());
		uiStateMachine.AddState(new KiboArenaUIState_Normal());
		uiStateMachine.AddState(new KiboArenaUIState_Summon());
		uiStateMachine.AddState(new KiboArenaUIState_SwapSummon());
		uiStateMachine.AddState(new KiboArenaUIState_Finish());
	}

	public void InitState()
	{
		if (Macro.IsKiboRingSimulator)
		{
			ChangeState(EKiboArenaSystemUIState.InitPick);
		}
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusFirst)
		{
			ChangeState(EKiboArenaSystemUIState.InitPick);
		}
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusRegular)
		{
			AzurWorld.KiboArenaSystemMgr.DispatchMainUIShow();
		}
	}

	public void DispatchMainUIShow()
	{
		mainUIShowDispatched = true;
		AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.FinishInitPick);
		DispatchEvent(EKiboArenaSystemEvent.MainUIShow);
	}

	public EKiboArenaSystemUIState GetCurrentState()
	{
		if (uiStateMachine._currentState != null)
		{
			return uiStateMachine._currentState.StateType;
		}
		return EKiboArenaSystemUIState.None;
	}

	public bool ChangeState(EKiboArenaSystemUIState state, VarList args = null)
	{
		return uiStateMachine.ChangeState(state, args);
	}

	public void ChangeToInitPickState()
	{
		if (CurStateType != EKiboArenaSystemUIState.InitPick)
		{
			ChangeState(EKiboArenaSystemUIState.InitPick);
		}
	}

	public void ChangeToNormalState()
	{
		if (CurStateType != EKiboArenaSystemUIState.Normal)
		{
			ChangeState(EKiboArenaSystemUIState.Normal);
		}
	}

	public void ChangeToFinishState()
	{
		if (CurStateType != EKiboArenaSystemUIState.Finish)
		{
			if (CurStateType == EKiboArenaSystemUIState.SwapSummon)
			{
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.CancelSwapSummon);
			}
			KiboSummonCancel();
			ClearRecommendCard();
			ChangeState(EKiboArenaSystemUIState.Finish);
		}
	}

	public void InitCardList()
	{
		if (Macro.IsKiboRingSimulator)
		{
			cardList = AzurWorld.KiboDuelSystemMgr.GetKiboDuelFormationInfo();
			AzurWorld.KiboDuelSystemMgr.InitKiboDuelPetName(cardList);
			allFormationKiboInfo.Clear();
			{
				foreach (KiboDuelFormationPetInfo card in cardList)
				{
					allFormationKiboInfo.Add(card.guid, new ArenaKiboInfo
					{
						guid = card.guid,
						formationInfo = card,
						isInHand = true
					});
				}
				return;
			}
		}
		allFormationKiboInfo.Clear();
		List<ulong> allFormationPetGuid = StoreManager.GetStore<KiboArenaStore>().AllFormationPetGuid;
		int num = 0;
		foreach (ulong item in allFormationPetGuid)
		{
			Lens.Gameplay.UI.PetData arenaPet = StoreManager.GetStore<KiBoDuelStore>().GetArenaPet(item);
			if (arenaPet == null)
			{
				MJLog.LogError("[奇波对战系统] 获取奇波数据失败,petDuelStore里没有正确同步 guid:{0}", item);
				continue;
			}
			ArenaKiboInfo value = new ArenaKiboInfo
			{
				index = num,
				guid = item,
				isInHand = true,
				formationInfo = new KiboDuelFormationPetInfo
				{
					guid = item,
					id = (ulong)arenaPet.configId,
					petConfigId = arenaPet.configId,
					is_trial = false
				}
			};
			allFormationKiboInfo.Add(item, value);
			num++;
		}
		List<KiboDuelFormationPetInfo> list = new List<KiboDuelFormationPetInfo>();
		foreach (KeyValuePair<ulong, ArenaKiboInfo> item2 in allFormationKiboInfo)
		{
			list.Add(item2.Value.formationInfo);
		}
		AzurWorld.KiboDuelSystemMgr.InitKiboDuelPetName(list);
		RefreshCardList();
	}

	public void RefreshCardList()
	{
		cardList.Clear();
		List<ulong> arenaPetguids = StoreManager.GetStore<KiboArenaStore>().ArenaPetguids;
		List<ulong> list = ListPool2<ulong>.Get();
		foreach (ulong item in arenaPetguids)
		{
			list.Add(item);
		}
		foreach (ulong item2 in list)
		{
			if (allFormationKiboInfo.TryGetValue(item2, out var value))
			{
				cardList.Add(value.formationInfo);
			}
		}
		ListPool2<ulong>.Release(list);
		Dispatch(EKiboArenaSystemEvent.RefreshHandCards);
	}

	public List<KiboDuelFormationPetInfo> GetCardList()
	{
		return cardList;
	}

	public bool KiboSummonTryStart(int index, bool isDrag = false, bool isQuickSummon = false)
	{
		bool flag = uiStateMachine._currentState is KiboArenaUIState_Normal;
		flag |= uiStateMachine._currentState is KiboArenaUIState_Summon kiboArenaUIState_Summon && !kiboArenaUIState_Summon.GetIsWaitingCallback() && !kiboArenaUIState_Summon.isDrag;
		if (flag)
		{
			if (!KiboDuelAPI.CanSummon())
			{
				WorldAdapter.ShowFlyMsg("notice_kibo_duel_in_battle_15", isWordsKey: true, null, 2f);
				return false;
			}
			if (AzurWorld.KiboArenaSystemMgr.playingCardAnimation)
			{
				return false;
			}
			if (Macro.IsKiboRingSimulator)
			{
				if (EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.aliveProperty.cost < 1f)
				{
					WorldAdapter.ShowFlyMsg("No Cost");
					return false;
				}
			}
			else
			{
				if (GetCurCost() < 1)
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_kibo_duel_in_battle_04"));
					if (index >= 0 && index < cardList.Count)
					{
						ulong guid = cardList.get_Item(index).guid;
						Dispatch(EKiboArenaSystemEvent.SummonCheckFail, VarList.Get() < guid);
					}
					return false;
				}
				if (isDrag && IsInCd())
				{
					WorldAdapter.ShowFlyMsg("notice_kibo_duel_in_battle_16", isWordsKey: true, null, 2f);
					return false;
				}
			}
			Dispatch(EKiboArenaSystemEvent.SummonTryStart, VarList.Get() < index < isDrag < isQuickSummon);
		}
		return flag;
	}

	public void OnKiboCardClick(int index)
	{
		if (AzurWorld.KiboArenaSystemMgr.playingCardAnimation)
		{
			return;
		}
		if (quickSummonIndex != index)
		{
			TimerMgr.instance.Stop(quickSummonTimerId);
		}
		if (AzurWorld.KiboArenaSystemMgr.CurStateType == EKiboArenaSystemUIState.Summon)
		{
			ClearQuickSummonTimer();
			KiboSummonTryStart(index);
		}
		else if (quickSummonTimerId != 0 && quickSummonIndex == index)
		{
			ClearQuickSummonTimer();
			if (KiboSummonTryStart(index, isDrag: false, isQuickSummon: true))
			{
				KiBoSummonTryConfirm();
			}
		}
		else
		{
			quickSummonIndex = index;
			quickSummonTimerId = TimerMgr.instance.Once((float f) =>
			{
				ClearQuickSummonTimer();
				KiboSummonTryStart(index);
			}, 0.18f);
		}
	}

	private void ClearQuickSummonTimer()
	{
		TimerMgr.instance.Stop(quickSummonTimerId);
		quickSummonTimerId = 0;
		quickSummonIndex = -1;
	}

	public void KiboSummonStart(ulong guid, bool isDrag = false, int fingerId = 0, bool isQuickSummon = false)
	{
		if (uiStateMachine._currentState is KiboArenaUIState_Summon kiboArenaUIState_Summon)
		{
			kiboArenaUIState_Summon.StartSummon(guid, isDrag, fingerId);
		}
		else
		{
			ChangeState(EKiboArenaSystemUIState.Summon, VarList.Get() < guid < isDrag < fingerId < isQuickSummon);
		}
	}

	public bool KiboSummonCancel(bool force = false)
	{
		bool flag = ChangeState(EKiboArenaSystemUIState.Normal);
		if (flag)
		{
			if (!force)
			{
				KiBoDuelLuaWrapper.KiBoSummonCancel();
			}
			Dispatch(EKiboArenaSystemEvent.SummonCancel);
		}
		return flag;
	}

	private void ClearRecommendCard()
	{
		if (recommendCardGuid != 0L)
		{
			recommendCardGuid = 0uL;
			Dispatch(EKiboArenaSystemEvent.RefreshRecommendCard);
		}
	}

	public bool KiBoSummonTryConfirm(bool isMobile = false, bool isDrag = false)
	{
		if (Macro.IsKiboRingSimulator && isInSummonCd)
		{
			if (isDrag)
			{
				AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
			}
			return false;
		}
		if (IsInCd())
		{
			if (isDrag)
			{
				AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
			}
			return false;
		}
		bool flag = false;
		if (uiStateMachine._currentState is KiboArenaUIState_Summon kiboArenaUIState_Summon)
		{
			flag = kiboArenaUIState_Summon.TryConfirm(isDrag);
			if (!flag & isDrag)
			{
				AzurWorld.KiboArenaSystemMgr.KiboSummonCancel();
			}
		}
		return flag;
	}

	public void FinishInitPick()
	{
		if (!Macro.IsKiboRingSimulator || (BattleManager.kiBoFieldEntity != null && BattleManager.kiBoFieldEntity.IsValid()))
		{
			ChangeState(EKiboArenaSystemUIState.Normal);
		}
	}

	public void SelectInitPet(ulong guid)
	{
		simulatorFirstGuid = guid;
	}

	public void StartSwapSummon(Dictionary<ulong, int> guid2EntityIDDict)
	{
		if (uiStateMachine._currentState is KiboArenaUIState_Summon kiboArenaUIState_Summon)
		{
			kiboArenaUIState_Summon.isWaitingCallback = false;
			ulong summonGuid = kiboArenaUIState_Summon.summonGuid;
			ChangeState(EKiboArenaSystemUIState.SwapSummon, VarList.Get() < guid2EntityIDDict < summonGuid);
		}
	}

	public void SwapSummonTryCancel()
	{
		if (uiStateMachine._currentState is KiboArenaUIState_SwapSummon kiboArenaUIState_SwapSummon)
		{
			kiboArenaUIState_SwapSummon.CancelSummon();
		}
	}

	public bool SwapSummonTryConfirm(ulong guid)
	{
		bool result = false;
		if (uiStateMachine._currentState is KiboArenaUIState_SwapSummon kiboArenaUIState_SwapSummon)
		{
			result = kiboArenaUIState_SwapSummon.ConfirmSwapSummon(guid);
		}
		return result;
	}

	private void OnBackToCards(EKiboDuelArenaEvent e, VarList v)
	{
		if ((ECampType)v.GetObject(0) == KiboDuelDefine.SelfCamp)
		{
			ulong key = v.GetUlong(1);
			if (Macro.IsKiboRingSimulator && allFormationKiboInfo.TryGetValue(key, out var value))
			{
				cardList.Add(value.formationInfo);
				AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.RefreshHandCards);
			}
		}
	}

	public void SetInSummonCd()
	{
		isInSummonCd = true;
		TimerMgr.instance.Once((float f) =>
		{
			isInSummonCd = false;
		}, 1f);
	}

	public int GetMaxCost()
	{
		TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId()).GetCost().TryGetValue(305, out var value);
		return (int)value;
	}

	public int GetCurCost()
	{
		if (Macro.IsKiboRingSimulator)
		{
			return (int)EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.aliveProperty.cost;
		}
		return (int)StoreManager.GetStore<KiboArenaStore>().currentCost;
	}

	public bool IsInCd()
	{
		ulong cdEndTime = StoreManager.GetStore<KiboArenaStore>().cdEndTime;
		return Math.Floor(TimeUtility.NowServer * 1000.0) <= (double)cdEndTime;
	}

	protected void InitBanState()
	{
		banStateDict.Clear();
		foreach (KeyValuePair<ulong, ArenaKiboInfo> item in allFormationKiboInfo)
		{
			ulong key = item.Key;
			EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(key);
			if (kiBoBySourcePetUid == null || !kiBoBySourcePetUid.IsValid())
			{
				continue;
			}
			foreach (BaseElement existElement in kiBoBySourcePetUid.GetData<AliveData>().elementProperty.existElements)
			{
				if (existElement is ArenaControlElement arenaControlElement)
				{
					if (arenaControlElement.m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.NoRecall))
					{
						float endTime = arenaControlElement.endTime;
						SetBanState(key, EKiboDuelArenaEvent.KiBoDisableBackCard, state: true, endTime);
					}
					else if (arenaControlElement.m_ArenaControlConfig.ArenaControlType.HasFlag(TArenaControlElementParams.EArenaControlType.NoSummon))
					{
						float endTime2 = arenaControlElement.endTime;
						SetBanState(key, EKiboDuelArenaEvent.KiBoDisableEnterBattle, state: true, endTime2);
					}
				}
			}
		}
		Dispatch(EKiboArenaSystemEvent.RefreshDiableSwapState);
		Dispatch(EKiboArenaSystemEvent.RefreshDiableSummonState);
	}

	private void OnEventBanStateChange(EKiboDuelArenaEvent e, VarList v)
	{
		ulong num = v.GetUlong(0);
		bool state = v.GetBool(1);
		v.GetBool(2);
		float endTime = v.GetFloat(3);
		SetBanState(num, e, state, endTime);
		switch (e)
		{
		case EKiboDuelArenaEvent.KiBoDisableEnterBattle:
			Dispatch(EKiboArenaSystemEvent.RefreshDiableSummonState, VarList.Get() < num);
			break;
		case EKiboDuelArenaEvent.KiBoDisableBackCard:
			Dispatch(EKiboArenaSystemEvent.RefreshDiableSwapState, VarList.Get() < num);
			break;
		}
	}

	private void SetBanState(ulong guid, EKiboDuelArenaEvent e, bool state, float endTime)
	{
		if (!banStateDict.TryGetValue(guid, out var value))
		{
			value = new ArenaBanState();
			banStateDict.set_Item(guid, value);
		}
		switch (e)
		{
		case EKiboDuelArenaEvent.KiBoDisableEnterBattle:
			value.canSummon = state;
			if (state)
			{
				value.disableSummonTime = 0f;
			}
			else
			{
				value.disableSummonTime = Math.Max(value.disableSummonTime, endTime);
			}
			break;
		case EKiboDuelArenaEvent.KiBoDisableBackCard:
			value.canSwap = state;
			if (state)
			{
				value.disableSwapTime = 0f;
			}
			else
			{
				value.disableSwapTime = Math.Max(value.disableSwapTime, endTime);
			}
			break;
		}
	}

	public bool CheckCanSummon(ulong guid, out float endTime)
	{
		if (!banStateDict.TryGetValue(guid, out var value))
		{
			endTime = 0f;
			return true;
		}
		endTime = value.disableSummonTime;
		return value.canSummon;
	}

	public bool CheckCanSwap(ulong guid, out float endTime)
	{
		if (!banStateDict.TryGetValue(guid, out var value))
		{
			endTime = 0f;
			return true;
		}
		endTime = value.disableSwapTime;
		return value.canSwap;
	}

	public bool CheckCanAutoBattle()
	{
		if (Macro.IsKiboRingSimulator)
		{
			return true;
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			TDKiboDuel tdKiboDuel = AzurWorld.KiboDuelArenaMgr.GetMapData().m_TdKiboDuel;
			List<int> autoCondition = tdKiboDuel.autoCondition;
			if (autoCondition == null || autoCondition.Count == 0)
			{
				return true;
			}
			if (!AzurWorld.ConditionMgr.CheckCond(autoCondition))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public bool CheckIsAllowAutoBattle()
	{
		if (Macro.IsKiboRingSimulator)
		{
			return true;
		}
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE)
		{
			TDKiboDuel tdKiboDuel = AzurWorld.KiboDuelArenaMgr.GetMapData().m_TdKiboDuel;
			if (!tdKiboDuel.isAuto)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void EnableAutoBattle(bool b)
	{
		if (!Macro.IsKiboRingSimulator)
		{
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboDuel_PVP)
			{
				return;
			}
			if (b)
			{
				if (!CheckIsAllowAutoBattle())
				{
					WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_67"));
					return;
				}
				if (!CheckCanAutoBattle())
				{
					TDKiboDuel tdKiboDuel = AzurWorld.KiboDuelArenaMgr.GetMapData().m_TdKiboDuel;
					List<int> autoCondition = tdKiboDuel.autoCondition;
					if (autoCondition != null && autoCondition.Count > 1)
					{
						TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(autoCondition.get_Item(0));
						TDKiboDuelAreaType data2 = TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetData(autoCondition.get_Item(1));
						WorldAdapter.ShowFlyMsg(string.Format(data.descShow.value, data2.name.value, autoCondition.get_Item(2)));
					}
					return;
				}
			}
		}
		if ((CurStateType != EKiboArenaSystemUIState.Summon && CurStateType != EKiboArenaSystemUIState.SwapSummon) || KiboSummonCancel())
		{
			isInAutoBattle = b;
			if (!isInAutoBattle)
			{
				StopAutoSummon();
			}
			Page page = UIManager.GetPage("pagePetDuel");
			if (page != null)
			{
				page.overrideInputMap = (isInAutoBattle ? EInputMapType.KiBoDuelAutoBattle : EInputMapType.KiBoDuelMap);
			}
			if (isInAutoBattle)
			{
				InputManager.SetInputmap(EInputMapType.KiBoDuelAutoBattle, enableUI: true);
			}
			else
			{
				InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
			}
			if (!Macro.IsKiboRingSimulator)
			{
				NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelArenaAutoFightSync, new CSKiboDuelArenaAutoFightSync
				{
					status = (isInAutoBattle ? CSKiboDuelArenaAutoFightSync.Status.Start : CSKiboDuelArenaAutoFightSync.Status.Stop)
				});
			}
			KiboVersusAIUtility.IsPausePlayerAi(!isInAutoBattle);
		}
	}

	public void OnPause()
	{
		Dispatch(EKiboArenaSystemEvent.OnPause);
	}

	public void OnResume()
	{
		Dispatch(EKiboArenaSystemEvent.OnResume);
	}

	public KiboDuelFormationPetInfo CheckCardRestraintScore(List<KiboDuelFormationPetInfo> handCards)
	{
		if (handCards == null || handCards.Count == 0)
		{
			return null;
		}
		List<int> enemyListEnitityId = AzurWorld.KiboDuelArenaMgr.GetEnemyListEnitityId();
		if (enemyListEnitityId == null || enemyListEnitityId.Count == 0)
		{
			return null;
		}
		List<int> list = ListPool2<int>.Get();
		foreach (int item in enemyListEnitityId)
		{
			KiBoEntity kiBoEntity = EntityManager.GetEntity(item)?.GetEntity<KiBoEntity>();
			if (kiBoEntity != null)
			{
				list.Add(kiBoEntity.data.elementProperty.entityElementType);
			}
		}
		if (list.Count == 0)
		{
			ListPool2<int>.Release(list);
			return null;
		}
		KiboDuelFormationPetInfo result = null;
		int num = 0;
		int num2 = -1;
		foreach (KiboDuelFormationPetInfo handCard in handCards)
		{
			if (!CheckCanSummon(handCard.guid, out var _))
			{
				continue;
			}
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(handCard.petConfigId);
			if (data == null || data.element == null || data.element.Count == 0)
			{
				continue;
			}
			int elementType = data.element.get_Item(0);
			int num3 = 0;
			foreach (int item2 in list)
			{
				KiBoVersusUtility.EElementSingleRestraintType kiBoRestraintType = KiBoVersusUtility.GetKiBoRestraintType(item2, elementType);
				if (kiBoRestraintType == KiBoVersusUtility.EElementSingleRestraintType.RestraintAll || kiBoRestraintType == KiBoVersusUtility.EElementSingleRestraintType.RestraintSingle)
				{
					num3++;
				}
			}
			if (num3 != 0)
			{
				int num4 = StoreManager.GetStore<KiBoDuelStore>().GetArenaPet(handCard.guid)?.lv ?? 0;
				if (num3 > num)
				{
					num = num3;
					num2 = num4;
					result = handCard;
				}
				else if (num3 == num && num4 > num2)
				{
					num2 = num4;
					result = handCard;
				}
			}
		}
		ListPool2<int>.Release(list);
		return result;
	}

	public ulong GetRecommendCardGuid()
	{
		return recommendCardGuid;
	}

	public void RefreshRecommendCard()
	{
		ulong num = recommendCardGuid;
		recommendCardGuid = CheckCardRestraintScore(cardList)?.guid ?? 0;
		if (recommendCardGuid != num)
		{
			Dispatch(EKiboArenaSystemEvent.RefreshRecommendCard);
		}
	}

	private void RegisterRecommendListeners()
	{
		RegisterEvent(EKiboArenaSystemEvent.RefreshHandCards, OnRecommendTrigger);
		RegisterEvent(EKiboArenaSystemEvent.RefreshDiableSummonState, OnRecommendTrigger);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaSummon, OnWorldEventRecommendTrigger);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.KiboArenaInFightChange, OnWorldEventRecommendTrigger);
		EntityManager.entityOnRemoveHandler.Add(OnEntityRemovedRecommendTrigger);
	}

	private void UnRegisterRecommendListeners()
	{
		UnregisterEvent(EKiboArenaSystemEvent.RefreshHandCards, OnRecommendTrigger);
		UnregisterEvent(EKiboArenaSystemEvent.RefreshDiableSummonState, OnRecommendTrigger);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaSummon, OnWorldEventRecommendTrigger);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.KiboArenaInFightChange, OnWorldEventRecommendTrigger);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemovedRecommendTrigger);
	}

	private void OnRecommendTrigger(EKiboArenaSystemEvent e, VarList v)
	{
		RefreshRecommendCard();
	}

	private void OnWorldEventRecommendTrigger(EWorldEvent e, VarList v)
	{
		RefreshRecommendCard();
	}

	private void OnEntityRemovedRecommendTrigger(EntityHandle e)
	{
		if (e != null)
		{
			Entity entity = e.GetEntity<Entity>();
			if (entity != null && entity.data.entityType == EEntityType.KiBo)
			{
				RefreshRecommendCard();
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		UpdateRankRewardSeasonState();
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			base.OnUpdate(deltaTime);
			uiStateMachine?.Update();
		}
	}

	public int GetPlayerRank()
	{
		return StoreManager.GetStore<KiboArenaStore>().GetPlayerRank();
	}

	public int GetEnemyRank()
	{
		return StoreManager.GetStore<KiboArenaStore>().GetEnemyRank();
	}

	public string GetEnemyName()
	{
		return StoreManager.GetStore<KiboArenaStore>().GetEnemyName();
	}

	public void NotifyBuffTime(ulong statusElapsedTime = 0uL)
	{
		if (!isInDuel)
		{
			return;
		}
		bool isInBuffTime = StoreManager.GetStore<KiboArenaStore>().isInBuffTime;
		AzurWorld.KiboDuelSystemMgr.Dispatch(EKiboDuelEvent.StartRapidState, VarList.Get() < isInBuffTime);
		if (!isInBuffTime)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || Macro.IsKiboRingSimulator)
		{
			TDKiboDuel tdKiboDuel = KiboDuelAPI.GetMapData().m_TdKiboDuel;
			dictionary = tdKiboDuel.buffTime;
		}
		else if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
		{
			TDKiboDuelPvp tdKiboDuelPvp = KiboDuelAPI.GetMapData().m_TdKiboDuelPvp;
			dictionary = tdKiboDuelPvp.buffTime;
		}
		foreach (int key in dictionary.Keys)
		{
			if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusRegular && (float)Math.Abs((int)((float)statusElapsedTime / 1000f) - key) < 5f && key != lastBuffTime)
			{
				lastBuffTime = key;
				string text = string.Format(TDWordsTable.GetValue("notice_kibo_duel_in_battle_14"), key);
				Dispatch(EKiboArenaSystemEvent.ShowTips, VarList.Get() < text);
				break;
			}
		}
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("KiboArenaSystemManager.OnUpdate", Macro.EWorldDegradeSlot.KiboArenaSystemManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	public void StartFreeSumm(ulong guid)
	{
		KiboDuelAPI.KiBoFreeSummonStart(guid, autoSummonPos, autoSummonRot);
	}

	private void OnAutoBattleSummonEvent(EKiboDuelAutoEvent e, VarList v)
	{
		OnAutoBattleSummon(e, v).Forget();
	}

	private async UniTask OnAutoBattleSummon(EKiboDuelAutoEvent e, VarList v)
	{
		if (!isInAutoBattle)
		{
			return;
		}
		Vector3 v2 = v.GetV3(0);
		float y = v.GetQuaternion(1).eulerAngles.y;
		ulong summonGuid = v.GetUlong(2);
		ulong num = v.GetUlong(3);
		autoSummonGuid = summonGuid;
		autoSwapGuid = num;
		autoSummonPos = v2;
		autoSummonRot = y;
		bool flag = autoSummonCts != null;
		autoSummonCts?.Cancel();
		autoSummonCts?.Dispose();
		autoSummonCts = null;
		if (flag)
		{
			DealAutoSummonResult(b: false);
			return;
		}
		autoSummonCts = new CancellationTokenSource();
		if (num == 0L)
		{
			if (!(await StartAutoSummon(summonGuid, autoSummonCts.Token)))
			{
				KiboSummonCancel();
				DealAutoSummonResult(b: false);
			}
			autoSummonCts = null;
		}
		else
		{
			if (!(await StartAutoSwap(summonGuid, num, v2, y, autoSummonCts.Token)))
			{
				KiboSummonCancel();
				DealAutoSummonResult(b: false);
			}
			autoSummonCts = null;
		}
	}

	public void DealAutoSummonResult(bool b)
	{
		EventAdapter<EKiboDuelAutoEvent>.GetInstance().DispatchEvent(EKiboDuelAutoEvent.SummonResult, VarList.Get() < b);
	}

	[AsyncStateMachine(typeof(_003CStartAutoSummon_003Ed__100))]
	private UniTask<bool> StartAutoSummon(ulong summonGuid, CancellationToken canceltoken)
	{
		_003CStartAutoSummon_003Ed__100 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.summonGuid = summonGuid;
		stateMachine.canceltoken = canceltoken;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void StopAutoSummon()
	{
		if (autoSummonCts != null)
		{
			autoSummonCts?.Cancel();
			autoSummonCts?.Dispose();
			autoSummonCts = null;
		}
		autoSummonPos = default;
		autoSummonRot = 0f;
		autoSummonGuid = 0uL;
		autoSwapGuid = 0uL;
	}

	[AsyncStateMachine(typeof(_003CStartAutoSwap_003Ed__102))]
	private UniTask<bool> StartAutoSwap(ulong summonGuid, ulong targetGuid, Vector3 pos, float rot, CancellationToken canceltoken)
	{
		_003CStartAutoSwap_003Ed__102 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.summonGuid = summonGuid;
		stateMachine.targetGuid = targetGuid;
		stateMachine.canceltoken = canceltoken;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void InitEffectTracking()
	{
		ClearEffectTracking();
		foreach (ulong item in StoreManager.GetStore<KiboArenaStore>().AllFormationPetGuid)
		{
			RegisterEffectListener(item);
		}
		RegisterEvent(EKiboArenaSystemEvent.RefreshHandCards, OnEffectRefreshHandCards);
		AzurWorld.WorldElapseMgr.RegisterEvent(WorldElapseEvent.ServerPause, OnEffectServerPause);
		LogicUpdateCtrl.Instance.AddAfterLogicUpdate(ProcessEffectDirtySet, "ArenaHandEffectTrack.Process");
	}

	public void ClearEffectTracking()
	{
		UnregisterEvent(EKiboArenaSystemEvent.RefreshHandCards, OnEffectRefreshHandCards);
		LogicUpdateCtrl.Instance.RemoveAfterLogicUpdate(ProcessEffectDirtySet);
		m_effectDirtySet.Clear();
		EntityManager.entityBirthHandler.Remove(OnEffectEntityBirth);
		foreach (KeyValuePair<ulong, Action<EAliveSpHpChangeType, int>> effectHandler in m_effectHandlers)
		{
			EntityManager.UnRegisterKiBoSpHpChangeEvent(effectHandler.Key, effectHandler.Value);
		}
		foreach (KeyValuePair<ulong, Dictionary<ECardEffectType, (bool, int)>> effectState in m_effectStates)
		{
			foreach (KeyValuePair<ECardEffectType, (bool, int)> item in effectState.Value)
			{
				if (item.Value.Item2 != 0)
				{
					TimerMgr.instance.Stop(item.Value.Item2);
				}
			}
		}
		AzurWorld.WorldElapseMgr.UnregisterEvent(WorldElapseEvent.ServerPause, OnEffectServerPause);
		m_effectStates.Clear();
		m_effectRecordMaxHp.Clear();
		m_effectHandlers.Clear();
		m_effectPendingGuids.Clear();
	}

	private void RegisterEffectListener(ulong guid)
	{
		if (guid != 0L && !m_effectHandlers.ContainsKey(guid))
		{
			Action<EAliveSpHpChangeType, int> action = (EAliveSpHpChangeType type, int v) =>
			{
				OnEffectHpSpChanged(guid, type, v);
			};
			m_effectHandlers.set_Item(guid, action);
			EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(guid);
			if (kiBoBySourcePetUid == null || !kiBoBySourcePetUid.IsValid())
			{
				m_effectPendingGuids.Add(guid);
				EntityManager.entityBirthHandler.Remove(OnEffectEntityBirth);
				EntityManager.entityBirthHandler.Add(OnEffectEntityBirth);
			}
			else
			{
				EntityManager.RegisterKiBoSpHpChangeEvent(guid, action);
				EntityManager.KiBoSpHpInfo kiBoSpHpInfo = EntityManager.GetKiBoSpHpInfo(guid);
				m_effectRecordMaxHp.set_Item(guid, kiBoSpHpInfo.maxHp);
			}
		}
	}

	private void OnEffectEntityBirth(EntityHandle obj)
	{
		if (obj == null || !obj.IsValid())
		{
			return;
		}
		AliveData data = obj.GetData<AliveData>();
		if (data == null)
		{
			return;
		}
		ulong source_pet_guid = data.source_pet_guid;
		if (m_effectPendingGuids.Remove(source_pet_guid))
		{
			if (m_effectHandlers.TryGetValue(source_pet_guid, out var value))
			{
				EntityManager.RegisterKiBoSpHpChangeEvent(source_pet_guid, value);
				EntityManager.KiBoSpHpInfo kiBoSpHpInfo = EntityManager.GetKiBoSpHpInfo(source_pet_guid);
				m_effectRecordMaxHp.set_Item(source_pet_guid, kiBoSpHpInfo.maxHp);
			}
			if (m_effectPendingGuids.Count == 0)
			{
				EntityManager.entityBirthHandler.Remove(OnEffectEntityBirth);
			}
		}
	}

	private void OnEffectHpSpChanged(ulong guid, EAliveSpHpChangeType type, int v)
	{
		if (IsGuidInHand(guid))
		{
			ECardEffectType? eCardEffectType = ResolveEffectType(type, v, guid);
			if (eCardEffectType.HasValue)
			{
				m_effectDirtySet.Add((guid, eCardEffectType.Value));
			}
		}
	}

	private ECardEffectType? ResolveEffectType(EAliveSpHpChangeType type, int v, ulong guid)
	{
		switch (type)
		{
		case EAliveSpHpChangeType.MaxHpChange:
		{
			EntityManager.KiBoSpHpInfo kiBoSpHpInfo = EntityManager.GetKiBoSpHpInfo(guid);
			if (kiBoSpHpInfo.maxHp == 0f)
			{
				return null;
			}
			if (!m_effectRecordMaxHp.TryGetValue(guid, out var value))
			{
				m_effectRecordMaxHp.set_Item(guid, kiBoSpHpInfo.maxHp);
				return null;
			}
			float maxHp = kiBoSpHpInfo.maxHp;
			m_effectRecordMaxHp.set_Item(guid, maxHp);
			if (maxHp < value)
			{
				return ECardEffectType.SubBlood;
			}
			if (maxHp > value)
			{
				return ECardEffectType.AddBlood;
			}
			return null;
		}
		case EAliveSpHpChangeType.HpChange:
			if (v <= 0)
			{
				return null;
			}
			return ECardEffectType.Recover;
		case EAliveSpHpChangeType.SpChange:
			if (v > 0)
			{
				return ECardEffectType.AddEnergy;
			}
			if (v < 0)
			{
				return ECardEffectType.SubEnergy;
			}
			return null;
		default:
			return null;
		}
	}

	private void TrackEffect(ulong guid, ECardEffectType effectType)
	{
		if (!m_effectStates.TryGetValue(guid, out Dictionary<ECardEffectType, (bool, int)> value))
		{
			value = new Dictionary<ECardEffectType, (bool, int)>();
			m_effectStates.set_Item(guid, value);
		}
		bool flag = value.TryGetValue(effectType, out var value2);
		bool flag2 = flag && value2.Item1;
		bool flag3 = effectType != ECardEffectType.AddBlood && effectType != ECardEffectType.SubBlood;
		bool flag4 = (flag | flag2) & flag3;
		if (flag && value2.Item2 != 0)
		{
			TimerMgr.instance.Stop(value2.Item2);
		}
		int timerId = 0;
		timerId = TimerMgr.instance.Once((float f) =>
		{
			if (m_effectStates.TryGetValue(guid, out Dictionary<ECardEffectType, (bool, int)> value3) && value3.TryGetValue(effectType, out var value4) && value4.Item2 == timerId)
			{
				value3.Remove(effectType);
				if (value3.Count == 0)
				{
					m_effectStates.Remove(guid);
				}
				Dispatch(EKiboArenaSystemEvent.CardEffect, VarList.Get() < effectType < guid < value: false < value: false);
			}
		}, 1.5f);
		value.set_Item(effectType, (flag4, timerId));
		if (flag4 && !flag2)
		{
			Dispatch(EKiboArenaSystemEvent.CardEffect, VarList.Get() < effectType < guid < flag4 < value: true);
		}
		if (!flag || !flag3)
		{
			Dispatch(EKiboArenaSystemEvent.CardEffect, VarList.Get() < effectType < guid < value: false < value: true);
		}
	}

	private void OnEffectRefreshHandCards(EKiboArenaSystemEvent e, VarList v)
	{
		List<ulong> arenaPetguids = StoreManager.GetStore<KiboArenaStore>().ArenaPetguids;
		List<ulong> list = null;
		foreach (KeyValuePair<ulong, Action<EAliveSpHpChangeType, int>> effectHandler in m_effectHandlers)
		{
			ulong key = effectHandler.Key;
			bool flag = false;
			for (int i = 0; i < arenaPetguids.Count; i++)
			{
				if (arenaPetguids.get_Item(i) == key)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (list == null)
				{
					list = new List<ulong>();
				}
				list.Add(key);
			}
		}
		if (list != null)
		{
			for (int j = 0; j < list.Count; j++)
			{
				ClearGuidEffects(list.get_Item(j));
			}
		}
		for (int k = 0; k < arenaPetguids.Count; k++)
		{
			ulong num = arenaPetguids.get_Item(k);
			if (num == 0L)
			{
				continue;
			}
			if (!m_effectHandlers.ContainsKey(num))
			{
				RegisterEffectListener(num);
				continue;
			}
			EntityManager.KiBoSpHpInfo kiBoSpHpInfo = EntityManager.GetKiBoSpHpInfo(num);
			if (kiBoSpHpInfo.maxHp > 0f)
			{
				m_effectRecordMaxHp.set_Item(num, kiBoSpHpInfo.maxHp);
			}
		}
	}

	private void ClearGuidEffects(ulong guid)
	{
		if (m_effectStates.TryGetValue(guid, out Dictionary<ECardEffectType, (bool, int)> value))
		{
			foreach (KeyValuePair<ECardEffectType, (bool, int)> item in value)
			{
				if (item.Value.Item2 != 0)
				{
					TimerMgr.instance.Stop(item.Value.Item2);
				}
			}
			m_effectStates.Remove(guid);
		}
		m_effectRecordMaxHp.Remove(guid);
		m_effectPendingGuids.Remove(guid);
		if (m_effectHandlers.TryGetValue(guid, out var value2))
		{
			EntityManager.UnRegisterKiBoSpHpChangeEvent(guid, value2);
			m_effectHandlers.Remove(guid);
		}
	}

	private void OnEffectServerPause(WorldElapseEvent e, VarList v)
	{
		if (v.GetBool(0))
		{
			FreezeAllEffectTimers();
		}
		else
		{
			RestartAllEffectTimers();
		}
	}

	private void FreezeAllEffectTimers()
	{
		foreach (KeyValuePair<ulong, Dictionary<ECardEffectType, (bool, int)>> effectState in m_effectStates)
		{
			Dictionary<ECardEffectType, (bool, int)> value = effectState.Value;
			List<ECardEffectType> list = new List<ECardEffectType>(value.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				ECardEffectType key = list.get_Item(i);
				(bool, int) tuple = value.get_Item(key);
				if (tuple.Item2 != 0)
				{
					TimerMgr.instance.Stop(tuple.Item2);
				}
				value.set_Item(key, (tuple.Item1, 0));
			}
		}
	}

	private void RestartAllEffectTimers()
	{
		foreach (KeyValuePair<ulong, Dictionary<ECardEffectType, (bool, int)>> effectState in m_effectStates)
		{
			ulong guid = effectState.Key;
			Dictionary<ECardEffectType, (bool, int)> value = effectState.Value;
			List<ECardEffectType> list = new List<ECardEffectType>(value.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				ECardEffectType effectType = list.get_Item(i);
				(bool, int) tuple = value.get_Item(effectType);
				int timerId = 0;
				timerId = TimerMgr.instance.Once((float f) =>
				{
					if (m_effectStates.TryGetValue(guid, out Dictionary<ECardEffectType, (bool, int)> value2) && value2.TryGetValue(effectType, out var value3) && value3.Item2 == timerId)
					{
						value2.Remove(effectType);
						if (value2.Count == 0)
						{
							m_effectStates.Remove(guid);
						}
						Dispatch(EKiboArenaSystemEvent.CardEffect, VarList.Get() < effectType < guid < value: false < value: false);
					}
				}, 1.5f);
				value.set_Item(effectType, (tuple.Item1, timerId));
			}
		}
	}

	private void ProcessEffectDirtySet()
	{
		if (m_effectDirtySet.Count == 0)
		{
			return;
		}
		foreach (var (guid, effectType) in m_effectDirtySet)
		{
			TrackEffect(guid, effectType);
		}
		m_effectDirtySet.Clear();
	}

	private bool IsGuidInHand(ulong guid)
	{
		List<ulong> arenaPetguids = StoreManager.GetStore<KiboArenaStore>().ArenaPetguids;
		for (int i = 0; i < arenaPetguids.Count; i++)
		{
			if (arenaPetguids.get_Item(i) == guid)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsEffectActive(ulong guid, ECardEffectType type)
	{
		if (m_effectStates.TryGetValue(guid, out Dictionary<ECardEffectType, (bool, int)> value))
		{
			return value.ContainsKey(type);
		}
		return false;
	}

	public bool IsEffectSustained(ulong guid, ECardEffectType type)
	{
		if (m_effectStates.TryGetValue(guid, out Dictionary<ECardEffectType, (bool, int)> value) && value.TryGetValue(type, out var value2))
		{
			return value2.Item1;
		}
		return false;
	}

	protected override void OnCreate()
	{
		m_isRankRewardSeasonActive = false;
		RegisterWorldBattleDegradeItems();
		RedDotNode parent = AzurWorld.RedDotMgr.RegistRedDot("KiboArenaRankReward_Hud");
		RedDotNode parent2 = AzurWorld.RedDotMgr.RegistRedDot("KiboArenaRankReward_MapNode", parent);
		AzurWorld.RedDotMgr.RegistRedDot("KiboArenaRankReward", parent2, CheckRedDotReward, isRefresh: true, 1017);
		RedDotNode parent3 = AzurWorld.RedDotMgr.RegistRedDot("KiboDuelAreaLevelReward_PVPEntrance");
		RedDotNode parent4 = AzurWorld.RedDotMgr.RegistRedDot("KiboDuelAreaLevelReward_KiboArena", parent3);
		AzurWorld.RedDotMgr.RegistRedDot("KiboDuelAreaLevelReward", parent4, CheckRedDotAreaLevelReward);
		AzurWorld.RedDotMgr.RegistRedDot("KiboDuel_MapNodeDisplay", (RedDotNode _) => AzurWorld.RedDotMgr.GetRedDotState("KiboDuelAreaLevelReward") || AzurWorld.RedDotMgr.GetRedDotState("KiboArenaRankReward"));
		AzurWorld.RedDotMgr.RegistRedDot("KiboDuelBattleTrain", (RedDotNode node) => !AzurWorld.RedDotMgr.HaveNew("KiboDuelBattleTrain"), isRefresh: true);
		EventAdapter<EKiboDuelStoreEvent>.instance.RegisterEvent(EKiboDuelStoreEvent.refreshAreaInfo, OnAreaInfoRefreshForRedDot);
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboArenaRankReward_Hud");
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboArenaRankReward_MapNode");
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboArenaRankReward");
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboDuelAreaLevelReward");
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboDuelAreaLevelReward_PVPEntrance");
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboDuelAreaLevelReward_KiboArena");
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboDuel_MapNodeDisplay");
		AzurWorld.RedDotMgr.UnRegistRedDot("KiboDuelBattleTrain");
		EventAdapter<EKiboDuelStoreEvent>.instance.UnregisterEvent(EKiboDuelStoreEvent.refreshAreaInfo, OnAreaInfoRefreshForRedDot);
	}

	public PetDuelGroupInfo GetKiboArenaDuelFormationData()
	{
		return GetKiboArenaDuelSlotFormationData(GetKiboArenaDuelCurFormationSlot());
	}

	public PetDuelGroupInfo GetKiboArenaDuelDefaultFormation(int slotId)
	{
		List<TrialPet> list = new List<TrialPet>();
		for (int i = 0; i <= 7; i++)
		{
			list.Add(new TrialPet
			{
				isTrial = false,
				id = 0uL,
				guid = 0uL
			});
		}
		List<int> playerSkillList = KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData.playerSkillList;
		List<UnitSkillInfo> list2 = new List<UnitSkillInfo>();
		for (int j = 0; j <= 1; j++)
		{
			list2.Add(new UnitSkillInfo
			{
				skillId = (uint)playerSkillList.get_Item(j)
			});
		}
		return new PetDuelGroupInfo
		{
			slot = slotId,
			petGuids = list,
			hero = AzurWorld.heroMgr.GetDefaultHeroGuid(),
			heroSkills = list2,
			levelId = 1001,
			lockSlot = 0
		};
	}

	public PetDuelGroupInfo GetKiboArenaDuelSlotFormationData(int slot)
	{
		Formation formation = AzurWorld.formationMgr.GetFormation(6u, (uint)slot);
		if (formation == null)
		{
			return GetKiboArenaDuelDefaultFormation(slot);
		}
		return new PetDuelGroupInfo
		{
			slot = (int)formation.petDuelGroupInfo.slot,
			petGuids = formation.petDuelGroupInfo.petGuids,
			hero = formation.petDuelGroupInfo.hero,
			heroSkills = formation.petDuelGroupInfo.heroSkills,
			levelId = (int)formation.petDuelGroupInfo.duelId,
			lockSlot = (int)formation.petDuelGroupInfo.index
		};
	}

	public LuaTable GetKiboArenaDuelFormationLua()
	{
		return GetKiboArenaDuelFormationLua(AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelFormationData());
	}

	public LuaTable GetKiboArenaDuelFormationLua(int slot)
	{
		return GetKiboArenaDuelFormationLua(AzurWorld.KiboArenaSystemMgr.GetKiboArenaDuelSlotFormationData(slot));
	}

	public LuaTable GetKiboArenaDuelFormationLua(PetDuelGroupInfo info)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("slot", info.slot);
		luaTable.Set("pet_guids", info.petGuids);
		luaTable.Set("hero", info.hero);
		luaTable.Set("hero_skills", info.heroSkills);
		luaTable.Set("levelId", info.levelId);
		luaTable.Set("lockSlot", info.lockSlot);
		return luaTable;
	}

	public int GetKiboArenaDuelCurFormationSlot()
	{
		return (int)AzurWorld.formationMgr.GetFormationGroupByType(6u).curFormationIndex;
	}

	public void OnAcceptKiboDuelPvpInvite(int playerId, string playerName)
	{
		KiboDuelInviteData kiboDuelInviteData = ClassManager.Get<KiboDuelInviteData>();
		kiboDuelInviteData.InvitedPlayerId = playerId;
		kiboDuelInviteData.InvitedPlayerName = playerName;
		kiboDuelInviteData.TickTime = Time.realtimeSinceStartup;
		kiboDuelInviteData.Title = TDWordsTable.GetValue("dungeon_crisiscrusade_invite_title");
		ColorUtility.TryParseHtmlString("#4E657A", out var color);
		kiboDuelInviteData.TitleColor = color;
		kiboDuelInviteData.SmallTitle = TDWordsTable.GetValue("dungeon_crisiscrusade_invite_title");
		AzurWorld.FlymsgManager.Enqueue("kiboDuelInvite_flyMsg", kiboDuelInviteData);
	}

	public bool CheckRedDotReward(RedDotNode node)
	{
		return GetHasRankReward();
	}

	private void UpdateRankRewardSeasonState()
	{
		if (Singleton<StoreManager>.isInstanced)
		{
			KiboArenaRankInfo rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
			double nowServer = TimeUtility.NowServer;
			bool flag = nowServer >= (double)rankInfo.startTime && nowServer <= (double)rankInfo.endTime;
			if (m_isRankRewardSeasonActive != flag)
			{
				m_isRankRewardSeasonActive = flag;
				AzurWorld.RedDotMgr.MarkDirty("KiboArenaRankReward");
				AzurWorld.RedDotMgr.MarkDirty("KiboDuel_MapNodeDisplay");
			}
		}
	}

	public bool CheckRedDotAreaLevelReward(RedDotNode node)
	{
		KiBoDuelStore store = StoreManager.GetStore<KiBoDuelStore>();
		if (store == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, TDKiboDuelAreaType> item in TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance())
		{
			List<int> areaCompleteLevel = store.GetAreaCompleteLevel(item.Key);
			if (areaCompleteLevel != null && areaCompleteLevel.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void OnAreaInfoRefreshForRedDot(EKiboDuelStoreEvent id, VarList args)
	{
		AzurWorld.RedDotMgr.MarkDirty("KiboDuelAreaLevelReward");
		AzurWorld.RedDotMgr.MarkDirty("KiboDuelAreaLevelReward_Entrust");
		AzurWorld.RedDotMgr.MarkDirty("KiboDuel_MapNodeDisplay");
	}

	public bool GetHasSyncLevelId()
	{
		return m_loadingLevelDataMark;
	}

	public void SetHasSyncLevelId(bool ret)
	{
		m_loadingLevelDataMark = ret;
	}

	public bool GetHasRankReward()
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1017))
		{
			return false;
		}
		KiboArenaRankInfo rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (TimeUtility.NowServer < (double)rankInfo.startTime || TimeUtility.NowServer > (double)rankInfo.endTime)
		{
			return false;
		}
		KiboArenaRankInfo rankInfo2 = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		for (int i = 0; i < TDKiboDuelCompetitionRewardTable.GetCount(); i++)
		{
			int id = TDKiboDuelCompetitionRewardTable.GetId(i);
			string[] array = TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetData(id).condition.Split("|");
			List<int> list = new List<int>();
			string[] array2 = array;
			foreach (string s in array2)
			{
				list.Add(int.Parse(s));
			}
			StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
			if (list.get_Item(1) <= rankInfo2.history_max_rank && !rankInfo2.rewarded_rank.Contains((uint)id))
			{
				return true;
			}
		}
		return false;
	}

	public EKiboArenaMode GetCurKiboArenaMode()
	{
		return m_curKiboArenaMode;
	}

	public void SetCurKiboArenaMode(EKiboArenaMode mode)
	{
		m_curKiboArenaMode = mode;
	}

	public void SetCurKiboArenaMode_Sync(KiboDuelArenaPvpEnterType mode)
	{
		switch (mode)
		{
		case KiboDuelArenaPvpEnterType.Normal:
			m_curKiboArenaMode = EKiboArenaMode.pve;
			break;
		case KiboDuelArenaPvpEnterType.Invite:
			m_curKiboArenaMode = EKiboArenaMode.pvpInvite;
			break;
		case KiboDuelArenaPvpEnterType.Match:
			m_curKiboArenaMode = EKiboArenaMode.pvpMatch;
			break;
		case KiboDuelArenaPvpEnterType.Competition:
			m_curKiboArenaMode = EKiboArenaMode.pvpMatch;
			break;
		}
	}

	public bool GetIsPvpMode()
	{
		StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
		return KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP;
	}

	public void SetCurIsRankMode(bool isRank)
	{
		m_isRankMode = isRank;
		m_isRankModeInited = true;
		PlayerPrefsUtility.SetBool(GetIsRankModePrefsKey(), isRank);
		PlayerPrefsUtility.Save();
	}

	public bool GetIsRankMode()
	{
		if (!m_isRankModeInited)
		{
			string isRankModePrefsKey = GetIsRankModePrefsKey();
			if (PlayerPrefsUtility.HasKey(isRankModePrefsKey))
			{
				m_isRankMode = PlayerPrefsUtility.GetBool(isRankModePrefsKey);
			}
			m_isRankModeInited = true;
		}
		return m_isRankMode;
	}

	private static string GetIsRankModePrefsKey()
	{
		return $"KiboDuelArena_IsRankMode_{(long)(AzurWorld.playerMgr?.myPlayerId ?? 0)}";
	}

	public void SetAllowKiboArenaInvite(bool allow)
	{
		m_KiboArenaInvite = allow;
	}

	public bool GetAllowKiboArenaInvite()
	{
		return m_KiboArenaInvite;
	}

	public bool CheckAndTipIsInMatchTime()
	{
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("KIBO_DUEL_PVP_COMPETITION_TIME_PERIOD"));
		DateTime dateTime = TimeUtility.TimestampToDateTime(TimeUtility.NowServer);
		if (dateTime.Hour < readOnlyList.get_Item(0).get_Item(0) || (dateTime.Hour == readOnlyList.get_Item(0).get_Item(0) && dateTime.Minute < readOnlyList.get_Item(0).get_Item(1)) || (dateTime.Hour == readOnlyList.get_Item(0).get_Item(0) && dateTime.Minute == readOnlyList.get_Item(0).get_Item(1) && dateTime.Second < readOnlyList.get_Item(0).get_Item(2)) || dateTime.Hour > readOnlyList.get_Item(1).get_Item(0) || (dateTime.Hour == readOnlyList.get_Item(1).get_Item(0) && dateTime.Minute > readOnlyList.get_Item(1).get_Item(1)) || (dateTime.Hour == readOnlyList.get_Item(1).get_Item(0) && dateTime.Minute == readOnlyList.get_Item(1).get_Item(1) && dateTime.Second > readOnlyList.get_Item(1).get_Item(2)))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_73"));
			return false;
		}
		return true;
	}

	public bool CheckIsInSeason()
	{
		KiboArenaRankInfo rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (rankInfo == null)
		{
			MJLog.LogError("奇波擂台排位赛 11862信息未同步", ELogModule.KiboArena);
			return false;
		}
		if (TimeUtility.NowServer < (double)rankInfo.startTime || TimeUtility.NowServer > (double)rankInfo.endTime)
		{
			return false;
		}
		return true;
	}

	public bool CheckIsNewSeacon()
	{
		KiboArenaRankInfo rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (rankInfo == null)
		{
			MJLog.LogError("奇波擂台排位赛 11862信息未同步", ELogModule.KiboArena);
			return false;
		}
		return rankInfo.isNewSeason;
	}

	public (int first, int second) CalcRecommendElements(int kiboDuelLevelId)
	{
		List<int> enemy = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(kiboDuelLevelId).enemy;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item in enemy)
		{
			foreach (int item2 in TDBaseTable<TDPetTable, TDPet, int>.GetData(item).element)
			{
				foreach (List<int> item3 in TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(item2).kiboRestraint)
				{
					int key = item3.get_Item(0);
					int num = item3.get_Item(1);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.set_Item(key, 0);
					}
					if (item2 == 8 || item2 == 9)
					{
						dictionary.get_Item(key) -= num;
					}
					else
					{
						dictionary.get_Item(key) += num;
					}
				}
			}
		}
		return SelectRecommendElements(dictionary);
	}

	public static (int first, int second) SelectRecommendElements(Dictionary<int, int> elementScores)
	{
		int num = -1;
		int num2 = int.MaxValue;
		int num3 = -1;
		int num4 = int.MaxValue;
		foreach (KeyValuePair<int, int> elementScore in elementScores)
		{
			if (elementScore.Value < num2 || (elementScore.Value == num2 && elementScore.Key <= num))
			{
				num3 = num;
				num4 = num2;
				num = elementScore.Key;
				num2 = elementScore.Value;
			}
			else if (elementScore.Value < num4 || (elementScore.Value == num4 && elementScore.Key <= num3))
			{
				num3 = elementScore.Key;
				num4 = elementScore.Value;
			}
		}
		return (first: num, second: num3);
	}

	public (List<int>, Dictionary<int, int>) GetRecommondKiboArenaNpc()
	{
		List<int> list = new List<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		bool isAllSuccess = true;
		foreach (KeyValuePair<int, TDKiboDuelNpcLevelGroup> item in TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance())
		{
			TDKiboDuelNpcLevelGroup value = item.Value;
			int key = item.Key;
			if (!StoreManager.GetStore<KiBoDuelStore>().CheckAreaUnlocked(value.area))
			{
				continue;
			}
			foreach (int item2 in value.levelGroup)
			{
				if (StoreManager.GetStore<KiBoDuelStore>().IsUnlockAreaLevel(item2))
				{
					list.Add(item2);
					dictionary.TryAdd(item2, key);
					if (!StoreManager.GetStore<KiBoDuelStore>().GetIsSuccess(item2))
					{
						isAllSuccess = false;
					}
				}
			}
		}
		if (list.Count == 0)
		{
			MJLog.LogError("没有可展示的npc奇波擂台关卡", ELogModule.KiboArena);
		}
		list.Sort((int a, int b) =>
		{
			TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(a);
			TDKiboDuel data2 = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(b);
			bool isSuccess = StoreManager.GetStore<KiBoDuelStore>().GetIsSuccess(a);
			bool isSuccess2 = StoreManager.GetStore<KiBoDuelStore>().GetIsSuccess(b);
			int num = isSuccess.CompareTo(isSuccess2);
			if (num != 0)
			{
				return num;
			}
			int num2 = data.areaType.CompareTo(data2.areaType);
			int num3 = data2.areaType.CompareTo(data.areaType);
			if (num2 != 0 && num3 != 0)
			{
				if (!isAllSuccess)
				{
					return num2;
				}
				return num3;
			}
			int num4 = data.areaLevel.CompareTo(data2.areaLevel);
			int num5 = data2.areaLevel.CompareTo(data.areaLevel);
			if (num4 != 0 && num5 != 0)
			{
				if (!isAllSuccess)
				{
					return num4;
				}
				return num5;
			}
			int num6 = a.CompareTo(b);
			int num7 = b.CompareTo(a);
			return (num6 != 0 && num7 != 0) ? ((!isAllSuccess) ? num6 : num7) : 0;
		});
		return (list, dictionary);
	}

	public void OnClick_kiboLock()
	{
		string value = TDBaseTable<TDTaskTable, TDTask, int>.GetData(206047).name.value;
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("ui_kiboduel_lock_trace_tip", value);
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_kiboduel_lock_trace_cancel");
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_kiboduel_lock_trace_confirm");
		pageCommonTipParams.confirmCallback = () =>
		{
			StoreManager.GetStore<TaskStore>().SetTraceTask(206047);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("taskId", 206047);
			UIManager.Open("pageTask", new LuaUIOptions
			{
				table = luaTable
			});
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}
}
