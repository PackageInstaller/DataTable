using Azur.Gameplay.Core.Net;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Gameplay.Modules.Service.BigWorld.FsmService;
using Gameplay.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

public class StateUpdateService : BaseService, IServiceUpdate, IService
{
	public float updateFrequency { get; private set; }

	public override void InitService()
	{
		base.InitService();
		AddNetListener(CSProtoIDType.CSProtoStateUpdateBC, OnStateUpdateBroadcast);
		OnOnlineModeChange();
	}

	public override void OnOnlineModeChange()
	{
		updateFrequency = ((!AzurWorld.Instance.IsMulitPlayerOnlineMode) ? 1 : 15);
		ServiceProxy.Instance.OnFrequencyChange(this, updateFrequency);
	}

	public void OnUpdate(float deltaTime)
	{
		using (new ProfilerScopeName("StateUpdateService.OnUpdate"))
		{
			ServiceProxy instance = ServiceProxy.Instance;
			AttributeService attributeService = instance.Get<AttributeService>();
			FsmService fsmService = instance.Get<FsmService>();
			MoveService moveService = instance.Get<MoveService>();
			attributeService.OnUpdate(deltaTime);
			AttributeUpdateList syncData = attributeService.GetSyncData();
			CSFsmInfo syncData2 = fsmService.GetSyncData();
			MoveMsg syncData3 = moveService.GetSyncData();
			if (syncData != null || syncData2 != null || syncData3 != null)
			{
				StateUpdate stateUpdate = ProtoFactory.Get<StateUpdate>();
				stateUpdate.attributeList = syncData;
				stateUpdate.fsmInfo = syncData2;
				stateUpdate.moveMsg = syncData3;
				if (AntiCheatManager.TryCreateProtocolAceData4Independent(out var aceData, "stateupdate"))
				{
					stateUpdate.aceData4 = aceData;
					stateUpdate.aceData4Flag = true;
				}
				NetManager.SendMessage(CSProtoIDType.CSProtoStateUpdate, stateUpdate, null, isMask: false);
			}
		}
	}

	public void ClearPauseData()
	{
	}

	private void OnStateUpdateBroadcast(int code, object obj)
	{
		if (obj is StateUpdate stateUpdate)
		{
			ServiceProxy instance = ServiceProxy.Instance;
			if (stateUpdate.moveMsg != null)
			{
				instance.Get<MoveService>().OnMoveMsg(code, stateUpdate.moveMsg);
			}
			if (stateUpdate.attributeList != null)
			{
				instance.Get<AttributeService>().OnAttributeUpdateBroadcast(code, stateUpdate.attributeList);
			}
			if (stateUpdate.fsmInfo != null)
			{
				instance.Get<FsmService>().OnFsmChangeMessage(code, stateUpdate.fsmInfo);
			}
		}
	}
}
