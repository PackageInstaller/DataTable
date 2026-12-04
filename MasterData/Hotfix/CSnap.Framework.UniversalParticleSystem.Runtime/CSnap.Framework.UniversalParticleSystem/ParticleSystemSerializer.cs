using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class ParticleSystemSerializer
{
	public static void Read(this ParticleSystem particleSystem, NativeByteReader reader, int index, UniversalParticleSystemProxy proxy)
	{
		ParticleSystemModuleFlags value = (ParticleSystemModuleFlags)0;
		reader.Serialize(ref value);
		ParticleSystem.MainModule main = particleSystem.main;
		main.Read(reader, index, proxy);
		particleSystem.GetComponent<ParticleSystemRenderer>().Read(reader, index, proxy);
		if (value.HasFlag(ParticleSystemModuleFlags.Emission))
		{
			ParticleSystem.EmissionModule emission = particleSystem.emission;
			emission.Read(reader);
			emission.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.Shape))
		{
			ParticleSystem.ShapeModule shape = particleSystem.shape;
			shape.Read(reader, index, proxy);
			shape.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.VelocityOverLifetime))
		{
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = particleSystem.velocityOverLifetime;
			velocityOverLifetime.Read(reader);
			velocityOverLifetime.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.LimitVelocityOverLifetime))
		{
			ParticleSystem.LimitVelocityOverLifetimeModule limitVelocityOverLifetimeModule = particleSystem.limitVelocityOverLifetime;
			limitVelocityOverLifetimeModule.Read(reader);
			limitVelocityOverLifetimeModule.enabled = true;
		}
		value.HasFlag(ParticleSystemModuleFlags.InheritVelocity);
		value.HasFlag(ParticleSystemModuleFlags.LifetimeByEmitterSpeed);
		if (value.HasFlag(ParticleSystemModuleFlags.ForceOverLifetime))
		{
			ParticleSystem.ForceOverLifetimeModule forceOverLifetimeModule = particleSystem.forceOverLifetime;
			forceOverLifetimeModule.Read(reader);
			forceOverLifetimeModule.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.ColorOverLifetime))
		{
			ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
			colorOverLifetime.Read(reader);
			colorOverLifetime.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.ColorBySpeed))
		{
			ParticleSystem.ColorBySpeedModule colorBySpeed = particleSystem.colorBySpeed;
			colorBySpeed.Read(reader);
			colorBySpeed.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.SizeOverLifetime))
		{
			ParticleSystem.SizeOverLifetimeModule sizeOverLifetimeModule = particleSystem.sizeOverLifetime;
			sizeOverLifetimeModule.Read(reader);
			sizeOverLifetimeModule.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.SizeBySpeed))
		{
			ParticleSystem.SizeBySpeedModule sizeBySpeedModule = particleSystem.sizeBySpeed;
			sizeBySpeedModule.Read(reader);
			sizeBySpeedModule.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.RotationOverLifetime))
		{
			ParticleSystem.RotationOverLifetimeModule rotationOverLifetime = particleSystem.rotationOverLifetime;
			rotationOverLifetime.Read(reader);
			rotationOverLifetime.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.RotationBySpeed))
		{
			ParticleSystem.RotationBySpeedModule rotationBySpeed = particleSystem.rotationBySpeed;
			rotationBySpeed.Read(reader);
			rotationBySpeed.enabled = true;
		}
		value.HasFlag(ParticleSystemModuleFlags.ExternalForces);
		if (value.HasFlag(ParticleSystemModuleFlags.Noise))
		{
			ParticleSystem.NoiseModule noise = particleSystem.noise;
			noise.Read(reader);
			noise.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.Collision))
		{
			ParticleSystem.CollisionModule collision = particleSystem.collision;
			collision.Read(reader, index, proxy);
			collision.enabled = true;
		}
		value.HasFlag(ParticleSystemModuleFlags.Trigger);
		if (value.HasFlag(ParticleSystemModuleFlags.SubEmitters))
		{
			ParticleSystem.SubEmittersModule subEmitters = particleSystem.subEmitters;
			subEmitters.Read(reader, index, proxy);
			subEmitters.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.TextureSheetAnimation))
		{
			ParticleSystem.TextureSheetAnimationModule textureSheetAnimation = particleSystem.textureSheetAnimation;
			textureSheetAnimation.Read(reader, index, proxy);
			textureSheetAnimation.enabled = true;
		}
		value.HasFlag(ParticleSystemModuleFlags.Lights);
		if (value.HasFlag(ParticleSystemModuleFlags.Trails))
		{
			ParticleSystem.TrailModule trailModule = particleSystem.trails;
			trailModule.Read(reader);
			trailModule.enabled = true;
		}
		if (value.HasFlag(ParticleSystemModuleFlags.CustomData))
		{
			ParticleSystem.CustomDataModule customData = particleSystem.customData;
			customData.Read(reader);
			customData.enabled = true;
		}
		MinMaxGradientSerializer.ReleaseGradients();
	}
}
