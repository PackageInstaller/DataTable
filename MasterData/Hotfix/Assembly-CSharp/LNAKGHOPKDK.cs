using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LNAKGHOPKDK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MCOEBPDLMKC
	{
		public EBOAPJKHDLL JICIJBDLFBG = EBOAPJKHDLL.MaterialsDepart;
	}

	[CompilerGenerated]
	private sealed class NOMHDKONBKL
	{
		public uint curLevel;

		public uint targetLevel;

		public LNAKGHOPKDK _003C_003E4__this;

		public uint departId;

		public Action _003C_003E9__1;

		public FPMEMJGMAJF _003C_003E9__2;

		internal void HMJMEOJEJMA()
		{
			_003C_003E4__this.AEHEFCKBGBC(departId);
		}

		internal void KOLHOMGPDJK(int ret2)
		{
			_003C_003E4__this.EDALAFKMNID();
		}

		public NOMHDKONBKL()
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

		internal void PKNDKJOILPD(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			int num;
			if (curLevel == 0)
			{
				num = ((targetLevel == 1) ? 1 : 0);
				if (num != 0)
				{
					_003C_003E4__this.PABBCGAAMPH = departId;
				}
			}
			else
			{
				num = 0;
			}
			Action oBEDKLNBJGK = ((num != 0) ? ((Action)(() =>
			{
				_003C_003E4__this.AEHEFCKBGBC(departId);
			})) : null);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESScienceLvUpDialog, new HDHIJCPJHFA.AHOIGOJHFAC
			{
				AIHEPMBNIJA = departId,
				DKDGBEEPCEH = targetLevel,
				OBEDKLNBJGK = oBEDKLNBJGK
			});
			_003C_003E4__this.GLHFNFALIJP(_003C_003E4__this.FCAIKGJCGOG);
			if (_003C_003E4__this.FCAIKGJCGOG == EBOAPJKHDLL.TradeDepart)
			{
				Singleton<MHJIIPMGNOD>.Instance.JDDNKMJFFLL((int num2) =>
				{
					_003C_003E4__this.EDALAFKMNID();
				});
			}
			else
			{
				_003C_003E4__this.EDALAFKMNID();
			}
		}
	}

	[CompilerGenerated]
	private sealed class HICNGCLONKH
	{
		public LNAKGHOPKDK _003C_003E4__this;

		public int animLevel;

		public HICNGCLONKH()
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

		internal void FLNCHABALKJ(object o)
		{
			if (_003C_003E4__this.KNLOEPNJDIK != null)
			{
				_003C_003E4__this.KNLOEPNJDIK.SetInteger("Level", animLevel);
			}
		}
	}

	private static readonly EBOAPJKHDLL[] MPDDGLEEGGL = new EBOAPJKHDLL[5]
	{
		EBOAPJKHDLL.MaterialsDepart,
		EBOAPJKHDLL.MedicalDepart,
		EBOAPJKHDLL.FireDepart,
		EBOAPJKHDLL.EngineerDepart,
		EBOAPJKHDLL.TradeDepart
	};

	private readonly List<EBOAPJKHDLL> FHLMLBBIBAB = new List<EBOAPJKHDLL>();

	private readonly List<CBPPGMKMJIE> BGHHLFBIOBP = new List<CBPPGMKMJIE>();

	private readonly List<BHAIOPKJGOL> AOGNAOCGDLH = new List<BHAIOPKJGOL>();

	private readonly List<CBCGPNPIKAL> LPAGBDHPLJP = new List<CBCGPNPIKAL>();

	private readonly List<GGHDDLCNPGC> HPHENLNMNNG = new List<GGHDDLCNPGC>();

	private readonly List<GBDMJNPBBGF> JBNDADGFLMG = new List<GBDMJNPBBGF>();

	private EBOAPJKHDLL FCAIKGJCGOG = EBOAPJKHDLL.MaterialsDepart;

	private AJKNCHEJGEA ANNHONLPDAE;

	private const int MELCNLCEJLB = 2;

	private PBNDMDNGMNM MOBIHOHHJMJ;

	private PBNDMDNGMNM LDBEOOPFNLM;

	private readonly List<AGMFOHADLFB> JAGOBIKENJK = new List<AGMFOHADLFB>();

	private GameObject AKAFKCHAJOL;

	private GameObject JOHCGNINLCI;

	private uint CFJJFHIMJIB;

	private bool IENAKJIFECB;

	private uint PABBCGAAMPH;

	private RectTransform GBKHMKOOLIG;

	private long MGGKGECJKJE;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private ScrollListChild ACFMFOBCFFI;

	private Text GAPBBEOBNKF;

	private Animator KNLOEPNJDIK;

	private Text DCLHIBHKHKB;

	private Text DCMBJCNLOPN;

	private RectTransform MKHIDAGGAKH;

	private RectTransform JBNMPEIIBEO;

	private Button JDNPMACOELL;

	private Button GPPNCLDDHEH;

	private ScrollListChild ANLEAFFGLFJ;

	private RectTransform BIADDINIJDP;

	private Text PMJGMIMGAOM;

	private Text BOJBMFKGDHI;

	private Text GLLBONAPAIB;

	private ScrollListChild LHLAAEDHKGI;

	private ScrollListChild JOKGPFDENAI;

	private Button AIGHAGBFNKN;

	private Image NMFOIMIPLOG;

	private Text JHCIEFBJLGH;

	private GFButton CDMHCAJBMCM;

	private RectTransform IJBOPCCFLFF;

	private RectTransform IIFEABDNMHO;

	private ScrollListChild KNJAKGFMHGI;

	private Text MKAHKCLEMNE;

	private GFButton NMLPJKFKOEG;

	private GFButton NDHJMEADGPD;

	private TextImgColorList JDDPKIDBDLJ;

	private TextImgColorList KNKJNMJOFAB;

	private RectTransform GOOIDHFNJLC;

	private Image GAILMNDODGI;

	private GFButton IPAKJJFDHMB;

	private ScrollListChild AFMMKGNDIPP;

	private Text NBLJBNLLPGB;

	[CompilerGenerated]
	private void DDNMBNBCEKF()
	{
		IBBAKJJDNGB();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairComposePanel, new HMHPKGBJFGP.NGPDOKHJNEP
		{
			JEBDKCMNPJG = HMHPKGBJFGP.MDPOKOFAADF.Repair
		});
	}

	[CompilerGenerated]
	private void HNDAAENABHJ(GameObject BPHHALPPCME)
	{
		EHGBLJCOBCO(1);
	}

	[CompilerGenerated]
	private void ODHAGONJFDN()
	{
		IBBAKJJDNGB();
		EEDOPBBPJBL.KHEKKIGBBLK lCHDHKPOFMB = EEDOPBBPJBL.KHEKKIGBBLK.CBPPBBIJIFP(EEDOPBBPJBL.KDIDNGECNOF.Buy, 0uL);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel, lCHDHKPOFMB);
	}

	private void EDHBFBHHNGB(EBOAPJKHDLL GGACIOJMJKF, uint JNBGDIEACLI)
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.JNOPFEMBNPM;
		if (NMFOIMIPLOG != null)
		{
			NMFOIMIPLOG.sprite = APCFNMEIDEM.NKNPPPJIJLH(num);
		}
		uint num2 = PDJCJKCBEOC.GDMHCEDJEGN((uint)GGACIOJMJKF, JNBGDIEACLI)?.IKPIJEEMLDI ?? 0;
		int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L);
		if (JHCIEFBJLGH != null)
		{
			if (num3 < num2)
			{
				JHCIEFBJLGH.text = $"<color=#FF6637>{num3}</color>/{num2}";
			}
			else
			{
				JHCIEFBJLGH.text = $"{num3}/{num2}";
			}
		}
	}

	[CompilerGenerated]
	private void GCDAHJECBGM(GameObject BPHHALPPCME)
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

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		LCIJIODDIGF();
		NCBCACEMJNJ(FCAIKGJCGOG);
		IBBAKJJDNGB();
	}

	private void DLOFEACKEEJ()
	{
		PMJGMIMGAOM.text = HOMJKCMHFCE.OEFJKLGKDEC(2018015);
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(AIGHAGBFNKN).onClick = (GameObject BPHHALPPCME) =>
		{
			KAMLIOEOJKK();
		};
		MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESScienceLvViewDialog, new OOCNKGDIKOC.JBCKPLFJGAE
			{
				AIHEPMBNIJA = (uint)FCAIKGJCGOG
			});
		};
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = (GameObject BPHHALPPCME) =>
		{
			EHGBLJCOBCO(-1);
		};
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = (GameObject BPHHALPPCME) =>
		{
			EHGBLJCOBCO(1);
		};
		if (!(IPAKJJFDHMB != null))
		{
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(IPAKJJFDHMB).onClick = (GameObject BPHHALPPCME) =>
		{
			uint num = LKPKEOCIFAI.PBKDJDIEMAG.JNOPFEMBNPM;
			if (num != 0)
			{
				ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
				{
					NGIAFEBEBLH = JENLPJOHCLC(),
					ICEEOKIEEPA = new NJEDNGHNLKB
					{
						LPPNHNIELOA = num
					}
				});
			}
		};
	}

	public LNAKGHOPKDK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is MCOEBPDLMKC mCOEBPDLMKC)
		{
			FCAIKGJCGOG = mCOEBPDLMKC.JICIJBDLFBG;
		}
	}

	private void KLKIGEJFKBP()
	{
		foreach (AGMFOHADLFB item in JAGOBIKENJK)
		{
			item?.MHEEICBDOEE();
		}
		JAGOBIKENJK.Clear();
	}

	[CompilerGenerated]
	private void ABMGJNKIIMP(GameObject BPHHALPPCME)
	{
		KAMLIOEOJKK();
	}

	private void DBBLJHNFJJB(uint JJDBINEHHEK)
	{
		if (!(AIGHAGBFNKN == null))
		{
			Text text = AIGHAGBFNKN.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
			if (text != null)
			{
				text.text = HOMJKCMHFCE.OEFJKLGKDEC((JJDBINEHHEK == 0) ? 2018018 : 2018020);
			}
		}
	}

	private void HBJMHOHCLGO(EBOAPJKHDLL GGACIOJMJKF)
	{
		bool flag = FCAIKGJCGOG != GGACIOJMJKF;
		FCAIKGJCGOG = GGACIOJMJKF;
		for (int i = 0; i < BGHHLFBIOBP.Count; i++)
		{
			CBPPGMKMJIE cBPPGMKMJIE = BGHHLFBIOBP.get_Item(i);
			cBPPGMKMJIE?.OCJHPGDFPFE(cBPPGMKMJIE.GDJJFDDDKFC == GGACIOJMJKF);
		}
		if (flag && KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetTrigger("Switch");
		}
		int jFDBEBMJNEE = (int)(GGACIOJMJKF - 1);
		JDDPKIDBDLJ?.JPMGGLICMPB(jFDBEBMJNEE);
		KNKJNMJOFAB?.JPMGGLICMPB(jFDBEBMJNEE);
		if (GAILMNDODGI != null)
		{
			GAILMNDODGI.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF($"UIRes/Atlas/ES/Science/Icon_EsTechEnum_{(int)GGACIOJMJKF}"));
		}
		AFFNGHFJMPI(GGACIOJMJKF);
		GLHFNFALIJP(GGACIOJMJKF);
	}

	[CompilerGenerated]
	private void HFBFKOIHNHI(GameObject BPHHALPPCME)
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.JNOPFEMBNPM;
		if (num != 0)
		{
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = JENLPJOHCLC(),
				ICEEOKIEEPA = new NJEDNGHNLKB
				{
					LPPNHNIELOA = num
				}
			});
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		ACFMFOBCFFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		JBNMPEIIBEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCreate");
		JDNPMACOELL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ActionBtn1");
		GPPNCLDDHEH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ActionBtn2");
		ANLEAFFGLFJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemList");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		PMJGMIMGAOM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelTitle");
		BOJBMFKGDHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvBefore");
		GLLBONAPAIB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvAfter");
		LHLAAEDHKGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeList");
		JOKGPFDENAI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CostItemContent");
		AIGHAGBFNKN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Upgrade");
		NMFOIMIPLOG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CurrencyIcon");
		JHCIEFBJLGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CurrencyNum");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Info");
		IJBOPCCFLFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFull");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
		KNJAKGFMHGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpEffectList");
		MKAHKCLEMNE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Action");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		JDDPKIDBDLJ = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Line");
		KNKJNMJOFAB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Bg");
		GOOIDHFNJLC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuilding");
		GAILMNDODGI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DepartIcon");
		IPAKJJFDHMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCurrencyConsume");
		AFMMKGNDIPP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpConditionList");
		NBLJBNLLPGB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ConditionText");
	}

	[CompilerGenerated]
	private void KKGDAKDPIMP(GameObject BPHHALPPCME)
	{
		EHGBLJCOBCO(-1);
	}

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

	private void PAKOMCBCFEG()
	{
		foreach (GGHDDLCNPGC item in HPHENLNMNNG)
		{
			item?.MHEEICBDOEE();
		}
		HPHENLNMNNG.Clear();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void GLHFNFALIJP(EBOAPJKHDLL GGACIOJMJKF)
	{
		uint num = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO((uint)GGACIOJMJKF);
		JIDKHMPHPCB dataById = LKPKEOCIFAI.KOCENLDCNGP.GetDataById((uint)GGACIOJMJKF);
		if (dataById == null)
		{
			return;
		}
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = dataById.NALBOGJHKLA.EFBNCCHMFCE;
		}
		if (DCMBJCNLOPN != null)
		{
			DCMBJCNLOPN.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		}
		if (MKAHKCLEMNE != null)
		{
			MKAHKCLEMNE.text = dataById.APHECONKIKF.EFBNCCHMFCE;
		}
		bool flag = num != 0;
		BIADDINIJDP.KJKHOEOBEPE(!flag);
		if (GAPBBEOBNKF != null)
		{
			GAPBBEOBNKF.text = (flag ? ("Lv." + num) : HOMJKCMHFCE.OEFJKLGKDEC(2018008));
		}
		GAPBBEOBNKF.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!flag)
		{
			if (BOJBMFKGDHI != null)
			{
				BOJBMFKGDHI.text = HOMJKCMHFCE.OEFJKLGKDEC(2018008);
			}
			if (GLLBONAPAIB != null)
			{
				GLLBONAPAIB.text = "Lv.1";
			}
		}
		else
		{
			if (BOJBMFKGDHI != null)
			{
				BOJBMFKGDHI.text = "Lv." + num;
			}
			if (GLLBONAPAIB != null)
			{
				GLLBONAPAIB.text = "Lv." + (num + 1);
			}
		}
		AEEDPCENNAC(GGACIOJMJKF, num);
		LBGLPKCKGHM(GGACIOJMJKF, num);
		EDHBFBHHNGB(GGACIOJMJKF, num);
		JIFODOCCLLM(GGACIOJMJKF, num);
		DBBLJHNFJJB(num);
		FCPBMABHKNM(GGACIOJMJKF, num);
		JAKEIMCAINI(GGACIOJMJKF, num);
		NCBCACEMJNJ(GGACIOJMJKF);
		IBBAKJJDNGB();
	}

	private void JIFODOCCLLM(EBOAPJKHDLL GGACIOJMJKF, uint JNBGDIEACLI)
	{
		if (NBLJBNLLPGB != null)
		{
			NBLJBNLLPGB.text = HOMJKCMHFCE.OEFJKLGKDEC((JNBGDIEACLI == 0) ? 2018016 : 2018017);
		}
		if (!(AFMMKGNDIPP == null))
		{
			List<FDHODBAEACD> list = PDJCJKCBEOC.GALKFDMLOMN(PDJCJKCBEOC.GDMHCEDJEGN((uint)GGACIOJMJKF, JNBGDIEACLI));
			AFMMKGNDIPP.KJKHOEOBEPE(list.Count > 0);
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				LMNLABGNHIJ(num).PKBKGFGNFBL(list.get_Item(i).MOLMKCBPIAH, list.get_Item(i).CHBHOPHEGHL);
				num++;
			}
			for (int j = num; j < JBNDADGFLMG.Count; j++)
			{
				JBNDADGFLMG.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
	}

	private void EDALAFKMNID()
	{
		IBBAKJJDNGB();
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("ESMainPanelRedRoot/ESMainPanel_Science");
	}

	private void CBIJHKLPJLI()
	{
		if (JDNPMACOELL != null)
		{
			MOBIHOHHJMJ = new PBNDMDNGMNM(JDNPMACOELL.transform);
		}
		if (GPPNCLDDHEH != null)
		{
			LDBEOOPFNLM = new PBNDMDNGMNM(GPPNCLDDHEH.transform);
		}
	}

	private void FCPBMABHKNM(EBOAPJKHDLL GGACIOJMJKF, uint JJDBINEHHEK)
	{
		HICNGCLONKH CS_0024_003C_003E8__locals7 = new HICNGCLONKH();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		bool flag = JJDBINEHHEK != 0;
		bool flag2 = PDJCJKCBEOC.GBDDAKPHGKA((uint)GGACIOJMJKF, JJDBINEHHEK);
		if (!flag)
		{
			IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: true);
			IJBOPCCFLFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals7.animLevel = 0;
		}
		else if (!flag2)
		{
			IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: true);
			IJBOPCCFLFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals7.animLevel = 1;
		}
		else
		{
			IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: false);
			IJBOPCCFLFF.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals7.animLevel = 2;
		}
		ANNHONLPDAE?.OFCHJEBIIKP();
		ANNHONLPDAE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals7._003C_003E4__this.KNLOEPNJDIK != null)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.KNLOEPNJDIK.SetInteger("Level", CS_0024_003C_003E8__locals7.animLevel);
			}
		});
	}

	private void OBHLINHGMEP()
	{
		if (AKAFKCHAJOL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AKAFKCHAJOL);
			AKAFKCHAJOL = null;
		}
		if (JOHCGNINLCI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JOHCGNINLCI);
			JOHCGNINLCI = null;
		}
		CFJJFHIMJIB = 0u;
		IENAKJIFECB = false;
	}

	private void HDONKKPGLCL()
	{
		foreach (BHAIOPKJGOL item in AOGNAOCGDLH)
		{
			item?.MHEEICBDOEE();
		}
		AOGNAOCGDLH.Clear();
	}

	private void AEEDPCENNAC(EBOAPJKHDLL GGACIOJMJKF, uint JNBGDIEACLI)
	{
		HDONKKPGLCL();
		if (LHLAAEDHKGI == null)
		{
			return;
		}
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return;
		}
		HashSet<ulong> hashSet = new HashSet<ulong>();
		uint num = JNBGDIEACLI + 1;
		List<HLHNPKHPMED> list = new List<HLHNPKHPMED>();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.GFGAGCCCFNG != (uint)GGACIOJMJKF || dataById2.JJDBINEHHEK != num)
			{
				continue;
			}
			if (dataById2.CGACKCDAKAO == 0)
			{
				break;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				break;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null)
				{
					APBFLAHCNOJ dataById5 = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(dataById4.BLKGMOMMADI, ignoreEmpty: true);
					if (dataById5 != null && dataById5.KDFGAJJNBGD)
					{
						ulong item = ((ulong)dataById4.BLKGMOMMADI << 32) | dataById4.BLBAOLKJKLI;
						hashSet.Add(item);
					}
					list.Add(dataById4);
				}
			}
			break;
		}
		list.Sort((HLHNPKHPMED a, HLHNPKHPMED b) =>
		{
			bool flag = PDJCJKCBEOC.PDNHCCCIHAO((AECCNIIGOJK)a.BLKGMOMMADI);
			bool flag2 = PDJCJKCBEOC.PDNHCCCIHAO((AECCNIIGOJK)b.BLKGMOMMADI);
			return (flag != flag2) ? ((!flag) ? 1 : (-1)) : 0;
		});
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			BHAIOPKJGOL bHAIOPKJGOL = new BHAIOPKJGOL(LHLAAEDHKGI.GHHMGPGKEBD());
			bHAIOPKJGOL.PKBKGFGNFBL(list.get_Item(num2), GGACIOJMJKF);
			AOGNAOCGDLH.Add(bHAIOPKJGOL);
		}
		List<(HLHNPKHPMED, uint)> list2 = new List<(HLHNPKHPMED, uint)>();
		for (int num3 = 0; num3 < dataById.BJHIGAPDGBP.Count; num3++)
		{
			HECEJNCEHMN dataById6 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[num3], ignoreEmpty: true);
			if (dataById6 == null || dataById6.GFGAGCCCFNG != (uint)GGACIOJMJKF || dataById6.JJDBINEHHEK == 0 || dataById6.JJDBINEHHEK > JNBGDIEACLI || dataById6.CGACKCDAKAO == 0)
			{
				continue;
			}
			LLAIJEBBHED dataById7 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById6.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById7 == null || dataById7.BJHIGAPDGBP.Count == 0)
			{
				continue;
			}
			for (int num4 = 0; num4 < dataById7.BJHIGAPDGBP.Count; num4++)
			{
				HLHNPKHPMED dataById8 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById7.BJHIGAPDGBP[num4], ignoreEmpty: true);
				if (dataById8 == null)
				{
					continue;
				}
				APBFLAHCNOJ dataById9 = LKPKEOCIFAI.OIFFAPJPFLA.GetDataById(dataById8.BLKGMOMMADI, ignoreEmpty: true);
				if (dataById9 != null && dataById9.KDFGAJJNBGD)
				{
					ulong item2 = ((ulong)dataById8.BLKGMOMMADI << 32) | dataById8.BLBAOLKJKLI;
					if (hashSet.Add(item2))
					{
						list2.Add((dataById8, dataById9.HDLBLNMJEIF));
					}
				}
			}
		}
		list2.Sort(((HLHNPKHPMED upgradeData, uint sort) a, (HLHNPKHPMED upgradeData, uint sort) b) => a.sort.CompareTo(b.sort));
		for (int num5 = 0; num5 < list2.Count; num5++)
		{
			BHAIOPKJGOL bHAIOPKJGOL2 = new BHAIOPKJGOL(LHLAAEDHKGI.GHHMGPGKEBD());
			bHAIOPKJGOL2.PKBKGFGNFBL(list2.get_Item(num5).Item1, GGACIOJMJKF, FKKGLHBOJOK: true);
			AOGNAOCGDLH.Add(bHAIOPKJGOL2);
		}
	}

	private GGHDDLCNPGC OLKCNGPDALD(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < HPHENLNMNNG.Count)
		{
			return HPHENLNMNNG.get_Item(JFDBEBMJNEE);
		}
		GGHDDLCNPGC gGHDDLCNPGC = new GGHDDLCNPGC(KNJAKGFMHGI.GHHMGPGKEBD());
		HPHENLNMNNG.Add(gGHDDLCNPGC);
		return gGHDDLCNPGC;
	}

	private void OGFCDHKLADC()
	{
		if (!(ANLEAFFGLFJ == null) && JAGOBIKENJK.Count <= 0)
		{
			for (int i = 0; i < 2; i++)
			{
				AGMFOHADLFB aGMFOHADLFB = new AGMFOHADLFB(ANLEAFFGLFJ.GHHMGPGKEBD());
				aGMFOHADLFB.APCAJIEHOFK(NMBFAHLNFFF: true);
				JAGOBIKENJK.Add(aGMFOHADLFB);
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void DIKDLNFFCHD()
	{
		foreach (GBDMJNPBBGF item in JBNDADGFLMG)
		{
			item?.MHEEICBDOEE();
		}
		JBNDADGFLMG.Clear();
	}

	private void LCIJIODDIGF()
	{
		uint jJDBINEHHEK = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO((uint)FCAIKGJCGOG);
		FCPBMABHKNM(FCAIKGJCGOG, jJDBINEHHEK);
	}

	private GBDMJNPBBGF LMNLABGNHIJ(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < JBNDADGFLMG.Count)
		{
			return JBNDADGFLMG.get_Item(JFDBEBMJNEE);
		}
		GBDMJNPBBGF gBDMJNPBBGF = new GBDMJNPBBGF(AFMMKGNDIPP.GHHMGPGKEBD());
		JBNDADGFLMG.Add(gBDMJNPBBGF);
		return gBDMJNPBBGF;
	}

	private void LBGLPKCKGHM(EBOAPJKHDLL GGACIOJMJKF, uint JNBGDIEACLI)
	{
		OHJHKICPBJK();
		if (JOKGPFDENAI == null)
		{
			return;
		}
		HECEJNCEHMN hECEJNCEHMN = PDJCJKCBEOC.GDMHCEDJEGN((uint)GGACIOJMJKF, JNBGDIEACLI);
		if (hECEJNCEHMN?.HKFMKBEHIHI != null && hECEJNCEHMN.HKFMKBEHIHI.OMLJOLDNBOE != null)
		{
			for (int i = 0; i < hECEJNCEHMN.HKFMKBEHIHI.OMLJOLDNBOE.Count; i++)
			{
				uint iMBDBDFDNLH = hECEJNCEHMN.HKFMKBEHIHI.OMLJOLDNBOE[i];
				uint iMBDBDFDNLH2 = hECEJNCEHMN.HKFMKBEHIHI.DNKINNAGKKE[i];
				CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(JOKGPFDENAI.GHHMGPGKEBD());
				cBCGPNPIKAL.FBLAPOADHKD(new NJEDNGHNLKB
				{
					LPPNHNIELOA = iMBDBDFDNLH,
					PLOJGEPEHHL = (int)iMBDBDFDNLH2
				});
				LPAGBDHPLJP.Add(cBCGPNPIKAL);
			}
		}
	}

	private void KAMLIOEOJKK()
	{
		NOMHDKONBKL CS_0024_003C_003E8__locals29 = new NOMHDKONBKL();
		CS_0024_003C_003E8__locals29._003C_003E4__this = this;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		CS_0024_003C_003E8__locals29.departId = (uint)FCAIKGJCGOG;
		CS_0024_003C_003E8__locals29.curLevel = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO(CS_0024_003C_003E8__locals29.departId);
		CS_0024_003C_003E8__locals29.targetLevel = CS_0024_003C_003E8__locals29.curLevel + 1;
		_ = PDJCJKCBEOC.GDMHCEDJEGN(CS_0024_003C_003E8__locals29.departId, CS_0024_003C_003E8__locals29.curLevel)?.KOLJLNPNGCI;
		if (!PDJCJKCBEOC.KJKMDNLPNKO(CS_0024_003C_003E8__locals29.departId, CS_0024_003C_003E8__locals29.curLevel))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018070));
			return;
		}
		if (!PDJCJKCBEOC.CJDAKBNOHDP(CS_0024_003C_003E8__locals29.departId, CS_0024_003C_003E8__locals29.curLevel))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018070));
			return;
		}
		if (!PDJCJKCBEOC.EPOCBKACDIF(CS_0024_003C_003E8__locals29.departId, CS_0024_003C_003E8__locals29.curLevel))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2005056));
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.OCKOGAJFMDP(CS_0024_003C_003E8__locals29.departId, CS_0024_003C_003E8__locals29.targetLevel, (int ret) =>
		{
			if (ret == -1000001)
			{
				int num;
				if (CS_0024_003C_003E8__locals29.curLevel == 0)
				{
					num = ((CS_0024_003C_003E8__locals29.targetLevel == 1) ? 1 : 0);
					if (num != 0)
					{
						CS_0024_003C_003E8__locals29._003C_003E4__this.PABBCGAAMPH = CS_0024_003C_003E8__locals29.departId;
					}
				}
				else
				{
					num = 0;
				}
				Action oBEDKLNBJGK = ((num != 0) ? ((Action)(() =>
				{
					CS_0024_003C_003E8__locals29._003C_003E4__this.AEHEFCKBGBC(CS_0024_003C_003E8__locals29.departId);
				})) : null);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESScienceLvUpDialog, new HDHIJCPJHFA.AHOIGOJHFAC
				{
					AIHEPMBNIJA = CS_0024_003C_003E8__locals29.departId,
					DKDGBEEPCEH = CS_0024_003C_003E8__locals29.targetLevel,
					OBEDKLNBJGK = oBEDKLNBJGK
				});
				CS_0024_003C_003E8__locals29._003C_003E4__this.GLHFNFALIJP(CS_0024_003C_003E8__locals29._003C_003E4__this.FCAIKGJCGOG);
				if (CS_0024_003C_003E8__locals29._003C_003E4__this.FCAIKGJCGOG == EBOAPJKHDLL.TradeDepart)
				{
					Singleton<MHJIIPMGNOD>.Instance.JDDNKMJFFLL((int num2) =>
					{
						CS_0024_003C_003E8__locals29._003C_003E4__this.EDALAFKMNID();
					});
				}
				else
				{
					CS_0024_003C_003E8__locals29._003C_003E4__this.EDALAFKMNID();
				}
			}
		});
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		LCIJIODDIGF();
		NCBCACEMJNJ(FCAIKGJCGOG);
		IBBAKJJDNGB();
	}

	private void IMMPCBJBCKM()
	{
		FHLMLBBIBAB.Clear();
		FHLMLBBIBAB.AddRange(MPDDGLEEGGL);
		FHLMLBBIBAB.Sort((EBOAPJKHDLL a, EBOAPJKHDLL b) =>
		{
			int num = BMCDKJKGOOA(b).CompareTo(BMCDKJKGOOA(a));
			if (num != 0)
			{
				return num;
			}
			int num2 = (int)a;
			return num2.CompareTo((int)b);
		});
	}

	private void AFFNGHFJMPI(EBOAPJKHDLL GGACIOJMJKF)
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO((uint)GGACIOJMJKF) == 0 || PABBCGAAMPH == (uint)GGACIOJMJKF;
		if ((flag ? (JOHCGNINLCI != null) : (AKAFKCHAJOL != null)) && CFJJFHIMJIB == (uint)GGACIOJMJKF && IENAKJIFECB == flag)
		{
			AKAFKCHAJOL.KJKHOEOBEPE(!flag);
			JOHCGNINLCI.KJKHOEOBEPE(flag);
			return;
		}
		if (!flag && IENAKJIFECB && CFJJFHIMJIB == (uint)GGACIOJMJKF && GOOIDHFNJLC != null)
		{
			JOHCGNINLCI.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (AKAFKCHAJOL == null)
			{
				string oICLNGFHCKK = $"ES/Science/ESScienceInfoBuildingItem_{(uint)GGACIOJMJKF}.prefab";
				AKAFKCHAJOL = Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND(oICLNGFHCKK, GOOIDHFNJLC);
			}
			AKAFKCHAJOL.KJKHOEOBEPE(JLDANEKNAAH: true);
			IENAKJIFECB = false;
			return;
		}
		OBHLINHGMEP();
		if (!(GOOIDHFNJLC == null) && GGACIOJMJKF != EBOAPJKHDLL.None)
		{
			string oICLNGFHCKK2 = (flag ? $"ES/Science/ESScienceInfoBuildingItem_{(uint)GGACIOJMJKF}_Lock.prefab" : $"ES/Science/ESScienceInfoBuildingItem_{(uint)GGACIOJMJKF}.prefab");
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DJHPNDJKPND(oICLNGFHCKK2, GOOIDHFNJLC);
			if (flag)
			{
				JOHCGNINLCI = gameObject;
			}
			else
			{
				AKAFKCHAJOL = gameObject;
			}
			CFJJFHIMJIB = (uint)GGACIOJMJKF;
			IENAKJIFECB = flag;
		}
	}

	[CompilerGenerated]
	private void HBFCDLJLNLE()
	{
		IBBAKJJDNGB();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairComposePanel, new HMHPKGBJFGP.NGPDOKHJNEP
		{
			JEBDKCMNPJG = HMHPKGBJFGP.MDPOKOFAADF.Decompose
		});
	}

	private void AEHEFCKBGBC(uint AIHEPMBNIJA)
	{
		if (PABBCGAAMPH == AIHEPMBNIJA)
		{
			PABBCGAAMPH = 0u;
			if (FCAIKGJCGOG == (EBOAPJKHDLL)AIHEPMBNIJA)
			{
				AFFNGHFJMPI(FCAIKGJCGOG);
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		uint jNBGDIEACLI = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO((uint)FCAIKGJCGOG);
		IJAGKIPIOIB(FCAIKGJCGOG);
		LBGLPKCKGHM(FCAIKGJCGOG, jNBGDIEACLI);
		EDHBFBHHNGB(FCAIKGJCGOG, jNBGDIEACLI);
		JIFODOCCLLM(FCAIKGJCGOG, jNBGDIEACLI);
		IBBAKJJDNGB();
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
	}

	private void EEBDGNBKAHC()
	{
		if (ACFMFOBCFFI == null)
		{
			return;
		}
		foreach (Transform item in ACFMFOBCFFI.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		BGHHLFBIOBP.Clear();
		IMMPCBJBCKM();
		foreach (EBOAPJKHDLL item2 in FHLMLBBIBAB)
		{
			CBPPGMKMJIE cBPPGMKMJIE = new CBPPGMKMJIE(ACFMFOBCFFI.GHHMGPGKEBD());
			cBPPGMKMJIE.PKBKGFGNFBL(item2, HBJMHOHCLGO);
			BGHHLFBIOBP.Add(cBPPGMKMJIE);
		}
		HBJMHOHCLGO(FCAIKGJCGOG);
	}

	[CompilerGenerated]
	private void BDOHAHEJJDN(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESScienceLvViewDialog, new OOCNKGDIKOC.JBCKPLFJGAE
		{
			AIHEPMBNIJA = (uint)FCAIKGJCGOG
		});
	}

	private static int BMCDKJKGOOA(EBOAPJKHDLL GGACIOJMJKF)
	{
		JIDKHMPHPCB dataById = LKPKEOCIFAI.KOCENLDCNGP.GetDataById((uint)GGACIOJMJKF, ignoreEmpty: true);
		if (dataById == null || dataById.HDLBLNMJEIF == null)
		{
			return 0;
		}
		if (int.TryParse(dataById.HDLBLNMJEIF.EFBNCCHMFCE, out var result))
		{
			return result;
		}
		return (int)dataById.HDLBLNMJEIF.BJHIGAPDGBP;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (JBNMPEIIBEO != null && JBNMPEIIBEO.gameObject.activeSelf)
		{
			for (int i = 0; i < JAGOBIKENJK.Count; i++)
			{
				JAGOBIKENJK.get_Item(i)?.LKOLLIOIEBI();
			}
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num != MGGKGECJKJE)
		{
			MGGKGECJKJE = num;
			IBBAKJJDNGB();
		}
	}

	private void NCBCACEMJNJ(EBOAPJKHDLL GGACIOJMJKF)
	{
		bool flag = GGACIOJMJKF == EBOAPJKHDLL.EngineerDepart || GGACIOJMJKF == EBOAPJKHDLL.TradeDepart;
		MKHIDAGGAKH.KJKHOEOBEPE(flag);
		JBNMPEIIBEO.KJKHOEOBEPE(!flag);
		if (flag)
		{
			bool flag2 = GGACIOJMJKF == EBOAPJKHDLL.TradeDepart;
			GPPNCLDDHEH.KJKHOEOBEPE(!flag2);
			if (GGACIOJMJKF == EBOAPJKHDLL.EngineerDepart)
			{
				MOBIHOHHJMJ?.KAONAFNFBJA();
				MOBIHOHHJMJ?.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2018009), !Singleton<MHJIIPMGNOD>.Instance.BPHKMBEEBCD(), () =>
				{
					IBBAKJJDNGB();
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairComposePanel, new HMHPKGBJFGP.NGPDOKHJNEP
					{
						JEBDKCMNPJG = HMHPKGBJFGP.MDPOKOFAADF.Repair
					});
				}, 2018067, PDJCJKCBEOC.CLIAKGFMLPI(EBOAPJKHDLL.EngineerDepart), LPFDAOHDINO.Repair);
				LDBEOOPFNLM?.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2018010), !Singleton<MHJIIPMGNOD>.Instance.JENGMCLELLH(), () =>
				{
					IBBAKJJDNGB();
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideRepairComposePanel, new HMHPKGBJFGP.NGPDOKHJNEP
					{
						JEBDKCMNPJG = HMHPKGBJFGP.MDPOKOFAADF.Decompose
					});
				}, 2018067, PDJCJKCBEOC.CLIAKGFMLPI(EBOAPJKHDLL.EngineerDepart), LPFDAOHDINO.Disassemble);
			}
			else
			{
				bool iNKLLJLDMCA = !Singleton<MHJIIPMGNOD>.Instance.OOMGDALMDOJ();
				MOBIHOHHJMJ?.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2019006), iNKLLJLDMCA, () =>
				{
					IBBAKJJDNGB();
					EEDOPBBPJBL.KHEKKIGBBLK lCHDHKPOFMB = EEDOPBBPJBL.KHEKKIGBBLK.CBPPBBIJIFP(EEDOPBBPJBL.KDIDNGECNOF.Buy, 0uL);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideStorePanel, lCHDHKPOFMB);
				}, 2018067, PDJCJKCBEOC.CLIAKGFMLPI(EBOAPJKHDLL.TradeDepart), LPFDAOHDINO.Buy);
				MOBIHOHHJMJ?.FNHOIPPPNIL("ESMainPanelRedRoot/ESMainPanel_Science/StoreBuy");
			}
		}
		else
		{
			IJAGKIPIOIB(GGACIOJMJKF);
		}
	}

	private Transform JENLPJOHCLC()
	{
		if (IPAKJJFDHMB == null)
		{
			return null;
		}
		RectTransform rectTransform = IPAKJJFDHMB.transform as RectTransform;
		if (rectTransform == null)
		{
			return IPAKJJFDHMB.transform;
		}
		if (GBKHMKOOLIG == null)
		{
			GameObject gameObject = new GameObject("CurrencyDetailPosAnchor", typeof(RectTransform));
			GBKHMKOOLIG = gameObject.GetComponent<RectTransform>();
			GBKHMKOOLIG.SetParent(rectTransform.parent, worldPositionStays: false);
			GBKHMKOOLIG.sizeDelta = Vector2.zero;
		}
		GBKHMKOOLIG.anchorMin = rectTransform.anchorMin;
		GBKHMKOOLIG.anchorMax = rectTransform.anchorMax;
		GBKHMKOOLIG.pivot = rectTransform.pivot;
		GBKHMKOOLIG.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x - 80f, rectTransform.anchoredPosition.y);
		return GBKHMKOOLIG;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		CBIJHKLPJLI();
		EEBDGNBKAHC();
	}

	protected override void FALCDMCOLAO()
	{
		ANNHONLPDAE?.OFCHJEBIIKP();
		ANNHONLPDAE = null;
		foreach (CBPPGMKMJIE item in BGHHLFBIOBP)
		{
			item?.MHEEICBDOEE();
		}
		BGHHLFBIOBP.Clear();
		MOBIHOHHJMJ?.MHEEICBDOEE();
		LDBEOOPFNLM?.MHEEICBDOEE();
		MOBIHOHHJMJ = null;
		LDBEOOPFNLM = null;
		KLKIGEJFKBP();
		HDONKKPGLCL();
		OHJHKICPBJK();
		PAKOMCBCFEG();
		DIKDLNFFCHD();
		PABBCGAAMPH = 0u;
		OBHLINHGMEP();
		if (GBKHMKOOLIG != null)
		{
			UnityEngine.Object.Destroy(GBKHMKOOLIG.gameObject);
			GBKHMKOOLIG = null;
		}
		base.FALCDMCOLAO();
	}

	private void IJAGKIPIOIB(EBOAPJKHDLL GGACIOJMJKF)
	{
		OGFCDHKLADC();
		int num = Singleton<MHJIIPMGNOD>.Instance.IFOGBKOGMBJ(GGACIOJMJKF);
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB((uint)GGACIOJMJKF);
		for (int i = 0; i < JAGOBIKENJK.Count; i++)
		{
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG cMGICGNOAJD = null;
			if (lENOPOHNOGD != null && i < lENOPOHNOGD.CGEIPFNNNGC.Count)
			{
				cMGICGNOAJD = lENOPOHNOGD.CGEIPFNNNGC[i];
			}
			JAGOBIKENJK.get_Item(i).MCLJAJLDLNG(i < num, (uint)GGACIOJMJKF, (uint)i, cMGICGNOAJD, IBBAKJJDNGB);
		}
	}

	private void OHJHKICPBJK()
	{
		foreach (CBCGPNPIKAL item in LPAGBDHPLJP)
		{
			item?.MHEEICBDOEE();
		}
		LPAGBDHPLJP.Clear();
	}

	private void EHGBLJCOBCO(int MKEMAJFGGCH)
	{
		int count = FHLMLBBIBAB.Count;
		if (count != 0)
		{
			int num = FHLMLBBIBAB.IndexOf(FCAIKGJCGOG);
			if (num < 0)
			{
				num = 0;
			}
			num = (num + MKEMAJFGGCH % count + count) % count;
			HBJMHOHCLGO(FHLMLBBIBAB.get_Item(num));
		}
	}

	private void IBBAKJJDNGB()
	{
		for (int i = 0; i < BGHHLFBIOBP.Count; i++)
		{
			BGHHLFBIOBP.get_Item(i)?.JMIMJLGFKGJ();
		}
	}

	private void JAKEIMCAINI(EBOAPJKHDLL GGACIOJMJKF, uint JJDBINEHHEK)
	{
		if (!PDJCJKCBEOC.GBDDAKPHGKA((uint)GGACIOJMJKF, JJDBINEHHEK) || KNJAKGFMHGI == null)
		{
			for (int i = 0; i < HPHENLNMNNG.Count; i++)
			{
				HPHENLNMNNG.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			return;
		}
		List<IKFBOMNOADN> list = PDJCJKCBEOC.NEPCOKEAHMK((uint)GGACIOJMJKF, JJDBINEHHEK);
		int num = 0;
		for (int j = 0; j < list.Count; j++)
		{
			OLKCNGPDALD(num).PKBKGFGNFBL(list.get_Item(j).MOLMKCBPIAH, list.get_Item(j).KCPECHFCGDA);
			num++;
		}
		for (int k = num; k < HPHENLNMNNG.Count; k++)
		{
			HPHENLNMNNG.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}
}
