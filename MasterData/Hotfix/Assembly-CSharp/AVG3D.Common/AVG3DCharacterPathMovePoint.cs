using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCharacterPathMovePoint
{
	public uint index;

	public AnimationParam[] animationParams = Array.Empty<AnimationParam>();
}
