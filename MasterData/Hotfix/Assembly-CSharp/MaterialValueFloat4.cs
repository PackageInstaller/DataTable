using System.Collections.Generic;
using UnityEngine;

public class MaterialValueFloat4 : MaterialValueBase
{
	public Vector4 value;

	private Dictionary<Material, Vector4> _oldValue = new Dictionary<Material, Vector4>();

	public MaterialValueFloat4()
	{
		_typeName = "Float4";
	}

	public override void Init()
	{
	}

	public override void Tick(Material mat, float time)
	{
		if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Init)
		{
			Vector4 vector = mat.GetVector(propertyName);
			_oldValue.set_Item(mat, vector);
			mat.SetVector(propertyName, value);
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Term)
		{
			if (restore)
			{
				mat.SetVector(propertyName, _oldValue.get_Item(mat));
			}
			_oldValue.Remove(mat);
		}
	}

	public override void Tick(Renderer renderer, float time)
	{
	}

	public override object GetValue(Material item)
	{
		return item.GetVector(propertyName);
	}
}
