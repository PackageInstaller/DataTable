using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJBLJAGLODD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KHLBLFLCHPE
	{
		public NJKCICCKLPP NLCEOGLCJCH;

		public int AMBILDFJBDC;

		public int OIPLLGKMACH;

		public string LIKDJPIGFAF;

		public Sprite GPCAEFFCAME;

		public KHLBLFLCHPE()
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
	private sealed class MECEAMLGFPI
	{
		public AJBLJAGLODD _003C_003E4__this;

		public int targetIndex;

		internal void NPFCHFAHFFO(object o)
		{
			_003C_003E4__this.DKNIKDENKEM.BAKMEAMJNJG(targetIndex, IBNEEGGFFAD: false);
			_003C_003E4__this.IACCBHBNPOA.get_Item(targetIndex).MHHAIOOLKFK();
			_003C_003E4__this.MEKEIOIDMNG?.MNEMIAPDEKD();
		}

		public MECEAMLGFPI()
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

	private List<MEGNOOLPMCP> IACCBHBNPOA = new List<MEGNOOLPMCP>();

	private MEGNOOLPMCP DNLNLMKHHNM;

	private MEGNOOLPMCP CGKPIAFMKHO;

	private int JODOCOOBBGH;

	private Dictionary<int, uint> MCGDOLEKKKF = new Dictionary<int, uint>();

	private Dictionary<int, uint> HIGMJMCADDL = new Dictionary<int, uint>();

	private List<string> NFJPBPAIFLN = new List<string>();

	public List<KHLBLFLCHPE> BGEBNFNDGLK = new List<KHLBLFLCHPE>();

	private AJKNCHEJGEA EFAIGMCHBIF;

	private NKGGOFPEMDB MEKEIOIDMNG;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Component CPDBFIGELCB;

	private ScrollRect MFJFDGFCGFF;

	private SuperGridScrollerController COPNOELHOAM;

	private ScrollListChild GMGPNIEJIID;

	private Text GAPBBEOBNKF;

	private Button GDAFPBPJKPG;

	private ScrollRectWrap DKNIKDENKEM;

	private Button JJANDLPLIGB;

	private Button MDOKDHOMPNJ;

	private Image LMOJAIEHJMC;

	private Text KBADMONMIGD;

	private Text ACGNCFKMIPG;

	private RectTransform MPJBMEEPGLD;

	private GFButton CHNHJAIPHGH;

	public AJBLJAGLODD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	[CompilerGenerated]
	private bool KMGMEMNBJHN()
	{
		return JODOCOOBBGH > 0;
	}

	private void OKMEDOFNFJN()
	{
		uint num = BLGMMJFNKJB();
		uint hKCFDGJBEHK = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		if (MCGDOLEKKKF.Count == 0 || HIGMJMCADDL.Count == 0)
		{
			DJCDDIEAAKB();
		}
		BGEBNFNDGLK.Clear();
		for (int i = 1; i <= 6; i++)
		{
			int num2 = (int)MCGDOLEKKKF.get_Item(i);
			int num3 = (int)CHBCOICEBKF.IDKCKGPMFJI(num, (uint)i);
			if (num2 != num3)
			{
				CGEKOJDHNDB dataById = LKPKEOCIFAI.NJCHBGDFBIA.GetDataById(1L);
				LFAMKCIBPJF dataById2 = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(i);
				if (dataById2 != null && dataById != null)
				{
					BGEBNFNDGLK.Add(new KHLBLFLCHPE
					{
						NLCEOGLCJCH = (NJKCICCKLPP)i,
						AMBILDFJBDC = num2,
						OIPLLGKMACH = num3,
						LIKDJPIGFAF = string.Format(JPKBLHJDOAI.MEKONCAOKFG(dataById.OMIBMHHMEMM), dataById2.MOLMKCBPIAH.EFBNCCHMFCE),
						GPCAEFFCAME = APCFNMEIDEM.OPEIOOGNNDD(dataById2.HJANMMINPGN)
					});
				}
			}
		}
		int num4 = (int)HIGMJMCADDL.get_Item(2);
		int num5 = (int)CHBCOICEBKF.LFKFHLPDIHK(num);
		if (num5 != num4)
		{
			CGEKOJDHNDB dataById3 = LKPKEOCIFAI.NJCHBGDFBIA.GetDataById(2L);
			if (dataById3 != null)
			{
				BGEBNFNDGLK.Add(new KHLBLFLCHPE
				{
					NLCEOGLCJCH = NJKCICCKLPP.CostUp,
					AMBILDFJBDC = num4,
					OIPLLGKMACH = num5,
					LIKDJPIGFAF = JPKBLHJDOAI.MEKONCAOKFG(dataById3.OMIBMHHMEMM)
				});
			}
		}
		int num6 = (int)HIGMJMCADDL.get_Item(4);
		int num7 = (int)CHBCOICEBKF.JBCNKNKJOKK(num);
		if (num7 != num6)
		{
			CGEKOJDHNDB dataById4 = LKPKEOCIFAI.NJCHBGDFBIA.GetDataById(4L);
			if (dataById4 != null)
			{
				BGEBNFNDGLK.Add(new KHLBLFLCHPE
				{
					NLCEOGLCJCH = NJKCICCKLPP.AttrchipSlotUnlock,
					AMBILDFJBDC = num6,
					OIPLLGKMACH = num7,
					LIKDJPIGFAF = JPKBLHJDOAI.MEKONCAOKFG(dataById4.OMIBMHHMEMM)
				});
			}
		}
		int num8 = (int)HIGMJMCADDL.get_Item(5);
		int num9 = (int)CHBCOICEBKF.LMJAEIHNLPL(num);
		if (num9 != num8)
		{
			CGEKOJDHNDB dataById5 = LKPKEOCIFAI.NJCHBGDFBIA.GetDataById(5L);
			if (dataById5 != null)
			{
				BGEBNFNDGLK.Add(new KHLBLFLCHPE
				{
					NLCEOGLCJCH = NJKCICCKLPP.BuffchipSlotUnlock,
					AMBILDFJBDC = num8,
					OIPLLGKMACH = num9,
					LIKDJPIGFAF = JPKBLHJDOAI.MEKONCAOKFG(dataById5.OMIBMHHMEMM)
				});
			}
		}
		if (CHBCOICEBKF.CAOMDAFBEIF(hKCFDGJBEHK + 1, num) != 0)
		{
			NFJPBPAIFLN = CHBCOICEBKF.JNOPEKBBKIG(hKCFDGJBEHK + 1, num);
			foreach (string item in NFJPBPAIFLN)
			{
				BGEBNFNDGLK.Add(new KHLBLFLCHPE
				{
					NLCEOGLCJCH = NJKCICCKLPP.TeamSlotUnlock,
					AMBILDFJBDC = -1,
					OIPLLGKMACH = -1,
					LIKDJPIGFAF = item
				});
			}
		}
		COPNOELHOAM.NDHGHLJMJKB = BGEBNFNDGLK.Count;
		COPNOELHOAM.OOBMAFNFHCM();
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	[CompilerGenerated]
	private void NGKCGEJFNHK()
	{
		if (JODOCOOBBGH + 1 < IACCBHBNPOA.Count)
		{
			DKNIKDENKEM.BAKMEAMJNJG(JODOCOOBBGH + 1, IBNEEGGFFAD: true, 0.5f);
		}
	}

	private void FCBDELCENLG()
	{
		APCFNMEIDEM.KCDPEBICDPI((int)LKPKEOCIFAI.DCFFKEDABGN.JEFMOHBLKHP, LMOJAIEHJMC);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CPDBFIGELCB = EBPOFLJGDIC.GMBACJEEACH<Component>("mBind_Other");
		MFJFDGFCGFF = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpSkillList");
		COPNOELHOAM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpSkillList");
		GMGPNIEJIID = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Level");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DKNIKDENKEM = EBPOFLJGDIC.GMBACJEEACH<ScrollRectWrap>("mScrollRectWrap_GrpLvList");
		JJANDLPLIGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Comfirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		MPJBMEEPGLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpViewSwitch");
		CHNHJAIPHGH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnConsume");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject o) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject o) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(JJANDLPLIGB).onClick = KAMLIOEOJKK;
		MHCKECCEIAH.DCCGIKDBLPO(CHNHJAIPHGH).onClick = (GameObject o) =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(LKPKEOCIFAI.DCFFKEDABGN.JEFMOHBLKHP), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		};
		Singleton<MessageSystemEx>.Instance.AddListener(29105u, FOBBLJCKKFC);
		FCBDELCENLG();
		BHCBPJOLBCL();
		DKNIKDENKEM.LPGHBBNLIFA();
		DKNIKDENKEM.NAGKJHMEFBB += NAGKJHMEFBB;
		IHJGMLGLKBI();
		SuperGridScrollerController cOPNOELHOAM = COPNOELHOAM;
		cOPNOELHOAM.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cOPNOELHOAM.FNDPOPNPFMI, new Action<LoopGridViewItem>(GKLOCCJHCMN));
		SuperGridScrollerController cOPNOELHOAM2 = COPNOELHOAM;
		cOPNOELHOAM2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cOPNOELHOAM2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(LONFKADMIAH));
		DONGMOJHHIN();
		JCPEMLKOIJK();
	}

	private void IHJGMLGLKBI()
	{
		BFMHLKECEPM();
	}

	private void BHCBPJOLBCL()
	{
		MEKEIOIDMNG = new NKGGOFPEMDB(MPJBMEEPGLD.transform, MPJBMEEPGLD.transform.parent);
		if (MEKEIOIDMNG == null)
		{
			return;
		}
		MEKEIOIDMNG.FEJIFPHPEGM(() =>
		{
			if (JODOCOOBBGH > 0)
			{
				DKNIKDENKEM.BAKMEAMJNJG(JODOCOOBBGH - 1, IBNEEGGFFAD: true, 0.5f);
			}
		});
		MEKEIOIDMNG.COLOPNEGPOD(() =>
		{
			if (JODOCOOBBGH + 1 < IACCBHBNPOA.Count)
			{
				DKNIKDENKEM.BAKMEAMJNJG(JODOCOOBBGH + 1, IBNEEGGFFAD: true, 0.5f);
			}
		});
		MEKEIOIDMNG.EINGKOKPMLD(() => JODOCOOBBGH > 0);
		MEKEIOIDMNG.OCLLDACDFED(() => IACCBHBNPOA != null && JODOCOOBBGH + 1 < IACCBHBNPOA.Count);
	}

	private void BFMHLKECEPM()
	{
		INFDCCBFCNM();
		GAPBBEOBNKF.text = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK.ToString();
		ACGNCFKMIPG.text = HOMJKCMHFCE.OEFJKLGKDEC(820019) + Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		uint hKCFDGJBEHK = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		uint num = LKPKEOCIFAI.DCFFKEDABGN.HHLIIOFCJDL;
		DNLNLMKHHNM = new MEGNOOLPMCP(GMGPNIEJIID.GHHMGPGKEBD());
		DNLNLMKHHNM.DGGKOILCEBJ(0f);
		for (uint num2 = hKCFDGJBEHK + 1; num2 <= num; num2++)
		{
			MEGNOOLPMCP mEGNOOLPMCP = new MEGNOOLPMCP(GMGPNIEJIID.GHHMGPGKEBD());
			IACCBHBNPOA.Add(mEGNOOLPMCP);
			mEGNOOLPMCP.PKBKGFGNFBL(num2);
		}
		CGKPIAFMKHO = new MEGNOOLPMCP(GMGPNIEJIID.GHHMGPGKEBD());
		CGKPIAFMKHO.DGGKOILCEBJ(0f);
		float num3 = DNLNLMKHHNM.OIHEOPDMIIO() / 2f;
		float num4 = 0f;
		HorizontalLayoutGroup component = DKNIKDENKEM.content.GetComponent<HorizontalLayoutGroup>();
		if (component != null)
		{
			num4 = component.spacing;
		}
		DNLNLMKHHNM.PNKHBCMAHLG(DKNIKDENKEM.viewport.rect.width / 2f - num3 - num4);
		CGKPIAFMKHO.PNKHBCMAHLG(DKNIKDENKEM.viewport.rect.width / 2f + num3 - num4);
	}

	private void JCPEMLKOIJK()
	{
		MECEAMLGFPI CS_0024_003C_003E8__locals9 = new MECEAMLGFPI();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (IACCBHBNPOA.Count == 0)
		{
			return;
		}
		uint iHCHOJFOAAJ = LKPKEOCIFAI.DCFFKEDABGN.JEFMOHBLKHP;
		uint hKCFDGJBEHK = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		int kKNJLNOCKJM = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
		uint num = CHBCOICEBKF.LLOINEDEIFM(hKCFDGJBEHK, (uint)kKNJLNOCKJM);
		CS_0024_003C_003E8__locals9.targetIndex = 0;
		for (int i = 0; i < IACCBHBNPOA.Count; i++)
		{
			MEGNOOLPMCP mEGNOOLPMCP = IACCBHBNPOA.get_Item(i);
			if (mEGNOOLPMCP != null && mEGNOOLPMCP.JJDBINEHHEK == num)
			{
				CS_0024_003C_003E8__locals9.targetIndex = i;
				break;
			}
		}
		if (CS_0024_003C_003E8__locals9.targetIndex == JODOCOOBBGH)
		{
			LBCBCFACACE();
			OKMEDOFNFJN();
		}
		EFAIGMCHBIF?.OFCHJEBIIKP();
		EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.DKNIKDENKEM.BAKMEAMJNJG(CS_0024_003C_003E8__locals9.targetIndex, IBNEEGGFFAD: false);
			CS_0024_003C_003E8__locals9._003C_003E4__this.IACCBHBNPOA.get_Item(CS_0024_003C_003E8__locals9.targetIndex).MHHAIOOLKFK();
			CS_0024_003C_003E8__locals9._003C_003E4__this.MEKEIOIDMNG?.MNEMIAPDEKD();
		});
	}

	private void DONGMOJHHIN()
	{
		DJCDDIEAAKB();
		MFJFDGFCGFF.verticalNormalizedPosition = 1f;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DKNIKDENKEM.NAGKJHMEFBB -= NAGKJHMEFBB;
		EFAIGMCHBIF?.OFCHJEBIIKP();
		EFAIGMCHBIF = null;
		INFDCCBFCNM();
	}

	private void LBCBCFACACE()
	{
		uint iHCHOJFOAAJ = LKPKEOCIFAI.DCFFKEDABGN.JEFMOHBLKHP;
		uint bCKJAFJBHIA = BLGMMJFNKJB();
		int num = (int)CHBCOICEBKF.LGLJJILJEDC(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK, bCKJAFJBHIA);
		int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(iHCHOJFOAAJ, 0L);
		if (num2 >= num)
		{
			KBADMONMIGD.text = $"{num2}/{num}";
		}
		else
		{
			KBADMONMIGD.text = $"<color=#FF5E41>{num2}</color>/{num}";
		}
	}

	private void DJCDDIEAAKB()
	{
		MCGDOLEKKKF.Clear();
		HIGMJMCADDL.Clear();
		NFJPBPAIFLN.Clear();
		uint hKCFDGJBEHK = Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK;
		for (int i = 0; i < 6; i++)
		{
			uint value = CHBCOICEBKF.IDKCKGPMFJI(hKCFDGJBEHK, (uint)(i + 1));
			MCGDOLEKKKF.set_Item(i + 1, value);
		}
		HIGMJMCADDL.set_Item(2, CHBCOICEBKF.LFKFHLPDIHK(hKCFDGJBEHK));
		HIGMJMCADDL.set_Item(4, CHBCOICEBKF.JBCNKNKJOKK(hKCFDGJBEHK));
		HIGMJMCADDL.set_Item(5, CHBCOICEBKF.LMJAEIHNLPL(hKCFDGJBEHK));
	}

	private void FOBBLJCKKFC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrSupportLvUpDialog);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportLvUpSuccessfulDialog, num);
	}

	private void NAGKJHMEFBB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0)
		{
			DKNIKDENKEM.BAKMEAMJNJG(0, IBNEEGGFFAD: true, 0.5f);
			JFDBEBMJNEE = 0;
		}
		if (JFDBEBMJNEE >= IACCBHBNPOA.Count)
		{
			DKNIKDENKEM.BAKMEAMJNJG(IACCBHBNPOA.Count - 1, IBNEEGGFFAD: true, 0.5f);
			JFDBEBMJNEE = IACCBHBNPOA.Count - 1;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= IACCBHBNPOA.Count)
		{
			LoggerHelper.Error($"invalid index {JFDBEBMJNEE}, levelItems count {IACCBHBNPOA.Count}");
			return;
		}
		if (JODOCOOBBGH != JFDBEBMJNEE)
		{
			if (JODOCOOBBGH >= 0 && JODOCOOBBGH < IACCBHBNPOA.Count)
			{
				IACCBHBNPOA.get_Item(JODOCOOBBGH).JKDLKCHHEPE();
			}
			JODOCOOBBGH = JFDBEBMJNEE;
		}
		IACCBHBNPOA.get_Item(JFDBEBMJNEE).IJGHNMOIMIA();
		OKMEDOFNFJN();
		LBCBCFACACE();
		MEKEIOIDMNG?.MNEMIAPDEKD();
	}

	[CompilerGenerated]
	private bool DLOEMLEKOJJ()
	{
		if (IACCBHBNPOA == null)
		{
			return false;
		}
		return JODOCOOBBGH + 1 < IACCBHBNPOA.Count;
	}

	private uint BLGMMJFNKJB()
	{
		if (IACCBHBNPOA.Count == 0)
		{
			return 0u;
		}
		if (JODOCOOBBGH < 0)
		{
			JODOCOOBBGH = 0;
		}
		if (JODOCOOBBGH >= IACCBHBNPOA.Count)
		{
			JODOCOOBBGH = IACCBHBNPOA.Count - 1;
		}
		return IACCBHBNPOA.get_Item(JODOCOOBBGH).JJDBINEHHEK;
	}

	private void INFDCCBFCNM()
	{
		foreach (MEGNOOLPMCP item in IACCBHBNPOA)
		{
			item.MHEEICBDOEE();
		}
		IACCBHBNPOA.Clear();
		DNLNLMKHHNM?.MHEEICBDOEE();
		CGKPIAFMKHO?.MHEEICBDOEE();
	}

	[CompilerGenerated]
	private void OPCIELLOOOJ()
	{
		if (JODOCOOBBGH > 0)
		{
			DKNIKDENKEM.BAKMEAMJNJG(JODOCOOBBGH - 1, IBNEEGGFFAD: true, 0.5f);
		}
	}

	public void KAMLIOEOJKK(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			uint num = BLGMMJFNKJB();
			uint num2 = LKPKEOCIFAI.DCFFKEDABGN.JEFMOHBLKHP;
			uint num3 = CHBCOICEBKF.LGLJJILJEDC(Singleton<CHBCOICEBKF>.Instance.HKCFDGJBEHK, num);
			if ((uint)Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L) < num3)
			{
				NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(num2), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
			}
			else
			{
				Singleton<CHBCOICEBKF>.Instance.CJOBCCAOMJF(num);
			}
		}
	}

	private void LONFKADMIAH(int LMOJOLOLOCJ, LoopGridViewItem MHKAFCPGLBK)
	{
		COKMPIIJHCA cOKMPIIJHCA = (COKMPIIJHCA)MHKAFCPGLBK.DMLAAAJAFLL;
		BLGMMJFNKJB();
		if (LMOJOLOLOCJ >= 0 && LMOJOLOLOCJ < BGEBNFNDGLK.Count && BGEBNFNDGLK.get_Item(LMOJOLOLOCJ) != null)
		{
			KHLBLFLCHPE kHLBLFLCHPE = BGEBNFNDGLK.get_Item(LMOJOLOLOCJ);
			cOKMPIIJHCA.PKBKGFGNFBL(kHLBLFLCHPE.LIKDJPIGFAF, kHLBLFLCHPE.AMBILDFJBDC, kHLBLFLCHPE.OIPLLGKMACH, kHLBLFLCHPE.GPCAEFFCAME);
		}
	}
}
