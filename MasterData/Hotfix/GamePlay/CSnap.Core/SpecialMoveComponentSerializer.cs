#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SpecialMoveComponentSerializer : ComponentSerializer<SpecialMoveComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.InputRequest;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 6;

	protected override int IndexOrder => 4;

	protected override bool CanMergeCommand => true;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<bool>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SpecialMoveComponent specialMoveComponent = ComponentSerializer<SpecialMoveComponent>.Cast(lhs);
		SpecialMoveComponent specialMoveComponent2 = ComponentSerializer<SpecialMoveComponent>.Cast(rhs);
		if (specialMoveComponent == null || specialMoveComponent2 == null)
		{
			return false;
		}
		bool flag = true && specialMoveComponent.SpecialMoveMaskValue.Equals(specialMoveComponent2.SpecialMoveMaskValue);
		if (!flag)
		{
			return flag;
		}
		flag = flag && specialMoveComponent.IsJumpList == specialMoveComponent2.IsJumpList;
		if (!flag)
		{
			return flag;
		}
		return flag && specialMoveComponent.IsAutoRunList == specialMoveComponent2.IsAutoRunList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SpecialMoveComponent specialMoveComponent = ComponentSerializer<SpecialMoveComponent>.Cast(from);
		SpecialMoveComponent specialMoveComponent2 = ComponentSerializer<SpecialMoveComponent>.Cast(to);
		if (specialMoveComponent == null || specialMoveComponent2 == null)
		{
			return;
		}
		specialMoveComponent2.SpecialMoveMaskValue = specialMoveComponent.SpecialMoveMaskValue;
		specialMoveComponent2.IsJumpList.Clear();
		foreach (bool isJump in specialMoveComponent.IsJumpList)
		{
			specialMoveComponent2.IsJumpList.Add(isJump);
		}
		specialMoveComponent2.IsJumpList.Version = specialMoveComponent.IsJumpList.Version;
		specialMoveComponent2.IsAutoRunList.Clear();
		foreach (bool isAutoRun in specialMoveComponent.IsAutoRunList)
		{
			specialMoveComponent2.IsAutoRunList.Add(isAutoRun);
		}
		specialMoveComponent2.IsAutoRunList.Version = specialMoveComponent.IsAutoRunList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SpecialMoveComponent specialMoveComponent = ComponentSerializer<SpecialMoveComponent>.Cast(component);
		if (specialMoveComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(specialMoveComponent.SpecialMoveMaskValue);
			stream.AddValueVersionList(specialMoveComponent.IsJumpList);
			stream.AddValueVersionList(specialMoveComponent.IsAutoRunList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		SpecialMoveComponent specialMoveComponent = ComponentSerializer<SpecialMoveComponent>.Cast(component);
		if (specialMoveComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != specialMoveComponent.SpecialMoveMaskValue)
		{
			specialMoveComponent.SpecialMoveMaskValue = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(specialMoveComponent.IsJumpList);
		}
		else
		{
			stream.ReadValueVersionList(specialMoveComponent.IsJumpList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(specialMoveComponent.IsAutoRunList);
		}
		else
		{
			stream.ReadValueVersionList(specialMoveComponent.IsAutoRunList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
