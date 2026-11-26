using Azur.Gameplay.Log;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service;

public class MultipleAoiRecord
{
	public ulong agentUid;

	public uint agentType;

	public uint objId;

	public ulong srcGuid;

	public ulong entityGuid;

	public FightObjType objType;

	public EPlayerNetworkState? playerNetworkState;

	public uint playerId;

	public void Populate(SCObjAppear data)
	{
		agentUid = data.agentUid;
		agentType = data.agentType;
		if (SceneService.IsServerItemAppear(data))
		{
			objId = data.obj.objId;
			objType = data.obj.objType;
			entityGuid = (data.obj.objDatas.get_Item(0)?.cliBattleData?.unitId).GetValueOrDefault();
		}
		else
		{
			if (TryRecordKiboDuelNet(data))
			{
				return;
			}
			switch ((AgentType)agentType)
			{
			case AgentType.Summoner:
			{
				objId = data.obj.objId;
				objType = data.obj.objType;
				ObjAppearIndexData objAppearIndexData = data.obj.objDatas.SafeGetDataSlient(0);
				entityGuid = objAppearIndexData.cliBattleData.unitId;
				break;
			}
			case AgentType.Player:
				if (data.player == null)
				{
					MJLog.LogError("服务器发送的SCObjAppear数据有误，player为null", ELogModule.MultiTeam);
				}
				else
				{
					playerId = data.player.playerId;
				}
				break;
			case AgentType.Hero:
				playerId = data.player.playerId;
				break;
			case AgentType.MapItem:
			{
				if (data.obj == null)
				{
					MJLog.LogError("服务器发送的SCObjAppear数据有误，obj为null", ELogModule.MultiTeam);
					break;
				}
				objId = SceneService.ResolveWorldItemObjId(data);
				objType = data.obj.objType;
				ObjAppearIndexData objAppearIndexData2 = data.obj.objDatas.SafeGetDataSlient(0);
				entityGuid = objAppearIndexData2.cliBattleData.unitId;
				break;
			}
			default:
				if (data.obj == null)
				{
					MJLog.LogError("服务器发送的SCObjAppear数据有误，obj为null", ELogModule.MultiTeam);
					break;
				}
				objId = data.obj.objId;
				objType = data.obj.objType;
				break;
			case AgentType.None:
				break;
			}
		}
	}

	private bool TryRecordKiboDuelNet(SCObjAppear data)
	{
		ObjAppearData obj = data.obj;
		if (obj != null)
		{
			ObjAppearIndexData objAppearIndexData = obj.objDatas.SafeGetDataSlient(0);
			if (objAppearIndexData == null)
			{
				return false;
			}
			objType = obj.objType;
			switch (objType)
			{
			case FightObjType.FOKiboDuelPet:
			case FightObjType.FOKiboDuelTower:
			case FightObjType.FOKiboDuelThisClam:
				srcGuid = objAppearIndexData.cliBattleData.petBaseData.sourcePetGuid;
				entityGuid = objAppearIndexData.cliBattleData.unitId;
				return true;
			case FightObjType.FOBotHero:
				entityGuid = objAppearIndexData.cliBattleData.unitId;
				return true;
			}
		}
		return false;
	}

	public void OnReset()
	{
		agentUid = 0uL;
		agentType = 0u;
		objId = 0u;
		objType = FightObjType.FONone;
		playerId = 0u;
		srcGuid = 0uL;
		entityGuid = 0uL;
		playerNetworkState = null;
	}
}
