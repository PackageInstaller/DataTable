using System.Collections.Generic;
using UnityEngine;

public class OMMJIBKJKGE
{
	public static int KFAFGCNMCFG = 4;

	public static int CMFFLGGDAAK = 4;

	public static int BFBDIJFDMFD = 3;

	public static int OBIJECNIPDF = 2;

	public static int DNILNEMIIDG = 1;

	public static int GMAAODLDPNI = 0;

	public static int HOCKNKJJNLK = 1;

	public static uint JFMLFHLKDEC = 2u;

	public static int JBICJPHBIIO = 5;

	public static int JIJJCBCDBLC = 5;

	public static int NJABNCGAMEC = 1;

	public static int BHHGCKKFGGB = 4;

	public const int BLOGKNIBDMM = 1;

	public const string GOCMPILJLAP = "Assets/_UI/UICommonFramework/PopupTextParentV3.prefab";

	public const string OMNJLEKIGND = "TextFloat";

	public const string NGBAFEKBGGJ = "MiniMonsterMove";

	public const string CEEADMJOKDE = "MiniMonsterReleaseSkill";

	public const string BMAMEOIFLBH = "MiniMonsterToDir";

	public const string AHFJPCECLHK = "BehaviorTreeEffect";

	public const string MKOKFACAHIH = "BehaviorTreeEffectStr";

	public const string LGAFBLAKLMJ = "EnemyRunEffect";

	public const string GHHENHGJGGO = "newUnlockDifficulty";

	public const string NMNIJBJMDEI = "newUnlockDifficulty_lobby";

	public const int LCPMFKPGDAP = 21004;

	public const string ICEFDDEINCF = "Img_Shoot_Mode_1";

	public const string KNFNDPPJECJ = "Img_Shoot_Mode_2";

	public const string COEGKOLKAJO = "Img_Shoot_Mode_3";

	public const int DEPCAHCFLBN = 1;

	public const int HFNFALKFDDD = 2;

	public const int PHMPPGGHCLI = 3;

	public static List<string> FGMJPNPPJMO = new List<string> { "Stsp_SK_Region_Snow" };

	public static Dictionary<HBOBNINIPGL, Vector2> GHOJOBCEANM = new Dictionary<HBOBNINIPGL, Vector2>
	{
		{
			HBOBNINIPGL.point1,
			new Vector2(-15f, 8.5f)
		},
		{
			HBOBNINIPGL.point2,
			new Vector2(-7.5f, 9.5f)
		},
		{
			HBOBNINIPGL.point3,
			new Vector2(0f, 10.5f)
		},
		{
			HBOBNINIPGL.point4,
			new Vector2(7.5f, 9.5f)
		},
		{
			HBOBNINIPGL.point5,
			new Vector2(15f, 8.5f)
		},
		{
			HBOBNINIPGL.point6,
			new Vector2(15.5f, 6f)
		},
		{
			HBOBNINIPGL.point7,
			new Vector2(16.5f, 0f)
		},
		{
			HBOBNINIPGL.point8,
			new Vector2(15.5f, -6f)
		},
		{
			HBOBNINIPGL.point9,
			new Vector2(15f, -8.5f)
		},
		{
			HBOBNINIPGL.point10,
			new Vector2(7.5f, -9f)
		},
		{
			HBOBNINIPGL.point11,
			new Vector2(0f, -10.5f)
		},
		{
			HBOBNINIPGL.point12,
			new Vector2(-7.5f, -9.5f)
		},
		{
			HBOBNINIPGL.point13,
			new Vector2(-15f, -8.5f)
		},
		{
			HBOBNINIPGL.point14,
			new Vector2(-15.5f, 6f)
		},
		{
			HBOBNINIPGL.point15,
			new Vector2(-16.5f, 0f)
		},
		{
			HBOBNINIPGL.point16,
			new Vector2(-15.5f, 0f)
		},
		{
			HBOBNINIPGL.point17,
			new Vector2(-8f, 6f)
		},
		{
			HBOBNINIPGL.point18,
			new Vector2(8f, -6f)
		}
	};

	public static float NLKMCAIAPEJ = 15f;

	public static float AJPDHGEJOHN = 57f;

	public static float DGOPIKAGICB = 0.5f;

	public static float NCICPHJKGAL = 1000f;

	public static float KHBOGGPDDEH = 1000f;

	public static int MAJOPFONAAI = 1100;

	public static string KOKDAPHLDLA = "wait";

	public static string FEEJPOONKEC = "move";

	public static string ICNEAHCIBDP = "die";

	public static float IJIOCGHCDAD = 10000f;

	public static float GMHLJJNOOFL = 1000f;

	public static float CHCJFEKGPOB = 999999f;

	public static float GGMHJHCPMCH = 0.7f;

	public static float ABLHBPMGCNO = 0.4f;

	public static int KLJEOLDOKFC = 3;

	public static int ILKIABCLDBJ = 3;

	public static int EFKHLKLOEPD = 1;

	public static int NDOHGEIJALN = 3;

	public static string ICMPJIKMONF = "0";

	public static bool CAIFEMFPKJG(string OEHBJHOIKDN)
	{
		return !FGMJPNPPJMO.Contains(OEHBJHOIKDN);
	}

	public static int IDCFILBFBKG(List<uint> AIJFCOCOIDE)
	{
		int num = 0;
		for (int i = 0; i < AIJFCOCOIDE.Count; i++)
		{
			num += (int)AIJFCOCOIDE.get_Item(i);
		}
		int num2 = Random.Range(1, num);
		uint num3 = 0u;
		for (int j = 0; j < AIJFCOCOIDE.Count; j++)
		{
			num3 += AIJFCOCOIDE.get_Item(j);
			if (num2 <= num3)
			{
				AIJFCOCOIDE.set_Item(j, 0u);
				return j;
			}
		}
		return 0;
	}

	public OMMJIBKJKGE()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
