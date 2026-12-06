using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEACMMPCGKG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LGDONJHMKFM HDJIJGPCHHM;

	private List<MJHJCPICCOD> CPIDLOIOMLE;

	private LuaBindingNew EBPOFLJGDIC;

	private Text OGMDGHNGGLD;

	private Text FPKJENNENCA;

	private Text DCLHIBHKHKB;

	private TextFit DCHFGIJOLHJ;

	private ScrollListChild KFEEKDJCKGC;

	private Button MFOACPGPPMN;

	private Button GDAFPBPJKPG;

	private Button OEHJLLOGEEN;

	public new void OOBMAFNFHCM()
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(20);
		OGMDGHNGGLD.text = HDJIJGPCHHM.LOFOELMBDBM;
		DCHFGIJOLHJ.text = HDJIJGPCHHM.JNKJGPLPKNN;
		FPKJENNENCA.text = HDJIJGPCHHM.GFMLNLHILGP();
		CPIDLOIOMLE = GIKMGENJLDA();
	}

	protected override void FALCDMCOLAO()
	{
		for (int i = 0; i < CPIDLOIOMLE.Count; i++)
		{
			CPIDLOIOMLE.get_Item(i).MHEEICBDOEE();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HDJIJGPCHHM = MMCIMBBDCPD.CEGOMBCLFEM as LGDONJHMKFM;
		CPIDLOIOMLE = new List<MJHJCPICCOD>();
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = (GameObject BPHHALPPCME) =>
		{
			DPPLMCHMJPC();
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject o) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(OEHJLLOGEEN).onClick = (GameObject o) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		OOBMAFNFHCM();
	}

	private void DPPLMCHMJPC()
	{
		int num = int.Parse(HDJIJGPCHHM.HDJGHIGNODI);
		int num2 = MHCKECCEIAH.DMPNODNJOJC((uint)num, null);
		if (num2 != 0)
		{
			string fCMKJABEDAA = "";
			if (num2 > 0)
			{
				fCMKJABEDAA = MHCKECCEIAH.HIGIFJNJEGD(LKPKEOCIFAI.KLJENOKHPAH.GetDataById(num2));
			}
			else
			{
				switch (num2)
				{
				case -2:
					fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(196002);
					break;
				case -1:
					fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.DNAILGKOLMK.GetDataById(num).KNMNMJJOFFF), HOMJKCMHFCE.OEFJKLGKDEC(103054));
					break;
				}
			}
			PDOCNHDPILG.DLPJCGHFIBL(fCMKJABEDAA);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(num);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OGMDGHNGGLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QuestName");
		FPKJENNENCA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TargetNum");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DCHFGIJOLHJ = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_DescContent");
		KFEEKDJCKGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Item");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OEHJLLOGEEN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseDialog");
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA(GameObject BPHHALPPCME)
	{
		DPPLMCHMJPC();
	}

	public DEACMMPCGKG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private List<MJHJCPICCOD> GIKMGENJLDA()
	{
		List<MJHJCPICCOD> list = new List<MJHJCPICCOD>();
		foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.GBCMHPCMLON.GetDataById(HDJIJGPCHHM.BJHIGAPDGBP).EMPMEEGDDMO)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KFEEKDJCKGC.transform, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			list.Add(mJHJCPICCOD);
		}
		return list;
	}
}
