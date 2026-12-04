using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class SubEmittersModuleSerializer
{
	public static void Read(this ref ParticleSystem.SubEmittersModule subEmitters, NativeByteReader reader, int index, UniversalParticleSystemProxy proxy)
	{
		int value = 0;
		reader.Serialize(ref value);
		if (value == 0)
		{
			return;
		}
		ParticleSystem particleSystem = proxy.ParticleSystems.get_Item(index);
		for (int i = 0; i < value; i++)
		{
			int value2 = 0;
			reader.Serialize(ref value2);
			bool flag = proxy.TryGetParticleSystem(value2, out var ps);
			ParticleSystemSubEmitterType value3 = ParticleSystemSubEmitterType.Birth;
			reader.Serialize(ref value3);
			ParticleSystemSubEmitterProperties value4 = ParticleSystemSubEmitterProperties.InheritNothing;
			reader.Serialize(ref value4);
			float value5 = 0f;
			reader.Serialize(ref value5);
			if (flag)
			{
				ps.transform.SetParent(particleSystem.transform, worldPositionStays: false);
				subEmitters.AddSubEmitter(ps, value3, value4, value5);
			}
		}
	}
}
