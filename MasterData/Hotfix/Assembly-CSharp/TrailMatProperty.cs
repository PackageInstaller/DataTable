using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TrailMatProperty
{
	[Header("材质属性名")]
	public string propertyName;

	[Header("属性曲线")]
	public AnimationCurve propertyCurve;

	[Header("生效材质")]
	public List<string> matNameList;
}
