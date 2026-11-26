using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Protocal.Cs;
using Protocal.ProtoID;

public class BigWorldService : BaseService
{
	public override void InitService()
	{
		AddNetListener(CSProtoIDType.CSProtoWorldMapSync, EnterWorld);
	}

	private void EnterWorld(int _code, object _obj)
	{
		if (_obj is WorldMapNotify worldMapNotify)
		{
			if (worldMapNotify.cmd == 256)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSvrSceneEnter, VarList.Get() < (int)worldMapNotify.mapId);
			}
			if (worldMapNotify.cmd == 6)
			{
				VarList varList = VarList.Get() < (int)worldMapNotify.mapId < (int)worldMapNotify.playerId;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSvrSceneLeave, varList);
			}
			if (worldMapNotify.cmd == 43)
			{
				ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: true);
			}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
