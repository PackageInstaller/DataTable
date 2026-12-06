using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LCOOMCLBHIH : EHKDLBMHLFP
{
	[CompilerGenerated]
	private sealed class BAKLFEBNEIE
	{
		public LCOOMCLBHIH _003C_003E4__this;

		public uint currentExp;

		public uint maxExp;

		public BAKLFEBNEIE()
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
	private sealed class IGIOIGLLDFN
	{
		public float t2;

		public BAKLFEBNEIE CS_0024_003C_003E8__locals1;

		public IGIOIGLLDFN()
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

		internal void NNNANOAJAPF()
		{
			Tweener item = UITweenManager.IHLDOMCGNIF(CS_0024_003C_003E8__locals1._003C_003E4__this.AGOKBDPADPF, 0f, 1f * (float)CS_0024_003C_003E8__locals1.currentExp / (float)CS_0024_003C_003E8__locals1.maxExp, t2);
			CS_0024_003C_003E8__locals1._003C_003E4__this.IOHGDBGGIDG.Add(item);
		}

		internal void JIBCFJCHMDJ()
		{
			Tweener item = UITweenManager.IHLDOMCGNIF(CS_0024_003C_003E8__locals1._003C_003E4__this.AGOKBDPADPF, 0f, 1f * (float)CS_0024_003C_003E8__locals1.currentExp / (float)CS_0024_003C_003E8__locals1.maxExp, t2, 1, CS_0024_003C_003E8__locals1._003C_003E4__this.JGCLACJBHNA);
			CS_0024_003C_003E8__locals1._003C_003E4__this.IOHGDBGGIDG.Add(item);
		}
	}

	[CompilerGenerated]
	private sealed class HFNPDCIJFJK
	{
		public LCOOMCLBHIH _003C_003E4__this;

		public uint oldLv;

		public uint nowLv;

		internal void CDMDHKGOHFK(object o)
		{
			_003C_003E4__this.AHENCNPAIJJ.PDENLNGLEIE();
			Singleton<MessageSystemEx>.Instance.SendMessage(1507u, _003C_003E4__this, new JMILEDEKDOA
			{
				JIGEFNHJBBE = oldLv,
				KHCFIGIJBHG = nowLv
			});
		}

		public HFNPDCIJFJK()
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

		internal void FBJCDGLEIPK(object o)
		{
			_003C_003E4__this.BLNADMDHGNK();
		}
	}

	private const float JDIJEPMGHOP = 0.33f;

	private uint JDELLKJPCJH;

	private long DFENLGALDEA;

	private uint JOPOGGBKPBI;

	private bool EHDDFOIOAHJ;

	private uint PFGKKCKIOBP;

	private KPNNKECJIHH DEMMALOEABI;

	private KPNNKECJIHH AEAMDMJPACH;

	private AJKNCHEJGEA PJOGHMJAEKE;

	private AJKNCHEJGEA DJEMLPMJNFH;

	private static readonly int HPALMIHMAEK = Animator.StringToHash("Tab_FadeIn");

	private EOMBKNCPDIA AKKLHLOAGDA;

	private NJBOBGEGNCE AHENCNPAIJJ;

	private List<Tweener> IOHGDBGGIDG = new List<Tweener>();

	private static readonly int LNNBOHFMPEA = Animator.StringToHash("LvUp");

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild HOLHMFNBPMM;

	private UICountdown PHMLIIEKBBP;

	private Image AGOKBDPADPF;

	private Text GAPBBEOBNKF;

	private Text AMFPGGLMNAH;

	private Button GHDMDAPFCCB;

	private RectTransform EENBOOLBAAF;

	private RectTransform LHFEHHJOINI;

	private RectTransform LKBMOPHHCME;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private RectTransform MAPPKGKABIM;

	private Animator CDKLJFPEHBG;

	private Image MADPLHPMFOF;

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JGCLACJBHNA()
	{
		HFNPDCIJFJK CS_0024_003C_003E8__locals8 = new HFNPDCIJFJK();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CDKLJFPEHBG.SetTrigger(LNNBOHFMPEA);
		CS_0024_003C_003E8__locals8.oldLv = JOPOGGBKPBI;
		CS_0024_003C_003E8__locals8.nowLv = Singleton<DKLFMKBIOFE>.Instance.PCMDHFCFMHC(JDELLKJPCJH);
		ADCEMEHOMOE(6, (object o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.BLNADMDHGNK();
		});
		JMNKAHAFJKC(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.AHENCNPAIJJ.PDENLNGLEIE();
			Singleton<MessageSystemEx>.Instance.SendMessage(1507u, CS_0024_003C_003E8__locals8._003C_003E4__this, new JMILEDEKDOA
			{
				JIGEFNHJBBE = CS_0024_003C_003E8__locals8.oldLv,
				KHCFIGIJBHG = CS_0024_003C_003E8__locals8.nowLv
			});
		});
	}

	private void BLNADMDHGNK()
	{
		uint num = Singleton<DKLFMKBIOFE>.Instance.PCMDHFCFMHC(JDELLKJPCJH);
		float num2 = Mathf.Floor((float)num / 10f);
		uint num3 = num % 10;
		GAPBBEOBNKF.text = $"<color=#ddc68eff>{num2}</color><color=#faedcdff>{num3}</color>";
		JOPOGGBKPBI = num;
		uint num4 = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(JDELLKJPCJH).FKPGHKAGIDK;
		uint num5 = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num4).PCMMOEJPPCC;
		EHDDFOIOAHJ = num >= num5;
		GHDMDAPFCCB.gameObject.SetActive(value: false);
		EENBOOLBAAF.gameObject.SetActive(EHDDFOIOAHJ);
		uint num6 = Singleton<DKLFMKBIOFE>.Instance.JAIJLELCBJJ(JDELLKJPCJH);
		uint num7 = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num4).BLJJGAPPFFH;
		uint num8 = (EHDDFOIOAHJ ? num7 : num6);
		AMFPGGLMNAH.text = $"{num8}/{num7}";
		AGOKBDPADPF.fillAmount = (EHDDFOIOAHJ ? 1f : ((float)num6 * 1f / (float)num7));
		MADPLHPMFOF.fillAmount = AGOKBDPADPF.fillAmount;
		PFGKKCKIOBP = num6;
	}

	private void BLHIOCGADKP()
	{
		for (int num = IOHGDBGGIDG.Count - 1; num >= 0; num--)
		{
			Tweener tweener = IOHGDBGGIDG.get_Item(num);
			if (tweener != null)
			{
				UITweenManager.KIGGLBFMIML(tweener);
			}
		}
		IOHGDBGGIDG.Clear();
	}

	private void GMCGABNEMKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AKKLHLOAGDA.GGELIJPMELK();
		JAHGGNPOHHP();
	}

	private void BFMLDBBMELJ()
	{
		ScrollListChild component = HOLHMFNBPMM.GetComponent<ScrollListChild>();
		Transform iIHMKDNGOAA = component.GHHMGPGKEBD();
		DEMMALOEABI = new KPNNKECJIHH(iIHMKDNGOAA, 0u);
		DEMMALOEABI.MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(260123));
		DEMMALOEABI.JOPOBCPDHCB((GameObject BPHHALPPCME) =>
		{
			CDKLJFPEHBG.SetTrigger(HPALMIHMAEK);
			DCPJGDMILIP("reward");
		});
		DEMMALOEABI.MKOJKNBKGLE(Singleton<DKLFMKBIOFE>.Instance.NCFECPAOMHA(JDELLKJPCJH) != 0);
		AHENCNPAIJJ.OMNCNFGADNN(DEMMALOEABI);
		Transform iIHMKDNGOAA2 = component.GHHMGPGKEBD();
		AEAMDMJPACH = new KPNNKECJIHH(iIHMKDNGOAA2, 0u);
		AEAMDMJPACH.MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(260124));
		AEAMDMJPACH.JOPOBCPDHCB((GameObject BPHHALPPCME) =>
		{
			CDKLJFPEHBG.SetTrigger(HPALMIHMAEK);
			DCPJGDMILIP("mission");
		});
		AEAMDMJPACH.MKOJKNBKGLE(Singleton<DKLFMKBIOFE>.Instance.KCALGMINMLD(JDELLKJPCJH) != 0);
		AKKLHLOAGDA.OMNCNFGADNN(AEAMDMJPACH);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDELLKJPCJH);
		PHMLIIEKBBP.gameObject.SetActive(dataById.HBMLFNDPLMN != 1);
		if (dataById.HBMLFNDPLMN != 1)
		{
			PHMLIIEKBBP.GMBABDPHHIL(DFENLGALDEA);
		}
		AHENCNPAIJJ = new NJBOBGEGNCE(LHFEHHJOINI);
		AKKLHLOAGDA = new EOMBKNCPDIA(LKBMOPHHCME);
		OJEBPCEDGBL();
		BLNADMDHGNK();
		BFMLDBBMELJ();
		PEFEECLIDJG();
		DCPJGDMILIP("reward");
	}

	private void FHFFPEKHGMJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1506u, ACNKGBNPHEM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1511u, GMCGABNEMKO);
	}

	public LCOOMCLBHIH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			EAPEDGBEHOM eAPEDGBEHOM = (EAPEDGBEHOM)BLBAOLKJKLI.CEGOMBCLFEM;
			JDELLKJPCJH = eAPEDGBEHOM.HADLJHNHFNC;
			DFENLGALDEA = eAPEDGBEHOM.ONICPOLHFEP;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		AEAMDMJPACH.MHEEICBDOEE();
		DEMMALOEABI.MHEEICBDOEE();
		AHENCNPAIJJ?.MHEEICBDOEE();
		AKKLHLOAGDA?.MHEEICBDOEE();
		FHFFPEKHGMJ();
	}

	private void JAHGGNPOHHP()
	{
		BAKLFEBNEIE bAKLFEBNEIE = new BAKLFEBNEIE();
		bAKLFEBNEIE._003C_003E4__this = this;
		if (EHDDFOIOAHJ)
		{
			return;
		}
		JFLHPHNNKIF();
		BLHIOCGADKP();
		bAKLFEBNEIE.currentExp = Singleton<DKLFMKBIOFE>.Instance.JAIJLELCBJJ(JDELLKJPCJH);
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(JDELLKJPCJH).FKIOEOAJBEB;
		bAKLFEBNEIE.maxExp = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).BLJJGAPPFFH;
		uint num2 = Singleton<DKLFMKBIOFE>.Instance.PCMDHFCFMHC(JDELLKJPCJH);
		if (JOPOGGBKPBI != num2)
		{
			IGIOIGLLDFN CS_0024_003C_003E8__locals18 = new IGIOIGLLDFN();
			CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1 = bAKLFEBNEIE;
			float mKLGCENPBKL = (1f - 1f * (float)PFGKKCKIOBP / (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.maxExp) * 0.33f;
			CS_0024_003C_003E8__locals18.t2 = 1f * (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.currentExp / (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.maxExp * 0.33f;
			Tweener item = UITweenManager.IHLDOMCGNIF(AGOKBDPADPF, 1f * (float)PFGKKCKIOBP / (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.maxExp, 1f, mKLGCENPBKL, 1, () =>
			{
				Tweener item5 = UITweenManager.IHLDOMCGNIF(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1._003C_003E4__this.AGOKBDPADPF, 0f, 1f * (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.currentExp / (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.maxExp, CS_0024_003C_003E8__locals18.t2, 1, CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1._003C_003E4__this.JGCLACJBHNA);
				CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1._003C_003E4__this.IOHGDBGGIDG.Add(item5);
			});
			IOHGDBGGIDG.Add(item);
			Tweener item2 = UITweenManager.IHLDOMCGNIF(AGOKBDPADPF, 1f * (float)PFGKKCKIOBP / (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.maxExp, 1f, mKLGCENPBKL, 1, () =>
			{
				Tweener item5 = UITweenManager.IHLDOMCGNIF(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1._003C_003E4__this.AGOKBDPADPF, 0f, 1f * (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.currentExp / (float)CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.maxExp, CS_0024_003C_003E8__locals18.t2);
				CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1._003C_003E4__this.IOHGDBGGIDG.Add(item5);
			});
			IOHGDBGGIDG.Add(item2);
		}
		else
		{
			float num3 = 1f * (float)PFGKKCKIOBP / (float)bAKLFEBNEIE.maxExp;
			float num4 = 1f * (float)bAKLFEBNEIE.currentExp / (float)bAKLFEBNEIE.maxExp;
			Tweener item3 = UITweenManager.IHLDOMCGNIF(AGOKBDPADPF, num3, num4, (num4 - num3) * 0.33f, 1, BLNADMDHGNK);
			IOHGDBGGIDG.Add(item3);
			Tweener item4 = UITweenManager.IHLDOMCGNIF(MADPLHPMFOF, num3, num4, (num4 - num3) * 0.33f);
			IOHGDBGGIDG.Add(item4);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HOLHMFNBPMM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Tab");
		PHMLIIEKBBP = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_time");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Buy");
		EENBOOLBAAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FullLv");
		LHFEHHJOINI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bp");
		LKBMOPHHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mission");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		MAPPKGKABIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Currency");
		CDKLJFPEHBG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mRoot_Animator");
		MADPLHPMFOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress2");
	}

	private void FGNAEAMHKMI(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
	}

	private void JFLHPHNNKIF()
	{
		PJOGHMJAEKE?.OFCHJEBIIKP();
		DJEMLPMJNFH?.OFCHJEBIIKP();
		PJOGHMJAEKE = null;
		DJEMLPMJNFH = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = CFGCMHLILLK;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = FGNAEAMHKMI;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void ACNKGBNPHEM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JAHGGNPOHHP();
	}

	[CompilerGenerated]
	private void MPGHJNDHJIL(GameObject BPHHALPPCME)
	{
		CDKLJFPEHBG.SetTrigger(HPALMIHMAEK);
		DCPJGDMILIP("mission");
	}

	private void CFGCMHLILLK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1506u, ACNKGBNPHEM);
		Singleton<MessageSystemEx>.Instance.AddListener(1511u, GMCGABNEMKO);
	}

	private void DCPJGDMILIP(string OBGCHNBPGJP)
	{
		bool flag = OBGCHNBPGJP == "reward";
		AEAMDMJPACH.GHFBIPNAGJM(flag);
		DEMMALOEABI.GHFBIPNAGJM(!flag);
		if (OBGCHNBPGJP == "reward")
		{
			AHENCNPAIJJ.NOPMBLMMANO(JDELLKJPCJH);
			AKKLHLOAGDA.LPEAOJJJELJ();
		}
		else
		{
			AKKLHLOAGDA.NOPMBLMMANO(JDELLKJPCJH);
			AHENCNPAIJJ.LPEAOJJJELJ();
		}
	}

	[CompilerGenerated]
	private void BMFCDNMBBCN(GameObject BPHHALPPCME)
	{
		CDKLJFPEHBG.SetTrigger(HPALMIHMAEK);
		DCPJGDMILIP("reward");
	}
}
