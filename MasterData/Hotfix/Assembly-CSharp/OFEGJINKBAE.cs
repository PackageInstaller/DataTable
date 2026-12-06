using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OFEGJINKBAE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GOMIBGBNPOP
	{
		public PCODPEIDJAH GOIGHHDIENL;

		public Action BPNKIHNBAED;

		public bool BAHAOJPLAEG;

		public GOMIBGBNPOP(PCODPEIDJAH KHPNDKKKENF, Action LBMGENDDBAI = null, bool LDIKKALICGJ = false)
		{
			GOIGHHDIENL = KHPNDKKKENF;
			BPNKIHNBAED = LBMGENDDBAI;
			BAHAOJPLAEG = LDIKKALICGJ;
		}
	}

	private PCODPEIDJAH KHPNDKKKENF;

	private Action LBMGENDDBAI;

	private AJKNCHEJGEA POMJAFHMFNI;

	private AJKNCHEJGEA BDEEAPMPHJN;

	private bool AHICKFEHOPC;

	private bool LDIKKALICGJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private TextFit EGGFMCMCMOK;

	private RectTransform HBOECGJKPBD;

	private RectTransform OPFCFHMHIEE;

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1213u, AMEIPIAAMLL);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void NPAENCKBFOE(object BPHHALPPCME)
	{
		if (!CriWareAudioController.JGFCMPIDEGA())
		{
			POMJAFHMFNI = null;
			AMEIPIAAMLL();
		}
	}

	private void AMEIPIAAMLL(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		if (!AHICKFEHOPC)
		{
			AHICKFEHOPC = true;
			CriWareAudioController.NIFKNICFMKK();
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(this);
			if (LBMGENDDBAI != null)
			{
				LBMGENDDBAI();
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.Voice, LDIKKALICGJ);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!LDIKKALICGJ)
			{
				AMEIPIAAMLL();
			}
		};
	}

	public OFEGJINKBAE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
		if (BDEEAPMPHJN != null)
		{
			BDEEAPMPHJN.OFCHJEBIIKP();
			BDEEAPMPHJN = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1213u, AMEIPIAAMLL);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_Content");
		HBOECGJKPBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Gold");
		OPFCFHMHIEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Purple");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		GOMIBGBNPOP gOMIBGBNPOP = MMCIMBBDCPD.CEGOMBCLFEM as GOMIBGBNPOP;
		KHPNDKKKENF = gOMIBGBNPOP.GOIGHHDIENL;
		LBMGENDDBAI = gOMIBGBNPOP.BPNKIHNBAED;
		LDIKKALICGJ = gOMIBGBNPOP.BAHAOJPLAEG;
		CABFAEFNFJI();
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(KHPNDKKKENF.EPPGFNADOHI);
		if (dataById != null)
		{
			string[] array = dataById.BBDOLBLPCNO.Split('/');
			CriWareAudioController.BDMJNEDNEBM(array[0], array[1]);
		}
		HBOECGJKPBD.gameObject.KLCJCELOAKB(KHPNDKKKENF.LLHOLOLDGHL == 5);
		OPFCFHMHIEE.gameObject.KLCJCELOAKB(KHPNDKKKENF.LLHOLOLDGHL == 4);
		EGGFMCMCMOK.text = KHPNDKKKENF.ACCIGPJMFCH.EFBNCCHMFCE;
		AHICKFEHOPC = false;
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			if (!CriWareAudioController.JGFCMPIDEGA())
			{
				POMJAFHMFNI = null;
				AMEIPIAAMLL();
			}
		}, null, -1);
		BDEEAPMPHJN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(30f, (object BPHHALPPCME) =>
		{
			BDEEAPMPHJN = null;
			AMEIPIAAMLL();
		});
		EAIELJDFLDI();
		PEFEECLIDJG();
	}

	[CompilerGenerated]
	private void KANFPKNKNGF(GameObject BPHHALPPCME)
	{
		if (!LDIKKALICGJ)
		{
			AMEIPIAAMLL();
		}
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

	[CompilerGenerated]
	private void DNLOLIPDEBL(object BPHHALPPCME)
	{
		BDEEAPMPHJN = null;
		AMEIPIAAMLL();
	}
}
