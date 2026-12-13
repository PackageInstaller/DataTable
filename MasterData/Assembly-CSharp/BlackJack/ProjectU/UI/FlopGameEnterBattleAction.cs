using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameEnterBattleAction : FlopGameAction
{
	protected override void OnStart()
	{
		TearlessGateGridInfo classParam = GetClassParam<TearlessGateGridInfo>("TearlessGateGridInfo");
		List<int> classParam2 = GetClassParam<List<int>>("ItemIds");
		int structParam = GetStructParam<int>("Index");
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(classParam.EventId);
		if (configDataTearlessGateEventInfo == null)
		{
			Debug.LogError("in FlopGameEnterBattleAction, event id is" + classParam.EventId);
			return;
		}
		int battleSceneId;
		if (configDataTearlessGateEventInfo.EventType == TearlessGateEventType.TearlessGateEventType_Battle)
		{
			ConfigDataTearlessGateBattleEventInfo configDataTearlessGateBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(configDataTearlessGateEventInfo.Param1);
			battleSceneId = configDataTearlessGateBattleEventInfo.BattleSceneId;
		}
		else
		{
			ConfigDataTearlessGateChooseEventInfo configDataTearlessGateChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventInfo(configDataTearlessGateEventInfo.Param1);
			ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(configDataTearlessGateChooseEventInfo.ChooseEffectList.get_Item(structParam));
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateChooseEventEffectInfo.P1);
			ConfigDataTearlessGateBattleEventInfo configDataTearlessGateBattleEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(configDataTearlessGateEventInfo2.Param1);
			battleSceneId = configDataTearlessGateBattleEventInfo2.BattleSceneId;
		}
		TearlessGateBattleStartNetTask tearlessGateBattleStartNetTask = new TearlessGateBattleStartNetTask(classParam.Pos, classParam2, structParam);
		tearlessGateBattleStartNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateBattleStartNetTask tearlessGateBattleStartNetTask2 = task as TearlessGateBattleStartNetTask;
			if (tearlessGateBattleStartNetTask2.Result == 0)
			{
				Singleton<BattleManager>.Instance.StartBattle(battleSceneId);
				End();
			}
			else
			{
				End();
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateBattleStartNetTask2.Result);
			}
		};
		tearlessGateBattleStartNetTask.Start();
	}
}
