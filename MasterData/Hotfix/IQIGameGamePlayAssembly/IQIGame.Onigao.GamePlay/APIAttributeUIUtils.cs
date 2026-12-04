using System.Linq;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIAttributeUIUtils
{
	public const float FACTOR = 0.01f;

	private const float MeterFactor = 0.001f;

	private static string[] _petAttrFramePath = new string[3] { "Res/05_Images/Sprite/UIHero/HeroEquip_PetRamBG_01.png", "Res/05_Images/Sprite/UIHero/HeroEquip_PetRamBG_02.png", "Res/05_Images/Sprite/UIHero/HeroEquip_PetRamBG_03.png" };

	public static readonly Color downTxtColor = new Color(1f, 1f, 1f, 1f);

	public static readonly Color upTxtColor = new Color(1f, 1f, 1f, 1f);

	public static string GetStrAttributeValue(int showType, float attrValue)
	{
		return showType switch
		{
			1 => GetStrAttributeValueRate(attrValue), 
			2 => GetStrAttributeMeterValue(attrValue), 
			_ => GetStrAttributeValueNum(attrValue), 
		};
	}

	public static string GetPetAttributeFramePath(UIPetSlotType slotType)
	{
		if ((int)slotType < _petAttrFramePath.Length)
		{
			return _petAttrFramePath[(int)slotType];
		}
		return _petAttrFramePath.Last();
	}

	private static string GetStrAttributeValueRate(float attrValue)
	{
		float num = 0.01f * attrValue;
		int num2 = (int)num;
		if ((float)num2 == num)
		{
			return num2 + "%";
		}
		return num.ToString("0.00") + "%";
	}

	private static string GetStrAttributeValueNum(float attrValue)
	{
		return ((int)Mathf.Round(attrValue)).ToString();
	}

	private static string GetStrAttributeMeterValue(float attrValue)
	{
		float num = 0.001f * attrValue;
		int num2 = (int)num;
		if (Mathf.Abs((float)num2 - num) < 0.0001f)
		{
			return num2 + "m";
		}
		return num.ToString("0.0") + "m";
	}
}
