using System;

namespace BlackJack.ProjectU.UI;

public abstract class PeakArenaProcessBase
{
	public int battleSceneID;

	public int currentRound;

	public PeakArenaWinRule winRule;

	public PeakArenaPlayerData m_bluePlayer;

	public PeakArenaPlayerData m_redPlayer;

	public PeakArenaPlayerType firstHandPlayer;

	public PeakArenaPlayerType whoDecideFirstHand;

	public PeakArenaRoleType myRole;

	public bool isActionDone;

	protected bool isTimerOn;

	public float timer;

	public float spareTimer;

	public int blueNeedHeroNum;

	public int blueCanBanHeroNum;

	public int redNeedHeroNum;

	public int redCanBanHeroNum;

	public int currentStepBanNum;

	public int currentStepPickNum;

	public int m_currentBanPickStep;

	public PeakArenaBanPickData[] m_banPickSteps;

	public Action<PeakArenaStage> onTimerTick;

	public Action<PeakArenaStage> onTimeOut;

	public Action<PeakArenaStage> onLocalActionDone;

	public Action<PeakArenaStage> onStageChangeTo;

	public abstract PeakArenaStage prevStage { get; }

	public abstract PeakArenaStage currentStage { get; }

	public abstract void Clear();
}
