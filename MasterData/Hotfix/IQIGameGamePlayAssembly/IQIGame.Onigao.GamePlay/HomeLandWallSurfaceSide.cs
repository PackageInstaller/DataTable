using System;

namespace IQIGame.Onigao.GamePlay;

[Flags]
public enum HomeLandWallSurfaceSide : byte
{
	None = 0,
	Front = 1,
	Back = 2,
	Both = Front | Back
}
