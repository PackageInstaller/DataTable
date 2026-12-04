#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class BulletNetOwnerComponentSerializer : ComponentSerializer<BulletNetOwnerComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 4;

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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		BulletNetOwnerComponent bulletNetOwnerComponent = ComponentSerializer<BulletNetOwnerComponent>.Cast(lhs);
		BulletNetOwnerComponent bulletNetOwnerComponent2 = ComponentSerializer<BulletNetOwnerComponent>.Cast(rhs);
		if (bulletNetOwnerComponent == null || bulletNetOwnerComponent2 == null)
		{
			return false;
		}
		return true && bulletNetOwnerComponent.NetOwnerID.Equals(bulletNetOwnerComponent2.NetOwnerID);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BulletNetOwnerComponent bulletNetOwnerComponent = ComponentSerializer<BulletNetOwnerComponent>.Cast(from);
		BulletNetOwnerComponent bulletNetOwnerComponent2 = ComponentSerializer<BulletNetOwnerComponent>.Cast(to);
		if (bulletNetOwnerComponent != null && bulletNetOwnerComponent2 != null)
		{
			bulletNetOwnerComponent2.NetOwnerID = bulletNetOwnerComponent.NetOwnerID;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		BulletNetOwnerComponent bulletNetOwnerComponent = ComponentSerializer<BulletNetOwnerComponent>.Cast(component);
		if (bulletNetOwnerComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(bulletNetOwnerComponent.NetOwnerID);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		BulletNetOwnerComponent bulletNetOwnerComponent = ComponentSerializer<BulletNetOwnerComponent>.Cast(component);
		if (bulletNetOwnerComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != bulletNetOwnerComponent.NetOwnerID)
		{
			bulletNetOwnerComponent.NetOwnerID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
