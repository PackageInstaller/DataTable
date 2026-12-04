#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class ProjectileTagComponentSerializer : ComponentSerializer<ProjectileTagComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 77;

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
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, int5, int6);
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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int7, int8);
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
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, int9, int10);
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
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, int11, int12);
			return flag;
		}
		int3 int13 = default;
		int13.x = lhs.ReadInt();
		int13.y = lhs.ReadInt();
		int13.z = lhs.ReadInt();
		int3 int14 = default;
		int14.x = rhs.ReadInt();
		int14.y = rhs.ReadInt();
		int14.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int13 - int14) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, int13, int14);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && (float)math.abs(num3 - num4) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && (float)math.abs(num5 - num6) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && (float)math.abs(num7 - num8) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ProjectileTagComponent projectileTagComponent = ComponentSerializer<ProjectileTagComponent>.Cast(lhs);
		ProjectileTagComponent projectileTagComponent2 = ComponentSerializer<ProjectileTagComponent>.Cast(rhs);
		if (projectileTagComponent == null || projectileTagComponent2 == null)
		{
			return false;
		}
		bool flag = true && projectileTagComponent.m_SpawnFrame.Equals(projectileTagComponent2.m_SpawnFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(projectileTagComponent.m_InitScale - projectileTagComponent2.m_InitScale) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(projectileTagComponent.m_InitPos - projectileTagComponent2.m_InitPos) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(projectileTagComponent.m_InitRot - projectileTagComponent2.m_InitRot) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(projectileTagComponent.m_InitVelocity - projectileTagComponent2.m_InitVelocity) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(projectileTagComponent.m_InitRotationVelocity - projectileTagComponent2.m_InitRotationVelocity) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(projectileTagComponent.m_MaxSpeed - projectileTagComponent2.m_MaxSpeed) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && projectileTagComponent.m_UseRigidbody.Equals(projectileTagComponent2.m_UseRigidbody);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(projectileTagComponent.m_RigidbodyMass - projectileTagComponent2.m_RigidbodyMass) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && math.abs(projectileTagComponent.m_InitialLifeSpan - projectileTagComponent2.m_InitialLifeSpan) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ProjectileTagComponent projectileTagComponent = ComponentSerializer<ProjectileTagComponent>.Cast(from);
		ProjectileTagComponent projectileTagComponent2 = ComponentSerializer<ProjectileTagComponent>.Cast(to);
		if (projectileTagComponent != null && projectileTagComponent2 != null)
		{
			projectileTagComponent2.m_SpawnFrame = projectileTagComponent.m_SpawnFrame;
			projectileTagComponent2.m_InitScale = projectileTagComponent.m_InitScale;
			projectileTagComponent2.m_InitPos = projectileTagComponent.m_InitPos;
			projectileTagComponent2.m_InitRot = projectileTagComponent.m_InitRot;
			projectileTagComponent2.m_InitVelocity = projectileTagComponent.m_InitVelocity;
			projectileTagComponent2.m_InitRotationVelocity = projectileTagComponent.m_InitRotationVelocity;
			projectileTagComponent2.m_MaxSpeed = projectileTagComponent.m_MaxSpeed;
			projectileTagComponent2.m_UseRigidbody = projectileTagComponent.m_UseRigidbody;
			projectileTagComponent2.m_RigidbodyMass = projectileTagComponent.m_RigidbodyMass;
			projectileTagComponent2.m_InitialLifeSpan = projectileTagComponent.m_InitialLifeSpan;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ProjectileTagComponent projectileTagComponent = ComponentSerializer<ProjectileTagComponent>.Cast(component);
		if (projectileTagComponent != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddUInt(projectileTagComponent.m_SpawnFrame);
			stream.AddInt((int)math.round(projectileTagComponent.m_InitScale.x * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitScale.y * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitScale.z * 1000f));
			stream.AddInt((int)math.round(projectileTagComponent.m_InitPos.x * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitPos.y * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitPos.z * 1000f));
			stream.AddInt((int)math.round(projectileTagComponent.m_InitRot.x * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitRot.y * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitRot.z * 1000f));
			stream.AddInt((int)math.round(projectileTagComponent.m_InitVelocity.x * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitVelocity.y * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitVelocity.z * 1000f));
			stream.AddInt((int)math.round(projectileTagComponent.m_InitRotationVelocity.x * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitRotationVelocity.y * 1000f)).AddInt((int)math.round(projectileTagComponent.m_InitRotationVelocity.z * 1000f));
			stream.AddInt((int)math.round(projectileTagComponent.m_MaxSpeed * 1000f));
			stream.AddInt((int)math.round(projectileTagComponent.m_RigidbodyMass * 1000f));
			stream.AddInt((int)math.round(projectileTagComponent.m_InitialLifeSpan * 1000f));
			ulong num = 0uL;
			if (projectileTagComponent.m_UseRigidbody)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		ProjectileTagComponent projectileTagComponent = ComponentSerializer<ProjectileTagComponent>.Cast(component);
		if (projectileTagComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(3);
		uint num = stream.ReadUInt();
		if (num != projectileTagComponent.m_SpawnFrame)
		{
			projectileTagComponent.m_SpawnFrame = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != projectileTagComponent.m_InitScale;
		if (bool5.x || bool5.y || bool5.z)
		{
			projectileTagComponent.m_InitScale = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != projectileTagComponent.m_InitPos;
		if (bool6.x || bool6.y || bool6.z)
		{
			projectileTagComponent.m_InitPos = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = (float)stream.ReadInt() / 1000f;
		float7.y = (float)stream.ReadInt() / 1000f;
		float7.z = (float)stream.ReadInt() / 1000f;
		bool3 bool7 = float7 != projectileTagComponent.m_InitRot;
		if (bool7.x || bool7.y || bool7.z)
		{
			projectileTagComponent.m_InitRot = float7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float8 = default;
		float8.x = (float)stream.ReadInt() / 1000f;
		float8.y = (float)stream.ReadInt() / 1000f;
		float8.z = (float)stream.ReadInt() / 1000f;
		bool3 bool8 = float8 != projectileTagComponent.m_InitVelocity;
		if (bool8.x || bool8.y || bool8.z)
		{
			projectileTagComponent.m_InitVelocity = float8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float9 = default;
		float9.x = (float)stream.ReadInt() / 1000f;
		float9.y = (float)stream.ReadInt() / 1000f;
		float9.z = (float)stream.ReadInt() / 1000f;
		bool3 bool9 = float9 != projectileTagComponent.m_InitRotationVelocity;
		if (bool9.x || bool9.y || bool9.z)
		{
			projectileTagComponent.m_InitRotationVelocity = float9;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num2 = (float)stream.ReadInt() / 1000f;
		if (num2 != projectileTagComponent.m_MaxSpeed)
		{
			projectileTagComponent.m_MaxSpeed = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num3 = (float)stream.ReadInt() / 1000f;
		if (num3 != projectileTagComponent.m_RigidbodyMass)
		{
			projectileTagComponent.m_RigidbodyMass = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != projectileTagComponent.m_InitialLifeSpan)
		{
			projectileTagComponent.m_InitialLifeSpan = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		projectileTagComponent.m_UseRigidbody = (num5 & 1) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
