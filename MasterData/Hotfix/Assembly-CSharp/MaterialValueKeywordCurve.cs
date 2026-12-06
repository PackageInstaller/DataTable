using UnityEngine;

public class MaterialValueKeywordCurve : MaterialValueBase
{
	public AnimationCurve value = new AnimationCurve();

	public MaterialValueKeywordCurve()
	{
		_typeName = "KeywordCurve";
	}

	public override void Init()
	{
	}

	public override void Tick(Material mat, float time)
	{
		if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Init)
		{
			if ((double)value.Evaluate(time) > 0.5 && !mat.IsKeywordEnabled(propertyName))
			{
				mat.EnableKeyword(propertyName);
			}
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Running)
		{
			bool flag = (double)value.Evaluate(time) > 0.5;
			if (flag && !mat.IsKeywordEnabled(propertyName))
			{
				mat.EnableKeyword(propertyName);
			}
			else if (!flag && mat.IsKeywordEnabled(propertyName))
			{
				mat.DisableKeyword(propertyName);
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
