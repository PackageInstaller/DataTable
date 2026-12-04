#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class C2SReportPkgLossReliableMsgSerializer : ComponentSerializer<C2SReportPkgLossReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 30;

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
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<StatusEffectOverTimeRecord>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<StatusEffectOverTimeRecord>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version, version2);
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
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		C2SReportPkgLossReliableMsg c2SReportPkgLossReliableMsg = ComponentSerializer<C2SReportPkgLossReliableMsg>.Cast(lhs);
		C2SReportPkgLossReliableMsg c2SReportPkgLossReliableMsg2 = ComponentSerializer<C2SReportPkgLossReliableMsg>.Cast(rhs);
		if (c2SReportPkgLossReliableMsg == null || c2SReportPkgLossReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && c2SReportPkgLossReliableMsg.ConnectId.Equals(c2SReportPkgLossReliableMsg2.ConnectId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.RoleId.Equals(c2SReportPkgLossReliableMsg2.RoleId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.ServerPkgNumber.Equals(c2SReportPkgLossReliableMsg2.ServerPkgNumber);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.ClientPkgNumber.Equals(c2SReportPkgLossReliableMsg2.ClientPkgNumber);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.StatusEffectOvertimeList == c2SReportPkgLossReliableMsg2.StatusEffectOvertimeList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.Consumed.Equals(c2SReportPkgLossReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.RequestFrame.Equals(c2SReportPkgLossReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.CheckEntityID.Equals(c2SReportPkgLossReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.CheckKeepFrame.Equals(c2SReportPkgLossReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && c2SReportPkgLossReliableMsg.UnDiscard.Equals(c2SReportPkgLossReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && c2SReportPkgLossReliableMsg.WaitCheckEntity.Equals(c2SReportPkgLossReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		C2SReportPkgLossReliableMsg c2SReportPkgLossReliableMsg = ComponentSerializer<C2SReportPkgLossReliableMsg>.Cast(from);
		C2SReportPkgLossReliableMsg c2SReportPkgLossReliableMsg2 = ComponentSerializer<C2SReportPkgLossReliableMsg>.Cast(to);
		if (c2SReportPkgLossReliableMsg == null || c2SReportPkgLossReliableMsg2 == null)
		{
			return;
		}
		c2SReportPkgLossReliableMsg2.ConnectId = c2SReportPkgLossReliableMsg.ConnectId;
		c2SReportPkgLossReliableMsg2.RoleId = c2SReportPkgLossReliableMsg.RoleId;
		c2SReportPkgLossReliableMsg2.ServerPkgNumber = c2SReportPkgLossReliableMsg.ServerPkgNumber;
		c2SReportPkgLossReliableMsg2.ClientPkgNumber = c2SReportPkgLossReliableMsg.ClientPkgNumber;
		c2SReportPkgLossReliableMsg2.StatusEffectOvertimeList.Clear();
		foreach (StatusEffectOverTimeRecord statusEffectOvertime in c2SReportPkgLossReliableMsg.StatusEffectOvertimeList)
		{
			c2SReportPkgLossReliableMsg2.StatusEffectOvertimeList.Add(statusEffectOvertime);
		}
		c2SReportPkgLossReliableMsg2.StatusEffectOvertimeList.Version = c2SReportPkgLossReliableMsg.StatusEffectOvertimeList.Version;
		c2SReportPkgLossReliableMsg2.Consumed = c2SReportPkgLossReliableMsg.Consumed;
		c2SReportPkgLossReliableMsg2.RequestFrame = c2SReportPkgLossReliableMsg.RequestFrame;
		c2SReportPkgLossReliableMsg2.CheckEntityID = c2SReportPkgLossReliableMsg.CheckEntityID;
		c2SReportPkgLossReliableMsg2.CheckKeepFrame = c2SReportPkgLossReliableMsg.CheckKeepFrame;
		c2SReportPkgLossReliableMsg2.UnDiscard = c2SReportPkgLossReliableMsg.UnDiscard;
		c2SReportPkgLossReliableMsg2.WaitCheckEntity = c2SReportPkgLossReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		C2SReportPkgLossReliableMsg c2SReportPkgLossReliableMsg = ComponentSerializer<C2SReportPkgLossReliableMsg>.Cast(component);
		if (c2SReportPkgLossReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(c2SReportPkgLossReliableMsg.ConnectId);
			stream.AddUInt(c2SReportPkgLossReliableMsg.RoleId);
			stream.AddUInt(c2SReportPkgLossReliableMsg.ServerPkgNumber);
			stream.AddUInt(c2SReportPkgLossReliableMsg.ClientPkgNumber);
			stream.AddValueVersionList(c2SReportPkgLossReliableMsg.StatusEffectOvertimeList);
			stream.AddUInt(c2SReportPkgLossReliableMsg.RequestFrame);
			stream.AddUInt(c2SReportPkgLossReliableMsg.CheckEntityID);
			stream.AddUInt(c2SReportPkgLossReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (c2SReportPkgLossReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (c2SReportPkgLossReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (c2SReportPkgLossReliableMsg.WaitCheckEntity)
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
		C2SReportPkgLossReliableMsg c2SReportPkgLossReliableMsg = ComponentSerializer<C2SReportPkgLossReliableMsg>.Cast(component);
		if (c2SReportPkgLossReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != c2SReportPkgLossReliableMsg.ConnectId)
		{
			c2SReportPkgLossReliableMsg.ConnectId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != c2SReportPkgLossReliableMsg.RoleId)
		{
			c2SReportPkgLossReliableMsg.RoleId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != c2SReportPkgLossReliableMsg.ServerPkgNumber)
		{
			c2SReportPkgLossReliableMsg.ServerPkgNumber = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != c2SReportPkgLossReliableMsg.ClientPkgNumber)
		{
			c2SReportPkgLossReliableMsg.ClientPkgNumber = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(c2SReportPkgLossReliableMsg.StatusEffectOvertimeList);
		}
		else
		{
			stream.ReadValueVersionList(c2SReportPkgLossReliableMsg.StatusEffectOvertimeList);
		}
		uint num5 = stream.ReadUInt();
		if (num5 != c2SReportPkgLossReliableMsg.RequestFrame)
		{
			c2SReportPkgLossReliableMsg.RequestFrame = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != c2SReportPkgLossReliableMsg.CheckEntityID)
		{
			c2SReportPkgLossReliableMsg.CheckEntityID = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != c2SReportPkgLossReliableMsg.CheckKeepFrame)
		{
			c2SReportPkgLossReliableMsg.CheckKeepFrame = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		c2SReportPkgLossReliableMsg.Consumed = (num8 & 1) != 0;
		c2SReportPkgLossReliableMsg.UnDiscard = (num8 & 2) != 0;
		c2SReportPkgLossReliableMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
