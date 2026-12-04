#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2CMatchPhaseChangeReliableMsgSerializer : ComponentSerializer<S2CMatchPhaseChangeReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EGameMatchPhase eGameMatchPhase = (EGameMatchPhase)lhs.ReadUShort();
		EGameMatchPhase eGameMatchPhase2 = (EGameMatchPhase)rhs.ReadUShort();
		flag = flag && eGameMatchPhase.ValueEquals(eGameMatchPhase2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eGameMatchPhase, eGameMatchPhase2);
			return flag;
		}
		EGameMatchPhase eGameMatchPhase3 = (EGameMatchPhase)lhs.ReadUShort();
		EGameMatchPhase eGameMatchPhase4 = (EGameMatchPhase)rhs.ReadUShort();
		flag = flag && eGameMatchPhase3.ValueEquals(eGameMatchPhase4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, eGameMatchPhase3, eGameMatchPhase4);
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
		S2CMatchPhaseChangeReliableMsg s2CMatchPhaseChangeReliableMsg = ComponentSerializer<S2CMatchPhaseChangeReliableMsg>.Cast(lhs);
		S2CMatchPhaseChangeReliableMsg s2CMatchPhaseChangeReliableMsg2 = ComponentSerializer<S2CMatchPhaseChangeReliableMsg>.Cast(rhs);
		if (s2CMatchPhaseChangeReliableMsg == null || s2CMatchPhaseChangeReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && s2CMatchPhaseChangeReliableMsg.OldMatchPhase.ValueEquals(s2CMatchPhaseChangeReliableMsg2.OldMatchPhase);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMatchPhaseChangeReliableMsg.NewMatchPhase.ValueEquals(s2CMatchPhaseChangeReliableMsg2.NewMatchPhase);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMatchPhaseChangeReliableMsg.Consumed.Equals(s2CMatchPhaseChangeReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMatchPhaseChangeReliableMsg.RequestFrame.Equals(s2CMatchPhaseChangeReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMatchPhaseChangeReliableMsg.CheckEntityID.Equals(s2CMatchPhaseChangeReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMatchPhaseChangeReliableMsg.CheckKeepFrame.Equals(s2CMatchPhaseChangeReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CMatchPhaseChangeReliableMsg.UnDiscard.Equals(s2CMatchPhaseChangeReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CMatchPhaseChangeReliableMsg.WaitCheckEntity.Equals(s2CMatchPhaseChangeReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CMatchPhaseChangeReliableMsg s2CMatchPhaseChangeReliableMsg = ComponentSerializer<S2CMatchPhaseChangeReliableMsg>.Cast(from);
		S2CMatchPhaseChangeReliableMsg s2CMatchPhaseChangeReliableMsg2 = ComponentSerializer<S2CMatchPhaseChangeReliableMsg>.Cast(to);
		if (s2CMatchPhaseChangeReliableMsg != null && s2CMatchPhaseChangeReliableMsg2 != null)
		{
			s2CMatchPhaseChangeReliableMsg2.OldMatchPhase = s2CMatchPhaseChangeReliableMsg.OldMatchPhase;
			s2CMatchPhaseChangeReliableMsg2.NewMatchPhase = s2CMatchPhaseChangeReliableMsg.NewMatchPhase;
			s2CMatchPhaseChangeReliableMsg2.Consumed = s2CMatchPhaseChangeReliableMsg.Consumed;
			s2CMatchPhaseChangeReliableMsg2.RequestFrame = s2CMatchPhaseChangeReliableMsg.RequestFrame;
			s2CMatchPhaseChangeReliableMsg2.CheckEntityID = s2CMatchPhaseChangeReliableMsg.CheckEntityID;
			s2CMatchPhaseChangeReliableMsg2.CheckKeepFrame = s2CMatchPhaseChangeReliableMsg.CheckKeepFrame;
			s2CMatchPhaseChangeReliableMsg2.UnDiscard = s2CMatchPhaseChangeReliableMsg.UnDiscard;
			s2CMatchPhaseChangeReliableMsg2.WaitCheckEntity = s2CMatchPhaseChangeReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CMatchPhaseChangeReliableMsg s2CMatchPhaseChangeReliableMsg = ComponentSerializer<S2CMatchPhaseChangeReliableMsg>.Cast(component);
		if (s2CMatchPhaseChangeReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUShort((ushort)s2CMatchPhaseChangeReliableMsg.OldMatchPhase);
			stream.AddUShort((ushort)s2CMatchPhaseChangeReliableMsg.NewMatchPhase);
			stream.AddUInt(s2CMatchPhaseChangeReliableMsg.RequestFrame);
			stream.AddUInt(s2CMatchPhaseChangeReliableMsg.CheckEntityID);
			stream.AddUInt(s2CMatchPhaseChangeReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CMatchPhaseChangeReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (s2CMatchPhaseChangeReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (s2CMatchPhaseChangeReliableMsg.WaitCheckEntity)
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
		S2CMatchPhaseChangeReliableMsg s2CMatchPhaseChangeReliableMsg = ComponentSerializer<S2CMatchPhaseChangeReliableMsg>.Cast(component);
		if (s2CMatchPhaseChangeReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		EGameMatchPhase eGameMatchPhase = (EGameMatchPhase)stream.ReadUShort();
		if (eGameMatchPhase != s2CMatchPhaseChangeReliableMsg.OldMatchPhase)
		{
			s2CMatchPhaseChangeReliableMsg.OldMatchPhase = eGameMatchPhase;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		EGameMatchPhase eGameMatchPhase2 = (EGameMatchPhase)stream.ReadUShort();
		if (eGameMatchPhase2 != s2CMatchPhaseChangeReliableMsg.NewMatchPhase)
		{
			s2CMatchPhaseChangeReliableMsg.NewMatchPhase = eGameMatchPhase2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != s2CMatchPhaseChangeReliableMsg.RequestFrame)
		{
			s2CMatchPhaseChangeReliableMsg.RequestFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != s2CMatchPhaseChangeReliableMsg.CheckEntityID)
		{
			s2CMatchPhaseChangeReliableMsg.CheckEntityID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CMatchPhaseChangeReliableMsg.CheckKeepFrame)
		{
			s2CMatchPhaseChangeReliableMsg.CheckKeepFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		s2CMatchPhaseChangeReliableMsg.Consumed = (num4 & 1) != 0;
		s2CMatchPhaseChangeReliableMsg.UnDiscard = (num4 & 2) != 0;
		s2CMatchPhaseChangeReliableMsg.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
