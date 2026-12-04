using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class CollisionModuleSerializer
{
	public static void Read(this ref ParticleSystem.CollisionModule collision, NativeByteReader reader, int index, UniversalParticleSystemProxy proxy)
	{
		byte value = 0;
		reader.Serialize(ref value);
		collision.type = (ParticleSystemCollisionType)value;
		if (collision.type == ParticleSystemCollisionType.Planes)
		{
			int value2 = 0;
			reader.Serialize(ref value2);
			for (int i = 0; i < value2; i++)
			{
				collision.AddPlane(proxy.contexts[index].collisionPlanes[i]);
			}
		}
		else
		{
			byte value3 = 0;
			reader.Serialize(ref value3);
			collision.mode = (ParticleSystemCollisionMode)value3;
		}
		ParticleSystem.MinMaxCurve minMaxCurve = default;
		ParticleSystem.MinMaxCurve minMaxCurve2 = default;
		ParticleSystem.MinMaxCurve minMaxCurve3 = default;
		minMaxCurve.Read(reader);
		minMaxCurve2.Read(reader);
		minMaxCurve3.Read(reader);
		collision.dampen = minMaxCurve;
		collision.bounce = minMaxCurve2;
		collision.lifetimeLoss = minMaxCurve3;
		float value4 = 0f;
		float value5 = 0f;
		reader.Serialize(ref value4);
		reader.Serialize(ref value5);
		collision.minKillSpeed = value4;
		collision.maxKillSpeed = value5;
		float value6 = 0f;
		reader.Serialize(ref value6);
		collision.radiusScale = value6;
		if (collision.type == ParticleSystemCollisionType.World)
		{
			byte value7 = 0;
			reader.Serialize(ref value7);
			collision.quality = (ParticleSystemCollisionQuality)value7;
			int value8 = 0;
			reader.Serialize(ref value8);
			collision.collidesWith = value8;
			int value9 = 0;
			reader.Serialize(ref value9);
			collision.maxCollisionShapes = value9;
			bool value10 = false;
			reader.Serialize(ref value10);
			collision.enableDynamicColliders = value10;
			float value11 = 0f;
			reader.Serialize(ref value11);
			collision.colliderForce = value11;
			bool value12 = false;
			reader.Serialize(ref value12);
			collision.multiplyColliderForceByCollisionAngle = value12;
			bool value13 = false;
			reader.Serialize(ref value13);
			collision.multiplyColliderForceByParticleSpeed = value13;
			bool value14 = false;
			reader.Serialize(ref value14);
			collision.multiplyColliderForceByParticleSize = value14;
		}
		bool value15 = false;
		reader.Serialize(ref value15);
		collision.sendCollisionMessages = value15;
	}
}
