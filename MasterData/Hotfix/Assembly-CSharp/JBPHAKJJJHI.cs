using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBPHAKJJJHI
{
	public class NGJAGBLHHFK
	{
		public uint HFECNFHCGGM;

		public uint PLOJGEPEHHL;

		public uint KJFMCPPHGKL;

		public string CJHHMFPOHGD = string.Empty;

		public Sprite GPCAEFFCAME;

		public Sprite KOHFCGPIDCC;

		public Sprite MOBOMJOGPIK;

		public bool KCCMFLEKIJF;

		public bool BBLMCHADOPG;

		public bool JBGNPIIMCGA;

		public Action<JBPHAKJJJHI> LFOBCGNGCPB;
	}

	private NGJAGBLHHFK GCEMMBPAAFA;

	private float BAEEIOLHJHB;

	private bool HJEDLAKFEPN = true;

	private int IHCKHGIPJNL;

	[CompilerGenerated]
	private bool GKCFLAPKDKH__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CMLHEAMPFHK;

	private Image EOGHAHOAEDP;

	private Animator MPJLDPJDNKM;

	private Image NAIBMBBMOOF;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Image HEBLNKLIPLM;

	private UIEffectAnimation HPAOIKONCCH;

	public bool KJDKOKGMLNP
	{
		[CompilerGenerated]
		get
		{
			return GKCFLAPKDKH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GKCFLAPKDKH__BackingField = value;
		}
	}

	public NGJAGBLHHFK GEGFPOOFMCO => GCEMMBPAAFA;

	private void LFOBCGNGCPB()
	{
		if (HJEDLAKFEPN && !KJDKOKGMLNP)
		{
			GCEMMBPAAFA?.LFOBCGNGCPB?.Invoke(this);
		}
	}

	public void PKBKGFGNFBL(NGJAGBLHHFK DMLAAAJAFLL)
	{
		GCEMMBPAAFA = DMLAAAJAFLL ?? new NGJAGBLHHFK();
		KJDKOKGMLNP = false;
		IPPHGLHMOEI();
	}

	private void IPPHGLHMOEI()
	{
		EOGHAHOAEDP.sprite = GCEMMBPAAFA.MOBOMJOGPIK;
		EOGHAHOAEDP.enabled = GCEMMBPAAFA.MOBOMJOGPIK != null;
		GCLAMIDCKEG.sprite = GCEMMBPAAFA.GPCAEFFCAME;
		GCLAMIDCKEG.enabled = GCEMMBPAAFA.KCCMFLEKIJF && GCEMMBPAAFA.GPCAEFFCAME != null;
		NAIBMBBMOOF.sprite = GCEMMBPAAFA.KOHFCGPIDCC;
		NAIBMBBMOOF.enabled = GCEMMBPAAFA.KCCMFLEKIJF && GCEMMBPAAFA.KOHFCGPIDCC != null;
		AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, GCEMMBPAAFA.KCCMFLEKIJF ? (GCEMMBPAAFA.CJHHMFPOHGD ?? string.Empty) : string.Empty);
		AGAKLCLLJEN.MEGBENKDIPG(ALECGJNLLNK, GCEMMBPAAFA.KCCMFLEKIJF ? GCEMMBPAAFA.PLOJGEPEHHL.ToString() : string.Empty);
		HEBLNKLIPLM.gameObject.JMHGAPHAOEO(GCEMMBPAAFA.JBGNPIIMCGA && GCEMMBPAAFA.KCCMFLEKIJF && GCEMMBPAAFA.BBLMCHADOPG);
		BHGGEMEDICB(GCEMMBPAAFA.JBGNPIIMCGA ? (GCEMMBPAAFA.KCCMFLEKIJF ? 1 : 2) : 0);
		MCDBLKIHKDG();
	}

	public void KHBMDDCJILC(bool KOFFMKJAAGL)
	{
		if (GCEMMBPAAFA != null && !GCEMMBPAAFA.JBGNPIIMCGA)
		{
			GCEMMBPAAFA.JBGNPIIMCGA = true;
			HEBLNKLIPLM.gameObject.JMHGAPHAOEO(GCEMMBPAAFA.KCCMFLEKIJF && GCEMMBPAAFA.BBLMCHADOPG);
			if (KOFFMKJAAGL)
			{
				BHGGEMEDICB(GCEMMBPAAFA.KCCMFLEKIJF ? 1 : 2);
			}
			else
			{
				int dCNCKLOKFJM = (GCEMMBPAAFA.KCCMFLEKIJF ? 4 : 3);
				BHGGEMEDICB(dCNCKLOKFJM);
				KJDKOKGMLNP = true;
				BAEEIOLHJHB = Time.unscaledTime + CODHECNLDMO(dCNCKLOKFJM);
			}
			MCDBLKIHKDG();
		}
	}

	public void LKOLLIOIEBI()
	{
		if (KJDKOKGMLNP && Time.unscaledTime >= BAEEIOLHJHB)
		{
			KJDKOKGMLNP = false;
			BHGGEMEDICB(GCEMMBPAAFA.KCCMFLEKIJF ? 1 : 2);
			MCDBLKIHKDG();
		}
	}

	public void GHFBIPNAGJM(bool IMBDBDFDNLH)
	{
		HJEDLAKFEPN = IMBDBDFDNLH;
		MCDBLKIHKDG();
	}

	public void MHEEICBDOEE()
	{
		AGAKLCLLJEN.IHDPIKDLLLP(CMLHEAMPFHK, LFOBCGNGCPB);
		Canvas.willRenderCanvases -= MFKCFKHJJGF;
		KJDKOKGMLNP = false;
		GCEMMBPAAFA = null;
	}

	public JBPHAKJJJHI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HEBLNKLIPLM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		IHCKHGIPJNL = MPJLDPJDNKM.GetLayerIndex("Switch");
		MPJLDPJDNKM.updateMode = AnimatorUpdateMode.UnscaledTime;
		AGAKLCLLJEN.IBMAIAPBOFM(CMLHEAMPFHK, LFOBCGNGCPB);
		Canvas.willRenderCanvases += MFKCFKHJJGF;
	}

	private void MCDBLKIHKDG()
	{
		CMLHEAMPFHK.interactable = HJEDLAKFEPN && !KJDKOKGMLNP && GCEMMBPAAFA != null && (!GCEMMBPAAFA.JBGNPIIMCGA || GCEMMBPAAFA.KCCMFLEKIJF);
	}

	private void MFKCFKHJJGF()
	{
		if (EOGHAHOAEDP != null && HPAOIKONCCH != null && HPAOIKONCCH.Mat != null)
		{
			EOGHAHOAEDP.material = HPAOIKONCCH.Mat;
		}
	}

	private float CODHECNLDMO(int DCNCKLOKFJM)
	{
		string text = "Ani_Btn_ESLotteryItem_Switch_" + DCNCKLOKFJM;
		AnimationClip[] animationClips = MPJLDPJDNKM.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if (animationClip.name == text)
			{
				return animationClip.length;
			}
		}
		return 0f;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CMLHEAMPFHK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CardFlipMainCardItem");
		EOGHAHOAEDP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Card");
		MPJLDPJDNKM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_CardFlipMainCardItem");
		NAIBMBBMOOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityBg");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HEBLNKLIPLM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Jackpot");
		HPAOIKONCCH = EBPOFLJGDIC.GMBACJEEACH<UIEffectAnimation>("mEffect_Card");
	}

	private void BHGGEMEDICB(int DCNCKLOKFJM)
	{
		MPJLDPJDNKM.SetInteger("Switch", DCNCKLOKFJM);
		MPJLDPJDNKM.Play("Switch." + DCNCKLOKFJM, IHCKHGIPJNL, 0f);
		MPJLDPJDNKM.Update(0f);
		MFKCFKHJJGF();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
