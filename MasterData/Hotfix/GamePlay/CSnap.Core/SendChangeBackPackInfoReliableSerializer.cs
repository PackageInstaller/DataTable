#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SendChangeBackPackInfoReliableSerializer : ComponentSerializer<SendChangeBackPackInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 33;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		EBackPackItemType eBackPackItemType = (EBackPackItemType)lhs.ReadInt();
		EBackPackItemType eBackPackItemType2 = (EBackPackItemType)rhs.ReadInt();
		flag = flag && eBackPackItemType.ValueEquals(eBackPackItemType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, eBackPackItemType, eBackPackItemType2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		EEnterBackPackWay eEnterBackPackWay = (EEnterBackPackWay)lhs.ReadInt();
		EEnterBackPackWay eEnterBackPackWay2 = (EEnterBackPackWay)rhs.ReadInt();
		flag = flag && eEnterBackPackWay.ValueEquals(eEnterBackPackWay2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, eEnterBackPackWay, eEnterBackPackWay2);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendChangeBackPackInfoReliable sendChangeBackPackInfoReliable = ComponentSerializer<SendChangeBackPackInfoReliable>.Cast(lhs);
		SendChangeBackPackInfoReliable sendChangeBackPackInfoReliable2 = ComponentSerializer<SendChangeBackPackInfoReliable>.Cast(rhs);
		if (sendChangeBackPackInfoReliable == null || sendChangeBackPackInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendChangeBackPackInfoReliable.BackPackItemType.ValueEquals(sendChangeBackPackInfoReliable2.BackPackItemType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.TargetEntityId.Equals(sendChangeBackPackInfoReliable2.TargetEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.ItemId.Equals(sendChangeBackPackInfoReliable2.ItemId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.ChangeNum.Equals(sendChangeBackPackInfoReliable2.ChangeNum);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.EnterBackPackWay.ValueEquals(sendChangeBackPackInfoReliable2.EnterBackPackWay);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.Consumed.Equals(sendChangeBackPackInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.RequestFrame.Equals(sendChangeBackPackInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.CheckEntityID.Equals(sendChangeBackPackInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.CheckKeepFrame.Equals(sendChangeBackPackInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeBackPackInfoReliable.UnDiscard.Equals(sendChangeBackPackInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendChangeBackPackInfoReliable.WaitCheckEntity.Equals(sendChangeBackPackInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendChangeBackPackInfoReliable sendChangeBackPackInfoReliable = ComponentSerializer<SendChangeBackPackInfoReliable>.Cast(from);
		SendChangeBackPackInfoReliable sendChangeBackPackInfoReliable2 = ComponentSerializer<SendChangeBackPackInfoReliable>.Cast(to);
		if (sendChangeBackPackInfoReliable != null && sendChangeBackPackInfoReliable2 != null)
		{
			sendChangeBackPackInfoReliable2.BackPackItemType = sendChangeBackPackInfoReliable.BackPackItemType;
			sendChangeBackPackInfoReliable2.TargetEntityId = sendChangeBackPackInfoReliable.TargetEntityId;
			sendChangeBackPackInfoReliable2.ItemId = sendChangeBackPackInfoReliable.ItemId;
			sendChangeBackPackInfoReliable2.ChangeNum = sendChangeBackPackInfoReliable.ChangeNum;
			sendChangeBackPackInfoReliable2.EnterBackPackWay = sendChangeBackPackInfoReliable.EnterBackPackWay;
			sendChangeBackPackInfoReliable2.Consumed = sendChangeBackPackInfoReliable.Consumed;
			sendChangeBackPackInfoReliable2.RequestFrame = sendChangeBackPackInfoReliable.RequestFrame;
			sendChangeBackPackInfoReliable2.CheckEntityID = sendChangeBackPackInfoReliable.CheckEntityID;
			sendChangeBackPackInfoReliable2.CheckKeepFrame = sendChangeBackPackInfoReliable.CheckKeepFrame;
			sendChangeBackPackInfoReliable2.UnDiscard = sendChangeBackPackInfoReliable.UnDiscard;
			sendChangeBackPackInfoReliable2.WaitCheckEntity = sendChangeBackPackInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendChangeBackPackInfoReliable sendChangeBackPackInfoReliable = ComponentSerializer<SendChangeBackPackInfoReliable>.Cast(component);
		if (sendChangeBackPackInfoReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)sendChangeBackPackInfoReliable.BackPackItemType);
			stream.AddUInt(sendChangeBackPackInfoReliable.TargetEntityId);
			stream.AddInt(sendChangeBackPackInfoReliable.ItemId);
			stream.AddInt(sendChangeBackPackInfoReliable.ChangeNum);
			stream.AddInt((int)sendChangeBackPackInfoReliable.EnterBackPackWay);
			stream.AddUInt(sendChangeBackPackInfoReliable.RequestFrame);
			stream.AddUInt(sendChangeBackPackInfoReliable.CheckEntityID);
			stream.AddUInt(sendChangeBackPackInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendChangeBackPackInfoReliable.Consumed)
			{
				num |= 1;
			}
			if (sendChangeBackPackInfoReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendChangeBackPackInfoReliable.WaitCheckEntity)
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
		SendChangeBackPackInfoReliable sendChangeBackPackInfoReliable = ComponentSerializer<SendChangeBackPackInfoReliable>.Cast(component);
		if (sendChangeBackPackInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		EBackPackItemType eBackPackItemType = (EBackPackItemType)stream.ReadInt();
		if (eBackPackItemType != sendChangeBackPackInfoReliable.BackPackItemType)
		{
			sendChangeBackPackInfoReliable.BackPackItemType = eBackPackItemType;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != sendChangeBackPackInfoReliable.TargetEntityId)
		{
			sendChangeBackPackInfoReliable.TargetEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != sendChangeBackPackInfoReliable.ItemId)
		{
			sendChangeBackPackInfoReliable.ItemId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != sendChangeBackPackInfoReliable.ChangeNum)
		{
			sendChangeBackPackInfoReliable.ChangeNum = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		EEnterBackPackWay eEnterBackPackWay = (EEnterBackPackWay)stream.ReadInt();
		if (eEnterBackPackWay != sendChangeBackPackInfoReliable.EnterBackPackWay)
		{
			sendChangeBackPackInfoReliable.EnterBackPackWay = eEnterBackPackWay;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendChangeBackPackInfoReliable.RequestFrame)
		{
			sendChangeBackPackInfoReliable.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendChangeBackPackInfoReliable.CheckEntityID)
		{
			sendChangeBackPackInfoReliable.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendChangeBackPackInfoReliable.CheckKeepFrame)
		{
			sendChangeBackPackInfoReliable.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		sendChangeBackPackInfoReliable.Consumed = (num7 & 1) != 0;
		sendChangeBackPackInfoReliable.UnDiscard = (num7 & 2) != 0;
		sendChangeBackPackInfoReliable.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
