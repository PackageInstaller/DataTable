using System;

[Flags]
public enum GEGICPNHHCL
{
	None = 0,
	LocomotionTranslation = 1,
	ActionTranslation = 2,
	Rotation = 4,
	AnyTranslation = LocomotionTranslation | ActionTranslation
}
