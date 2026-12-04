#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class AoeNetDataComponentSerializer : ComponentSerializer<AoeNetDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 94;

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
		int4 zero = int4.zero;
		int4 zero2 = int4.zero;
		zero.x = lhs.ReadInt();
		zero.y = lhs.ReadInt();
		zero.z = lhs.ReadInt();
		zero2.x = rhs.ReadInt();
		zero2.y = rhs.ReadInt();
		zero2.z = rhs.ReadInt();
		flag = flag && (float)math.abs(zero.x - zero2.x) < 100f && (float)math.abs(zero.y - zero2.y) < 100f && (float)math.abs(zero.z - zero2.z) < 100f && (float)math.abs(zero.w - zero2.w) < 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, zero, zero2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<uint>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, version3, version4);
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
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, int11, int12);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		BDSource bDSource = lhs.ReadValueType<BDSource>();
		BDSource bDSource2 = rhs.ReadValueType<BDSource>();
		flag = flag && bDSource.ValueEquals(bDSource2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, bDSource, bDSource2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AoeNetDataComponent aoeNetDataComponent = ComponentSerializer<AoeNetDataComponent>.Cast(lhs);
		AoeNetDataComponent aoeNetDataComponent2 = ComponentSerializer<AoeNetDataComponent>.Cast(rhs);
		if (aoeNetDataComponent == null || aoeNetDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(aoeNetDataComponent.Position - aoeNetDataComponent2.Position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(aoeNetDataComponent.LastFramePosition - aoeNetDataComponent2.LastFramePosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(aoeNetDataComponent.ForwardVector - aoeNetDataComponent2.ForwardVector) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aoeNetDataComponent.Rotation.x - aoeNetDataComponent2.Rotation.x) < 0.1f && math.abs(aoeNetDataComponent.Rotation.y - aoeNetDataComponent2.Rotation.y) < 0.1f && math.abs(aoeNetDataComponent.Rotation.z - aoeNetDataComponent2.Rotation.z) < 0.1f && math.abs(aoeNetDataComponent.Rotation.w - aoeNetDataComponent2.Rotation.w) < 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(aoeNetDataComponent.Radius - aoeNetDataComponent2.Radius) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && aoeNetDataComponent.AoeId.Equals(aoeNetDataComponent2.AoeId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aoeNetDataComponent.InRangeEntityId == aoeNetDataComponent2.InRangeEntityId;
		if (!flag)
		{
			return flag;
		}
		flag = flag && aoeNetDataComponent.CreateRangeEntityId == aoeNetDataComponent2.CreateRangeEntityId;
		if (!flag)
		{
			return flag;
		}
		flag = flag && aoeNetDataComponent.FollowEntityId.Equals(aoeNetDataComponent2.FollowEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(aoeNetDataComponent.FollowBias - aoeNetDataComponent2.FollowBias) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && aoeNetDataComponent.OwnerEntityId.Equals(aoeNetDataComponent2.OwnerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && aoeNetDataComponent.OwnerTeamId.Equals(aoeNetDataComponent2.OwnerTeamId);
		if (!flag)
		{
			return flag;
		}
		return flag && aoeNetDataComponent.BDSource.ValueEquals(aoeNetDataComponent2.BDSource);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AoeNetDataComponent aoeNetDataComponent = ComponentSerializer<AoeNetDataComponent>.Cast(from);
		AoeNetDataComponent aoeNetDataComponent2 = ComponentSerializer<AoeNetDataComponent>.Cast(to);
		if (aoeNetDataComponent == null || aoeNetDataComponent2 == null)
		{
			return;
		}
		aoeNetDataComponent2.Position = aoeNetDataComponent.Position;
		aoeNetDataComponent2.LastFramePosition = aoeNetDataComponent.LastFramePosition;
		aoeNetDataComponent2.ForwardVector = aoeNetDataComponent.ForwardVector;
		aoeNetDataComponent2.Rotation = aoeNetDataComponent.Rotation;
		aoeNetDataComponent2.Radius = aoeNetDataComponent.Radius;
		aoeNetDataComponent2.AoeId = aoeNetDataComponent.AoeId;
		aoeNetDataComponent2.InRangeEntityId.Clear();
		foreach (uint item in aoeNetDataComponent.InRangeEntityId)
		{
			aoeNetDataComponent2.InRangeEntityId.Add(item);
		}
		aoeNetDataComponent2.InRangeEntityId.Version = aoeNetDataComponent.InRangeEntityId.Version;
		aoeNetDataComponent2.CreateRangeEntityId.Clear();
		foreach (uint item2 in aoeNetDataComponent.CreateRangeEntityId)
		{
			aoeNetDataComponent2.CreateRangeEntityId.Add(item2);
		}
		aoeNetDataComponent2.CreateRangeEntityId.Version = aoeNetDataComponent.CreateRangeEntityId.Version;
		aoeNetDataComponent2.FollowEntityId = aoeNetDataComponent.FollowEntityId;
		aoeNetDataComponent2.FollowBias = aoeNetDataComponent.FollowBias;
		aoeNetDataComponent2.OwnerEntityId = aoeNetDataComponent.OwnerEntityId;
		aoeNetDataComponent2.OwnerTeamId = aoeNetDataComponent.OwnerTeamId;
		aoeNetDataComponent2.BDSource = aoeNetDataComponent.BDSource;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AoeNetDataComponent aoeNetDataComponent = ComponentSerializer<AoeNetDataComponent>.Cast(component);
		if (aoeNetDataComponent != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt((int)math.round(aoeNetDataComponent.Position.x * 1000f)).AddInt((int)math.round(aoeNetDataComponent.Position.y * 1000f)).AddInt((int)math.round(aoeNetDataComponent.Position.z * 1000f));
			stream.AddInt((int)math.round(aoeNetDataComponent.LastFramePosition.x * 1000f)).AddInt((int)math.round(aoeNetDataComponent.LastFramePosition.y * 1000f)).AddInt((int)math.round(aoeNetDataComponent.LastFramePosition.z * 1000f));
			stream.AddInt((int)math.round(aoeNetDataComponent.ForwardVector.x * 1000f)).AddInt((int)math.round(aoeNetDataComponent.ForwardVector.y * 1000f)).AddInt((int)math.round(aoeNetDataComponent.ForwardVector.z * 1000f));
			float3 float5 = aoeNetDataComponent.Rotation.ToEular();
			stream.AddInt((int)math.round(float5.x * 1000f)).AddInt((int)math.round(float5.y * 1000f)).AddInt((int)math.round(float5.z * 1000f));
			stream.AddInt((int)math.round(aoeNetDataComponent.Radius * 1000f));
			stream.AddInt(aoeNetDataComponent.AoeId);
			stream.AddValueVersionList(aoeNetDataComponent.InRangeEntityId);
			stream.AddValueVersionList(aoeNetDataComponent.CreateRangeEntityId);
			stream.AddUInt(aoeNetDataComponent.FollowEntityId);
			stream.AddInt((int)math.round(aoeNetDataComponent.FollowBias.x * 1000f)).AddInt((int)math.round(aoeNetDataComponent.FollowBias.y * 1000f)).AddInt((int)math.round(aoeNetDataComponent.FollowBias.z * 1000f));
			stream.AddUInt(aoeNetDataComponent.OwnerEntityId);
			stream.AddInt(aoeNetDataComponent.OwnerTeamId);
			stream.AddValueType(aoeNetDataComponent.BDSource);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		AoeNetDataComponent aoeNetDataComponent = ComponentSerializer<AoeNetDataComponent>.Cast(component);
		if (aoeNetDataComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(3);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != aoeNetDataComponent.Position;
		if (bool5.x || bool5.y || bool5.z)
		{
			aoeNetDataComponent.Position = float5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != aoeNetDataComponent.LastFramePosition;
		if (bool6.x || bool6.y || bool6.z)
		{
			aoeNetDataComponent.LastFramePosition = float6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = (float)stream.ReadInt() / 1000f;
		float7.y = (float)stream.ReadInt() / 1000f;
		float7.z = (float)stream.ReadInt() / 1000f;
		bool3 bool7 = float7 != aoeNetDataComponent.ForwardVector;
		if (bool7.x || bool7.y || bool7.z)
		{
			aoeNetDataComponent.ForwardVector = float7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		quaternion quaternion2 = quaternion.Euler(new float3
		{
			x = (float)stream.ReadInt() / 1000f,
			y = (float)stream.ReadInt() / 1000f,
			z = (float)stream.ReadInt() / 1000f
		});
		if (aoeNetDataComponent.Rotation != quaternion2)
		{
			aoeNetDataComponent.Rotation = quaternion2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float num = (float)stream.ReadInt() / 1000f;
		if (num != aoeNetDataComponent.Radius)
		{
			aoeNetDataComponent.Radius = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != aoeNetDataComponent.AoeId)
		{
			aoeNetDataComponent.AoeId = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(aoeNetDataComponent.InRangeEntityId);
		}
		else
		{
			stream.ReadValueVersionList(aoeNetDataComponent.InRangeEntityId);
		}
		if (flag)
		{
			stream.ReadValueVersionList(aoeNetDataComponent.CreateRangeEntityId);
		}
		else
		{
			stream.ReadValueVersionList(aoeNetDataComponent.CreateRangeEntityId);
		}
		uint num3 = stream.ReadUInt();
		if (num3 != aoeNetDataComponent.FollowEntityId)
		{
			aoeNetDataComponent.FollowEntityId = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		float3 float8 = default;
		float8.x = (float)stream.ReadInt() / 1000f;
		float8.y = (float)stream.ReadInt() / 1000f;
		float8.z = (float)stream.ReadInt() / 1000f;
		bool3 bool8 = float8 != aoeNetDataComponent.FollowBias;
		if (bool8.x || bool8.y || bool8.z)
		{
			aoeNetDataComponent.FollowBias = float8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != aoeNetDataComponent.OwnerEntityId)
		{
			aoeNetDataComponent.OwnerEntityId = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != aoeNetDataComponent.OwnerTeamId)
		{
			aoeNetDataComponent.OwnerTeamId = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		BDSource bDSource = stream.ReadValueType<BDSource>();
		if (!bDSource.ValueEquals(aoeNetDataComponent.BDSource))
		{
			aoeNetDataComponent.BDSource = bDSource;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
