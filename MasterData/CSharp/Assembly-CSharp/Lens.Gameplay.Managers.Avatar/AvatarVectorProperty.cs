using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class AvatarVectorProperty : AvatarProperty
{
	public Vector4 Value;

	public void SetValue(Vector4 vector)
	{
		Value = vector;
	}

	public void SetValue(Vector3 vector)
	{
		Value.Set(vector.x, vector.y, vector.z, 0f);
	}

	public void SetValue(Vector2 vector)
	{
		Value.Set(vector.x, vector.y, 0f, 0f);
	}

	public override void Apply(Material mpb)
	{
		mpb.SetVector(name, Value);
	}

	public override AvatarProperty Clone()
	{
		return new AvatarVectorProperty
		{
			name = name,
			Value = Value
		};
	}

	public override string ToString()
	{
		return "Vector" + AvatarProperty.splitter + string.Format(AvatarProperty.vectorprecision, Value.x, Value.y, Value.z, Value.w) + ";" + name;
	}
}
