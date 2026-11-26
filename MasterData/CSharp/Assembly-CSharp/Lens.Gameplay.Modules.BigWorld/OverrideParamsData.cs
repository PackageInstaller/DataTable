using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class OverrideParamsData : ITransmitArgs, IClass
{
	public Dictionary<string, bool> boolOverrideParamDict = new Dictionary<string, bool>();

	public Dictionary<string, int> intOverrideParamDict = new Dictionary<string, int>();

	public Dictionary<string, float> floatOverrideParamDict = new Dictionary<string, float>();

	public Dictionary<string, string> stringOverrideParamDict = new Dictionary<string, string>();

	public Dictionary<string, Vector3> v3OverrideParamDict = new Dictionary<string, Vector3>();

	public Dictionary<string, List<int>> listIntOverrideParamDict = new Dictionary<string, List<int>>();

	public Dictionary<string, List<float>> listFloatOverrideParamDict = new Dictionary<string, List<float>>();

	public Dictionary<string, List<string>> listStringOverrideParamDict = new Dictionary<string, List<string>>();

	public Dictionary<string, List<Vector3>> listV3OverrideParamDict = new Dictionary<string, List<Vector3>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		boolOverrideParamDict?.Clear();
		intOverrideParamDict?.Clear();
		floatOverrideParamDict?.Clear();
		stringOverrideParamDict?.Clear();
		v3OverrideParamDict?.Clear();
		listIntOverrideParamDict?.Clear();
		listFloatOverrideParamDict?.Clear();
		listStringOverrideParamDict?.Clear();
		listV3OverrideParamDict?.Clear();
	}
}
