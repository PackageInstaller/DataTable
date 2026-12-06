using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.UI;
using SuperScrollView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DGIFGBBOIAA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class HGIMGAPGBCB
	{
		public DGIFGBBOIAA _003C_003E4__this;

		public Action callback;

		internal float FEGIOOANKNA()
		{
			return _003C_003E4__this.PAKMKIAJCOH.alpha;
		}

		public HGIMGAPGBCB()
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

		internal void GAOOPNFJFHG(float value)
		{
			_003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}

		internal void FHIOKKIKCBN()
		{
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class PLDPJENJLPN
	{
		public DGIFGBBOIAA _003C_003E4__this;

		public NPLIGHAEAFB selectItem;

		public Action _003C_003E9__1;

		internal void EFEEMOEOPJG()
		{
			_003C_003E4__this.NDFNAJPKFPA(NPBPCCCKAEP: false);
			_003C_003E4__this.OHBFEAFPFJJ = null;
		}

		public PLDPJENJLPN()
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
	private sealed class CLHJOKJBCAI
	{
		public bool voiceUnLock;

		public uint needLevel;

		public PLDPJENJLPN CS_0024_003C_003E8__locals1;

		internal void BICOMKGPMGH(GameObject x)
		{
			if (voiceUnLock)
			{
				Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(2);
				if (!CS_0024_003C_003E8__locals1._003C_003E4__this.NIMLKOPJFIN)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.NIMLKOPJFIN = true;
					CS_0024_003C_003E8__locals1._003C_003E4__this.IGBLNABFKPG.OOBMAFNFHCM();
				}
				if (CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ != null)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.FDOMLCKCNDO();
					CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.GJOMIIPCOOI(JMIBAFKJDJF: false);
					CS_0024_003C_003E8__locals1._003C_003E4__this.NDFNAJPKFPA(NPBPCCCKAEP: false);
					if (CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.AEAEHDGCPHH.IHCHOJFOAAJ == CS_0024_003C_003E8__locals1.selectItem.AEAEHDGCPHH.IHCHOJFOAAJ)
					{
						CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ = null;
						return;
					}
				}
				CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ = CS_0024_003C_003E8__locals1.selectItem;
				CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.GJOMIIPCOOI(JMIBAFKJDJF: true);
				CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.DKHJHPCBNON(() =>
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.NDFNAJPKFPA(NPBPCCCKAEP: false);
					CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ = null;
				});
				CS_0024_003C_003E8__locals1._003C_003E4__this.NDFNAJPKFPA(NPBPCCCKAEP: true);
				CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.KHEIKIFJDMF(JMIBAFKJDJF: false);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300009), needLevel));
			}
		}

		public CLHJOKJBCAI()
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
	private sealed class BENEBIOACKF
	{
		public ANKPCLEFLPB tabItem;

		public DGIFGBBOIAA _003C_003E4__this;

		public BENEBIOACKF()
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

		internal void BIOLKCLNKFE(GameObject x)
		{
			_003C_003E4__this.NJIKOPLIDJD(tabItem.JFDBEBMJNEE);
		}
	}

	private NLLOAOELOLN IEMGPEGAELI;

	private string[] OFPGNMMLNBN;

	private int MMNKMDNMDCA = -1;

	private List<ANKPCLEFLPB> HBGEGDEBLMF = new List<ANKPCLEFLPB>();

	private List<MLIJHIJMPPP> KPBELFJALCF;

	private List<AHBNJLPOPOA> MJDHINMCCFB;

	private List<NPMNHFOAPPF> DJIJACNKNNP;

	private uint GFJBLABKFPD;

	private EOICOPLMKAL MJIOEDAMNJH;

	private ComScreenItemV2VoicePlot GABAPKHJCDL;

	private NPLIGHAEAFB OHBFEAFPFJJ;

	private bool GNIEMKPBEBA;

	private bool AOLPHBJAMHO;

	private AJKNCHEJGEA NNPHKLFJIOC;

	private float HAKHMKADMOO = 0.01f;

	private bool GNCAGJJNFCI;

	private bool NIMLKOPJFIN;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild LLKJNOPPFOK;

	private ScrollListChild FAALMOIFKAC;

	private Button OMBLGEKENFA;

	private RectTransform CKBPBFCBIMD;

	private Animator KNLOEPNJDIK;

	private TextMeshProUGUI KBLFMGFAGNI;

	private SuperGridScrollerController IGBLNABFKPG;

	private AutoScrollFade DGCBHFJCAIB;

	private RectTransform GMKPNFBFLML;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform BELDFIMLLEP;

	private RectTransform HAEGLHJDGDA;

	private RectTransform EGMFPKKIBJF;

	private RectTransform MGMBEFAGNKC;

	private RectTransform ADLMNKHDNFO;

	private ScrollListChild CLLEPEPAIFO;

	private Image IOOFCPOJJLG;

	private CanvasGroup PAKMKIAJCOH;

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

	private void HBNCDAFFMGO()
	{
		if (!GNIEMKPBEBA)
		{
			GNIEMKPBEBA = true;
			IGBLNABFKPG.FNDPOPNPFMI = IMEGMNLEKDE;
			IGBLNABFKPG.PLPAJEHLGFB = IBKHNIKNMJB;
		}
		if (MMNKMDNMDCA == 0)
		{
			KPBELFJALCF = Singleton<CBKFICBBIIB>.Instance.OGLBNCGNBDC(GFJBLABKFPD);
			IGBLNABFKPG.NDHGHLJMJKB = KPBELFJALCF.Count;
			IGBLNABFKPG.CHMBEHKCGJE(0);
			IGBLNABFKPG.OOBMAFNFHCM();
			EBPOFLJGDIC.MCLAGDIJIDN(ADLMNKHDNFO, 630020);
		}
		else if (MMNKMDNMDCA == 1)
		{
			MJDHINMCCFB = Singleton<CBKFICBBIIB>.Instance.MFIGOMFKGIP(GFJBLABKFPD);
			BICDPHIKBGB();
			IGBLNABFKPG.NDHGHLJMJKB = MJDHINMCCFB.Count;
			IGBLNABFKPG.CHMBEHKCGJE(0);
			EBPOFLJGDIC.MCLAGDIJIDN(ADLMNKHDNFO, 630020);
			NNPHKLFJIOC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object MDLJCPCEJCM) =>
			{
				BICDPHIKBGB();
				IGBLNABFKPG.OOBMAFNFHCM();
			});
		}
		else if (MMNKMDNMDCA == 2)
		{
			DJIJACNKNNP = Singleton<CBKFICBBIIB>.Instance.NNIKAGMOBBB(GFJBLABKFPD);
			if (GABAPKHJCDL != null)
			{
				GABAPKHJCDL.MHEEICBDOEE();
			}
			GABAPKHJCDL = Singleton<NNHAJKKJGGJ>.Instance.LILINHNMCDJ(CKBPBFCBIMD.gameObject, DJIJACNKNNP, () =>
			{
				DJIJACNKNNP = GABAPKHJCDL.FNOOFEDENDP() as List<NPMNHFOAPPF>;
				IGBLNABFKPG.NDHGHLJMJKB = DJIJACNKNNP.Count;
				IGBLNABFKPG.CHMBEHKCGJE(0);
				IGBLNABFKPG.OOBMAFNFHCM();
			});
			GABAPKHJCDL.GFAECFADMHI(() =>
			{
				JIDCHIHOJIF(NMBFAHLNFFF: true);
			});
			GABAPKHJCDL.LNIMLDKACDE(() =>
			{
				JIDCHIHOJIF(NMBFAHLNFFF: false);
			});
			GABAPKHJCDL.EEPHCCGGNCD(DNKBNPIIJHJ: true);
			DJIJACNKNNP = GABAPKHJCDL.FNOOFEDENDP() as List<NPMNHFOAPPF>;
			IGBLNABFKPG.NDHGHLJMJKB = DJIJACNKNNP.Count;
			IGBLNABFKPG.OOBMAFNFHCM();
			EBPOFLJGDIC.MCLAGDIJIDN(ADLMNKHDNFO, 710071);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void MKMDFIGKBOM(GameObject MDLJCPCEJCM)
	{
		Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(MMNKMDNMDCA);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void GAKNCDCIEDG()
	{
		JIDCHIHOJIF(NMBFAHLNFFF: false);
	}

	private void KPLJEFKLCHA()
	{
		if (IEMGPEGAELI == null)
		{
			IEMGPEGAELI = new NLLOAOELOLN(CLLEPEPAIFO.GHHMGPGKEBD());
		}
		IEMGPEGAELI.JMLBIHFIGJC();
		IEMGPEGAELI.JMKDJIDEIFL(HDLCPDJDIEG: false);
	}

	[CompilerGenerated]
	private void MCFAHPGICEG()
	{
		JIDCHIHOJIF(NMBFAHLNFFF: true);
	}

	private void FEICKKOMCGA(bool MCHCBNJDIDL, float LMPKNNDBFFF, Action JJKNCOLEFOO = null)
	{
		HGIMGAPGBCB CS_0024_003C_003E8__locals5 = new HGIMGAPGBCB();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		DLODMMBEMDK(!MCHCBNJDIDL);
		IOOFCPOJJLG.raycastTarget = MCHCBNJDIDL;
		DOTween.To(() => CS_0024_003C_003E8__locals5._003C_003E4__this.PAKMKIAJCOH.alpha, (float value) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}, MCHCBNJDIDL ? 1 : 0, LMPKNNDBFFF).SetEase(Ease.Linear).OnStepComplete(() =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke();
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IEMGPEGAELI.JMKDJIDEIFL(HDLCPDJDIEG: false);
		BLNADMDHGNK();
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(MMNKMDNMDCA);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, HAEGLHJDGDA, OCIFBHCGKJD);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		AOLPHBJAMHO = false;
		IEMGPEGAELI.BBAHFHJFANH();
	}

	private void JIDCHIHOJIF(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			EBPOFLJGDIC.IJHDOHIDJAF(EGMFPKKIBJF);
			EBPOFLJGDIC.BKHIIOLAPEG(MGMBEFAGNKC);
		}
		else
		{
			EBPOFLJGDIC.LOBPLAJMABN(EGMFPKKIBJF);
			EBPOFLJGDIC.GPOJEDNBGIM(MGMBEFAGNKC);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		KPLJEFKLCHA();
		GNIEMKPBEBA = false;
		AOLPHBJAMHO = true;
		MPCNKJNKGOL();
		OFPGNMMLNBN = new string[3]
		{
			HOMJKCMHFCE.OEFJKLGKDEC(300033),
			HOMJKCMHFCE.OEFJKLGKDEC(300034),
			HOMJKCMHFCE.OEFJKLGKDEC(300035)
		};
		PJLMOKAJOMK();
		FJNHIPFPBME();
	}

	[CompilerGenerated]
	private void LOGBEKPOCIF()
	{
		DJIJACNKNNP = GABAPKHJCDL.FNOOFEDENDP() as List<NPMNHFOAPPF>;
		IGBLNABFKPG.NDHGHLJMJKB = DJIJACNKNNP.Count;
		IGBLNABFKPG.CHMBEHKCGJE(0);
		IGBLNABFKPG.OOBMAFNFHCM();
	}

	private void DMBFCHCCDFK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KNLOEPNJDIK.SetTrigger("Switch_Out");
		FEICKKOMCGA(MCHCBNJDIDL: true, 0.5f);
	}

	protected override float JOAAKFCOFED()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	private void OCIFBHCGKJD()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		CKBPBFCBIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnScreen");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KBLFMGFAGNI = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mTextMeshProUGUI_Details");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		GMKPNFBFLML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AudioText");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		BELDFIMLLEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_List");
		HAEGLHJDGDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Inter");
		EGMFPKKIBJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsBindRoot");
		MGMBEFAGNKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopRightBtn");
		ADLMNKHDNFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Detail");
		CLLEPEPAIFO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ComChrSelect");
		IOOFCPOJJLG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBlack");
		PAKMKIAJCOH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ImgBlack");
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		AOLPHBJAMHO = false;
		IEMGPEGAELI.BBAHFHJFANH();
	}

	private void NJIKOPLIDJD(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE != MMNKMDNMDCA)
		{
			if (MMNKMDNMDCA > -1 && MMNKMDNMDCA < HBGEGDEBLMF.Count)
			{
				Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(MMNKMDNMDCA);
				HBGEGDEBLMF.get_Item(MMNKMDNMDCA).LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			}
			MMNKMDNMDCA = JFDBEBMJNEE;
			CKBPBFCBIMD.gameObject.SetActive(JFDBEBMJNEE == 2);
			if (OHBFEAFPFJJ != null)
			{
				OHBFEAFPFJJ.FDOMLCKCNDO();
				OHBFEAFPFJJ = null;
			}
			NDFNAJPKFPA(NPBPCCCKAEP: false);
			if (AOLPHBJAMHO)
			{
				KNLOEPNJDIK.SetTrigger("Tab_FadeIn");
			}
			DGCBHFJCAIB.enabled = AOLPHBJAMHO;
			if (GNCAGJJNFCI || JFDBEBMJNEE == 2)
			{
				OBOEPKHJEBJ.gameObject.SetActive(value: false);
				BELDFIMLLEP.gameObject.SetActive(value: true);
				HBNCDAFFMGO();
			}
			else
			{
				OBOEPKHJEBJ.gameObject.SetActive(value: true);
				BELDFIMLLEP.gameObject.SetActive(value: false);
			}
			for (int i = 0; i < HBGEGDEBLMF.Count; i++)
			{
				HBGEGDEBLMF.get_Item(i).NKKEJDKGIKJ(i == JFDBEBMJNEE);
			}
			KNLOEPNJDIK.SetBool("Tab_FadeIn", value: true);
		}
	}

	private void BICDPHIKBGB()
	{
		if (NNPHKLFJIOC != null)
		{
			NNPHKLFJIOC.OFCHJEBIIKP();
			NNPHKLFJIOC = null;
		}
	}

	public void PJLMOKAJOMK()
	{
		for (int i = 0; i < OFPGNMMLNBN.Length; i++)
		{
			BENEBIOACKF CS_0024_003C_003E8__locals9 = new BENEBIOACKF();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			if (HBGEGDEBLMF.Count > i)
			{
				CS_0024_003C_003E8__locals9.tabItem = HBGEGDEBLMF.get_Item(i);
			}
			else
			{
				CS_0024_003C_003E8__locals9.tabItem = new ANKPCLEFLPB(LLKJNOPPFOK.GHHMGPGKEBD());
				HBGEGDEBLMF.Add(CS_0024_003C_003E8__locals9.tabItem);
			}
			CS_0024_003C_003E8__locals9.tabItem.PKBKGFGNFBL(OFPGNMMLNBN[i], i);
			CS_0024_003C_003E8__locals9.tabItem.LDAEHIJLPDJ(Singleton<CBKFICBBIIB>.Instance.NCGHMAOHMAB(i));
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals9.tabItem.LGIJLGKEHGO).onClick = (GameObject x) =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.NJIKOPLIDJD(CS_0024_003C_003E8__locals9.tabItem.JFDBEBMJNEE);
			};
		}
	}

	private void BJEILPBDCEL()
	{
		for (int i = 0; i < HBGEGDEBLMF.Count; i++)
		{
			HBGEGDEBLMF.get_Item(i).LDAEHIJLPDJ(Singleton<CBKFICBBIIB>.Instance.NCGHMAOHMAB(i));
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EBPOFLJGDIC.BOMPAAMLPKN();
		for (int i = 0; i < HBGEGDEBLMF.Count; i++)
		{
			HBGEGDEBLMF.get_Item(i).MHEEICBDOEE();
		}
		HBGEGDEBLMF.Clear();
		KPBELFJALCF?.Clear();
		KPBELFJALCF = null;
		MJDHINMCCFB?.Clear();
		MJDHINMCCFB = null;
		DJIJACNKNNP?.Clear();
		DJIJACNKNNP = null;
		if (GABAPKHJCDL != null)
		{
			GABAPKHJCDL.KNOPALMOJIA();
			UnityEngine.Object.Destroy(GABAPKHJCDL.gameObject);
			GABAPKHJCDL = null;
		}
		NIMLKOPJFIN = false;
		BICDPHIKBGB();
	}

	private void HJOMJBKODMC()
	{
		MLMKNPCIAIB(MHLBHAGNBMO.ModelRemoved, DMBFCHCCDFK);
		MLMKNPCIAIB(MHLBHAGNBMO.ModelChanged, PMHPNGHHMKA);
	}

	private void PMHPNGHHMKA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MPCNKJNKGOL();
		BLNADMDHGNK();
		KNLOEPNJDIK.SetTrigger("Switch_In");
		FEICKKOMCGA(MCHCBNJDIDL: false, 0.5f);
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		PLDPJENJLPN pLDPJENJLPN = new PLDPJENJLPN();
		pLDPJENJLPN._003C_003E4__this = this;
		pLDPJENJLPN.selectItem = FDMMKGKDJHI.DMLAAAJAFLL as NPLIGHAEAFB;
		if (MMNKMDNMDCA == 0)
		{
			if (KPBELFJALCF.Count > JFDBEBMJNEE)
			{
				pLDPJENJLPN.selectItem.PNCEMLBJKCN(KPBELFJALCF.get_Item(JFDBEBMJNEE), MJIOEDAMNJH);
			}
		}
		else if (MMNKMDNMDCA == 1)
		{
			pLDPJENJLPN.selectItem.HNELDMJCEGP(MJDHINMCCFB.get_Item(JFDBEBMJNEE), JFDBEBMJNEE + 1, MJIOEDAMNJH);
		}
		else
		{
			if (MMNKMDNMDCA != 2)
			{
				return;
			}
			CLHJOKJBCAI CS_0024_003C_003E8__locals29 = new CLHJOKJBCAI();
			CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1 = pLDPJENJLPN;
			if (DJIJACNKNNP.Count <= JFDBEBMJNEE)
			{
				return;
			}
			CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1.selectItem.ANICMDGGFIC(DJIJACNKNNP.get_Item(JFDBEBMJNEE), JFDBEBMJNEE + 1, MJIOEDAMNJH);
			if (OHBFEAFPFJJ != null && OHBFEAFPFJJ.PGFEKLHPLBL == DJIJACNKNNP.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ)
			{
				OHBFEAFPFJJ.GJOMIIPCOOI(JMIBAFKJDJF: true);
			}
			else
			{
				CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1.selectItem.ABJKMMNKIAB(0u);
				CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1.selectItem.GJOMIIPCOOI(JMIBAFKJDJF: false);
			}
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(MJIOEDAMNJH.GNJKHHNHNDO.IKFEJIEOGIP);
			CS_0024_003C_003E8__locals29.needLevel = Singleton<CBKFICBBIIB>.Instance.GENBHBIHKDN(3u, CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1.selectItem.AEAEHDGCPHH.CFOCGEJILOI);
			CS_0024_003C_003E8__locals29.voiceUnLock = dataById.CFOCGEJILOI == 0 || MJIOEDAMNJH.GNJKHHNHNDO.IKFEJIEOGIP >= CS_0024_003C_003E8__locals29.needLevel;
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1.selectItem.MJGMEBDEONK).onClick = (GameObject x) =>
			{
				if (CS_0024_003C_003E8__locals29.voiceUnLock)
				{
					Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(2);
					if (!CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.NIMLKOPJFIN)
					{
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.NIMLKOPJFIN = true;
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.IGBLNABFKPG.OOBMAFNFHCM();
					}
					if (CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ != null)
					{
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.FDOMLCKCNDO();
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.GJOMIIPCOOI(JMIBAFKJDJF: false);
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.NDFNAJPKFPA(NPBPCCCKAEP: false);
						if (CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.AEAEHDGCPHH.IHCHOJFOAAJ == CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1.selectItem.AEAEHDGCPHH.IHCHOJFOAAJ)
						{
							CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ = null;
							return;
						}
					}
					CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ = CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1.selectItem;
					CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.GJOMIIPCOOI(JMIBAFKJDJF: true);
					CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.DKHJHPCBNON(() =>
					{
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.NDFNAJPKFPA(NPBPCCCKAEP: false);
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ = null;
					});
					CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.NDFNAJPKFPA(NPBPCCCKAEP: true);
					CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.OHBFEAFPFJJ.KHEIKIFJDMF(JMIBAFKJDJF: false);
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300009), CS_0024_003C_003E8__locals29.needLevel));
				}
			};
		}
	}

	public void NDFNAJPKFPA(bool NPBPCCCKAEP)
	{
		GMKPNFBFLML.KJKHOEOBEPE(NPBPCCCKAEP);
		if (NPBPCCCKAEP)
		{
			if (OHBFEAFPFJJ.JFDBEBMJNEE > 9)
			{
				ALECGJNLLNK.text = string.Concat(OHBFEAFPFJJ.JFDBEBMJNEE);
			}
			else
			{
				ALECGJNLLNK.text = $"{0}{OHBFEAFPFJJ.JFDBEBMJNEE}";
			}
			DCLHIBHKHKB.text = OHBFEAFPFJJ.AEAEHDGCPHH.HCOFMKGEPLK.EFBNCCHMFCE;
			KBLFMGFAGNI.text = OHBFEAFPFJJ.AEAEHDGCPHH.OHMPBKJHAEB.EFBNCCHMFCE;
			HBGEGDEBLMF.get_Item(2).LDAEHIJLPDJ(Singleton<CBKFICBBIIB>.Instance.NCGHMAOHMAB(2));
		}
	}

	private void MPCNKJNKGOL()
	{
		GFJBLABKFPD = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
		MJIOEDAMNJH = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GFJBLABKFPD);
		GNCAGJJNFCI = Singleton<CBKFICBBIIB>.Instance.LPMPMGEDEHC(GFJBLABKFPD);
	}

	private void BLNADMDHGNK()
	{
		if (MMNKMDNMDCA < 0)
		{
			NJIKOPLIDJD(0);
			EBPOFLJGDIC.JDDIIOKDCEM(MGMBEFAGNKC, HBGEGDEBLMF.get_Item(0).IIOABMACGMK);
		}
		else
		{
			int mMNKMDNMDCA = MMNKMDNMDCA;
			MMNKMDNMDCA = -1;
			NJIKOPLIDJD(mMNKMDNMDCA);
		}
		BJEILPBDCEL();
	}

	protected override float GOHGCLHMAKJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	[CompilerGenerated]
	private void CGJMGENJKMH(object MDLJCPCEJCM)
	{
		BICDPHIKBGB();
		IGBLNABFKPG.OOBMAFNFHCM();
	}

	public DGIFGBBOIAA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			MMNKMDNMDCA = (int)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		NPLIGHAEAFB iMBDBDFDNLH = new NPLIGHAEAFB(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
