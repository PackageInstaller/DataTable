using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

public class MGNMFJGEPLJ
{
	private struct BMLKDEKKCLC
	{
		public int JFDBEBMJNEE;

		public int GCJPMPHCKAN;

		public GameObject IMBDBDFDNLH;

		public bool JFNADHIMIBF;
	}

	private static readonly Vector3 EGOKALFEFMA = Vector3.one * -10000f;

	[CompilerGenerated]
	private string NDEICANDKON__BackingField;

	private bool CFACBHFGIJJ;

	[CompilerGenerated]
	private float PIFIHEJGNDP__BackingField;

	[CompilerGenerated]
	private float MDLPDDKCNHJ__BackingField;

	private UnityEngine.Object PDPDNNHGBML;

	private BMLKDEKKCLC[] KCCDGCABEEO;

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

	public void OLBIPIIPIOE(int CKOJMDAONBB, int NNCCABNHDEN, Action<FPMAOCPFJND> MHPLHBABBFE = null)
	{
		while (CKOJMDAONBB > 0)
		{
			CDDHJPFKIEC(NNCCABNHDEN, MHPLHBABBFE);
			CKOJMDAONBB--;
		}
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
				PDPDNNHGBML = DMAIBPDOCDD.GJAFHCNKCGF.EOOJPPCBNLE<GameObject>(BELCOBHJFPH);
			}
			if (PDPDNNHGBML == null)
			{
				return null;
			}
			gameObject = (GameObject)UnityEngine.Object.Instantiate(PDPDNNHGBML);
			NICOODOPPPN(obj.GMBKEIFHFIC);
			CFACBHFGIJJ = true;
			flag = true;
		}
		else
		{
			obj.NKLKCJCOOIE = true;
			gameObject = LDPMAPGPJOA();
		}
		if (CFACBHFGIJJ)
		{
			gameObject.transform.SetParent((NMMILDIJDLE == null) ? IDMJPDKAIOJ.MEEDMDMIPFM : NMMILDIJDLE);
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

	public void NALMLFBHNBK(GameObject BPNAMLNEDMJ)
	{
		if (IHIFIEOEIID(BPNAMLNEDMJ))
		{
			JOMILCNBNGF = Math.Max(0, JOMILCNBNGF - 1);
			BOCDIHLNFPN = Time.realtimeSinceStartup;
		}
	}

	private GameObject MLNAGJPOHBA()
	{
		BMLKDEKKCLC[] kCCDGCABEEO = KCCDGCABEEO;
		for (int i = 0; i < kCCDGCABEEO.Length; i++)
		{
			BMLKDEKKCLC bMLKDEKKCLC = kCCDGCABEEO[i];
			if (bMLKDEKKCLC.IMBDBDFDNLH != null)
			{
				return bMLKDEKKCLC.IMBDBDFDNLH;
			}
		}
		return null;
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

	public async Task<GameObject> AJOPPGHIJDH(Transform NMMILDIJDLE = null, Action<FPMAOCPFJND> ABLNPFIBLNL = null)
	{
		FPMAOCPFJND assetResult = new FPMAOCPFJND
		{
			LJOKKHADJFE = BELCOBHJFPH
		};
		bool flag = false;
		GameObject gameObject;
		if (!BBKEMIEGMAM())
		{
			if (PDPDNNHGBML == null)
			{
				PDPDNNHGBML = await DMAIBPDOCDD.GJAFHCNKCGF.GAJCAICABIB<GameObject>(BELCOBHJFPH);
			}
			if (PDPDNNHGBML == null)
			{
				return null;
			}
			gameObject = (GameObject)UnityEngine.Object.Instantiate(PDPDNNHGBML);
			assetResult.NKLKCJCOOIE = false;
			NICOODOPPPN(gameObject);
			CFACBHFGIJJ = true;
			flag = true;
		}
		else
		{
			assetResult.NKLKCJCOOIE = true;
			gameObject = LDPMAPGPJOA();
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
		AFNBNMOOFDC = Time.realtimeSinceStartup;
		JOMILCNBNGF++;
		return gameObject;
	}

	public bool ACICCCDGLIF()
	{
		return OOFIGOGDLMG < 0;
	}

	private GameObject LDPMAPGPJOA()
	{
		int oOFIGOGDLMG = OOFIGOGDLMG;
		GameObject iMBDBDFDNLH = KCCDGCABEEO[oOFIGOGDLMG].IMBDBDFDNLH;
		OOFIGOGDLMG = KCCDGCABEEO[oOFIGOGDLMG].GCJPMPHCKAN;
		KCCDGCABEEO[oOFIGOGDLMG].GCJPMPHCKAN = -1;
		KCCDGCABEEO[oOFIGOGDLMG].JFNADHIMIBF = false;
		return iMBDBDFDNLH;
	}

	private int NICOODOPPPN(GameObject BPNAMLNEDMJ)
	{
		if (CCFNJIAIHMB == KCCDGCABEEO.Length)
		{
			BMNCBEBPAPO(CCFNJIAIHMB + 10);
		}
		BMLKDEKKCLC bMLKDEKKCLC = new BMLKDEKKCLC
		{
			GCJPMPHCKAN = -1,
			JFDBEBMJNEE = CCFNJIAIHMB,
			IMBDBDFDNLH = BPNAMLNEDMJ,
			JFNADHIMIBF = false
		};
		KCCDGCABEEO[CCFNJIAIHMB] = bMLKDEKKCLC;
		CCFNJIAIHMB++;
		return CCFNJIAIHMB - 1;
	}

	private void BMNCBEBPAPO(int MGIOHKEDDLC)
	{
		BMLKDEKKCLC[] array = new BMLKDEKKCLC[MGIOHKEDDLC];
		Array.Copy(KCCDGCABEEO, 0, array, 0, CCFNJIAIHMB);
		KCCDGCABEEO = array;
	}

	private bool IHIFIEOEIID(GameObject BPNAMLNEDMJ)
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
		OOFIGOGDLMG = num;
		BPNAMLNEDMJ.transform.SetParent(DAFGKDADOIJ);
		BPNAMLNEDMJ.transform.position = EGOKALFEFMA;
		BPNAMLNEDMJ.SetActive(value: false);
		return true;
	}

	private int CLCMOLEKILJ(GameObject BPNAMLNEDMJ)
	{
		if (null == BPNAMLNEDMJ)
		{
			return -1;
		}
		BMLKDEKKCLC[] kCCDGCABEEO = KCCDGCABEEO;
		for (int i = 0; i < kCCDGCABEEO.Length; i++)
		{
			BMLKDEKKCLC bMLKDEKKCLC = kCCDGCABEEO[i];
			if (BPNAMLNEDMJ.Equals(bMLKDEKKCLC.IMBDBDFDNLH))
			{
				return bMLKDEKKCLC.JFDBEBMJNEE;
			}
		}
		return -1;
	}

	private async void CDDHJPFKIEC(int NNCCABNHDEN, Action<FPMAOCPFJND> ABLNPFIBLNL = null)
	{
		FPMAOCPFJND obj = default;
		if (!BBKEMIEGMAM() && NNCCABNHDEN > CCFNJIAIHMB)
		{
			if (PDPDNNHGBML == null)
			{
				PDPDNNHGBML = await DMAIBPDOCDD.GJAFHCNKCGF.GAJCAICABIB<GameObject>(BELCOBHJFPH);
			}
			if (PDPDNNHGBML == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("无法加载Assets Path = " + BELCOBHJFPH);
				return;
			}
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(PDPDNNHGBML);
			obj.LJOKKHADJFE = BELCOBHJFPH;
			obj.GMBKEIFHFIC = gameObject;
			obj.NKLKCJCOOIE = false;
			ABLNPFIBLNL?.Invoke(obj);
			CFACBHFGIJJ = true;
			IHIFIEOEIID(gameObject);
		}
		else
		{
			obj.LJOKKHADJFE = BELCOBHJFPH;
			obj.GMBKEIFHFIC = null;
			obj.NKLKCJCOOIE = true;
			ABLNPFIBLNL?.Invoke(obj);
		}
	}

	private bool BBKEMIEGMAM()
	{
		return OOFIGOGDLMG >= 0;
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

	public void GCOIBHGFMOC()
	{
		for (int num = CCFNJIAIHMB - 1; num >= 0; num--)
		{
			BMLKDEKKCLC bMLKDEKKCLC = KCCDGCABEEO[num];
			if (!(null == bMLKDEKKCLC.IMBDBDFDNLH))
			{
				KCCDGCABEEO[num].GCJPMPHCKAN = -1;
				KCCDGCABEEO[num].IMBDBDFDNLH = null;
				KCCDGCABEEO[num].JFNADHIMIBF = false;
				UnityEngine.Object.Destroy(bMLKDEKKCLC.IMBDBDFDNLH);
			}
		}
		PDPDNNHGBML = null;
		DMAIBPDOCDD.GJAFHCNKCGF.DEAGFOOGAHP(BELCOBHJFPH);
		PDPDNNHGBML = null;
		JOMILCNBNGF = 0;
		ACFGBCKHFKL = 0;
		OOFIGOGDLMG = -1;
		CFACBHFGIJJ = false;
		CCFNJIAIHMB = 0;
	}

	public MGNMFJGEPLJ(string AIAFJJENNMK, Transform LMJPLGAGIJI)
	{
		BELCOBHJFPH = AIAFJJENNMK;
		DAFGKDADOIJ = LMJPLGAGIJI;
		KCCDGCABEEO = new BMLKDEKKCLC[10];
	}
}
