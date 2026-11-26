using System;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class BlackboardOverrideParam
{
	public string paramName;

	public BlackboardOverrideParamType paramType;

	public int intValue;

	public float floatValue;

	public bool boolValue;

	public string stringValue;

	public Vector3 vector3Value;

	public WorldConst.EEEPEntityGroup filterGroup;
}
