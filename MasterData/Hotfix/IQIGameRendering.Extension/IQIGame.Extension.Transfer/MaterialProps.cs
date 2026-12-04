using System;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Extension.Transfer;

[Serializable]
public struct MaterialProps
{
	public float fValue;

	public int iValue;

	public Color cValue;

	public Vector4 vValue;

	public Texture tValue;

	public bool bValue;

	public string propertyKey;

	public GameRender.PropertyType valueType;

	public static MaterialProps Lerp(MaterialProps a, MaterialProps b, float factor)
	{
		MaterialProps result = a;
		result.fValue = Mathf.Lerp(a.fValue, b.fValue, factor);
		result.iValue = (int)Mathf.Lerp(a.iValue, b.iValue, factor);
		result.cValue = Color.Lerp(a.cValue, b.cValue, factor);
		result.vValue = Vector4.Lerp(a.vValue, b.vValue, factor);
		result.bValue = ((factor >= 1f) ? b.bValue : a.bValue);
		result.tValue = ((factor >= 1f) ? b.tValue : a.tValue);
		return result;
	}
}
