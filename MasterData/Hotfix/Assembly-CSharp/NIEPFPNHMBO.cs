using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.BattleRecorder;
using GF2.Message;
using LogEngine;
using ProtoCsmsg;
using UnityEngine;

public class NIEPFPNHMBO : NLJMIDDLAFP
{
	public enum FLNHILIDLPM
	{
		PreloadCombatGrid,
		PreloadUIAssets,
		WaitPreloadUIAssets,
		PreloadCutscene,
		WaitPreloadCutscene,
		PreloadDelayGun,
		WaitPreloadDelayGun,
		RequestStageStart,
		WaitRequestStageStart,
		RequestIntoStage,
		WaitRequestIntoStage,
		WaitForReConnect,
		PreloadEffect,
		PreloadEnd
	}

	protected StageOther AKBBDBGCBGD;

	private bool NPPCIOMIIEH;

	private List<uint> OLHKKLJFIEB = new List<uint>();

	protected readonly bool IIFBGFFANJH;

	protected bool BFELPKPMLGC;

	protected JMONJFCHFJH HOBPHGEMOFK;

	private FLNHILIDLPM KDEGLMCLHJP;

	public bool DEDJKCHOPBB => NPPCIOMIIEH;

	public List<uint> CBINCLPDCMI => OLHKKLJFIEB;

	private FLNHILIDLPM LPPHKECEJED
	{
		get
		{
			return KDEGLMCLHJP;
		}
		set
		{
			if (KDEGLMCLHJP > value)
			{
				Debug.LogError("currentStep :" + KDEGLMCLHJP.ToString() + "  nextStep:" + value.ToString() + "  异常的步骤赋值，请确认没有流程错误跳转！！！");
			}
			KDEGLMCLHJP = value;
		}
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(600u, JIGIJDBDOJJ);
		Singleton<MessageSystemEx>.Instance.AddListener(541u, KPGMIPEDLLD);
		Singleton<MessageSystemEx>.Instance.AddListener(672u, ECPMPKNEJGB);
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(600u, JIGIJDBDOJJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(541u, KPGMIPEDLLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(672u, ECPMPKNEJGB);
	}

	[CompilerGenerated]
	private void DAIHJGOGHJL(Action EKKHGACDHMG, bool GBKHEHMGGDJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error near IL_0007: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_0018: Unknown opcode: 0xC5*/;
	}

	protected override void FMACPHOOEBB()
	{
		base.FMACPHOOEBB();
		if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(PLIAKPIMEOB.IHCHOJFOAAJ, JJPFELPADHE, AKBBDBGCBGD);
		}
		else
		{
			LPPHKECEJED = FLNHILIDLPM.RequestIntoStage;
		}
	}

	private void KBJEEOMGKAI()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(301004u, PLIAKPIMEOB.BJHIGAPDGBP);
		EFPAFAJKLJK();
	}

	protected override void HEBBMDIKPKC()
	{
		base.HEBBMDIKPKC();
		LPPHKECEJED = FLNHILIDLPM.PreloadEnd;
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		BFNMHCFDELN = JNPLIJFMHMB.eAVG;
		if (Singleton<AccountNetCmdHandler>.Instance.PPBJMIGBHAO(PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.EMBATTLE_BEFORE))
		{
			KECMOMBLHJL.BPEFCLAPBCC(PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.EMBATTLE_BEFORE, (Action EKKHGACDHMG, bool GBKHEHMGGDJ) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error near IL_0007: Invalid branch target*/;
				}
				_ = 4;
				/*Error near IL_0018: Unknown opcode: 0xC5*/;
			});
		}
		else
		{
			DAIHJGOGHJL(null, GBKHEHMGGDJ: false);
		}
	}

	public override void GCOIBHGFMOC()
	{
		ALFCODKNEDA();
		Singleton<HAMNFKMOPPG>.Instance.GCOIBHGFMOC();
		base.GCOIBHGFMOC();
	}

	[CompilerGenerated]
	private void MIMHLEFMKND()
	{
		DJCMMCOFOPJ();
		KDEGLMCLHJP++;
	}

	public override void HOKBKJCEMDF()
	{
		MEPEGIKJGCD = new JEDDCELOEPH();
		MEPEGIKJGCD.LPGHBBNLIFA(LEADNIFHFPD.EMLACPILNKI(), PLIAKPIMEOB, MNMDFEKCDNE);
		Singleton<BACPBJAAMDE>.Instance.KMBGIGKJHGD();
		Singleton<BACPBJAAMDE>.Instance.JFPODIIIECH();
		if (!Singleton<HAMNFKMOPPG>.Instance.FHKFOGFLDEF)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
		}
	}

	protected override void FEOCDAPELPG()
	{
		base.FEOCDAPELPG();
		BFNMHCFDELN = JNPLIJFMHMB.eUpdate;
	}

	public NIEPFPNHMBO(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		AKBBDBGCBGD = IAFDJEGAPCB.CBPPBBIJIFP<StageOther>("StageOther");
		IIFBGFFANJH = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("BattleReconnect")) ?? false;
		HJOMJBKODMC();
		LEADNIFHFPD = CEKBLCKNGPI(LHENFEFLINE: false);
		LoggerHelper.Info("battle scene onenter, stage type:" + (IPJEBGDPLAL)PLIAKPIMEOB.PAPJDGEPNMB);
		JDMEAEJNFII(LEADNIFHFPD.EMLACPILNKI());
		BLDDPMLABHH(PLIAKPIMEOB, GGOAFPJADHM);
		Singleton<HAMNFKMOPPG>.Instance.LPGHBBNLIFA(DMLAAAJAFLL, IIFBGFFANJH);
		if (!Singleton<HAMNFKMOPPG>.Instance.FHKFOGFLDEF)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f);
		}
		BFNMHCFDELN = JNPLIJFMHMB.eLoading;
	}

	public void HKMBIBIOGOD()
	{
		IReadOnlyList<PHKICOOEBGF> mJBCLIGOCKL = Singleton<MFLIDGNAOFD>.Instance.MCIBMOFBCPM(PLIAKPIMEOB);
		Singleton<MFLIDGNAOFD>.Instance.ECGAKGMMKLK(mJBCLIGOCKL, null, null, null, JONNAIKEHOB: false, 0u, GLMJIOPOBEB: false, PLIAKPIMEOB.CAJHINBCBEJ);
	}

	public void BLDDPMLABHH(HNOIJIAPLAD PLIAKPIMEOB, HHJMIOFNAOC GGOAFPJADHM)
	{
		OLHKKLJFIEB.Clear();
		NPPCIOMIIEH = false;
		foreach (uint item in GGOAFPJADHM.DKHBAMEPIEI)
		{
			ELCJBMGILCA eLCJBMGILCA = HOMJKCMHFCE.JBPLKBONFMA(item);
			if (eLCJBMGILCA != null && eLCJBMGILCA.IJBEOCDCMFB)
			{
				OLHKKLJFIEB.Add(item);
			}
			if (eLCJBMGILCA != null && eLCJBMGILCA.JMEBDAEDDAG)
			{
				NPPCIOMIIEH = true;
			}
		}
	}

	private void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((int)IHIJNGMLPPK.PGLIFEADPLM == -1000001)
		{
			LPPHKECEJED = FLNHILIDLPM.PreloadEffect;
			KBJEEOMGKAI();
		}
	}

	public unsafe override void Update()
	{
		//IL_003b: Invalid comparison between Unknown and F8
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0040: Invalid comparison between Unknown and I8
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and F8
		//IL_0047: Invalid comparison between Unknown and I4
		long num;
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
				{
					/*Error near IL_0008: Unknown opcode: 0xE3*/;
				}
				if ((double)/*Error near IL_0027: Stack underflow*/ < *(double*)(nint)/*Error near IL_0025: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0027: Stack underflow*/;
				/*Error near IL_0029: Invalid calli metadata token*/;
			}
			if ((double)/*Error near IL_003d: Stack underflow*/ > *(double*)6)
			{
				/*Error: Invalid branch target*/;
			}
			Unsafe.Write((void*)(nint)/*Error near IL_003f: Stack underflow*/, (object)(/*Error near IL_003e: Stack underflow*/ * /*Error near IL_003e: Stack underflow*/));
			num = checked((long)/*Error near IL_0040: Stack underflow*/);
		}
		else
		{
			if (/*Error near IL_0021: Stack underflow*/ >= /*Error near IL_0021: Stack underflow*/)
			{
				if (/*Error near IL_0023: Stack underflow*/ <= /*Error near IL_0023: Stack underflow*/)
				{
					/*Error near IL_0023: Unknown opcode: 0xE5*/;
				}
				goto IL_0042;
			}
			num = checked((long)/*Error near IL_0040: Stack underflow*/);
		}
		if ((long)/*Error near IL_0042: Stack underflow*/ <= num)
		{
			/*Error: Invalid branch target*/;
		}
		goto IL_0042;
		IL_0042:
		if (/*Error near IL_0044: Stack underflow*/ >= /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0046: Stack underflow*/ - /*Error near IL_0044: ldarg 2 (out-of-bounds)*/) > 7)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0049: Unknown opcode: 0xE2*/;
	}

	public override int CNPBKPOBKKB()
	{
		switch (LPPHKECEJED)
		{
		case FLNHILIDLPM.PreloadCombatGrid:
			LODIPHHGMFE.CNPBKPOBKKB(PLIAKPIMEOB, BNFDLPKJGHE);
			Singleton<BACPBJAAMDE>.Instance.CKJMPBMDOBD();
			Singleton<BPKKMBMFOFD>.Instance.GJHMPMOHEGO();
			Singleton<IMMEAJFCEDG>.Instance.CKJMPBMDOBD();
			LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(100001L, ignoreEmpty: true);
			LPPHKECEJED = FLNHILIDLPM.PreloadUIAssets;
			return 20;
		case FLNHILIDLPM.PreloadUIAssets:
			PKFDEHGGJHI();
			LPPHKECEJED = FLNHILIDLPM.WaitPreloadUIAssets;
			return 50;
		case FLNHILIDLPM.WaitPreloadUIAssets:
			LPPHKECEJED = FLNHILIDLPM.PreloadCutscene;
			CriWareAudioController.BEHCKLGMFBG();
			JDBOEGLHBBG.IMEHFOJFKKB.BDCENMHBNCM(PLIAKPIMEOB);
			JDBOEGLHBBG.IMEHFOJFKKB.CCBOFKCDEOD(PLIAKPIMEOB);
			return 60;
		case FLNHILIDLPM.PreloadCutscene:
			if (Singleton<HAMNFKMOPPG>.Instance.HAFOCBAPGPP)
			{
				Singleton<HAMNFKMOPPG>.Instance.NJLFAPLAEGL();
			}
			LPPHKECEJED = FLNHILIDLPM.WaitPreloadCutscene;
			return 65;
		case FLNHILIDLPM.WaitPreloadCutscene:
			if (!Singleton<HAMNFKMOPPG>.Instance.HAFOCBAPGPP || Singleton<HAMNFKMOPPG>.Instance.DLHFBFMFEAJ)
			{
				LPPHKECEJED = FLNHILIDLPM.PreloadDelayGun;
			}
			return 70;
		case FLNHILIDLPM.PreloadDelayGun:
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KIFNFHFHAHE();
			LPPHKECEJED = FLNHILIDLPM.WaitPreloadDelayGun;
			return 75;
		case FLNHILIDLPM.WaitPreloadDelayGun:
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GOKNJPFNADH)
			{
				LPPHKECEJED = FLNHILIDLPM.RequestStageStart;
			}
			return 75;
		case FLNHILIDLPM.RequestStageStart:
			if (!IIFBGFFANJH)
			{
				FMACPHOOEBB();
				LPPHKECEJED = FLNHILIDLPM.WaitRequestStageStart;
			}
			else
			{
				LPPHKECEJED = FLNHILIDLPM.WaitForReConnect;
			}
			return 80;
		case FLNHILIDLPM.WaitRequestStageStart:
			return 85;
		case FLNHILIDLPM.RequestIntoStage:
			HKMBIBIOGOD();
			LPPHKECEJED = FLNHILIDLPM.WaitRequestIntoStage;
			return 90;
		case FLNHILIDLPM.WaitRequestIntoStage:
			return 95;
		case FLNHILIDLPM.WaitForReConnect:
			if (IIFBGFFANJH)
			{
				if (HOBPHGEMOFK == null)
				{
					HOBPHGEMOFK = Singleton<OGNDAJIEOHA>.Instance.KBJEEOMGKAI();
				}
				if (HOBPHGEMOFK.CHBHOPHEGHL())
				{
					if (!BFELPKPMLGC)
					{
						JEECCCJOABN(() =>
						{
							DJCMMCOFOPJ();
							KDEGLMCLHJP++;
						});
						BFELPKPMLGC = true;
					}
					else
					{
						Update();
					}
				}
			}
			else
			{
				KDEGLMCLHJP++;
			}
			return 96;
		case FLNHILIDLPM.PreloadEffect:
			Update();
			return 99;
		case FLNHILIDLPM.PreloadEnd:
			return 100;
		default:
			return 100;
		}
	}

	private void JIGIJDBDOJJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((int)IHIJNGMLPPK.PGLIFEADPLM == -1000001)
		{
			LPPHKECEJED = FLNHILIDLPM.RequestIntoStage;
		}
	}

	protected unsafe virtual void JEECCCJOABN(Action LBMGENDDBAI)
	{
		DOIAAKIFOEE.CDOEENKJAPJ();
		LEADNIFHFPD.PCFIINPLMKD.IJNIAEPFPLK(LEADNIFHFPD.AKKOFPMMLNN);
		if (((ENDPDEKKAJM)new GHFHPHDBMKO(FFHMEDHDOCG.AFCJHBHEIOE())).KHKKDBDAEGM(out NBCRecorder JEBLCNHOKLF))
		{
			LJLLGHNNJOP(JEBLCNHOKLF, LBMGENDDBAI);
			return;
		}
		LBMGENDDBAI?.Invoke();
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(305), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}
}
