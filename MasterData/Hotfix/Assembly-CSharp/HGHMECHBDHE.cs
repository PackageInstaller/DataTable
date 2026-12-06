using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGHMECHBDHE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint FHICCBIDMND = 101u;

	private AKIKFKDOLOF IMFFJMENLKH;

	private uint FGPLKPDODEB;

	private List<MJHJCPICCOD> LMONCBPPNJA = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button GDAFPBPJKPG;

	private Text MDPHBEDHNFI;

	private Text DCMBJCNLOPN;

	private ScrollListChild HGLIPHMHJNE;

	private Button JIPGMNKEEDN;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FENBNFIADNK;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FENBNFIADNK;
		MHCKECCEIAH.DCCGIKDBLPO(JIPGMNKEEDN).onClick = HDPFPFHMIKL;
		MLMKNPCIAIB(6009u, GICBJJFNKFH);
		MLMKNPCIAIB(6005u, GICBJJFNKFH);
		IMFFJMENLKH = LKPKEOCIFAI.FPMDIMOIMCJ.GetDataById(FHICCBIDMND);
		FGPLKPDODEB = IMFFJMENLKH.OLJNLKIMMFB[0];
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(IMFFJMENLKH.LOFOELMBDBM);
		DCMBJCNLOPN.text = JPKBLHJDOAI.MEKONCAOKFG(IMFFJMENLKH.CKDEHPPKOEB);
		GICBJJFNKFH();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	public HGHMECHBDHE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (MMCIMBBDCPD.CEGOMBCLFEM is int[] array)
		{
			FHICCBIDMND = (uint)array[0];
		}
		else
		{
			FHICCBIDMND = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void FENBNFIADNK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GICBJJFNKFH(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		DIOOFOPGADF dIOOFOPGADF = DFMMFMLGDAK(FGPLKPDODEB);
		JIPGMNKEEDN.gameObject.SetActive(dIOOFOPGADF != DIOOFOPGADF.NotComplete);
		Text text = JIPGMNKEEDN.gameObject.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name");
		if (dIOOFOPGADF == DIOOFOPGADF.Received)
		{
			text.text = HOMJKCMHFCE.OEFJKLGKDEC(260319);
		}
		else
		{
			text.text = HOMJKCMHFCE.OEFJKLGKDEC(260318);
		}
		JIPGMNKEEDN.gameObject.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTrans_RedPoint").gameObject.SetActive(dIOOFOPGADF == DIOOFOPGADF.CanReceive);
		GDPLHEOOICG dataById = LKPKEOCIFAI.JGPBAFEBAAN.GetDataById(FGPLKPDODEB);
		int num = 0;
		foreach (KeyValuePair<uint, uint> item2 in dataById.AGIAEBKPEIM)
		{
			if (LMONCBPPNJA.Count <= num)
			{
				MJHJCPICCOD item = new MJHJCPICCOD(HGLIPHMHJNE.GHHMGPGKEBD());
				LMONCBPPNJA.Add(item);
			}
			LMONCBPPNJA.get_Item(num).OEFDOBHINHI(item2.Key, (int)item2.Value, 0L);
			LMONCBPPNJA.get_Item(num).FJMNGEOGJKF(dIOOFOPGADF == DIOOFOPGADF.Received);
			num++;
		}
	}

	private void HDPFPFHMIKL(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventReward, FGPLKPDODEB))
		{
			if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIStorePanelV2))
			{
				Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN();
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventReward, FGPLKPDODEB, (int code) =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			//IL_000a: Invalid comparison between Unknown and F4
			if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		HGLIPHMHJNE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Items");
		JIPGMNKEEDN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Get");
	}

	public static DIOOFOPGADF DFMMFMLGDAK(uint DONIJOKCEHD)
	{
		foreach (uint item in LKPKEOCIFAI.GMEKCHDCKFF.GetDataById(DONIJOKCEHD).BJHIGAPDGBP)
		{
			if (!Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventReward, item))
			{
				return DIOOFOPGADF.NotComplete;
			}
		}
		if (Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventReward, DONIJOKCEHD))
		{
			return DIOOFOPGADF.Received;
		}
		return DIOOFOPGADF.CanReceive;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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
}
