using System;
using System.Collections.Generic;
using UnityEngine;

public class SkinPositionScaleInfo
{
	public bool isCommonCustom;

	public bool isSpineScaleCustom;

	public bool isArmouredScaleCustom;

	public bool isArmouredSpineScaleCustom;

	public float commonScale;

	public Vector2 commonPosition;

	public float spineScale;

	public Vector2 spinePosition;

	public float armouredScale;

	public Vector2 armouredPosition;

	public float armouredSpineScale;

	public Vector2 armouredSpinePosition;

	public SkinPositionScaleInfo(Dictionary<string, object> obj)
	{
		isCommonCustom = Convert.ToBoolean(obj.get_Item("customDef").ToString());
		isSpineScaleCustom = Convert.ToBoolean(obj.get_Item("spineDef").ToString());
		isArmouredScaleCustom = Convert.ToBoolean(obj.get_Item("armoureDef").ToString());
		isArmouredSpineScaleCustom = Convert.ToBoolean(obj.get_Item("armoureSpineDef").ToString());
		if (isCommonCustom)
		{
			commonScale = Convert.ToSingle(obj.get_Item("scale").ToString());
			commonPosition = StringToVectorVector(obj.get_Item("pos").ToString());
		}
		if (isSpineScaleCustom)
		{
			spineScale = Convert.ToSingle(obj.get_Item("spine").ToString());
			spinePosition = StringToVectorVector(obj.get_Item("spinePos").ToString());
		}
		if (isArmouredScaleCustom)
		{
			armouredScale = Convert.ToSingle(obj.get_Item("armoure").ToString());
			armouredPosition = StringToVectorVector(obj.get_Item("armourePos").ToString());
		}
		if (isArmouredSpineScaleCustom)
		{
			armouredSpineScale = Convert.ToSingle(obj.get_Item("armoureSpine").ToString());
			armouredSpinePosition = StringToVectorVector(obj.get_Item("armourePosSpine").ToString());
		}
	}

	private Vector2 StringToVectorVector(string positionString)
	{
		string[] array = positionString.Split(';');
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		return new Vector2(x, y);
	}
}
