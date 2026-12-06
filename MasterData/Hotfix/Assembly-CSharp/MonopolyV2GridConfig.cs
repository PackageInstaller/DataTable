using System;
using System.Collections.Generic;
using UnityEngine;

public class MonopolyV2GridConfig : HexGridConfigBase
{
	public enum HDNIIGECNGL
	{
		None = 0,
		PlayerPoint = 101,
		BossPoint = 102,
		EnemyPoint = 103,
		ShopPoint = 104,
		TransmitPointAOne = 105,
		TransmitPointATwo = 106,
		TransmitPointBOne = 107,
		TransmitPointBTwo = 108,
		RandomPoint = 109,
		TreasurePoint = 110,
		SingalHealPoint = 111,
		AllHealPoint = 112
	}

	[Flags]
	public enum MMADGEIAOHP
	{
		None = 0,
		One = 1,
		Two = 2,
		Three = 4,
		Four = 8,
		Five = 0x10,
		Six = 0x20
	}

	private Material CKJJAAGFMKD;

	private SpriteRenderer KLODEIHJAHP;

	private SpriteRenderer FMAMGGKBBBA;

	private float KIDBGFEPIMM = 4.2f;

	private float GHENALDCKFC = 2f;

	private int POLPLLKDGIP = 2;

	private string GDCNDJDPGOC = "Assets/_UI/UIRes/Atlas/ActivityTour";

	private const string ELAOLMJEFBC = "Assets/_UI/UIRes/Sprites/Gacha/Icon_Gacha_Arrow1.png";

	private List<SpriteRenderer> JBDCNNGMIIF = new List<SpriteRenderer>();

	private const uint GDPBALECPHK = 9101u;

	[HideInInspector]
	public GameObject gridObj;

	[HideInInspector]
	public GameObject buildingObj;

	private Vector3[] GDEJJHPFNBE = new Vector3[6]
	{
		new Vector3(0.5f, 0f, 0.887f),
		new Vector3(1f, 0f, 0f),
		new Vector3(0.5f, 0f, -0.887f),
		new Vector3(-0.5f, 0f, -0.887f),
		new Vector3(-1f, 0f, 0f),
		new Vector3(-0.5f, 0f, 0.887f)
	};

	private Vector3[] KIBHGGEGBBG = new Vector3[6]
	{
		new Vector3(0.52f, 0.33f, 0f),
		new Vector3(0.52f, -0.33f, 0f),
		new Vector3(0f, -0.65f, 0f),
		new Vector3(-0.52f, -0.33f, 0f),
		new Vector3(-0.52f, 0.33f, 0f),
		new Vector3(0f, 0.65f, 0f)
	};

	public List<string> functionOptionShowList = new List<string>();

	private string JMNBCFFBPID;

	public MMADGEIAOHP goDir;

	public string prefabOption;

	[HideInInspector]
	public uint gridPrefabId;

	public string materialOption;

	[HideInInspector]
	public uint gridMaterialId;

	public string buildingOption;

	[HideInInspector]
	public uint buildingId;

	public bool isHidden;

	private List<string> HBPHBLHMLDA;

	private List<string> OBLNINCJJPO;

	private List<string> LIBAFFPDOAJ;

	private List<string> CIHKDDCBPBO;

	private List<int> FOHNPHBAGAC;

	public override void HEJDOGFIPMM()
	{
		base.HEJDOGFIPMM();
		if (!isOn)
		{
			NIJCKENBIHJ();
		}
	}

	private void OnDestroy()
	{
		if (!(null == buildingObj))
		{
			UnityEngine.Object.Destroy(buildingObj);
			buildingObj = null;
		}
	}

	public void PAOKJGPBAOO(float MAFPOFELALC, float DJDHECIDACN)
	{
	}

	private void NAEOEJHMMDK()
	{
		AHNDBGCBGOF();
	}

	private void NIJCKENBIHJ()
	{
		goDir = MMADGEIAOHP.None;
		gridMaterialId = 0u;
		foreach (SpriteRenderer item in JBDCNNGMIIF)
		{
			item.gameObject.SetActive(value: false);
		}
	}

	private void GHJAADHNNJI()
	{
		OBEBOAEKHNB();
	}

	private static string HDHOOHOBAMB(string BELCNPIMCGB, uint IHCHOJFOAAJ)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (uint)/*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Unknown opcode: 0xEF*/;
		}
	}

	public void PNEOHKBFCPP()
	{
		if (isHidden)
		{
			transform.gameObject.GetComponentInChildren<MeshRenderer>().material = CKJJAAGFMKD;
			isOn = false;
			if (KLODEIHJAHP != null)
			{
				KLODEIHJAHP.sprite = null;
				FMAMGGKBBBA.sprite = null;
			}
			NIJCKENBIHJ();
		}
		else
		{
			transform.gameObject.GetComponentInChildren<MeshRenderer>().material = GBAOIEBEDEF;
		}
	}

	public void OOBMAFNFHCM()
	{
		JMJBNMNHPBD();
		DJJAGBJBKEO();
		HEJDOGFIPMM();
		OPNAEHKJCED();
		AHNDBGCBGOF();
	}

	public void OPNAEHKJCED()
	{
	}

	private int LHMMGCFLDEL(MMADGEIAOHP ACCPPFCJFKG, int IHCHOJFOAAJ, bool LIGNEHLDCCF)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0028: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		/*Error near IL_003c: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public List<int> MHBMCOKKECH(MMADGEIAOHP FKOHAFDLEOH, int ADGAEJOCILH, int FABHKIENPEK)
	{
		List<int> list = new List<int>();
		MMADGEIAOHP[] array = (MMADGEIAOHP[])Enum.GetValues(typeof(MMADGEIAOHP));
		foreach (MMADGEIAOHP mMADGEIAOHP in array)
		{
			if (mMADGEIAOHP != MMADGEIAOHP.None && FKOHAFDLEOH.HasFlag(mMADGEIAOHP))
			{
				int num = LHMMGCFLDEL(mMADGEIAOHP, ADGAEJOCILH, FABHKIENPEK % 2 == 0);
				if (num >= 0 && num <= 225)
				{
					list.Add(num);
				}
			}
		}
		return list;
	}

	private void COCAHMEEKEN()
	{
		DJJAGBJBKEO();
	}

	public void DJJAGBJBKEO(bool BJHGBONGMKJ = false)
	{
	}

	public override void MEOEEPEPLCJ(int NOLHMGEFDHO, int MDLJCPCEJCM, int JNMGEKPDOCF, Material GBAOIEBEDEF, Material GOKGMDKBIGJ)
	{
		base.MEOEEPEPLCJ(NOLHMGEFDHO, MDLJCPCEJCM, JNMGEKPDOCF, GBAOIEBEDEF, GOKGMDKBIGJ);
		SpriteRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SpriteRenderer>();
		KLODEIHJAHP = componentsInChildren[0];
		FMAMGGKBBBA = componentsInChildren[1];
	}

	public static Vector2Int PHKHLMKFBDB(int ADGAEJOCILH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (short)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public void LPGHBBNLIFA()
	{
	}

	public void AHNDBGCBGOF(bool BJHGBONGMKJ = false)
	{
	}

	public void CGDPCNPHHCI(bool BJHGBONGMKJ = false)
	{
	}

	public void JMJBNMNHPBD()
	{
	}

	public void OBEBOAEKHNB(bool BJHGBONGMKJ = false)
	{
	}

	private void IPKIKJLABGI()
	{
		CGDPCNPHHCI();
	}

	public static string OGJALBCNHPP(string BELCNPIMCGB, uint IHCHOJFOAAJ, uint OFEAMDIDEMG, string LJGELPJMBIE)
	{
		switch ((int)/*Error near IL_002b: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		case 3:
			/*Error: Invalid branch target*/;
		case 4:
			/*Error: Invalid branch target*/;
		case 5:
			/*Error: Invalid branch target*/;
		case 6:
			/*Error: Invalid branch target*/;
		case 7:
			/*Error: Invalid branch target*/;
		case 8:
			/*Error: Invalid branch target*/;
		}
	}
}
