using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MOBANADFIHE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CPMEFBCEOEF
	{
		public uint tempStageId;

		public Action tempCB;

		public CPMEFBCEOEF()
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

		internal void DLJDBKAOPJH(Action action, bool skip)
		{
			PMDGGCIDHGD content = new PMDGGCIDHGD(tempStageId, FNEABMPELOI.EndAVG, skip ? 1 : 0);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
			tempCB?.Invoke();
		}
	}

	private uint EBGHHMIKNKK;

	private Action LCFOKDFLPPJ;

	private JBJGIOKFECL JDIKFHCKINO;

	private JLLODJFOENO GOCHMKPMFIL;

	private EKCLIKPDIOO PMLGPMPAAAO;

	private OIOEMPNKNCA APCDDPKFFGK;

	private int NKMBNACODIF;

	private RepeatedField<uint> MDGICBHMLAF;

	private int BAGKJJOMEBI;

	private bool HHILJFGNNJI;

	private float MFDOOCGEHMM = 0.5f;

	private float PDOKHIIBNJL;

	private Action LBEFPHCBBCA;

	private bool FKLHLBJCFDH;

	private AJKNCHEJGEA OACHIMMKMNM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private RectTransform BCDODOPFBIM;

	private RectTransform POIHEFEKKOG;

	private RectTransform GNKBEFFADIE;

	private RectTransform AJICGEMDODC;

	private Button AAFLMFCEOBL;

	private Text CGGEMOFEJLN;

	private Image FJMABGKAJHO;

	private Animator KNLOEPNJDIK;

	private UIEffectNoiseSpectrum HLCMKDLGOJD;

	private void PEIMAGPJHNL()
	{
		if (BAGKJJOMEBI >= MDGICBHMLAF.Count)
		{
			AMDEJJKIDBM(IDJOLHPECMD: false);
			LBEFPHCBBCA?.Invoke();
			return;
		}
		MEEDPCDMAIE dataById = LKPKEOCIFAI.FBIJHJDJLMJ.GetDataById(MDGICBHMLAF[BAGKJJOMEBI]);
		if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0)
		{
			CGGEMOFEJLN.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.ODABMLGKIBL);
			FJMABGKAJHO.sprite = APCFNMEIDEM.LACOLGMKKAJ(dataById.FJFJHNBDGDA);
			CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.PFMGBJIDGNE);
		}
		else
		{
			CGGEMOFEJLN.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MCGAKGFHJEA);
			FJMABGKAJHO.sprite = APCFNMEIDEM.LACOLGMKKAJ(dataById.FOBAMNDJMAL);
			CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.LMOCGFBLKKG);
		}
		HLCMKDLGOJD.OBLKBNACOOA(1f);
		BAGKJJOMEBI++;
		HHILJFGNNJI = true;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IFBCMLJBLDN.GetDataById(EBGHHMIKNKK)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			JDIKFHCKINO = LKPKEOCIFAI.IAGNCDBNGOI.GetDataById(repeatedField[0]);
		}
		MHCKECCEIAH.DCCGIKDBLPO(AAFLMFCEOBL).onClick = CCGFOBCKOAO;
	}

	private void JKHDGCJIEGA()
	{
		if (JDIKFHCKINO.PJBCOFPJPBM != 0)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(510001);
			if (GOCHMKPMFIL == null)
			{
				GOCHMKPMFIL = new JLLODJFOENO(BCDODOPFBIM, EBGHHMIKNKK);
			}
			GOCHMKPMFIL.PKBKGFGNFBL(JDIKFHCKINO.PJBCOFPJPBM, MNDPPDKKKMI);
		}
		else
		{
			MNDPPDKKKMI();
		}
	}

	private void AMDEJJKIDBM(bool IDJOLHPECMD)
	{
		AJICGEMDODC.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		AAFLMFCEOBL.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (!IDJOLHPECMD)
		{
			HHILJFGNNJI = false;
			PDOKHIIBNJL = 0f;
		}
		FKLHLBJCFDH = IDJOLHPECMD;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (JDIKFHCKINO == null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAVGPuzzleSolvingPanel);
			return;
		}
		NKMBNACODIF++;
		if (NKMBNACODIF >= 2)
		{
			OACHIMMKMNM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
			{
				GNPBBHMMAKN();
			});
		}
	}

	public void DMEPBEJOLED()
	{
		if (FKLHLBJCFDH)
		{
			CGBMGEDJEOK.BGDBJAEOCMN((int)LKPKEOCIFAI.FBIJHJDJLMJ.GetDataById(MDGICBHMLAF[BAGKJJOMEBI - 1]).PFMGBJIDGNE);
			HHILJFGNNJI = false;
			PDOKHIIBNJL = 0f;
			AMDEJJKIDBM(IDJOLHPECMD: false);
			LBEFPHCBBCA?.Invoke();
		}
	}

	private void KIKFGKEGPKD()
	{
		if (JDIKFHCKINO.BJFCGCAIDDB != 0)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(510003);
			PMLGPMPAAAO = new EKCLIKPDIOO(POIHEFEKKOG, this, EBGHHMIKNKK);
			PMLGPMPAAAO.PKBKGFGNFBL(JDIKFHCKINO.BJFCGCAIDDB, LDJFJKNFKOE);
			PMDGGCIDHGD content = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.Question);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
		}
		else
		{
			LDJFJKNFKOE();
		}
	}

	private void HHMKABGDHNF()
	{
		if (!HHILJFGNNJI)
		{
			return;
		}
		if (Time.deltaTime + PDOKHIIBNJL >= MFDOOCGEHMM)
		{
			if (!CriWareAudioController.JGFCMPIDEGA())
			{
				HHILJFGNNJI = false;
				PDOKHIIBNJL = 0f;
				PEIMAGPJHNL();
			}
		}
		else
		{
			PDOKHIIBNJL += Time.deltaTime;
		}
	}

	public MOBANADFIHE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		ELPMAJEIGFO eLPMAJEIGFO = BLBAOLKJKLI.CEGOMBCLFEM as ELPMAJEIGFO;
		EBGHHMIKNKK = eLPMAJEIGFO.JHGLDELLODK.IHCHOJFOAAJ;
		LCFOKDFLPPJ = eLPMAJEIGFO.EKNGGLBKLLF;
	}

	public void NNBNPKDCAIN(uint DONIJOKCEHD, Action FOPJHMFPNPB)
	{
		MDGICBHMLAF = LKPKEOCIFAI.HGDFAOLOKHK.GetDataById(DONIJOKCEHD)?.BJHIGAPDGBP;
		LBEFPHCBBCA = FOPJHMFPNPB;
		if (MDGICBHMLAF == null)
		{
			AMDEJJKIDBM(IDJOLHPECMD: false);
			LBEFPHCBBCA?.Invoke();
			return;
		}
		AMDEJJKIDBM(IDJOLHPECMD: true);
		BAGKJJOMEBI = 0;
		PDOKHIIBNJL = 0f;
		HHILJFGNNJI = false;
		PEIMAGPJHNL();
	}

	public void BECDIDEDCHO(int DCNCKLOKFJM)
	{
		KNLOEPNJDIK.SetInteger("Record", DCNCKLOKFJM);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BCDODOPFBIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Monologue");
		POIHEFEKKOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Record");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		AJICGEMDODC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chat");
		AAFLMFCEOBL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseChat");
		CGGEMOFEJLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chat");
		FJMABGKAJHO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Acatar");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HLCMKDLGOJD = EBPOFLJGDIC.GMBACJEEACH<UIEffectNoiseSpectrum>("mGrpEffect");
	}

	private void GNPBBHMMAKN()
	{
		AMDEJJKIDBM(IDJOLHPECMD: false);
		BCDODOPFBIM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		POIHEFEKKOG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		GNKBEFFADIE.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (JDIKFHCKINO != null)
		{
			if (JDIKFHCKINO.FEHDNCNJFMA != 0)
			{
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(510001);
				GOCHMKPMFIL = new JLLODJFOENO(BCDODOPFBIM, EBGHHMIKNKK);
				GOCHMKPMFIL.PKBKGFGNFBL(JDIKFHCKINO.FEHDNCNJFMA, KIKFGKEGPKD);
				PMDGGCIDHGD content = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.Monologue);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
			}
			else
			{
				KIKFGKEGPKD();
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MNDPPDKKKMI()
	{
		CPMEFBCEOEF CS_0024_003C_003E8__locals4 = new CPMEFBCEOEF();
		Singleton<MessageSystemEx>.Instance.SendMessage(1415u, null, true);
		CS_0024_003C_003E8__locals4.tempStageId = EBGHHMIKNKK;
		CS_0024_003C_003E8__locals4.tempCB = LCFOKDFLPPJ;
		KECMOMBLHJL.MJCGJPPMLNB(EBGHHMIKNKK, POAGNKEACJG.SETTLE_BEFORE_SUCCESS, (Action action, bool skip) =>
		{
			PMDGGCIDHGD content = new PMDGGCIDHGD(CS_0024_003C_003E8__locals4.tempStageId, FNEABMPELOI.EndAVG, skip ? 1 : 0);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
			CS_0024_003C_003E8__locals4.tempCB?.Invoke();
		});
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAVGPuzzleSolvingPanel);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		GOCHMKPMFIL?.LKOLLIOIEBI();
		PMLGPMPAAAO?.LKOLLIOIEBI();
		HHMKABGDHNF();
	}

	private void CCGFOBCKOAO(GameObject PJIBLJBPEAO)
	{
		HHILJFGNNJI = false;
		PDOKHIIBNJL = 0f;
		CGBMGEDJEOK.BGDBJAEOCMN((int)LKPKEOCIFAI.FBIJHJDJLMJ.GetDataById(MDGICBHMLAF[BAGKJJOMEBI - 1]).PFMGBJIDGNE);
		PEIMAGPJHNL();
	}

	[CompilerGenerated]
	private void LCLHCIGBJEA(object BPNAMLNEDMJ)
	{
		GNPBBHMMAKN();
	}

	private void LDJFJKNFKOE()
	{
		if (JDIKFHCKINO.PJBCOFPJPBM != 0)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(510003);
			APCDDPKFFGK = new OIOEMPNKNCA(GNKBEFFADIE, this, EBGHHMIKNKK);
			APCDDPKFFGK.PKBKGFGNFBL(JDIKFHCKINO.BJHIGAPDGBP, JKHDGCJIEGA);
		}
		else
		{
			JKHDGCJIEGA();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OACHIMMKMNM?.OFCHJEBIIKP();
		OACHIMMKMNM = null;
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
}
