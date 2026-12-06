using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DynamicWorld;
using LogEngine;
using UnityEngine;

internal sealed class EPGLAFBFMCN : IEnumerable<IKNOCIGCPDI>, IEnumerable
{
	private readonly Dictionary<uint, IKNOCIGCPDI> AJACKKOMKNH = new Dictionary<uint, IKNOCIGCPDI>(4096);

	private readonly Dictionary<uint, GNNICKPNGNH> HCFNLNDFEDP = new Dictionary<uint, GNNICKPNGNH>(4096);

	private readonly List<GNNICKPNGNH> GMNGCAHKNJK = new List<GNNICKPNGNH>(4096);

	private readonly List<GNNICKPNGNH> HPIOBIGPCHF = new List<GNNICKPNGNH>(32);

	private readonly List<KCLIFHPKBBN> EMFBJECKFNF = new List<KCLIFHPKBBN>(4);

	private readonly Dictionary<long, List<GNNICKPNGNH>> EBLNGOGNECM = new Dictionary<long, List<GNNICKPNGNH>>(2048);

	private uint AMKJBKKBJCD;

	private float EEKJDMBFNGK = 16f;

	private float HNMEDNOAEGM = 0.0625f;

	[CompilerGenerated]
	private int PDDODMEFKLJ__BackingField;

	[CompilerGenerated]
	private int AJPPEMHJLMO__BackingField;

	public IReadOnlyList<GNNICKPNGNH> CONMKNPOAPA => GMNGCAHKNJK;

	public IReadOnlyList<GNNICKPNGNH> IPFODHNFGJN => HPIOBIGPCHF;

	public IReadOnlyList<KCLIFHPKBBN> DHLHAGMDBOA => EMFBJECKFNF;

	public int BMHOEJLHMHP
	{
		[CompilerGenerated]
		get
		{
			return PDDODMEFKLJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDDODMEFKLJ__BackingField = value;
		}
	}

	public int PLOJGEPEHHL => GMNGCAHKNJK.Count;

	public int MNNAJCJBGPO
	{
		[CompilerGenerated]
		get
		{
			return AJPPEMHJLMO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AJPPEMHJLMO__BackingField = value;
		}
	}

	public float BGEJNLCOECM => EEKJDMBFNGK;

	public void NKHKBOIIAHE(GameObject IIHMKDNGOAA, float KLCPEBDGJAM)
	{
		if (!(IIHMKDNGOAA == null))
		{
			BMHOEJLHMHP++;
			ALJOLLPBFFI(KLCPEBDGJAM).IMCNKCGDNGI.Add(IIHMKDNGOAA);
		}
	}

	private KCLIFHPKBBN ALJOLLPBFFI(float KLCPEBDGJAM)
	{
		int index = EMFBJECKFNF.Count;
		for (int i = 0; i < EMFBJECKFNF.Count; i++)
		{
			float eIDIBPDDAPG = EMFBJECKFNF.get_Item(i).EIDIBPDDAPG;
			if (Mathf.Abs(eIDIBPDDAPG - KLCPEBDGJAM) < 0.01f)
			{
				return EMFBJECKFNF.get_Item(i);
			}
			if (eIDIBPDDAPG > KLCPEBDGJAM)
			{
				index = i;
				break;
			}
		}
		KCLIFHPKBBN kCLIFHPKBBN = new KCLIFHPKBBN(KLCPEBDGJAM);
		EMFBJECKFNF.Insert(index, kCLIFHPKBBN);
		return kCLIFHPKBBN;
	}

	public bool NNBDGEFNIIM(uint IHCHOJFOAAJ, out GNNICKPNGNH NMHIDLMLBHE)
	{
		return HCFNLNDFEDP.TryGetValue(IHCHOJFOAAJ, out NMHIDLMLBHE);
	}

	private static long BBBNMJBJKFD(int MDLJCPCEJCM, int DMDHHKAKIGL)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public IEnumerator<IKNOCIGCPDI> GetEnumerator()
	{
		return AJACKKOMKNH.Values.GetEnumerator();
	}

	private void CBKAMJEKHGK(GNNICKPNGNH NMHIDLMLBHE)
	{
		BMHOEJLHMHP++;
		ALJOLLPBFFI(NMHIDLMLBHE.GICNOJOIDDF).CONMKNPOAPA.Add(NMHIDLMLBHE);
	}

	private void BDEEIFMDDAK(GNNICKPNGNH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.KEPLAMEMACC)
		{
			HPIOBIGPCHF.Add(NMHIDLMLBHE);
			return;
		}
		Bounds bounds = NMHIDLMLBHE.JHCHFBNDCNJ.AJCECMHHPDG.bounds;
		Vector3 vector = bounds.min + NMHIDLMLBHE.JHCHFBNDCNJ.NGGJIPMKALB;
		Vector3 vector2 = bounds.max + NMHIDLMLBHE.JHCHFBNDCNJ.NGGJIPMKALB;
		int num = Mathf.FloorToInt(vector.x * HNMEDNOAEGM);
		int num2 = Mathf.FloorToInt(vector2.x * HNMEDNOAEGM);
		int num3 = Mathf.FloorToInt(vector.z * HNMEDNOAEGM);
		int num4 = Mathf.FloorToInt(vector2.z * HNMEDNOAEGM);
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				long key = BBBNMJBJKFD(i, j);
				if (!EBLNGOGNECM.TryGetValue(key, out var value))
				{
					value = new List<GNNICKPNGNH>(8);
					EBLNGOGNECM.Add(key, value);
				}
				value.Add(NMHIDLMLBHE);
			}
		}
	}

	public void FLABFGLMPEL(Vector3 OGLFKDNGCMG, float KKLLNAOJDIL, int GGKDHFPODOC, List<GNNICKPNGNH> PIDKCNDGKEF)
	{
		for (int i = 0; i < HPIOBIGPCHF.Count; i++)
		{
			GNNICKPNGNH gNNICKPNGNH = HPIOBIGPCHF.get_Item(i);
			if (gNNICKPNGNH.GPJBHCADNLE != GGKDHFPODOC)
			{
				gNNICKPNGNH.GPJBHCADNLE = GGKDHFPODOC;
				PIDKCNDGKEF.Add(gNNICKPNGNH);
			}
		}
		float num = OGLFKDNGCMG.x - KKLLNAOJDIL;
		float num2 = OGLFKDNGCMG.x + KKLLNAOJDIL;
		float num3 = OGLFKDNGCMG.z - KKLLNAOJDIL;
		float num4 = OGLFKDNGCMG.z + KKLLNAOJDIL;
		int num5 = Mathf.FloorToInt(num * HNMEDNOAEGM);
		int num6 = Mathf.FloorToInt(num2 * HNMEDNOAEGM);
		int num7 = Mathf.FloorToInt(num3 * HNMEDNOAEGM);
		int num8 = Mathf.FloorToInt(num4 * HNMEDNOAEGM);
		for (int j = num5; j <= num6; j++)
		{
			for (int k = num7; k <= num8; k++)
			{
				long key = BBBNMJBJKFD(j, k);
				if (!EBLNGOGNECM.TryGetValue(key, out var value))
				{
					continue;
				}
				for (int l = 0; l < value.Count; l++)
				{
					GNNICKPNGNH gNNICKPNGNH2 = value.get_Item(l);
					if (gNNICKPNGNH2.GPJBHCADNLE != GGKDHFPODOC)
					{
						gNNICKPNGNH2.GPJBHCADNLE = GGKDHFPODOC;
						PIDKCNDGKEF.Add(gNNICKPNGNH2);
					}
				}
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void GGMBBFPLMHH()
	{
		AJACKKOMKNH.Clear();
		HCFNLNDFEDP.Clear();
		GMNGCAHKNJK.Clear();
		HPIOBIGPCHF.Clear();
		EMFBJECKFNF.Clear();
		EBLNGOGNECM.Clear();
		AMKJBKKBJCD = 0u;
		MNNAJCJBGPO = 0;
		BMHOEJLHMHP = 0;
	}

	public bool EDDLDJKCKNA(uint IHCHOJFOAAJ, out IKNOCIGCPDI OEOKDLCHBEC)
	{
		return AJACKKOMKNH.TryGetValue(IHCHOJFOAAJ, out OEOKDLCHBEC);
	}

	public void JIJKCHNKIGF(DarkTarkovWorldSubSceneParams GHOJPMBOCMK, DynamicWorldSubSceneData FJFKMLFMALG, int NDMBLPNMNBL, PCHOFADHCDA OHOBGIGFMNL)
	{
		if (FJFKMLFMALG?.sceneObjects == null)
		{
			LoggerHelper.Error("[DarKovStreamingWorld] SubSceneData is null or empty. path:" + GHOJPMBOCMK?.path);
			return;
		}
		if (!Mathf.Approximately(EEKJDMBFNGK, OHOBGIGFMNL.OFHPKNLKEOE))
		{
			EEKJDMBFNGK = Mathf.Max(1f, OHOBGIGFMNL.OFHPKNLKEOE);
			HNMEDNOAEGM = 1f / EEKJDMBFNGK;
		}
		DynamicWorldSceneObject[] sceneObjects = FJFKMLFMALG.sceneObjects;
		foreach (DynamicWorldSceneObject dynamicWorldSceneObject in sceneObjects)
		{
			if (dynamicWorldSceneObject == null || dynamicWorldSceneObject.resourceType == EIAOKMNMOJK.ArtNode)
			{
				continue;
			}
			uint num = AMKJBKKBJCD++;
			IKNOCIGCPDI iKNOCIGCPDI = new IKNOCIGCPDI
			{
				IHCHOJFOAAJ = num,
				AJCECMHHPDG = dynamicWorldSceneObject,
				FMFEGLDFNON = dynamicWorldSceneObject.resourceType,
				NGGJIPMKALB = Vector3.zero,
				OJKFOHJMEOJ = Vector2Int.zero,
				PKCDOAMKGCI = dynamicWorldSceneObject.hierarchyPath,
				NDMBLPNMNBL = NDMBLPNMNBL
			};
			GNNICKPNGNH gNNICKPNGNH = new GNNICKPNGNH(iKNOCIGCPDI, OHOBGIGFMNL);
			if (gNNICKPNGNH.ILNHCKCICPP)
			{
				AJACKKOMKNH.Add(num, iKNOCIGCPDI);
				HCFNLNDFEDP.Add(num, gNNICKPNGNH);
				CBKAMJEKHGK(gNNICKPNGNH);
				continue;
			}
			if (KCLIFHPKBBN.LLIFDPMHONC(dynamicWorldSceneObject.name))
			{
				LoggerHelper.Error("[DarKovStreamingWorld] FarView name has no valid H segment, treat as normal resource. name:" + dynamicWorldSceneObject.name + " path:" + dynamicWorldSceneObject.hierarchyPath);
			}
			if (gNNICKPNGNH.NBIJBKOMFGL)
			{
				MNNAJCJBGPO++;
			}
			AJACKKOMKNH.Add(num, iKNOCIGCPDI);
			HCFNLNDFEDP.Add(num, gNNICKPNGNH);
			GMNGCAHKNJK.Add(gNNICKPNGNH);
			BDEEIFMDDAK(gNNICKPNGNH);
		}
	}
}
