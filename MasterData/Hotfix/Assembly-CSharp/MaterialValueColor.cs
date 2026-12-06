using System.Collections.Generic;
using UnityEngine;

public class MaterialValueColor : MaterialValueBase
{
	public Color value;

	private Dictionary<Material, Color> _oldValue = new Dictionary<Material, Color>();

	public MaterialValueColor()
	{
		_typeName = "Color";
	}

	public override void Init()
	{
	}

	public override void Tick(Material mat, float time)
	{
		if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Init)
		{
			Color color = mat.GetColor(propertyName);
			_oldValue.set_Item(mat, color);
			mat.SetColor(propertyName, value);
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Term)
		{
			if (restore)
			{
				mat.SetColor(propertyName, _oldValue.get_Item(mat));
			}
			_oldValue.Remove(mat);
		}
	}

	public override void Tick(Renderer renderer, float time)
	{
	}

	public override object GetValue(Material item)
	{
		return item.GetColor(propertyName);
	}
}
