using System;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

[Serializable]
public class InstancePropertyDebugEntry
{
	public const string TypeFloat = "Float";

	public const string TypeVector = "Vector";

	public string Name;

	public int PropertyId;

	public string Type;

	public float FloatValue;

	public Vector4 VectorValue;

	private bool IsFloat => Type == "Float";

	private bool IsVector => Type == "Vector";
}
