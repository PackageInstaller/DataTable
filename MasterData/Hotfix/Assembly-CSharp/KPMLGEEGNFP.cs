using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KPMLGEEGNFP
{
	[CompilerGenerated]
	private sealed class KCGLILLABAE
	{
		public bool firstClickRed;

		public bool locked;

		public uint skillId;

		public KPMLGEEGNFP _003C_003E4__this;

		public Action onClick;

		internal void IONALCKIEOG(GameObject o)
		{
			if (firstClickRed && !locked)
			{
				MHJIIPMGNOD.GIGNLPAPOJP(skillId);
				_003C_003E4__this.NMMGGHJDGPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			onClick?.Invoke();
		}

		public KCGLILLABAE()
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

	private const float FLELMEINBAI = 1.17f;

	private bool KAOPOIDNGKE;

	private AJKNCHEJGEA NNDMBNCFPKB;

	[CompilerGenerated]
	private uint PNPDJPFILGN__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HKJADGDGADI;

	private RectTransform NMMGGHJDGPI;

	private Image IIFOGNJODMD;

	private RectTransform BIADDINIJDP;

	private RectTransform NIJKCOOEHPG;

	private RectTransform LPGCNLOOLMG;

	private RectTransform JLGDKALFCCE;

	private Animator BDOHHLOOFPP;

	public uint BOEJKPDMCBH
	{
		[CompilerGenerated]
		get
		{
			return PNPDJPFILGN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PNPDJPFILGN__BackingField = value;
		}
	}

	public KPMLGEEGNFP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PHDHBNPCAKB(bool AEGBDPPNNHC)
	{
		if (HKJADGDGADI != null)
		{
			HKJADGDGADI.interactable = !AEGBDPPNNHC;
		}
	}

	public void GODIHICHAIF(bool JMIBAFKJDJF)
	{
		NIJKCOOEHPG.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HKJADGDGADI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrBarrackSkillItemV2");
		NMMGGHJDGPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpSkillRedPoint");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		NIJKCOOEHPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equiped");
		LPGCNLOOLMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotEquip");
		JLGDKALFCCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Check");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	[CompilerGenerated]
	private void DDILPEDKCAG(object BPHHALPPCME)
	{
		NNDMBNCFPKB = null;
		KAOPOIDNGKE = false;
		BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (BDOHHLOOFPP != null)
		{
			BDOHHLOOFPP.SetInteger("Lcok", 0);
		}
	}

	public void HNHCKEJLNBH(int IMBDBDFDNLH)
	{
		KAOPOIDNGKE = true;
		BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (BDOHHLOOFPP != null)
		{
			BDOHHLOOFPP.SetInteger("Lcok", IMBDBDFDNLH);
		}
		NNDMBNCFPKB?.OFCHJEBIIKP();
		NNDMBNCFPKB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.17f, (object BPHHALPPCME) =>
		{
			NNDMBNCFPKB = null;
			KAOPOIDNGKE = false;
			BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (BDOHHLOOFPP != null)
			{
				BDOHHLOOFPP.SetInteger("Lcok", 0);
			}
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void FJMNGEOGJKF(bool CEBFNMDHFAA)
	{
		JLGDKALFCCE.KJKHOEOBEPE(CEBFNMDHFAA);
		NIJKCOOEHPG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void MHEEICBDOEE()
	{
		NNDMBNCFPKB?.OFCHJEBIIKP();
		NNDMBNCFPKB = null;
		KAOPOIDNGKE = false;
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PKBKGFGNFBL(uint CMIJCFHPPEM, bool INKLLJLDMCA, bool GNBHCCKEFNG, Action FAPMMFAGJFE, bool GBNIFOIEFBI = false, bool PHHGBEHKPLC = false)
	{
		KCGLILLABAE CS_0024_003C_003E8__locals19 = new KCGLILLABAE();
		CS_0024_003C_003E8__locals19.firstClickRed = GBNIFOIEFBI;
		CS_0024_003C_003E8__locals19.locked = INKLLJLDMCA;
		CS_0024_003C_003E8__locals19.skillId = CMIJCFHPPEM;
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.onClick = FAPMMFAGJFE;
		BOEJKPDMCBH = CS_0024_003C_003E8__locals19.skillId;
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (HKJADGDGADI != null)
		{
			HKJADGDGADI.interactable = true;
		}
		if (!KAOPOIDNGKE)
		{
			BIADDINIJDP.KJKHOEOBEPE(CS_0024_003C_003E8__locals19.locked | PHHGBEHKPLC);
			if (BDOHHLOOFPP != null && !PHHGBEHKPLC)
			{
				BDOHHLOOFPP.SetInteger("Lcok", 0);
			}
		}
		NIJKCOOEHPG.KJKHOEOBEPE(!CS_0024_003C_003E8__locals19.locked & GNBHCCKEFNG);
		LPGCNLOOLMG.KJKHOEOBEPE(!CS_0024_003C_003E8__locals19.locked && !GNBHCCKEFNG);
		bool jLDANEKNAAH = CS_0024_003C_003E8__locals19.firstClickRed && !CS_0024_003C_003E8__locals19.locked && MHJIIPMGNOD.DACFBMGGIJH(CS_0024_003C_003E8__locals19.skillId);
		NMMGGHJDGPI.KJKHOEOBEPE(jLDANEKNAAH);
		if (IIFOGNJODMD != null)
		{
			AIDEPNELMKP aIDEPNELMKP = ((CS_0024_003C_003E8__locals19.skillId != 0) ? LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(CS_0024_003C_003E8__locals19.skillId, ignoreEmpty: true) : null);
			if (aIDEPNELMKP != null && !string.IsNullOrEmpty(aIDEPNELMKP.HJANMMINPGN))
			{
				IIFOGNJODMD.sprite = APCFNMEIDEM.COHKDDICLKA(aIDEPNELMKP.HJANMMINPGN);
			}
		}
		if (!(HKJADGDGADI != null))
		{
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(HKJADGDGADI).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals19.firstClickRed && !CS_0024_003C_003E8__locals19.locked)
			{
				MHJIIPMGNOD.GIGNLPAPOJP(CS_0024_003C_003E8__locals19.skillId);
				CS_0024_003C_003E8__locals19._003C_003E4__this.NMMGGHJDGPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			CS_0024_003C_003E8__locals19.onClick?.Invoke();
		};
	}
}
