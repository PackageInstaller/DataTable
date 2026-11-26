using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.WorldGraph;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Rogue;

public class RogueTimerComponent : BaseComponent
{
	private BasePlayTimer Init(VarList args)
	{
		AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.Rogue);
		PlayTimerData playTimerData = PlayTimerData.Create(args);
		if (playTimerData == null)
		{
			return null;
		}
		return AzurWorld.PlayTimerManager.CreateTimer(EPlayTimerType.Rogue, playTimerData);
	}

	protected override void OnCreate()
	{
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HandleCommonDungeonTimer, OnWorldEventOperateTimer);
		m_RogueMgr.RegisterEvent(ERogueEvent.BluePrintLoadEnd, OnBluePrintLoadEnd);
	}

	protected override void OnDispose()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HandleCommonDungeonTimer, OnWorldEventOperateTimer);
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_Data.graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
		m_RogueMgr.UnregisterEvent(ERogueEvent.BluePrintLoadEnd, OnBluePrintLoadEnd);
		AzurWorld.PlayTimerManager.FreeTimer(EPlayTimerType.Rogue);
	}

	private void OnRefreshTimerOperateType(EGraphSendEventType type, VarList args)
	{
		switch ((ERogueTimerOperateType)args.GetInt(0))
		{
		case ERogueTimerOperateType.Start:
			Init(args).Start(0L);
			break;
		case ERogueTimerOperateType.Stop:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Rogue)?.Stop(0L);
			break;
		case ERogueTimerOperateType.Pause:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Rogue)?.Pause();
			break;
		case ERogueTimerOperateType.Resume:
			AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Rogue)?.Resume();
			break;
		}
	}

	private void OnWorldEventOperateTimer(EWorldEvent type, VarList args)
	{
		if (type == EWorldEvent.HandleCommonDungeonTimer)
		{
			switch ((ERogueTimerOperateType)args.GetInt(0))
			{
			case ERogueTimerOperateType.Start:
				Init(args).Start(0L);
				break;
			case ERogueTimerOperateType.Stop:
				AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Rogue)?.Stop(0L);
				break;
			case ERogueTimerOperateType.Pause:
				AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Rogue)?.Pause();
				break;
			case ERogueTimerOperateType.Resume:
				AzurWorld.PlayTimerManager.GetTimer(EPlayTimerType.Rogue)?.Resume();
				break;
			}
		}
	}

	private void OnBluePrintLoadEnd(ERogueEvent ev, VarList data)
	{
		AzurWorld.GraphOwnerMgr.UnRegisterGraphEvent(m_Data.graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
		AzurWorld.GraphOwnerMgr.RegisterGraphEvent(m_Data.graphOwnerRid, EGraphSendEventType.RefreshTimerOperateType, OnRefreshTimerOperateType);
	}
}
