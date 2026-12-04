#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SkillNotifyReliableSerializer : ComponentSerializer<SkillNotifyReliable>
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
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FAISKillNotifyData>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FAISKillNotifyData>(ref version2);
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
		SkillNotifyReliable skillNotifyReliable = ComponentSerializer<SkillNotifyReliable>.Cast(lhs);
		SkillNotifyReliable skillNotifyReliable2 = ComponentSerializer<SkillNotifyReliable>.Cast(rhs);
		if (skillNotifyReliable == null || skillNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && skillNotifyReliable.EntityId.Equals(skillNotifyReliable2.EntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && skillNotifyReliable.SkillDatas == skillNotifyReliable2.SkillDatas;
		if (!flag)
		{
			return flag;
		}
		flag = flag && skillNotifyReliable.Consumed.Equals(skillNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && skillNotifyReliable.RequestFrame.Equals(skillNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && skillNotifyReliable.CheckEntityID.Equals(skillNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && skillNotifyReliable.CheckKeepFrame.Equals(skillNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && skillNotifyReliable.UnDiscard.Equals(skillNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && skillNotifyReliable.WaitCheckEntity.Equals(skillNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SkillNotifyReliable skillNotifyReliable = ComponentSerializer<SkillNotifyReliable>.Cast(from);
		SkillNotifyReliable skillNotifyReliable2 = ComponentSerializer<SkillNotifyReliable>.Cast(to);
		if (skillNotifyReliable == null || skillNotifyReliable2 == null)
		{
			return;
		}
		skillNotifyReliable2.EntityId = skillNotifyReliable.EntityId;
		skillNotifyReliable2.SkillDatas.Clear();
		foreach (FAISKillNotifyData skillData in skillNotifyReliable.SkillDatas)
		{
			skillNotifyReliable2.SkillDatas.Add(skillData);
		}
		skillNotifyReliable2.SkillDatas.Version = skillNotifyReliable.SkillDatas.Version;
		skillNotifyReliable2.Consumed = skillNotifyReliable.Consumed;
		skillNotifyReliable2.RequestFrame = skillNotifyReliable.RequestFrame;
		skillNotifyReliable2.CheckEntityID = skillNotifyReliable.CheckEntityID;
		skillNotifyReliable2.CheckKeepFrame = skillNotifyReliable.CheckKeepFrame;
		skillNotifyReliable2.UnDiscard = skillNotifyReliable.UnDiscard;
		skillNotifyReliable2.WaitCheckEntity = skillNotifyReliable.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SkillNotifyReliable skillNotifyReliable = ComponentSerializer<SkillNotifyReliable>.Cast(component);
		if (skillNotifyReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(skillNotifyReliable.EntityId);
			stream.AddValueVersionList(skillNotifyReliable.SkillDatas);
			stream.AddUInt(skillNotifyReliable.RequestFrame);
			stream.AddUInt(skillNotifyReliable.CheckEntityID);
			stream.AddUInt(skillNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (skillNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (skillNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (skillNotifyReliable.WaitCheckEntity)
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
		SkillNotifyReliable skillNotifyReliable = ComponentSerializer<SkillNotifyReliable>.Cast(component);
		if (skillNotifyReliable == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != skillNotifyReliable.EntityId)
		{
			skillNotifyReliable.EntityId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(skillNotifyReliable.SkillDatas);
		}
		else
		{
			stream.ReadValueVersionList(skillNotifyReliable.SkillDatas);
		}
		uint num2 = stream.ReadUInt();
		if (num2 != skillNotifyReliable.RequestFrame)
		{
			skillNotifyReliable.RequestFrame = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != skillNotifyReliable.CheckEntityID)
		{
			skillNotifyReliable.CheckEntityID = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != skillNotifyReliable.CheckKeepFrame)
		{
			skillNotifyReliable.CheckKeepFrame = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		skillNotifyReliable.Consumed = (num5 & 1) != 0;
		skillNotifyReliable.UnDiscard = (num5 & 2) != 0;
		skillNotifyReliable.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
