using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class StateTrainReady : StateBase
{
	private bool training;

	private List<uint> bondTrainCache;

	private TrainingData trainingData;

	private readonly ITrainModifier[] _modifiers = new ITrainModifier[5]
	{
		new PerfectModifier(),
		new StatusEffectModifier(),
		new AssistCountModifier(),
		new MoodModifier(),
		new AssistBondModifier()
	};

	private TrainModifierContext _ctx;

	public override void OnEnter()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTrainReadyPreChoose, OnTrainReadyPreChoose);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.VCTrainChoose, OnTrainChoose);
		training = false;
	}

	public override void OnExit()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTrainReadyPreChoose, OnTrainReadyPreChoose);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.VCTrainChoose, OnTrainChoose);
		AudioManager.Play($"Play_System_Activity_{runtimeData.RoleID}_AMB_Stop");
	}

	public override void OnEnterScenario()
	{
		base.OnEnterScenario();
		bondTrainCache = new List<uint>();
		trainingData = new TrainingData();
		_ctx = new TrainModifierContext();
	}

	public override void OnExitScenario()
	{
		base.OnExitScenario();
		bondTrainCache = null;
		trainingData = null;
		_ctx = null;
	}

	private void OnTrainResult(int errorCode, object args)
	{
		training = false;
		SCActivityGrowUpTrainRsp sCActivityGrowUpTrainRsp = args as SCActivityGrowUpTrainRsp;
		if (errorCode != 0 || sCActivityGrowUpTrainRsp == null)
		{
			return;
		}
		AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateTraining, VarList.Get().AddObject(sCActivityGrowUpTrainRsp));
		foreach (uint item in bondTrainCache)
		{
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVDataHeroBondTrain, VarList.Get().AddInt((int)item));
		}
	}

	private void OnTrainChoose(EScenarioEvent e, VarList varList)
	{
		if (training)
		{
			return;
		}
		if (runtimeData.Stamina + trainingData.GetStaminaResult() < 0)
		{
			if (AzurWorld.scenarioManager.RuntimeData.ActivityID == 60002)
			{
				AzurWorld.FlymsgManager.ShowNormalMsgByKey("Cul104001_pageScenarioTravel_cul104001_1044");
			}
			else
			{
				AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_cul_101010_lowstamina");
			}
			return;
		}
		if (runtimeData.Currency - trainingData.GetCurrencyCost() < 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_tips_ActivityGrowUpTrain_CostNotEnough");
			return;
		}
		training = true;
		bondTrainCache.Clear();
		if (runtimeData.trainOptionAssits.TryGetValue(trainingData.TrainID, out var value))
		{
			uint[] array = value;
			foreach (uint num in array)
			{
				if (runtimeData.assistCharData.TryGetValue((int)num, out var value2) && value2.isBondTrain)
				{
					bondTrainCache.Add(num);
				}
			}
		}
		AzurWorld.scenarioManager.Requester.ActivityGrowUpTrainReq((uint)varList.GetInt(0), OnTrainResult);
	}

	private void OnTrainReadyPreChoose(EScenarioEvent e, VarList varList)
	{
		int num = varList.GetInt(0);
		int activityID = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		if (!runtimeData.trainOptionLV.TryGetValue(num, out var value))
		{
			return;
		}
		TDGameEventsCulTrain config = TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetConfig(activityID, num, value);
		if (config == null)
		{
			return;
		}
		trainingData.Reset(num);
		trainingData.SetStaminaBase(-config.costStamina);
		trainingData.SetExpBase(config.addEXP);
		trainingData.SetBondBase(config.addBond);
		trainingData.SetCurrencyCost(config.cost);
		for (int i = 0; i < config.addTrainAttr.Count; i++)
		{
			List<int> list = config.addTrainAttr.get_Item(i);
			if (list.Count == 2)
			{
				trainingData.SetBaseValue(list.get_Item(0), list.get_Item(1));
			}
		}
		_ctx.preTrainID = num;
		_ctx.trainingData = trainingData;
		_ctx.moodBoost = 0;
		ITrainModifier[] modifiers = _modifiers;
		for (int j = 0; j < modifiers.Length; j++)
		{
			modifiers[j].Apply(_ctx);
		}
		if (runtimeData.ActivityID == 60001)
		{
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_SwitchClick");
			AudioManager.Play($"Play_System_Activity_{runtimeData.RoleID}_AMB_Stop");
			if (!string.IsNullOrEmpty(config.amb))
			{
				AudioManager.Play(config.amb);
			}
		}
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVTrainReadyPreChoose, VarList.Get().AddObject(trainingData));
	}
}
