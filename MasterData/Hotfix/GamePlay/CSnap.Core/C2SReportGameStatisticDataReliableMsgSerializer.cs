#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class C2SReportGameStatisticDataReliableMsgSerializer : ComponentSerializer<C2SReportGameStatisticDataReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 81;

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
		client_event_disconnect client_event_disconnect2 = lhs.ReadValueType<client_event_disconnect>();
		client_event_disconnect client_event_disconnect3 = rhs.ReadValueType<client_event_disconnect>();
		flag = flag && client_event_disconnect2.ValueEquals(client_event_disconnect3);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, client_event_disconnect2, client_event_disconnect3);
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
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		C2SReportGameStatisticDataReliableMsg c2SReportGameStatisticDataReliableMsg = ComponentSerializer<C2SReportGameStatisticDataReliableMsg>.Cast(lhs);
		C2SReportGameStatisticDataReliableMsg c2SReportGameStatisticDataReliableMsg2 = ComponentSerializer<C2SReportGameStatisticDataReliableMsg>.Cast(rhs);
		if (c2SReportGameStatisticDataReliableMsg == null || c2SReportGameStatisticDataReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && c2SReportGameStatisticDataReliableMsg.PlayerID.Equals(c2SReportGameStatisticDataReliableMsg2.PlayerID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportGameStatisticDataReliableMsg.ConnectId.Equals(c2SReportGameStatisticDataReliableMsg2.ConnectId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportGameStatisticDataReliableMsg.EventDisconnect.ValueEquals(c2SReportGameStatisticDataReliableMsg2.EventDisconnect);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportGameStatisticDataReliableMsg.Consumed.Equals(c2SReportGameStatisticDataReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportGameStatisticDataReliableMsg.RequestFrame.Equals(c2SReportGameStatisticDataReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportGameStatisticDataReliableMsg.CheckEntityID.Equals(c2SReportGameStatisticDataReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportGameStatisticDataReliableMsg.CheckKeepFrame.Equals(c2SReportGameStatisticDataReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportGameStatisticDataReliableMsg.UnDiscard.Equals(c2SReportGameStatisticDataReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && c2SReportGameStatisticDataReliableMsg.WaitCheckEntity.Equals(c2SReportGameStatisticDataReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		C2SReportGameStatisticDataReliableMsg c2SReportGameStatisticDataReliableMsg = ComponentSerializer<C2SReportGameStatisticDataReliableMsg>.Cast(from);
		C2SReportGameStatisticDataReliableMsg c2SReportGameStatisticDataReliableMsg2 = ComponentSerializer<C2SReportGameStatisticDataReliableMsg>.Cast(to);
		if (c2SReportGameStatisticDataReliableMsg != null && c2SReportGameStatisticDataReliableMsg2 != null)
		{
			c2SReportGameStatisticDataReliableMsg2.PlayerID = c2SReportGameStatisticDataReliableMsg.PlayerID;
			c2SReportGameStatisticDataReliableMsg2.ConnectId = c2SReportGameStatisticDataReliableMsg.ConnectId;
			c2SReportGameStatisticDataReliableMsg2.EventDisconnect = c2SReportGameStatisticDataReliableMsg.EventDisconnect;
			c2SReportGameStatisticDataReliableMsg2.Consumed = c2SReportGameStatisticDataReliableMsg.Consumed;
			c2SReportGameStatisticDataReliableMsg2.RequestFrame = c2SReportGameStatisticDataReliableMsg.RequestFrame;
			c2SReportGameStatisticDataReliableMsg2.CheckEntityID = c2SReportGameStatisticDataReliableMsg.CheckEntityID;
			c2SReportGameStatisticDataReliableMsg2.CheckKeepFrame = c2SReportGameStatisticDataReliableMsg.CheckKeepFrame;
			c2SReportGameStatisticDataReliableMsg2.UnDiscard = c2SReportGameStatisticDataReliableMsg.UnDiscard;
			c2SReportGameStatisticDataReliableMsg2.WaitCheckEntity = c2SReportGameStatisticDataReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		C2SReportGameStatisticDataReliableMsg c2SReportGameStatisticDataReliableMsg = ComponentSerializer<C2SReportGameStatisticDataReliableMsg>.Cast(component);
		if (c2SReportGameStatisticDataReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(c2SReportGameStatisticDataReliableMsg.PlayerID);
			stream.AddUInt(c2SReportGameStatisticDataReliableMsg.ConnectId);
			stream.AddValueType(c2SReportGameStatisticDataReliableMsg.EventDisconnect);
			stream.AddUInt(c2SReportGameStatisticDataReliableMsg.RequestFrame);
			stream.AddUInt(c2SReportGameStatisticDataReliableMsg.CheckEntityID);
			stream.AddUInt(c2SReportGameStatisticDataReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (c2SReportGameStatisticDataReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (c2SReportGameStatisticDataReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (c2SReportGameStatisticDataReliableMsg.WaitCheckEntity)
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
		C2SReportGameStatisticDataReliableMsg c2SReportGameStatisticDataReliableMsg = ComponentSerializer<C2SReportGameStatisticDataReliableMsg>.Cast(component);
		if (c2SReportGameStatisticDataReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != c2SReportGameStatisticDataReliableMsg.PlayerID)
		{
			c2SReportGameStatisticDataReliableMsg.PlayerID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != c2SReportGameStatisticDataReliableMsg.ConnectId)
		{
			c2SReportGameStatisticDataReliableMsg.ConnectId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		client_event_disconnect client_event_disconnect2 = stream.ReadValueType<client_event_disconnect>();
		if (!client_event_disconnect2.ValueEquals(c2SReportGameStatisticDataReliableMsg.EventDisconnect))
		{
			c2SReportGameStatisticDataReliableMsg.EventDisconnect = client_event_disconnect2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != c2SReportGameStatisticDataReliableMsg.RequestFrame)
		{
			c2SReportGameStatisticDataReliableMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != c2SReportGameStatisticDataReliableMsg.CheckEntityID)
		{
			c2SReportGameStatisticDataReliableMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != c2SReportGameStatisticDataReliableMsg.CheckKeepFrame)
		{
			c2SReportGameStatisticDataReliableMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		c2SReportGameStatisticDataReliableMsg.Consumed = (num6 & 1) != 0;
		c2SReportGameStatisticDataReliableMsg.UnDiscard = (num6 & 2) != 0;
		c2SReportGameStatisticDataReliableMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
