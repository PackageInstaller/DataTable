using System;
using System.Collections.Generic;
using UnityEngine;

public class DebugDarKovPhysic : DarKovMonoDebugBase<DebugDarKovPhysic>
{
	[Flags]
	public enum AHIOHGNAOEC
	{
		None = 0,
		Character = 1,
		Enemy = 2,
		InteractiveObject = 4,
		Cover = 8,
		Scene = 0x10,
		Bullet = 0x20,
		Shield = 0x40,
		Midair = 0x80,
		Weakness = 0x100,
		CoverTrigger = 0x200,
		CameraHoleTrigger = 0x400,
		AreaTrigger = 0x800,
		WeatherAreaTrigger = 0x1000,
		UnitTrigger = 0x2000
	}

	private class OJGHFNCEDBL
	{
		public GBKHGKCNLLH.DDMOFGMNPKJ KNENHEMPCIB;

		private List<Vector3> LHGJAAAEAKC = new List<Vector3>();

		private List<Mesh> OIFMGFLOAPN = new List<Mesh>();

		private List<bool> NCAOIODKILH = new List<bool>();

		private void ELBIEBKNEJL()
		{
			for (int i = 0; i < OIFMGFLOAPN.Count; i++)
			{
				if (!(OIFMGFLOAPN.get_Item(i) == null))
				{
					UnityEngine.Object.Destroy(OIFMGFLOAPN.get_Item(i));
				}
			}
			OIFMGFLOAPN.Clear();
			NCAOIODKILH.Clear();
			GBKHGKCNLLH.ICBOBKCDFBF[] hCGOICAFHMJ = KNENHEMPCIB.HCGOICAFHMJ;
			foreach (GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF in hCGOICAFHMJ)
			{
				Mesh CEMFPDKCEDH = null;
				bool item = false;
				if (iCBOBKCDFBF is GBKHGKCNLLH.EDABHKFNKOM eDABHKFNKOM)
				{
					CEMFPDKCEDH = new Mesh();
					CEMFPDKCEDH.vertices = eDABHKFNKOM.IKKDMMPBHEL;
					CEMFPDKCEDH.triangles = eDABHKFNKOM.MCBGDPLNCDF;
					item = true;
				}
				else if (iCBOBKCDFBF.NLCEOGLCJCH != JJHIGFGHGMP.Line)
				{
					LAPNMCKOFOK.LOHCPJMDIFG(iCBOBKCDFBF.NLCEOGLCJCH, iCBOBKCDFBF.LLNFIDOBHCG, iCBOBKCDFBF.OCIPEFDNGOB, ref CEMFPDKCEDH, 8);
				}
				OIFMGFLOAPN.Add(CEMFPDKCEDH);
				NCAOIODKILH.Add(item);
			}
		}

		public void NIJCKENBIHJ()
		{
			for (int i = 0; i < OIFMGFLOAPN.Count; i++)
			{
				if (OIFMGFLOAPN.get_Item(i) != null)
				{
					UnityEngine.Object.Destroy(OIFMGFLOAPN.get_Item(i));
				}
			}
			OIFMGFLOAPN.Clear();
			NCAOIODKILH.Clear();
			LHGJAAAEAKC.Clear();
		}

		private void EDCPAHMMPKP()
		{
			LHGJAAAEAKC.Clear();
			Matrix4x4 matrix4x = Matrix4x4.TRS(KNENHEMPCIB.BMPKMJAHGJB, KNENHEMPCIB.MBBACMGANGM, Vector3.one);
			GBKHGKCNLLH.ICBOBKCDFBF[] hCGOICAFHMJ = KNENHEMPCIB.HCGOICAFHMJ;
			foreach (GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF in hCGOICAFHMJ)
			{
				LHGJAAAEAKC.Add(matrix4x.MultiplyPoint(iCBOBKCDFBF.LLNFIDOBHCG));
			}
		}

		public void Update()
		{
			if (KNENHEMPCIB == null)
			{
				return;
			}
			if (KNENHEMPCIB.IILIILDOLFG || OIFMGFLOAPN.Count == 0 || KNENHEMPCIB.IILIILDOLFG)
			{
				ELBIEBKNEJL();
			}
			for (int i = 0; i < OIFMGFLOAPN.Count; i++)
			{
				if (!(OIFMGFLOAPN.get_Item(i) == null))
				{
					if (NCAOIODKILH.get_Item(i))
					{
						Gizmos.DrawWireMesh(OIFMGFLOAPN.get_Item(i), Vector3.zero, Quaternion.identity);
					}
					else
					{
						Gizmos.DrawWireMesh(OIFMGFLOAPN.get_Item(i), KNENHEMPCIB.BMPKMJAHGJB, KNENHEMPCIB.MBBACMGANGM);
					}
				}
			}
		}
	}

	public bool showCollider;

	public float range = 10f;

	public bool useLayerFilter = true;

	public AHIOHGNAOEC displayLayers = AHIOHGNAOEC.Character | AHIOHGNAOEC.Enemy;

	public Color color = Color.cyan;

	public Color[] layerColors;

	private GBKHGKCNLLH PJJNOGMNMOP;

	private Dictionary<uint, OJGHFNCEDBL> NJCPAAGCFIA = new Dictionary<uint, OJGHFNCEDBL>(32);

	private HashSet<uint> NAIMOFHHOKO = new HashSet<uint>();

	private HashSet<uint> HONIOGADFON = new HashSet<uint>();

	private HashSet<uint> EAIEIAEPDNF = new HashSet<uint>();

	private HashSet<uint> EPJPJPIGMEF = new HashSet<uint>();

	private static readonly uint[] JHADJMDIJFG = new uint[2] { 0u, 1u };

	private uint[] PIEGBNIPCPM = JHADJMDIJFG;

	private bool KDFHNKKHAPK = true;

	private AHIOHGNAOEC BGLCADPGHNO = (AHIOHGNAOEC)(-1);

	private bool EAGMCJDLIDL;

	public bool IAPMGIGFEGO
	{
		get
		{
			return GBKHGKCNLLH.LFKEKMANDFO;
		}
		set
		{
			GBKHGKCNLLH.LFKEKMANDFO = value;
		}
	}

	public bool LHILHHCKEMP
	{
		get
		{
			return GBKHGKCNLLH.GMOEMNDACPA;
		}
		set
		{
			GBKHGKCNLLH.GMOEMNDACPA = value;
		}
	}

	public string JMLODEGGNCM
	{
		get
		{
			GBKHGKCNLLH gBKHGKCNLLH = ((PJJNOGMNMOP != null) ? PJJNOGMNMOP : PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>());
			if (gBKHGKCNLLH == null)
			{
				return "系统未就绪";
			}
			if (gBKHGKCNLLH.FGINJKMDKFC(1u, out var CMCPIKHFFCJ, out var MMCKJFDKOIC, out var BMOIFIHMLGJ))
			{
				return $"成员 {CMCPIKHFFCJ} / 最大cell {MMCKJFDKOIC} / 巨物 {BMOIFIHMLGJ}";
			}
			return "Enemy grid 未建(活跃数<阈值 或 未启用)";
		}
	}

	public void OCBNGEBNJBN()
	{
		JAJAPAGMDGD();
		if (PJJNOGMNMOP == null)
		{
			PJJNOGMNMOP = PMOPOAMOAHO.GADLNOPEHOM<GBKHGKCNLLH>();
		}
		CJNONDFILJP();
	}

	public override string NFOHNMBCPAM()
	{
		return "物理信息";
	}

	private void JFHBIPPNHKH()
	{
		FNBJFBKLGBB();
		PJJNOGMNMOP.NDOJGFEPNDA(ref EPJPJPIGMEF, PIEGBNIPCPM);
		foreach (uint key in NJCPAAGCFIA.Keys)
		{
			if (!EPJPJPIGMEF.Contains(key))
			{
				EAIEIAEPDNF.Add(key);
			}
		}
		if (EAIEIAEPDNF.Count > 0)
		{
			foreach (uint item in EAIEIAEPDNF)
			{
				if (NJCPAAGCFIA.TryGetValue(item, out var value))
				{
					value.NIJCKENBIHJ();
				}
				NJCPAAGCFIA.Remove(item);
			}
			EAIEIAEPDNF.Clear();
		}
		foreach (uint item2 in EPJPJPIGMEF)
		{
			if (!NJCPAAGCFIA.ContainsKey(item2))
			{
				HONIOGADFON.Add(item2);
			}
		}
		if (HONIOGADFON.Count <= 0)
		{
			return;
		}
		foreach (uint item3 in HONIOGADFON)
		{
			GBKHGKCNLLH.DDMOFGMNPKJ dDMOFGMNPKJ = PJJNOGMNMOP.EOPBCAHENPI(item3);
			if (dDMOFGMNPKJ != null)
			{
				OJGHFNCEDBL oJGHFNCEDBL = new OJGHFNCEDBL();
				oJGHFNCEDBL.KNENHEMPCIB = dDMOFGMNPKJ;
				NJCPAAGCFIA.Add(item3, oJGHFNCEDBL);
			}
		}
		HONIOGADFON.Clear();
	}

	private void OnDrawGizmos()
	{
		if (!showCollider)
		{
			return;
		}
		ABBBOONJIMB();
		CJNONDFILJP();
		Color color = Gizmos.color;
		foreach (uint item in NAIMOFHHOKO)
		{
			if (NJCPAAGCFIA.TryGetValue(item, out var value))
			{
				Gizmos.color = KHAHHJBFACJ(value.KNENHEMPCIB.MPGDGALNHOB);
				value.Update();
			}
		}
		Gizmos.color = color;
	}

	private Color KHAHHJBFACJ(uint MOOIAKONNFG)
	{
		if (layerColors != null && MOOIAKONNFG < (uint)layerColors.Length)
		{
			return layerColors[MOOIAKONNFG];
		}
		return color;
	}

	private static Color AHEKHEDBEJH(int MOOIAKONNFG)
	{
		switch (MOOIAKONNFG)
		{
		case 0:
			return Color.white;
		case 1:
			return Color.red;
		case 2:
		case 3:
			return Color.yellow;
		case 4:
			return Color.green;
		default:
			return Color.cyan;
		}
	}

	private void CJNONDFILJP()
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null || nOIBENINIII.COAJIAIFHLN == null)
		{
			JAJAPAGMDGD();
			return;
		}
		if (PJJNOGMNMOP == null)
		{
			PJJNOGMNMOP = PMOPOAMOAHO.GADLNOPEHOM<GBKHGKCNLLH>();
		}
		if (PJJNOGMNMOP == null)
		{
			JAJAPAGMDGD();
			return;
		}
		JFHBIPPNHKH();
		NAIMOFHHOKO.Clear();
		Vector3 b = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		foreach (OJGHFNCEDBL value in NJCPAAGCFIA.Values)
		{
			if (Vector3.Distance(value.KNENHEMPCIB.BMPKMJAHGJB, b) <= range)
			{
				NAIMOFHHOKO.Add(value.KNENHEMPCIB.BJHIGAPDGBP);
			}
		}
	}

	private void OnValidate()
	{
		ABBBOONJIMB();
		if (showCollider != EAGMCJDLIDL)
		{
			EAGMCJDLIDL = showCollider;
			if (!showCollider)
			{
				JAJAPAGMDGD();
			}
			else
			{
				CJNONDFILJP();
			}
		}
	}

	private void FNBJFBKLGBB()
	{
		if (!useLayerFilter)
		{
			PIEGBNIPCPM = JHADJMDIJFG;
			KDFHNKKHAPK = false;
		}
		else
		{
			if (KDFHNKKHAPK && BGLCADPGHNO == displayLayers)
			{
				return;
			}
			KDFHNKKHAPK = true;
			BGLCADPGHNO = displayLayers;
			List<uint> list = new List<uint>(8);
			for (int i = 0; i < 14; i++)
			{
				if (((uint)displayLayers & (uint)(1 << i)) != 0)
				{
					list.Add((uint)i);
				}
			}
			if (list.Count == 0)
			{
				PIEGBNIPCPM = JHADJMDIJFG;
			}
			else
			{
				PIEGBNIPCPM = list.ToArray();
			}
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		return FBBHDKMEKOM.状态与动作;
	}

	private void JAJAPAGMDGD()
	{
		foreach (OJGHFNCEDBL value in NJCPAAGCFIA.Values)
		{
			value.NIJCKENBIHJ();
		}
		NJCPAAGCFIA.Clear();
		NAIMOFHHOKO.Clear();
		HONIOGADFON.Clear();
		EAIEIAEPDNF.Clear();
		EPJPJPIGMEF.Clear();
	}

	private void Reset()
	{
		ABBBOONJIMB();
	}

	private void ABBBOONJIMB()
	{
		int num = 14;
		if (layerColors == null || layerColors.Length != num)
		{
			int num2 = layerColors?.Length ?? 0;
			Color[] array = layerColors;
			layerColors = new Color[num];
			for (int i = 0; i < num; i++)
			{
				layerColors[i] = ((i < num2) ? array[i] : AHEKHEDBEJH(i));
			}
		}
	}
}
