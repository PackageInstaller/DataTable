using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI.BanPickPlus;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaManager : Singleton<PeakArenaManager>
{
	public int season;

	public string userId;

	public bool isPlayback;

	public bool isLoadingViewClosed;

	public int battleMode;

	private PeakArenaRealTimeProcess m_realTimeProcess;

	private PeakArenaPlaybackProcess m_playbackProcess;

	private PeakArenaBanPickRecord m_record;

	public static float[] timePoints = new float[5];

	public bool isComparePractice => battleMode._0024Ieb();

	public bool isComparePlayOff => battleMode._0024Heb();

	public bool isComparePlus => (GameStaticVar.gamePlayer._0024Mpd()?._0024aed())?._0024Qzc()._0024feb() ?? false;

	public PeakArenaRealTimeProcess realTimeProcess => m_realTimeProcess;

	public PeakArenaPlaybackProcess playbackProcess => m_playbackProcess;

	public PeakArenaProcessBase currentProcess
	{
		get
		{
			if (!isPlayback)
			{
				return realTimeProcess;
			}
			return playbackProcess;
		}
	}

	protected override void Init()
	{
		base.Init();
		m_realTimeProcess = new PeakArenaRealTimeProcess();
		m_playbackProcess = new PeakArenaPlaybackProcess();
		Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
	}

	protected override void UnInit()
	{
		Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
		Clear();
		base.UnInit();
	}

	public void Clear()
	{
		m_realTimeProcess.Clear();
		m_playbackProcess.Clear();
	}

	public void OnTick(float _1)
	{
		TickProcess(Time.unscaledDeltaTime);
	}

	private void TickProcess(float _1)
	{
		if (isPlayback)
		{
			m_playbackProcess.Update(_1);
		}
		else
		{
			m_realTimeProcess.Update(_1);
		}
	}

	public void EnterBanPickAfterMatchOk(UIIntent _1, int _1, string _1, int _1, string _1, int _1)
	{
	}

	public void EnterBanPickAfterMatchOk()
	{
		BattleBase battleBase = GameStaticVar.gamePlayer._0024Mpd()?._0024aed();
		Battle4PeakArena battle4PeakArena = battleBase as Battle4PeakArena;
		int num = battle4PeakArena?._0024YYA() ?? 0;
		PeakArenaDefine.LoadSeasonConfigParam();
		userId = GameStaticVar.gamePlayer._0024PeD();
		isPlayback = false;
		if (battleBase != null)
		{
			battleMode = battleBase._0024QZC();
		}
		Debug.Log($"[PeakArenaManager]EnterBanPickAfterMatchOk,user={userId}");
		if (battleBase != null)
		{
			m_realTimeProcess.winRule = (battleBase._0024QXA() ? PeakArenaWinRule.ThreeRound : PeakArenaWinRule.SingleRound);
			m_realTimeProcess.currentRound = ((!battleBase._0024QXA()) ? 1 : Mathf.Max(1, num + 1));
			m_realTimeProcess.battleSceneID = battleBase._0024eYC().ID;
		}
		else
		{
			m_realTimeProcess.winRule = PeakArenaWinRule.SingleRound;
			m_realTimeProcess.currentRound = 1;
		}
		if (m_realTimeProcess.winRule == PeakArenaWinRule.SingleRound)
		{
			Debug.Log("[EnterBanPick]匹配成功。单局制，直接开始BanPick");
			m_realTimeProcess.BeginWithBanPick();
		}
		else if (m_realTimeProcess.currentRound > 1)
		{
			Debug.Log($"[EnterBanPick]匹配成功。三局两胜制第{m_realTimeProcess.currentRound}局，开始DecideFirstHand");
			m_realTimeProcess.BeginWithDecideFirstHand();
		}
		else
		{
			Debug.Log("[EnterBanPick]匹配成功。三局两胜制第一局，直接开始BanPick");
			m_realTimeProcess.BeginWithBanPick();
		}
		bool flag = battle4PeakArena != null && battle4PeakArena._0024Qzc() == BattleType.BattleType_PeakArenaPlus;
		if (battleBase._0024Qzc() == BattleType.BattleType_PeakArenaLobby)
		{
			flag = battleBase._0024rzc(GameInitParamType.PVPLobby_BattleMode) == 3;
		}
		if (flag)
		{
			PeakArenaPlusBanPickUITask.StartTask(null);
		}
		else
		{
			PeakArenaBanPickUITask.StartTask(null);
		}
	}

	public void ExitBanPickAfterBanPickOk(bool _1, Action _1 = null)
	{
		if (isPlayback)
		{
			_ = playbackProcess.BattleType;
		}
		else
		{
			(GameStaticVar.gamePlayer._0024Mpd()?._0024aed())?._0024Qzc();
		}
		Debug.Log($"[PeakArenaManager]ExitBanPickAfterBanPickOk,isPlayCloseAnim={_1}");
		EmotionUITask.StopEmotionUITask();
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name);
		bool flag = uITaskBase != null && uITaskBase.State == Task.TaskState.Running;
		if (_1)
		{
			if (flag)
			{
				PeakArenaPlusBanPickUITask.PlayAnimation(_1: false, () =>
				{
					PeakArenaPlusBanPickUITask.StopTask();
					if (_1 != null)
					{
						_1();
					}
				});
				return;
			}
			PeakArenaBanPickUITask.PlayAnimation(_1: false, () =>
			{
				PeakArenaBanPickUITask.StopTask();
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else
		{
			if (flag)
			{
				PeakArenaPlusBanPickUITask.StopTask();
			}
			else
			{
				PeakArenaBanPickUITask.StopTask();
			}
			if (_1 != null)
			{
				_1();
			}
		}
	}

	public void StartBanPickPlayback(UIIntent _1)
	{
	}

	public void StartBanPickPlayback(BattleRecord _1)
	{
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		Battle4PeakArenaReplay battle4PeakArenaReplay = mainBattle as Battle4PeakArenaReplay;
		int num = battle4PeakArenaReplay?._0024azA() ?? 0;
		PeakArenaDefine.LoadSeasonConfigParam();
		userId = GameStaticVar.gamePlayer._0024PeD();
		isPlayback = true;
		if (mainBattle != null)
		{
			battleMode = mainBattle._0024QZC();
		}
		Debug.Log($"[PeakArenaManager]开始回放BanPick,user={userId}");
		if (mainBattle != null)
		{
			m_playbackProcess.winRule = (mainBattle._0024QXA() ? PeakArenaWinRule.ThreeRound : PeakArenaWinRule.SingleRound);
			m_playbackProcess.currentRound = ((!mainBattle._0024QXA()) ? 1 : Mathf.Max(1, num + 1));
			m_playbackProcess.battleSceneID = mainBattle._0024eYC().ID;
		}
		else
		{
			m_playbackProcess.winRule = PeakArenaWinRule.SingleRound;
			m_playbackProcess.currentRound = 1;
		}
		Debug.Log($"[PeakArenaManager]回放BanPick,winRule={m_playbackProcess.winRule},round={m_playbackProcess.currentRound},battleSceneId={m_playbackProcess.battleSceneID}");
		m_playbackProcess.LoadRecord(_1);
		bool flag = battle4PeakArenaReplay != null && battle4PeakArenaReplay._0024Qzc() == BattleType.BattleType_PeakArenaPlus;
		if (mainBattle._0024Qzc() == BattleType.BattleType_PeakArenaLobby)
		{
			flag = mainBattle._0024rzc(GameInitParamType.PVPLobby_BattleMode) == 3;
		}
		if (flag)
		{
			PeakArenaPlusBanPickUITask.StartTask(null);
		}
		else
		{
			PeakArenaBanPickUITask.StartTask(null);
		}
	}
}
