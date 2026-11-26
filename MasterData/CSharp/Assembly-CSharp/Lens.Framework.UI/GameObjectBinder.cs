using UnityEngine;

namespace Lens.Framework.UI;

[Binder(typeof(GameObject))]
public class GameObjectBinder : BinderBase
{
	public enum AttributeType
	{
		Active = 10003,
		Name = 20005
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			GameObject gameObject = mono as GameObject;
			if (linkerType == 10003 && gameObject.activeSelf != value)
			{
				gameObject.SetActive(value);
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			GameObject gameObject = mono as GameObject;
			if (linkerType == 20005)
			{
				gameObject.name = value;
			}
		}
	}
}
