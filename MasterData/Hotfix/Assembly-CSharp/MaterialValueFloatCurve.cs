using System.Collections.Generic;
using UnityEngine;

public class MaterialValueFloatCurve : MaterialValueBase
{
	public AnimationCurve value = new AnimationCurve();

	private Dictionary<Material, float> _oldValue = new Dictionary<Material, float>();

	public MaterialValueFloatCurve()
	{
		_typeName = "FloatCurve";
	}

	public override void Init()
	{
	}

	public override void Tick(Material mat, float time)
	{
		if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Init)
		{
			float num = mat.GetFloat(propertyName);
			_oldValue.set_Item(mat, num);
			mat.SetFloat(propertyName, value.Evaluate(time));
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Running)
		{
			mat.SetFloat(propertyName, value.Evaluate(time));
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Term)
		{
			if (restore)
			{
				mat.SetFloat(propertyName, _oldValue.get_Item(mat));
			}
			_oldValue.Remove(mat);
		}
	}

	public override void Tick(Renderer renderer, float time)
	{
	}

	public override object GetValue(Material item)
	{
		return item.GetFloat(propertyName);
	}
}
