using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

public class JCDMCOJAJFD
{
	private struct JDHAGCBPGPL
	{
		public int JFDBEBMJNEE;

		public int GCJPMPHCKAN;

		public GameObject IMBDBDFDNLH;

		public bool JFNADHIMIBF;

		public bool JDBLKCFPMCG;
	}

	private static readonly Vector3 EGOKALFEFMA = Vector3.one * -10000f;

	[CompilerGenerated]
	private string NDEICANDKON__BackingField;

	[CompilerGenerated]
	private MKKAIGKJIDE DINAIPHKCCD__BackingField = OACGHGDNCAI.IMEHFOJFKKB;

	private bool LOPIAIPFIMD;

	private bool CFACBHFGIJJ;

	[CompilerGenerated]
	private float PIFIHEJGNDP__BackingField;

	[CompilerGenerated]
	private float MDLPDDKCNHJ__BackingField;

	private UnityEngine.Object PDPDNNHGBML;

	private JDHAGCBPGPL[] KCCDGCABEEO;

	private int CCFNJIAIHMB;

	private int OOFIGOGDLMG = -1;

	private int JOMILCNBNGF;

	private int ACFGBCKHFKL;

	private Transform DAFGKDADOIJ;

	public string BELCOBHJFPH
	{
		[CompilerGenerated]
		get
		{
			return NDEICANDKON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NDEICANDKON__BackingField = value;
		}
	}

	public MKKAIGKJIDE IGIDACAHJMJ
	{
		[CompilerGenerated]
		get
		{
			return DINAIPHKCCD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DINAIPHKCCD__BackingField = value;
		}
	}

	public float BOCDIHLNFPN
	{
		[CompilerGenerated]
		get
		{
			return PIFIHEJGNDP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIFIHEJGNDP__BackingField = value;
		}
	}

	public float AFNBNMOOFDC
	{
		[CompilerGenerated]
		get
		{
			return MDLPDDKCNHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDLPDDKCNHJ__BackingField = value;
		}
	}

	public int MNMOLEJFLEP => JOMILCNBNGF;

	public int IMFMKLGPHBM => CCFNJIAIHMB - ACFGBCKHFKL;

	private GameObject LDPMAPGPJOA(out bool JDBLKCFPMCG)
	{
		int oOFIGOGDLMG = OOFIGOGDLMG;
		GameObject iMBDBDFDNLH = KCCDGCABEEO[oOFIGOGDLMG].IMBDBDFDNLH;
		JDBLKCFPMCG = KCCDGCABEEO[oOFIGOGDLMG].JDBLKCFPMCG;
		OOFIGOGDLMG = KCCDGCABEEO[oOFIGOGDLMG].GCJPMPHCKAN;
		KCCDGCABEEO[oOFIGOGDLMG].GCJPMPHCKAN = -1;
		KCCDGCABEEO[oOFIGOGDLMG].JFNADHIMIBF = false;
		KCCDGCABEEO[oOFIGOGDLMG].JDBLKCFPMCG = false;
		return iMBDBDFDNLH;
	}

	public async Task<GameObject> AJOPPGHIJDH(Transform NMMILDIJDLE = null, Action<FPMAOCPFJND> ABLNPFIBLNL = null, MDCBNMIPCGE NDADPNBIFNF = null)
	{
		FPMAOCPFJND assetResult = new FPMAOCPFJND
		{
			LJOKKHADJFE = BELCOBHJFPH
		};
		HFFOCKODFLO budget = null;
		KGPAILJOAEP grant = default;
		long spawnStartTicks = 0L;
		if (!BBKEMIEGMAM())
		{
			if (PDPDNNHGBML == null)
			{
				PDPDNNHGBML = await DMAIBPDOCDD.OMONKOHHOCG.GAJCAICABIB<GameObject>(BELCOBHJFPH);
			}
			if (PDPDNNHGBML == null)
			{
				return null;
			}
			if (NDADPNBIFNF != null)
			{
				budget = DMAIBPDOCDD.JPOHKHIBACO?.LNJDMGMKCOC;
				if (budget != null && !budget.GDKBMGLFBFH())
				{
					grant = await budget.KGCAKNEOCGF(NDADPNBIFNF);
					if (!grant.FININNHNFAE || LOPIAIPFIMD || PDPDNNHGBML == null)
					{
						return null;
					}
				}
			}
		}
		GameObject gameObject;
		bool flag;
		if (!BBKEMIEGMAM())
		{
			if (budget != null)
			{
				spawnStartTicks = Stopwatch.GetTimestamp();
			}
			gameObject = (GameObject)UnityEngine.Object.Instantiate(PDPDNNHGBML);
			assetResult.NKLKCJCOOIE = false;
			NICOODOPPPN(gameObject);
			CFACBHFGIJJ = true;
			flag = true;
		}
		else
		{
			gameObject = LDPMAPGPJOA(out var JDBLKCFPMCG);
			assetResult.NKLKCJCOOIE = !JDBLKCFPMCG;
			flag = JDBLKCFPMCG;
		}
		if (CFACBHFGIJJ)
		{
			gameObject.transform.SetParent((NMMILDIJDLE == null) ? DAFGKDADOIJ : NMMILDIJDLE);
			gameObject.SetActive(value: true);
		}
		assetResult.GMBKEIFHFIC = gameObject;
		if (flag)
		{
			ABLNPFIBLNL?.Invoke(assetResult);
		}
		if (spawnStartTicks != 0L)
		{
			double lIFNBJPLCHJ = (double)(Stopwatch.GetTimestamp() - spawnStartTicks) * 1000.0 / (double)Stopwatch.Frequency;
			budget.GHBMOGLGNPK(lIFNBJPLCHJ, grant);
		}
		else if (grant.FININNHNFAE)
		{
			budget.KNGGCNGJEIK(grant);
		}
		AFNBNMOOFDC = Time.realtimeSinceStartup;
		JOMILCNBNGF++;
		return gameObject;
	}

	private bool IHIFIEOEIID(GameObject BPNAMLNEDMJ, bool JDBLKCFPMCG = false)
	{
		if (!BPNAMLNEDMJ)
		{
			return false;
		}
		int num = CLCMOLEKILJ(BPNAMLNEDMJ);
		if (num < 0)
		{
			num = NICOODOPPPN(BPNAMLNEDMJ);
		}
		if (KCCDGCABEEO[num].JFNADHIMIBF)
		{
			return false;
		}
		KCCDGCABEEO[num].GCJPMPHCKAN = OOFIGOGDLMG;
		KCCDGCABEEO[num].JFNADHIMIBF = true;
		KCCDGCABEEO[num].JDBLKCFPMCG = JDBLKCFPMCG;
		OOFIGOGDLMG = num;
		BPNAMLNEDMJ.transform.SetParent(DAFGKDADOIJ);
		BPNAMLNEDMJ.transform.position = EGOKALFEFMA;
		BPNAMLNEDMJ.SetActive(value: false);
		return true;
	}

	private int NICOODOPPPN(GameObject BPNAMLNEDMJ)
	{
		if (CCFNJIAIHMB == KCCDGCABEEO.Length)
		{
			BMNCBEBPAPO(CCFNJIAIHMB + 10);
		}
		JDHAGCBPGPL jDHAGCBPGPL = new JDHAGCBPGPL
		{
			GCJPMPHCKAN = -1,
			JFDBEBMJNEE = CCFNJIAIHMB,
			IMBDBDFDNLH = BPNAMLNEDMJ,
			JFNADHIMIBF = false
		};
		KCCDGCABEEO[CCFNJIAIHMB] = jDHAGCBPGPL;
		CCFNJIAIHMB++;
		return CCFNJIAIHMB - 1;
	}

	public List<UnityEngine.Object> DMIKPLHCABK()
	{
		List<UnityEngine.Object> list = null;
		GameObject gameObject = MLNAGJPOHBA();
		if (gameObject == null)
		{
			return list;
		}
		RoleMeshRes component = gameObject.GetComponent<RoleMeshRes>();
		if (component != null)
		{
			list = new List<UnityEngine.Object>();
			List<Mesh> list2 = component.IPCFGKPIEJB();
			for (int i = 0; i < list2.Count; i++)
			{
				Mesh mesh = list2.get_Item(i);
				if (mesh == null)
				{
					ICGIBJMKKJL.HCACLDKOOCC($"{BELCOBHJFPH}中RoleMeshRes第{i}个mesh为空");
				}
				else if (!list.Contains(mesh))
				{
					list.Add(mesh);
				}
			}
		}
		WeaponMeshRes[] componentsInChildren = gameObject.GetComponentsInChildren<WeaponMeshRes>();
		if (componentsInChildren != null)
		{
			if (list == null)
			{
				list = new List<UnityEngine.Object>();
			}
			WeaponMeshRes[] array = componentsInChildren;
			for (int j = 0; j < array.Length; j++)
			{
				List<Mesh> list3 = array[j].IPCFGKPIEJB();
				for (int k = 0; k < list3.Count; k++)
				{
					Mesh mesh2 = list3.get_Item(k);
					if (mesh2 == null)
					{
						ICGIBJMKKJL.HCACLDKOOCC($"{BELCOBHJFPH}中WeaponMeshRes第{k}个mesh为空");
					}
					else if (!list.Contains(mesh2))
					{
						list.Add(mesh2);
					}
				}
			}
		}
		return list;
	}

	public bool DPABEEANCKM(GameObject BPNAMLNEDMJ)
	{
		int num = CLCMOLEKILJ(BPNAMLNEDMJ);
		if (num < 0)
		{
			return false;
		}
		KCCDGCABEEO[num].GCJPMPHCKAN = -1;
		KCCDGCABEEO[num].IMBDBDFDNLH = null;
		KCCDGCABEEO[num].JFNADHIMIBF = false;
		JOMILCNBNGF--;
		ACFGBCKHFKL++;
		return true;
	}

	public void GCOIBHGFMOC()
	{
		if (JOMILCNBNGF > 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Pool] 释放池时仍有借出实例 path={BELCOBHJFPH} total={IMFMKLGPHBM} use={JOMILCNBNGF}\n{Environment.StackTrace}");
		}
		else
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Resource);
		}
		for (int num = CCFNJIAIHMB - 1; num >= 0; num--)
		{
			JDHAGCBPGPL jDHAGCBPGPL = KCCDGCABEEO[num];
			if (!(null == jDHAGCBPGPL.IMBDBDFDNLH))
			{
				KCCDGCABEEO[num].GCJPMPHCKAN = -1;
				KCCDGCABEEO[num].IMBDBDFDNLH = null;
				KCCDGCABEEO[num].JFNADHIMIBF = false;
				UnityEngine.Object.Destroy(jDHAGCBPGPL.IMBDBDFDNLH);
			}
		}
		PDPDNNHGBML = null;
		DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP(BELCOBHJFPH);
		PDPDNNHGBML = null;
		JOMILCNBNGF = 0;
		ACFGBCKHFKL = 0;
		OOFIGOGDLMG = -1;
		CFACBHFGIJJ = false;
		CCFNJIAIHMB = 0;
		LOPIAIPFIMD = true;
	}

	public GameObject JCOAMEFCCJG(Transform NMMILDIJDLE = null, Action<FPMAOCPFJND> ABLNPFIBLNL = null)
	{
		GameObject gameObject = null;
		bool flag = false;
		FPMAOCPFJND obj = new FPMAOCPFJND
		{
			LJOKKHADJFE = BELCOBHJFPH
		};
		if (!BBKEMIEGMAM())
		{
			obj.NKLKCJCOOIE = false;
			if (PDPDNNHGBML == null)
			{
				PDPDNNHGBML = DMAIBPDOCDD.OMONKOHHOCG.EOOJPPCBNLE<GameObject>(BELCOBHJFPH);
			}
			if (PDPDNNHGBML == null)
			{
				return null;
			}
			gameObject = (GameObject)UnityEngine.Object.Instantiate(PDPDNNHGBML);
			NICOODOPPPN(gameObject);
			CFACBHFGIJJ = true;
			flag = true;
		}
		else
		{
			gameObject = LDPMAPGPJOA(out var JDBLKCFPMCG);
			obj.NKLKCJCOOIE = !JDBLKCFPMCG;
			flag = JDBLKCFPMCG;
		}
		if (CFACBHFGIJJ)
		{
			gameObject.transform.SetParent((NMMILDIJDLE == null) ? CBCLCGLIMIH.MEEDMDMIPFM : NMMILDIJDLE);
			gameObject.SetActive(value: true);
		}
		obj.GMBKEIFHFIC = gameObject;
		if (flag)
		{
			ABLNPFIBLNL?.Invoke(obj);
		}
		AFNBNMOOFDC = Time.realtimeSinceStartup;
		JOMILCNBNGF++;
		return gameObject;
	}

	public void OLBIPIIPIOE(int CKOJMDAONBB, int NNCCABNHDEN, Action<FPMAOCPFJND> MHPLHBABBFE = null)
	{
		while (CKOJMDAONBB > 0)
		{
			CDDHJPFKIEC(NNCCABNHDEN, MHPLHBABBFE);
			CKOJMDAONBB--;
		}
	}

	public bool ACICCCDGLIF()
	{
		return OOFIGOGDLMG < 0;
	}

	private int CLCMOLEKILJ(GameObject BPNAMLNEDMJ)
	{
		if (null == BPNAMLNEDMJ)
		{
			return -1;
		}
		JDHAGCBPGPL[] kCCDGCABEEO = KCCDGCABEEO;
		for (int i = 0; i < kCCDGCABEEO.Length; i++)
		{
			JDHAGCBPGPL jDHAGCBPGPL = kCCDGCABEEO[i];
			if (BPNAMLNEDMJ.Equals(jDHAGCBPGPL.IMBDBDFDNLH))
			{
				return jDHAGCBPGPL.JFDBEBMJNEE;
			}
		}
		return -1;
	}

	private void BMNCBEBPAPO(int MGIOHKEDDLC)
	{
		JDHAGCBPGPL[] array = new JDHAGCBPGPL[MGIOHKEDDLC];
		Array.Copy(KCCDGCABEEO, 0, array, 0, CCFNJIAIHMB);
		KCCDGCABEEO = array;
	}

	public void GFDBFLGJDLA(MKKAIGKJIDE AKPCOGEBAEI)
	{
		if (AKPCOGEBAEI != null)
		{
			IGIDACAHJMJ = AKPCOGEBAEI;
		}
	}

	private async void CDDHJPFKIEC(int NNCCABNHDEN, Action<FPMAOCPFJND> ABLNPFIBLNL = null)
	{
		FPMAOCPFJND obj = default;
		if (CCFNJIAIHMB < NNCCABNHDEN)
		{
			bool flag = false;
			if (PDPDNNHGBML == null)
			{
				PDPDNNHGBML = await DMAIBPDOCDD.OMONKOHHOCG.GAJCAICABIB<GameObject>(BELCOBHJFPH);
				flag = true;
			}
			if (LOPIAIPFIMD)
			{
				if (flag && PDPDNNHGBML != null)
				{
					DMAIBPDOCDD.OMONKOHHOCG.DEAGFOOGAHP(BELCOBHJFPH);
				}
				PDPDNNHGBML = null;
				obj.LJOKKHADJFE = BELCOBHJFPH;
				obj.GMBKEIFHFIC = null;
				obj.NKLKCJCOOIE = false;
				ABLNPFIBLNL?.Invoke(obj);
				return;
			}
			if (PDPDNNHGBML == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("无法加载Assets Path = " + BELCOBHJFPH);
				obj.LJOKKHADJFE = BELCOBHJFPH;
				obj.GMBKEIFHFIC = null;
				obj.NKLKCJCOOIE = false;
				ABLNPFIBLNL?.Invoke(obj);
				return;
			}
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(PDPDNNHGBML);
			obj.LJOKKHADJFE = BELCOBHJFPH;
			obj.GMBKEIFHFIC = gameObject;
			obj.NKLKCJCOOIE = false;
			ABLNPFIBLNL?.Invoke(obj);
			CFACBHFGIJJ = true;
			if (IHIFIEOEIID(gameObject, JDBLKCFPMCG: true))
			{
				BOCDIHLNFPN = Time.realtimeSinceStartup;
			}
		}
		else
		{
			obj.LJOKKHADJFE = BELCOBHJFPH;
			obj.GMBKEIFHFIC = null;
			obj.NKLKCJCOOIE = true;
			ABLNPFIBLNL?.Invoke(obj);
		}
	}

	public void NALMLFBHNBK(GameObject BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null && CLCMOLEKILJ(BPNAMLNEDMJ) < 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[Pool] 回收对象不属于本池 path=" + BELCOBHJFPH + " obj=" + BPNAMLNEDMJ.name + "\n" + Environment.StackTrace);
		}
		if (IHIFIEOEIID(BPNAMLNEDMJ))
		{
			JOMILCNBNGF = Math.Max(0, JOMILCNBNGF - 1);
			BOCDIHLNFPN = Time.realtimeSinceStartup;
		}
	}

	public JCDMCOJAJFD(string AIAFJJENNMK, Transform LMJPLGAGIJI)
	{
		BELCOBHJFPH = AIAFJJENNMK;
		DAFGKDADOIJ = LMJPLGAGIJI;
		KCCDGCABEEO = new JDHAGCBPGPL[10];
	}

	private bool BBKEMIEGMAM()
	{
		return OOFIGOGDLMG >= 0;
	}

	private GameObject MLNAGJPOHBA()
	{
		JDHAGCBPGPL[] kCCDGCABEEO = KCCDGCABEEO;
		for (int i = 0; i < kCCDGCABEEO.Length; i++)
		{
			JDHAGCBPGPL jDHAGCBPGPL = kCCDGCABEEO[i];
			if (jDHAGCBPGPL.IMBDBDFDNLH != null)
			{
				return jDHAGCBPGPL.IMBDBDFDNLH;
			}
		}
		return null;
	}
}
