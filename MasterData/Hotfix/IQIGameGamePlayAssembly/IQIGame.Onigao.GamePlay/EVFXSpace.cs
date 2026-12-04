using System;

namespace IQIGame.Onigao.GamePlay;

[Flags]
public enum EVFXSpace
{
	Auto = 0,
	LocalPosition = 1,
	LocalRotation = 2,
	WorldPosition = 4,
	WorldRotation = 8,
	Local = LocalPosition | LocalRotation,
	World = WorldPosition | WorldRotation
}
