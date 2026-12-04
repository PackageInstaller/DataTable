#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class InteractLifeCountSingleComponentSerializer : ComponentSerializer<InteractLifeCountSingleComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<InteractLifeCountData>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<InteractLifeCountData>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractLifeCountSingleComponent interactLifeCountSingleComponent = ComponentSerializer<InteractLifeCountSingleComponent>.Cast(lhs);
		InteractLifeCountSingleComponent interactLifeCountSingleComponent2 = ComponentSerializer<InteractLifeCountSingleComponent>.Cast(rhs);
		if (interactLifeCountSingleComponent == null || interactLifeCountSingleComponent2 == null)
		{
			return false;
		}
		return true && interactLifeCountSingleComponent.LifeCountChangeList == interactLifeCountSingleComponent2.LifeCountChangeList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractLifeCountSingleComponent interactLifeCountSingleComponent = ComponentSerializer<InteractLifeCountSingleComponent>.Cast(from);
		InteractLifeCountSingleComponent interactLifeCountSingleComponent2 = ComponentSerializer<InteractLifeCountSingleComponent>.Cast(to);
		if (interactLifeCountSingleComponent == null || interactLifeCountSingleComponent2 == null)
		{
			return;
		}
		interactLifeCountSingleComponent2.LifeCountChangeList.Clear();
		foreach (InteractLifeCountData lifeCountChange in interactLifeCountSingleComponent.LifeCountChangeList)
		{
			interactLifeCountSingleComponent2.LifeCountChangeList.Add(lifeCountChange);
		}
		interactLifeCountSingleComponent2.LifeCountChangeList.Version = interactLifeCountSingleComponent.LifeCountChangeList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractLifeCountSingleComponent interactLifeCountSingleComponent = ComponentSerializer<InteractLifeCountSingleComponent>.Cast(component);
		if (interactLifeCountSingleComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(interactLifeCountSingleComponent.LifeCountChangeList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		InteractLifeCountSingleComponent interactLifeCountSingleComponent = ComponentSerializer<InteractLifeCountSingleComponent>.Cast(component);
		if (interactLifeCountSingleComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			interactLifeCountSingleComponent.OnRep_LifeCountChangeList.SaveOldValueParam(interactLifeCountSingleComponent.LifeCountChangeList);
			stream.ReadValueVersionList(interactLifeCountSingleComponent.LifeCountChangeList);
			if (interactLifeCountSingleComponent.OnRep_LifeCountChangeList.GetOldValueParam().Version != interactLifeCountSingleComponent.LifeCountChangeList.Version)
			{
				interactLifeCountSingleComponent.OnRep_LifeCountChangeList.SaveNewValueParam(interactLifeCountSingleComponent.LifeCountChangeList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(interactLifeCountSingleComponent.OnRep_LifeCountChangeList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(interactLifeCountSingleComponent.LifeCountChangeList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
