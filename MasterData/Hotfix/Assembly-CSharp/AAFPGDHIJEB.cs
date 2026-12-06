using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AAFPGDHIJEB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool EDPLPDCIBIH;

	private uint OJPIEHLKANI;

	private uint ANENMFNPOHG;

	private uint PGJGIGJMGEH;

	private uint AOAGHJHIFIN;

	private AOPONOIBMIH ALJBAGMABDF;

	private readonly List<(uint, uint)> ADMICDCHDJE = new List<(uint, uint)>();

	private float PMCMBDFJPHJ;

	private readonly List<APBMNLHOOPA> IELEFKEFKNE = new List<APBMNLHOOPA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text FEPCBPFKOEC;

	private Text MJMIPKLNPOA;

	private GFButton DBMNIHKPFEJ;

	private GFButton MFBAAJGJCAE;

	private ScrollListChild AHMOFOEOPHH;

	private SuperGridScrollerController AJDIGIIJICL;

	private Animator KNLOEPNJDIK;

	private RectTransform PMAMGBAPNOJ;

	private RectTransform HAMIOCAPJIL;

	private RectTransform NBDJEHCKODH;

	private Text EGGFMCMCMOK;

	private Animation OJPBKPIMHNH;

	private RectTransform KLPCGMEBBCA;

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		MJHJCPICCOD mJHJCPICCOD = (MJHJCPICCOD)FJBGLHBOJJI.DMLAAAJAFLL;
		(uint, uint) tuple = ADMICDCHDJE.get_Item(JFDBEBMJNEE);
		mJHJCPICCOD.OEFDOBHINHI(tuple.Item1, (int)tuple.Item2, 0L);
	}

	[CompilerGenerated]
	private void HMEAJFALLGE(object DMLAAAJAFLL)
	{
		OJPBKPIMHNH.Play();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void DMKCOKDCMNO(object DMLAAAJAFLL)
	{
		PMAMGBAPNOJ.gameObject.SetActive(value: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FEPCBPFKOEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Step");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		DBMNIHKPFEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Again");
		MFBAAJGJCAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Finish");
		AHMOFOEOPHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Target");
		AJDIGIIJICL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpRewardList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PMAMGBAPNOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewRecordStep");
		HAMIOCAPJIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRewardList");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		OJPBKPIMHNH = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_GrpContent");
		KLPCGMEBBCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewRecordScore");
	}

	private void FDLPDADBPLD()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<MessageSystemEx>.Instance.SendMessage(JBCFDBNPGMM.SettlementAgain, this, null);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public AAFPGDHIJEB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void FGFMHNAHHJB(object DMLAAAJAFLL)
	{
		KLPCGMEBBCA.gameObject.SetActive(value: true);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void HEGOKAMJJMO(object DMLAAAJAFLL)
	{
		KNLOEPNJDIK.SetInteger("Switch", 1);
	}

	[CompilerGenerated]
	private void KIPNBOLIGOA(GameObject PJIBLJBPEAO)
	{
		FDLPDADBPLD();
	}

	[CompilerGenerated]
	private void GPOPCBEHCJN(GameObject PJIBLJBPEAO)
	{
		DOILANDDLIL();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			IIIMHKGICKN iIIMHKGICKN = (IIIMHKGICKN)MMCIMBBDCPD.CEGOMBCLFEM;
			if (iIIMHKGICKN != null)
			{
				EDPLPDCIBIH = iIIMHKGICKN.KPJMJDBIFAE;
				OJPIEHLKANI = iIIMHKGICKN.DNGKFEIIPPF;
				ANENMFNPOHG = iIIMHKGICKN.PLELILHFDON;
				PGJGIGJMGEH = iIIMHKGICKN.OOPCDMFNNIE;
				AOAGHJHIFIN = iIIMHKGICKN.JPHBINHCMEL;
				ALJBAGMABDF = iIIMHKGICKN.HNPBNPEJFPM;
			}
			else
			{
				Debug.LogError("param == null in UICardFlipSettlementDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UICardFlipSettlementDialog.OnInit()!");
		}
		if (EDPLPDCIBIH)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(277015);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object DMLAAAJAFLL) =>
			{
				KNLOEPNJDIK.SetInteger("Switch", 0);
			});
		}
		else
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(277016);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object DMLAAAJAFLL) =>
			{
				KNLOEPNJDIK.SetInteger("Switch", 1);
			});
		}
		FEPCBPFKOEC.text = OJPIEHLKANI.ToString();
		MJMIPKLNPOA.text = PGJGIGJMGEH.ToString();
		if (EDPLPDCIBIH)
		{
			PMCMBDFJPHJ = (float)HNPDKPBBNJF.JKJOPJLNFIP(KNLOEPNJDIK, "Ani_CardFlipSettlementDialog_FadeIn");
			if (ANENMFNPOHG == 0 || OJPIEHLKANI < ANENMFNPOHG)
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PMCMBDFJPHJ, (object DMLAAAJAFLL) =>
				{
					PMAMGBAPNOJ.gameObject.SetActive(value: true);
				});
			}
			if (PGJGIGJMGEH > AOAGHJHIFIN)
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PMCMBDFJPHJ, (object DMLAAAJAFLL) =>
				{
					KLPCGMEBBCA.gameObject.SetActive(value: true);
				});
			}
		}
		for (int num = 0; num < ALJBAGMABDF.PLIAKHMANGH.Count; num++)
		{
			uint num2 = ALJBAGMABDF.PLIAKHMANGH[num];
			APBMNLHOOPA aPBMNLHOOPA;
			if (IELEFKEFKNE.Count <= num)
			{
				aPBMNLHOOPA = new APBMNLHOOPA(AHMOFOEOPHH.GHHMGPGKEBD());
				IELEFKEFKNE.Add(aPBMNLHOOPA);
			}
			else
			{
				aPBMNLHOOPA = IELEFKEFKNE.get_Item(num);
			}
			aPBMNLHOOPA.AGHHMENBCAK(IDJOLHPECMD: true);
			string jNKJGPLPKNN = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.DOOICNEIKLL.GetDataById(num2).LFGKLDPELDJ);
			aPBMNLHOOPA.PKBKGFGNFBL(jNKJGPLPKNN, ANHGHCNDEMC.IMEHFOJFKKB.AAIJGCGCEKM(ALJBAGMABDF.GICFPAGICGE, num));
		}
		Dictionary<uint, uint> dictionary = ANHGHCNDEMC.IMEHFOJFKKB.HFKDJLBDDED();
		ADMICDCHDJE.Clear();
		foreach (KeyValuePair<uint, uint> item in dictionary)
		{
			ADMICDCHDJE.Add((item.Key, item.Value));
		}
		if (dictionary.Count > 0)
		{
			HAMIOCAPJIL.gameObject.SetActive(value: true);
			NBDJEHCKODH.gameObject.SetActive(value: false);
			AJDIGIIJICL.PLPAJEHLGFB = IBKHNIKNMJB;
			AJDIGIIJICL.FNDPOPNPFMI = KFPHNKPNIPP;
			AJDIGIIJICL.FHFAPLPACHG(dictionary.Count);
			AJDIGIIJICL.OOBMAFNFHCM();
		}
		else
		{
			HAMIOCAPJIL.gameObject.SetActive(value: false);
			NBDJEHCKODH.gameObject.SetActive(value: true);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object DMLAAAJAFLL) =>
			{
				OJPBKPIMHNH.Play();
			});
			if (ANHGHCNDEMC.IMEHFOJFKKB.MMPEBAHFKCC(ALJBAGMABDF.GICFPAGICGE) == 7)
			{
				EGGFMCMCMOK.text = HOMJKCMHFCE.OEFJKLGKDEC(277026);
			}
			else
			{
				EGGFMCMCMOK.text = HOMJKCMHFCE.OEFJKLGKDEC(277027);
			}
		}
		ButtonEventTriggerListener.GMBACJEEACH(DBMNIHKPFEJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FDLPDADBPLD();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MFBAAJGJCAE.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DOILANDDLIL();
		};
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
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(object DMLAAAJAFLL)
	{
		KNLOEPNJDIK.SetInteger("Switch", 0);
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

	private void DOILANDDLIL()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<MessageSystemEx>.Instance.SendMessage(JBCFDBNPGMM.SettlementFinish, this, null);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
