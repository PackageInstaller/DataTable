#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class LevelUnitBindComponentSerializer : ComponentSerializer<LevelUnitBindComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 1;

	protected override byte TypeQualifiers => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<int>(ref version2);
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
		LevelUnitBindComponent levelUnitBindComponent = ComponentSerializer<LevelUnitBindComponent>.Cast(lhs);
		LevelUnitBindComponent levelUnitBindComponent2 = ComponentSerializer<LevelUnitBindComponent>.Cast(rhs);
		if (levelUnitBindComponent == null || levelUnitBindComponent2 == null)
		{
			return false;
		}
		return true && levelUnitBindComponent.BindInfoList == levelUnitBindComponent2.BindInfoList;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		LevelUnitBindComponent levelUnitBindComponent = ComponentSerializer<LevelUnitBindComponent>.Cast(from);
		LevelUnitBindComponent levelUnitBindComponent2 = ComponentSerializer<LevelUnitBindComponent>.Cast(to);
		if (levelUnitBindComponent == null || levelUnitBindComponent2 == null)
		{
			return;
		}
		levelUnitBindComponent2.BindInfoList.Clear();
		foreach (int bindInfo in levelUnitBindComponent.BindInfoList)
		{
			levelUnitBindComponent2.BindInfoList.Add(bindInfo);
		}
		levelUnitBindComponent2.BindInfoList.Version = levelUnitBindComponent.BindInfoList.Version;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		LevelUnitBindComponent levelUnitBindComponent = ComponentSerializer<LevelUnitBindComponent>.Cast(component);
		if (levelUnitBindComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueVersionList(levelUnitBindComponent.BindInfoList);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		LevelUnitBindComponent levelUnitBindComponent = ComponentSerializer<LevelUnitBindComponent>.Cast(component);
		if (levelUnitBindComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			levelUnitBindComponent.OnRep_BindInfoList.SaveOldValueParam(levelUnitBindComponent.BindInfoList);
			stream.ReadValueVersionList(levelUnitBindComponent.BindInfoList);
			if (levelUnitBindComponent.OnRep_BindInfoList.GetOldValueParam().Version != levelUnitBindComponent.BindInfoList.Version)
			{
				levelUnitBindComponent.OnRep_BindInfoList.SaveNewValueParam(levelUnitBindComponent.BindInfoList);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(levelUnitBindComponent.OnRep_BindInfoList);
				flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
			}
		}
		else
		{
			stream.ReadValueVersionList(levelUnitBindComponent.BindInfoList);
		}
		stream.EndReadComponent();
		return flag2;
	}
}
