using System.Collections.Generic;
using LogEngine;
using UnityEngine;

[DisallowMultipleComponent]
public class DebugDarKovSightOcclusion : DarKovMonoDebugBase<DebugDarKovSightOcclusion>
{
	private const float EEFOGMLMFKL = 30f;

	private const float ALPFGHCNAKP = 0.12f;

	private const float NAPNNIPAHNK = 0.95f;

	private const float ALPOOFGBMLJ = 0.05f;

	private const float GPDFBFAOCEC = 1.5f;

	private const float GCHBLENKMNC = 0.05f;

	private const float FOBEAMGNMMA = 20f;

	private const float ACDJGGDCALI = 2f;

	private const float DABLONFCFKN = 60f;

	private const string DOENADAGKKO = "[SightOcclusionDebug]";

	public bool drawQueryLines;

	public int queryLineCount = 64;

	public bool drawDynamicBoxes;

	public bool drawStaticCells;

	public float staticCellRadius = 30f;

	public Color blockedColor = Color.red;

	public Color clearColor = Color.green;

	public Color dynamicBoxColor = new Color(1f, 0.5f, 0f, 1f);

	public Color staticCellColor = new Color(0.2f, 0.5f, 1f, 0.25f);

	public bool drawPlayerLosCells;

	public float losCellRadius = 20f;

	public float losCellSize = 2f;

	public bool drawEnemyLosLines = true;

	public Color losVisibleColor = new Color(0f, 1f, 0f, 0.15f);

	public Color losBlockedColor = new Color(1f, 0f, 0f, 0.25f);

	private readonly List<GBKHGKCNLLH.JGEPAFHGHFG> JCFKBIMDIHN = new List<GBKHGKCNLLH.JGEPAFHGHFG>(64);

	private readonly List<Vector4> JDNCBMLCFHI = new List<Vector4>(32);

	private readonly List<long> IEOBCHNAHHA = new List<long>(128);

	private HashSet<NOIBENINIII> OJDNANADFGC = new HashSet<NOIBENINIII>();

	private bool NPAHHMPPJAP;

	private GBKHGKCNLLH.JGEPAFHGHFG IECBJDJOKLI;

	public string NLKHFCDHKJI
	{
		get
		{
			GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
			if (gBKHGKCNLLH == null)
			{
				return "系统未就绪";
			}
			gBKHGKCNLLH.OPHPBPILHIJ(out var IOBJHHJOPKL, out var ANNMMKOCELB, out var NCAJHIFLACM, out var EOPAFMELJNO, out var CGGNLFDOFCB);
			return $"动态 {IOBJHHJOPKL} / 静态 {ANNMMKOCELB} / 占格 {NCAJHIFLACM} / huge {EOPAFMELJNO} / 待落格 {CGGNLFDOFCB}";
		}
	}

	public bool NKFDKJFPNCH
	{
		get
		{
			return GBKHGKCNLLH.NONBIFFIEGH;
		}
		set
		{
			GBKHGKCNLLH.NONBIFFIEGH = value;
		}
	}

	public bool BHJMFEPCAIM
	{
		get
		{
			return GBKHGKCNLLH.MDGBPDHADPK;
		}
		set
		{
			GBKHGKCNLLH.MDGBPDHADPK = value;
		}
	}

	private void DEKGHHHEENG(GBKHGKCNLLH JEHJMALFIAP)
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return;
		}
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		if (!GBKHGKCNLLH.HFKHEDABCAC(nOIBENINIII, out var PLBJLNMMDCI))
		{
			return;
		}
		OJDNANADFGC.Clear();
		DMAIBPDOCDD.DDIEJIKCEEN?.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref OJDNANADFGC);
		bool nONBIFFIEGH = GBKHGKCNLLH.NONBIFFIEGH;
		GBKHGKCNLLH.NONBIFFIEGH = false;
		foreach (NOIBENINIII item in OJDNANADFGC)
		{
			if (item != null && (item.EFNIKCHMADF == null || !item.EFNIKCHMADF.LADOMFNPHAO) && !((item.COAJIAIFHLN.NNIKPDKALCI - vector).sqrMagnitude > 3600f) && GBKHGKCNLLH.HFKHEDABCAC(item, out var PLBJLNMMDCI2))
			{
				Gizmos.color = (JEHJMALFIAP.GJFOHMNBBGM(nOIBENINIII, item) ? blockedColor : clearColor);
				Gizmos.DrawLine(PLBJLNMMDCI, PLBJLNMMDCI2);
			}
		}
		GBKHGKCNLLH.NONBIFFIEGH = nONBIFFIEGH;
	}

	private void GHMOMAHAIJI(GBKHGKCNLLH JEHJMALFIAP)
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
			IEOBCHNAHHA.Clear();
			JEHJMALFIAP.LBDOIKCFFFD(vector.x, vector.z, staticCellRadius, IEOBCHNAHHA);
			float num = 4f;
			Vector3 size = new Vector3(num * 0.95f, 0.05f, num * 0.95f);
			Gizmos.color = staticCellColor;
			for (int i = 0; i < IEOBCHNAHHA.Count; i++)
			{
				long num2 = IEOBCHNAHHA.get_Item(i);
				int num3 = (int)(num2 >> 32);
				int num4 = (int)num2;
				Gizmos.DrawCube(new Vector3(((float)num3 + 0.5f) * num, vector.y, ((float)num4 + 0.5f) * num), size);
			}
		}
	}

	private void ECJBMNHLJFA(ref GBKHGKCNLLH.JGEPAFHGHFG HBPIDIGCCAA)
	{
		Gizmos.color = (HBPIDIGCCAA.BHIHKDCOJBJ ? blockedColor : clearColor);
		Gizmos.DrawLine(HBPIDIGCCAA.JIGEFNHJBBE, HBPIDIGCCAA.KHCFIGIJBHG);
		if (HBPIDIGCCAA.BGIOEJFALFG)
		{
			Gizmos.DrawSphere(HBPIDIGCCAA.NHMNKCHKFHM, 0.12f);
		}
	}

	private void PAPIBGHMCFO(GBKHGKCNLLH JEHJMALFIAP)
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return;
		}
		float num = Mathf.Max(0.5f, losCellSize);
		float num2 = Mathf.Max(num, losCellRadius);
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 fEJNILNCPEL = vector + Vector3.up * 1.5f;
		float num3 = num2 * num2;
		int num4 = Mathf.CeilToInt(num2 / num);
		Vector3 size = new Vector3(num * 0.95f, 0.05f, num * 0.95f);
		bool nONBIFFIEGH = GBKHGKCNLLH.NONBIFFIEGH;
		GBKHGKCNLLH.NONBIFFIEGH = false;
		for (int i = -num4; i <= num4; i++)
		{
			for (int j = -num4; j <= num4; j++)
			{
				float num5 = (float)i * num;
				float num6 = (float)j * num;
				float num7 = num5 * num5 + num6 * num6;
				if (!(num7 > num3) && !(num7 < num * num * 0.25f))
				{
					Vector3 vector2 = new Vector3(vector.x + num5, vector.y, vector.z + num6);
					Gizmos.color = (JEHJMALFIAP.ENPLDEJICDN(fEJNILNCPEL, vector2 + Vector3.up * 1.5f) ? losBlockedColor : losVisibleColor);
					Gizmos.DrawCube(vector2 + Vector3.up * 0.05f, size);
				}
			}
		}
		GBKHGKCNLLH.NONBIFFIEGH = nONBIFFIEGH;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Invalid branch target*/;
	}

	public override string NFOHNMBCPAM()
	{
		return "视线遮挡测试";
	}

	private void DOMIDJFOCFN(GBKHGKCNLLH JEHJMALFIAP)
	{
		JCFKBIMDIHN.Clear();
		JEHJMALFIAP.FEGKDACHNFE(JCFKBIMDIHN);
		for (int i = Mathf.Max(0, JCFKBIMDIHN.Count - queryLineCount); i < JCFKBIMDIHN.Count; i++)
		{
			GBKHGKCNLLH.JGEPAFHGHFG HBPIDIGCCAA = JCFKBIMDIHN.get_Item(i);
			ECJBMNHLJFA(ref HBPIDIGCCAA);
		}
	}

	private void OnDrawGizmos()
	{
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH != null)
		{
			Color color = Gizmos.color;
			if (drawQueryLines)
			{
				DOMIDJFOCFN(gBKHGKCNLLH);
			}
			if (drawDynamicBoxes)
			{
				CNIAHPLLEDI(gBKHGKCNLLH);
			}
			if (drawStaticCells)
			{
				GHMOMAHAIJI(gBKHGKCNLLH);
			}
			if (drawPlayerLosCells)
			{
				PAPIBGHMCFO(gBKHGKCNLLH);
			}
			if (drawEnemyLosLines)
			{
				DEKGHHHEENG(gBKHGKCNLLH);
			}
			if (NPAHHMPPJAP)
			{
				ECJBMNHLJFA(ref IECBJDJOKLI);
			}
			Gizmos.color = color;
		}
	}

	private void CPJFHJFCFLO()
	{
		NPAHHMPPJAP = false;
	}

	private void CNIAHPLLEDI(GBKHGKCNLLH JEHJMALFIAP)
	{
		JDNCBMLCFHI.Clear();
		JEHJMALFIAP.PAPCIHDEKDG(JDNCBMLCFHI);
		Gizmos.color = dynamicBoxColor;
		for (int i = 0; i < JDNCBMLCFHI.Count; i++)
		{
			Vector4 vector = JDNCBMLCFHI.get_Item(i);
			Gizmos.DrawWireCube(new Vector3(vector.x, vector.y, vector.z), Vector3.one * (vector.w * 2f));
		}
	}

	private void PNEECCLMBFM()
	{
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH == null)
		{
			LoggerHelper.Info("[SightOcclusionDebug] 系统未就绪");
			return;
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			LoggerHelper.Info("[SightOcclusionDebug] 主控不存在");
			return;
		}
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		OJDNANADFGC.Clear();
		DMAIBPDOCDD.DDIEJIKCEEN?.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref OJDNANADFGC);
		NOIBENINIII nOIBENINIII2 = null;
		float num = float.MaxValue;
		foreach (NOIBENINIII item in OJDNANADFGC)
		{
			if (item != null && (item.EFNIKCHMADF == null || !item.EFNIKCHMADF.LADOMFNPHAO))
			{
				float sqrMagnitude = (item.COAJIAIFHLN.NNIKPDKALCI - vector).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					nOIBENINIII2 = item;
				}
			}
		}
		if (nOIBENINIII2 == null)
		{
			LoggerHelper.Info("[SightOcclusionDebug] 场上没有存活敌人");
			return;
		}
		if (!GBKHGKCNLLH.HFKHEDABCAC(nOIBENINIII, out var PLBJLNMMDCI) || !GBKHGKCNLLH.HFKHEDABCAC(nOIBENINIII2, out var PLBJLNMMDCI2))
		{
			LoggerHelper.Info("[SightOcclusionDebug] 主控或目标胸腔挂点未就绪");
			return;
		}
		bool nONBIFFIEGH = GBKHGKCNLLH.NONBIFFIEGH;
		GBKHGKCNLLH.NONBIFFIEGH = true;
		bool bHIHKDCOJBJ = gBKHGKCNLLH.GJFOHMNBBGM(nOIBENINIII, nOIBENINIII2);
		GBKHGKCNLLH.NONBIFFIEGH = nONBIFFIEGH;
		IECBJDJOKLI = default;
		IECBJDJOKLI.JIGEFNHJBBE = PLBJLNMMDCI;
		IECBJDJOKLI.KHCFIGIJBHG = PLBJLNMMDCI2;
		IECBJDJOKLI.BHIHKDCOJBJ = bHIHKDCOJBJ;
		JCFKBIMDIHN.Clear();
		gBKHGKCNLLH.FEGKDACHNFE(JCFKBIMDIHN);
		if (JCFKBIMDIHN.Count > 0)
		{
			GBKHGKCNLLH.JGEPAFHGHFG iECBJDJOKLI = JCFKBIMDIHN.get_Item(JCFKBIMDIHN.Count - 1);
			if (iECBJDJOKLI.JIGEFNHJBBE == PLBJLNMMDCI && iECBJDJOKLI.KHCFIGIJBHG == PLBJLNMMDCI2)
			{
				IECBJDJOKLI = iECBJDJOKLI;
			}
		}
		NPAHHMPPJAP = true;
		LoggerHelper.Info(string.Concat("[SightOcclusionDebug] blocked:", bHIHKDCOJBJ.ToString(), " target:", nOIBENINIII2.DECAHODEMEC, " dist:", Mathf.Sqrt(num).ToString("F1"), " from:", PLBJLNMMDCI, " to:", PLBJLNMMDCI2));
	}
}
