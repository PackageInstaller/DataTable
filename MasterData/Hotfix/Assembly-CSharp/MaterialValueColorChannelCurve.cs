using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

public class MaterialValueColorChannelCurve : MaterialValueBase
{
	public AnimationCurve value = new AnimationCurve();

	private string _colorName;

	private string _channel;

	private Dictionary<Material, Color> _oldValue = new Dictionary<Material, Color>();

	public MaterialValueColorChannelCurve()
	{
		_typeName = "ColorChannelCurve";
	}

	public override void Init()
	{
		List<string> list = propertyName.ParseCommonStrFromStr_cache('.');
		if (list.Count > 0)
		{
			_colorName = list.get_Item(0);
		}
		if (list.Count > 1)
		{
			_channel = list.get_Item(1);
		}
	}

	public override void Tick(Material mat, float time)
	{
		if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Init)
		{
			Color color = mat.GetColor(_colorName);
			_oldValue.set_Item(mat, color);
			SetColorChannel(mat, _colorName, color, _channel, value.Evaluate(time));
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Running)
		{
			SetColorChannel(mat, _colorName, _oldValue.get_Item(mat), _channel, value.Evaluate(time));
		}
		else if (ModelMatModifier.TickPhase == ModelMatModifier.Phase.Term)
		{
			if (restore)
			{
				mat.SetColor(_colorName, _oldValue.get_Item(mat));
			}
			_oldValue.Remove(mat);
		}
	}

	public override void Tick(Renderer renderer, float time)
	{
	}

	public override object GetValue(Material item)
	{
		return item.GetColor(_colorName);
	}
}
