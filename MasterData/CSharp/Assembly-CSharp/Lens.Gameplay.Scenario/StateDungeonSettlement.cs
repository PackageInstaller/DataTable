using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Scenario;

public class StateDungeonSettlement : StateBase
{
	private bool _isFightSuccess;

	private bool _isSweep;

	private bool _sweepExitRequired;

	private bool _sweepExitRequested;

	private uint _trialId;

	private uint _activityId;

	private int _dungeonId;

	private int _score;

	private int _star;

	private int _storyIndexBeforeSettlement;

	private bool isRequestOngoing;

	private List<ScenarioBattleSuccessAttrData> m_AttrList;

	public override void OnEnter()
	{
	}

	public override void OnEnter(VarList varList)
	{
		base.OnEnter(varList);
		_isFightSuccess = varList.GetBool(0);
		_isSweep = varList.GetBool(1);
		if (_isSweep)
		{
			SweepHandle();
			return;
		}
		InitSettlementData();
		RegisterFlowEvent();
		UIManager.Close<PageScenarioFightMain>();
		if (_isFightSuccess)
		{
			_storyIndexBeforeSettlement = 0;
			PlayStoryBeforeSettlementPopup();
		}
		else
		{
			PlayStoryAfterSettlementPopup();
		}
	}

	public override void OnExit()
	{
		UnregisterFlowEvent();
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnSweepExitCutWorldStart);
		if (_isSweep)
		{
			if (runtimeData.ActivityID == 60002)
			{
				AzurWorld.scenarioManager.ScenarioStage.SetVisible(visible: true);
			}
			UIManager.Close<PageScenarioBattleSuccess>();
			UIManager.CloseCutin();
			if (_sweepExitRequired)
			{
				SendSweepExitRequest();
			}
		}
		_sweepExitRequired = false;
		_sweepExitRequested = false;
		_isSweep = false;
		_isFightSuccess = false;
		_trialId = 0u;
		_activityId = 0u;
		_dungeonId = 0;
		_score = 0;
		_star = 0;
	}

	private void InitSettlementData()
	{
		_trialId = (uint)AzurWorld.scenarioManager.RuntimeData.GetCurTrialID();
		_activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		_dungeonId = AzurWorld.culTrialMgr.dungeonId;
		_score = AzurWorld.culTrialMgr.GetSettlementScore();
		_star = AzurWorld.culTrialMgr.GetSettlementStar();
	}

	private void RegisterFlowEvent()
	{
		if (!_isSweep)
		{
			AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.FightCharacterDeath, ShowFailUI);
			GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnExitDungeonComplete);
			GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnExitDungeonComplete);
		}
	}

	private void UnregisterFlowEvent()
	{
		if (!_isSweep)
		{
			AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.FightCharacterDeath, ShowFailUI);
			GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnExitDungeonComplete);
			GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnExitDungeonComplete);
		}
	}

	private void PlayStoryBeforeSettlementPopup(bool arg1, StoryRealEndCallbackParam param)
	{
		PlayStoryBeforeSettlementPopup();
	}

	private void PlayStoryBeforeSettlementPopup()
	{
		TDGameEventsCulTrial data = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(AzurWorld.scenarioManager.RuntimeData.GetCurTrialID());
		if (data != null && _storyIndexBeforeSettlement < data.waveEndStory.Count)
		{
			AzurWorld.StoryMgr.PlayStory(data.waveEndStory.get_Item(_storyIndexBeforeSettlement++), PlayStoryBeforeSettlementPopup);
		}
		else
		{
			ShowSettlementPopup();
		}
	}

	private void ShowSettlementPopup()
	{
		SettlementCompletedData settlementCompletedData = ClassManager.Get<SettlementCompletedData>();
		settlementCompletedData.EndTime = 2f;
		settlementCompletedData.OnClose = PlayStoryAfterSettlementPopup;
		UIManager.Open<PageSettlementCompleted>(settlementCompletedData);
	}

	private void PlayStoryAfterSettlementPopup()
	{
		TDGameEventsCulTrial data = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(AzurWorld.scenarioManager.RuntimeData.GetCurTrialID());
		UIManager.BackToRoot();
		if (data != null && data.battleEndStory.Count == 4)
		{
			int curTrialStar = AzurWorld.scenarioManager.RuntimeData.GetCurTrialStar();
			curTrialStar = ((curTrialStar != 0) ? (Mathf.Clamp(curTrialStar, 1, 3) - 1) : 3);
			if (data.battleEndStory.get_Item(curTrialStar) > 0)
			{
				AzurWorld.scenarioManager.ScenarioStory.PlayStory(data.battleEndStory.get_Item(curTrialStar), ShowDungeonSettlementUI);
			}
			else
			{
				ShowDungeonSettlementUI();
			}
		}
		else
		{
			ShowDungeonSettlementUI();
		}
	}

	private void ShowDungeonSettlementUI()
	{
		if (!_isSweep)
		{
			UIManager.Close<PageMainCity>();
			if (_isFightSuccess)
			{
				ShowSuccessUI();
			}
			else
			{
				ShowFailUI();
			}
		}
	}

	private void ShowFailUI(EScenarioEvent id, VarList args)
	{
		ShowFailUI();
	}

	private void ShowFailUI()
	{
		ScenarioBattleFailData scenarioBattleFailData = ClassManager.Get<ScenarioBattleFailData>();
		scenarioBattleFailData.Score = _score;
		scenarioBattleFailData.Star = _star;
		scenarioBattleFailData.DungeonId = _dungeonId;
		scenarioBattleFailData.QuitAction = OnClickExitFailed;
		scenarioBattleFailData.RestartAction = OnClickRestart;
		OpenFailPage(scenarioBattleFailData);
	}

	private void ShowSuccessUI()
	{
		ScenarioBattleSuccessData scenarioBattleSuccessData = ClassManager.Get<ScenarioBattleSuccessData>();
		scenarioBattleSuccessData.Score = _score;
		scenarioBattleSuccessData.Star = _star;
		scenarioBattleSuccessData.DungeonId = _dungeonId;
		scenarioBattleSuccessData.QuitAction = OnClickExitSuccess;
		scenarioBattleSuccessData.RestartAction = OnClickRestart;
		scenarioBattleSuccessData.ShowRestart = true;
		scenarioBattleSuccessData.CurrencyChanged = (runtimeData.currencyChanged.ContainsKey(GrowupAttrChangeType.GrowupAttrChangeTrial) ? runtimeData.currencyChanged.get_Item(GrowupAttrChangeType.GrowupAttrChangeTrial) : runtimeData.CurrencyChanged);
		InitSuccessAttrList();
		scenarioBattleSuccessData.AttrList = m_AttrList;
		OpenSuccessPage(scenarioBattleSuccessData);
	}

	private void OnClickExitFailed()
	{
		RequestExit();
	}

	private void OnClickExitSuccess()
	{
		if (isRequestOngoing)
		{
			return;
		}
		isRequestOngoing = true;
		AzurWorld.scenarioManager.Requester.ReqCulTrialSwitchStep(() =>
		{
			isRequestOngoing = false;
			if (AzurWorld.scenarioManager.RuntimeData.PlayDone)
			{
				RequestExit();
			}
			else
			{
				AzurWorld.scenarioManager.OnEscExitCulTrial();
			}
		});
	}

	private void OnClickRestart()
	{
		RequestRestart();
	}

	private void InitSuccessAttrList()
	{
		if (m_AttrList == null)
		{
			m_AttrList = new List<ScenarioBattleSuccessAttrData>();
		}
		m_AttrList.Clear();
		foreach (KeyValuePair<int, TDGameEventsCulAttr> item2 in TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetInstance())
		{
			if (item2.Value.systemId != runtimeData.ActivityID)
			{
				continue;
			}
			int key = item2.Key;
			ScenarioBattleSuccessAttrData item = new ScenarioBattleSuccessAttrData
			{
				AttrId = key,
				Name = item2.Value.name.value
			};
			if (item2.Value.icon != null && item2.Value.icon.Length > 1)
			{
				item.icon = item2.Value.icon[1];
			}
			if (AzurWorld.scenarioManager.RuntimeData.attributeValue.TryGetValue(key, out var value))
			{
				item.BeforeAttr = value;
			}
			GrowupAttrChangeType key2 = GrowupAttrChangeType.GrowupAttrChangeTrial;
			if (AzurWorld.scenarioManager.RuntimeData.attributeChanged.TryGetValue(key2, out var value2))
			{
				if (value2.TryGetValue(key, out var value3))
				{
					if (_isSweep)
					{
						item.AfterAttr = item.BeforeAttr;
						item.BeforeAttr -= value3;
					}
					else
					{
						item.AfterAttr = item.BeforeAttr + value3;
					}
				}
			}
			else
			{
				item.AfterAttr = item.BeforeAttr;
			}
			TDGameEventsCulAttrRate attrRankData = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(item.AfterAttr);
			TDGameEventsCulAttrRate attrRankData2 = AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(item.BeforeAttr);
			item.AfterRank = attrRankData.rating;
			item.BeforeRank = attrRankData2.rating;
			m_AttrList.Add(item);
		}
	}

	private void OpenFailPage(ScenarioBattleFailData data)
	{
		if (_activityId == 60002)
		{
			UIManager.Open<PageScenarioBattleFail_Qiandai>(data);
		}
		else
		{
			UIManager.Open<PageScenarioBattleFail>(data);
		}
	}

	private void OpenSuccessPage(ScenarioBattleSuccessData data)
	{
		if (_activityId == 60002)
		{
			UIManager.Open<PageScenarioBattleSuccess_Qiandai>(data, OnSuccessPageOpened);
		}
		else
		{
			UIManager.Open<PageScenarioBattleSuccess>(data);
		}
	}

	private void OnSuccessPageOpened(bool success)
	{
		if (success && _isSweep && machine.curStateType == EStateType.StateDungeonSettlement)
		{
			AzurWorld.scenarioManager.ScenarioStage.SetVisible(visible: false);
		}
	}

	private void CloseSuccessPage()
	{
		if (_activityId == 60002)
		{
			UIManager.Close<PageScenarioBattleSuccess_Qiandai>();
		}
		else
		{
			UIManager.Close<PageScenarioBattleSuccess>();
		}
	}

	private void RequestExit()
	{
		AzurWorld.culTrialMgr.ReqExitCulTrial();
	}

	private void RequestRestart()
	{
		uint activityId = _activityId;
		uint trialId = _trialId;
		ChangetoBattle();
		AzurWorld.scenarioManager.RuntimeData.ResetCurTrialStar();
		AzurWorld.culTrialMgr.ReqReEnterCulTrial(activityId, trialId);
	}

	private void OnExitDungeonComplete(EGameFlowEvent id, VarList args)
	{
		HandleOnSceneChanged();
	}

	private void HandleOnSceneChanged()
	{
		AfterExitDungeon();
	}

	private void AfterExitDungeon()
	{
		if (AzurWorld.scenarioManager.RuntimeData.PlayDone)
		{
			ChangeToGameplaySettlement();
		}
		else if (_isSweep)
		{
			SweepHandle();
		}
		else if (_isFightSuccess)
		{
			OpenScenarioMainAndBackToMain();
		}
		else
		{
			GoToFailSettlement();
		}
	}

	private void ChangetoBattle()
	{
		machine.ChangeState(EStateType.StateFighting);
	}

	private void ChangeToGameplaySettlement()
	{
		machine.ChangeState(EStateType.StateGamePlaySettlement, VarList.Get() < _isFightSuccess);
	}

	private void OpenScenarioMainAndBackToMain()
	{
		if (AzurWorld.scenarioManager.RuntimeData.PlayDone)
		{
			machine.ChangeState(EStateType.StateGamePlaySettlement, VarList.Get() < value: true);
		}
		else if (AzurWorld.proxyCenter.curWorldType == EWorldType.CulMain)
		{
			machine.ChangeState(EStateType.StateMain);
		}
		else
		{
			machine.ChangeState(EStateType.None);
		}
	}

	private void GoToFailSettlement()
	{
		machine.ChangeState(EStateType.StateGamePlaySettlement, VarList.Get() < value: false);
	}

	private void SweepHandle()
	{
		ShowSuccessUIWithSweep();
	}

	private void RequestSweepExit()
	{
		if (!_sweepExitRequested)
		{
			GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnSweepExitCutWorldStart);
			SendSweepExitRequest();
		}
	}

	private void SendSweepExitRequest()
	{
		if (!_sweepExitRequested)
		{
			_sweepExitRequested = true;
			NetManager.SendMessage(CSProtoIDType.CSProtoQuitPhotoGraphScene);
		}
	}

	private void OnSweepExitCutWorldStart(EGameFlowEvent id, VarList args)
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnSweepExitCutWorldStart);
		CloseSuccessPage();
	}

	private void ShowSuccessUIWithSweep()
	{
		_activityId = (uint)AzurWorld.scenarioManager.RuntimeData.ActivityID;
		ScenarioBattleSuccessData scenarioBattleSuccessData = ClassManager.Get<ScenarioBattleSuccessData>();
		int curTrialID = AzurWorld.scenarioManager.RuntimeData.GetCurTrialID();
		TDGameEventsCulTrial trialCfgData = TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetData(curTrialID);
		if (trialCfgData == null)
		{
			MJLog.LogError("获取配置失败，id:{0}", curTrialID);
		}
		_sweepExitRequired = trialCfgData.ending > 0;
		int score = 0;
		int num = 0;
		if (trialCfgData.skipScore.Count > 2)
		{
			score = trialCfgData.skipScore.get_Item(2);
		}
		num = trialCfgData.dungeonId;
		scenarioBattleSuccessData.Score = score;
		scenarioBattleSuccessData.Star = 7;
		scenarioBattleSuccessData.DungeonId = num;
		scenarioBattleSuccessData.CurrencyChanged = (runtimeData.currencyChanged.ContainsKey(GrowupAttrChangeType.GrowupAttrChangeTrial) ? runtimeData.currencyChanged.get_Item(GrowupAttrChangeType.GrowupAttrChangeTrial) : runtimeData.CurrencyChanged);
		scenarioBattleSuccessData.QuitAction = () =>
		{
			if (trialCfgData.ending > 0)
			{
				RequestSweepExit();
			}
			else
			{
				CloseSuccessPage();
				machine.ChangeState(EStateType.StateMain);
			}
		};
		InitSuccessAttrList();
		scenarioBattleSuccessData.AttrList = m_AttrList;
		OpenSuccessPage(scenarioBattleSuccessData);
	}
}
