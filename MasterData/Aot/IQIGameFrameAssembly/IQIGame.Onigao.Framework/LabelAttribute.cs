using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class LabelAttribute : PropertyAttribute
{
	public string name;

	public LabelAttribute(string name)
	{
		this.name = name;
	}
}
