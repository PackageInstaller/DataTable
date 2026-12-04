#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class RoleStatisticDataS2CReliableMsgSerializer : ComponentSerializer<RoleStatisticDataS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 15;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<short>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<short>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		RoleStatisticDataS2CReliableMsg roleStatisticDataS2CReliableMsg = ComponentSerializer<RoleStatisticDataS2CReliableMsg>.Cast(lhs);
		RoleStatisticDataS2CReliableMsg roleStatisticDataS2CReliableMsg2 = ComponentSerializer<RoleStatisticDataS2CReliableMsg>.Cast(rhs);
		if (roleStatisticDataS2CReliableMsg == null || roleStatisticDataS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && roleStatisticDataS2CReliableMsg.EntityLst == roleStatisticDataS2CReliableMsg2.EntityLst;
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataS2CReliableMsg.RoleStatisticLst == roleStatisticDataS2CReliableMsg2.RoleStatisticLst;
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataS2CReliableMsg.Consumed.Equals(roleStatisticDataS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataS2CReliableMsg.RequestFrame.Equals(roleStatisticDataS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataS2CReliableMsg.CheckEntityID.Equals(roleStatisticDataS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataS2CReliableMsg.CheckKeepFrame.Equals(roleStatisticDataS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && roleStatisticDataS2CReliableMsg.UnDiscard.Equals(roleStatisticDataS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && roleStatisticDataS2CReliableMsg.WaitCheckEntity.Equals(roleStatisticDataS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		RoleStatisticDataS2CReliableMsg roleStatisticDataS2CReliableMsg = ComponentSerializer<RoleStatisticDataS2CReliableMsg>.Cast(from);
		RoleStatisticDataS2CReliableMsg roleStatisticDataS2CReliableMsg2 = ComponentSerializer<RoleStatisticDataS2CReliableMsg>.Cast(to);
		if (roleStatisticDataS2CReliableMsg == null || roleStatisticDataS2CReliableMsg2 == null)
		{
			return;
		}
		roleStatisticDataS2CReliableMsg2.EntityLst.Clear();
		foreach (uint item in roleStatisticDataS2CReliableMsg.EntityLst)
		{
			roleStatisticDataS2CReliableMsg2.EntityLst.Add(item);
		}
		roleStatisticDataS2CReliableMsg2.EntityLst.Version = roleStatisticDataS2CReliableMsg.EntityLst.Version;
		roleStatisticDataS2CReliableMsg2.RoleStatisticLst.Clear();
		foreach (short item2 in roleStatisticDataS2CReliableMsg.RoleStatisticLst)
		{
			roleStatisticDataS2CReliableMsg2.RoleStatisticLst.Add(item2);
		}
		roleStatisticDataS2CReliableMsg2.RoleStatisticLst.Version = roleStatisticDataS2CReliableMsg.RoleStatisticLst.Version;
		roleStatisticDataS2CReliableMsg2.Consumed = roleStatisticDataS2CReliableMsg.Consumed;
		roleStatisticDataS2CReliableMsg2.RequestFrame = roleStatisticDataS2CReliableMsg.RequestFrame;
		roleStatisticDataS2CReliableMsg2.CheckEntityID = roleStatisticDataS2CReliableMsg.CheckEntityID;
		roleStatisticDataS2CReliableMsg2.CheckKeepFrame = roleStatisticDataS2CReliableMsg.CheckKeepFrame;
		roleStatisticDataS2CReliableMsg2.UnDiscard = roleStatisticDataS2CReliableMsg.UnDiscard;
		roleStatisticDataS2CReliableMsg2.WaitCheckEntity = roleStatisticDataS2CReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		RoleStatisticDataS2CReliableMsg roleStatisticDataS2CReliableMsg = ComponentSerializer<RoleStatisticDataS2CReliableMsg>.Cast(component);
		if (roleStatisticDataS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueVersionList(roleStatisticDataS2CReliableMsg.EntityLst);
			stream.AddValueVersionList(roleStatisticDataS2CReliableMsg.RoleStatisticLst);
			stream.AddUInt(roleStatisticDataS2CReliableMsg.RequestFrame);
			stream.AddUInt(roleStatisticDataS2CReliableMsg.CheckEntityID);
			stream.AddUInt(roleStatisticDataS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (roleStatisticDataS2CReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (roleStatisticDataS2CReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (roleStatisticDataS2CReliableMsg.WaitCheckEntity)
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
		RoleStatisticDataS2CReliableMsg roleStatisticDataS2CReliableMsg = ComponentSerializer<RoleStatisticDataS2CReliableMsg>.Cast(component);
		if (roleStatisticDataS2CReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		if (flag)
		{
			stream.ReadValueVersionList(roleStatisticDataS2CReliableMsg.EntityLst);
		}
		else
		{
			stream.ReadValueVersionList(roleStatisticDataS2CReliableMsg.EntityLst);
		}
		if (flag)
		{
			stream.ReadValueVersionList(roleStatisticDataS2CReliableMsg.RoleStatisticLst);
		}
		else
		{
			stream.ReadValueVersionList(roleStatisticDataS2CReliableMsg.RoleStatisticLst);
		}
		uint num = stream.ReadUInt();
		if (num != roleStatisticDataS2CReliableMsg.RequestFrame)
		{
			roleStatisticDataS2CReliableMsg.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != roleStatisticDataS2CReliableMsg.CheckEntityID)
		{
			roleStatisticDataS2CReliableMsg.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != roleStatisticDataS2CReliableMsg.CheckKeepFrame)
		{
			roleStatisticDataS2CReliableMsg.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		roleStatisticDataS2CReliableMsg.Consumed = (num4 & 1) != 0;
		roleStatisticDataS2CReliableMsg.UnDiscard = (num4 & 2) != 0;
		roleStatisticDataS2CReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
