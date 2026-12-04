#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class InteractNetDataComponentSerializer : ComponentSerializer<InteractNetDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 84;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int3 int5 = default;
		int5.x = lhs.ReadInt();
		int5.y = lhs.ReadInt();
		int5.z = lhs.ReadInt();
		int3 int6 = default;
		int6.x = rhs.ReadInt();
		int6.y = rhs.ReadInt();
		int6.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int5 - int6) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, int5, int6);
			return flag;
		}
		int3 int7 = default;
		int7.x = lhs.ReadInt();
		int7.y = lhs.ReadInt();
		int7.z = lhs.ReadInt();
		int3 int8 = default;
		int8.x = rhs.ReadInt();
		int8.y = rhs.ReadInt();
		int8.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int7 - int8) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		int3 int9 = default;
		int9.x = lhs.ReadInt();
		int9.y = lhs.ReadInt();
		int9.z = lhs.ReadInt();
		int3 int10 = default;
		int10.x = rhs.ReadInt();
		int10.y = rhs.ReadInt();
		int10.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int9 - int10) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int9, int10);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, text, text2);
			return flag;
		}
		int3 int11 = default;
		int11.x = lhs.ReadInt();
		int11.y = lhs.ReadInt();
		int11.z = lhs.ReadInt();
		int3 int12 = default;
		int12.x = rhs.ReadInt();
		int12.y = rhs.ReadInt();
		int12.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int11 - int12) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, int11, int12);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		ECamp eCamp = (ECamp)lhs.ReadInt();
		ECamp eCamp2 = (ECamp)rhs.ReadInt();
		flag = flag && eCamp.ValueEquals(eCamp2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, eCamp, eCamp2);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		InteractNetDataComponent interactNetDataComponent = ComponentSerializer<InteractNetDataComponent>.Cast(lhs);
		InteractNetDataComponent interactNetDataComponent2 = ComponentSerializer<InteractNetDataComponent>.Cast(rhs);
		if (interactNetDataComponent == null || interactNetDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(interactNetDataComponent.position - interactNetDataComponent2.position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(interactNetDataComponent.euler - interactNetDataComponent2.euler) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(interactNetDataComponent.Scale - interactNetDataComponent2.Scale) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactNetDataComponent.InstanceId.Equals(interactNetDataComponent2.InstanceId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactNetDataComponent.SubInstanceId.Equals(interactNetDataComponent2.SubInstanceId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactNetDataComponent.SpawnerId.Equals(interactNetDataComponent2.SpawnerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactNetDataComponent.EventName.Equals(interactNetDataComponent2.EventName);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(interactNetDataComponent.EffectScaleRatio - interactNetDataComponent2.EffectScaleRatio) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactNetDataComponent.GroupId.Equals(interactNetDataComponent2.GroupId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && interactNetDataComponent.Camp.ValueEquals(interactNetDataComponent2.Camp);
		if (!flag)
		{
			return flag;
		}
		return flag && interactNetDataComponent.Moveable.Equals(interactNetDataComponent2.Moveable);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		InteractNetDataComponent interactNetDataComponent = ComponentSerializer<InteractNetDataComponent>.Cast(from);
		InteractNetDataComponent interactNetDataComponent2 = ComponentSerializer<InteractNetDataComponent>.Cast(to);
		if (interactNetDataComponent != null && interactNetDataComponent2 != null)
		{
			interactNetDataComponent2.position = interactNetDataComponent.position;
			interactNetDataComponent2.euler = interactNetDataComponent.euler;
			interactNetDataComponent2.Scale = interactNetDataComponent.Scale;
			interactNetDataComponent2.InstanceId = interactNetDataComponent.InstanceId;
			interactNetDataComponent2.SubInstanceId = interactNetDataComponent.SubInstanceId;
			interactNetDataComponent2.SpawnerId = interactNetDataComponent.SpawnerId;
			interactNetDataComponent2.EventName = interactNetDataComponent.EventName;
			interactNetDataComponent2.EffectScaleRatio = interactNetDataComponent.EffectScaleRatio;
			interactNetDataComponent2.GroupId = interactNetDataComponent.GroupId;
			interactNetDataComponent2.Camp = interactNetDataComponent.Camp;
			interactNetDataComponent2.Moveable = interactNetDataComponent.Moveable;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		InteractNetDataComponent interactNetDataComponent = ComponentSerializer<InteractNetDataComponent>.Cast(component);
		if (interactNetDataComponent != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt((int)math.round(interactNetDataComponent.position.x * 1000f)).AddInt((int)math.round(interactNetDataComponent.position.y * 1000f)).AddInt((int)math.round(interactNetDataComponent.position.z * 1000f));
			stream.AddInt((int)math.round(interactNetDataComponent.euler.x * 1000f)).AddInt((int)math.round(interactNetDataComponent.euler.y * 1000f)).AddInt((int)math.round(interactNetDataComponent.euler.z * 1000f));
			stream.AddInt((int)math.round(interactNetDataComponent.Scale.x * 1000f)).AddInt((int)math.round(interactNetDataComponent.Scale.y * 1000f)).AddInt((int)math.round(interactNetDataComponent.Scale.z * 1000f));
			stream.AddInt(interactNetDataComponent.InstanceId);
			stream.AddInt(interactNetDataComponent.SubInstanceId);
			stream.AddUInt(interactNetDataComponent.SpawnerId);
			stream.AddString(interactNetDataComponent.EventName);
			stream.AddInt((int)math.round(interactNetDataComponent.EffectScaleRatio.x * 1000f)).AddInt((int)math.round(interactNetDataComponent.EffectScaleRatio.y * 1000f)).AddInt((int)math.round(interactNetDataComponent.EffectScaleRatio.z * 1000f));
			stream.AddUInt(interactNetDataComponent.GroupId);
			stream.AddInt((int)interactNetDataComponent.Camp);
			ulong num = 0uL;
			if (interactNetDataComponent.Moveable)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		InteractNetDataComponent interactNetDataComponent = ComponentSerializer<InteractNetDataComponent>.Cast(component);
		if (interactNetDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(3);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != interactNetDataComponent.position;
		if (bool5.x || bool5.y || bool5.z)
		{
			interactNetDataComponent.position = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != interactNetDataComponent.euler;
		if (bool6.x || bool6.y || bool6.z)
		{
			interactNetDataComponent.euler = float6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = (float)stream.ReadInt() / 1000f;
		float7.y = (float)stream.ReadInt() / 1000f;
		float7.z = (float)stream.ReadInt() / 1000f;
		bool3 bool7 = float7 != interactNetDataComponent.Scale;
		if (bool7.x || bool7.y || bool7.z)
		{
			interactNetDataComponent.Scale = float7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != interactNetDataComponent.InstanceId)
		{
			interactNetDataComponent.InstanceId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != interactNetDataComponent.SubInstanceId)
		{
			interactNetDataComponent.SubInstanceId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != interactNetDataComponent.SpawnerId)
		{
			interactNetDataComponent.SpawnerId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			interactNetDataComponent.EventName = stream.ReadString();
		}
		else
		{
			interactNetDataComponent.EventName = stream.ReadString();
		}
		float3 float8 = default;
		float8.x = (float)stream.ReadInt() / 1000f;
		float8.y = (float)stream.ReadInt() / 1000f;
		float8.z = (float)stream.ReadInt() / 1000f;
		bool3 bool8 = float8 != interactNetDataComponent.EffectScaleRatio;
		if (bool8.x || bool8.y || bool8.z)
		{
			interactNetDataComponent.EffectScaleRatio = float8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != interactNetDataComponent.GroupId)
		{
			interactNetDataComponent.GroupId = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ECamp eCamp = (ECamp)stream.ReadInt();
		if (eCamp != interactNetDataComponent.Camp)
		{
			interactNetDataComponent.Camp = eCamp;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		interactNetDataComponent.Moveable = (num5 & 1) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
