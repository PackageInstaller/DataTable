using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKCMDIOMMIH : LAFHHMMEIFI
{
	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button CLGCPGOHAND;

	private Text DCMBJCNLOPN;

	private Button MFOACPGPPMN;

	private UICountdown AEAEMNGPIFA;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PPLLHILLAJP();
	}

	public IKCMDIOMMIH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	private unsafe void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Expected F4, but got I4
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_004c: Invalid comparison between Unknown and F4
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_004c: Invalid comparison between Unknown and F4
		*(float*)(nint)/*Error near IL_0002: Stack underflow*/ = 8f;
		if ((int)/*Error near IL_0005: Stack underflow*/ > (int)checked((uint)/*Error near IL_0003: Stack underflow*/))
		{
			if (2 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (ushort)/*Error near IL_000c: Stack underflow*/;
			}
			if ((int)/*Error near IL_000c: ldloc 3 (out-of-bounds)*/ <= 80)
			{
				/*Error near IL_0012: starg 218 (out-of-bounds)*/;
				if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0016: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0047: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_004e: Stack underflow*/ <= 2.8052708E-07f)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_004e: Read out of bounds.*/;
		}
		if (/*Error near IL_003d: Stack underflow*/ <= /*Error near IL_003d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0041: Stack underflow*/ <= 16)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0046: Stack underflow*/ <= /*Error near IL_0046: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_004e: Stack underflow*/ <= 2.8052708E-07f)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_004e: Read out of bounds.*/;
	}

	private void BMHGNAFGLNM(GameObject PJIBLJBPEAO)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JJCPCAMCGPJ.BJHIGAPDGBP);
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(260220), dataById.ENJJKNKAPML.EFBNCCHMFCE);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		DCMBJCNLOPN.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = BMHGNAFGLNM;
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
