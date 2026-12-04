#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class CompositeOrganNetDataComponentSerializer : ComponentSerializer<CompositeOrganNetDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 23;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, text, text2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		ECompositeOrganType eCompositeOrganType = (ECompositeOrganType)lhs.ReadInt();
		ECompositeOrganType eCompositeOrganType2 = (ECompositeOrganType)rhs.ReadInt();
		flag = flag && eCompositeOrganType.ValueEquals(eCompositeOrganType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, eCompositeOrganType, eCompositeOrganType2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		CompositeOrganNetDataComponent compositeOrganNetDataComponent = ComponentSerializer<CompositeOrganNetDataComponent>.Cast(lhs);
		CompositeOrganNetDataComponent compositeOrganNetDataComponent2 = ComponentSerializer<CompositeOrganNetDataComponent>.Cast(rhs);
		if (compositeOrganNetDataComponent == null || compositeOrganNetDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && compositeOrganNetDataComponent.EventName.Equals(compositeOrganNetDataComponent2.EventName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && compositeOrganNetDataComponent.InstanceId.Equals(compositeOrganNetDataComponent2.InstanceId);
		if (!flag)
		{
			return flag;
		}
		return flag && compositeOrganNetDataComponent.CompositeOrganType.ValueEquals(compositeOrganNetDataComponent2.CompositeOrganType);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		CompositeOrganNetDataComponent compositeOrganNetDataComponent = ComponentSerializer<CompositeOrganNetDataComponent>.Cast(from);
		CompositeOrganNetDataComponent compositeOrganNetDataComponent2 = ComponentSerializer<CompositeOrganNetDataComponent>.Cast(to);
		if (compositeOrganNetDataComponent != null && compositeOrganNetDataComponent2 != null)
		{
			compositeOrganNetDataComponent2.EventName = compositeOrganNetDataComponent.EventName;
			compositeOrganNetDataComponent2.InstanceId = compositeOrganNetDataComponent.InstanceId;
			compositeOrganNetDataComponent2.CompositeOrganType = compositeOrganNetDataComponent.CompositeOrganType;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		CompositeOrganNetDataComponent compositeOrganNetDataComponent = ComponentSerializer<CompositeOrganNetDataComponent>.Cast(component);
		if (compositeOrganNetDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddString(compositeOrganNetDataComponent.EventName);
			stream.AddInt(compositeOrganNetDataComponent.InstanceId);
			stream.AddInt((int)compositeOrganNetDataComponent.CompositeOrganType);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		CompositeOrganNetDataComponent compositeOrganNetDataComponent = ComponentSerializer<CompositeOrganNetDataComponent>.Cast(component);
		if (compositeOrganNetDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			compositeOrganNetDataComponent.EventName = stream.ReadString();
		}
		else
		{
			compositeOrganNetDataComponent.EventName = stream.ReadString();
		}
		int num = stream.ReadInt();
		if (num != compositeOrganNetDataComponent.InstanceId)
		{
			compositeOrganNetDataComponent.InstanceId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ECompositeOrganType eCompositeOrganType = (ECompositeOrganType)stream.ReadInt();
		if (eCompositeOrganType != compositeOrganNetDataComponent.CompositeOrganType)
		{
			compositeOrganNetDataComponent.CompositeOrganType = eCompositeOrganType;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
