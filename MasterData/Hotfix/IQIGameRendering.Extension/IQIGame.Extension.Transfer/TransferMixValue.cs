using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Extension.Transfer;

[Serializable]
public struct TransferMixValue
{
	public float duration;

	public float start;

	public float end;

	public float fValue;

	public int iValue;

	public Color cValue;

	public Vector4 vValue;

	public Texture tValue;

	public bool bValue;

	public Material usingMaterial;

	public List<MaterialProps> materialProperties;

	public static TransferMixValue operator *(TransferMixValue a, float weight)
	{
		TransferMixValue result = a;
		result.fValue *= weight;
		result.iValue = (int)((float)result.iValue * weight);
		result.cValue *= weight;
		result.vValue *= weight;
		return result;
	}

	public static TransferMixValue operator /(TransferMixValue a, float weight)
	{
		TransferMixValue result = a;
		if (weight == 0f)
		{
			return result;
		}
		result.fValue /= weight;
		result.iValue = (int)((float)result.iValue / weight);
		result.cValue /= weight;
		result.vValue /= weight;
		return result;
	}

	public static TransferMixValue operator +(TransferMixValue a, TransferMixValue b)
	{
		TransferMixValue result = a;
		result.fValue += b.fValue;
		result.iValue += b.iValue;
		result.cValue += b.cValue;
		result.vValue += b.vValue;
		return result;
	}

	public static TransferMixValue operator -(TransferMixValue a, TransferMixValue b)
	{
		TransferMixValue result = a;
		result.fValue -= b.fValue;
		result.iValue -= b.iValue;
		result.cValue -= b.cValue;
		result.vValue -= b.vValue;
		return result;
	}

	public static TransferMixValue Lerp(TransferMixValue a, TransferMixValue b, float factor)
	{
		return new TransferMixValue
		{
			fValue = Mathf.Lerp(a.fValue, b.fValue, factor),
			iValue = (int)Mathf.Lerp(a.iValue, b.iValue, factor),
			cValue = Color.Lerp(a.cValue, b.cValue, factor),
			vValue = Vector4.Lerp(a.vValue, b.vValue, factor),
			bValue = ((factor >= 1f) ? b.bValue : a.bValue),
			tValue = ((factor >= 1f) ? b.tValue : a.tValue)
		};
	}

	public static TransferMixValue Lerp(TransferMixValue a, TransferMixValue b, Material mat, List<MaterialProps> matMixContainer, float factor)
	{
		TransferMixValue result = new TransferMixValue
		{
			fValue = Mathf.Lerp(a.fValue, b.fValue, factor),
			iValue = (int)Mathf.Lerp(a.iValue, b.iValue, factor),
			cValue = Color.Lerp(a.cValue, b.cValue, factor),
			vValue = Vector4.Lerp(a.vValue, b.vValue, factor),
			bValue = ((factor >= 1f) ? b.bValue : a.bValue),
			tValue = ((factor >= 1f) ? b.tValue : a.tValue)
		};
		if (matMixContainer != null && a.materialProperties != null && b.materialProperties != null)
		{
			int num = Mathf.Min(matMixContainer.Count, a.materialProperties.Count, b.materialProperties.Count);
			for (int i = 0; i < num; i++)
			{
				matMixContainer.set_Item(i, MaterialProps.Lerp(a.materialProperties.get_Item(i), b.materialProperties.get_Item(i), factor));
			}
			result.usingMaterial = mat;
			result.materialProperties = matMixContainer;
		}
		return result;
	}

	public override string ToString()
	{
		return $"int : {iValue} | float : {fValue} | color : {cValue} | vector : {vValue} | texture : {tValue} | bool : {bValue}";
	}
}
