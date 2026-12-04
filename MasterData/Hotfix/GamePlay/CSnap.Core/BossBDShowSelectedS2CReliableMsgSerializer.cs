#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class BossBDShowSelectedS2CReliableMsgSerializer : ComponentSerializer<BossBDShowSelectedS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 26;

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
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, version, version2);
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
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BossBDShowSelectedS2CReliableMsg bossBDShowSelectedS2CReliableMsg = ComponentSerializer<BossBDShowSelectedS2CReliableMsg>.Cast(lhs);
		BossBDShowSelectedS2CReliableMsg bossBDShowSelectedS2CReliableMsg2 = ComponentSerializer<BossBDShowSelectedS2CReliableMsg>.Cast(rhs);
		if (bossBDShowSelectedS2CReliableMsg == null || bossBDShowSelectedS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && bossBDShowSelectedS2CReliableMsg.playerEntityId.Equals(bossBDShowSelectedS2CReliableMsg2.playerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedS2CReliableMsg.roleEntityId.Equals(bossBDShowSelectedS2CReliableMsg2.roleEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedS2CReliableMsg.curIDMS.Equals(bossBDShowSelectedS2CReliableMsg2.curIDMS);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedS2CReliableMsg.BossBDSelectedList == bossBDShowSelectedS2CReliableMsg2.BossBDSelectedList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedS2CReliableMsg.Consumed.Equals(bossBDShowSelectedS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedS2CReliableMsg.RequestFrame.Equals(bossBDShowSelectedS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedS2CReliableMsg.CheckEntityID.Equals(bossBDShowSelectedS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedS2CReliableMsg.CheckKeepFrame.Equals(bossBDShowSelectedS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && bossBDShowSelectedS2CReliableMsg.UnDiscard.Equals(bossBDShowSelectedS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && bossBDShowSelectedS2CReliableMsg.WaitCheckEntity.Equals(bossBDShowSelectedS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BossBDShowSelectedS2CReliableMsg bossBDShowSelectedS2CReliableMsg = ComponentSerializer<BossBDShowSelectedS2CReliableMsg>.Cast(from);
		BossBDShowSelectedS2CReliableMsg bossBDShowSelectedS2CReliableMsg2 = ComponentSerializer<BossBDShowSelectedS2CReliableMsg>.Cast(to);
		if (bossBDShowSelectedS2CReliableMsg == null || bossBDShowSelectedS2CReliableMsg2 == null)
		{
			return;
		}
		bossBDShowSelectedS2CReliableMsg2.playerEntityId = bossBDShowSelectedS2CReliableMsg.playerEntityId;
		bossBDShowSelectedS2CReliableMsg2.roleEntityId = bossBDShowSelectedS2CReliableMsg.roleEntityId;
		bossBDShowSelectedS2CReliableMsg2.curIDMS = bossBDShowSelectedS2CReliableMsg.curIDMS;
		bossBDShowSelectedS2CReliableMsg2.BossBDSelectedList.Clear();
		foreach (int bossBDSelected in bossBDShowSelectedS2CReliableMsg.BossBDSelectedList)
		{
			bossBDShowSelectedS2CReliableMsg2.BossBDSelectedList.Add(bossBDSelected);
		}
		bossBDShowSelectedS2CReliableMsg2.BossBDSelectedList.Version = bossBDShowSelectedS2CReliableMsg.BossBDSelectedList.Version;
		bossBDShowSelectedS2CReliableMsg2.Consumed = bossBDShowSelectedS2CReliableMsg.Consumed;
		bossBDShowSelectedS2CReliableMsg2.RequestFrame = bossBDShowSelectedS2CReliableMsg.RequestFrame;
		bossBDShowSelectedS2CReliableMsg2.CheckEntityID = bossBDShowSelectedS2CReliableMsg.CheckEntityID;
		bossBDShowSelectedS2CReliableMsg2.CheckKeepFrame = bossBDShowSelectedS2CReliableMsg.CheckKeepFrame;
		bossBDShowSelectedS2CReliableMsg2.UnDiscard = bossBDShowSelectedS2CReliableMsg.UnDiscard;
		bossBDShowSelectedS2CReliableMsg2.WaitCheckEntity = bossBDShowSelectedS2CReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BossBDShowSelectedS2CReliableMsg bossBDShowSelectedS2CReliableMsg = ComponentSerializer<BossBDShowSelectedS2CReliableMsg>.Cast(component);
		if (bossBDShowSelectedS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(bossBDShowSelectedS2CReliableMsg.playerEntityId);
			stream.AddUInt(bossBDShowSelectedS2CReliableMsg.roleEntityId);
			stream.AddUInt(bossBDShowSelectedS2CReliableMsg.curIDMS);
			stream.AddValueVersionList(bossBDShowSelectedS2CReliableMsg.BossBDSelectedList);
			stream.AddUInt(bossBDShowSelectedS2CReliableMsg.RequestFrame);
			stream.AddUInt(bossBDShowSelectedS2CReliableMsg.CheckEntityID);
			stream.AddUInt(bossBDShowSelectedS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (bossBDShowSelectedS2CReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (bossBDShowSelectedS2CReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (bossBDShowSelectedS2CReliableMsg.WaitCheckEntity)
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
		BossBDShowSelectedS2CReliableMsg bossBDShowSelectedS2CReliableMsg = ComponentSerializer<BossBDShowSelectedS2CReliableMsg>.Cast(component);
		if (bossBDShowSelectedS2CReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != bossBDShowSelectedS2CReliableMsg.playerEntityId)
		{
			bossBDShowSelectedS2CReliableMsg.playerEntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != bossBDShowSelectedS2CReliableMsg.roleEntityId)
		{
			bossBDShowSelectedS2CReliableMsg.roleEntityId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != bossBDShowSelectedS2CReliableMsg.curIDMS)
		{
			bossBDShowSelectedS2CReliableMsg.curIDMS = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(bossBDShowSelectedS2CReliableMsg.BossBDSelectedList);
		}
		else
		{
			stream.ReadValueVersionList(bossBDShowSelectedS2CReliableMsg.BossBDSelectedList);
		}
		uint num4 = stream.ReadUInt();
		if (num4 != bossBDShowSelectedS2CReliableMsg.RequestFrame)
		{
			bossBDShowSelectedS2CReliableMsg.RequestFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != bossBDShowSelectedS2CReliableMsg.CheckEntityID)
		{
			bossBDShowSelectedS2CReliableMsg.CheckEntityID = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != bossBDShowSelectedS2CReliableMsg.CheckKeepFrame)
		{
			bossBDShowSelectedS2CReliableMsg.CheckKeepFrame = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		bossBDShowSelectedS2CReliableMsg.Consumed = (num7 & 1) != 0;
		bossBDShowSelectedS2CReliableMsg.UnDiscard = (num7 & 2) != 0;
		bossBDShowSelectedS2CReliableMsg.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
