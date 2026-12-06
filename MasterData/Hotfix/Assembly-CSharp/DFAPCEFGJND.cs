using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DFAPCEFGJND
{
	public class LABGLBAKELE
	{
		public MKMOGDHAEGO JIELCEJALFO;

		public uint BJBBGOFLBJE;

		public CAAHGJBFEFC BDCMIACAKOL;

		public int JGHOMMNALCB;

		public LABGLBAKELE()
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

		public LABGLBAKELE(LABGLBAKELE BLBAOLKJKLI)
		{
			JIELCEJALFO = BLBAOLKJKLI.JIELCEJALFO;
			BJBBGOFLBJE = BLBAOLKJKLI.BJBBGOFLBJE;
			BDCMIACAKOL = BLBAOLKJKLI.BDCMIACAKOL;
			JGHOMMNALCB = BLBAOLKJKLI.JGHOMMNALCB;
		}
	}

	[CompilerGenerated]
	private sealed class DDBHCMCMFKP
	{
		public DFAPCEFGJND _003C_003E4__this;

		public Action callback;

		internal void OJNOIAKLBJE()
		{
			_003C_003E4__this.ABGOFFNCEFH();
			callback?.Invoke();
		}

		public DDBHCMCMFKP()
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

	public LABGLBAKELE DDFILLABJKL;

	private bool FMGEPDCNEAK;

	private CCLIEPEBJPB EFFHJMDBPBN;

	private MKMOGDHAEGO EDADJGOPHPM;

	private CAAHGJBFEFC LPHBOLBOODK;

	private uint NKFJEKDKFCE;

	private static readonly int HHKLOIEDMJP = Animator.StringToHash("Equiped");

	private BDDICLOEIAF KPPENMMIOOH;

	private int GBFDGLCHEBG;

	private uint MMFIBCJPGDC;

	private bool MIJOPJGBOJB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private RectTransform HCCCMKBBEIF;

	private RectTransform MGOALNKMNMG;

	private RectTransform LEAPOPOMDDH;

	private RectTransform BKIKJJGABIC;

	private Image HJJFKAAPBBD;

	private Image MFKJAPBBBAB;

	private Image EABEEILBJEL;

	private RectTransform NGAHDLCHJLE;

	private RectTransform BLDJJFDKDJN;

	private Image HBCJPIAOKCG;

	private RectTransform LKCDKLIHMMK;

	private RectTransform ALBHEGCOMKJ;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private RectTransform NDKDJMEBOGA;

	private Image CFAMFLFHAGL;

	public MKMOGDHAEGO JIELCEJALFO => EDADJGOPHPM;

	public uint FEFPCADDDLG => EDADJGOPHPM?.PLHCMMLOBOE ?? 0;

	public CAAHGJBFEFC BDCMIACAKOL => LPHBOLBOODK;

	public uint BJBBGOFLBJE => NKFJEKDKFCE;

	public BDDICLOEIAF JBDEIJDNHBI => KPPENMMIOOH;

	public int JGHOMMNALCB => GBFDGLCHEBG;

	public bool DKNLENBBHBE => MIJOPJGBOJB;

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		DDBHCMCMFKP CS_0024_003C_003E8__locals4 = new DDBHCMCMFKP();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		FFMKONOGMHJ.LIBEDOBEFKF();
		FFMKONOGMHJ.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.ABGOFFNCEFH();
			CS_0024_003C_003E8__locals4.callback?.Invoke();
		});
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		FFMKONOGMHJ.interactable = !AEGBDPPNNHC;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KOABEMLGAEJ()
	{
		OKDGDDLGOAH();
	}

	public void GODIHICHAIF(bool MNMKMBNPPPM)
	{
		BLDJJFDKDJN.gameObject.JMHGAPHAOEO(MNMKMBNPPPM);
		LKCDKLIHMMK.gameObject.JMHGAPHAOEO(MNMKMBNPPPM);
	}

	public void HGPHAOJIIHC(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		EFFHJMDBPBN = GCJKPDLBMCJ;
		APCFNMEIDEM.CMJHGGJAGLG(GCJKPDLBMCJ.EHMICKMMKBJ.NOBCMDINGBN, HBCJPIAOKCG, LEMLBJJJKHP: false);
		HLDGPLJJOGI(EFFHJMDBPBN.OBBAMKMGCNE, -1, EFFHJMDBPBN.NLCEOGLCJCH);
	}

	public void ILFCCKDIDPC(bool HAGLNLAFGNA)
	{
		MGOALNKMNMG.gameObject.JMHGAPHAOEO(HAGLNLAFGNA);
	}

	public DFAPCEFGJND(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public DFAPCEFGJND(ScrollListChild FPOBJFHKGJI, Transform IIHMKDNGOAA = null)
	{
		if (null == IIHMKDNGOAA)
		{
			IIHMKDNGOAA = FPOBJFHKGJI.GHHMGPGKEBD();
		}
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void ABGOFFNCEFH()
	{
		if (EDADJGOPHPM != null && Singleton<KOBBPNOHLFJ>.Instance.DKNLENBBHBE(EDADJGOPHPM) && JBDEIJDNHBI == BDDICLOEIAF.Unlock)
		{
			Singleton<KOBBPNOHLFJ>.Instance.CLGDIFCFAFL(NKFJEKDKFCE, MMFIBCJPGDC);
			MAIFJPCNBGP(IDJOLHPECMD: false);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void HLDGPLJJOGI(uint LCNCFIPHIMH, int JFDBEBMJNEE = -1, uint LKJJDDCIOML = 0u)
	{
		DDFILLABJKL = new LABGLBAKELE();
		DDFILLABJKL.BJBBGOFLBJE = LCNCFIPHIMH;
		GBFDGLCHEBG = JFDBEBMJNEE;
		DDFILLABJKL.JGHOMMNALCB = JFDBEBMJNEE;
		NKFJEKDKFCE = LCNCFIPHIMH;
		MMFIBCJPGDC = LKJJDDCIOML;
		LEAPOPOMDDH.gameObject.JMHGAPHAOEO(!FMGEPDCNEAK && LCNCFIPHIMH == 0);
		BKIKJJGABIC.gameObject.JMHGAPHAOEO(FMGEPDCNEAK || LCNCFIPHIMH != 0);
		if (LCNCFIPHIMH == 0)
		{
			EDADJGOPHPM = null;
			KNLOEPNJDIK.SetBool(HHKLOIEDMJP, value: false);
			KPPENMMIOOH = BDDICLOEIAF.Unlock;
			NGAHDLCHJLE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			ALBHEGCOMKJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CFAMFLFHAGL.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/GeneralUI/Icon_WeaponPaint"));
		}
		else
		{
			KNLOEPNJDIK.SetBool(HHKLOIEDMJP, value: true);
			EDADJGOPHPM = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(LCNCFIPHIMH);
			DDFILLABJKL.JIELCEJALFO = EDADJGOPHPM;
			LPHBOLBOODK = LKPKEOCIFAI.BDFGLDMDAMM.GetDataById(EDADJGOPHPM.OMOIMIHMAFF);
			DDFILLABJKL.BDCMIACAKOL = LPHBOLBOODK;
			MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(EDADJGOPHPM.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
			HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ(EDADJGOPHPM.LLHOLOLDGHL, HJJFKAAPBBD.color.a);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(LCNCFIPHIMH);
			if (dataById != null)
			{
				APCFNMEIDEM.JEIEKOIDMOJ(dataById.HJANMMINPGN, EABEEILBJEL);
			}
			CFAMFLFHAGL?.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(EDADJGOPHPM.GEELFIJMOKP ? "UIRes/Sprites/GeneralUI/Icon_WeaponPaint_Effect" : "UIRes/Sprites/GeneralUI/Icon_WeaponPaint"));
			OKDGDDLGOAH();
		}
		MAIFJPCNBGP();
	}

	public void MAIFJPCNBGP(bool IDJOLHPECMD)
	{
		NDKDJMEBOGA.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void OKDGDDLGOAH()
	{
		uint bGODAFHIKFL = EDADJGOPHPM.PLHCMMLOBOE;
		uint eICKOKPLAJM = EDADJGOPHPM.CHNGIMPJNKH;
		MapField<uint, uint> mapField = EDADJGOPHPM.CICBJAGANKJ;
		uint cDKEJCCFJEC = EDADJGOPHPM.FABHGKBLCDP;
		KPPENMMIOOH = Singleton<KOBBPNOHLFJ>.Instance.ANFDELIIEHL(PGHELPOPBDP.BNDAEIADJFA.Weapon, EDADJGOPHPM.IHCHOJFOAAJ, bGODAFHIKFL, eICKOKPLAJM, mapField, cDKEJCCFJEC);
		NGAHDLCHJLE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ALBHEGCOMKJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (JBDEIJDNHBI == BDDICLOEIAF.Lock || JBDEIJDNHBI == BDDICLOEIAF.CanUnlock)
		{
			NGAHDLCHJLE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else if (JBDEIJDNHBI == BDDICLOEIAF.GoBuy)
		{
			ALBHEGCOMKJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			KeyValuePair<uint, uint> keyValuePair = mapField.First();
			APCFNMEIDEM.KCDPEBICDPI((int)keyValuePair.Key, GCLAMIDCKEG);
			ALECGJNLLNK.text = keyValuePair.Value.ToString();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		MGOALNKMNMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Frame");
		LEAPOPOMDDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoSkin");
		BKIKJJGABIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OnSkin");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		EABEEILBJEL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PartsIconE");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		HBCJPIAOKCG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_None");
		LKCDKLIHMMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChoosenLine");
		ALBHEGCOMKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Price");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		CFAMFLFHAGL = EBPOFLJGDIC.GMBACJEEACH<Image>("mIcon_WeaponPaint");
	}

	private void MAIFJPCNBGP()
	{
		if (EDADJGOPHPM == null)
		{
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MIJOPJGBOJB = Singleton<KOBBPNOHLFJ>.Instance.DKNLENBBHBE(EDADJGOPHPM);
		NDKDJMEBOGA.KJKHOEOBEPE(MIJOPJGBOJB);
	}

	public void KMBOGEGDBAG()
	{
		FMGEPDCNEAK = true;
	}
}
