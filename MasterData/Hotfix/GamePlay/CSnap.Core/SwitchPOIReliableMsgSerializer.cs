#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SwitchPOIReliableMsgSerializer : ComponentSerializer<SwitchPOIReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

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
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SwitchPOIReliableMsg switchPOIReliableMsg = ComponentSerializer<SwitchPOIReliableMsg>.Cast(lhs);
		SwitchPOIReliableMsg switchPOIReliableMsg2 = ComponentSerializer<SwitchPOIReliableMsg>.Cast(rhs);
		if (switchPOIReliableMsg == null || switchPOIReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && switchPOIReliableMsg.POIId.Equals(switchPOIReliableMsg2.POIId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchPOIReliableMsg.ExtendModeId.Equals(switchPOIReliableMsg2.ExtendModeId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchPOIReliableMsg.OldPOIId.Equals(switchPOIReliableMsg2.OldPOIId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchPOIReliableMsg.OldExtendModeId.Equals(switchPOIReliableMsg2.OldExtendModeId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchPOIReliableMsg.Consumed.Equals(switchPOIReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchPOIReliableMsg.RequestFrame.Equals(switchPOIReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchPOIReliableMsg.CheckEntityID.Equals(switchPOIReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchPOIReliableMsg.CheckKeepFrame.Equals(switchPOIReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && switchPOIReliableMsg.UnDiscard.Equals(switchPOIReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && switchPOIReliableMsg.WaitCheckEntity.Equals(switchPOIReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SwitchPOIReliableMsg switchPOIReliableMsg = ComponentSerializer<SwitchPOIReliableMsg>.Cast(from);
		SwitchPOIReliableMsg switchPOIReliableMsg2 = ComponentSerializer<SwitchPOIReliableMsg>.Cast(to);
		if (switchPOIReliableMsg != null && switchPOIReliableMsg2 != null)
		{
			switchPOIReliableMsg2.POIId = switchPOIReliableMsg.POIId;
			switchPOIReliableMsg2.ExtendModeId = switchPOIReliableMsg.ExtendModeId;
			switchPOIReliableMsg2.OldPOIId = switchPOIReliableMsg.OldPOIId;
			switchPOIReliableMsg2.OldExtendModeId = switchPOIReliableMsg.OldExtendModeId;
			switchPOIReliableMsg2.Consumed = switchPOIReliableMsg.Consumed;
			switchPOIReliableMsg2.RequestFrame = switchPOIReliableMsg.RequestFrame;
			switchPOIReliableMsg2.CheckEntityID = switchPOIReliableMsg.CheckEntityID;
			switchPOIReliableMsg2.CheckKeepFrame = switchPOIReliableMsg.CheckKeepFrame;
			switchPOIReliableMsg2.UnDiscard = switchPOIReliableMsg.UnDiscard;
			switchPOIReliableMsg2.WaitCheckEntity = switchPOIReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SwitchPOIReliableMsg switchPOIReliableMsg = ComponentSerializer<SwitchPOIReliableMsg>.Cast(component);
		if (switchPOIReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(switchPOIReliableMsg.POIId);
			stream.AddUInt(switchPOIReliableMsg.ExtendModeId);
			stream.AddUInt(switchPOIReliableMsg.OldPOIId);
			stream.AddUInt(switchPOIReliableMsg.OldExtendModeId);
			stream.AddUInt(switchPOIReliableMsg.RequestFrame);
			stream.AddUInt(switchPOIReliableMsg.CheckEntityID);
			stream.AddUInt(switchPOIReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (switchPOIReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (switchPOIReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (switchPOIReliableMsg.WaitCheckEntity)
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
		SwitchPOIReliableMsg switchPOIReliableMsg = ComponentSerializer<SwitchPOIReliableMsg>.Cast(component);
		if (switchPOIReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != switchPOIReliableMsg.POIId)
		{
			switchPOIReliableMsg.POIId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != switchPOIReliableMsg.ExtendModeId)
		{
			switchPOIReliableMsg.ExtendModeId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != switchPOIReliableMsg.OldPOIId)
		{
			switchPOIReliableMsg.OldPOIId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != switchPOIReliableMsg.OldExtendModeId)
		{
			switchPOIReliableMsg.OldExtendModeId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != switchPOIReliableMsg.RequestFrame)
		{
			switchPOIReliableMsg.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != switchPOIReliableMsg.CheckEntityID)
		{
			switchPOIReliableMsg.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != switchPOIReliableMsg.CheckKeepFrame)
		{
			switchPOIReliableMsg.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		switchPOIReliableMsg.Consumed = (num8 & 1) != 0;
		switchPOIReliableMsg.UnDiscard = (num8 & 2) != 0;
		switchPOIReliableMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
