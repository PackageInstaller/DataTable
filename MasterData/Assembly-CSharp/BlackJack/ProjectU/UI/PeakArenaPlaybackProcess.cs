using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PeakArenaPlaybackProcess : PeakArenaProcessBase
{
	private abstract class CommandBase
	{
		protected PeakArenaPlaybackProcess m_processContext;

		public CommandBase(PeakArenaPlaybackProcess _1)
		{
			m_processContext = _1;
		}

		public abstract void OnStart();

		public abstract bool Do();

		public abstract bool Undo();

		public virtual void ShowResult()
		{
			Debug.Log($"[PlaybackCtrl]ShowResult by {GetType().Name}");
		}

		public virtual void PreviewResult()
		{
			Debug.Log($"[PlaybackCtrl]PreviewResult by {GetType().Name}");
		}
	}

	private class EmptyCommand : CommandBase
	{
		public EmptyCommand(PeakArenaPlaybackProcess _1)
			: base(_1)
		{
		}

		public override void OnStart()
		{
		}

		public override bool Do()
		{
			return true;
		}

		public override bool Undo()
		{
			return true;
		}
	}

	private class DecideFirstHandCommand : CommandBase
	{
		public long timestamp;

		public PeakArenaPlayerType resultFirstHandPlayer;

		private PeakArenaPlayerType lastFirstHandPlayer;

		public DecideFirstHandCommand(PeakArenaPlaybackProcess _1)
			: base(_1)
		{
		}

		public override void OnStart()
		{
			m_processContext.timer = m_processContext.Time_DecideFirstHand + m_processContext.Time_BeginAdd;
			m_processContext.ChangeStageTo(PeakArenaStage.DecideFirstHand);
		}

		public override bool Do()
		{
			m_processContext.ActionDone(PeakArenaStage.DecideFirstHand);
			lastFirstHandPlayer = m_processContext.firstHandPlayer;
			m_processContext.firstHandPlayer = resultFirstHandPlayer;
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				IBattleCompRule battleCompRule = mainBattle._0024uCd();
				if (battleCompRule != null)
				{
					BattleCamp battleCamp = ((resultFirstHandPlayer != PeakArenaPlayerType.Blue) ? BattleCamp.Defend : BattleCamp.Attack);
					battleCompRule._0024uad(battleCamp);
				}
			}
			return true;
		}

		public override bool Undo()
		{
			m_processContext.firstHandPlayer = lastFirstHandPlayer;
			return true;
		}

		public override void ShowResult()
		{
			base.ShowResult();
			if (m_processContext.EventOnShowFirstHandResult != null)
			{
				m_processContext.EventOnShowFirstHandResult();
			}
		}

		public override string ToString()
		{
			return $"[cmd]DecideFirstHandCommand.resultFirstPlayer={resultFirstHandPlayer}";
		}
	}

	private class AdjustHeroCommand(PeakArenaPlaybackProcess _1) : CommandBase(_1)
	{
		public long timestamp;

		public List<long> newBlueHeros;

		public List<long> newRedHeros;

		private List<long> m_lastBlueHeros = new List<long>(PeakArenaDefine.TeamHeroNum);

		private List<long> m_lastRedHeros = new List<long>(PeakArenaDefine.TeamHeroNum);

		public override void OnStart()
		{
			m_processContext.timer = m_processContext.Time_AdjustHero;
			m_processContext.ChangeStageTo(PeakArenaStage.AdjustHero);
		}

		public override bool Do()
		{
			m_processContext.ActionDone(PeakArenaStage.AdjustHero);
			PeakArenaPlayerData bluePlayer = m_processContext.m_bluePlayer;
			PeakArenaPlayerData redPlayer = m_processContext.m_redPlayer;
			m_lastBlueHeros.Clear();
			bluePlayer.presentHeros.ForEach((PeakArenaHeroData peakArenaHeroData) =>
			{
				m_lastBlueHeros.Add(peakArenaHeroData.heroHashKey);
			});
			m_lastRedHeros.Clear();
			redPlayer.presentHeros.ForEach((PeakArenaHeroData peakArenaHeroData) =>
			{
				m_lastRedHeros.Add(peakArenaHeroData.heroHashKey);
			});
			bluePlayer.changeInHeros.Clear();
			bluePlayer.changeOutHeros.Clear();
			redPlayer.changeInHeros.Clear();
			redPlayer.changeOutHeros.Clear();
			bool flag = true;
			if (newBlueHeros != null && newBlueHeros.Count == PeakArenaDefine.TeamHeroNum)
			{
				for (int num = 0; num < newBlueHeros.Count; num++)
				{
					if (!bluePlayer.allHeroDic.ContainsKey(newBlueHeros.get_Item(num)))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					bluePlayer.changeInHeros.AddRange(newBlueHeros);
					bluePlayer.presentHeros.ForEach((PeakArenaHeroData peakArenaHeroData) =>
					{
						bluePlayer.changeOutHeros.Add(peakArenaHeroData.heroHashKey);
					});
					for (int num2 = bluePlayer.changeInHeros.Count - 1; num2 >= 0; num2--)
					{
						int num3 = bluePlayer.changeOutHeros.IndexOf(bluePlayer.changeInHeros.get_Item(num2));
						if (num3 >= 0)
						{
							bluePlayer.changeInHeros.RemoveAt(num2);
							bluePlayer.changeOutHeros.RemoveAt(num3);
						}
					}
					flag = bluePlayer.changeInHeros.Count == bluePlayer.changeOutHeros.Count;
					if (flag)
					{
						bluePlayer.presentHeros.Clear();
						for (int num4 = 0; num4 < newBlueHeros.Count; num4++)
						{
							bluePlayer.presentHeros.Add(bluePlayer.allHeroDic.get_Item(newBlueHeros.get_Item(num4)));
						}
					}
					else
					{
						bluePlayer.changeInHeros.Clear();
						bluePlayer.changeOutHeros.Clear();
					}
				}
			}
			bluePlayer.isChangeHerosDone = true;
			bool flag2 = true;
			if (newRedHeros != null && newRedHeros.Count == PeakArenaDefine.TeamHeroNum)
			{
				for (int num5 = 0; num5 < newRedHeros.Count; num5++)
				{
					if (!redPlayer.allHeroDic.ContainsKey(newRedHeros.get_Item(num5)))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					redPlayer.changeInHeros.AddRange(newRedHeros);
					redPlayer.presentHeros.ForEach((PeakArenaHeroData peakArenaHeroData) =>
					{
						redPlayer.changeOutHeros.Add(peakArenaHeroData.heroHashKey);
					});
					for (int num6 = redPlayer.changeInHeros.Count - 1; num6 >= 0; num6--)
					{
						int num7 = redPlayer.changeOutHeros.IndexOf(redPlayer.changeInHeros.get_Item(num6));
						if (num7 >= 0)
						{
							redPlayer.changeInHeros.RemoveAt(num6);
							redPlayer.changeOutHeros.RemoveAt(num7);
						}
					}
					flag2 = redPlayer.changeInHeros.Count == redPlayer.changeOutHeros.Count;
					if (flag2)
					{
						redPlayer.presentHeros.Clear();
						for (int num8 = 0; num8 < newRedHeros.Count; num8++)
						{
							redPlayer.presentHeros.Add(redPlayer.allHeroDic.get_Item(newRedHeros.get_Item(num8)));
						}
					}
					else
					{
						redPlayer.changeInHeros.Clear();
						redPlayer.changeOutHeros.Clear();
					}
				}
			}
			redPlayer.isChangeHerosDone = true;
			return flag & flag2;
		}

		public override bool Undo()
		{
			PeakArenaPlayerData bluePlayer = m_processContext.m_bluePlayer;
			PeakArenaPlayerData redPlayer = m_processContext.m_redPlayer;
			PeakArenaHeroData value;
			if (m_lastBlueHeros.Count == PeakArenaDefine.TeamHeroNum)
			{
				bluePlayer.presentHeros.Clear();
				for (int i = 0; i < m_lastBlueHeros.Count; i++)
				{
					if (bluePlayer.allHeroDic.TryGetValue(m_lastBlueHeros.get_Item(i), out value))
					{
						bluePlayer.presentHeros.Add(value);
					}
				}
			}
			if (m_lastRedHeros.Count == PeakArenaDefine.TeamHeroNum)
			{
				redPlayer.presentHeros.Clear();
				for (int j = 0; j < m_lastRedHeros.Count; j++)
				{
					if (redPlayer.allHeroDic.TryGetValue(m_lastRedHeros.get_Item(j), out value))
					{
						redPlayer.presentHeros.Add(value);
					}
				}
			}
			bluePlayer.changeInHeros.Clear();
			bluePlayer.changeOutHeros.Clear();
			redPlayer.changeInHeros.Clear();
			redPlayer.changeOutHeros.Clear();
			if (bluePlayer.presentHeros.Count == PeakArenaDefine.TeamHeroNum)
			{
				return redPlayer.presentHeros.Count == PeakArenaDefine.TeamHeroNum;
			}
			return false;
		}

		public override void ShowResult()
		{
			base.ShowResult();
			if (m_processContext.EventOnShowAdjustHeroResult != null)
			{
				m_processContext.EventOnShowAdjustHeroResult();
			}
		}

		public override void PreviewResult()
		{
			base.PreviewResult();
			if (m_processContext.currentStage == PeakArenaStage.AdjustHero)
			{
				if (m_processContext.EventOnPreviewAdjustHeroResult != null)
				{
					Do();
					m_processContext.EventOnPreviewAdjustHeroResult();
					Undo();
				}
			}
			else
			{
				Debug.LogErrorFormat("[PlaybackCtrl]PreviewResult AdjustHero at wrong stage:{0}", m_processContext.currentStage);
			}
		}

		public override string ToString()
		{
			return $"[cmd]AdjustHeroCommand, newBlueHeroCount={((newBlueHeros != null) ? newBlueHeros.Count : 0)}, newRedHeroCount={((newRedHeros != null) ? newRedHeros.Count : 0)}";
		}
	}

	private class BlueBanCommand(PeakArenaPlaybackProcess _1) : CommandBase(_1)
	{
		public long timestamp;

		public int blueNeedBanNum;

		public int currentStep;

		public int currentStepBanNum;

		public List<int> operand = new List<int>();

		public override void OnStart()
		{
			m_processContext.timer = ((currentStep == 0 && m_processContext.currentRound <= 1) ? (m_processContext.Time_BanPick + m_processContext.Time_BeginAdd) : m_processContext.Time_BanPick);
			m_processContext.m_currentBanPickStep = currentStep;
			m_processContext.currentStepBanNum = currentStepBanNum;
			m_processContext.currentStepPickNum = 0;
			m_processContext.blueCanBanHeroNum = blueNeedBanNum;
			m_processContext.ChangeStageTo(PeakArenaStage.BluePlayerBanHero);
		}

		public override bool Do()
		{
			m_processContext.ActionDone(PeakArenaStage.BluePlayerBanHero);
			for (int i = 0; i < operand.Count; i++)
			{
				if (!m_processContext.m_bluePlayer.banOpponent.Contains(operand.get_Item(i)))
				{
					m_processContext.m_bluePlayer.banOpponent.Add(operand.get_Item(i));
				}
			}
			return m_processContext.m_bluePlayer.banOpponent.Count == blueNeedBanNum;
		}

		public override bool Undo()
		{
			for (int i = 0; i < operand.Count; i++)
			{
				m_processContext.m_bluePlayer.banOpponent.Remove(operand.get_Item(i));
			}
			return m_processContext.m_bluePlayer.banOpponent.Count == blueNeedBanNum - currentStepBanNum;
		}

		public override void ShowResult()
		{
			base.ShowResult();
			if (m_processContext.EventOnShowBanResult != null)
			{
				m_processContext.EventOnShowBanResult(PeakArenaPlayerType.Blue, operand);
			}
		}

		public override string ToString()
		{
			return $"[cmd]BlueBanCommand,currentStep={currentStep},currentStepBanNum={currentStepBanNum},blueNeedBanNum={blueNeedBanNum},operandCount={operand.Count}";
		}
	}

	private class BluePickCommand(PeakArenaPlaybackProcess _1) : CommandBase(_1)
	{
		public long timestamp;

		public int blueNeedPickNum;

		public int currentStep;

		public int currentStepPickNum;

		public List<int> operand = new List<int>();

		public override void OnStart()
		{
			m_processContext.timer = ((currentStep == 0 && m_processContext.currentRound <= 1) ? (m_processContext.Time_BanPick + m_processContext.Time_BeginAdd) : m_processContext.Time_BanPick);
			m_processContext.m_currentBanPickStep = currentStep;
			m_processContext.currentStepBanNum = 0;
			m_processContext.currentStepPickNum = currentStepPickNum;
			m_processContext.blueNeedHeroNum = blueNeedPickNum;
			m_processContext.ChangeStageTo(PeakArenaStage.BluePlayerChooseHero);
		}

		public override bool Do()
		{
			m_processContext.ActionDone(PeakArenaStage.BluePlayerChooseHero);
			for (int i = 0; i < operand.Count; i++)
			{
				if (!m_processContext.m_bluePlayer.chooseHeros.Contains(operand.get_Item(i)))
				{
					m_processContext.m_bluePlayer.chooseHeros.Add(operand.get_Item(i));
				}
			}
			return m_processContext.m_bluePlayer.chooseHeros.Count == blueNeedPickNum;
		}

		public override bool Undo()
		{
			for (int i = 0; i < operand.Count; i++)
			{
				m_processContext.m_bluePlayer.chooseHeros.Remove(operand.get_Item(i));
			}
			return m_processContext.m_bluePlayer.chooseHeros.Count == blueNeedPickNum - currentStepPickNum;
		}

		public override void ShowResult()
		{
			base.ShowResult();
			if (m_processContext.EventOnShowPickResult != null)
			{
				m_processContext.EventOnShowPickResult(PeakArenaPlayerType.Blue, operand);
			}
		}

		public override string ToString()
		{
			return $"[cmd]BluePickCommand,currentStep={currentStep},currentStepPickNum={currentStepPickNum},blueNeedPickNum={blueNeedPickNum},operandCount={operand.Count}";
		}
	}

	private class RedBanCommand(PeakArenaPlaybackProcess _1) : CommandBase(_1)
	{
		public long timestamp;

		public int redNeedBanNum;

		public int currentStep;

		public int currentStepBanNum;

		public List<int> operand = new List<int>();

		public override void OnStart()
		{
			m_processContext.timer = ((currentStep == 0 && m_processContext.currentRound <= 1) ? (m_processContext.Time_BanPick + m_processContext.Time_BeginAdd) : m_processContext.Time_BanPick);
			m_processContext.m_currentBanPickStep = currentStep;
			m_processContext.currentStepBanNum = currentStepBanNum;
			m_processContext.currentStepPickNum = 0;
			m_processContext.redCanBanHeroNum = redNeedBanNum;
			m_processContext.ChangeStageTo(PeakArenaStage.RedPlayerBanHero);
		}

		public override bool Do()
		{
			m_processContext.ActionDone(PeakArenaStage.RedPlayerBanHero);
			for (int i = 0; i < operand.Count; i++)
			{
				if (!m_processContext.m_redPlayer.banOpponent.Contains(operand.get_Item(i)))
				{
					m_processContext.m_redPlayer.banOpponent.Add(operand.get_Item(i));
				}
			}
			return m_processContext.m_redPlayer.banOpponent.Count == redNeedBanNum;
		}

		public override bool Undo()
		{
			for (int i = 0; i < operand.Count; i++)
			{
				m_processContext.m_redPlayer.banOpponent.Remove(operand.get_Item(i));
			}
			return m_processContext.m_redPlayer.banOpponent.Count == redNeedBanNum - currentStepBanNum;
		}

		public override void ShowResult()
		{
			base.ShowResult();
			if (m_processContext.EventOnShowBanResult != null)
			{
				m_processContext.EventOnShowBanResult(PeakArenaPlayerType.Red, operand);
			}
		}

		public override string ToString()
		{
			return $"[cmd]RedBanCommand,currentStep={currentStep},currentStepBanNum={currentStepBanNum},redNeedBanNum={redNeedBanNum},operandCount={operand.Count}";
		}
	}

	private class RedPickCommand(PeakArenaPlaybackProcess _1) : CommandBase(_1)
	{
		public long timestamp;

		public int redNeedPickNum;

		public int currentStep;

		public int currentStepPickNum;

		public List<int> operand = new List<int>();

		public override void OnStart()
		{
			m_processContext.timer = ((currentStep == 0 && m_processContext.currentRound <= 1) ? (m_processContext.Time_BanPick + m_processContext.Time_BeginAdd) : m_processContext.Time_BanPick);
			m_processContext.m_currentBanPickStep = currentStep;
			m_processContext.currentStepBanNum = 0;
			m_processContext.currentStepPickNum = currentStepPickNum;
			m_processContext.redNeedHeroNum = redNeedPickNum;
			m_processContext.ChangeStageTo(PeakArenaStage.RedPlayerChooseHero);
		}

		public override bool Do()
		{
			m_processContext.ActionDone(PeakArenaStage.RedPlayerChooseHero);
			for (int i = 0; i < operand.Count; i++)
			{
				if (!m_processContext.m_redPlayer.chooseHeros.Contains(operand.get_Item(i)))
				{
					m_processContext.m_redPlayer.chooseHeros.Add(operand.get_Item(i));
				}
			}
			return m_processContext.m_redPlayer.chooseHeros.Count == redNeedPickNum;
		}

		public override bool Undo()
		{
			for (int i = 0; i < operand.Count; i++)
			{
				m_processContext.m_redPlayer.chooseHeros.Remove(operand.get_Item(i));
			}
			return m_processContext.m_redPlayer.chooseHeros.Count == redNeedPickNum - currentStepPickNum;
		}

		public override void ShowResult()
		{
			base.ShowResult();
			if (m_processContext.EventOnShowPickResult != null)
			{
				m_processContext.EventOnShowPickResult(PeakArenaPlayerType.Red, operand);
			}
		}

		public override string ToString()
		{
			return $"[cmd]RedPickCommand,currentStep={currentStep},currentStepPickNum={currentStepPickNum},redNeedPickNum={redNeedPickNum},operandCount={operand.Count}";
		}
	}

	private class BattleReadyCommand : CommandBase
	{
		public BattleReadyCommand(PeakArenaPlaybackProcess _1)
			: base(_1)
		{
		}

		public override void OnStart()
		{
			m_processContext.timer = m_processContext.Time_BattleReady;
			m_processContext.ChangeStageTo(PeakArenaStage.BattleReady);
		}

		public override bool Do()
		{
			m_processContext.ActionDone(PeakArenaStage.BattleReady);
			return true;
		}

		public override bool Undo()
		{
			return true;
		}

		public override string ToString()
		{
			return "[cmd]BattleReadyCommand";
		}
	}

	private float Time_DecideFirstHand = 2f;

	private float Time_AdjustHero = 3f;

	private float Time_BanPick = 3f;

	private float Time_BattleReady = 3f;

	private float Time_Spare = 10f;

	private float Time_BeginAdd = 20f;

	private BattleRecord m_battleRecord;

	private PeakArenaBanPickRecord m_record;

	private int m_currentCmdIdx;

	private List<CommandBase> m_commandQueue;

	private PeakArenaStage m_prevStage;

	private PeakArenaStage m_currentStage;

	public Action EventOnShowFirstHandResult;

	public Action EventOnShowAdjustHeroResult;

	public Action EventOnPreviewAdjustHeroResult;

	public Action<PeakArenaPlayerType, List<int>> EventOnShowBanResult;

	public Action<PeakArenaPlayerType, List<int>> EventOnShowPickResult;

	private int m_currentCmdIndex
	{
		get
		{
			return m_currentCmdIdx;
		}
		set
		{
			m_currentCmdIdx = value;
			HashSet<Type> filterCmdType = new HashSet<Type>
			{
				typeof(BluePickCommand),
				typeof(BlueBanCommand),
				typeof(RedPickCommand),
				typeof(RedBanCommand)
			};
			if (m_commandQueue != null && m_currentCmdIdx < m_commandQueue.Count && filterCmdType.Contains(m_commandQueue.get_Item(m_currentCmdIdx).GetType()))
			{
				int num = m_commandQueue.FindIndex((CommandBase commandBase) => filterCmdType.Contains(commandBase.GetType()));
				if (num >= 0 && m_currentCmdIdx >= num && m_currentCmdIdx - num < m_currentBanPickStep)
				{
					m_currentBanPickStep = m_currentCmdIdx - num;
				}
			}
		}
	}

	public BattleType BattleType => m_battleRecord.m_battleType;

	public override PeakArenaStage prevStage => m_prevStage;

	public override PeakArenaStage currentStage => m_currentStage;

	public bool Pausing => !isTimerOn;

	public float adjustHeroTime => Time_AdjustHero;

	private CommandBase currentCommand
	{
		get
		{
			if (m_currentCmdIndex < 0 || m_currentCmdIndex >= m_commandQueue.Count)
			{
				return null;
			}
			return m_commandQueue.get_Item(m_currentCmdIndex);
		}
	}

	public PeakArenaPlaybackProcess()
	{
		m_commandQueue = new List<CommandBase>();
		m_bluePlayer = new PeakArenaPlayerData();
		m_redPlayer = new PeakArenaPlayerData();
		Init();
	}

	private void Init()
	{
		isTimerOn = false;
		isActionDone = false;
		InitConfigParam();
	}

	private void InitConfigParam()
	{
		Time_DecideFirstHand = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_Time_DecideFirstHand);
		Time_AdjustHero = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_Time_AdjustHero);
		Time_BanPick = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_Time_BanPick);
	}

	public override void Clear()
	{
		m_bluePlayer.Clear();
		m_redPlayer.Clear();
	}

	public void LoadRecord(PeakArenaBanPickRecord _1)
	{
		Debug.Log("[PlaybackCtrl]load record.");
		m_record = _1;
		if (_1 != null)
		{
			battleSceneID = m_record.mapID;
			winRule = m_record.winRule;
			currentRound = 2;
		}
		else
		{
			Debug.LogError("[PlaybackCtrl]battle record == null.");
		}
		BuildCommands(_1, currentRound - 1);
		Start();
	}

	public void LoadRecord(BattleRecord _1)
	{
		Debug.Log("[PlaybackCtrl]load record.");
		m_battleRecord = _1;
		if (_1 == null)
		{
			Debug.LogError("[PlaybackCtrl]battle record == null.");
		}
		BuildCommands(_1);
		InitBanPickSteps();
		Start();
	}

	public void Start()
	{
		isTimerOn = true;
		OnStart();
		if (currentCommand != null)
		{
			currentCommand.OnStart();
		}
	}

	public void GoToEnd()
	{
		isTimerOn = false;
		GoFromZeroTo(m_commandQueue.Count - 1);
		OnEnd();
	}

	public void End()
	{
		isTimerOn = false;
		if (currentCommand != null)
		{
			currentCommand.Do();
		}
		OnEnd();
	}

	public void Pause()
	{
		isTimerOn = false;
	}

	public void Resume()
	{
		isTimerOn = true;
	}

	public bool HasPrev()
	{
		if (m_currentCmdIndex > 0)
		{
			return m_currentCmdIndex - 1 < m_commandQueue.Count;
		}
		return false;
	}

	public bool HasNext()
	{
		if (m_currentCmdIndex >= 0)
		{
			return m_currentCmdIndex + 1 < m_commandQueue.Count;
		}
		return false;
	}

	public void GoPrev()
	{
		if (HasPrev())
		{
			if (m_commandQueue.get_Item(--m_currentCmdIndex).Undo())
			{
				m_commandQueue.get_Item(m_currentCmdIndex).OnStart();
			}
			else
			{
				GoFromZeroTo(m_currentCmdIndex);
			}
		}
	}

	public void GoNext()
	{
		if (HasNext())
		{
			if (m_commandQueue.get_Item(m_currentCmdIndex++).Do())
			{
				m_commandQueue.get_Item(m_currentCmdIndex).OnStart();
			}
			else
			{
				GoFromZeroTo(m_currentCmdIndex);
			}
		}
	}

	public void GoFromZeroTo(int _1)
	{
		Debug.Log("[PlaybackCtrl]GoFromZeroTo cmdIndex " + _1);
		OnStart();
		if (_1 < m_commandQueue.Count)
		{
			while (m_currentCmdIndex < _1)
			{
				m_commandQueue.get_Item(m_currentCmdIndex++).Do();
			}
			m_commandQueue.get_Item(m_currentCmdIndex).OnStart();
		}
	}

	public void PreviewResult()
	{
		if (currentCommand != null)
		{
			currentCommand.PreviewResult();
		}
	}

	public void ResetTimer()
	{
		Time_BeginAdd = 0f;
		if (m_currentStage == PeakArenaStage.DecideFirstHand)
		{
			if (timer > Time_DecideFirstHand)
			{
				timer = Time_DecideFirstHand;
			}
		}
		else if ((m_currentStage == PeakArenaStage.BluePlayerBanHero || m_currentStage == PeakArenaStage.BluePlayerChooseHero || m_currentStage == PeakArenaStage.RedPlayerBanHero || m_currentStage == PeakArenaStage.RedPlayerChooseHero) && timer > Time_BanPick)
		{
			timer = Time_BanPick;
		}
	}

	public void Update(float _1)
	{
		TickTimer(_1, _1: true);
	}

	private void TickTimer(float _1, bool _1)
	{
		if (isTimerOn)
		{
			if (timer > _1)
			{
				timer -= _1;
			}
			else
			{
				timer = 0f;
				TimeOut(_1);
			}
			if (onTimerTick != null)
			{
				onTimerTick(currentStage);
			}
		}
	}

	private void TimeOut(bool _1)
	{
		if (_1 && onTimeOut != null)
		{
			onTimeOut(currentStage);
		}
		CommandBase commandBase = currentCommand;
		if (HasNext())
		{
			GoNext();
		}
		else
		{
			End();
		}
		commandBase?.ShowResult();
	}

	private void OnStart()
	{
		ChangeStageTo(PeakArenaStage.None);
		if (m_battleRecord == null)
		{
			Debug.LogError("[PlaybackCtrl]OnStart, m_battleRecord == null");
			return;
		}
		if (!(m_battleRecord.m_extraInfo is BattleRecordBanPickExtraInfo battleRecordBanPickExtraInfo))
		{
			Debug.LogError("[PlaybackCtrl]OnStart, BattleRecordBanPickExtraInfo == null");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		Battle4PeakArenaReplay battle4PeakArenaReplay = mainBattle as Battle4PeakArenaReplay;
		FormationPlayerInfo formationPlayerInfo = mainBattle?._0024UxC(ControllerId.ControllerId_AttackPlayer0);
		FormationPlayerInfo formationPlayerInfo2 = mainBattle?._0024UxC(ControllerId.ControllerId_DefendPlayer0);
		IClientGameSession clientGameSession = GameStaticVar.gamePlayer._0024QTd();
		GameSessionControllerInfo gameSessionControllerInfo = clientGameSession?._0024Ajd(formationPlayerInfo?.UserId)._0024cjd();
		if (formationPlayerInfo != null)
		{
			if (gameSessionControllerInfo?.ExtraInfo is RawPeakArenaExtraInfo rawPeakArenaExtraInfo)
			{
				formationPlayerInfo.AchieveTagIds = rawPeakArenaExtraInfo.AchieveTagIds;
			}
			else if (gameSessionControllerInfo?.ExtraInfo is RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo)
			{
				formationPlayerInfo.AchieveTagIds = rawPeakArenaLobbyExtraInfo.AchieveTagIds;
			}
		}
		GameSessionControllerInfo gameSessionControllerInfo2 = clientGameSession?._0024Ajd(formationPlayerInfo2?.UserId)._0024cjd();
		if (formationPlayerInfo2 != null)
		{
			if (gameSessionControllerInfo2?.ExtraInfo is RawPeakArenaExtraInfo rawPeakArenaExtraInfo2)
			{
				formationPlayerInfo2.AchieveTagIds = rawPeakArenaExtraInfo2.AchieveTagIds;
			}
			else if (gameSessionControllerInfo2?.ExtraInfo is RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo2)
			{
				formationPlayerInfo2.AchieveTagIds = rawPeakArenaLobbyExtraInfo2.AchieveTagIds;
			}
		}
		if (battle4PeakArenaReplay == null)
		{
			Debug.LogError("[PlaybackCtrl]battleBase as Battle4PeakArenaReplay == null");
		}
		m_bluePlayer.Clear();
		m_bluePlayer.playerId = ((formationPlayerInfo != null) ? formationPlayerInfo.UserId : "blue");
		m_bluePlayer.playerInfo = formationPlayerInfo;
		m_bluePlayer.winNum = ((battle4PeakArenaReplay != null && battle4PeakArenaReplay._0024sXA()) ? battle4PeakArenaReplay._0024dzA(ControllerId.ControllerId_AttackPlayer0) : 0);
		if (battleRecordBanPickExtraInfo.m_playerCharInfos.TryGetValue(ControllerId.ControllerId_AttackPlayer0, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				BanPickSimpleCharInfo banPickSimpleCharInfo = value.get_Item(i);
				PeakArenaHeroData peakArenaHeroData = new PeakArenaHeroData(banPickSimpleCharInfo.m_charId, banPickSimpleCharInfo.m_charType == CharInstanceInfoType.CharInstanceInfoType_PrepareBox, banPickSimpleCharInfo.m_charType == CharInstanceInfoType.CharInstanceInfoType_PublicBox);
				peakArenaHeroData.charInfo = new CharInstanceInfo
				{
					m_charId = banPickSimpleCharInfo.m_charId,
					m_star = banPickSimpleCharInfo.m_star,
					m_level = banPickSimpleCharInfo.m_level,
					m_currentSkin = banPickSimpleCharInfo.m_currentSkin
				};
				m_bluePlayer.allHeroDic.set_Item(peakArenaHeroData.heroHashKey, peakArenaHeroData);
				if (!peakArenaHeroData.isSpare)
				{
					m_bluePlayer.presentHeros.Add(peakArenaHeroData);
				}
			}
		}
		m_redPlayer.Clear();
		m_redPlayer.playerId = ((formationPlayerInfo2 != null) ? formationPlayerInfo2.UserId : "red");
		m_redPlayer.playerInfo = formationPlayerInfo2;
		m_redPlayer.winNum = ((battle4PeakArenaReplay != null && battle4PeakArenaReplay._0024sXA()) ? battle4PeakArenaReplay._0024dzA(ControllerId.ControllerId_DefendPlayer0) : 0);
		if (battleRecordBanPickExtraInfo.m_playerCharInfos.TryGetValue(ControllerId.ControllerId_DefendPlayer0, out var value2))
		{
			for (int j = 0; j < value2.Count; j++)
			{
				BanPickSimpleCharInfo banPickSimpleCharInfo2 = value2.get_Item(j);
				PeakArenaHeroData peakArenaHeroData2 = new PeakArenaHeroData(banPickSimpleCharInfo2.m_charId, banPickSimpleCharInfo2.m_charType == CharInstanceInfoType.CharInstanceInfoType_PrepareBox, banPickSimpleCharInfo2.m_charType == CharInstanceInfoType.CharInstanceInfoType_PublicBox);
				peakArenaHeroData2.charInfo = new CharInstanceInfo
				{
					m_charId = banPickSimpleCharInfo2.m_charId,
					m_star = banPickSimpleCharInfo2.m_star,
					m_level = banPickSimpleCharInfo2.m_level,
					m_currentSkin = banPickSimpleCharInfo2.m_currentSkin
				};
				m_redPlayer.allHeroDic.set_Item(peakArenaHeroData2.heroHashKey, peakArenaHeroData2);
				if (!peakArenaHeroData2.isSpare)
				{
					m_redPlayer.presentHeros.Add(peakArenaHeroData2);
				}
			}
		}
		string text = ((mainBattle != null) ? mainBattle._0024VXA() : string.Empty);
		Debug.Log("[PlaybackCtrl]FirstHandInBattle=" + text);
		firstHandPlayer = ((!(text == m_bluePlayer.playerId)) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		Debug.Log($"[PlaybackCtrl]blue={m_bluePlayer.playerId},red={m_redPlayer.playerId},firstHand={firstHandPlayer},blueWin={m_bluePlayer.winNum},redWin={m_redPlayer.winNum},blueHeroCount={m_bluePlayer.allHeroDic.Count},redHeroCount={m_redPlayer.allHeroDic.Count}");
		if (m_bluePlayer.playerId == Singleton<PeakArenaManager>.Instance.userId)
		{
			myRole = PeakArenaRoleType.Blue;
		}
		else if (m_redPlayer.playerId == Singleton<PeakArenaManager>.Instance.userId)
		{
			myRole = PeakArenaRoleType.Red;
		}
		else
		{
			myRole = PeakArenaRoleType.Audience;
		}
		if (winRule == PeakArenaWinRule.ThreeRound && currentRound > 1)
		{
			string text2 = ((mainBattle != null) ? mainBattle._0024gxC() : string.Empty);
			if (m_bluePlayer.playerId == text2)
			{
				whoDecideFirstHand = PeakArenaPlayerType.Blue;
			}
			else if (m_redPlayer.playerId == text2)
			{
				whoDecideFirstHand = PeakArenaPlayerType.Red;
			}
			else
			{
				Debug.LogErrorFormat("[PlaybackCtrl]先后手行动方出错，ServerActionUserId={0}", text2);
				whoDecideFirstHand = (PeakArenaPlayerType)(-1);
			}
		}
		else
		{
			whoDecideFirstHand = (PeakArenaPlayerType)(-1);
		}
		Debug.Log($"[PlaybackCtrl]winRule={winRule},round={currentRound},whoDecideFirstHand={whoDecideFirstHand},myRole={myRole}");
		blueNeedHeroNum = 0;
		blueCanBanHeroNum = 0;
		redNeedHeroNum = 0;
		redCanBanHeroNum = 0;
		currentStepBanNum = 0;
		currentStepPickNum = 0;
		m_currentBanPickStep = -1;
		isActionDone = false;
		timer = 0f;
		spareTimer = 0f;
		m_currentCmdIndex = 0;
	}

	private void OnEnd()
	{
		Debug.Log("[PlaybackCtrl]OnEnd");
		timer = 0f;
		spareTimer = 0f;
		m_currentCmdIndex = m_commandQueue.Count;
		ChangeStageTo(PeakArenaStage.Battling);
	}

	private void ChangeStageTo(PeakArenaStage _1)
	{
		Debug.Log("[PlaybackCtrl]切换阶段至：" + _1);
		isActionDone = false;
		m_prevStage = currentStage;
		m_currentStage = _1;
		if (onStageChangeTo != null)
		{
			onStageChangeTo(_1);
		}
	}

	private void ActionDone(PeakArenaStage _1)
	{
		if (_1 == currentStage)
		{
			isActionDone = true;
			if (onLocalActionDone != null)
			{
				onLocalActionDone(_1);
			}
		}
		Debug.Log($"[PlaybackCtrl]行动完成：{_1}, currentStage={currentStage}, isDone={isActionDone}");
	}

	private FormationPlayerInfo GetFormationPlayerInfo(ControllerId _1)
	{
		if (m_battleRecord != null)
		{
			foreach (PlayerTeamBattleFormationInfo playerFormation in m_battleRecord.m_playerFormationList)
			{
				if (playerFormation.m_controllerId == _1)
				{
					return playerFormation.m_playerInfo;
				}
			}
		}
		return null;
	}

	private long GetHeroHashKey(Dictionary<ControllerId, List<BanPickSimpleCharInfo>> _1, ControllerId _1, int _1)
	{
		if (_1 == null)
		{
			return PeakArenaHeroData.GetHeroHashKey(_1, _1: false);
		}
		if (_1.TryGetValue(_1, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).m_charId == _1)
				{
					return PeakArenaHeroData.GetHeroHashKey(_1, value.get_Item(i).m_charType == CharInstanceInfoType.CharInstanceInfoType_PublicBox);
				}
			}
		}
		return PeakArenaHeroData.GetHeroHashKey(_1, _1: false);
	}

	private void BuildCommands(PeakArenaBanPickRecord _1, int _1 = 0)
	{
		m_commandQueue.Clear();
		if (_1 == null || _1.rounds == null || _1.rounds.Length <= _1 || _1 < 0 || _1.rounds[_1] == null || _1.rounds[_1].instructions == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = -1;
		AdjustHeroCommand adjustHeroCommand = null;
		PeakArenaBanPickRecord.Instruction[] instructions = _1.rounds[_1].instructions;
		for (int i = 0; i < instructions.Length; i++)
		{
			PeakArenaBanPickRecord.Instruction instruction = instructions[i];
			if (instruction.opcode == "DF")
			{
				DecideFirstHandCommand decideFirstHandCommand = new DecideFirstHandCommand(this);
				decideFirstHandCommand.resultFirstHandPlayer = ((instruction.GetOperandInt(0) != 0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
				m_commandQueue.Add(decideFirstHandCommand);
			}
			else if (instruction.opcode == "BA")
			{
				AdjustHeroCommand adjustHeroCommand2 = ((adjustHeroCommand == null) ? new AdjustHeroCommand(this) : adjustHeroCommand);
				if (instruction.operands != null && instruction.operands.Length == PeakArenaDefine.TeamHeroNum)
				{
					adjustHeroCommand2.newBlueHeros = new List<long>(instruction.operands);
				}
				if (adjustHeroCommand == null)
				{
					m_commandQueue.Add(adjustHeroCommand2);
				}
				adjustHeroCommand = adjustHeroCommand2;
			}
			else if (instruction.opcode == "RA")
			{
				AdjustHeroCommand adjustHeroCommand3 = ((adjustHeroCommand == null) ? new AdjustHeroCommand(this) : adjustHeroCommand);
				if (instruction.operands != null && instruction.operands.Length == PeakArenaDefine.TeamHeroNum)
				{
					adjustHeroCommand3.newRedHeros = new List<long>(instruction.operands);
				}
				if (adjustHeroCommand == null)
				{
					m_commandQueue.Add(adjustHeroCommand3);
				}
				adjustHeroCommand = adjustHeroCommand3;
			}
			else if (instruction.opcode == "BB")
			{
				BlueBanCommand blueBanCommand = new BlueBanCommand(this);
				int num6 = ((instruction.operands != null) ? instruction.operands.Length : 0);
				num5++;
				num += num6;
				blueBanCommand.currentStep = num5;
				blueBanCommand.currentStepBanNum = num6;
				blueBanCommand.blueNeedBanNum = num;
				blueBanCommand.operand.Clear();
				if (num6 > 0)
				{
					for (int j = 0; j < instruction.operands.Length; j++)
					{
						blueBanCommand.operand.Add((int)instruction.operands[j]);
					}
				}
				m_commandQueue.Add(blueBanCommand);
			}
			else if (instruction.opcode == "BP")
			{
				BluePickCommand bluePickCommand = new BluePickCommand(this);
				int num7 = ((instruction.operands != null) ? instruction.operands.Length : 0);
				num5++;
				num2 += num7;
				bluePickCommand.currentStep = num5;
				bluePickCommand.currentStepPickNum = num7;
				bluePickCommand.blueNeedPickNum = num2;
				bluePickCommand.operand.Clear();
				if (num7 > 0)
				{
					for (int k = 0; k < instruction.operands.Length; k++)
					{
						bluePickCommand.operand.Add((int)instruction.operands[k]);
					}
				}
				m_commandQueue.Add(bluePickCommand);
			}
			else if (instruction.opcode == "RB")
			{
				RedBanCommand redBanCommand = new RedBanCommand(this);
				int num8 = ((instruction.operands != null) ? instruction.operands.Length : 0);
				num5++;
				num3 += num8;
				redBanCommand.currentStep = num5;
				redBanCommand.currentStepBanNum = num8;
				redBanCommand.redNeedBanNum = num3;
				redBanCommand.operand.Clear();
				if (num8 > 0)
				{
					for (int l = 0; l < instruction.operands.Length; l++)
					{
						redBanCommand.operand.Add((int)instruction.operands[l]);
					}
				}
				m_commandQueue.Add(redBanCommand);
			}
			else
			{
				if (!(instruction.opcode == "RP"))
				{
					continue;
				}
				RedPickCommand redPickCommand = new RedPickCommand(this);
				int num9 = ((instruction.operands != null) ? instruction.operands.Length : 0);
				num5++;
				num4 += num9;
				redPickCommand.currentStep = num5;
				redPickCommand.currentStepPickNum = num9;
				redPickCommand.redNeedPickNum = num4;
				redPickCommand.operand.Clear();
				if (num9 > 0)
				{
					for (int m = 0; m < instruction.operands.Length; m++)
					{
						redPickCommand.operand.Add((int)instruction.operands[m]);
					}
				}
				m_commandQueue.Add(redPickCommand);
			}
		}
		m_commandQueue.Add(new BattleReadyCommand(this));
		Debug.Log($"Build commands over, cmd count={m_commandQueue.Count},cmds:");
		for (int n = 0; n < m_commandQueue.Count; n++)
		{
			Debug.Log($"{n}. {m_commandQueue.get_Item(n)}");
		}
	}

	private void BuildCommands(BattleRecord _1)
	{
		m_commandQueue.Clear();
		if (_1 == null || !(m_battleRecord.m_extraInfo is BattleRecordBanPickExtraInfo { m_banPickCmdList: not null } battleRecordBanPickExtraInfo) || battleRecordBanPickExtraInfo.m_banPickCmdList.Count < 1)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = -1;
		AdjustHeroCommand adjustHeroCommand = null;
		for (int i = 0; i < battleRecordBanPickExtraInfo.m_banPickCmdList.Count; i++)
		{
			BanPickCmd banPickCmd = battleRecordBanPickExtraInfo.m_banPickCmdList.get_Item(i);
			if (banPickCmd.m_cmdType == BanPickCmdType.SetFirstAction)
			{
				bool flag = banPickCmd.m_paramList.Count > 0 && banPickCmd.m_paramList.get_Item(0) != 0;
				bool flag2 = ((banPickCmd.m_controllerId == ControllerId.ControllerId_AttackPlayer0) & flag) || (banPickCmd.m_controllerId == ControllerId.ControllerId_DefendPlayer0 && !flag);
				DecideFirstHandCommand decideFirstHandCommand = new DecideFirstHandCommand(this);
				decideFirstHandCommand.resultFirstHandPlayer = ((!flag2) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
				m_commandQueue.Add(decideFirstHandCommand);
			}
			else if (banPickCmd.m_cmdType == BanPickCmdType.UpdatePrepareTeam)
			{
				if (adjustHeroCommand == null)
				{
					adjustHeroCommand = new AdjustHeroCommand(this);
					m_commandQueue.Add(adjustHeroCommand);
				}
				if (banPickCmd.m_controllerId == ControllerId.ControllerId_AttackPlayer0)
				{
					adjustHeroCommand.newBlueHeros = new List<long>(banPickCmd.m_paramList.Count);
					for (int j = 0; j < banPickCmd.m_paramList.Count; j++)
					{
						adjustHeroCommand.newBlueHeros.Add(GetHeroHashKey(battleRecordBanPickExtraInfo.m_playerCharInfos, ControllerId.ControllerId_AttackPlayer0, banPickCmd.m_paramList.get_Item(j)));
					}
				}
				else if (banPickCmd.m_controllerId == ControllerId.ControllerId_DefendPlayer0)
				{
					adjustHeroCommand.newRedHeros = new List<long>(banPickCmd.m_paramList.Count);
					for (int k = 0; k < banPickCmd.m_paramList.Count; k++)
					{
						adjustHeroCommand.newRedHeros.Add(GetHeroHashKey(battleRecordBanPickExtraInfo.m_playerCharInfos, ControllerId.ControllerId_DefendPlayer0, banPickCmd.m_paramList.get_Item(k)));
					}
				}
				else
				{
					Debug.LogErrorFormat("[PlaybackCtrl]BuildCommands, 未知操作者：{0}", banPickCmd.m_controllerId);
				}
			}
			else if (banPickCmd.m_cmdType == BanPickCmdType.BanPick)
			{
				if (banPickCmd.m_paramList.Count > 0)
				{
					if (banPickCmd.m_controllerId == ControllerId.ControllerId_AttackPlayer0)
					{
						if (banPickCmd.m_paramList.get_Item(0) == 0)
						{
							BlueBanCommand blueBanCommand = new BlueBanCommand(this);
							int num6 = banPickCmd.m_paramList.Count - 1;
							num5++;
							num += num6;
							blueBanCommand.currentStep = num5;
							blueBanCommand.currentStepBanNum = num6;
							blueBanCommand.blueNeedBanNum = num;
							blueBanCommand.operand.Clear();
							for (int l = 1; l < banPickCmd.m_paramList.Count; l++)
							{
								blueBanCommand.operand.Add(banPickCmd.m_paramList.get_Item(l));
							}
							m_commandQueue.Add(blueBanCommand);
						}
						else if (banPickCmd.m_paramList.get_Item(0) == 1)
						{
							BluePickCommand bluePickCommand = new BluePickCommand(this);
							int num7 = banPickCmd.m_paramList.Count - 1;
							num5++;
							num2 += num7;
							bluePickCommand.currentStep = num5;
							bluePickCommand.currentStepPickNum = num7;
							bluePickCommand.blueNeedPickNum = num2;
							bluePickCommand.operand.Clear();
							for (int m = 1; m < banPickCmd.m_paramList.Count; m++)
							{
								bluePickCommand.operand.Add(banPickCmd.m_paramList.get_Item(m));
							}
							m_commandQueue.Add(bluePickCommand);
						}
						else
						{
							Debug.LogErrorFormat("[PlaybackCtrl]BuildCommands, 未知BanPick操作：{0}", banPickCmd.m_paramList.get_Item(0));
						}
					}
					else if (banPickCmd.m_controllerId == ControllerId.ControllerId_DefendPlayer0)
					{
						if (banPickCmd.m_paramList.get_Item(0) == 0)
						{
							RedBanCommand redBanCommand = new RedBanCommand(this);
							int num8 = banPickCmd.m_paramList.Count - 1;
							num5++;
							num3 += num8;
							redBanCommand.currentStep = num5;
							redBanCommand.currentStepBanNum = num8;
							redBanCommand.redNeedBanNum = num3;
							redBanCommand.operand.Clear();
							for (int n = 1; n < banPickCmd.m_paramList.Count; n++)
							{
								redBanCommand.operand.Add(banPickCmd.m_paramList.get_Item(n));
							}
							m_commandQueue.Add(redBanCommand);
						}
						else if (banPickCmd.m_paramList.get_Item(0) == 1)
						{
							RedPickCommand redPickCommand = new RedPickCommand(this);
							int num9 = banPickCmd.m_paramList.Count - 1;
							num5++;
							num4 += num9;
							redPickCommand.currentStep = num5;
							redPickCommand.currentStepPickNum = num9;
							redPickCommand.redNeedPickNum = num4;
							redPickCommand.operand.Clear();
							for (int num10 = 1; num10 < banPickCmd.m_paramList.Count; num10++)
							{
								redPickCommand.operand.Add(banPickCmd.m_paramList.get_Item(num10));
							}
							m_commandQueue.Add(redPickCommand);
						}
						else
						{
							Debug.LogErrorFormat("[PlaybackCtrl]BuildCommands, 未知BanPick操作：{0}", banPickCmd.m_paramList.get_Item(0));
						}
					}
					else
					{
						Debug.LogErrorFormat("[PlaybackCtrl]BuildCommands, 未知操作者：{0}", banPickCmd.m_controllerId);
					}
				}
				else
				{
					Debug.LogError("[PlaybackCtrl]BuildCommands, bp 指令 m_paramList 为空");
				}
			}
			else
			{
				Debug.LogErrorFormat("[PlaybackCtrl]BuildCommands, 未知指令类型：{0}", banPickCmd.m_cmdType);
			}
		}
		m_commandQueue.Add(new BattleReadyCommand(this));
		Debug.Log($"Build commands over, cmd count={m_commandQueue.Count},cmds:");
		for (int num11 = 0; num11 < m_commandQueue.Count; num11++)
		{
			Debug.Log($"{num11}. {m_commandQueue.get_Item(num11)}");
		}
	}

	private void InitBanPickSteps()
	{
		HashSet<Type> filterCmdType = new HashSet<Type>
		{
			typeof(BluePickCommand),
			typeof(BlueBanCommand),
			typeof(RedPickCommand),
			typeof(RedBanCommand)
		};
		List<CommandBase> list = m_commandQueue.Where((CommandBase commandBase) => filterCmdType.Contains(commandBase.GetType())).ToList();
		PeakArenaPlayerType firstHand = ((!(list.get_Item(0).GetType() == typeof(BluePickCommand)) && !(list.get_Item(0).GetType() == typeof(BlueBanCommand))) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		m_banPickSteps = list.Select((CommandBase commandBase) =>
		{
			PeakArenaBanPickData result = default;
			switch (commandBase.GetType().ToString())
			{
			case "BluePickCommand":
				if (commandBase is BluePickCommand bluePickCommand)
				{
					result = new PeakArenaBanPickData(firstHand == PeakArenaPlayerType.Blue, _1: true, bluePickCommand.blueNeedPickNum);
				}
				break;
			case "BlueBanCommand":
				if (commandBase is BlueBanCommand blueBanCommand)
				{
					result = new PeakArenaBanPickData(firstHand == PeakArenaPlayerType.Blue, _1: false, blueBanCommand.blueNeedBanNum);
				}
				break;
			case "RedPickCommand":
				if (commandBase is RedPickCommand redPickCommand)
				{
					result = new PeakArenaBanPickData(firstHand != PeakArenaPlayerType.Blue, _1: true, redPickCommand.redNeedPickNum);
				}
				break;
			case "RedBanCommand":
				if (commandBase is RedBanCommand redBanCommand)
				{
					result = new PeakArenaBanPickData(firstHand != PeakArenaPlayerType.Blue, _1: false, redBanCommand.redNeedBanNum);
				}
				break;
			}
			return result;
		}).ToArray();
	}
}
