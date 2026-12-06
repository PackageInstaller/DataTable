using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using UnityEngine;

public class BKOICDLGHDG : FMABEJIKOKB, MHKMNHAKMMM
{
	[CompilerGenerated]
	private sealed class NENHKOAODHG
	{
		public Vector3 playerPos;

		internal int PPNFONGAHAO(BDMBBEEBBJP a, BDMBBEEBBJP b)
		{
			return Vector3.Distance(a.COAJIAIFHLN.NNIKPDKALCI, playerPos).CompareTo(Vector3.Distance(b.COAJIAIFHLN.NNIKPDKALCI, playerPos));
		}

		public NENHKOAODHG()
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
	private sealed class HCPIMNOEDIM
	{
		public BKOICDLGHDG _003C_003E4__this;

		public float waveRadius;

		internal bool LOLHLCPANEC(BDMBBEEBBJP target)
		{
			float num = Vector3.Distance(target.COAJIAIFHLN.NNIKPDKALCI, _003C_003E4__this.GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI);
			if (num <= waveRadius)
			{
				_003C_003E4__this.AFHFCLKAGIB(target, num);
				return true;
			}
			return false;
		}

		public HCPIMNOEDIM()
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

	private GameObject PLIECPCHMIJ;

	private GameObject GIBLNHFHJEG;

	private readonly float OAIADLHCHCK = 4.5f;

	private float GNJJMOCHHLK;

	private bool APJJOFKNCLL;

	private List<BDMBBEEBBJP> GLMBDFKPCNB = new List<BDMBBEEBBJP>();

	private float FOMEHKLPEKL;

	private void AEBPGIHNDFO()
	{
		GameObject gameObject = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(BBBLPALHBAB());
		if (PLIECPCHMIJ != gameObject)
		{
			if (GIBLNHFHJEG != null)
			{
				Object.Destroy(GIBLNHFHJEG);
			}
			GIBLNHFHJEG = Object.Instantiate(gameObject);
			GIBLNHFHJEG.transform.SetParent(DarkGameRoot.Ins.EffectRoot.transform);
			PLIECPCHMIJ = gameObject;
		}
		GIBLNHFHJEG.transform.localScale = Vector3.zero;
		GIBLNHFHJEG.transform.position = GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI;
		GIBLNHFHJEG.SetActive(value: true);
	}

	public override void Init()
	{
	}

	public override void Destroy()
	{
		if (GIBLNHFHJEG != null)
		{
			Object.Destroy(GIBLNHFHJEG);
		}
	}

	public BKOICDLGHDG(BDMBBEEBBJP FOKCCMBPPMC)
		: base(FOKCCMBPPMC)
	{
		OAIADLHCHCK = (float)LKPKEOCIFAI.FNDKCHDODEH.JANNLHHDKGB * 0.01f;
		LKPKEOCIFAI.DOGMKDLNMLJ.ForcePreLoadAll();
	}

	private static float GDGHMNFEILP()
	{
		return (float)LKPKEOCIFAI.NFIFMGAHMGD.GetDataById(FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ).BOEJAMKHIJG * 0.01f;
	}

	private string BBBLPALHBAB()
	{
		List<NOBEHBMPDFB> list = LKPKEOCIFAI.DOGMKDLNMLJ.GetList();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			NOBEHBMPDFB nOBEHBMPDFB = list.get_Item(num);
			if (FOMEHKLPEKL * 100f >= (float)nOBEHBMPDFB.NNKNAELJKJM)
			{
				return nOBEHBMPDFB.BGMOEJMODFF;
			}
		}
		ICGIBJMKKJL.HCACLDKOOCC($"[声场扩散特效获取失败] m_SoundFieldRange={FOMEHKLPEKL}");
		return string.Empty;
	}

	private void AFHFCLKAGIB(BDMBBEEBBJP IEELGIJIDAL, float MEEPBPJJGMN)
	{
		if (IEELGIJIDAL.EOOGFICNNAN == CCPAMCMKACC.Monster)
		{
			IEELGIJIDAL.ACBMGDBDNKP?.PMPFGMLCLAO(IEELGIJIDAL.BEFNDFPBKPC.BLMKHCDIEKN.DFBLLFKCJKJ);
		}
	}

	private float BHGCNEIDLBG(float PHLIBECGKMO)
	{
		GNJJMOCHHLK += PHLIBECGKMO;
		float mDLJCPCEJCM = Mathf.Clamp01(GNJJMOCHHLK * OAIADLHCHCK / FOMEHKLPEKL);
		float t = CPDJJOGODIC(mDLJCPCEJCM);
		return Mathf.Lerp(0f, FOMEHKLPEKL, t);
	}

	private void FONECDFKEGO(float OJACICOOBHM)
	{
		if (OJACICOOBHM >= FOMEHKLPEKL)
		{
			APJJOFKNCLL = false;
			if (GIBLNHFHJEG != null)
			{
				GIBLNHFHJEG.SetActive(value: false);
			}
		}
	}

	private void JPJGDKKCNHJ(HashSet<BDMBBEEBBJP> FCCLKAPJDNH)
	{
		NENHKOAODHG CS_0024_003C_003E8__locals3 = new NENHKOAODHG();
		if (FCCLKAPJDNH == null || FCCLKAPJDNH.Count == 0)
		{
			return;
		}
		GLMBDFKPCNB.Clear();
		foreach (BDMBBEEBBJP item in FCCLKAPJDNH)
		{
			GLMBDFKPCNB.Add(item);
		}
		CS_0024_003C_003E8__locals3.playerPos = GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI;
		GLMBDFKPCNB.Sort((BDMBBEEBBJP a, BDMBBEEBBJP b) => Vector3.Distance(a.COAJIAIFHLN.NNIKPDKALCI, CS_0024_003C_003E8__locals3.playerPos).CompareTo(Vector3.Distance(b.COAJIAIFHLN.NNIKPDKALCI, CS_0024_003C_003E8__locals3.playerPos)));
	}

	private float CPDJJOGODIC(float MDLJCPCEJCM)
	{
		if (!((double)MDLJCPCEJCM < 0.5))
		{
			return 1f - Mathf.Pow(-2f * MDLJCPCEJCM + 2f, 2f) / 2f;
		}
		return 2f * MDLJCPCEJCM * MDLJCPCEJCM;
	}

	public void GHKNAIKIELF(HashSet<BDMBBEEBBJP> FCCLKAPJDNH)
	{
		FOMEHKLPEKL = GDGHMNFEILP();
		JPJGDKKCNHJ(FCCLKAPJDNH);
		APJJOFKNCLL = true;
		GNJJMOCHHLK = 0f;
		AEBPGIHNDFO();
		float iIHOOPNILOB = FIAJCLNOHFC();
		IKOMKGPOJHN(GIBLNHFHJEG.transform, iIHOOPNILOB);
	}

	private void ICKACIOLKPJ(float OJACICOOBHM)
	{
		if (GIBLNHFHJEG != null)
		{
			GIBLNHFHJEG.transform.localScale = Vector3.one * OJACICOOBHM;
		}
	}

	public void IAOCJCILBJF(float PHLIBECGKMO)
	{
		if (APJJOFKNCLL)
		{
			float oJACICOOBHM = BHGCNEIDLBG(PHLIBECGKMO);
			ICKACIOLKPJ(oJACICOOBHM);
			MDEBGKFNOJO(oJACICOOBHM);
			FONECDFKEGO(oJACICOOBHM);
		}
	}

	public float FIAJCLNOHFC()
	{
		return GDGHMNFEILP() / OAIADLHCHCK;
	}

	private void MDEBGKFNOJO(float OJACICOOBHM)
	{
		HCPIMNOEDIM CS_0024_003C_003E8__locals5 = new HCPIMNOEDIM();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.waveRadius = OJACICOOBHM;
		if (GLMBDFKPCNB.Count == 0)
		{
			return;
		}
		GLMBDFKPCNB.RemoveAll((BDMBBEEBBJP target) =>
		{
			float num = Vector3.Distance(target.COAJIAIFHLN.NNIKPDKALCI, CS_0024_003C_003E8__locals5._003C_003E4__this.GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI);
			if (num <= CS_0024_003C_003E8__locals5.waveRadius)
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.AFHFCLKAGIB(target, num);
				return true;
			}
			return false;
		});
	}

	private void IKOMKGPOJHN(Transform NMMILDIJDLE, float IIHOOPNILOB)
	{
		foreach (Transform item in NMMILDIJDLE)
		{
			ParticleSystem component = item.GetComponent<ParticleSystem>();
			if (component != null)
			{
				ParticleSystem.MainModule main = component.main;
				main.startLifetime = IIHOOPNILOB;
			}
			IKOMKGPOJHN(item, IIHOOPNILOB);
		}
	}
}
