using System;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJOBBGAJAJP
{
	[CompilerGenerated]
	private sealed class NNHLDCOFLKI
	{
		public Action onDialogueClick;

		internal void PCPKHHEJPNG(GameObject go)
		{
			onDialogueClick?.Invoke();
		}

		public NNHLDCOFLKI()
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
	private sealed class OPKDMKJHLNP
	{
		public Action onDialogueClick;

		internal void FJIHCDIFLMN(GameObject go)
		{
			onDialogueClick?.Invoke();
		}

		public OPKDMKJHLNP()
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

	private ActivityKittyCafeModel HGAHGONJAHI;

	private ActivityKittyCafePlayer FCFPNDOAEMD;

	private KAFBGFFKCBA HPHNADDEAHF;

	private bool JDLCBJMEELK = true;

	private bool CKBHFOCNHGP;

	private bool NKNAJBKGBAP;

	private float KGCHNPBIPJC;

	private Canvas EJCPHFOOKNF;

	private Canvas JHEBGGACNIK;

	private RectTransform NEIDCEBIFNK;

	private RectTransform FGEEBCJFJGA;

	private RectTransform POKIPFOGEDN;

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton EBJFNGDFBLP;

	private RectTransform DDKJEHBNIIB;

	private RectTransform BFCAEGLJEKO;

	private RectTransform OENCOCDKHOI;

	private RectTransform OIJEHPLFFKM;

	private RectTransform ICJHEEHBJOD;

	private RectTransform MOIMMPAMBHK;

	private Animator GLPFKONCDAN;

	private RectTransform GJAKHKJOGDL;

	public ActivityKittyCafeModel OEEFJEJEJJC => HGAHGONJAHI;

	public uint EEIHHPDOLBF
	{
		get
		{
			if (!(null != HGAHGONJAHI))
			{
				return 0u;
			}
			return HGAHGONJAHI.FFBPLOIDHDG;
		}
	}

	private ActivityKittyCafePlayer GCJHJNPDBGE => FCFPNDOAEMD;

	public KAFBGFFKCBA JFPLLKOOLPI => HPHNADDEAHF;

	public uint FFBPLOIDHDG
	{
		get
		{
			if (null != HGAHGONJAHI)
			{
				return HGAHGONJAHI.FFBPLOIDHDG;
			}
			if (null != FCFPNDOAEMD)
			{
				return 99999u;
			}
			if (HPHNADDEAHF != null)
			{
				return HPHNADDEAHF.ODOOGKNMLHD;
			}
			return 0u;
		}
	}

	private Camera KPADMDOFCMJ => Camera.main;

	private Vector3 JOAJJJMMHIC()
	{
		if (null != HGAHGONJAHI)
		{
			return HGAHGONJAHI.JOAJJJMMHIC();
		}
		if (HPHNADDEAHF != null)
		{
			return HPHNADDEAHF.JOAJJJMMHIC();
		}
		if (null != FCFPNDOAEMD)
		{
			return FCFPNDOAEMD.JOAJJJMMHIC();
		}
		return new Vector3(10000f, 0f, 0f);
	}

	public void JGANLFBOMEB(Vector3 AJHJBENOGNL)
	{
		DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BFCAEGLJEKO.KJKHOEOBEPE(JLDANEKNAAH: false);
		OENCOCDKHOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		OIJEHPLFFKM.KJKHOEOBEPE(JLDANEKNAAH: false);
		GJAKHKJOGDL.KJKHOEOBEPE(JLDANEKNAAH: true);
		HNPDKPBBNJF.FEKOJFEJNMA(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, AJHJBENOGNL, JHEBGGACNIK.transform as RectTransform, FGEEBCJFJGA, Camera.main);
	}

	public void CJNFMPNHNGC(KAFBGFFKCBA CAGCBNFPJND, Action MOPMIAPLIEC)
	{
		OPKDMKJHLNP CS_0024_003C_003E8__locals2 = new OPKDMKJHLNP();
		CS_0024_003C_003E8__locals2.onDialogueClick = MOPMIAPLIEC;
		HPHNADDEAHF = CAGCBNFPJND;
		ButtonEventTriggerListener.GMBACJEEACH(EBJFNGDFBLP.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.onDialogueClick?.Invoke();
		};
	}

	public void PHELMPIFJOB(string PLMHMFLBDJA)
	{
		if (AFGJDJJPBKG())
		{
			FCFPNDOAEMD.PHELMPIFJOB(PLMHMFLBDJA);
		}
		else if (HGAHGONJAHI != null)
		{
			HGAHGONJAHI.PHELMPIFJOB(PLMHMFLBDJA);
		}
	}

	private void IPNFKGMIGKJ()
	{
		JHEBGGACNIK = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default)?.NJGOAIEBIIC();
		EJCPHFOOKNF = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC;
		NEIDCEBIFNK = EJCPHFOOKNF?.GetComponent<RectTransform>();
		FGEEBCJFJGA = IIOABMACGMK.GetComponent<RectTransform>();
		POKIPFOGEDN = IIOABMACGMK.parent.GetComponent<RectTransform>();
		KGCHNPBIPJC = POKIPFOGEDN.rect.width / 2f;
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKCIKMMAODB()
	{
		DAICJNFOHJJ();
	}

	public void DHDDIAKBKOB(bool BFAOCPFBOGM)
	{
		GLPFKONCDAN.ResetTrigger(EKPALGJNNIE);
		GLPFKONCDAN.ResetTrigger(JFDGPGHLCKL);
		if (BFAOCPFBOGM)
		{
			GLPFKONCDAN.SetTrigger(EKPALGJNNIE);
		}
		else
		{
			GLPFKONCDAN.SetTrigger(JFDGPGHLCKL);
		}
	}

	private bool GENHMNKEKID()
	{
		if (EJCPHFOOKNF != null && NEIDCEBIFNK != null && KPADMDOFCMJ != null)
		{
			Vector3 vector = KPADMDOFCMJ.WorldToScreenPoint(JOAJJJMMHIC());
			return RectTransformUtility.RectangleContainsScreenPoint(NEIDCEBIFNK, vector, EJCPHFOOKNF.worldCamera);
		}
		return true;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EBJFNGDFBLP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_KittyCafeMainChrChatItem");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		BFCAEGLJEKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Player");
		OENCOCDKHOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chating");
		OIJEHPLFFKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChatTip");
		ICJHEEHBJOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgTipL");
		MOIMMPAMBHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgTipR");
		GLPFKONCDAN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_KittyCafeMainChrChatItem");
		GJAKHKJOGDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CatHome");
	}

	public AJOBBGAJAJP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IPNFKGMIGKJ();
	}

	public bool IGJFBPFCPCC()
	{
		if (!(HGAHGONJAHI != null))
		{
			return HPHNADDEAHF != null;
		}
		return true;
	}

	private void DAICJNFOHJJ()
	{
		if (AFGJDJJPBKG())
		{
			if (!FCFPNDOAEMD.IsLoaded)
			{
				IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
			DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: false);
			BFCAEGLJEKO.KJKHOEOBEPE(!NKNAJBKGBAP);
			OENCOCDKHOI.KJKHOEOBEPE(CKBHFOCNHGP);
			OIJEHPLFFKM.KJKHOEOBEPE(JLDANEKNAAH: false);
			GJAKHKJOGDL.KJKHOEOBEPE(JLDANEKNAAH: false);
			HNPDKPBBNJF.FEKOJFEJNMA(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, JOAJJJMMHIC(), JHEBGGACNIK.transform as RectTransform, FGEEBCJFJGA, Camera.main);
		}
		if (!IGJFBPFCPCC())
		{
			return;
		}
		BFCAEGLJEKO.KJKHOEOBEPE(JLDANEKNAAH: false);
		GJAKHKJOGDL.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!JDLCBJMEELK)
		{
			DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: false);
			OENCOCDKHOI.KJKHOEOBEPE(JLDANEKNAAH: false);
			OIJEHPLFFKM.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (CKBHFOCNHGP)
		{
			DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: false);
			OENCOCDKHOI.KJKHOEOBEPE(JLDANEKNAAH: true);
			OIJEHPLFFKM.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (GENHMNKEKID())
		{
			DDKJEHBNIIB.KJKHOEOBEPE(!NKNAJBKGBAP);
			OENCOCDKHOI.KJKHOEOBEPE(JLDANEKNAAH: false);
			OIJEHPLFFKM.KJKHOEOBEPE(JLDANEKNAAH: false);
			HNPDKPBBNJF.FEKOJFEJNMA(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, JOAJJJMMHIC(), JHEBGGACNIK.transform as RectTransform, FGEEBCJFJGA, Camera.main);
			return;
		}
		DDKJEHBNIIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		OENCOCDKHOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		OIJEHPLFFKM.KJKHOEOBEPE(JLDANEKNAAH: true);
		bool flag = KPADMDOFCMJ.WorldToScreenPoint(JOAJJJMMHIC()).x < 0f;
		ICJHEEHBJOD.KJKHOEOBEPE(flag);
		MOIMMPAMBHK.KJKHOEOBEPE(!flag);
		if (flag)
		{
			FGEEBCJFJGA.anchoredPosition = new Vector2(0f - KGCHNPBIPJC + 30f, 0f);
		}
		else
		{
			FGEEBCJFJGA.anchoredPosition = new Vector2(KGCHNPBIPJC - 30f, 0f);
		}
	}

	public void FHPIIEHCGHG(bool HAGLNLAFGNA)
	{
		GLPFKONCDAN.SetBool("Tips", HAGLNLAFGNA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		NKNAJBKGBAP = false;
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JCAGGFOAOOJ(string PLMHMFLBDJA)
	{
		if (AFGJDJJPBKG())
		{
			FCFPNDOAEMD.JCAGGFOAOOJ(PLMHMFLBDJA);
		}
		else if (HGAHGONJAHI != null)
		{
			HGAHGONJAHI.JCAGGFOAOOJ(PLMHMFLBDJA);
		}
	}

	public void PGOEJIDNPAN(bool HAGLNLAFGNA)
	{
		NKNAJBKGBAP = true;
		EBJFNGDFBLP.interactable = !HAGLNLAFGNA;
	}

	public bool AFGJDJJPBKG()
	{
		return FCFPNDOAEMD != null;
	}

	public void NHFCGCLPPFM(ActivityKittyCafeModel CMHDLHPMOLH, Action MOPMIAPLIEC)
	{
		NNHLDCOFLKI CS_0024_003C_003E8__locals2 = new NNHLDCOFLKI();
		CS_0024_003C_003E8__locals2.onDialogueClick = MOPMIAPLIEC;
		HGAHGONJAHI = CMHDLHPMOLH;
		ButtonEventTriggerListener.GMBACJEEACH(EBJFNGDFBLP.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.onDialogueClick?.Invoke();
		};
	}

	public void OOJJNGECGII(ActivityKittyCafePlayer CDMIEMKEDKH)
	{
		FCFPNDOAEMD = CDMIEMKEDKH;
	}

	public void PHBPBNKKCIP(bool HAGLNLAFGNA)
	{
		CKBHFOCNHGP = HAGLNLAFGNA;
	}
}
