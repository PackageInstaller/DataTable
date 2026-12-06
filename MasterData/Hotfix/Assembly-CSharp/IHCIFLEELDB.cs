using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHCIFLEELDB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NBICCPJAGJJ
	{
		public uint JIGEFNHJBBE;

		public uint KKGEHCPMFDC;

		public NBICCPJAGJJ()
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

	private class AGCNOEPMEFM
	{
		public Image EOAMOBPEGCC;

		public Text NLOFCLEDGCG;

		public Image GEFPBLEHLCF;

		public Text JDJEIBGGGKD;

		public Text EGGFMCMCMOK;

		public AGCNOEPMEFM(GameObject LLJMDMEOLKJ)
		{
			LuaBindingNew componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			EOAMOBPEGCC = componentInChildren.GMBACJEEACH<Image>("mImg_RateFrom");
			NLOFCLEDGCG = componentInChildren.GMBACJEEACH<Text>("mText_RateFrom");
			GEFPBLEHLCF = componentInChildren.GMBACJEEACH<Image>("mImg_RateTarget");
			JDJEIBGGGKD = componentInChildren.GMBACJEEACH<Text>("mText_RateTarget");
			EGGFMCMCMOK = componentInChildren.GMBACJEEACH<Text>("mText_Content");
		}
	}

	private uint FEJNILNCPEL;

	private uint IEELGIJIDAL;

	private AGCNOEPMEFM BBMNEBPFMPL;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private void GNPBBHMMAKN()
	{
		BBMNEBPFMPL.EOAMOBPEGCC.sprite = APCFNMEIDEM.DEAANHECEMI(FEJNILNCPEL);
		BBMNEBPFMPL.GEFPBLEHLCF.sprite = APCFNMEIDEM.DEAANHECEMI(IEELGIJIDAL);
		KJGOIADBFBH dataById = LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(FEJNILNCPEL);
		KJGOIADBFBH dataById2 = LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(IEELGIJIDAL);
		BBMNEBPFMPL.NLOFCLEDGCG.text = dataById.LBAHFFPMGPP.EFBNCCHMFCE;
		BBMNEBPFMPL.JDJEIBGGGKD.text = dataById2.LBAHFFPMGPP.EFBNCCHMFCE;
		BBMNEBPFMPL.EGGFMCMCMOK.text = HOMJKCMHFCE.OEFJKLGKDEC(103160);
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.22f, (object data) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UISimcombatGoldUpDialog);
		});
	}

	public IHCIFLEELDB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		BBMNEBPFMPL = new AGCNOEPMEFM(MLLNNPOCEDM);
		NBICCPJAGJJ nBICCPJAGJJ = (NBICCPJAGJJ)MMCIMBBDCPD.CEGOMBCLFEM;
		FEJNILNCPEL = nBICCPJAGJJ.JIGEFNHJBBE;
		IEELGIJIDAL = nBICCPJAGJJ.KKGEHCPMFDC;
		GNPBBHMMAKN();
	}

	protected override void FALCDMCOLAO()
	{
		IGGJIGCDGHA?.OFCHJEBIIKP();
		base.FALCDMCOLAO();
	}
}
