using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class ANOOKNFPLCN : NLJMIDDLAFP
{
	public enum PDFHNCHIDLM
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

	private GFLKEGMPCBF KECLHBLNMIL;

	private bool HEMNKGCBECF;

	private bool CDACEKMMLGI;

	private PDFHNCHIDLM LPPHKECEJED;

	protected readonly bool IIFBGFFANJH;

	public GFLKEGMPCBF KDJKBDAFILB => KECLHBLNMIL;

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

	public IReadOnlyList<PHKICOOEBGF> GACJGKBKAAF()
	{
		List<PHKICOOEBGF> list = new List<PHKICOOEBGF>();
		if (KECLHBLNMIL != null)
		{
			foreach (IDHMBBMGJOM item2 in KECLHBLNMIL.NPEPJGCDKBA)
			{
				if (!item2.MNAENJAFEDG)
				{
					PHKICOOEBGF item = new PHKICOOEBGF
					{
						KOPEKKOAHAD = item2.MELKHMMELEL,
						ALHBKKJKIEO = item2.BHHDFGNPJGE
					};
					list.Add(item);
				}
			}
		}
		return list;
	}

	public void HKMBIBIOGOD()
	{
		IReadOnlyList<PHKICOOEBGF> mJBCLIGOCKL = GACJGKBKAAF();
		IReadOnlyList<PHKICOOEBGF> fNEJMOPNEJE = DLPENFEDJIF();
		Singleton<MFLIDGNAOFD>.Instance.ECGAKGMMKLK(mJBCLIGOCKL, null, null, null, JONNAIKEHOB: false, 0u, GLMJIOPOBEB: false, PLIAKPIMEOB.CAJHINBCBEJ, fNEJMOPNEJE);
	}

	public IReadOnlyList<PHKICOOEBGF> DLPENFEDJIF()
	{
		List<PHKICOOEBGF> list = new List<PHKICOOEBGF>();
		if (KECLHBLNMIL != null)
		{
			foreach (IDHMBBMGJOM item2 in KECLHBLNMIL.GAOBGLGFFDG)
			{
				if (item2.MNAENJAFEDG)
				{
					PHKICOOEBGF item = new PHKICOOEBGF
					{
						KOPEKKOAHAD = item2.MELKHMMELEL,
						ALHBKKJKIEO = item2.BHHDFGNPJGE
					};
					list.Add(item);
				}
			}
		}
		return list;
	}

	public override void GCOIBHGFMOC()
	{
		ALFCODKNEDA();
		Singleton<HAMNFKMOPPG>.Instance.GCOIBHGFMOC();
		HEMNKGCBECF = false;
		CDACEKMMLGI = false;
		base.GCOIBHGFMOC();
	}

	private bool BCLHJOIDECJ()
	{
		return Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.MFHPALHOEEK.EJJHKBHIGPH > KECLHBLNMIL.LKPENLGIKCI;
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(600u, JIGIJDBDOJJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(541u, KPGMIPEDLLD);
	}

	public override int CNPBKPOBKKB()
	{
		switch (LPPHKECEJED)
		{
		case PDFHNCHIDLM.PreloadCombatGrid:
			LODIPHHGMFE.CNPBKPOBKKB(PLIAKPIMEOB, BNFDLPKJGHE);
			Singleton<BACPBJAAMDE>.Instance.CKJMPBMDOBD();
			Singleton<BPKKMBMFOFD>.Instance.GJHMPMOHEGO();
			Singleton<IMMEAJFCEDG>.Instance.CKJMPBMDOBD();
			LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(100001L, ignoreEmpty: true);
			LPPHKECEJED = PDFHNCHIDLM.PreloadUIAssets;
			return 20;
		case PDFHNCHIDLM.PreloadUIAssets:
			PKFDEHGGJHI();
			LPPHKECEJED = PDFHNCHIDLM.WaitPreloadUIAssets;
			return 50;
		case PDFHNCHIDLM.WaitPreloadUIAssets:
			LPPHKECEJED = PDFHNCHIDLM.PreloadCutscene;
			CriWareAudioController.BEHCKLGMFBG();
			JDBOEGLHBBG.IMEHFOJFKKB.BDCENMHBNCM(PLIAKPIMEOB);
			JDBOEGLHBBG.IMEHFOJFKKB.CCBOFKCDEOD(PLIAKPIMEOB);
			return 60;
		case PDFHNCHIDLM.PreloadCutscene:
			if (Singleton<HAMNFKMOPPG>.Instance.HAFOCBAPGPP)
			{
				Singleton<HAMNFKMOPPG>.Instance.NJLFAPLAEGL();
			}
			LPPHKECEJED = PDFHNCHIDLM.WaitPreloadCutscene;
			return 65;
		case PDFHNCHIDLM.WaitPreloadCutscene:
			if (!Singleton<HAMNFKMOPPG>.Instance.HAFOCBAPGPP || Singleton<HAMNFKMOPPG>.Instance.DLHFBFMFEAJ)
			{
				LPPHKECEJED = PDFHNCHIDLM.PreloadDelayGun;
			}
			return 70;
		case PDFHNCHIDLM.PreloadDelayGun:
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KIFNFHFHAHE();
			LPPHKECEJED = PDFHNCHIDLM.WaitPreloadDelayGun;
			return 75;
		case PDFHNCHIDLM.WaitPreloadDelayGun:
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GOKNJPFNADH)
			{
				LPPHKECEJED = PDFHNCHIDLM.RequestStageStart;
			}
			return 75;
		case PDFHNCHIDLM.RequestStageStart:
			if (!IIFBGFFANJH)
			{
				FMACPHOOEBB();
				LPPHKECEJED = PDFHNCHIDLM.WaitRequestStageStart;
			}
			else
			{
				LPPHKECEJED = PDFHNCHIDLM.WaitForReConnect;
			}
			return 80;
		case PDFHNCHIDLM.WaitRequestStageStart:
			return 85;
		case PDFHNCHIDLM.RequestIntoStage:
			HKMBIBIOGOD();
			LPPHKECEJED = PDFHNCHIDLM.WaitRequestIntoStage;
			return 90;
		case PDFHNCHIDLM.WaitRequestIntoStage:
			return 95;
		case PDFHNCHIDLM.WaitForReConnect:
			return 96;
		case PDFHNCHIDLM.PreloadEffect:
			Update();
			return 99;
		case PDFHNCHIDLM.PreloadEnd:
			return 100;
		default:
			return 100;
		}
	}

	private void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((int)IHIJNGMLPPK.PGLIFEADPLM == -1000001)
		{
			LPPHKECEJED = PDFHNCHIDLM.PreloadEffect;
			KBJEEOMGKAI();
		}
	}

	[CompilerGenerated]
	private void LPODBDHMCHO(Action EKKHGACDHMG, bool GBKHEHMGGDJ)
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

	protected unsafe override void FMACPHOOEBB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000a: Invalid comparison between I4 and Unknown
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ <= ((int[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			if (5 >= (int)/*Error near IL_0008: ldloca 55 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ <= 4)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0018: Stack underflow*/ <= (nint)(*(IntPtr*)(nint)(/*Error near IL_0012: Stack underflow*/ * /*Error near IL_0012: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_0024: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_001d: Stack underflow*/ > /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001d: Read out of bounds.*/;
	}

	private bool LPFEMPMEGBF(StageSide JHFANBOIACB)
	{
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(JHFANBOIACB, list);
		bool result = false;
		if (list.Count > 0)
		{
			result = true;
			foreach (HCMEGELGGDA item in list)
			{
				if (!item.LADOMFNPHAO)
				{
					result = false;
					break;
				}
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return result;
	}

	private void KBJEEOMGKAI()
	{
		Singleton<OGNDAJIEOHA>.Instance.JEPIDOGOOKG(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, KECLHBLNMIL.PHFOFABHLKD);
		Singleton<MessageSystemEx>.Instance.SendMessage(301004u, PLIAKPIMEOB.BJHIGAPDGBP);
		EFPAFAJKLJK();
	}

	private void JIGIJDBDOJJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((int)IHIJNGMLPPK.PGLIFEADPLM == -1000001)
		{
			LPPHKECEJED = PDFHNCHIDLM.RequestIntoStage;
		}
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
		HEMNKGCBECF = true;
	}

	public ANOOKNFPLCN(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		KECLHBLNMIL = IAFDJEGAPCB.JOKJKBCBJAG("CoverageConfig") as GFLKEGMPCBF;
		HJOMJBKODMC();
		LEADNIFHFPD = CEKBLCKNGPI(LHENFEFLINE: false, KECLHBLNMIL);
		LoggerHelper.Info("battle scene onenter, stage type:" + (IPJEBGDPLAL)PLIAKPIMEOB.PAPJDGEPNMB);
		JDMEAEJNFII(LEADNIFHFPD.EMLACPILNKI());
		Singleton<HAMNFKMOPPG>.Instance.LPGHBBNLIFA(DMLAAAJAFLL, LHENFEFLINE: false);
		if (!Singleton<HAMNFKMOPPG>.Instance.FHKFOGFLDEF)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f);
		}
		BFNMHCFDELN = JNPLIJFMHMB.eLoading;
	}

	protected override void HEBBMDIKPKC()
	{
		base.HEBBMDIKPKC();
		LPPHKECEJED = PDFHNCHIDLM.PreloadEnd;
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(600u, JIGIJDBDOJJ);
		Singleton<MessageSystemEx>.Instance.AddListener(541u, KPGMIPEDLLD);
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		LPODBDHMCHO(null, GBKHEHMGGDJ: false);
	}
}
