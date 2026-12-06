using GameLogic.Helper;
using UnityEngine;

public class CommonColor
{
	public static readonly Color C_BLACK = GLMisc.Color(0, 0, 0);

	public static readonly Color C_E2E2E2 = new Color(226f / 255f, 226f / 255f, 226f / 255f);

	public static readonly Color C_959595 = new Color(149f / 255f, 149f / 255f, 149f / 255f);

	public static readonly Color C_929292 = new Color(146f / 255f, 146f / 255f, 146f / 255f);

	public static readonly Color C_F6F6F0 = new Color(246f / 255f, 246f / 255f, 240f / 255f);

	public static readonly Color C_151416 = new Color(21f / 255f, 20f / 255f, 22f / 255f);

	public static readonly Color C_666666 = new Color(0.4f, 0.4f, 0.4f);

	public static readonly Color C_76C477 = new Color(118f / 255f, 196f / 255f, 7f / 15f);

	public static readonly Color C_D0FF95 = new Color(208f / 255f, 1f, 149f / 255f);

	public static readonly Color C_FF5863 = new Color(1f, 88f / 255f, 99f / 255f);

	public static readonly Color C_EB0000 = GLMisc.Color(235, 0, 0);

	public static readonly Color C_F3CC47 = new Color(243f / 255f, 0.8f, 71f / 255f);

	public static readonly Color C_FFFFFF = new Color(1f, 1f, 1f);

	public static readonly Color C_FF0000 = new Color(235f / 255f, 0f, 0f);

	public static readonly Color C_AWAKE_BAR = new Color(243f / 255f, 172f / 255f, 71f / 255f);

	public static readonly Color C_TRAIT1 = new Color(243f / 255f, 0.8f, 71f / 255f);

	public static readonly Color C_TRAIT2 = new Color(0f, 149f / 255f, 197f / 255f);

	public static readonly Color C_TRAIT3 = new Color(231f / 255f, 84f / 255f, 0.6f);

	public static Color[] C_TRAITS = new Color[3] { C_TRAIT1, C_TRAIT2, C_TRAIT3 };

	public static readonly Color C_RARITY1 = GLMisc.Color(203, 204, 212);

	public static readonly Color C_RARITY2 = GLMisc.Color(166, 231, 90);

	public static readonly Color C_RARITY3 = GLMisc.Color(35, 180, 255);

	public static readonly Color C_RARITY4 = GLMisc.Color(145, 27, 255);

	public static readonly Color C_RARITY5 = GLMisc.Color(255, 158, 2);

	public static readonly Color C_RARITY6 = GLMisc.Color(231, 44, 75);

	public static Color[] C_RARITYS = new Color[6] { C_RARITY1, C_RARITY2, C_RARITY3, C_RARITY4, C_RARITY5, C_RARITY6 };

	public static readonly Color C_FFAD39 = GLMisc.Color(255, 242, 37);

	public static readonly Color C_FF3939 = GLMisc.Color(255, 132, 23);

	public static readonly Color C_IceTop = GLMisc.Color(63, 235, 255);

	public static readonly Color C_FireTop = GLMisc.Color(255, 130, 130);

	public static readonly Color C_ThunderTop = GLMisc.Color(255, 254, 133);

	public static readonly Color C_WaveTop = GLMisc.Color(55, 255, 187);

	public static readonly Color C_Talent_Inactive = GLMisc.Color(146, 146, 146);

	public static readonly Color C_Talent_Activable = C_FFFFFF;

	public static readonly Color C_Talent_ActivableDIY = GLMisc.Color(6, 24, 38);

	public static readonly Color C_Talent_Active = GLMisc.Color(255, 133, 96);

	public static Color C_FF8560 = GLMisc.Color(255, 133, 96);

	public static Color C_85D7E5 = GLMisc.Color(133, 215, 229);

	public static Color C_8DABC1 = GLMisc.Color(141, 171, 193);

	public static Color C_539EDD = GLMisc.Color(83, 158, 221);

	public static Color C_F6D85B = GLMisc.Color(246, 216, 91);

	public static Color C_D76262 = GLMisc.Color(215, 98, 98);

	public static Color C_71C499 = GLMisc.Color(113, 196, 153);

	public static Color C_99AED3 = GLMisc.Color(153, 174, 211);

	public static Color C_F0ECA8 = GLMisc.Color(240, 236, 168);

	public static Color C_F0A8A8 = GLMisc.Color(240, 168, 168);

	public static Color C_A9CAB6 = GLMisc.Color(169, 202, 182);

	public static Color C_DownLoad = GLMisc.Color(208, 255, 149);

	public static Color C_Load = GLMisc.Color(255, 133, 96);

	public static Color C_Card_R = GLMisc.Color(87, 170, 250);

	public static Color C_Card_SR = GLMisc.Color(129, 0, 250);

	public static Color C_Card_SSR = GLMisc.Color(250, 183, 76);

	public static Color C_Card_UR = GLMisc.Color(231, 76, 91);

	public static Color C_Item_RARITY1 = GLMisc.Color(203, 204, 212);

	public static Color C_Item_RARITY2 = GLMisc.Color(166, 231, 90);

	public static Color C_Item_RARITY3 = GLMisc.Color(35, 180, 255);

	public static Color C_Item_RARITY4 = GLMisc.Color(145, 27, 255);

	public static Color C_Item_RARITY5 = GLMisc.Color(255, 158, 2);

	public static Color C_Item_RARITY6 = GLMisc.Color(231, 44, 75);

	public static Color C_DamageDown = GLMisc.Color(197, 197, 197);

	public static Color C_DamageUp = GLMisc.Color(255, 255, 255);

	public static Color C_BuffPositive = GLMisc.Color(45, 61, 188);

	public static Color C_BuffNegative = GLMisc.Color(220, 45, 49);

	public static readonly Color C_Relation_01 = GLMisc.Color(227, 242, 217);

	public static readonly Color C_Relation_02 = GLMisc.Color(173, 216, 141);

	public static readonly Color C_Relation_03 = GLMisc.Color(88, 142, 49);

	public static readonly Color C_Relation_04 = GLMisc.Color(0, 176, 80);

	public static readonly Color C_Relation_05 = GLMisc.Color(254, 231, 150);

	public static readonly Color C_Relation_06 = GLMisc.Color(254, 219, 97);

	public static readonly Color C_Relation_07 = GLMisc.Color(255, 255, 0);

	public static readonly Color C_Relation_08 = GLMisc.Color(230, 228, 0);

	public static readonly Color C_Relation_09 = GLMisc.Color(217, 225, 244);

	public static readonly Color C_Relation_10 = GLMisc.Color(181, 198, 234);

	public static readonly Color C_Relation_11 = GLMisc.Color(145, 170, 223);

	public static readonly Color C_Relation_12 = GLMisc.Color(250, 218, 222);

	public static readonly Color C_Relation_13 = GLMisc.Color(168, 234, 228);

	public static readonly Color C_Relation_14 = GLMisc.Color(124, 222, 215);

	public static readonly Color C_Relation_15 = GLMisc.Color(255, 192, 0);

	public static readonly Color C_Relation_16 = GLMisc.Color(238, 130, 47);

	private static Color[] C_RELATION = new Color[16]
	{
		C_Relation_01, C_Relation_02, C_Relation_03, C_Relation_04, C_Relation_05, C_Relation_06, C_Relation_07, C_Relation_08, C_Relation_09, C_Relation_10,
		C_Relation_11, C_Relation_12, C_Relation_13, C_Relation_14, C_Relation_15, C_Relation_16
	};

	public static Color[] C_RechargePanel = new Color[7]
	{
		GLMisc.Color(168, 182, 205),
		GLMisc.Color(89, 207, 22),
		GLMisc.Color(61, 129, 231),
		GLMisc.Color(145, 27, 255),
		GLMisc.Color(211, 67, 152),
		GLMisc.Color(255, 129, 2),
		GLMisc.Color(251, 91, 95)
	};

	public static Color GetRarity(int rarity)
	{
		int num = Mathf.Clamp(rarity - 1, 0, 5);
		return C_RARITYS[num];
	}

	public static string WColor(string str, string color)
	{
		return "[" + color + "]" + str + "[-]";
	}

	public static string WColor(int value, string color)
	{
		return "[" + color + "]" + value + "[-]";
	}

	public static string WRed(string str)
	{
		return "[ff0000]" + str + "[-]";
	}

	public static string WRed(int value)
	{
		return "[ff0000]" + value + "[-]";
	}

	public static Color GetElementColor(int type)
	{
		return type switch
		{
			1 => C_D76262, 
			2 => C_F6D85B, 
			3 => C_539EDD, 
			4 => C_71C499, 
			_ => Color.white, 
		};
	}

	public static Color GetElementColor2(int type)
	{
		return type switch
		{
			1 => C_F0A8A8, 
			2 => C_F0ECA8, 
			3 => C_99AED3, 
			4 => C_A9CAB6, 
			_ => Color.white, 
		};
	}

	public static Color GetItemRarityColor(int rarity)
	{
		return rarity switch
		{
			2 => C_Item_RARITY2, 
			3 => C_Item_RARITY3, 
			4 => C_Item_RARITY4, 
			5 => C_Item_RARITY5, 
			6 => C_Item_RARITY6, 
			_ => C_Item_RARITY1, 
		};
	}

	public static Color GetCardColor(int rarity)
	{
		return rarity switch
		{
			4 => C_Card_SR, 
			5 => C_Card_SSR, 
			6 => C_Card_UR, 
			_ => C_Card_R, 
		};
	}

	public static Color GetRougeRankColor(int rank)
	{
		return rank switch
		{
			2 => C_RARITY3, 
			3 => C_RARITY4, 
			4 => C_RARITY5, 
			_ => C_RARITY2, 
		};
	}

	public static Color GetRelation(int relation)
	{
		int num = Mathf.Clamp(relation - 1, 0, C_RELATION.Length - 1);
		return C_RELATION[num];
	}

	public static Color GetRechargePanel(int stage)
	{
		int num = Mathf.Clamp(stage - 1, 0, 6);
		return C_RechargePanel[num];
	}
}
