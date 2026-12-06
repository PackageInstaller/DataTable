using System.Collections.Generic;
using System.Xml;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public class LLDKCAAJPLP : Singleton<LLDKCAAJPLP>
{
	private static LevelTriggerBase[] BGAHBCHOCJD = null;

	private static LevelTriggerEventBase[] LHHJMBJIDEL = null;

	public static uint OPALACLJDIA = 0u;

	public static int HNAPKAMIJCH = 1;

	public static int NOBENDIIKFJ = 1;

	public static int IDCIJIGJIFH = 1;

	public static int MHDNBNHMDIB = 1;

	public static Dictionary<int, List<int>> NHNBFBLHDDD = new Dictionary<int, List<int>>();

	private static LevelTriggerBase[] IIPGJDLMJCO
	{
		get
		{
			BGAHBCHOCJD = GameObject.Find("TriggerRoot").GetComponentsInChildren<LevelTriggerBase>();
			return BGAHBCHOCJD;
		}
	}

	private static LevelTriggerEventBase[] FDBOMKNKBBL
	{
		get
		{
			List<LevelTriggerEventBase> list = new List<LevelTriggerEventBase>();
			LevelTriggerBase[] array = IIPGJDLMJCO;
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject = array[i].gameObject;
				list.AddRange(gameObject.GetComponentsInChildren<LevelTriggerEventBase>());
			}
			return list.ToArray();
		}
	}

	public static GameObject MLCEPHLBOHE(int IHCHOJFOAAJ, uint FMPBEFBCJGE, int DONIJOKCEHD, bool FMDHHEJLPML, bool FBAIHBFDFPI, int LMOJOLOLOCJ, bool KGLEDBMNDKK, int IGLMCBLHGAB, int BBNJNCPKOOC)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static EnemyElement DDBGPFOCEPC(int MHNEDBJJAJC)
	{
		EnemyElement[] componentsInChildren = GameObject.Find("EnemyRoot").transform.GetComponentsInChildren<EnemyElement>();
		foreach (EnemyElement enemyElement in componentsInChildren)
		{
			if (enemyElement != null && enemyElement.ID == MHNEDBJJAJC)
			{
				return enemyElement;
			}
		}
		return null;
	}

	public static string MGPPPEJGOOK(List<int> NBCFIFBPFAE, string DCLLIBPBALE = ",")
	{
		if (NBCFIFBPFAE.Count == 0)
		{
			return "";
		}
		string text = ((int)(OPALACLJDIA * 1000) + NBCFIFBPFAE.get_Item(0)).ToString();
		for (int i = 1; i < NBCFIFBPFAE.Count; i++)
		{
			text = text + DCLLIBPBALE + ((int)(OPALACLJDIA * 1000) + NBCFIFBPFAE.get_Item(i));
		}
		return text;
	}

	public static GameObject GMJODPBBEPF(int EGMMPPMFOHG)
	{
		int num = EGMMPPMFOHG % (int)(OPALACLJDIA * 1000);
		if (num > FDBOMKNKBBL.Length)
		{
			return null;
		}
		return FDBOMKNKBBL[num - 1].gameObject;
	}

	public static GameObject MLCEPHLBOHE(long IHCHOJFOAAJ, uint ADGAEJOCILH, int DONIJOKCEHD)
	{
		Transform transform = GameObject.Find("EnemyRoot").transform;
		EnemyElement[] componentsInChildren = transform.GetComponentsInChildren<EnemyElement>();
		DONIJOKCEHD %= (int)(OPALACLJDIA * 1000);
		foreach (EnemyElement enemyElement in componentsInChildren)
		{
			for (int j = 0; j < enemyElement.GroupIDs.Count; j++)
			{
				if (enemyElement.ID == IHCHOJFOAAJ && enemyElement.GroupIDs.get_Item(j) == DONIJOKCEHD && enemyElement.gridId == ADGAEJOCILH)
				{
					return enemyElement.gameObject;
				}
			}
		}
		EnemyGroup[] componentsInChildren2 = transform.GetComponentsInChildren<EnemyGroup>();
		foreach (EnemyGroup enemyGroup in componentsInChildren2)
		{
			if (enemyGroup.GroupID == DONIJOKCEHD && IHCHOJFOAAJ == -1 && ADGAEJOCILH == 0)
			{
				return enemyGroup.gameObject;
			}
		}
		return null;
	}

	public static bool KGLOMFIIOEI(Vector2 PLBJLNMMDCI, Vector2[] BLGEHPHBKPD)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/)
		{
			if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000a: Not a type handle*/;
		}
		/*Error near IL_0029: Read out of bounds.*/;
	}

	public static int MKCPEADJKDP(GameObject JPCDDIGHFAD)
	{
		int num = (int)(OPALACLJDIA * 1000 + 1);
		LevelTriggerBase[] array = IIPGJDLMJCO;
		foreach (LevelTriggerBase levelTriggerBase in array)
		{
			if (JPCDDIGHFAD == levelTriggerBase.gameObject)
			{
				return num;
			}
			num++;
		}
		return num;
	}

	public static LevelTriggerBase OPGJAEOEMJE(string LOFOELMBDBM, BKMHGHJGIKD DMLAAAJAFLL, Transform NMMILDIJDLE)
	{
		string lJOKKHADJFE = "Assets/Editor/EditorPrefab/" + LOFOELMBDBM;
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE);
		gameObject.transform.position = Vector3.zero;
		LevelTriggerBase component = gameObject.GetComponent<LevelTriggerBase>();
		component.FAGHHFMMNLH(DMLAAAJAFLL);
		return component;
	}

	public static List<AMOAOLHFPOP> JKMGHABEIIJ(Vector2[] HCIOKMJFDAF)
	{
		List<AMOAOLHFPOP> list = new List<AMOAOLHFPOP>();
		int num = int.MinValue;
		int num2 = int.MaxValue;
		int num3 = int.MaxValue;
		int num4 = int.MinValue;
		for (int i = 0; i < HCIOKMJFDAF.Length; i++)
		{
			if (HCIOKMJFDAF[i].x < (float)num3)
			{
				num3 = Mathf.FloorToInt(HCIOKMJFDAF[i].x);
			}
			if (HCIOKMJFDAF[i].x > (float)num4)
			{
				num4 = Mathf.FloorToInt(HCIOKMJFDAF[i].x);
			}
			if (HCIOKMJFDAF[i].y > (float)num)
			{
				num = Mathf.FloorToInt(HCIOKMJFDAF[i].y);
			}
			if (HCIOKMJFDAF[i].y < (float)num2)
			{
				num2 = Mathf.FloorToInt(HCIOKMJFDAF[i].y);
			}
		}
		for (int j = num3; j <= num4; j++)
		{
			for (int k = num2; k <= num; k++)
			{
				if (KGLOMFIIOEI(new Vector2(j, k), HCIOKMJFDAF))
				{
					AMOAOLHFPOP aMOAOLHFPOP = new AMOAOLHFPOP(0);
					aMOAOLHFPOP.HIBJHKBGELE = new Vector3(j, 0f, k);
					list.Add(aMOAOLHFPOP);
				}
			}
		}
		return list;
	}

	public static string HEDNMDPMBHJ(string IENLOJPCCHE, char JHBNOBDANPD = ',', string OIFAOBMANAO = ",")
	{
		string[] array = IENLOJPCCHE.Split(JHBNOBDANPD);
		int[] array2 = new int[array.Length];
		if (array.Length == 0)
		{
			return "";
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array2[i] == OPALACLJDIA)
			{
				array2[i] = 0;
			}
			else
			{
				array2[i] = (int)(OPALACLJDIA * 1000) + BGAHCCKEKPJ.BKPHHALIIGF(array[i]);
			}
		}
		string text = array2[0].ToString();
		for (int j = 1; j < array2.Length; j++)
		{
			text = text + OIFAOBMANAO + array2[j];
		}
		return text;
	}

	public static void DFEPBDMJBLM(GameObject AKGIEFNOBAO)
	{
		Vector3 origin = AKGIEFNOBAO.transform.position + new Vector3(0f, 100f, 0f);
		Ray ray = new Ray(origin, Vector3.down);
		int layerMask = 512;
		float y = 0f;
		if (Physics.Raycast(ray, out var hitInfo, 200f, layerMask))
		{
			y = hitInfo.point.y;
		}
		Vector3 position = AKGIEFNOBAO.transform.position;
		AKGIEFNOBAO.transform.position = new Vector3(position.x, y, position.z);
	}

	public static int NLBGLJCOHMO(GameObject ENHBGFAPOJE)
	{
		int num = (int)(OPALACLJDIA * 1000 + 1);
		LevelTriggerEventBase[] array = FDBOMKNKBBL;
		foreach (LevelTriggerEventBase levelTriggerEventBase in array)
		{
			if (ENHBGFAPOJE == levelTriggerEventBase.gameObject)
			{
				return num;
			}
			num++;
		}
		return num;
	}

	public static string LACJACOKKGJ(string IENLOJPCCHE, char JHBNOBDANPD = ',', string OIFAOBMANAO = ",")
	{
		string[] array = IENLOJPCCHE.Split(JHBNOBDANPD);
		int[] array2 = new int[array.Length];
		if (array.Length == 0)
		{
			return "";
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (BGAHCCKEKPJ.BKPHHALIIGF(array[i]) >= OPALACLJDIA)
			{
				array2[i] = BGAHCCKEKPJ.BKPHHALIIGF(array[i]) - (int)(OPALACLJDIA * 1000);
			}
			else
			{
				array2[i] = 0;
			}
		}
		string text = array2[0].ToString();
		for (int j = 1; j < array2.Length; j++)
		{
			text = text + OIFAOBMANAO + array2[j];
		}
		return text;
	}

	public static List<uint> GPDHHEIFGED(Vector2[] HCIOKMJFDAF)
	{
		List<uint> list = new List<uint>();
		int num = int.MinValue;
		int num2 = int.MaxValue;
		int num3 = int.MaxValue;
		int num4 = int.MinValue;
		for (int i = 0; i < HCIOKMJFDAF.Length; i++)
		{
			if (HCIOKMJFDAF[i].x < (float)num3)
			{
				num3 = Mathf.FloorToInt(HCIOKMJFDAF[i].x);
			}
			if (HCIOKMJFDAF[i].x > (float)num4)
			{
				num4 = Mathf.FloorToInt(HCIOKMJFDAF[i].x);
			}
			if (HCIOKMJFDAF[i].y > (float)num)
			{
				num = Mathf.FloorToInt(HCIOKMJFDAF[i].y);
			}
			if (HCIOKMJFDAF[i].y < (float)num2)
			{
				num2 = Mathf.FloorToInt(HCIOKMJFDAF[i].y);
			}
		}
		for (int j = num3; j <= num4; j++)
		{
			for (int k = num2; k <= num; k++)
			{
				if (KGLOMFIIOEI(new Vector2(j, k), HCIOKMJFDAF))
				{
					uint item = OEOECJDKKGM.OOMJHFMKNCA((ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(j)).AEGDKGKFIEC()), (ushort)Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(k)).AEGDKGKFIEC()));
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	public static int DELGCJLMGAM()
	{
		int num = (int)(OPALACLJDIA * 1000);
		foreach (KeyValuePair<int, List<int>> item in NHNBFBLHDDD)
		{
			if (num < item.Value.get_Item(item.Value.Count - 1))
			{
				num = item.Value.get_Item(item.Value.Count - 1);
			}
		}
		return num + 1;
	}

	public static string HADAHIHGHJG<T>(List<T> NBCFIFBPFAE, string DCLLIBPBALE = ",")
	{
		if (NBCFIFBPFAE.Count == 0)
		{
			return "";
		}
		string text = NBCFIFBPFAE.get_Item(0).ToString();
		for (int i = 1; i < NBCFIFBPFAE.Count; i++)
		{
			text = text + DCLLIBPBALE + NBCFIFBPFAE.get_Item(i).ToString();
		}
		return text;
	}

	public static GameObject LBIGEKCFEOM(int NBLKKEKGAGC)
	{
		int num = NBLKKEKGAGC % (int)(OPALACLJDIA * 1000);
		if (num > IIPGJDLMJCO.Length)
		{
			return null;
		}
		return IIPGJDLMJCO[num - 1].gameObject;
	}

	public static EnemyElement BDCONLHDDMK(GameObject JLAKPPFEFEO)
	{
		return JLAKPPFEFEO.GetComponent<EnemyElement>();
	}

	public static LevelTriggerEventBase DDJCHDNKMMH(string LOFOELMBDBM, XmlElement DMLAAAJAFLL, Transform NMMILDIJDLE, BKMHGHJGIKD OEOMIOFHMKD)
	{
		string lJOKKHADJFE = "Assets/Editor/EditorPrefab/" + LOFOELMBDBM;
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE);
		gameObject.transform.position = Vector3.zero;
		gameObject.GetComponent<LevelTriggerEventBase>().FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
		return gameObject.GetComponent<LevelTriggerEventBase>();
	}
}
