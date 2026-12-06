using Framework.Helper;
using UnityEngine;

public class MaterialValueKeyword : MaterialValueBase
{
	public static bool NoFresnel;

	private string _propertyNameLower;

	public MaterialValueKeyword()
	{
		_typeName = "Keyword";
	}

	public override void Init()
	{
	}

	public override void Tick(Material mat, float time)
	{
		if (NoFresnel && !propertyName.IsNullOrEmpty())
		{
			if (_propertyNameLower == null)
			{
				_propertyNameLower = propertyName.ToLower();
			}
			if (_propertyNameLower.Contains("fresnel"))
			{
				if (mat.IsKeywordEnabled(propertyName))
				{
					mat.DisableKeyword(propertyName);
				}
				return;
			}
		}
		if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Init)
		{
			if (!mat.IsKeywordEnabled(propertyName))
			{
				mat.EnableKeyword(propertyName);
			}
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Term && restore && mat.IsKeywordEnabled(propertyName))
		{
			mat.DisableKeyword(propertyName);
		}
	}

	public override void Tick(Renderer renderer, float time)
	{
	}

	public override object GetValue(Material item)
	{
		return item.IsKeywordEnabled(propertyName);
	}
}
