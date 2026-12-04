#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ForceBackToSpawnPointC2SReliableMsgSerializer : ComponentSerializer<ForceBackToSpawnPointC2SReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 17;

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
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ForceBackToSpawnPointC2SReliableMsg forceBackToSpawnPointC2SReliableMsg = ComponentSerializer<ForceBackToSpawnPointC2SReliableMsg>.Cast(lhs);
		ForceBackToSpawnPointC2SReliableMsg forceBackToSpawnPointC2SReliableMsg2 = ComponentSerializer<ForceBackToSpawnPointC2SReliableMsg>.Cast(rhs);
		if (forceBackToSpawnPointC2SReliableMsg == null || forceBackToSpawnPointC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && forceBackToSpawnPointC2SReliableMsg.PlayerEntityId.Equals(forceBackToSpawnPointC2SReliableMsg2.PlayerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && forceBackToSpawnPointC2SReliableMsg.Consumed.Equals(forceBackToSpawnPointC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && forceBackToSpawnPointC2SReliableMsg.RequestFrame.Equals(forceBackToSpawnPointC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && forceBackToSpawnPointC2SReliableMsg.CheckEntityID.Equals(forceBackToSpawnPointC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && forceBackToSpawnPointC2SReliableMsg.CheckKeepFrame.Equals(forceBackToSpawnPointC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && forceBackToSpawnPointC2SReliableMsg.UnDiscard.Equals(forceBackToSpawnPointC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && forceBackToSpawnPointC2SReliableMsg.WaitCheckEntity.Equals(forceBackToSpawnPointC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ForceBackToSpawnPointC2SReliableMsg forceBackToSpawnPointC2SReliableMsg = ComponentSerializer<ForceBackToSpawnPointC2SReliableMsg>.Cast(from);
		ForceBackToSpawnPointC2SReliableMsg forceBackToSpawnPointC2SReliableMsg2 = ComponentSerializer<ForceBackToSpawnPointC2SReliableMsg>.Cast(to);
		if (forceBackToSpawnPointC2SReliableMsg != null && forceBackToSpawnPointC2SReliableMsg2 != null)
		{
			forceBackToSpawnPointC2SReliableMsg2.PlayerEntityId = forceBackToSpawnPointC2SReliableMsg.PlayerEntityId;
			forceBackToSpawnPointC2SReliableMsg2.Consumed = forceBackToSpawnPointC2SReliableMsg.Consumed;
			forceBackToSpawnPointC2SReliableMsg2.RequestFrame = forceBackToSpawnPointC2SReliableMsg.RequestFrame;
			forceBackToSpawnPointC2SReliableMsg2.CheckEntityID = forceBackToSpawnPointC2SReliableMsg.CheckEntityID;
			forceBackToSpawnPointC2SReliableMsg2.CheckKeepFrame = forceBackToSpawnPointC2SReliableMsg.CheckKeepFrame;
			forceBackToSpawnPointC2SReliableMsg2.UnDiscard = forceBackToSpawnPointC2SReliableMsg.UnDiscard;
			forceBackToSpawnPointC2SReliableMsg2.WaitCheckEntity = forceBackToSpawnPointC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ForceBackToSpawnPointC2SReliableMsg forceBackToSpawnPointC2SReliableMsg = ComponentSerializer<ForceBackToSpawnPointC2SReliableMsg>.Cast(component);
		if (forceBackToSpawnPointC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(forceBackToSpawnPointC2SReliableMsg.PlayerEntityId);
			stream.AddUInt(forceBackToSpawnPointC2SReliableMsg.RequestFrame);
			stream.AddUInt(forceBackToSpawnPointC2SReliableMsg.CheckEntityID);
			stream.AddUInt(forceBackToSpawnPointC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (forceBackToSpawnPointC2SReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (forceBackToSpawnPointC2SReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (forceBackToSpawnPointC2SReliableMsg.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		ForceBackToSpawnPointC2SReliableMsg forceBackToSpawnPointC2SReliableMsg = ComponentSerializer<ForceBackToSpawnPointC2SReliableMsg>.Cast(component);
		if (forceBackToSpawnPointC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != forceBackToSpawnPointC2SReliableMsg.PlayerEntityId)
		{
			forceBackToSpawnPointC2SReliableMsg.PlayerEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != forceBackToSpawnPointC2SReliableMsg.RequestFrame)
		{
			forceBackToSpawnPointC2SReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != forceBackToSpawnPointC2SReliableMsg.CheckEntityID)
		{
			forceBackToSpawnPointC2SReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != forceBackToSpawnPointC2SReliableMsg.CheckKeepFrame)
		{
			forceBackToSpawnPointC2SReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		forceBackToSpawnPointC2SReliableMsg.Consumed = (num5 & 1) != 0;
		forceBackToSpawnPointC2SReliableMsg.UnDiscard = (num5 & 2) != 0;
		forceBackToSpawnPointC2SReliableMsg.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
