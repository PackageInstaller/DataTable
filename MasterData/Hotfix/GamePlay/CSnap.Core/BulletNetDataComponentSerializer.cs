#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class BulletNetDataComponentSerializer : ComponentSerializer<BulletNetDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 116;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		BulletSpawnParameterStruct bulletSpawnParameterStruct = lhs.ReadValueType<BulletSpawnParameterStruct>();
		BulletSpawnParameterStruct bulletSpawnParameterStruct2 = rhs.ReadValueType<BulletSpawnParameterStruct>();
		flag = flag && bulletSpawnParameterStruct.ValueEquals(bulletSpawnParameterStruct2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, bulletSpawnParameterStruct, bulletSpawnParameterStruct2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BulletNetDataComponent bulletNetDataComponent = ComponentSerializer<BulletNetDataComponent>.Cast(lhs);
		BulletNetDataComponent bulletNetDataComponent2 = ComponentSerializer<BulletNetDataComponent>.Cast(rhs);
		if (bulletNetDataComponent == null || bulletNetDataComponent2 == null)
		{
			return false;
		}
		return true && bulletNetDataComponent.paramStruct.ValueEquals(bulletNetDataComponent2.paramStruct);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BulletNetDataComponent bulletNetDataComponent = ComponentSerializer<BulletNetDataComponent>.Cast(from);
		BulletNetDataComponent bulletNetDataComponent2 = ComponentSerializer<BulletNetDataComponent>.Cast(to);
		if (bulletNetDataComponent != null && bulletNetDataComponent2 != null)
		{
			bulletNetDataComponent2.paramStruct = bulletNetDataComponent.paramStruct;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BulletNetDataComponent bulletNetDataComponent = ComponentSerializer<BulletNetDataComponent>.Cast(component);
		if (bulletNetDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueType(bulletNetDataComponent.paramStruct);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		BulletNetDataComponent bulletNetDataComponent = ComponentSerializer<BulletNetDataComponent>.Cast(component);
		if (bulletNetDataComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		BulletSpawnParameterStruct bulletSpawnParameterStruct = stream.ReadValueType<BulletSpawnParameterStruct>();
		if (!bulletSpawnParameterStruct.ValueEquals(bulletNetDataComponent.paramStruct))
		{
			bulletNetDataComponent.paramStruct = bulletSpawnParameterStruct;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
