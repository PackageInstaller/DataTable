using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class MultiBranchLineCtrl : MonoBehaviour
{
	private class FDIHKCLKLAG : IComparable
	{
		public int MDLJCPCEJCM;

		public int JNMGEKPDOCF;

		public int NPABNPADJNN;

		public int HFPEDCJGCNG;

		public FDIHKCLKLAG NMMILDIJDLE;

		public int GPCJDGKFBHH => HFPEDCJGCNG + NPABNPADJNN;

		public int CompareTo(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is FDIHKCLKLAG { GPCJDGKFBHH: var num })
			{
				return num.CompareTo(GPCJDGKFBHH);
			}
			return 1;
		}

		public FDIHKCLKLAG()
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

	private class ADAPECHLOFD : IComparable
	{
		public Vector2Int HIBJHKBGELE;

		public int JMLDIMPIMDI;

		public int CompareTo(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is ADAPECHLOFD aDAPECHLOFD)
			{
				return JMLDIMPIMDI.CompareTo(aDAPECHLOFD.JMLDIMPIMDI);
			}
			return 1;
		}

		public ADAPECHLOFD()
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

	[CompilerGenerated]
	private sealed class KPBAAJGEEPD
	{
		public List<Vector3> line;

		public MultiBranchLineCtrl _003C_003E4__this;

		public Func<Vector3, float> _003C_003E9__0;

		internal float LIBAILGNGOK(Vector3 pos)
		{
			return _003C_003E4__this.LGCJMEHGKBH(line, pos);
		}

		public KPBAAJGEEPD()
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

	private List<LineRenderer> NFBHOMOMHKJ = new List<LineRenderer>();

	public Action LoadingEndAction;

	private MeshFilter HHCGAPMDAFA;

	private MeshRenderer AAAGJLJGJGA;

	private int IKHJMOPDIEE = -1;

	public Vector3 Offset = new Vector3(0f, 0.1f, 0f);

	public float CornorOffset = 0.22f;

	public float QuadsSize = 0.14f;

	public int ExpendSize;

	public int RowCount = 10;

	public int ColCount = 10;

	public int MinGridX;

	public int MinGridY;

	public int MaxGridX;

	public int MaxGridY;

	public List<Vector2Int> ValidBlocks = new List<Vector2Int>();

	public List<Vector2Int> Targets = new List<Vector2Int>();

	public Dictionary<Vector2Int, Vector2Int> TargetOffset = new Dictionary<Vector2Int, Vector2Int>();

	public Vector2Int Start;

	public uint id;

	[NonSerialized]
	public List<Vector2Int[]> Paths;

	private Dictionary<uint, List<KeyValuePair<uint, uint>>> DJOCOKMPBAF;

	private static readonly int KFMMPOOAKFJ = Shader.PropertyToID("_ShineInterval");

	private static readonly int KHAPHDPEBEM = Shader.PropertyToID("_ShineStart");

	private static readonly int PGCLBKKHAGN = Shader.PropertyToID("_ShineEnd");

	private static readonly int NODCEKHKANA = Shader.PropertyToID("_ShineRangeScale");

	private Vector2Int[] ACCPPFCJFKG = new Vector2Int[5]
	{
		new Vector2Int(0, 0),
		new Vector2Int(-1, 0),
		new Vector2Int(1, 0),
		new Vector2Int(0, 1),
		new Vector2Int(0, -1)
	};

	private Color FGJKKFOFJIL(Color EPCMFJADIGC, float BHCGKACPHII)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ <= 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error near IL_0007: Not a type handle*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ < /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ == /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001e: Unknown opcode: 0xCB*/;
	}

	private void MCMLIAMMMGK(string DAHFGBJIGNM, UnityEngine.Object ODKPJDPIGOE, object LCHDHKPOFMB)
	{
		GameObject gameObject = (GameObject)ODKPJDPIGOE;
		gameObject.transform.SetParent(transform);
		LineRenderer component = gameObject.GetComponent<LineRenderer>();
		NFBHOMOMHKJ.Add(component);
		if (NFBHOMOMHKJ.Count >= Paths.Count)
		{
			JHOGENENLCN();
			if (LoadingEndAction != null)
			{
				LoadingEndAction();
			}
		}
	}

	private bool PHGGOIDKANJ(bool[][] OINNOEKACDI, Vector2Int KPDOGKNEGHB, ref Vector2Int KPBAIBLKGBC, Vector2Int FGNNDGLLNJG)
	{
		if (KPBAIBLKGBC.x == KPDOGKNEGHB.x)
		{
			KPBAIBLKGBC.x = FGNNDGLLNJG.x;
			KPBAIBLKGBC.y = KPDOGKNEGHB.y;
		}
		else
		{
			KPBAIBLKGBC.x = KPDOGKNEGHB.x;
			KPBAIBLKGBC.y = FGNNDGLLNJG.y;
		}
		if (CKJKJDNMOGA(OINNOEKACDI, KPDOGKNEGHB, KPBAIBLKGBC))
		{
			return false;
		}
		return !CKJKJDNMOGA(OINNOEKACDI, KPBAIBLKGBC, FGNNDGLLNJG);
	}

	public static MultiBranchLineCtrl LEDHECPALDK(List<List<Vector2Int>> DPNDBEBCAGB, NCNLJOAEJGK IMJEPJKHLDA, List<NCNLJOAEJGK> FCCLKAPJDNH, Dictionary<uint, List<KeyValuePair<uint, uint>>> DJOCOKMPBAF, Transform NMMILDIJDLE = null)
	{
		GameObject gameObject = new GameObject("MultiBranchLineObj");
		if (NMMILDIJDLE != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE);
		}
		MultiBranchLineCtrl multiBranchLineCtrl = gameObject.AddComponent<MultiBranchLineCtrl>();
		multiBranchLineCtrl.LJMGEDAOIHE(DPNDBEBCAGB, IMJEPJKHLDA, FCCLKAPJDNH, DJOCOKMPBAF);
		return multiBranchLineCtrl;
	}

	private FDIHKCLKLAG IIAEABDFAOC(List<Vector2Int[]> DPNDBEBCAGB, int CCFNJIAIHMB, Vector2Int IEELGIJIDAL)
	{
		List<ADAPECHLOFD> list = new List<ADAPECHLOFD>(CCFNJIAIHMB);
		for (int i = 0; i < DPNDBEBCAGB.Count; i++)
		{
			Vector2Int[] array = DPNDBEBCAGB.get_Item(i);
			for (int j = 0; j < array.Length - 1; j++)
			{
				Vector2Int hIBJHKBGELE = array[j];
				int jMLDIMPIMDI = Math.Abs(hIBJHKBGELE.x - IEELGIJIDAL.x) + Math.Abs(hIBJHKBGELE.y - IEELGIJIDAL.y);
				ADAPECHLOFD oIAPNLFMIFI = new ADAPECHLOFD
				{
					HIBJHKBGELE = hIBJHKBGELE,
					JMLDIMPIMDI = jMLDIMPIMDI
				};
				AJOOKCLJMAP.DJCNNKIHBNK(list, oIAPNLFMIFI);
			}
		}
		FDIHKCLKLAG result = null;
		int num = int.MaxValue;
		for (int k = 0; k < list.Count; k++)
		{
			ADAPECHLOFD aDAPECHLOFD = list.get_Item(k);
			if (aDAPECHLOFD.JMLDIMPIMDI < num)
			{
				FDIHKCLKLAG fDIHKCLKLAG = AMBMGOFJCBB(aDAPECHLOFD.HIBJHKBGELE, IEELGIJIDAL);
				int hFPEDCJGCNG = fDIHKCLKLAG.HFPEDCJGCNG;
				if (hFPEDCJGCNG < num)
				{
					num = hFPEDCJGCNG;
					result = fDIHKCLKLAG;
				}
			}
		}
		return result;
	}

	private void JMEIPAJBHMI(Transform NMMILDIJDLE, List<Vector3> GAHIHLAKMDJ)
	{
		if (HHCGAPMDAFA == null)
		{
			GameObject gameObject = new GameObject("Quads");
			gameObject.transform.SetParent(NMMILDIJDLE);
			(AAAGJLJGJGA = gameObject.AddComponent<MeshRenderer>()).material = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eShineLineQuad);
			HHCGAPMDAFA = gameObject.AddComponent<MeshFilter>();
		}
		Mesh mesh = new Mesh();
		Vector3[] array = new Vector3[4 * GAHIHLAKMDJ.Count];
		int[] array2 = new int[6 * GAHIHLAKMDJ.Count];
		float num = QuadsSize * 0.5f;
		Vector3[] array3 = new Vector3[4]
		{
			new Vector3(0f - num, 0.001f, 0f - num),
			new Vector3(num, 0.001f, 0f - num),
			new Vector3(0f - num, 0.001f, num),
			new Vector3(num, 0.001f, num)
		};
		for (int i = 0; i < GAHIHLAKMDJ.Count; i++)
		{
			Vector3 vector = GAHIHLAKMDJ.get_Item(i) + Offset;
			int num2 = i * 4;
			for (int j = 0; j < 4; j++)
			{
				array[num2 + j] = vector + array3[j];
			}
			int num3 = i * 6;
			array2[num3] = num2;
			array2[num3 + 1] = num2 + 2;
			array2[num3 + 2] = num2 + 1;
			array2[num3 + 3] = num2 + 2;
			array2[num3 + 4] = num2 + 3;
			array2[num3 + 5] = num2 + 1;
		}
		mesh.vertices = array;
		mesh.triangles = array2;
		mesh.RecalculateBounds();
		mesh.RecalculateNormals();
		HHCGAPMDAFA.mesh = mesh;
	}

	private bool CKJKJDNMOGA(bool[][] OINNOEKACDI, Vector2Int FEJNILNCPEL, Vector2Int BHPNAHLMIHE)
	{
		if (FEJNILNCPEL.x == BHPNAHLMIHE.x)
		{
			int num = Math.Sign(BHPNAHLMIHE.y - FEJNILNCPEL.y);
			for (int i = FEJNILNCPEL.y + num; (num > 0 && i <= BHPNAHLMIHE.y) || (num < 0 && i >= BHPNAHLMIHE.y); i += num)
			{
				if (OINNOEKACDI[FEJNILNCPEL.x - MinGridX][i - MinGridY])
				{
					return true;
				}
			}
		}
		else
		{
			int num2 = Math.Sign(BHPNAHLMIHE.x - FEJNILNCPEL.x);
			for (int j = FEJNILNCPEL.x + num2; (num2 > 0 && j <= BHPNAHLMIHE.x) || (num2 < 0 && j >= BHPNAHLMIHE.x); j += num2)
			{
				if (OINNOEKACDI[j - MinGridX][FEJNILNCPEL.y - MinGridY])
				{
					return true;
				}
			}
		}
		return false;
	}

	private void Update()
	{
		if (IKHJMOPDIEE > 0)
		{
			IKHJMOPDIEE--;
			if (IKHJMOPDIEE <= 0)
			{
				gameObject.SetActive(value: false);
			}
		}
	}

	public void PACHCJMNGDC(List<NCNLJOAEJGK> FCCLKAPJDNH, PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK IMJEPJKHLDA, Dictionary<uint, List<KeyValuePair<uint, uint>>> DJOCOKMPBAF = null)
	{
		foreach (NCNLJOAEJGK item in FCCLKAPJDNH)
		{
			if (DJOCOKMPBAF != null && DJOCOKMPBAF.TryGetValue(IMJEPJKHLDA.GPNEDNDNELJ, out var value))
			{
				int num = 0;
				uint aCCPPFCJFKG = 0u;
				foreach (KeyValuePair<uint, uint> item2 in value)
				{
					if (item2.Key == item.GPNEDNDNELJ)
					{
						num++;
						aCCPPFCJFKG = item2.Value;
					}
				}
				if (num == 1 && JLHEACKPAND(aCCPPFCJFKG, IMJEPJKHLDA, item, out var PJBAGAJEHDM))
				{
					Targets.Add(new Vector2Int(PJBAGAJEHDM.x, PJBAGAJEHDM.y));
					TargetOffset.Add(PJBAGAJEHDM, new Vector2Int(item.HMAFMFPMMAA, item.PDJKLHDPGMC));
					continue;
				}
			}
			Targets.Add(new Vector2Int(item.HMAFMFPMMAA, item.PDJKLHDPGMC));
		}
	}

	private void FEHAGFOLNLK()
	{
		Singleton<JIHMNDGPNMF>.Instance.PLNADIGFDNH("Other/LinePath", MCMLIAMMMGK);
	}

	public static MultiBranchLineCtrl FJCKNDEFDKB(NCNLJOAEJGK IMJEPJKHLDA, List<NCNLJOAEJGK> FCCLKAPJDNH, List<NCNLJOAEJGK> GLAPGDCDKLN, Dictionary<uint, List<KeyValuePair<uint, uint>>> DJOCOKMPBAF, NCNLJOAEJGK PMOGLGNNNAA = null, Transform NMMILDIJDLE = null)
	{
		GameObject gameObject = new GameObject("MultiBranchLineObj");
		if (NMMILDIJDLE != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE);
		}
		MultiBranchLineCtrl multiBranchLineCtrl = gameObject.AddComponent<MultiBranchLineCtrl>();
		multiBranchLineCtrl.LPGHBBNLIFA(IMJEPJKHLDA, FCCLKAPJDNH, GLAPGDCDKLN, DJOCOKMPBAF, PMOGLGNNNAA);
		return multiBranchLineCtrl;
	}

	private void OnDisable()
	{
		IKHJMOPDIEE = -1;
	}

	private int NGHAKMHBNEA(List<FDIHKCLKLAG> JPFCMHEDDEJ, int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			FDIHKCLKLAG fDIHKCLKLAG = JPFCMHEDDEJ.get_Item(i);
			if (fDIHKCLKLAG.MDLJCPCEJCM == MDLJCPCEJCM && fDIHKCLKLAG.JNMGEKPDOCF == JNMGEKPDOCF)
			{
				return i;
			}
		}
		return -1;
	}

	private float LGCJMEHGKBH(List<Vector3> JPFCMHEDDEJ, Vector3 PLBJLNMMDCI)
	{
		JPFCMHEDDEJ.Add(PLBJLNMMDCI);
		int count = JPFCMHEDDEJ.Count;
		if (count > 1)
		{
			return Vector3.Distance(JPFCMHEDDEJ.get_Item(count - 1), JPFCMHEDDEJ.get_Item(count - 2));
		}
		return 0f;
	}

	private bool HPIPIGKDHAN(IPCDJEOIKLI KENJFFOBAGF)
	{
		if (KENJFFOBAGF != null)
		{
			return KENJFFOBAGF is DAPDIDEPEGI;
		}
		return false;
	}

	public void CAIEGLDPDDP()
	{
		MaxGridX = Start.x;
		MaxGridY = Start.y;
		MinGridX = MaxGridX;
		MinGridY = MaxGridY;
		for (int i = 0; i < Targets.Count; i++)
		{
			Vector2Int vector2Int = Targets.get_Item(i);
			IECONLGFLCD(vector2Int);
			if (TargetOffset.TryGetValue(vector2Int, out var value))
			{
				IECONLGFLCD(value);
			}
		}
		MinGridX -= ExpendSize;
		MinGridY -= ExpendSize;
		MaxGridX += ExpendSize;
		MaxGridY += ExpendSize;
		ColCount = MaxGridX - MinGridX + 1;
		RowCount = MaxGridY - MinGridY + 1;
	}

	private void IECONLGFLCD(Vector2Int NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE.x < MinGridX)
		{
			MinGridX = NMHIDLMLBHE.x;
		}
		if (NMHIDLMLBHE.x > MaxGridX)
		{
			MaxGridX = NMHIDLMLBHE.x;
		}
		if (NMHIDLMLBHE.y < MinGridY)
		{
			MinGridY = NMHIDLMLBHE.y;
		}
		if (NMHIDLMLBHE.y > MaxGridY)
		{
			MaxGridY = NMHIDLMLBHE.y;
		}
	}

	private void NEMIEDLCKID(List<Vector2Int> JPFCMHEDDEJ, Vector2Int FEJNILNCPEL, Vector2Int BHPNAHLMIHE)
	{
		if (FEJNILNCPEL.x == BHPNAHLMIHE.x)
		{
			int num = Math.Sign(BHPNAHLMIHE.y - FEJNILNCPEL.y);
			for (int i = FEJNILNCPEL.y + num; (num > 0 && i <= BHPNAHLMIHE.y) || (num < 0 && i >= BHPNAHLMIHE.y); i += num)
			{
				JPFCMHEDDEJ.Add(new Vector2Int(FEJNILNCPEL.x, i));
			}
		}
		else
		{
			int num2 = Math.Sign(BHPNAHLMIHE.x - FEJNILNCPEL.x);
			for (int j = FEJNILNCPEL.x + num2; (num2 > 0 && j <= BHPNAHLMIHE.x) || (num2 < 0 && j >= BHPNAHLMIHE.x); j += num2)
			{
				JPFCMHEDDEJ.Add(new Vector2Int(j, FEJNILNCPEL.y));
			}
		}
	}

	private void JHOGENENLCN()
	{
		if (Paths.Count == 0)
		{
			return;
		}
		PJMCJFAEDFP pJMCJFAEDFP = null;
		MCKPPIFHLGM mCKPPIFHLGM = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.PHOLBPNDNGM;
		JGLBEOGJFKB jGLBEOGJFKB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.GIBOGLIBHNJ;
		List<Vector3> list = new List<Vector3>();
		float[] array = new float[Paths.Count];
		float[] array2 = new float[Paths.Count];
		array[0] = 0f;
		Renderer[] array3 = new Renderer[Paths.Count];
		float num = 0f;
		foreach (LineRenderer item2 in NFBHOMOMHKJ)
		{
			item2.gameObject.SetActive(value: false);
		}
		for (int i = 0; i < Paths.Count; i++)
		{
			KPBAAJGEEPD CS_0024_003C_003E8__locals22 = new KPBAAJGEEPD();
			CS_0024_003C_003E8__locals22._003C_003E4__this = this;
			Vector2Int[] array4 = Paths.get_Item(i);
			float num2 = array[i];
			if (NFBHOMOMHKJ.Count <= i)
			{
				LoggerHelper.Error("LineRender数量错误");
				continue;
			}
			LineRenderer lineRenderer = NFBHOMOMHKJ.get_Item(i);
			lineRenderer.gameObject.SetActive(value: true);
			CS_0024_003C_003E8__locals22.line = new List<Vector3>();
			Vector2Int vector2Int = array4[1] - array4[0];
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(fix64.MEKONCAOKFG(array4[0].x), fix64.MEKONCAOKFG(array4[0].y));
			}
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.KOABAJHAPNJ((ushort)array4[0].x, (ushort)array4[0].y);
			long nCBFACLCOGC = mCKPPIFHLGM.LFKIFOKMGKK(nCNLJOAEJGK.GPNEDNDNELJ);
			IPCDJEOIKLI iPCDJEOIKLI = jGLBEOGJFKB.BNDHOGCGPEB(nCBFACLCOGC);
			if (iPCDJEOIKLI != null && iPCDJEOIKLI is DAPDIDEPEGI)
			{
				CS_0024_003C_003E8__locals22.line.Add(new Vector3(nCNLJOAEJGK.DNDDFBCEICN.x, 0.01f, nCNLJOAEJGK.DNDDFBCEICN.z));
			}
			else
			{
				CS_0024_003C_003E8__locals22.line.Add(nCNLJOAEJGK.DNDDFBCEICN);
			}
			for (int j = 1; j < array4.Length; j++)
			{
				NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.KOABAJHAPNJ((ushort)array4[j].x, (ushort)array4[j].y);
				Vector3 vector = nCNLJOAEJGK2.DNDDFBCEICN;
				long num3 = 0L;
				long num4 = 0L;
				num3 = mCKPPIFHLGM.LFKIFOKMGKK(nCNLJOAEJGK2.GPNEDNDNELJ);
				num4 = mCKPPIFHLGM.LFKIFOKMGKK(nCNLJOAEJGK.GPNEDNDNELJ);
				IPCDJEOIKLI iPCDJEOIKLI2 = jGLBEOGJFKB.BNDHOGCGPEB(num3);
				IPCDJEOIKLI kENJFFOBAGF = jGLBEOGJFKB.BNDHOGCGPEB(num4);
				if (iPCDJEOIKLI2 != null && iPCDJEOIKLI2 is DAPDIDEPEGI)
				{
					vector.y = 0.01f;
				}
				if ((!nCNLJOAEJGK2.HIIPEIBDAAI(nCNLJOAEJGK) && !HPIPIGKDHAN(iPCDJEOIKLI2) && !HPIPIGKDHAN(kENJFFOBAGF)) || (nCNLJOAEJGK2.BEKHOLNEJPB && !HPIPIGKDHAN(iPCDJEOIKLI2) && HPIPIGKDHAN(kENJFFOBAGF)) || (nCNLJOAEJGK.BEKHOLNEJPB && !HPIPIGKDHAN(kENJFFOBAGF) && HPIPIGKDHAN(iPCDJEOIKLI2)))
				{
					Vector3 pLBJLNMMDCI = Vector3.Lerp(nCNLJOAEJGK.DNDDFBCEICN, vector, (nCNLJOAEJGK.DNDDFBCEICN.y > vector.y) ? 0.6f : 0.4f);
					pLBJLNMMDCI.y = nCNLJOAEJGK.DNDDFBCEICN.y;
					num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, pLBJLNMMDCI);
					Vector3 pLBJLNMMDCI2 = Vector3.Lerp(nCNLJOAEJGK.DNDDFBCEICN, vector, (nCNLJOAEJGK.DNDDFBCEICN.y > vector.y) ? 0.601f : 0.401f);
					pLBJLNMMDCI2.y = vector.y;
					num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, pLBJLNMMDCI2);
				}
				if (j == array4.Length - 1)
				{
					if (DJOCOKMPBAF != null && DJOCOKMPBAF.Count != 0)
					{
						NCNLJOAEJGK nCNLJOAEJGK3 = nCNLJOAEJGK2;
						bool flag = false;
						bool flag2 = true;
						List<Vector3> list2 = global::CBJBMMNFNCJ<List<Vector3>>.BPNNBLKPKGL();
						if (TargetOffset.TryGetValue(new Vector2Int(nCNLJOAEJGK2.HMAFMFPMMAA, nCNLJOAEJGK2.PDJKLHDPGMC), out var value))
						{
							NCNLJOAEJGK nCNLJOAEJGK4 = pJMCJFAEDFP.KOABAJHAPNJ((ushort)value.x, (ushort)value.y);
							list.Add(vector);
							nCNLJOAEJGK3 = nCNLJOAEJGK4;
							flag = true;
						}
						NCNLJOAEJGK nCNLJOAEJGK5 = pJMCJFAEDFP.KOABAJHAPNJ((ushort)Start.x, (ushort)Start.y);
						Vector2Int vector2Int2 = array4[j - 1];
						if (DJOCOKMPBAF.TryGetValue(nCNLJOAEJGK5.GPNEDNDNELJ, out var value2))
						{
							foreach (KeyValuePair<uint, uint> item3 in value2)
							{
								if (item3.Key == nCNLJOAEJGK2.GPNEDNDNELJ && !flag && vector2Int2 == array4[j] + ACCPPFCJFKG[item3.Value])
								{
									flag2 = false;
								}
								if (item3.Key == nCNLJOAEJGK3.GPNEDNDNELJ)
								{
									Vector3 item = nCNLJOAEJGK3.IKHFGDCAMNP(item3.Value);
									num3 = mCKPPIFHLGM.LFKIFOKMGKK(nCNLJOAEJGK3.GPNEDNDNELJ);
									num4 = mCKPPIFHLGM.LFKIFOKMGKK(nCNLJOAEJGK2.GPNEDNDNELJ);
									iPCDJEOIKLI2 = jGLBEOGJFKB.BNDHOGCGPEB(num3);
									kENJFFOBAGF = jGLBEOGJFKB.BNDHOGCGPEB(num4);
									if (iPCDJEOIKLI2 != null && iPCDJEOIKLI2 is DAPDIDEPEGI)
									{
										item.y = 0.01f;
									}
									else
									{
										item.y = nCNLJOAEJGK3.DNDDFBCEICN.y;
									}
									list2.Add(item);
								}
							}
						}
						if (flag2)
						{
							num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, vector);
						}
						if ((!nCNLJOAEJGK2.HIIPEIBDAAI(nCNLJOAEJGK3) && !HPIPIGKDHAN(iPCDJEOIKLI2) && !HPIPIGKDHAN(kENJFFOBAGF)) || (nCNLJOAEJGK3.BEKHOLNEJPB && !HPIPIGKDHAN(iPCDJEOIKLI2) && HPIPIGKDHAN(kENJFFOBAGF)) || (nCNLJOAEJGK2.BEKHOLNEJPB && !HPIPIGKDHAN(kENJFFOBAGF) && HPIPIGKDHAN(iPCDJEOIKLI2)))
						{
							Vector3 pLBJLNMMDCI3 = Vector3.Lerp(nCNLJOAEJGK2.DNDDFBCEICN, nCNLJOAEJGK3.DNDDFBCEICN, (nCNLJOAEJGK2.DNDDFBCEICN.y > nCNLJOAEJGK3.DNDDFBCEICN.y) ? 0.6f : 0.4f);
							pLBJLNMMDCI3.y = nCNLJOAEJGK2.DNDDFBCEICN.y;
							num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, pLBJLNMMDCI3);
							Vector3 pLBJLNMMDCI4 = Vector3.Lerp(nCNLJOAEJGK2.DNDDFBCEICN, nCNLJOAEJGK3.DNDDFBCEICN, (nCNLJOAEJGK2.DNDDFBCEICN.y > nCNLJOAEJGK3.DNDDFBCEICN.y) ? 0.601f : 0.401f);
							pLBJLNMMDCI4.y = nCNLJOAEJGK3.DNDDFBCEICN.y;
							num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, pLBJLNMMDCI4);
						}
						num2 += list2.Sum((Vector3 pos) => CS_0024_003C_003E8__locals22._003C_003E4__this.LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, pos));
						global::CBJBMMNFNCJ<List<Vector3>>.ReleaseGlobal(list2);
					}
					else
					{
						num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, vector);
					}
				}
				else
				{
					Vector2Int vector2Int3 = array4[j + 1] - array4[j];
					bool flag3 = false;
					for (int num5 = i + 1; num5 < Paths.Count; num5++)
					{
						if (Paths.get_Item(num5)[0].Equals(array4[j]))
						{
							flag3 = true;
							float num6 = Vector3.Distance(CS_0024_003C_003E8__locals22.line.get_Item(CS_0024_003C_003E8__locals22.line.Count - 1), vector);
							array[num5] = num2 + num6;
						}
					}
					if (vector2Int3 != vector2Int)
					{
						if (!flag3)
						{
							Vector3 vector2 = vector - new Vector3((float)vector2Int.x * CornorOffset, 0f, (float)vector2Int.y * CornorOffset);
							Vector3 vector3 = vector + new Vector3((float)vector2Int3.x * CornorOffset, 0f, (float)vector2Int3.y * CornorOffset);
							num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, vector2);
							num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, (vector2 + vector3) * 0.5f);
							num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, vector3);
						}
						else
						{
							num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, vector);
							list.Add(vector);
						}
						vector2Int = vector2Int3;
					}
					else
					{
						num2 += LGCJMEHGKBH(CS_0024_003C_003E8__locals22.line, vector);
						list.Add(vector);
					}
				}
				nCNLJOAEJGK = nCNLJOAEJGK2;
			}
			if (num2 > num)
			{
				num = num2;
			}
			lineRenderer.positionCount = CS_0024_003C_003E8__locals22.line.Count;
			for (int num7 = 0; num7 < CS_0024_003C_003E8__locals22.line.Count; num7++)
			{
				lineRenderer.SetPosition(num7, CS_0024_003C_003E8__locals22.line.get_Item(num7) + Offset);
			}
			array3[i] = lineRenderer.GetComponent<Renderer>();
			array2[i] = num2;
		}
		float value3 = num;
		for (int num8 = 0; num8 < Paths.Count; num8++)
		{
			array3[num8].material.SetFloat(KFMMPOOAKFJ, value3);
			array3[num8].material.SetFloat(KHAPHDPEBEM, array[num8] / num);
			array3[num8].material.SetFloat(PGCLBKKHAGN, array2[num8] / num);
			array3[num8].material.SetFloat(NODCEKHKANA, 1f / (array2[num8] - array[num8]));
		}
		JMEIPAJBHMI(transform, list);
	}

	private void OnDestroy()
	{
		if (NFBHOMOMHKJ == null)
		{
			return;
		}
		for (int i = 0; i < NFBHOMOMHKJ.Count; i++)
		{
			if (NFBHOMOMHKJ.get_Item(i) != null && NFBHOMOMHKJ.get_Item(i).gameObject != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NFBHOMOMHKJ.get_Item(i).gameObject);
			}
		}
		NFBHOMOMHKJ.Clear();
	}

	public static MultiBranchLineCtrl FJCKNDEFDKB(NCNLJOAEJGK IMJEPJKHLDA, List<NCNLJOAEJGK> FCCLKAPJDNH, List<NCNLJOAEJGK> GLAPGDCDKLN, NCNLJOAEJGK PMOGLGNNNAA = null, Transform NMMILDIJDLE = null)
	{
		GameObject gameObject = new GameObject("MultiBranchLineObj");
		if (NMMILDIJDLE != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE);
		}
		MultiBranchLineCtrl multiBranchLineCtrl = gameObject.AddComponent<MultiBranchLineCtrl>();
		multiBranchLineCtrl.LPGHBBNLIFA(IMJEPJKHLDA, FCCLKAPJDNH, GLAPGDCDKLN, null, PMOGLGNNNAA);
		return multiBranchLineCtrl;
	}

	public void LJMGEDAOIHE(List<List<Vector2Int>> DPNDBEBCAGB, NCNLJOAEJGK IMJEPJKHLDA, List<NCNLJOAEJGK> FCCLKAPJDNH, Dictionary<uint, List<KeyValuePair<uint, uint>>> DJOCOKMPBAF)
	{
		IKHJMOPDIEE = -1;
		Start = new Vector2Int(IMJEPJKHLDA.HMAFMFPMMAA, IMJEPJKHLDA.PDJKLHDPGMC);
		id = IMJEPJKHLDA.GPNEDNDNELJ;
		PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(IMJEPJKHLDA);
		Targets?.Clear();
		Paths?.Clear();
		TargetOffset?.Clear();
		this.DJOCOKMPBAF = DJOCOKMPBAF;
		List<Vector2Int[]> list = new List<Vector2Int[]>();
		for (int i = 0; i < DPNDBEBCAGB.Count; i++)
		{
			list.Add(DPNDBEBCAGB.get_Item(i).ToArray());
		}
		DPNDBEBCAGB.Clear();
		Paths = list;
		PACHCJMNGDC(FCCLKAPJDNH, mCFCFONAKIL, IMJEPJKHLDA, DJOCOKMPBAF);
		if (NFBHOMOMHKJ.Count <= Paths.Count)
		{
			for (int j = 0; j < Paths.Count - NFBHOMOMHKJ.Count; j++)
			{
				FEHAGFOLNLK();
			}
		}
		else
		{
			JHOGENENLCN();
		}
	}

	public void FCJDEAAHIDN(float PBJNMIALFIJ)
	{
		IKHJMOPDIEE = Mathf.CeilToInt(PBJNMIALFIJ / EBCJIPKAPGO.HLBOKFABCKD());
	}

	private List<Vector2Int> EGOLJKCIADO(FDIHKCLKLAG NMHIDLMLBHE)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		Vector2Int zero = Vector2Int.zero;
		while (NMHIDLMLBHE != null)
		{
			if (NMHIDLMLBHE.NMMILDIJDLE != null)
			{
				int num = NMHIDLMLBHE.NMMILDIJDLE.MDLJCPCEJCM - NMHIDLMLBHE.MDLJCPCEJCM;
				int num2 = NMHIDLMLBHE.NMMILDIJDLE.JNMGEKPDOCF - NMHIDLMLBHE.JNMGEKPDOCF;
				if ((num != 0 && zero.x == 0) || (num2 != 0 && zero.y == 0))
				{
					zero.x = num;
					zero.y = num2;
					list.Add(new Vector2Int(NMHIDLMLBHE.MDLJCPCEJCM, NMHIDLMLBHE.JNMGEKPDOCF));
				}
			}
			else
			{
				list.Add(new Vector2Int(NMHIDLMLBHE.MDLJCPCEJCM, NMHIDLMLBHE.JNMGEKPDOCF));
			}
			NMHIDLMLBHE = NMHIDLMLBHE.NMMILDIJDLE;
		}
		bool[][] array = GJGPDDAFGEK.GMAMFJLPGLD<bool>(ColCount, RowCount);
		foreach (Vector2Int validBlock in ValidBlocks)
		{
			array[validBlock.x - MinGridX][validBlock.y - MinGridY] = true;
		}
		foreach (Vector2Int target in Targets)
		{
			array[target.x - MinGridX][target.y - MinGridY] = true;
		}
		int num3 = 1;
		while (num3 < list.Count - 2)
		{
			Vector2Int KPBAIBLKGBC = list.get_Item(num3);
			Vector2Int kPDOGKNEGHB = list.get_Item(num3 - 1);
			Vector2Int fGNNDGLLNJG = list.get_Item(num3 + 1);
			if (PHGGOIDKANJ(array, kPDOGKNEGHB, ref KPBAIBLKGBC, fGNNDGLLNJG))
			{
				list.set_Item(num3, KPBAIBLKGBC);
				list.RemoveAt(num3 + 1);
				if (num3 > 1)
				{
					list.RemoveAt(num3 - 1);
					num3--;
				}
			}
			else
			{
				num3++;
			}
		}
		num3 = 0;
		while (num3 < list.Count - 4)
		{
			Vector2Int iMJEPJKHLDA = list.get_Item(num3);
			Vector2Int fEJNILNCPEL = list.get_Item(num3 + 3);
			Vector2Int bHPNAHLMIHE = list.get_Item(num3 + 4);
			if (EPIFBNLMEKM(array, iMJEPJKHLDA, fEJNILNCPEL, bHPNAHLMIHE, out var KPBAIBLKGBC2, out var FGNNDGLLNJG))
			{
				list.RemoveAt(num3 + 1);
				list.set_Item(num3 + 1, KPBAIBLKGBC2);
				list.set_Item(num3 + 2, FGNNDGLLNJG);
			}
			else
			{
				num3++;
			}
		}
		return list;
	}

	private bool EPIFBNLMEKM(bool[][] OINNOEKACDI, Vector2Int IMJEPJKHLDA, Vector2Int FEJNILNCPEL, Vector2Int BHPNAHLMIHE, out Vector2Int KPBAIBLKGBC, out Vector2Int FGNNDGLLNJG)
	{
		KPBAIBLKGBC = IMJEPJKHLDA;
		FGNNDGLLNJG = IMJEPJKHLDA;
		if (FEJNILNCPEL.x == BHPNAHLMIHE.x)
		{
			Vector2Int vector2Int = new Vector2Int(IMJEPJKHLDA.x, FEJNILNCPEL.y);
			if (CKJKJDNMOGA(OINNOEKACDI, IMJEPJKHLDA, vector2Int))
			{
				return false;
			}
			int num = Math.Sign(BHPNAHLMIHE.y - FEJNILNCPEL.y);
			for (int i = FEJNILNCPEL.y + num; (num > 0 && i <= BHPNAHLMIHE.y) || (num < 0 && i >= BHPNAHLMIHE.y); i += num)
			{
				KPBAIBLKGBC = new Vector2Int(vector2Int.x, i);
				FGNNDGLLNJG = new Vector2Int(FEJNILNCPEL.x, i);
				if (!CKJKJDNMOGA(OINNOEKACDI, vector2Int, KPBAIBLKGBC) && !CKJKJDNMOGA(OINNOEKACDI, KPBAIBLKGBC, FGNNDGLLNJG))
				{
					return true;
				}
			}
		}
		else
		{
			Vector2Int vector2Int2 = new Vector2Int(FEJNILNCPEL.x, IMJEPJKHLDA.y);
			if (CKJKJDNMOGA(OINNOEKACDI, IMJEPJKHLDA, vector2Int2))
			{
				return false;
			}
			int num2 = Math.Sign(BHPNAHLMIHE.x - FEJNILNCPEL.x);
			for (int j = FEJNILNCPEL.x; (num2 > 0 && j < BHPNAHLMIHE.x) || (num2 < 0 && j > BHPNAHLMIHE.x); j += num2)
			{
				KPBAIBLKGBC = new Vector2Int(j, vector2Int2.y);
				FGNNDGLLNJG = new Vector2Int(j, FEJNILNCPEL.y);
				if (!CKJKJDNMOGA(OINNOEKACDI, vector2Int2, KPBAIBLKGBC) && !CKJKJDNMOGA(OINNOEKACDI, KPBAIBLKGBC, FGNNDGLLNJG))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void LOEJPPPCIFO(NCNLJOAEJGK NDDCHLMJPFL)
	{
		if (NDDCHLMJPFL == null || Paths.Count <= 1)
		{
			return;
		}
		List<int> list = new List<int>();
		Vector2Int vector2Int = new Vector2Int(NDDCHLMJPFL.HMAFMFPMMAA, NDDCHLMJPFL.PDJKLHDPGMC);
		Vector2Int vector2Int2 = Paths.get_Item(0)[0];
		Vector2Int vector2Int3 = Paths.get_Item(0)[0];
		List<Vector2Int[]> list2 = new List<Vector2Int[]>();
		List<Vector2Int> list3 = new List<Vector2Int>();
		bool flag = false;
		for (int num = Paths.Count - 1; num >= 0; num--)
		{
			Vector2Int[] array = Paths.get_Item(num);
			Vector2Int vector2Int4 = array[array.Length - 1];
			if (TargetOffset.TryGetValue(vector2Int4, out var value))
			{
				vector2Int4 = value;
			}
			if (vector2Int4 == vector2Int)
			{
				Vector2Int vector2Int5 = ((num == 0) ? array[array.Length - 1] : array[0]);
				int num2 = Math.Abs(vector2Int5.x - vector2Int3.x) + Math.Abs(vector2Int5.y - vector2Int3.y);
				int num3 = Math.Abs(vector2Int2.x - vector2Int3.x) + Math.Abs(vector2Int2.y - vector2Int3.y);
				if (num2 >= num3)
				{
					vector2Int2 = vector2Int5;
				}
				list.Add(num);
				if (num != 0)
				{
					if (array[0] == vector2Int3)
					{
						flag = true;
					}
				}
				else
				{
					flag = false;
				}
			}
			if (num == 0)
			{
				if (list.Count == 0)
				{
					return;
				}
				if (flag)
				{
					break;
				}
				for (int i = 0; i < array.Length; i++)
				{
					list3.Add(array[i]);
					if (array[i] == vector2Int2)
					{
						break;
					}
				}
			}
		}
		if (list3.Count > 0)
		{
			list2.Add(list3.ToArray());
		}
		int num4 = list.Count - 1;
		while (num4 >= 0 && list.get_Item(num4) != 0)
		{
			list2.Add(Paths.get_Item(list.get_Item(num4)));
			num4--;
		}
		Paths.Clear();
		Paths = list2;
	}

	public void LPGHBBNLIFA(NCNLJOAEJGK IMJEPJKHLDA, List<NCNLJOAEJGK> FCCLKAPJDNH, List<NCNLJOAEJGK> GLAPGDCDKLN, Dictionary<uint, List<KeyValuePair<uint, uint>>> DJOCOKMPBAF = null, NCNLJOAEJGK PMOGLGNNNAA = null)
	{
		IKHJMOPDIEE = -1;
		Start = new Vector2Int(IMJEPJKHLDA.HMAFMFPMMAA, IMJEPJKHLDA.PDJKLHDPGMC);
		id = IMJEPJKHLDA.GPNEDNDNELJ;
		PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(IMJEPJKHLDA);
		Targets.Clear();
		TargetOffset.Clear();
		this.DJOCOKMPBAF = DJOCOKMPBAF;
		PACHCJMNGDC(FCCLKAPJDNH, mCFCFONAKIL, IMJEPJKHLDA, DJOCOKMPBAF);
		CAIEGLDPDDP();
		ValidBlocks.Clear();
		if (GLAPGDCDKLN != null)
		{
			foreach (NCNLJOAEJGK item in GLAPGDCDKLN)
			{
				if (item.HMAFMFPMMAA >= MinGridX && item.HMAFMFPMMAA <= MaxGridX && item.PDJKLHDPGMC >= MinGridY && item.PDJKLHDPGMC <= MaxGridY)
				{
					ValidBlocks.Add(new Vector2Int(item.HMAFMFPMMAA, item.PDJKLHDPGMC));
				}
			}
		}
		MIELPGNNDKD();
		LOEJPPPCIFO(PMOGLGNNNAA);
		if (NFBHOMOMHKJ.Count <= Paths.Count)
		{
			for (int i = 0; i < Paths.Count - NFBHOMOMHKJ.Count; i++)
			{
				FEHAGFOLNLK();
			}
		}
		else
		{
			JHOGENENLCN();
		}
	}

	private FDIHKCLKLAG AMBMGOFJCBB(Vector2Int IMJEPJKHLDA, Vector2Int IEELGIJIDAL)
	{
		int[][] array = new int[ColCount + 2][];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new int[RowCount + 2];
		}
		foreach (Vector2Int validBlock in ValidBlocks)
		{
			array[validBlock.x + 1 - MinGridX][validBlock.y + 1 - MinGridY] = 10;
		}
		foreach (Vector2Int target in Targets)
		{
			array[target.x + 1 - MinGridX][target.y + 1 - MinGridY] = 20;
		}
		for (int j = 0; j < ColCount + 2; j++)
		{
			array[j][0] = -1;
			array[j][RowCount + 1] = -1;
		}
		for (int k = 0; k < RowCount + 2; k++)
		{
			array[0][k] = -1;
			array[ColCount + 1][k] = -1;
		}
		List<FDIHKCLKLAG> list = new List<FDIHKCLKLAG>(Mathf.NextPowerOfTwo(ColCount * RowCount / 4));
		list.Add(new FDIHKCLKLAG
		{
			MDLJCPCEJCM = IEELGIJIDAL.x,
			JNMGEKPDOCF = IEELGIJIDAL.y,
			HFPEDCJGCNG = 0,
			NPABNPADJNN = Math.Abs(IMJEPJKHLDA.x - IEELGIJIDAL.x) + Math.Abs(IMJEPJKHLDA.y - IEELGIJIDAL.y)
		});
		Vector2Int[] array2 = new Vector2Int[4]
		{
			new Vector2Int(0, 1),
			new Vector2Int(1, 0),
			new Vector2Int(0, -1),
			new Vector2Int(-1, 0)
		};
		FDIHKCLKLAG fDIHKCLKLAG = null;
		while (list.Count > 0 && fDIHKCLKLAG == null)
		{
			FDIHKCLKLAG fDIHKCLKLAG2 = list.get_Item(list.Count - 1);
			list.RemoveAt(list.Count - 1);
			array[fDIHKCLKLAG2.MDLJCPCEJCM + 1 - MinGridX][fDIHKCLKLAG2.JNMGEKPDOCF + 1 - MinGridY] = -1;
			for (int l = 0; l < array2.Length; l++)
			{
				int num = fDIHKCLKLAG2.MDLJCPCEJCM + array2[l].x;
				int num2 = fDIHKCLKLAG2.JNMGEKPDOCF + array2[l].y;
				int num3 = array[num + 1 - MinGridX][num2 + 1 - MinGridY];
				if (num3 < 0)
				{
					continue;
				}
				int num4 = fDIHKCLKLAG2.HFPEDCJGCNG + 1 + num3;
				int num5 = NGHAKMHBNEA(list, num, num2);
				if (num5 != -1)
				{
					FDIHKCLKLAG fDIHKCLKLAG3 = list.get_Item(num5);
					if (fDIHKCLKLAG3.HFPEDCJGCNG > num4)
					{
						fDIHKCLKLAG3.HFPEDCJGCNG = num4;
						fDIHKCLKLAG3.NMMILDIJDLE = fDIHKCLKLAG2;
						list.RemoveAt(num5);
						AJOOKCLJMAP.DJCNNKIHBNK(list, fDIHKCLKLAG3);
					}
					continue;
				}
				FDIHKCLKLAG fDIHKCLKLAG4 = new FDIHKCLKLAG
				{
					MDLJCPCEJCM = num,
					JNMGEKPDOCF = num2,
					HFPEDCJGCNG = num4,
					NPABNPADJNN = Math.Abs(IMJEPJKHLDA.x - IEELGIJIDAL.x) + Math.Abs(IMJEPJKHLDA.y - IEELGIJIDAL.y)
				};
				fDIHKCLKLAG4.NMMILDIJDLE = fDIHKCLKLAG2;
				if (num == IMJEPJKHLDA.x && num2 == IMJEPJKHLDA.y)
				{
					fDIHKCLKLAG = fDIHKCLKLAG4;
					break;
				}
				AJOOKCLJMAP.DJCNNKIHBNK(list, fDIHKCLKLAG4);
			}
		}
		return fDIHKCLKLAG;
	}

	private bool JLHEACKPAND(uint ACCPPFCJFKG, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JCECOLIPJCB, out Vector2Int PJBAGAJEHDM)
	{
		PJBAGAJEHDM = default;
		switch (ACCPPFCJFKG)
		{
		case 0u:
			if (JCECOLIPJCB.HMAFMFPMMAA >= CONEILLICCH.HMAFMFPMMAA && Mathf.Abs(JCECOLIPJCB.HMAFMFPMMAA - CONEILLICCH.HMAFMFPMMAA) + Mathf.Abs(JCECOLIPJCB.PDJKLHDPGMC - CONEILLICCH.PDJKLHDPGMC) > 1)
			{
				PJBAGAJEHDM = new Vector2Int(JCECOLIPJCB.HMAFMFPMMAA, JCECOLIPJCB.PDJKLHDPGMC) + this.ACCPPFCJFKG[ACCPPFCJFKG];
				return true;
			}
			break;
		case 1u:
			if (JCECOLIPJCB.HMAFMFPMMAA >= CONEILLICCH.HMAFMFPMMAA && Mathf.Abs(JCECOLIPJCB.HMAFMFPMMAA - CONEILLICCH.HMAFMFPMMAA) + Mathf.Abs(JCECOLIPJCB.PDJKLHDPGMC - CONEILLICCH.PDJKLHDPGMC) > 1)
			{
				PJBAGAJEHDM = new Vector2Int(JCECOLIPJCB.HMAFMFPMMAA, JCECOLIPJCB.PDJKLHDPGMC) + this.ACCPPFCJFKG[ACCPPFCJFKG];
				return true;
			}
			break;
		case 2u:
			if (JCECOLIPJCB.HMAFMFPMMAA <= CONEILLICCH.HMAFMFPMMAA && Mathf.Abs(JCECOLIPJCB.HMAFMFPMMAA - CONEILLICCH.HMAFMFPMMAA) + Mathf.Abs(JCECOLIPJCB.PDJKLHDPGMC - CONEILLICCH.PDJKLHDPGMC) > 1)
			{
				PJBAGAJEHDM = new Vector2Int(JCECOLIPJCB.HMAFMFPMMAA, JCECOLIPJCB.PDJKLHDPGMC) + this.ACCPPFCJFKG[ACCPPFCJFKG];
				return true;
			}
			break;
		case 3u:
			if (JCECOLIPJCB.PDJKLHDPGMC <= CONEILLICCH.PDJKLHDPGMC && Mathf.Abs(JCECOLIPJCB.HMAFMFPMMAA - CONEILLICCH.HMAFMFPMMAA) + Mathf.Abs(JCECOLIPJCB.PDJKLHDPGMC - CONEILLICCH.PDJKLHDPGMC) > 1)
			{
				PJBAGAJEHDM = new Vector2Int(JCECOLIPJCB.HMAFMFPMMAA, JCECOLIPJCB.PDJKLHDPGMC) + this.ACCPPFCJFKG[ACCPPFCJFKG];
				return true;
			}
			break;
		case 4u:
			if (JCECOLIPJCB.PDJKLHDPGMC >= CONEILLICCH.PDJKLHDPGMC && Mathf.Abs(JCECOLIPJCB.HMAFMFPMMAA - CONEILLICCH.HMAFMFPMMAA) + Mathf.Abs(JCECOLIPJCB.PDJKLHDPGMC - CONEILLICCH.PDJKLHDPGMC) > 1)
			{
				PJBAGAJEHDM = new Vector2Int(JCECOLIPJCB.HMAFMFPMMAA, JCECOLIPJCB.PDJKLHDPGMC) + this.ACCPPFCJFKG[ACCPPFCJFKG];
				return true;
			}
			break;
		}
		return false;
	}

	public void HMMFHFCAGFB()
	{
		foreach (LineRenderer item in NFBHOMOMHKJ)
		{
			item.material.SetFloat("_CellSize", 100f);
		}
	}

	public void MIELPGNNDKD()
	{
		int num = 0;
		List<ADAPECHLOFD> list = new List<ADAPECHLOFD>(Targets.Count);
		for (int i = 0; i < Targets.Count; i++)
		{
			Vector2Int hIBJHKBGELE = Targets.get_Item(i);
			int jMLDIMPIMDI = Math.Abs(hIBJHKBGELE.x - Start.x) + Math.Abs(hIBJHKBGELE.y - Start.y);
			ADAPECHLOFD oIAPNLFMIFI = new ADAPECHLOFD
			{
				HIBJHKBGELE = hIBJHKBGELE,
				JMLDIMPIMDI = jMLDIMPIMDI
			};
			AJOOKCLJMAP.DJCNNKIHBNK(list, oIAPNLFMIFI, DJDIJGNMBNE: false);
		}
		num = 0;
		FDIHKCLKLAG nMHIDLMLBHE = AMBMGOFJCBB(Start, list.get_Item(0).HIBJHKBGELE);
		List<Vector2Int> list2 = EGOLJKCIADO(nMHIDLMLBHE);
		List<Vector2Int[]> list3 = new List<Vector2Int[]>(Targets.Count);
		List<Vector2Int> list4 = new List<Vector2Int>(64);
		list4.Add(list2.get_Item(0));
		for (int j = 1; j < list2.Count; j++)
		{
			NEMIEDLCKID(list4, list2.get_Item(j - 1), list2.get_Item(j));
		}
		list3.Add(list4.ToArray());
		int num2 = list4.Count;
		list4.Clear();
		for (int k = 0; k < Targets.Count; k++)
		{
			if (k != num)
			{
				Vector2Int hIBJHKBGELE2 = list.get_Item(k).HIBJHKBGELE;
				FDIHKCLKLAG nMHIDLMLBHE2 = IIAEABDFAOC(list3, num2, hIBJHKBGELE2);
				List<Vector2Int> list5 = EGOLJKCIADO(nMHIDLMLBHE2);
				list4.Add(list5.get_Item(0));
				for (int l = 1; l < list5.Count; l++)
				{
					NEMIEDLCKID(list4, list5.get_Item(l - 1), list5.get_Item(l));
				}
				list3.Add(list4.ToArray());
				num2 += list4.Count;
				list4.Clear();
			}
		}
		Paths = list3;
	}

	public void CHODPEGKBGD(Color DEMILDDLMBN)
	{
		foreach (LineRenderer item in NFBHOMOMHKJ)
		{
			item.material.SetColor("_Color", FGJKKFOFJIL(DEMILDDLMBN, 1.1f));
			item.material.SetColor("_AddColor", FGJKKFOFJIL(DEMILDDLMBN, 4.4f));
		}
		AAAGJLJGJGA.material.SetColor("_FixColor", FGJKKFOFJIL(DEMILDDLMBN, 3f));
	}
}
