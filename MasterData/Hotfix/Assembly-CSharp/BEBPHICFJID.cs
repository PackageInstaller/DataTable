using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DynamicWorld;
using LogEngine;
using UnityEngine;

public class BEBPHICFJID : global::LMAEDPLEHJG<LEPEPFJPPPL, DarkTarkovWorldSubSceneParams>, global::FOKFJENHPAN<DarkTarkovWorldSubSceneParams>, IEnumerable<IKNOCIGCPDI>, IEnumerable
{
	private Dictionary<int, JFODGLLGNEO> ONLBAGFGBOD = new Dictionary<int, JFODGLLGNEO>();

	private Dictionary<uint, IKNOCIGCPDI> AJACKKOMKNH = new Dictionary<uint, IKNOCIGCPDI>();

	private Bounds DPMMGFPJHGF;

	private uint AMKJBKKBJCD;

	private Vector3 DILNEBDMFNM;

	private Dictionary<int, List<HIIFAJBJAPE>> NHHNHHKFBKH = new Dictionary<int, List<HIIFAJBJAPE>>();

	private Dictionary<int, List<HIIFAJBJAPE>> FAECNPLDMFE = new Dictionary<int, List<HIIFAJBJAPE>>();

	private List<AFPAEKCGDLA> ALJIKFFGBPI = new List<AFPAEKCGDLA>();

	public bool IEAPFODOKHA;

	private float KBJNOMMPKKA = 1225f;

	public const float MFHOMGAKDOD = 35f;

	private const float ACNGDOKKBCF = 1f;

	private static readonly float[] NHLJFCJCDJE = new float[4] { 32f, 64f, 128f, 256f };

	protected override global::FOKFJENHPAN<DarkTarkovWorldSubSceneParams> HICAIJLGHEP => this;

	public event Action<float> KLBCMLBEECL;

	private void LFPEABFONNM(Vector3 OGLFKDNGCMG)
	{
		foreach (List<HIIFAJBJAPE> value2 in NHHNHHKFBKH.Values)
		{
			value2.Clear();
		}
		for (int num = NHLJFCJCDJE.Length - 1; num >= 0; num--)
		{
			JFODGLLGNEO jFODGLLGNEO = ONLBAGFGBOD.get_Item(num);
			long key = jFODGLLGNEO.MOHODOBNACA(OGLFKDNGCMG, out var _);
			if (jFODGLLGNEO.DGFKPLFDKBP.TryGetValue(key, out var value))
			{
				NHHNHHKFBKH.get_Item(num).Add(value);
			}
		}
	}

	protected override bool JGHJELEKCBD(Vector3 OGLFKDNGCMG, IKNOCIGCPDI OEOKDLCHBEC)
	{
		Bounds bounds = OEOKDLCHBEC.AJCECMHHPDG.bounds;
		OGLFKDNGCMG.y = bounds.center.y;
		bounds.center += OEOKDLCHBEC.NGGJIPMKALB;
		if (!bounds.Contains(OGLFKDNGCMG))
		{
			return bounds.SqrDistance(OGLFKDNGCMG) < KBJNOMMPKKA;
		}
		return true;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private Vector3 HNGMNJAEIEH()
	{
		return DMAIBPDOCDD.FFKGBEPHKJP.HGIKCDLBACE;
	}

	private void LCHEIBOFNMP(AFPAEKCGDLA GJJGFHGGOGN = null)
	{
		Vector3 oGLFKDNGCMG = HNGMNJAEIEH();
		foreach (KeyValuePair<int, List<HIIFAJBJAPE>> item in NHHNHHKFBKH)
		{
			int key = item.Key;
			foreach (HIIFAJBJAPE item2 in item.Value)
			{
				if (!FAECNPLDMFE.get_Item(key).Contains(item2))
				{
					FAECNPLDMFE.get_Item(key).Add(item2);
				}
				foreach (IKNOCIGCPDI item3 in item2.FMKMFPKDJBJ)
				{
					if (ELKMOPIACNN(item3, key, oGLFKDNGCMG) && GJJGFHGGOGN != null && !GJJGFHGGOGN.GCMBFEMJNCI)
					{
						GJJGFHGGOGN.AMBJBFEAEEN(item3.IHCHOJFOAAJ);
					}
				}
			}
		}
		GJJGFHGGOGN?.LNKGGAMBIDN();
	}

	private HIIFAJBJAPE CGIFCIODLGL(Vector3 OPADFCOKLIM, int DBCJOJGIAGB, bool OAPGLONEPEF = true)
	{
		JFODGLLGNEO jFODGLLGNEO = ONLBAGFGBOD.get_Item(DBCJOJGIAGB);
		long num = jFODGLLGNEO.MOHODOBNACA(OPADFCOKLIM, out var EBPKEEHAMOP);
		if (!jFODGLLGNEO.DGFKPLFDKBP.TryGetValue(num, out var value) & OAPGLONEPEF)
		{
			value = new HIIFAJBJAPE
			{
				MBGNAOPMGKG = EBPKEEHAMOP.y,
				EDKFLBJHOEB = EBPKEEHAMOP.x,
				JJHIEGJDPCP = num,
				DBCJOJGIAGB = DBCJOJGIAGB,
				MICLJJNHJEA = jFODGLLGNEO.MICLJJNHJEA
			};
			jFODGLLGNEO.DGFKPLFDKBP.Add(num, value);
		}
		return value;
	}

	private void GCJADGGHAKP(Vector3 OGLFKDNGCMG, bool KMOJCCAMPMI = false)
	{
		if (!KMOJCCAMPMI)
		{
			foreach (List<HIIFAJBJAPE> value2 in NHHNHHKFBKH.Values)
			{
				value2.Clear();
			}
		}
		for (int num = NHLJFCJCDJE.Length - 1; num >= 0; num--)
		{
			JFODGLLGNEO jFODGLLGNEO = ONLBAGFGBOD.get_Item(num);
			jFODGLLGNEO.MOHODOBNACA(OGLFKDNGCMG, out var EBPKEEHAMOP);
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					long key = JFODGLLGNEO.HHJCIPNBEAK(EBPKEEHAMOP.x + i, EBPKEEHAMOP.y + j);
					if (jFODGLLGNEO.DGFKPLFDKBP.TryGetValue(key, out var value))
					{
						NHHNHHKFBKH.get_Item(num).Add(value);
					}
				}
			}
		}
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!HBEMINHNHFF || !APIGPEMABDD || !IEAPFODOKHA)
		{
			return;
		}
		PPHKFHFJGHE += Time.deltaTime;
		if (PPHKFHFJGHE > 0.2f)
		{
			Vector3 vector = HNGMNJAEIEH();
			if (DILNEBDMFNM != vector)
			{
				GCJADGGHAKP(vector);
				LCHEIBOFNMP();
			}
			APFHKNALDKG();
			DILNEBDMFNM = vector;
			PPHKFHFJGHE = 0f;
		}
	}

	private int CAECBNLNHBG(float EGCBILIKMHE)
	{
		int result = 0;
		for (int i = 0; i < NHLJFCJCDJE.Length && EGCBILIKMHE > NHLJFCJCDJE[i]; i++)
		{
			result = i;
		}
		return result;
	}

	protected override void BHKGNAJANCA()
	{
		base.BHKGNAJANCA();
		AFPAEKCGDLA aFPAEKCGDLA = new AFPAEKCGDLA();
		aFPAEKCGDLA.FKPEAMADKAH += (float DEFOAMHMDLH) =>
		{
			KLBCMLBEECL?.Invoke(DEFOAMHMDLH);
		};
		aFPAEKCGDLA.MGLGINFNNFJ += () =>
		{
			IEAPFODOKHA = true;
		};
		LFPEABFONNM(HNGMNJAEIEH());
		LCHEIBOFNMP(aFPAEKCGDLA);
		ALJIKFFGBPI.Add(aFPAEKCGDLA);
	}

	private static void HFLBMCOBGKE(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (DFBFPIPEODI.IIIIEDEGGIB && OEOKDLCHBEC != null && !(OEOKDLCHBEC.BJNGHCLFJAL == null))
		{
			DFBFPIPEODI.IMEHFOJFKKB.NOBEMFBPKKH(OEOKDLCHBEC.BJNGHCLFJAL);
		}
	}

	public IEnumerator<IKNOCIGCPDI> GetEnumerator()
	{
		return AJACKKOMKNH.Values.GetEnumerator();
	}

	protected override void NKNEIOMHCII(LEPEPFJPPPL EABKAOABJKM)
	{
		base.NKNEIOMHCII(EABKAOABJKM);
		IEAPFODOKHA = false;
		DILNEBDMFNM = Vector3.negativeInfinity;
		NMNCAAENCJI(1f);
		CMIEALJIIDI(IMBDBDFDNLH: true);
	}

	protected override void NFLHANJNNDP(IKNOCIGCPDI OEOKDLCHBEC)
	{
		HFLBMCOBGKE(OEOKDLCHBEC);
	}

	[CompilerGenerated]
	private void LBDCEEPADHL(float DEFOAMHMDLH)
	{
		KLBCMLBEECL?.Invoke(DEFOAMHMDLH);
	}

	[CompilerGenerated]
	private void BHLBCMILEFF()
	{
		IEAPFODOKHA = true;
	}

	public void PGMKHNAPILE(DarkTarkovWorldSubSceneParams GHOJPMBOCMK, DynamicWorldSubSceneData FJFKMLFMALG)
	{
		DynamicWorldSceneObject[] sceneObjects = FJFKMLFMALG.sceneObjects;
		foreach (DynamicWorldSceneObject dynamicWorldSceneObject in sceneObjects)
		{
			if (dynamicWorldSceneObject.resourceType != EIAOKMNMOJK.ArtNode)
			{
				string hierarchyPath = dynamicWorldSceneObject.hierarchyPath;
				uint num = AMKJBKKBJCD++;
				IKNOCIGCPDI iKNOCIGCPDI = new IKNOCIGCPDI
				{
					IHCHOJFOAAJ = num,
					AJCECMHHPDG = dynamicWorldSceneObject,
					FMFEGLDFNON = dynamicWorldSceneObject.resourceType,
					NGGJIPMKALB = Vector3.zero,
					OJKFOHJMEOJ = Vector2Int.zero,
					PKCDOAMKGCI = hierarchyPath,
					NDMBLPNMNBL = 0
				};
				AJACKKOMKNH.set_Item(num, iKNOCIGCPDI);
				int dBCJOJGIAGB = CAECBNLNHBG(dynamicWorldSceneObject.loadingDistance);
				Vector3 vector = iKNOCIGCPDI.AJCECMHHPDG.position + iKNOCIGCPDI.NGGJIPMKALB;
				HIIFAJBJAPE hIIFAJBJAPE = CGIFCIODLGL(vector, dBCJOJGIAGB);
				if (hIIFAJBJAPE != null)
				{
					hIIFAJBJAPE.FMKMFPKDJBJ.Add(iKNOCIGCPDI);
				}
				else
				{
					LoggerHelper.Error($"[DarkTarkovWorld] Could not find chunk for object: {dynamicWorldSceneObject.name} pos:{vector} loadingDistance:{dynamicWorldSceneObject.loadingDistance}");
				}
			}
		}
	}

	public bool EDDLDJKCKNA(uint IHCHOJFOAAJ, out IKNOCIGCPDI OEOKDLCHBEC)
	{
		return AJACKKOMKNH.TryGetValue(IHCHOJFOAAJ, out OEOKDLCHBEC);
	}

	private void APFHKNALDKG()
	{
		foreach (KeyValuePair<int, List<HIIFAJBJAPE>> item in FAECNPLDMFE)
		{
			int key = item.Key;
			List<HIIFAJBJAPE> value = item.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				HIIFAJBJAPE hIIFAJBJAPE = value.get_Item(num);
				if (!NHHNHHKFBKH.get_Item(key).Contains(hIIFAJBJAPE))
				{
					foreach (IKNOCIGCPDI item2 in hIIFAJBJAPE.FMKMFPKDJBJ)
					{
						GHHCLDDNJHG(item2);
					}
					value.RemoveAt(num);
				}
			}
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		IEAPFODOKHA = false;
		AMKJBKKBJCD = 0u;
		ONLBAGFGBOD.Clear();
		AJACKKOMKNH.Clear();
		NHHNHHKFBKH.Clear();
		FAECNPLDMFE.Clear();
		ALJIKFFGBPI.Clear();
		KLBCMLBEECL = null;
		CMIEALJIIDI(IMBDBDFDNLH: false);
	}

	public static void CMIEALJIIDI(bool IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH)
		{
			KCAFHPALHMG();
		}
		else if (DFBFPIPEODI.IIIIEDEGGIB)
		{
			DFBFPIPEODI.FKBEHNIDJED("DynamicWorld");
		}
	}

	private static void KCAFHPALHMG()
	{
		if (!DFBFPIPEODI.IIIIEDEGGIB)
		{
			int num = LayerMask.NameToLayer("TinyObjectsCulling");
			int num2 = LayerMask.NameToLayer("TransparentEnvironment");
			if (num < 0 || num2 < 0)
			{
				LoggerHelper.Error("[DarkTarkovWorld] Missing TinyObjectsCulling or TransparentEnvironment layer.");
				return;
			}
			LayerMask gFDENMIGMOJ = (1 << num) | (1 << num2);
			DFBFPIPEODI.NPDMGKJOMDO(new DFBFPIPEODI.GGCJKDIOJPN
			{
				GFDENMIGMOJ = gFDENMIGMOJ,
				OMLALAAODEJ = num,
				MEMNBOEEDNJ = num2,
				JKMAGDFHKPD = true
			}, CMLPPHMFEGD: false);
		}
	}

	private static void LIHHHGNNBJG(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (DFBFPIPEODI.IIIIEDEGGIB && OEOKDLCHBEC != null && !(OEOKDLCHBEC.BJNGHCLFJAL == null))
		{
			DFBFPIPEODI.IMEHFOJFKKB.BDEIDCJCJFL(OEOKDLCHBEC.BJNGHCLFJAL);
		}
	}

	protected override void DMDIHDFOCLC(IKNOCIGCPDI OEOKDLCHBEC)
	{
		for (int num = ALJIKFFGBPI.Count - 1; num >= 0; num--)
		{
			AFPAEKCGDLA aFPAEKCGDLA = ALJIKFFGBPI.get_Item(num);
			if (!aFPAEKCGDLA.GCMBFEMJNCI)
			{
				ALJIKFFGBPI.RemoveAt(num);
			}
			else
			{
				aFPAEKCGDLA.OBFLKFBICKD(OEOKDLCHBEC.IHCHOJFOAAJ);
			}
		}
		LIHHHGNNBJG(OEOKDLCHBEC);
	}

	protected override void OJKCPAMCIAD()
	{
		ABGJACMKEDG = new Queue<HKCJGGPOCBM>[NHLJFCJCDJE.Length];
		for (int i = 0; i < ABGJACMKEDG.Length; i++)
		{
			ABGJACMKEDG[i] = new Queue<HKCJGGPOCBM>();
			ONLBAGFGBOD.Add(i, new JFODGLLGNEO
			{
				ACEDCBDGEDK = Vector3.zero,
				MICLJJNHJEA = NHLJFCJCDJE[i]
			});
			NHHNHHKFBKH.Add(i, new List<HIIFAJBJAPE>());
			FAECNPLDMFE.Add(i, new List<HIIFAJBJAPE>());
		}
	}
}
