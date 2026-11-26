using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

public class KiBoVersusPvpBtService : BaseService
{
	public override void InitService()
	{
		AddNetListener(CSProtoIDType.SCProtoEntityStartMove, OnMoveToPosMsg);
		AddNetListener(CSProtoIDType.SCProtoEntityStopMove, OnStopMoveToPosMsg);
		AddNetListener(CSProtoIDType.SCProtoKiboStartMove, OnKiboPathMoveMsg);
		AddNetListener(CSProtoIDType.SCProtoKiboStopMove, OnStopKiboPathMoveMsg);
		AddNetListener(CSProtoIDType.SCProtoKiboDuelPlaySummonActionStart, OnPlaySummonActionStartMsg);
		AddNetListener(CSProtoIDType.SCProtoServerBTTreeDebugSync, OnProtoServerBTTreeDebugSync);
	}

	private void OnMoveToPosMsg(int code, object obj)
	{
		if (obj is SCEntityMove sCEntityMove)
		{
			sCEntityMove.Retain();
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(sCEntityMove.uuid);
			if (aliveEntityByUUID != null)
			{
				aliveEntityByUUID.kbVersusPvpBtNetwork?.OnMoveToPos(sCEntityMove);
			}
			else
			{
				sCEntityMove.Release();
			}
		}
	}

	private void OnStopMoveToPosMsg(int code, object obj)
	{
		if (obj is SCEntityMove sCEntityMove)
		{
			sCEntityMove.Retain();
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(sCEntityMove.uuid);
			if (aliveEntityByUUID != null)
			{
				aliveEntityByUUID.kbVersusPvpBtNetwork?.OnStopMoveToPos(sCEntityMove);
			}
			else
			{
				sCEntityMove.Release();
			}
		}
	}

	private void OnKiboPathMoveMsg(int code, object obj)
	{
		if (obj is SCKiboMove sCKiboMove)
		{
			sCKiboMove.Retain();
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(sCKiboMove.uuid);
			if (aliveEntityByUUID != null)
			{
				aliveEntityByUUID.kbVersusPvpBtNetwork?.OnKiboPathMove(sCKiboMove);
			}
			else
			{
				sCKiboMove.Release();
			}
		}
	}

	private void OnStopKiboPathMoveMsg(int code, object obj)
	{
		if (obj is SCKiboMove sCKiboMove)
		{
			sCKiboMove.Retain();
			AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(sCKiboMove.uuid);
			if (aliveEntityByUUID != null)
			{
				aliveEntityByUUID.kbVersusPvpBtNetwork?.OnStopKiboPathMove(sCKiboMove);
			}
			else
			{
				sCKiboMove.Release();
			}
		}
	}

	private void OnPlaySummonActionStartMsg(int code, object obj)
	{
		if (obj is KiboDuelPlaySummonAction kiboDuelPlaySummonAction)
		{
			BaseService.GetAliveEntityByUUID(kiboDuelPlaySummonAction.uuid)?.kbVersusPvpBtNetwork?.OnPlaySummonActionStartMsg(kiboDuelPlaySummonAction.uuid);
		}
	}

	private void OnProtoServerBTTreeDebugSync(int code, object obj)
	{
	}
}
