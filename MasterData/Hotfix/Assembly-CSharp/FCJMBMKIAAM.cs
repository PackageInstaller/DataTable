using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FCJMBMKIAAM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum MMHEMPGLPGF
	{
		SelectItem = 1,
		SelectRaidTimes
	}

	public enum GDFGKNDNOAO
	{
		All = 1,
		OnlyWeapon,
		OnlySkill
	}

	private OIJFLKHENML JPCDKDEOKMG;

	private int FDHCJKNILBD = -1;

	private int IJAEAPAKLHJ = -1;

	private int EOGFKKHGJMB;

	private int IKJKLJCAELN;

	private string LGOCDFFJHEE;

	private string LIENMJPCICH;

	private List<uint> PCDCPFOBCNP = new List<uint>();

	private EOKJBFKCOBG HPPPPPPECED;

	private uint MAHJHJGDPNO;

	private List<uint> ECFPKMBPGHC = new List<uint>();

	private List<uint> OLKHFABLEKI = new List<uint>();

	private int NCJIMHLOBKB;

	private int BLNIBAOGPNO;

	private int LBFBPJIOCCP;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private RectTransform ONAHKCACMHK;

	private RectTransform HIOPHBGNIJC;

	private Button HLBCLDBCECP;

	private Button OMBLGEKENFA;

	private Button EKLHLCICAGO;

	private Button MFOACPGPPMN;

	private Text OIEFHCGAAOA;

	private Button DODANKLOPFJ;

	private Slider CLABLAFDPMP;

	private Text IEPKCLBBHAJ;

	private Text NMOACOHKBKM;

	private Button MEINNPALLAK;

	private Animator BCEOKEGFEPC;

	private RectTransform PIMPKDBDMIC;

	private RectTransform MHNPHIAOFEN;

	private Text JDMHKFMEBOP;

	private Button EBKJPOHGDOK;

	private SuperGridScrollerController OGLGIEJGNMM;

	private ScrollListChild HHJHDONLOEM;

	private SuperGridScrollerController GMANLBHJGNL;

	private RectTransform MHMCADDNGHN;

	private RectTransform CHPFPMBLMHF;

	private RectTransform MBMDNDBLKEA;

	private Text MDPHBEDHNFI;

	private Image AEIEEMMGPFA;

	private Text MOEDAPCIJMG;

	private Text JNIFLDMOINM;

	private GFButton NCNBHIDMBIO;

	private GFButton DNFNLDMPNIL;

	private Animation ADHAJPCGNNK;

	private AutoScrollFade DGCBHFJCAIB;

	private AutoScrollFade BGNEDLEDLJB;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	private void KALBBNKJAAN(int IMBDBDFDNLH)
	{
		int num = NCJIMHLOBKB + IMBDBDFDNLH;
		if (num > BLNIBAOGPNO)
		{
			num = BLNIBAOGPNO;
		}
		else if (num < LBFBPJIOCCP)
		{
			num = LBFBPJIOCCP;
		}
		NCJIMHLOBKB = num;
		GJADOKBMBPA();
	}

	private void DPPLMCHMJPC(GameObject PJIBLJBPEAO)
	{
		if (FDHCJKNILBD < 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(310096);
		}
		else if (IJAEAPAKLHJ < 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(310097);
		}
		else
		{
			OIMGHIDDHGP(MMHEMPGLPGF.SelectRaidTimes);
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		KDKANLFBAIM obj = OIAPNLFMIFI.DMLAAAJAFLL as KDKANLFBAIM;
		obj.PKBKGFGNFBL(ECFPKMBPGHC.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, HNCAGCBCKOL);
		obj.KBHKCIHMBBK(FDHCJKNILBD);
		obj.GHFBIPNAGJM(MAHJHJGDPNO != 3);
	}

	private void DNLKHHPBGOE()
	{
		MHNPHIAOFEN.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (FDHCJKNILBD != -1 && IJAEAPAKLHJ != -1)
		{
			if (string.IsNullOrEmpty(LGOCDFFJHEE))
			{
				JDMHKFMEBOP.text = LIENMJPCICH;
				APDLLBJIDFD();
			}
			else if (string.IsNullOrEmpty(LIENMJPCICH))
			{
				JDMHKFMEBOP.text = LGOCDFFJHEE;
			}
			else
			{
				JDMHKFMEBOP.text = LGOCDFFJHEE + "/" + LIENMJPCICH;
				APDLLBJIDFD();
			}
		}
	}

	private void IEHPGLEKBFG(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		KDKANLFBAIM obj = OIAPNLFMIFI.DMLAAAJAFLL as KDKANLFBAIM;
		obj.OEHEAAEPNHH(OLKHFABLEKI.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, MAHJHJGDPNO, HNHDFENCAME);
		obj.FFLMFPGPGGM(IJAEAPAKLHJ);
		obj.GHFBIPNAGJM(MAHJHJGDPNO != 2);
	}

	private void APDLLBJIDFD()
	{
		foreach (uint item in PCDCPFOBCNP)
		{
			CENFLCBEMEH dataById = LKPKEOCIFAI.BHEBNFEPJCF.GetDataById(item, ignoreEmpty: true);
			MNBCNOONEKO dataById2 = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(dataById.DGOKKNPPEGN);
			Image component = MHNPHIAOFEN.GetComponent<Image>();
			if (component != null)
			{
				component.sprite = APCFNMEIDEM.IDCLFCHCJHK("WeaponPart", dataById2.HOLIGFLIEDK);
			}
			MHNPHIAOFEN.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void MNCKMCIDAGP(List<uint> NAEGAPEOPEP)
	{
		if (NAEGAPEOPEP.Count > 0)
		{
			uint num = NAEGAPEOPEP.get_Item(0);
			CENFLCBEMEH dataById = LKPKEOCIFAI.BHEBNFEPJCF.GetDataById(num);
			MNBCNOONEKO dataById2 = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(dataById.DGOKKNPPEGN);
			MOEDAPCIJMG.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			AEIEEMMGPFA.sprite = APCFNMEIDEM.IDCLFCHCJHK("WeaponPart", dataById2.HOLIGFLIEDK);
			int num2 = int.MaxValue;
			int num3 = int.MinValue;
			string text = "";
			string format = "{0}-{1}";
			foreach (KeyValuePair<uint, uint> item in dataById2.APBCANINJON)
			{
				foreach (uint item2 in LKPKEOCIFAI.AHKNLMHNHPF.GetDataById(item.Value).BJHIGAPDGBP)
				{
					int b = LKPKEOCIFAI.DNBMFFEAHPA.GetDataById(item2).FBNKEMMANKE[0];
					num3 = Mathf.Max(num3, b);
					num2 = Mathf.Min(num2, b);
				}
				string format2 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(item.Value).JPINLMMEIFF.EFBNCCHMFCE;
				if (num2 != num3)
				{
					string arg = string.Format(format, num2, num3);
					text = string.Format(format2, arg);
				}
				else
				{
					text = string.Format(format2, num2);
				}
			}
			JNIFLDMOINM.text = text;
		}
		CHPFPMBLMHF.KJKHOEOBEPE(NAEGAPEOPEP.Count > 0);
		MBMDNDBLKEA.KJKHOEOBEPE(NAEGAPEOPEP.Count == 0);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BKDNJENJLDB(GameObject PJIBLJBPEAO)
	{
		KALBBNKJAAN(LBFBPJIOCCP - NCJIMHLOBKB);
	}

	private void NNHIIEKMBGE(GameObject PJIBLJBPEAO)
	{
		OIMGHIDDHGP(MMHEMPGLPGF.SelectItem);
	}

	private void JHBAJHILPLI()
	{
		int a = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(JPCDKDEOKMG.IHCHOJFOAAJ, KAFGHMIAFED: true, 0L);
		BLNIBAOGPNO = Mathf.Min(a, (int)HPPPPPPECED.KBLLONENJPE);
		LBFBPJIOCCP = ((BLNIBAOGPNO >= 1) ? 1 : 0);
		EKLHLCICAGO.interactable = true;
		CLABLAFDPMP.minValue = LBFBPJIOCCP;
		CLABLAFDPMP.maxValue = BLNIBAOGPNO;
		CLABLAFDPMP.value = LBFBPJIOCCP;
		IEPKCLBBHAJ.text = LBFBPJIOCCP.ToString();
		NMOACOHKBKM.text = BLNIBAOGPNO.ToString();
		NCJIMHLOBKB = LBFBPJIOCCP;
		CLABLAFDPMP.onValueChanged.AddListener((float IMBDBDFDNLH) =>
		{
			KIHFBEBELMJ(IMBDBDFDNLH);
		});
		KALBBNKJAAN(0);
		MDPHBEDHNFI.text = JPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE;
	}

	private void LIKEONOKIPK(KDKANLFBAIM OIAPNLFMIFI)
	{
		if (FDHCJKNILBD == OIAPNLFMIFI.JBLJNNEPGBL)
		{
			FDHCJKNILBD = -1;
			LGOCDFFJHEE = "";
			EOGFKKHGJMB = -1;
		}
		else
		{
			FDHCJKNILBD = (int)OIAPNLFMIFI.JBLJNNEPGBL;
			LGOCDFFJHEE = OIAPNLFMIFI.NNBOIDGFDBO;
			EOGFKKHGJMB = OIAPNLFMIFI.COACHGFPJNP;
		}
	}

	private void EJHOIGDHNOI()
	{
		OIEFHCGAAOA.text = NCJIMHLOBKB.ToString();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		HPPPPPPECED = LKPKEOCIFAI.CFMKKBIONNH.GetDataById(JPCDKDEOKMG.IHCHOJFOAAJ);
		MAHJHJGDPNO = HPPPPPPECED.PAPJDGEPNMB;
		IAJFEMCJLID();
		JHBAJHILPLI();
		OGLGIEJGNMM.FNDPOPNPFMI = KFPHNKPNIPP;
		OGLGIEJGNMM.PLPAJEHLGFB = IBKHNIKNMJB;
		GMANLBHJGNL.FNDPOPNPFMI = IDCKPAMIBAN;
		GMANLBHJGNL.PLPAJEHLGFB = IEHPGLEKBFG;
		OGLGIEJGNMM.NDHGHLJMJKB = ECFPKMBPGHC.Count;
		GMANLBHJGNL.NDHGHLJMJKB = OLKHFABLEKI.Count;
		CHPFPMBLMHF.KJKHOEOBEPE(JLDANEKNAAH: false);
		MBMDNDBLKEA.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OGLGIEJGNMM.OOBMAFNFHCM();
		GMANLBHJGNL.OOBMAFNFHCM();
		GMANLBHJGNL.KJKHOEOBEPE(OLKHFABLEKI.Count > 0);
		MHMCADDNGHN.KJKHOEOBEPE(OLKHFABLEKI.Count == 0);
		OIMGHIDDHGP(MMHEMPGLPGF.SelectItem);
	}

	private void GJADOKBMBPA()
	{
		EJHOIGDHNOI();
		MCMEDHELELM();
		NKDBLKLLPLM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void HNCAGCBCKOL(KDKANLFBAIM OIAPNLFMIFI)
	{
		int eOGFKKHGJMB = EOGFKKHGJMB;
		LIKEONOKIPK(OIAPNLFMIFI);
		LoopGridViewItem loopGridViewItem = OGLGIEJGNMM.LKJODPPBHEN(EOGFKKHGJMB);
		if (loopGridViewItem != null)
		{
			(loopGridViewItem.DMLAAAJAFLL as KDKANLFBAIM).KBHKCIHMBBK(FDHCJKNILBD);
		}
		LoopGridViewItem loopGridViewItem2 = OGLGIEJGNMM.LKJODPPBHEN(eOGFKKHGJMB);
		if (loopGridViewItem2 != null)
		{
			(loopGridViewItem2.DMLAAAJAFLL as KDKANLFBAIM).KBHKCIHMBBK(FDHCJKNILBD);
		}
	}

	private void OIMGHIDDHGP(MMHEMPGLPGF DCNCKLOKFJM)
	{
		ONAHKCACMHK.KJKHOEOBEPE(DCNCKLOKFJM == MMHEMPGLPGF.SelectItem);
		HIOPHBGNIJC.KJKHOEOBEPE(DCNCKLOKFJM == MMHEMPGLPGF.SelectRaidTimes);
		OMBLGEKENFA.transform.parent.EJIOKCJNFOL(DCNCKLOKFJM == MMHEMPGLPGF.SelectRaidTimes);
		MFOACPGPPMN.transform.parent.EJIOKCJNFOL(DCNCKLOKFJM == MMHEMPGLPGF.SelectItem);
		HLBCLDBCECP.transform.parent.EJIOKCJNFOL(DCNCKLOKFJM == MMHEMPGLPGF.SelectItem);
		EKLHLCICAGO.transform.parent.EJIOKCJNFOL(DCNCKLOKFJM == MMHEMPGLPGF.SelectRaidTimes);
		int value = ((DCNCKLOKFJM != MMHEMPGLPGF.SelectItem) ? 1 : 0);
		BCEOKEGFEPC.SetInteger("Switch", value);
		if (DCNCKLOKFJM == MMHEMPGLPGF.SelectRaidTimes)
		{
			DNLKHHPBGOE();
		}
		else if (DCNCKLOKFJM == MMHEMPGLPGF.SelectRaidTimes)
		{
			ADHAJPCGNNK.Play();
			OGLGIEJGNMM.HCGEOCMKBIB();
			GMANLBHJGNL.HCGEOCMKBIB();
		}
	}

	private void MCMEDHELELM()
	{
		CLABLAFDPMP.value = NCJIMHLOBKB;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		HIOPHBGNIJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Consume");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		OIEFHCGAAOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CompoundNum");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reduce");
		CLABLAFDPMP = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider");
		IEPKCLBBHAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MinNum");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Increase");
		BCEOKEGFEPC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Title");
		PIMPKDBDMIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DropInfo");
		MHNPHIAOFEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPart");
		JDMHKFMEBOP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SelectSuitName");
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		OGLGIEJGNMM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mLoopGridView_ItemList");
		HHJHDONLOEM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftContent");
		GMANLBHJGNL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mLoopGridView_PartSkillList");
		MHMCADDNGHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartSkillTextEmpty");
		CHPFPMBLMHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DescriptionList");
		MBMDNDBLKEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DescTextEmpty");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		AEIEEMMGPFA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeponPart");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		NCNBHIDMBIO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MinBtn");
		DNFNLDMPNIL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_MaxBtn");
		ADHAJPCGNNK = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Info");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		BGNEDLEDLJB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_ContentRight");
	}

	private void FDGGNKEMDLF(GameObject PJIBLJBPEAO)
	{
		KALBBNKJAAN(BLNIBAOGPNO - NCJIMHLOBKB);
	}

	public FCJMBMKIAAM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JPCDKDEOKMG = BLBAOLKJKLI.CEGOMBCLFEM as OIJFLKHENML;
	}

	private void EAIELJDFLDI()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		EBKJPOHGDOK.HNHNMLLJGOI(PMFPKGHKKNI);
		HLBCLDBCECP.HNHNMLLJGOI(PMFPKGHKKNI);
		EKLHLCICAGO.HNHNMLLJGOI(DHKANLEIBBF);
		DODANKLOPFJ.HNHNMLLJGOI(KPHALPGMHAH);
		MEINNPALLAK.HNHNMLLJGOI(MJPAFFIBBCO);
		OMBLGEKENFA.HNHNMLLJGOI(NNHIIEKMBGE);
		MFOACPGPPMN.HNHNMLLJGOI(DPPLMCHMJPC);
		NCNBHIDMBIO.HNHNMLLJGOI(BKDNJENJLDB);
		DNFNLDMPNIL.HNHNMLLJGOI(FDGGNKEMDLF);
	}

	[CompilerGenerated]
	private void LJNDPBIDMCJ(float IMBDBDFDNLH)
	{
		KIHFBEBELMJ(IMBDBDFDNLH);
	}

	private void KIHFBEBELMJ(float IMBDBDFDNLH)
	{
		int iMBDBDFDNLH = Mathf.CeilToInt(CLABLAFDPMP.value) - NCJIMHLOBKB;
		KALBBNKJAAN(iMBDBDFDNLH);
	}

	[CompilerGenerated]
	private void ACDICMOPJEB(int JDDALMNFPKL)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
			/*Error near IL_0003: Not a type handle*/;
		}
		_ = 1;
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MJPAFFIBBCO(GameObject PJIBLJBPEAO)
	{
		KALBBNKJAAN(1);
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		OFKKIJKFKDA dataById = LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(21L);
		if (dataById != null)
		{
			int kOKKEMABOMA = (int)dataById.BJHIGAPDGBP[0];
			if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO(kOKKEMABOMA, NCJIMHLOBKB))
			{
				return;
			}
		}
		EKLHLCICAGO.interactable = false;
		Singleton<EEDEOLNDCFF>.Instance.GNGPMMMJHOH(JPCDKDEOKMG.IHCHOJFOAAJ, (uint)FDHCJKNILBD, (uint)IJAEAPAKLHJ, (uint)NCJIMHLOBKB, (int JDDALMNFPKL) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				_ = 1;
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
			/*Error near IL_0003: Not a type handle*/;
		});
	}

	private void KPHALPGMHAH(GameObject PJIBLJBPEAO)
	{
		KALBBNKJAAN(-1);
	}

	private void IAJFEMCJLID()
	{
		OLKHFABLEKI.Clear();
		ECFPKMBPGHC.Clear();
		if (MAHJHJGDPNO == 1)
		{
			OLKHFABLEKI.AddRange(HPPPPPPECED.CJKKIJMKKHP);
			ECFPKMBPGHC.AddRange(HPPPPPPECED.CFMHCDOJPNJ.Keys);
		}
		else if (MAHJHJGDPNO == 2)
		{
			foreach (MNBCNOONEKO item in LKPKEOCIFAI.NIGAIOEHJCM.GetList())
			{
				CENFLCBEMEH dataById = LKPKEOCIFAI.BHEBNFEPJCF.GetDataById(item.BJHIGAPDGBP);
				if (dataById != null)
				{
					OLKHFABLEKI.Add(dataById.IHCHOJFOAAJ);
				}
			}
			ECFPKMBPGHC.AddRange(HPPPPPPECED.CFMHCDOJPNJ.Keys);
			IJAEAPAKLHJ = 0;
		}
		else if (MAHJHJGDPNO == 3)
		{
			OLKHFABLEKI.AddRange(HPPPPPPECED.CJKKIJMKKHP);
			foreach (EPNHOJCKGEP item2 in LKPKEOCIFAI.DDJCIOEBNLP.GetList())
			{
				ECFPKMBPGHC.Add(item2.LKKDKMMMOKM);
			}
			FDHCJKNILBD = 0;
		}
		ECFPKMBPGHC.Sort();
	}

	private void MIKIHILABJD(KDKANLFBAIM OIAPNLFMIFI)
	{
		if (IJAEAPAKLHJ == OIAPNLFMIFI.HNAELPHPOGE)
		{
			IKJKLJCAELN = -1;
			IJAEAPAKLHJ = -1;
			LIENMJPCICH = "";
			PCDCPFOBCNP = new List<uint>();
		}
		else
		{
			IKJKLJCAELN = OIAPNLFMIFI.COACHGFPJNP;
			IJAEAPAKLHJ = (int)OIAPNLFMIFI.HNAELPHPOGE;
			LIENMJPCICH = OIAPNLFMIFI.NNBOIDGFDBO;
			PCDCPFOBCNP = OIAPNLFMIFI.FABHDCLDLLE;
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0x77*/;
	}

	private void HNHDFENCAME(KDKANLFBAIM OIAPNLFMIFI)
	{
		int iKJKLJCAELN = IKJKLJCAELN;
		MIKIHILABJD(OIAPNLFMIFI);
		MNCKMCIDAGP(PCDCPFOBCNP);
		LoopGridViewItem loopGridViewItem = GMANLBHJGNL.LKJODPPBHEN(IKJKLJCAELN);
		if (loopGridViewItem != null)
		{
			(loopGridViewItem.DMLAAAJAFLL as KDKANLFBAIM).FFLMFPGPGGM(IJAEAPAKLHJ);
		}
		LoopGridViewItem loopGridViewItem2 = GMANLBHJGNL.LKJODPPBHEN(iKJKLJCAELN);
		if (loopGridViewItem2 != null)
		{
			(loopGridViewItem2.DMLAAAJAFLL as KDKANLFBAIM).FFLMFPGPGGM(IJAEAPAKLHJ);
		}
	}

	private void NKDBLKLLPLM()
	{
		DODANKLOPFJ.NPHPGCCJMMO(NCJIMHLOBKB != LBFBPJIOCCP);
		NCNBHIDMBIO.NPHPGCCJMMO(NCJIMHLOBKB != LBFBPJIOCCP);
		MEINNPALLAK.NPHPGCCJMMO(NCJIMHLOBKB != BLNIBAOGPNO);
		DNFNLDMPNIL.NPHPGCCJMMO(NCJIMHLOBKB != BLNIBAOGPNO);
	}

	private void IDCKPAMIBAN(LoopGridViewItem FJBGLHBOJJI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0x77*/;
	}
}
