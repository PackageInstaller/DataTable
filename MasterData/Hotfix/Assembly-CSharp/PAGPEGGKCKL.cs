using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class PAGPEGGKCKL
{
	private static readonly int LLGABPAINAO = Shader.PropertyToID("_GridCoverageTex");

	private static readonly int NIBJFNHEKHG = Shader.PropertyToID("_GridCoverageTexelSize");

	private static readonly int HABHLKCKCMH = Shader.PropertyToID("_GridFieldSampling");

	internal static readonly int FIFIDGCKBPK = Shader.PropertyToID("_EdgeSoftness");

	internal static readonly int GOKGHAKGDOI = Shader.PropertyToID("_EdgeNoiseAmplitude");

	private static readonly int KIHMAIEFILC = Shader.PropertyToID("_GridFieldUVTransform");

	private static readonly int BMFMMMCCPNE = Shader.PropertyToID("_GridFieldRegion");

	private static readonly int FPNLOKAAJJK = Shader.PropertyToID("_DissolveIntensity");

	private static readonly Material[] OMBGCCKGEDF = new Material[0];

	private readonly GameObject PGLNIOHBLLE;

	private readonly MeshFilter FJFJAOFCPHN;

	private readonly MeshRenderer KHGBLHKHELF;

	private readonly Mesh GFODHDLNLKL;

	private readonly MaterialPropertyBlock KAOCBMLNOLJ = new MaterialPropertyBlock();

	private readonly Dictionary<int, GACCAKLLHJB> NOOKAPCDBBP = new Dictionary<int, GACCAKLLHJB>();

	private readonly HashSet<int> GDLCPKCKLIG = new HashSet<int>();

	private readonly List<int> NICAHINHIMO = new List<int>();

	private readonly List<int> DIMNNOINGCA = new List<int>();

	private readonly List<int> EEPPIGEBJHI = new List<int>();

	private Material[] DHPNFJPJACH = OMBGCCKGEDF;

	public readonly List<GACCAKLLHJB> DGCPMMBAIHC = new List<GACCAKLLHJB>();

	public readonly List<GACCAKLLHJB> FDHAKJMAHMA = new List<GACCAKLLHJB>();

	public readonly List<int> CGNLLOMBNLC = new List<int>();

	public readonly List<GroundAlignedGridCircleData> EHFKHPGKONB = new List<GroundAlignedGridCircleData>();

	public readonly List<GroundAlignedGridCircleData> BCKNOBEDEGJ = new List<GroundAlignedGridCircleData>();

	public readonly List<Vector3> JDEPPHKMMHG = new List<Vector3>();

	public readonly List<Vector2> DKGKLLCCGJF = new List<Vector2>();

	public readonly List<Color32> FCCBAOGFLFI = new List<Color32>();

	public KAFKEDNIIGK IINKKMDOANA;

	[CompilerGenerated]
	private MPLNILCIGMA OKCJANNEIFN__BackingField;

	public MPLNILCIGMA OMLJOLDNBOE
	{
		[CompilerGenerated]
		get
		{
			return OKCJANNEIFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKCJANNEIFN__BackingField = value;
		}
	}

	public Transform EEICGDNBCHC => PGLNIOHBLLE.transform;

	public long IDGLBCKIDOD
	{
		get
		{
			long num = 4096 + (long)JDEPPHKMMHG.Capacity * 96L;
			foreach (GACCAKLLHJB item in FDHAKJMAHMA)
			{
				num += (long)item.FFGKAHJEJMD.Capacity * 12L + (long)item.KCDKNPMIAGC.Length * 8L;
			}
			foreach (GACCAKLLHJB item2 in DGCPMMBAIHC)
			{
				num += (long)item2.GNDCALCOGAN.Count * 128L;
				foreach (List<GOOAOGCPNHL.CELNEHJGCNI[]> value in item2.GNDCALCOGAN.Values)
				{
					foreach (GOOAOGCPNHL.CELNEHJGCNI[] item3 in value)
					{
						num += 32 + (long)item3.Length * 64L;
					}
				}
				foreach (List<int[]> value2 in item2.BDIEPCMNMPA.Values)
				{
					foreach (int[] item4 in value2)
					{
						num += 32 + (long)item4.Length * 8L;
					}
				}
			}
			return num;
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		PGLNIOHBLLE.SetActive(KGLHBNLBMMA);
	}

	public PAGPEGGKCKL NCFCBCBJIFL(Transform NMMILDIJDLE)
	{
		PAGPEGGKCKL pAGPEGGKCKL = new PAGPEGGKCKL(NMMILDIJDLE, OMLJOLDNBOE, ABNNCEIBMHB: true);
		try
		{
			pAGPEGGKCKL.IINKKMDOANA = IINKKMDOANA;
			pAGPEGGKCKL.CGNLLOMBNLC.AddRange(CGNLLOMBNLC);
			pAGPEGGKCKL.EHFKHPGKONB.AddRange(EHFKHPGKONB);
			pAGPEGGKCKL.BCKNOBEDEGJ.AddRange(BCKNOBEDEGJ);
			pAGPEGGKCKL.JDEPPHKMMHG.AddRange(JDEPPHKMMHG);
			pAGPEGGKCKL.DKGKLLCCGJF.AddRange(DKGKLLCCGJF);
			pAGPEGGKCKL.FCCBAOGFLFI.AddRange(FCCBAOGFLFI);
			pAGPEGGKCKL.DGCPMMBAIHC.AddRange(DGCPMMBAIHC);
			foreach (GACCAKLLHJB item in FDHAKJMAHMA)
			{
				GACCAKLLHJB gACCAKLLHJB = new GACCAKLLHJB
				{
					FKIACENIBCI = item.FKIACENIBCI,
					GBHHJDCNCLH = item.GBHHJDCNCLH,
					KCDKNPMIAGC = item.KCDKNPMIAGC
				};
				gACCAKLLHJB.FFGKAHJEJMD.AddRange(item.FFGKAHJEJMD);
				pAGPEGGKCKL.FDHAKJMAHMA.Add(gACCAKLLHJB);
			}
			pAGPEGGKCKL.ICAIFHAMNOA(pAGPEGGKCKL.JDEPPHKMMHG.Count, GFODHDLNLKL.bounds, PFKPIFEAADB: true);
			return pAGPEGGKCKL;
		}
		catch
		{
			pAGPEGGKCKL.GCOIBHGFMOC();
			throw;
		}
	}

	public void ICAIFHAMNOA(int OJAAAOJMKJA, Bounds DFADCJIPDON, bool PFKPIFEAADB)
	{
		GFODHDLNLKL.Clear(keepVertexLayout: false);
		GFODHDLNLKL.indexFormat = ((OJAAAOJMKJA > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16);
		GFODHDLNLKL.SetVertices(JDEPPHKMMHG);
		GFODHDLNLKL.SetUVs(0, DKGKLLCCGJF);
		GFODHDLNLKL.SetColors(FCCBAOGFLFI);
		GFODHDLNLKL.subMeshCount = FDHAKJMAHMA.Count;
		if (DHPNFJPJACH.Length != FDHAKJMAHMA.Count)
		{
			DHPNFJPJACH = new Material[FDHAKJMAHMA.Count];
		}
		int num = 0;
		for (int i = 0; i < FDHAKJMAHMA.Count; i++)
		{
			GACCAKLLHJB gACCAKLLHJB = FDHAKJMAHMA.get_Item(i);
			GFODHDLNLKL.SetIndices(gACCAKLLHJB.FFGKAHJEJMD, MeshTopology.Triangles, i, calculateBounds: false);
			DHPNFJPJACH[i] = gACCAKLLHJB.GBHHJDCNCLH;
			num += gACCAKLLHJB.FFGKAHJEJMD.Count;
		}
		GFODHDLNLKL.bounds = (PFKPIFEAADB ? DFADCJIPDON : new Bounds(Vector3.zero, Vector3.zero));
		KHGBLHKHELF.sharedMaterials = DHPNFJPJACH;
		KHGBLHKHELF.enabled = num > 0;
	}

	public bool FADFAGPEJPL(int PCLNDLHAMKN, OKINAGCOKEO PJAICFJAHNK, float LIAJHOKAFPH, Dictionary<int, Material> DBHCGKIPNFH, HashSet<int> CBNAJFFDCHA)
	{
		bool result = false;
		GDLCPKCKLIG.Clear();
		GOHOLPKCIHA(EHFKHPGKONB, PCLNDLHAMKN, PJAICFJAHNK, LIAJHOKAFPH, DBHCGKIPNFH, CBNAJFFDCHA);
		GOHOLPKCIHA(BCKNOBEDEGJ, PCLNDLHAMKN, PJAICFJAHNK, LIAJHOKAFPH, DBHCGKIPNFH, CBNAJFFDCHA);
		DIMNNOINGCA.Clear();
		foreach (int key2 in NOOKAPCDBBP.Keys)
		{
			if (!GDLCPKCKLIG.Contains(key2))
			{
				DIMNNOINGCA.Add(key2);
			}
		}
		for (int i = 0; i < DIMNNOINGCA.Count; i++)
		{
			int key = DIMNNOINGCA.get_Item(i);
			NOOKAPCDBBP.Remove(key);
			result = true;
		}
		NICAHINHIMO.Clear();
		foreach (int item2 in GDLCPKCKLIG)
		{
			NICAHINHIMO.Add(item2);
		}
		NICAHINHIMO.Sort();
		FDHAKJMAHMA.Clear();
		for (int j = 0; j < NICAHINHIMO.Count; j++)
		{
			int num = NICAHINHIMO.get_Item(j);
			if (!NOOKAPCDBBP.TryGetValue(num, out var value))
			{
				value = new GACCAKLLHJB
				{
					FKIACENIBCI = num
				};
				NOOKAPCDBBP.Add(num, value);
				result = true;
			}
			if (value.GBHHJDCNCLH != DBHCGKIPNFH.get_Item(num))
			{
				result = true;
			}
			value.GBHHJDCNCLH = DBHCGKIPNFH.get_Item(num);
			value.PHGCJHMDJDB.Clear();
			FDHAKJMAHMA.Add(value);
		}
		EEPPIGEBJHI.Clear();
		for (int k = 0; k < PCLNDLHAMKN; k++)
		{
			for (int l = 0; l < PCLNDLHAMKN; l++)
			{
				int item = k * PCLNDLHAMKN + l;
				float mDLJCPCEJCM = OMLJOLDNBOE.MDLJCPCEJCM * PCLNDLHAMKN + l;
				float jNMGEKPDOCF = OMLJOLDNBOE.JNMGEKPDOCF * PCLNDLHAMKN + k;
				bool flag = false;
				for (int m = 0; m < FDHAKJMAHMA.Count; m++)
				{
					GACCAKLLHJB gACCAKLLHJB = FDHAKJMAHMA.get_Item(m);
					if (BIAPCAGPOAA(EHFKHPGKONB, gACCAKLLHJB.FKIACENIBCI, PJAICFJAHNK, mDLJCPCEJCM, jNMGEKPDOCF, LIAJHOKAFPH) || BIAPCAGPOAA(BCKNOBEDEGJ, gACCAKLLHJB.FKIACENIBCI, PJAICFJAHNK, mDLJCPCEJCM, jNMGEKPDOCF, LIAJHOKAFPH))
					{
						gACCAKLLHJB.PHGCJHMDJDB.Add(item);
						flag = true;
					}
				}
				if (flag)
				{
					EEPPIGEBJHI.Add(item);
				}
			}
		}
		for (int n = 0; n < FDHAKJMAHMA.Count; n++)
		{
			GACCAKLLHJB gACCAKLLHJB2 = FDHAKJMAHMA.get_Item(n);
			if (!gACCAKLLHJB2.CGNLLOMBNLC.SetEquals(gACCAKLLHJB2.PHGCJHMDJDB))
			{
				result = true;
			}
			gACCAKLLHJB2.CGNLLOMBNLC.Clear();
			gACCAKLLHJB2.CGNLLOMBNLC.UnionWith(gACCAKLLHJB2.PHGCJHMDJDB);
		}
		if (CGNLLOMBNLC.Count != EEPPIGEBJHI.Count)
		{
			result = true;
		}
		else
		{
			for (int num2 = 0; num2 < CGNLLOMBNLC.Count; num2++)
			{
				if (CGNLLOMBNLC.get_Item(num2) != EEPPIGEBJHI.get_Item(num2))
				{
					result = true;
				}
			}
		}
		CGNLLOMBNLC.Clear();
		CGNLLOMBNLC.AddRange(EEPPIGEBJHI);
		DGCPMMBAIHC.Clear();
		DGCPMMBAIHC.AddRange(FDHAKJMAHMA);
		return result;
	}

	public void JHJIKENAMHC(float HEHGOKEBIPF, Material DJDGHDMHOHD = null)
	{
		for (int i = 0; i < FDHAKJMAHMA.Count; i++)
		{
			if (DJDGHDMHOHD != null && FDHAKJMAHMA.get_Item(i).GBHHJDCNCLH != DJDGHDMHOHD)
			{
				continue;
			}
			HDMKNBDJLEA aNABEILDJNP = FDHAKJMAHMA.get_Item(i).ANABEILDJNP;
			KAOCBMLNOLJ.Clear();
			if (aNABEILDJNP == null)
			{
				KHGBLHKHELF.SetPropertyBlock(null, i);
				continue;
			}
			Texture2D texture2D = aNABEILDJNP.IOLKFCPJKBE;
			if (texture2D != null)
			{
				KAOCBMLNOLJ.SetTexture(LLGABPAINAO, texture2D);
				KAOCBMLNOLJ.SetVector(NIBJFNHEKHG, new Vector4(1f / (float)texture2D.width, 1f / (float)texture2D.height, texture2D.width, texture2D.height));
			}
			KAOCBMLNOLJ.SetFloat(FIFIDGCKBPK, FDHAKJMAHMA.get_Item(i).MKNAHOPCDLL.x);
			KAOCBMLNOLJ.SetFloat(GOKGHAKGDOI, FDHAKJMAHMA.get_Item(i).MKNAHOPCDLL.y);
			KAOCBMLNOLJ.SetVector(HABHLKCKCMH, new Vector4(aNABEILDJNP.HOHILKCMJKE / Mathf.Max(0.0001f, aNABEILDJNP.OFEPNCOODLA), aNABEILDJNP.KAAKMIPNOMO, aNABEILDJNP.OCPEBBECCNE ? 1f : 0f, aNABEILDJNP.OFEPNCOODLA));
			KAOCBMLNOLJ.SetVector(KIHMAIEFILC, aNABEILDJNP.AKFJJPOBKKG.KKFOBHAFBCN(IINKKMDOANA));
			KAOCBMLNOLJ.SetVector(BMFMMMCCPNE, new Vector4((float)((double)aNABEILDJNP.AKFJJPOBKKG.FGCMPAFPBJP * aNABEILDJNP.AKFJJPOBKKG.BIOCKGJNEOP), (float)((double)aNABEILDJNP.AKFJJPOBKKG.KLCPEBDGJAM * aNABEILDJNP.AKFJJPOBKKG.BIOCKGJNEOP), 2f, aNABEILDJNP.HPCGEEKDIEM ? 1f : 0f));
			KAOCBMLNOLJ.SetFloat(FPNLOKAAJJK, Mathf.Clamp01(HEHGOKEBIPF));
			KHGBLHKHELF.SetPropertyBlock(KAOCBMLNOLJ, i);
		}
	}

	private static void BMNCBEBPAPO<T>(List<T> JPFCMHEDDEJ, int CCFNJIAIHMB, T ILCDJPJKMIA)
	{
		if (JPFCMHEDDEJ.Capacity < CCFNJIAIHMB)
		{
			JPFCMHEDDEJ.Capacity = CCFNJIAIHMB;
		}
		while (JPFCMHEDDEJ.Count < CCFNJIAIHMB)
		{
			JPFCMHEDDEJ.Add(ILCDJPJKMIA);
		}
		if (JPFCMHEDDEJ.Count > CCFNJIAIHMB)
		{
			JPFCMHEDDEJ.RemoveRange(CCFNJIAIHMB, JPFCMHEDDEJ.Count - CCFNJIAIHMB);
		}
	}

	private void GOHOLPKCIHA(IList<GroundAlignedGridCircleData> PIFOJEPECGA, int PCLNDLHAMKN, OKINAGCOKEO PJAICFJAHNK, float LIAJHOKAFPH, Dictionary<int, Material> DBHCGKIPNFH, HashSet<int> CBNAJFFDCHA)
	{
		for (int i = 0; i < PIFOJEPECGA.Count; i++)
		{
			GroundAlignedGridCircleData lJCDACMECBD = PIFOJEPECGA.get_Item(i);
			if (LKMDGFLPPJO.IBMBAPFDFGC(lJCDACMECBD, OMLJOLDNBOE, PJAICFJAHNK, PCLNDLHAMKN, LIAJHOKAFPH))
			{
				if (!DBHCGKIPNFH.TryGetValue(lJCDACMECBD.materialId, out var value) || value == null)
				{
					CBNAJFFDCHA.Add(lJCDACMECBD.materialId);
				}
				else
				{
					GDLCPKCKLIG.Add(lJCDACMECBD.materialId);
				}
			}
		}
	}

	public void DCKDCGLLICL(int OJAAAOJMKJA)
	{
		BMNCBEBPAPO(JDEPPHKMMHG, OJAAAOJMKJA, Vector3.zero);
		BMNCBEBPAPO(DKGKLLCCGJF, OJAAAOJMKJA, Vector2.zero);
		BMNCBEBPAPO(FCCBAOGFLFI, OJAAAOJMKJA, new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
	}

	public void GCOIBHGFMOC()
	{
		NOOKAPCDBBP.Clear();
		FDHAKJMAHMA.Clear();
		DGCPMMBAIHC.Clear();
		if (FJFJAOFCPHN != null && FJFJAOFCPHN.sharedMesh == GFODHDLNLKL)
		{
			FJFJAOFCPHN.sharedMesh = null;
		}
		if (GFODHDLNLKL != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(GFODHDLNLKL);
			}
			else
			{
				Object.DestroyImmediate(GFODHDLNLKL);
			}
		}
		if (PGLNIOHBLLE != null)
		{
			if (Application.isPlaying)
			{
				Object.Destroy(PGLNIOHBLLE);
			}
			else
			{
				Object.DestroyImmediate(PGLNIOHBLLE);
			}
		}
	}

	public Vector2Int KKIAMDKCEGG(int LIIAEDJDEMG, int PCLNDLHAMKN)
	{
		int num = CGNLLOMBNLC.get_Item(LIIAEDJDEMG);
		return new Vector2Int(OMLJOLDNBOE.MDLJCPCEJCM * PCLNDLHAMKN + num % PCLNDLHAMKN, OMLJOLDNBOE.JNMGEKPDOCF * PCLNDLHAMKN + num / PCLNDLHAMKN);
	}

	public PAGPEGGKCKL(Transform NMMILDIJDLE, MPLNILCIGMA JJHIEGJDPCP, bool ABNNCEIBMHB = false)
	{
		OMLJOLDNBOE = JJHIEGJDPCP;
		PGLNIOHBLLE = new GameObject("GroundAlignedGridChunk " + JJHIEGJDPCP);
		PGLNIOHBLLE.SetActive(!ABNNCEIBMHB);
		try
		{
			PGLNIOHBLLE.hideFlags = HideFlags.DontSave;
			PGLNIOHBLLE.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
			PGLNIOHBLLE.transform.localPosition = Vector3.zero;
			PGLNIOHBLLE.transform.localRotation = Quaternion.identity;
			PGLNIOHBLLE.transform.localScale = Vector3.one;
			FJFJAOFCPHN = PGLNIOHBLLE.AddComponent<MeshFilter>();
			KHGBLHKHELF = PGLNIOHBLLE.AddComponent<MeshRenderer>();
			KHGBLHKHELF.shadowCastingMode = ShadowCastingMode.Off;
			KHGBLHKHELF.receiveShadows = false;
			KHGBLHKHELF.lightProbeUsage = LightProbeUsage.Off;
			KHGBLHKHELF.reflectionProbeUsage = ReflectionProbeUsage.Off;
			GFODHDLNLKL = new Mesh();
			GFODHDLNLKL.name = string.Concat("GroundAlignedGridChunk ", JJHIEGJDPCP, " Runtime Mesh");
			GFODHDLNLKL.hideFlags = HideFlags.HideAndDontSave;
			GFODHDLNLKL.MarkDynamic();
			FJFJAOFCPHN.sharedMesh = GFODHDLNLKL;
		}
		catch
		{
			GCOIBHGFMOC();
			throw;
		}
	}

	private static bool BIAPCAGPOAA(IList<GroundAlignedGridCircleData> PIFOJEPECGA, int FKIACENIBCI, OKINAGCOKEO PJAICFJAHNK, float MDLJCPCEJCM, float JNMGEKPDOCF, float LIAJHOKAFPH)
	{
		for (int i = 0; i < PIFOJEPECGA.Count; i++)
		{
			GroundAlignedGridCircleData lJCDACMECBD = PIFOJEPECGA.get_Item(i);
			if (lJCDACMECBD.materialId == FKIACENIBCI && LKMDGFLPPJO.IKFMELHJMKH(lJCDACMECBD, PJAICFJAHNK, MDLJCPCEJCM - 0.5f, JNMGEKPDOCF - 0.5f, MDLJCPCEJCM + 0.5f, JNMGEKPDOCF + 0.5f, LIAJHOKAFPH))
			{
				return true;
			}
		}
		return false;
	}
}
