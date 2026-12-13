using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.Battle;

public abstract class BattleResultBase
{
	protected BattleResultDataCollection m_collection;

	protected BattleRecord m_record;

	protected Action<bool> m_actionOnRetry;

	protected bool m_needShowBattleResult;

	protected bool m_hasHandledResult;

	protected UITaskBase m_uiTask;

	protected Dictionary<string, object> m_battleEndStepParamMap = new Dictionary<string, object>();

	protected EReturnTarget m_returnTarget;

	protected virtual bool canRetry => false;

	protected virtual bool needShowResult
	{
		get
		{
			if (m_needShowBattleResult)
			{
				if (!BattleHelper._0024iUb())
				{
					if (m_record.m_isGiveUp)
					{
						return m_record.m_battleState == 5;
					}
					return true;
				}
				return true;
			}
			return false;
		}
	}

	protected virtual bool needHandleErrorCode => true;

	public virtual bool isWin
	{
		get
		{
			if (m_collection != null)
			{
				return m_collection.isWin;
			}
			return false;
		}
	}

	private bool IsNeedShowPeakArenaResult
	{
		get
		{
			if ((m_collection.battleType == BattleType.BattleType_PeakArena || m_collection.battleType == BattleType.BattleType_PeakArenaPlus || m_collection.battleType == BattleType.BattleType_PeakArenaOldWorld) && !BattleStaticVar.isSpectator)
			{
				return !m_collection.peakArenaResultFeatureData.peakArenaTeamDisplayActors.IsNullOrEmpty();
			}
			return false;
		}
	}

	private bool IsNeedShowBotGameResult
	{
		get
		{
			if ((m_collection.battleType == BattleType.BattleType_BotGame || m_collection.battleType == BattleType.BattleType_BotGameOldWorld) && m_collection.botGameBattleResultContext != null)
			{
				return m_collection.botGameBattleResultContext.IsValid;
			}
			return false;
		}
	}

	public void Init()
	{
		OnInit();
	}

	public void StartResult(BattleRecord _1, BattleResultDataCollection _1, bool _1)
	{
		m_record = _1;
		m_hasHandledResult = false;
		m_collection = _1;
		m_needShowBattleResult = _1;
		m_collection.isWinBefore = IsLevelCompleted();
		m_collection.needShowRetry = canRetry;
		m_collection.CollectFromRecord(m_record);
		m_collection.CollectFromBattle();
		m_returnTarget = m_collection.returnTarget;
		OnStartResult();
	}

	private void HandleWin()
	{
		LoadingUITask.StopLoadingUITask(OnHandleWin);
	}

	private void HandleLose()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			Singleton<BattleManager>.Instance.IsActiveContinuousBattle = false;
		}
		LoadingUITask.StopLoadingUITask(OnHandleLose);
	}

	protected void HandleReturn()
	{
		OnHandleReturn();
	}

	protected virtual void HandleResult()
	{
		if (m_hasHandledResult)
		{
			return;
		}
		m_hasHandledResult = true;
		m_collection.CollectTreasureBoxCount();
		m_collection.AddGoldItem();
		MonoSingleton<TimelineManager>.Instance.StopTimeline();
		if (Singleton<BattleManager>.HasInstance && !Singleton<BattleManager>.Instance.needResultAfterPostStart)
		{
			LoadingUITask.StopLoadingUITask();
		}
		if (Singleton<BattleModeHandler>.HasInstance)
		{
			Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
			Singleton<BattleModeHandler>.Instance.ResumeActorMaterial2Default();
		}
		CollectBattleEndStepParam();
		if (m_collection.result != 0 && needHandleErrorCode)
		{
			CommonUtility.ShowErrorCodeMessageBox(m_collection.result, () =>
			{
				if (m_collection.result == 1037)
				{
					BattleLocalManager.Instance.DelFromLocal();
					GameManager.Instance.StartCorutine(GameManager.Instance.UploadClientLogFile(null));
					m_battleEndStepParamMap.Add("needRelogin", true);
					HandleReturn();
				}
				else if (m_collection.result == 1061)
				{
					Singleton<BattleManager>.DestroyInstance();
					LoginUITask.ReturnToLoginAndSwitchUser();
				}
				else if (Singleton<GuideManager>.Instance.isGuiding)
				{
					BattleLocalManager.Instance.DelFromLocal();
					Singleton<BattleManager>.DestroyInstance();
					LoginUITask.ReturnToLoginAndSwitchUser();
				}
				else
				{
					BattleLocalManager.Instance.DelFromLocal();
					HandleReturn();
				}
			});
			return;
		}
		if (m_collection.GetIntParam("uploadLog", out var ) &&  == -110)
		{
			BattleLocalManager.Instance.DelFromLocal();
			GameManager.Instance.StartCorutine(GameManager.Instance.UploadClientLogFile(null));
			HandleReturn();
			return;
		}
		OnFinalized();
		Singleton<EventManager>.Instance._0024sNb(EventID.BattleMessage_BattleEnded, m_collection);
		bool needShowBattleResultWin = m_collection.needShowBattleResultWin;
		if (needShowResult)
		{
			if (m_collection.isWin)
			{
				if (needShowBattleResultWin)
				{
					HandleWin();
				}
				else
				{
					HandleReturn();
				}
			}
			else
			{
				HandleLose();
			}
		}
		else
		{
			HandleReturn();
		}
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnFinalized()
	{
		BattleLocalManager.Instance.DelFromLocal();
	}

	protected virtual void OnHandleWin()
	{
		m_uiTask = BattleResultUITask.Show(m_collection, OnHandleReturn, this);
	}

	protected virtual void OnHandleLose()
	{
		m_uiTask = BattleResultUITask.Show(m_collection, OnHandleReturn, this);
	}

	protected virtual void OnLoadingEndAction()
	{
		if (m_uiTask != null)
		{
			m_uiTask.Stop();
		}
		if (IsNeedShowPeakArenaResult)
		{
			BattleResultDataCollection collection = m_collection;
			Singleton<BattleManager>.DestroyInstance();
			if (collection.peakArenaResultFeatureData.peakArenaMvpInfo == null)
			{
				PeakArenaTeamShowUITask.StartTask(collection);
			}
			else
			{
				PeakArenaMvpResultUITask.StartTask(collection);
			}
		}
		else if (IsNeedShowBotGameResult)
		{
			BattleResultDataCollection collection2 = m_collection;
			Singleton<BattleManager>.DestroyInstance();
			BotGameTeamShowUITask.StartTask(collection2);
		}
		else if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.BattleReturn(m_returnTarget);
		}
	}

	protected virtual void OnHandleReturn()
	{
		BattleStaticVar.achievementBattleSceneId = 0;
		if (BattleStaticVar.CultivationCharId > 0)
		{
			m_battleEndStepParamMap.set_Item("c_id", (object)BattleStaticVar.CultivationCharId);
		}
		Singleton<HappeningManager>.Instance.RecordBattleEndStep(BattleStaticVar.battleType, m_battleEndStepParamMap, isWin);
		BattleStaticVar.CultivationCharId = 0;
		LoadingType loadingType = LoadingType.Normal;
		if (Singleton<HappeningManager>.Instance.TopAction is WorldMapStepActionPlayVideo || IsNeedShowPeakArenaResult || IsNeedShowBotGameResult)
		{
			loadingType = LoadingType.Black;
		}
		LoadingUITask.StartLoadingUITask(loadingType, OnLoadingEndAction);
	}

	protected virtual bool IsLevelCompleted()
	{
		return true;
	}

	protected virtual void OnStartResult()
	{
	}

	protected virtual void CollectBattleEndStepParam()
	{
	}
}
