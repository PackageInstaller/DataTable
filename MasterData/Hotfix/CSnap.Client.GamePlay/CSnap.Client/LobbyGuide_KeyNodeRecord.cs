using CSnap.Client.Flows;
using CSnap.Gameplay;
using Main.Client;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_KeyNodeRecord))]
public class LobbyGuide_KeyNodeRecord : LobbyGuideStepNodeBase
{
	public bool recordServer = true;

	public bool sendGuideComplete;

	public bool reCheckGuide = true;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		recordServer = tbData.BoolParam1;
		sendGuideComplete = tbData.BoolParam2;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (GuideGroupId > 0)
		{
			if (sendGuideComplete)
			{
				Signals.Get<FlowGuideCompleteSignal>().Dispatch(GuideGroupId, arg2: false);
			}
			if (recordServer)
			{
				int arg = (int)((MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6) ? DSConnectionBlackBoard.GameMapId : 0);
				Signals.Get<FlowGuideCompleteSignalToServer>().Dispatch(GuideGroupId, arg);
			}
			Log($"【引导记录关键点】 record:{GuideGroupId} recordServer:{recordServer} sendGuideComplete:{sendGuideComplete}");
		}
		else
		{
			Log($"【引导记录关键点】 关键点记录组id为0! record:{GuideGroupId} recordServer:{recordServer} sendGuideComplete:{sendGuideComplete}");
		}
		if (reCheckGuide)
		{
			Log($"GuideBase ReCheck All Guide in lobbyMain guideId:{GuideGroupId} stepId:{GuideStepId}");
			Signals.Get<FlowGuideRecheckSignal>().Dispatch();
		}
		DoOutput("Out");
	}
}
