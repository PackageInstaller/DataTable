using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CameraMixTargetData
{
	public ECameraGroupTargetType targetType;

	public string FocusNode;

	public float Weight;

	public float Radius;

	public CameraMixTargetData()
	{
		targetType = ECameraGroupTargetType.ESelf;
		FocusNode = "";
		Weight = 1f;
		Radius = 0.3f;
	}
}
