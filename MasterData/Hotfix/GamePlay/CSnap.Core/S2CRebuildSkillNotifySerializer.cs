#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class S2CRebuildSkillNotifySerializer : ComponentSerializer<S2CRebuildSkillNotify>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 18;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FPropertyForceRepInfo>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FPropertyForceRepInfo>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FPassiveSkillForceRepInfo>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FPassiveSkillForceRepInfo>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FBuffForceRepInfo>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FBuffForceRepInfo>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		int version7 = 0;
		int version8 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FAbilityForceRepInfo>(ref version7);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FAbilityForceRepInfo>(ref version8);
		flag = flag && version7 == version8;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, version7, version8);
			return flag;
		}
		int version9 = 0;
		int version10 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<FLockOnForceRepInfo>(ref version9);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<FLockOnForceRepInfo>(ref version10);
		flag = flag && version9 == version10;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version9, version10);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		S2CRebuildSkillNotify s2CRebuildSkillNotify = ComponentSerializer<S2CRebuildSkillNotify>.Cast(lhs);
		S2CRebuildSkillNotify s2CRebuildSkillNotify2 = ComponentSerializer<S2CRebuildSkillNotify>.Cast(rhs);
		if (s2CRebuildSkillNotify == null || s2CRebuildSkillNotify2 == null)
		{
			return false;
		}
		bool flag = true && s2CRebuildSkillNotify.PropertyForceRepInfos == s2CRebuildSkillNotify2.PropertyForceRepInfos;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.SkillForceRepInfos == s2CRebuildSkillNotify2.SkillForceRepInfos;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.BuffForceRepInfos == s2CRebuildSkillNotify2.BuffForceRepInfos;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.AbilityForceRepInfos == s2CRebuildSkillNotify2.AbilityForceRepInfos;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.LockOnForceRepInfos == s2CRebuildSkillNotify2.LockOnForceRepInfos;
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.Consumed.Equals(s2CRebuildSkillNotify2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.RequestFrame.Equals(s2CRebuildSkillNotify2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.CheckEntityID.Equals(s2CRebuildSkillNotify2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.CheckKeepFrame.Equals(s2CRebuildSkillNotify2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && s2CRebuildSkillNotify.UnDiscard.Equals(s2CRebuildSkillNotify2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && s2CRebuildSkillNotify.WaitCheckEntity.Equals(s2CRebuildSkillNotify2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		S2CRebuildSkillNotify s2CRebuildSkillNotify = ComponentSerializer<S2CRebuildSkillNotify>.Cast(from);
		S2CRebuildSkillNotify s2CRebuildSkillNotify2 = ComponentSerializer<S2CRebuildSkillNotify>.Cast(to);
		if (s2CRebuildSkillNotify == null || s2CRebuildSkillNotify2 == null)
		{
			return;
		}
		s2CRebuildSkillNotify2.PropertyForceRepInfos.Clear();
		foreach (FPropertyForceRepInfo propertyForceRepInfo in s2CRebuildSkillNotify.PropertyForceRepInfos)
		{
			s2CRebuildSkillNotify2.PropertyForceRepInfos.Add(propertyForceRepInfo);
		}
		s2CRebuildSkillNotify2.PropertyForceRepInfos.Version = s2CRebuildSkillNotify.PropertyForceRepInfos.Version;
		s2CRebuildSkillNotify2.SkillForceRepInfos.Clear();
		foreach (FPassiveSkillForceRepInfo skillForceRepInfo in s2CRebuildSkillNotify.SkillForceRepInfos)
		{
			s2CRebuildSkillNotify2.SkillForceRepInfos.Add(skillForceRepInfo);
		}
		s2CRebuildSkillNotify2.SkillForceRepInfos.Version = s2CRebuildSkillNotify.SkillForceRepInfos.Version;
		s2CRebuildSkillNotify2.BuffForceRepInfos.Clear();
		foreach (FBuffForceRepInfo buffForceRepInfo in s2CRebuildSkillNotify.BuffForceRepInfos)
		{
			s2CRebuildSkillNotify2.BuffForceRepInfos.Add(buffForceRepInfo);
		}
		s2CRebuildSkillNotify2.BuffForceRepInfos.Version = s2CRebuildSkillNotify.BuffForceRepInfos.Version;
		s2CRebuildSkillNotify2.AbilityForceRepInfos.Clear();
		foreach (FAbilityForceRepInfo abilityForceRepInfo in s2CRebuildSkillNotify.AbilityForceRepInfos)
		{
			s2CRebuildSkillNotify2.AbilityForceRepInfos.Add(abilityForceRepInfo);
		}
		s2CRebuildSkillNotify2.AbilityForceRepInfos.Version = s2CRebuildSkillNotify.AbilityForceRepInfos.Version;
		s2CRebuildSkillNotify2.LockOnForceRepInfos.Clear();
		foreach (FLockOnForceRepInfo lockOnForceRepInfo in s2CRebuildSkillNotify.LockOnForceRepInfos)
		{
			s2CRebuildSkillNotify2.LockOnForceRepInfos.Add(lockOnForceRepInfo);
		}
		s2CRebuildSkillNotify2.LockOnForceRepInfos.Version = s2CRebuildSkillNotify.LockOnForceRepInfos.Version;
		s2CRebuildSkillNotify2.Consumed = s2CRebuildSkillNotify.Consumed;
		s2CRebuildSkillNotify2.RequestFrame = s2CRebuildSkillNotify.RequestFrame;
		s2CRebuildSkillNotify2.CheckEntityID = s2CRebuildSkillNotify.CheckEntityID;
		s2CRebuildSkillNotify2.CheckKeepFrame = s2CRebuildSkillNotify.CheckKeepFrame;
		s2CRebuildSkillNotify2.UnDiscard = s2CRebuildSkillNotify.UnDiscard;
		s2CRebuildSkillNotify2.WaitCheckEntity = s2CRebuildSkillNotify.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		S2CRebuildSkillNotify s2CRebuildSkillNotify = ComponentSerializer<S2CRebuildSkillNotify>.Cast(component);
		if (s2CRebuildSkillNotify != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddValueVersionList(s2CRebuildSkillNotify.PropertyForceRepInfos);
			stream.AddValueVersionList(s2CRebuildSkillNotify.SkillForceRepInfos);
			stream.AddValueVersionList(s2CRebuildSkillNotify.BuffForceRepInfos);
			stream.AddValueVersionList(s2CRebuildSkillNotify.AbilityForceRepInfos);
			stream.AddValueVersionList(s2CRebuildSkillNotify.LockOnForceRepInfos);
			stream.AddUInt(s2CRebuildSkillNotify.RequestFrame);
			stream.AddUInt(s2CRebuildSkillNotify.CheckEntityID);
			stream.AddUInt(s2CRebuildSkillNotify.CheckKeepFrame);
			ulong num = 0uL;
			if (s2CRebuildSkillNotify.Consumed)
			{
				num |= 1;
			}
			if (s2CRebuildSkillNotify.UnDiscard)
			{
				num |= 2;
			}
			if (s2CRebuildSkillNotify.WaitCheckEntity)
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
		S2CRebuildSkillNotify s2CRebuildSkillNotify = ComponentSerializer<S2CRebuildSkillNotify>.Cast(component);
		if (s2CRebuildSkillNotify == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		if (flag)
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.PropertyForceRepInfos);
		}
		else
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.PropertyForceRepInfos);
		}
		if (flag)
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.SkillForceRepInfos);
		}
		else
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.SkillForceRepInfos);
		}
		if (flag)
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.BuffForceRepInfos);
		}
		else
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.BuffForceRepInfos);
		}
		if (flag)
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.AbilityForceRepInfos);
		}
		else
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.AbilityForceRepInfos);
		}
		if (flag)
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.LockOnForceRepInfos);
		}
		else
		{
			stream.ReadValueVersionList(s2CRebuildSkillNotify.LockOnForceRepInfos);
		}
		uint num = stream.ReadUInt();
		if (num != s2CRebuildSkillNotify.RequestFrame)
		{
			s2CRebuildSkillNotify.RequestFrame = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != s2CRebuildSkillNotify.CheckEntityID)
		{
			s2CRebuildSkillNotify.CheckEntityID = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != s2CRebuildSkillNotify.CheckKeepFrame)
		{
			s2CRebuildSkillNotify.CheckKeepFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		s2CRebuildSkillNotify.Consumed = (num4 & 1) != 0;
		s2CRebuildSkillNotify.UnDiscard = (num4 & 2) != 0;
		s2CRebuildSkillNotify.WaitCheckEntity = (num4 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
