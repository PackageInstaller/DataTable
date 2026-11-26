using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

public class KiBoVersusService : BaseService
{
	public struct SummonKiBoMessageInfo
	{
		public ulong pet_guid;

		public Vector3 pos;

		public int angle;

		public ulong source_pet_guid;

		public RobotSummonMessageInfo robot_data;

		public ulong del_guid;
	}

	public struct RobotSummonMessageInfo
	{
		public uint conf_id;

		public uint level;
	}

	public override void InitService()
	{
		base.InitService();
	}

	public void SendKiBoSummonReq(SummonKiBoMessageInfo summonKiBoMessageInfo)
	{
		if (!Macro.IsKiboDuelSimulator)
		{
			CSKiboSummonReq cSKiboSummonReq = ProtoFactory.Get<CSKiboSummonReq>();
			cSKiboSummonReq.petGuid = summonKiBoMessageInfo.pet_guid;
			cSKiboSummonReq.pos = summonKiBoMessageInfo.pos.ToServerPos();
			cSKiboSummonReq.angle = summonKiBoMessageInfo.angle;
			cSKiboSummonReq.sourcePetGuid = summonKiBoMessageInfo.source_pet_guid;
			if (summonKiBoMessageInfo.robot_data.conf_id != 0)
			{
				cSKiboSummonReq.robotData = ProtoFactory.Get<RobotSummonData>();
				cSKiboSummonReq.robotData.level = summonKiBoMessageInfo.robot_data.level;
				cSKiboSummonReq.robotData.confId = summonKiBoMessageInfo.robot_data.conf_id;
			}
			if (summonKiBoMessageInfo.del_guid != 0)
			{
				cSKiboSummonReq.delGuid = summonKiBoMessageInfo.del_guid;
			}
		}
	}

	private void OnSummonCallback(int errorcode, object msgdata)
	{
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
