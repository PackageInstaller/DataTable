namespace UnityEngine
{
	[Flags]
	public enum ParticleSystemOptionalModule
	{
		SizeOverLifetime = 1,
		RotationOverLifetime = 2,
		ColorOverLifetime = 4,
		TextureSheetAnimation = 8,
		VelocityOverLifetime = 0x10,
		InheritVelocity = 0x20,
		ForceOverLifetime = 0x40,
		ExternalForces = 0x80,
		LifetimeByEmitterSpeed = 0x100,
		LimitVelocityOverLifetime = 0x200,
		Noise = 0x400,
		SizeBySpeed = 0x800,
		RotationBySpeed = 0x1000,
		ColorBySpeed = 0x2000,
		Collision = 0x4000,
		Trails = 0x8000,
		Trigger = 0x10000,
		SubEmitters = 0x20000,
		Lights = 0x40000,
		CustomData = 0x80000
	}
}
