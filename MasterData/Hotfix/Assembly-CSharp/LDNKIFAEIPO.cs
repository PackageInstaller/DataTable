using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LDNKIFAEIPO
{
	[CompilerGenerated]
	private sealed class AELELNEMAAG
	{
		public LDNKIFAEIPO _003C_003E4__this;

		public bool isEnough;

		internal void GNNBBINAMOM(object o)
		{
			_003C_003E4__this.DFIFKLFNIAP.SetBool(DKLDMOIJKBG, isEnough);
		}

		public AELELNEMAAG()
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

	private static readonly int DKLDMOIJKBG = Animator.StringToHash("Bool");

	public Action<LDNKIFAEIPO> KGAHJENOMPF;

	public Action<LDNKIFAEIPO, RectTransform> DFNNCLPCMLC;

	public Action DADIJLKLNKO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EABBMBCPHCK;

	private Text ALECGJNLLNK;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private Text BJNFMPMMGFN;

	private GFButton MHEFLNCCLNO;

	private GFButton LOHGHDGLFJH;

	private Button MIGGHANBNOD;

	private Animator DFIFKLFNIAP;

	private Image FDDLDACIDGD;

	private RectTransform NGGNHKNAJKH;

	private RectTransform BDGPDJHGJPO;

	private RectTransform EAHOEDOBMJB;

	private ClickResponseComponent BBFNGCHBDKD;

	private RectTransform BFOOKOHMLPL;

	[CompilerGenerated]
	private BAFGDOHJGHK APKONGAKKGH__BackingField;

	private uint IPABMLENNMJ;

	public RectTransform EACCADBFHOD => BDGPDJHGJPO;

	public RectTransform CPBBBCEHMIB => EAHOEDOBMJB;

	public Image CAGNPOKILJJ => FDDLDACIDGD;

	public BAFGDOHJGHK ICNJCAACLLK
	{
		[CompilerGenerated]
		get
		{
			return APKONGAKKGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APKONGAKKGH__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(BAFGDOHJGHK CGPKBOLDIDH, uint MBEJEOAELJK, Action JKNFHIBPGJM = null, bool JGFBKPFJDJO = false, bool GEFAIDAFFND = true)
	{
		ICNJCAACLLK = CGPKBOLDIDH;
		IPABMLENNMJ = MBEJEOAELJK;
		DADIJLKLNKO = JKNFHIBPGJM;
		BDGPDJHGJPO.KJKHOEOBEPE(JLDANEKNAAH: false);
		EAHOEDOBMJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGGNHKNAJKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MIGGHANBNOD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		AGBIEHDPONB(CGPKBOLDIDH, JGFBKPFJDJO, GEFAIDAFFND);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LJALMMDNCEM(GameObject PJIBLJBPEAO)
	{
		if (ICNJCAACLLK == null || ICNJCAACLLK.AMAINBNGKAK == null || ICNJCAACLLK.AMAINBNGKAK.NLCEOGLCJCH != MKHGICGKFKH.EsTargetItemSubmit || ICNJCAACLLK.AMAINBNGKAK.EIJHCFIFEOE.Count == 0)
		{
			return;
		}
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (lKPOBDHKNKA == null || !lKPOBDHKNKA.CCPDLKJONMN(IPABMLENNMJ, ICNJCAACLLK.AEBGIGLHENM))
		{
			return;
		}
		JCFBEKBMEJI.DALEECININJ?.NFIKFDMDMOL(IPABMLENNMJ, ICNJCAACLLK.AEBGIGLHENM, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				ILOFGLIDCDO();
				DADIJLKLNKO?.Invoke();
			}
		});
	}

	[CompilerGenerated]
	private void GILCKOPKMCP(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			ILOFGLIDCDO();
			DADIJLKLNKO?.Invoke();
		}
	}

	private void HJMNKDMMEDI(GameObject PJIBLJBPEAO)
	{
		DFNNCLPCMLC?.Invoke(this, PJIBLJBPEAO.transform as RectTransform);
	}

	private void ILOFGLIDCDO()
	{
		BDGPDJHGJPO.KJKHOEOBEPE(JLDANEKNAAH: false);
		EAHOEDOBMJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		MIGGHANBNOD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGGNHKNAJKH.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void AGBIEHDPONB(BAFGDOHJGHK CGPKBOLDIDH, bool JGFBKPFJDJO, bool GEFAIDAFFND)
	{
		AELELNEMAAG CS_0024_003C_003E8__locals6 = new AELELNEMAAG();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (CGPKBOLDIDH.AMAINBNGKAK.EIJHCFIFEOE.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("targetData.TargetId 配置错误，请检查！targetData.Condition.Param1.Count==0");
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CGPKBOLDIDH.AMAINBNGKAK.EIJHCFIFEOE.First());
		FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(dataById.IHCHOJFOAAJ);
		EABBMBCPHCK.text = $"{dataById.LOFOELMBDBM.EFBNCCHMFCE}×{CGPKBOLDIDH.AMAINBNGKAK.MNNAJCJBGPO}";
		int num = JCFBEKBMEJI.AFHDFIAFOOI.HPLADNICFDB(dataById.IHCHOJFOAAJ);
		int num2 = Singleton<MHJIIPMGNOD>.Instance.DHGPIGMPLNA(dataById.IHCHOJFOAAJ);
		ALECGJNLLNK.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(2007040)}{num + num2}";
		MKHGICGKFKH mKHGICGKFKH = CGPKBOLDIDH.AMAINBNGKAK.NLCEOGLCJCH;
		NGGNHKNAJKH.KJKHOEOBEPE(CGPKBOLDIDH.CHBHOPHEGHL);
		EAHOEDOBMJB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BDGPDJHGJPO.KJKHOEOBEPE(JLDANEKNAAH: false);
		EAHOEDOBMJB.parent.KJKHOEOBEPE(CGPKBOLDIDH.CHBHOPHEGHL);
		if (mKHGICGKFKH != MKHGICGKFKH.EsTargetItemSubmit)
		{
			return;
		}
		if (CGPKBOLDIDH.CHBHOPHEGHL | JGFBKPFJDJO)
		{
			ILOFGLIDCDO();
		}
		else if (GEFAIDAFFND)
		{
			CS_0024_003C_003E8__locals6.isEnough = CGPKBOLDIDH.AMAINBNGKAK.MNNAJCJBGPO <= num;
			MIGGHANBNOD.transform.parent.KJKHOEOBEPE(CS_0024_003C_003E8__locals6.isEnough);
			EAHOEDOBMJB.parent.KJKHOEOBEPE(CS_0024_003C_003E8__locals6.isEnough);
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.DFIFKLFNIAP.SetBool(DKLDMOIJKBG, CS_0024_003C_003E8__locals6.isEnough);
			});
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public LDNKIFAEIPO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BFOOKOHMLPL).onClick = HLNLFOENPBN;
		MHCKECCEIAH.DCCGIKDBLPO(MHEFLNCCLNO).onClick = HJMNKDMMEDI;
		MHCKECCEIAH.DCCGIKDBLPO(LOHGHDGLFJH).onClick = HJMNKDMMEDI;
		MHCKECCEIAH.DCCGIKDBLPO(MIGGHANBNOD).onClick = LJALMMDNCEM;
	}

	private void HLNLFOENPBN(GameObject PJIBLJBPEAO)
	{
		KGAHJENOMPF?.Invoke(this);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EABBMBCPHCK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemName");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		BJNFMPMMGFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_2");
		MHEFLNCCLNO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnInfo");
		LOHGHDGLFJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnInfo_1");
		MIGGHANBNOD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Available");
		DFIFKLFNIAP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESQuestInfoItem");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		NGGNHKNAJKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpComplete");
		BDGPDJHGJPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNeed");
		EAHOEDOBMJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAvailable");
		BBFNGCHBDKD = EBPOFLJGDIC.GMBACJEEACH<ClickResponseComponent>("mClickResponseComponent_Cast");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
	}
}
