#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class ClipDataComponentSerializer : ComponentSerializer<ClipDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 6;

	protected override byte TypeQualifiers => 4;

	protected override int IndexOrder => 0;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		ushort num = lhs.ReadUShort();
		ushort num2 = rhs.ReadUShort();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		ushort num3 = lhs.ReadUShort();
		ushort num4 = rhs.ReadUShort();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		ushort num5 = lhs.ReadUShort();
		ushort num6 = rhs.ReadUShort();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ClipDataComponent clipDataComponent = ComponentSerializer<ClipDataComponent>.Cast(lhs);
		ClipDataComponent clipDataComponent2 = ComponentSerializer<ClipDataComponent>.Cast(rhs);
		if (clipDataComponent == null || clipDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && clipDataComponent.FirstAmmoCount.Equals(clipDataComponent2.FirstAmmoCount);
		if (!flag)
		{
			return flag;
		}
		flag = flag && clipDataComponent.FirstCarriedAmmoCount.Equals(clipDataComponent2.FirstCarriedAmmoCount);
		if (!flag)
		{
			return flag;
		}
		return flag && clipDataComponent.FirstMaxCarriedAmmoCount.Equals(clipDataComponent2.FirstMaxCarriedAmmoCount);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ClipDataComponent clipDataComponent = ComponentSerializer<ClipDataComponent>.Cast(from);
		ClipDataComponent clipDataComponent2 = ComponentSerializer<ClipDataComponent>.Cast(to);
		if (clipDataComponent != null && clipDataComponent2 != null)
		{
			clipDataComponent2.FirstAmmoCount = clipDataComponent.FirstAmmoCount;
			clipDataComponent2.FirstCarriedAmmoCount = clipDataComponent.FirstCarriedAmmoCount;
			clipDataComponent2.FirstMaxCarriedAmmoCount = clipDataComponent.FirstMaxCarriedAmmoCount;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ClipDataComponent clipDataComponent = ComponentSerializer<ClipDataComponent>.Cast(component);
		if (clipDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUShort(clipDataComponent.FirstAmmoCount);
			stream.AddUShort(clipDataComponent.FirstCarriedAmmoCount);
			stream.AddUShort(clipDataComponent.FirstMaxCarriedAmmoCount);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		ClipDataComponent clipDataComponent = ComponentSerializer<ClipDataComponent>.Cast(component);
		if (clipDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		ushort num = stream.ReadUShort();
		if (num != clipDataComponent.FirstAmmoCount)
		{
			if (flag && (readType == EReadSnapShotType.kInitEntityApplyRemote || clipDataComponent.Has_OnRep_FirstAmmoCount))
			{
				clipDataComponent.OnRep_FirstAmmoCount.SaveOldValueParam(clipDataComponent.FirstAmmoCount);
				clipDataComponent.OnRep_FirstAmmoCount.SaveNewValueParam(num);
				world.GetSingletonComponent<EntityComponentProxyEventComponent>().CompFieldModifyNotify.Add(clipDataComponent.OnRep_FirstAmmoCount);
			}
			clipDataComponent.FirstAmmoCount = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ushort num2 = stream.ReadUShort();
		if (num2 != clipDataComponent.FirstCarriedAmmoCount)
		{
			clipDataComponent.FirstCarriedAmmoCount = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ushort num3 = stream.ReadUShort();
		if (num3 != clipDataComponent.FirstMaxCarriedAmmoCount)
		{
			clipDataComponent.FirstMaxCarriedAmmoCount = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
