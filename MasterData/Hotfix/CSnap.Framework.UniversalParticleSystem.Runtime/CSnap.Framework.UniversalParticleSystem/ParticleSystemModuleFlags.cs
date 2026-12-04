using System;

namespace CSnap.Framework.UniversalParticleSystem;

[Flags]
public enum ParticleSystemModuleFlags
{
	Emission = 1,
	Shape = 2,
	VelocityOverLifetime = 4,
	LimitVelocityOverLifetime = 8,
	InheritVelocity = 0x10,
	LifetimeByEmitterSpeed = 0x20,
	ForceOverLifetime = 0x40,
	ColorOverLifetime = 0x80,
	ColorBySpeed = 0x100,
	SizeOverLifetime = 0x200,
	SizeBySpeed = 0x400,
	RotationOverLifetime = 0x800,
	RotationBySpeed = 0x1000,
	ExternalForces = 0x2000,
	Noise = 0x4000,
	Collision = 0x8000,
	Trigger = 0x10000,
	SubEmitters = 0x20000,
	TextureSheetAnimation = 0x40000,
	Lights = 0x80000,
	Trails = 0x100000,
	CustomData = 0x200000
}
