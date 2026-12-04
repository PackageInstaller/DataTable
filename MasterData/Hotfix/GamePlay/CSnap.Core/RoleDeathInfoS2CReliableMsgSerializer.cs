#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RoleDeathInfoS2CReliableMsgSerializer : ComponentSerializer<RoleDeathInfoS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 18;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<AliveCounter>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<AliveCounter>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RoleDeathInfoS2CReliableMsg roleDeathInfoS2CReliableMsg = ComponentSerializer<RoleDeathInfoS2CReliableMsg>.Cast(lhs);
		RoleDeathInfoS2CReliableMsg roleDeathInfoS2CReliableMsg2 = ComponentSerializer<RoleDeathInfoS2CReliableMsg>.Cast(rhs);
		if (roleDeathInfoS2CReliableMsg == null || roleDeathInfoS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && roleDeathInfoS2CReliableMsg.killerEntityId.Equals(roleDeathInfoS2CReliableMsg2.killerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleDeathInfoS2CReliableMsg.DeathInfo == roleDeathInfoS2CReliableMsg2.DeathInfo;
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleDeathInfoS2CReliableMsg.Consumed.Equals(roleDeathInfoS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleDeathInfoS2CReliableMsg.RequestFrame.Equals(roleDeathInfoS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleDeathInfoS2CReliableMsg.CheckEntityID.Equals(roleDeathInfoS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleDeathInfoS2CReliableMsg.CheckKeepFrame.Equals(roleDeathInfoS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleDeathInfoS2CReliableMsg.UnDiscard.Equals(roleDeathInfoS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && roleDeathInfoS2CReliableMsg.WaitCheckEntity.Equals(roleDeathInfoS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RoleDeathInfoS2CReliableMsg roleDeathInfoS2CReliableMsg = ComponentSerializer<RoleDeathInfoS2CReliableMsg>.Cast(from);
		RoleDeathInfoS2CReliableMsg roleDeathInfoS2CReliableMsg2 = ComponentSerializer<RoleDeathInfoS2CReliableMsg>.Cast(to);
		if (roleDeathInfoS2CReliableMsg == null || roleDeathInfoS2CReliableMsg2 == null)
		{
			return;
		}
		roleDeathInfoS2CReliableMsg2.killerEntityId = roleDeathInfoS2CReliableMsg.killerEntityId;
		roleDeathInfoS2CReliableMsg2.DeathInfo.Clear();
		foreach (AliveCounter item in roleDeathInfoS2CReliableMsg.DeathInfo)
		{
			roleDeathInfoS2CReliableMsg2.DeathInfo.Add(item);
		}
		roleDeathInfoS2CReliableMsg2.DeathInfo.Version = roleDeathInfoS2CReliableMsg.DeathInfo.Version;
		roleDeathInfoS2CReliableMsg2.Consumed = roleDeathInfoS2CReliableMsg.Consumed;
		roleDeathInfoS2CReliableMsg2.RequestFrame = roleDeathInfoS2CReliableMsg.RequestFrame;
		roleDeathInfoS2CReliableMsg2.CheckEntityID = roleDeathInfoS2CReliableMsg.CheckEntityID;
		roleDeathInfoS2CReliableMsg2.CheckKeepFrame = roleDeathInfoS2CReliableMsg.CheckKeepFrame;
		roleDeathInfoS2CReliableMsg2.UnDiscard = roleDeathInfoS2CReliableMsg.UnDiscard;
		roleDeathInfoS2CReliableMsg2.WaitCheckEntity = roleDeathInfoS2CReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RoleDeathInfoS2CReliableMsg roleDeathInfoS2CReliableMsg = ComponentSerializer<RoleDeathInfoS2CReliableMsg>.Cast(component);
		if (roleDeathInfoS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(roleDeathInfoS2CReliableMsg.killerEntityId);
			stream.AddValueVersionList(roleDeathInfoS2CReliableMsg.DeathInfo);
			stream.AddUInt(roleDeathInfoS2CReliableMsg.RequestFrame);
			stream.AddUInt(roleDeathInfoS2CReliableMsg.CheckEntityID);
			stream.AddUInt(roleDeathInfoS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (roleDeathInfoS2CReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (roleDeathInfoS2CReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (roleDeathInfoS2CReliableMsg.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		RoleDeathInfoS2CReliableMsg roleDeathInfoS2CReliableMsg = ComponentSerializer<RoleDeathInfoS2CReliableMsg>.Cast(component);
		if (roleDeathInfoS2CReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != roleDeathInfoS2CReliableMsg.killerEntityId)
		{
			roleDeathInfoS2CReliableMsg.killerEntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(roleDeathInfoS2CReliableMsg.DeathInfo);
		}
		else
		{
			stream.ReadValueVersionList(roleDeathInfoS2CReliableMsg.DeathInfo);
		}
		uint num2 = stream.ReadUInt();
		if (num2 != roleDeathInfoS2CReliableMsg.RequestFrame)
		{
			roleDeathInfoS2CReliableMsg.RequestFrame = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != roleDeathInfoS2CReliableMsg.CheckEntityID)
		{
			roleDeathInfoS2CReliableMsg.CheckEntityID = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != roleDeathInfoS2CReliableMsg.CheckKeepFrame)
		{
			roleDeathInfoS2CReliableMsg.CheckKeepFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		roleDeathInfoS2CReliableMsg.Consumed = (num5 & 1) != 0;
		roleDeathInfoS2CReliableMsg.UnDiscard = (num5 & 2) != 0;
		roleDeathInfoS2CReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
