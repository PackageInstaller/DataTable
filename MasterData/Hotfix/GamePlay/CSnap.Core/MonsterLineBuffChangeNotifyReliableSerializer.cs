#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class MonsterLineBuffChangeNotifyReliableSerializer : ComponentSerializer<MonsterLineBuffChangeNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 14;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<MonsterLineEnhanceBuffData>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<MonsterLineEnhanceBuffData>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterLineBuffChangeNotifyReliable monsterLineBuffChangeNotifyReliable = ComponentSerializer<MonsterLineBuffChangeNotifyReliable>.Cast(lhs);
		MonsterLineBuffChangeNotifyReliable monsterLineBuffChangeNotifyReliable2 = ComponentSerializer<MonsterLineBuffChangeNotifyReliable>.Cast(rhs);
		if (monsterLineBuffChangeNotifyReliable == null || monsterLineBuffChangeNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && monsterLineBuffChangeNotifyReliable.TeamMonsterBuffData == monsterLineBuffChangeNotifyReliable2.TeamMonsterBuffData;
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLineBuffChangeNotifyReliable.Consumed.Equals(monsterLineBuffChangeNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLineBuffChangeNotifyReliable.RequestFrame.Equals(monsterLineBuffChangeNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLineBuffChangeNotifyReliable.CheckEntityID.Equals(monsterLineBuffChangeNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLineBuffChangeNotifyReliable.CheckKeepFrame.Equals(monsterLineBuffChangeNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterLineBuffChangeNotifyReliable.UnDiscard.Equals(monsterLineBuffChangeNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && monsterLineBuffChangeNotifyReliable.WaitCheckEntity.Equals(monsterLineBuffChangeNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterLineBuffChangeNotifyReliable monsterLineBuffChangeNotifyReliable = ComponentSerializer<MonsterLineBuffChangeNotifyReliable>.Cast(from);
		MonsterLineBuffChangeNotifyReliable monsterLineBuffChangeNotifyReliable2 = ComponentSerializer<MonsterLineBuffChangeNotifyReliable>.Cast(to);
		if (monsterLineBuffChangeNotifyReliable == null || monsterLineBuffChangeNotifyReliable2 == null)
		{
			return;
		}
		monsterLineBuffChangeNotifyReliable2.TeamMonsterBuffData.Clear();
		foreach (MonsterLineEnhanceBuffData teamMonsterBuffDatum in monsterLineBuffChangeNotifyReliable.TeamMonsterBuffData)
		{
			monsterLineBuffChangeNotifyReliable2.TeamMonsterBuffData.Add(teamMonsterBuffDatum);
		}
		monsterLineBuffChangeNotifyReliable2.TeamMonsterBuffData.Version = monsterLineBuffChangeNotifyReliable.TeamMonsterBuffData.Version;
		monsterLineBuffChangeNotifyReliable2.Consumed = monsterLineBuffChangeNotifyReliable.Consumed;
		monsterLineBuffChangeNotifyReliable2.RequestFrame = monsterLineBuffChangeNotifyReliable.RequestFrame;
		monsterLineBuffChangeNotifyReliable2.CheckEntityID = monsterLineBuffChangeNotifyReliable.CheckEntityID;
		monsterLineBuffChangeNotifyReliable2.CheckKeepFrame = monsterLineBuffChangeNotifyReliable.CheckKeepFrame;
		monsterLineBuffChangeNotifyReliable2.UnDiscard = monsterLineBuffChangeNotifyReliable.UnDiscard;
		monsterLineBuffChangeNotifyReliable2.WaitCheckEntity = monsterLineBuffChangeNotifyReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MonsterLineBuffChangeNotifyReliable monsterLineBuffChangeNotifyReliable = ComponentSerializer<MonsterLineBuffChangeNotifyReliable>.Cast(component);
		if (monsterLineBuffChangeNotifyReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(monsterLineBuffChangeNotifyReliable.TeamMonsterBuffData);
			stream.AddUInt(monsterLineBuffChangeNotifyReliable.RequestFrame);
			stream.AddUInt(monsterLineBuffChangeNotifyReliable.CheckEntityID);
			stream.AddUInt(monsterLineBuffChangeNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (monsterLineBuffChangeNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (monsterLineBuffChangeNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (monsterLineBuffChangeNotifyReliable.WaitCheckEntity)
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
		MonsterLineBuffChangeNotifyReliable monsterLineBuffChangeNotifyReliable = ComponentSerializer<MonsterLineBuffChangeNotifyReliable>.Cast(component);
		if (monsterLineBuffChangeNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueVersionList(monsterLineBuffChangeNotifyReliable.TeamMonsterBuffData);
		}
		else
		{
			stream.ReadValueVersionList(monsterLineBuffChangeNotifyReliable.TeamMonsterBuffData);
		}
		uint num = stream.ReadUInt();
		if (num != monsterLineBuffChangeNotifyReliable.RequestFrame)
		{
			monsterLineBuffChangeNotifyReliable.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != monsterLineBuffChangeNotifyReliable.CheckEntityID)
		{
			monsterLineBuffChangeNotifyReliable.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != monsterLineBuffChangeNotifyReliable.CheckKeepFrame)
		{
			monsterLineBuffChangeNotifyReliable.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		monsterLineBuffChangeNotifyReliable.Consumed = (num4 & 1) != 0;
		monsterLineBuffChangeNotifyReliable.UnDiscard = (num4 & 2) != 0;
		monsterLineBuffChangeNotifyReliable.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
