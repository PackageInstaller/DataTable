using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLDIBPAPIAL
{
	public class PKDNANOAKJG
	{
		private Transform EANLGNOHIBE;

		[CompilerGenerated]
		private readonly EKDDLKBHOIF NMEBFKIAOBB__BackingField;

		private uint DDCGPCDNMEO;

		private Image LIPEHOILKHA;

		private Image BKOIDJAIBMC;

		private Image DEBPOEODFLB;

		private Text AOKPOIPIECP;

		private Animator EOBHELMIIEL;

		private AJKNCHEJGEA DAGKPPGNNBD;

		private static float EMKAHBGLMBE = 1f;

		public const string CLDOFOIGOBJ = "End_FadeOut";

		public bool PEONKAJIFBM;

		public Action HLMDHMHMCME;

		public EKDDLKBHOIF LCKPJBPHNOJ
		{
			[CompilerGenerated]
			get
			{
				return NMEBFKIAOBB__BackingField;
			}
		}

		private void IGBJEECECJE(object BPNAMLNEDMJ)
		{
			EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DHIAAJDBJLA();
			HLMDHMHMCME?.Invoke();
		}

		public void NFKCGPDCNOM()
		{
			DEBPOEODFLB.sprite = BJMENJHCOMK.NLMHPCCAKII(LCKPJBPHNOJ.JGHOMMNALCB + 1);
		}

		public PKDNANOAKJG(Transform IIHMKDNGOAA, uint KKGHFGOJGPJ, EKDDLKBHOIF FLHHMBCCNEJ)
		{
			EANLGNOHIBE = IIHMKDNGOAA;
			NMEBFKIAOBB__BackingField = FLHHMBCCNEJ;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			LIPEHOILKHA = component.GMBACJEEACH<Image>("mImgBg");
			LIPEHOILKHA.color = FOPLKIKKCGG.KIDEBJAEFNN((int)KKGHFGOJGPJ);
			BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImgIcon");
			DEBPOEODFLB = component.GMBACJEEACH<Image>("mImgNum");
			AOKPOIPIECP = component.GMBACJEEACH<Text>("mTextInfo");
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
			uint jJDBINEHHEK = FLHHMBCCNEJ.JGHOMMNALCB + 1;
			DEBPOEODFLB.sprite = BJMENJHCOMK.NLMHPCCAKII(jJDBINEHHEK);
			NLMPBNPEMJL dataById = LKPKEOCIFAI.AECDJNKGGLH.GetDataById((int)FLHHMBCCNEJ.MOMEFAKPFBL);
			if (dataById != null)
			{
				AOKPOIPIECP.text = dataById.NHIJNFCHPLL.EFBNCCHMFCE;
				BKOIDJAIBMC.sprite = APCFNMEIDEM.HJOOAFGFCGB(dataById.GPCAEFFCAME);
			}
		}

		public void FPNPPHIPMGF(bool JLDANEKNAAH, Action HHECGHOEDNH)
		{
			HLMDHMHMCME = HHECGHOEDNH;
			DHIAAJDBJLA();
			if (JLDANEKNAAH)
			{
				EOBHELMIIEL.ResetTrigger("End_FadeOut");
				EOBHELMIIEL.SetTrigger("FadeIn");
				EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				PEONKAJIFBM = true;
				EOBHELMIIEL.ResetTrigger("FadeIn");
				EOBHELMIIEL.SetTrigger("End_FadeOut");
				DAGKPPGNNBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EMKAHBGLMBE, IGBJEECECJE);
			}
		}

		public void GCOIBHGFMOC()
		{
			DHIAAJDBJLA();
			if (EANLGNOHIBE != null)
			{
				UnityEngine.Object.Destroy(EANLGNOHIBE.gameObject);
			}
		}

		private void DHIAAJDBJLA()
		{
			if (DAGKPPGNNBD != null && !DAGKPPGNNBD.LLLONELJNAG)
			{
				DAGKPPGNNBD.OFCHJEBIIKP();
				DAGKPPGNNBD.CMDIPCEEPHO();
				DAGKPPGNNBD = null;
			}
		}
	}

	[CompilerGenerated]
	private readonly uint KIGAFIKBBFM__BackingField;

	private Image LIPEHOILKHA;

	private Text AGJPLNGDACD;

	private Animator EOBHELMIIEL;

	public const string CLDOFOIGOBJ = "FadeOut";

	public const string OBJJDJNGMNF = "FadeIn";

	private AJKNCHEJGEA EACLBHHMCKJ;

	private Transform EANLGNOHIBE;

	private List<EKDDLKBHOIF> MCBLHNEEFCM = new List<EKDDLKBHOIF>();

	private GFButton FHAMHJLOFPI;

	private ScrollListChild FDNPMDGGGND;

	private List<PKDNANOAKJG> DPGHAJFCFHJ = new List<PKDNANOAKJG>();

	public static readonly float ABJOGHMAAGF = 0.5f;

	public static readonly float BCECMBJGNNO = 0.3f;

	public uint BNFMIPDHKBK
	{
		[CompilerGenerated]
		get
		{
			return KIGAFIKBBFM__BackingField;
		}
	}

	public DLDIBPAPIAL(Transform CJPMFDCMOME, uint PFNPEEJGDCC)
	{
		EANLGNOHIBE = CJPMFDCMOME;
		KIGAFIKBBFM__BackingField = PFNPEEJGDCC;
		LuaBindingNew component = CJPMFDCMOME.GetComponent<LuaBindingNew>();
		LIPEHOILKHA = component.GMBACJEEACH<Image>("mImgBg");
		AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
		FDNPMDGGGND = component.GMBACJEEACH<ScrollListChild>("mHintGrp");
		LIPEHOILKHA.color = FOPLKIKKCGG.KIDEBJAEFNN((int)PFNPEEJGDCC);
		if (!string.IsNullOrEmpty(LKPKEOCIFAI.FJHELPGOLFH(6080)?.NHIJNFCHPLL.EFBNCCHMFCE))
		{
			AGJPLNGDACD.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6080L).NHIJNFCHPLL.EFBNCCHMFCE + PFNPEEJGDCC;
		}
		FHAMHJLOFPI = component.GMBACJEEACH<GFButton>("mBtnClose");
		FHAMHJLOFPI.OFGHPEHAJFA(GPPHFCCOBHM);
		EFMDKKEONNK(Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0);
	}

	public void EMEAHLFEANG(EKDDLKBHOIF BNBIMGFEAMH)
	{
		for (int num = DPGHAJFCFHJ.Count - 1; num >= 0; num--)
		{
			PKDNANOAKJG pKDNANOAKJG = DPGHAJFCFHJ.get_Item(num);
			if (pKDNANOAKJG.LCKPJBPHNOJ?.NKADKGAMLLJ == BNBIMGFEAMH.NKADKGAMLLJ)
			{
				pKDNANOAKJG.FPNPPHIPMGF(JLDANEKNAAH: false, CFMIAOLFEHH);
			}
		}
	}

	private void GPPHFCCOBHM()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.TryGetValue(BNFMIPDHKBK, out var value))
			{
				value.KEKMKMCDPED = true;
			}
			FJCKNDEFDKB(LHAKAMMMCHM: false);
		}
	}

	[CompilerGenerated]
	private void CEACMIIMDMJ(object BPHHALPPCME)
	{
		EOBHELMIIEL.ResetTrigger("FadeIn");
		EOBHELMIIEL.ResetTrigger("FadeOut");
		EOBHELMIIEL.SetTrigger("FadeOut");
		DHIAAJDBJLA();
		EACLBHHMCKJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(BCECMBJGNNO, IGBJEECECJE);
	}

	public void GCOIBHGFMOC()
	{
		DHIAAJDBJLA();
		if (EANLGNOHIBE != null)
		{
			UnityEngine.Object.Destroy(EANLGNOHIBE.gameObject);
		}
		foreach (PKDNANOAKJG item in DPGHAJFCFHJ)
		{
			item.GCOIBHGFMOC();
		}
		DPGHAJFCFHJ.Clear();
	}

	public void HPFKDJKLMPH()
	{
		foreach (PKDNANOAKJG item in DPGHAJFCFHJ)
		{
			item.NFKCGPDCNOM();
		}
	}

	public void FJCKNDEFDKB(bool LHAKAMMMCHM, float MKNABCFNJPM = 0f)
	{
		DHIAAJDBJLA();
		if (LHAKAMMMCHM)
		{
			EOBHELMIIEL.ResetTrigger("FadeOut");
			EOBHELMIIEL.SetTrigger("FadeIn");
			EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (MKNABCFNJPM > 0.1f)
			{
				EACLBHHMCKJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(MKNABCFNJPM, (object BPHHALPPCME) =>
				{
					EOBHELMIIEL.ResetTrigger("FadeIn");
					EOBHELMIIEL.ResetTrigger("FadeOut");
					EOBHELMIIEL.SetTrigger("FadeOut");
					DHIAAJDBJLA();
					EACLBHHMCKJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(BCECMBJGNNO, IGBJEECECJE);
				}, null, 0);
			}
		}
		else if (EANLGNOHIBE.gameObject.activeInHierarchy)
		{
			EOBHELMIIEL.ResetTrigger("FadeIn");
			EOBHELMIIEL.SetTrigger("FadeOut");
			EACLBHHMCKJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(BCECMBJGNNO, IGBJEECECJE);
		}
		else
		{
			EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void IILEGGMNIKK(EKDDLKBHOIF BNBIMGFEAMH)
	{
		PKDNANOAKJG item = new PKDNANOAKJG(FDNPMDGGGND.GHHMGPGKEBD(FDNPMDGGGND.transform), BNFMIPDHKBK, BNBIMGFEAMH);
		DPGHAJFCFHJ.Add(item);
		MCBLHNEEFCM.Add(BNBIMGFEAMH);
	}

	public void EFMDKKEONNK(bool LHAKAMMMCHM)
	{
		FHAMHJLOFPI.KJKHOEOBEPE(LHAKAMMMCHM);
	}

	private void IGBJEECECJE(object BPNAMLNEDMJ)
	{
		EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: false);
		DHIAAJDBJLA();
	}

	private void CFMIAOLFEHH()
	{
		bool flag = true;
		foreach (PKDNANOAKJG item in DPGHAJFCFHJ)
		{
			if (!item.PEONKAJIFBM)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			FJCKNDEFDKB(LHAKAMMMCHM: false, ABJOGHMAAGF);
		}
	}

	private void DHIAAJDBJLA()
	{
		if (EACLBHHMCKJ != null)
		{
			EACLBHHMCKJ.OFCHJEBIIKP();
			EACLBHHMCKJ.CMDIPCEEPHO();
			EACLBHHMCKJ = null;
		}
	}
}
