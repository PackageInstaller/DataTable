using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KKLKNJNEIKF : LAFHHMMEIFI
{
	[CompilerGenerated]
	private sealed class DJIDGJDNFON
	{
		public KKLKNJNEIKF _003C_003E4__this;

		public string commanderName;

		public BJOFPJBKKAA data;

		public DJIDGJDNFON()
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

		internal void EPJFMMHGGCP(string path, Object o, object u)
		{
			_003C_003E4__this.OHINFCCBHBP = (GameObject)o;
			if (!(_003C_003E4__this.OHINFCCBHBP == null))
			{
				_003C_003E4__this.CLJBBAKNJCO = _003C_003E4__this.OHINFCCBHBP.GetComponent<GFSpineUI>();
				if (_003C_003E4__this.CLJBBAKNJCO != null)
				{
					_003C_003E4__this.CLJBBAKNJCO.DFGBMGNIAOB(NMBFAHLNFFF: true);
					_003C_003E4__this.CLJBBAKNJCO.PBEDHJLFBHF(commanderName);
					_003C_003E4__this.CLJBBAKNJCO.PADJHECFOCO("idle", EIJJJNEBLLN: true);
					_003C_003E4__this.CLJBBAKNJCO.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
					_003C_003E4__this.CLJBBAKNJCO.PADJHECFOCO(1, data.FDJBBFIDIFC, EIJJJNEBLLN: true);
				}
				_003C_003E4__this.OHINFCCBHBP.transform.SetParent(_003C_003E4__this.IMMNKBPCEGH, worldPositionStays: false);
				_003C_003E4__this.OHINFCCBHBP.transform.localPosition = Vector3.zero;
			}
		}
	}

	[CompilerGenerated]
	private sealed class PNBLHCFDPNL
	{
		public KKLKNJNEIKF _003C_003E4__this;

		public string spineName;

		public PNBLHCFDPNL()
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

		internal void GOPGLIJLKND(string path, Object o, object u)
		{
			_003C_003E4__this.CMGAFLCJEIO = (GameObject)o;
			if (!(_003C_003E4__this.CMGAFLCJEIO == null))
			{
				GFSpineUI component = _003C_003E4__this.CMGAFLCJEIO.GetComponent<GFSpineUI>();
				if (component != null)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					component.PBEDHJLFBHF(spineName);
					component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				}
				_003C_003E4__this.CMGAFLCJEIO.transform.SetParent(_003C_003E4__this.OJAGBOKKAON, worldPositionStays: false);
				_003C_003E4__this.CMGAFLCJEIO.transform.localPosition = Vector3.zero;
			}
		}
	}

	private uint OMPKIALFHKL = 1017u;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private GameObject OHINFCCBHBP;

	private GameObject CMGAFLCJEIO;

	private GFSpineUI CLJBBAKNJCO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button CLGCPGOHAND;

	private UICountdown AEAEMNGPIFA;

	private Text DCMBJCNLOPN;

	private Text DCLHIBHKHKB;

	private ScrollListChild HFGHFMJGDEH;

	private Button MFOACPGPPMN;

	private RectTransform OJAGBOKKAON;

	private RectTransform IMMNKBPCEGH;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (HFGHFMJGDEH != null)
		{
			HFGHFMJGDEH.transform.localPosition = Vector3.zero;
		}
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			BJOFPJBKKAA dataById = LKPKEOCIFAI.OEKNJOFHGNA.GetDataById(FNGJOOCFPDL);
			if (dataById != null)
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.KEAADGMADJC);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PPLLHILLAJP();
	}

	private void IIJICHDKHPG(GameObject PJIBLJBPEAO)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and F4
		if (/*Error near IL_0004: Stack underflow*/ >= checked(/*Error near IL_0002: Stack underflow*/ * 6))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/) >= 2.6461957E-09f)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6f;
		/*Error near IL_001a: Unknown opcode: 0xA8*/;
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	private void DJCEPCFJPAP()
	{
		if (OHINFCCBHBP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OHINFCCBHBP);
			OHINFCCBHBP = null;
			CLJBBAKNJCO = null;
		}
		if (CMGAFLCJEIO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CMGAFLCJEIO);
			CMGAFLCJEIO = null;
		}
	}

	private void OKCIDFPCPOB()
	{
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH.transform, OCGOGGDCOFE: true);
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(array[i]);
				mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ);
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		DJCEPCFJPAP();
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
		DJCEPCFJPAP();
	}

	private void PPLLHILLAJP()
	{
		BJOFPJBKKAA dataById = LKPKEOCIFAI.OEKNJOFHGNA.GetDataById(FNGJOOCFPDL);
		if (dataById != null)
		{
			OMPKIALFHKL = dataById.GPCKOBHFIEK;
		}
		IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (dataById2 != null)
		{
			DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			DCMBJCNLOPN.text = dataById2.OMIBMHHMEMM.EFBNCCHMFCE;
			AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
			FFOIIHJFIBC();
			OKCIDFPCPOB();
			HNPDKPBBNJF.FPNPPHIPMGF(MFOACPGPPMN, ECACABAAFDJ: true);
			MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
			MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = IIJICHDKHPG;
			ECGLGONCHLD();
			IOPBGGCBCPM(OMPKIALFHKL);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Content");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		OJAGBOKKAON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineL");
		IMMNKBPCEGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineR");
	}

	public KKLKNJNEIKF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void IOPBGGCBCPM(uint GLMHFKJLMDP)
	{
		PNBLHCFDPNL CS_0024_003C_003E8__locals10 = new PNBLHCFDPNL();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (CMGAFLCJEIO != null || GLMHFKJLMDP == 0)
		{
			return;
		}
		uint num = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP).HFEHAIICHFN;
		CS_0024_003C_003E8__locals10.spineName = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(num).ENLMGGLOEFO;
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals10.spineName, (string path, Object o, object u) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.CMGAFLCJEIO = (GameObject)o;
			if (!(CS_0024_003C_003E8__locals10._003C_003E4__this.CMGAFLCJEIO == null))
			{
				GFSpineUI component = CS_0024_003C_003E8__locals10._003C_003E4__this.CMGAFLCJEIO.GetComponent<GFSpineUI>();
				if (component != null)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					component.PBEDHJLFBHF(CS_0024_003C_003E8__locals10.spineName);
					component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				}
				CS_0024_003C_003E8__locals10._003C_003E4__this.CMGAFLCJEIO.transform.SetParent(CS_0024_003C_003E8__locals10._003C_003E4__this.OJAGBOKKAON, worldPositionStays: false);
				CS_0024_003C_003E8__locals10._003C_003E4__this.CMGAFLCJEIO.transform.localPosition = Vector3.zero;
			}
		});
	}

	private void ECGLGONCHLD()
	{
		DJIDGJDNFON CS_0024_003C_003E8__locals20 = new DJIDGJDNFON();
		CS_0024_003C_003E8__locals20._003C_003E4__this = this;
		if (OHINFCCBHBP != null)
		{
			return;
		}
		CS_0024_003C_003E8__locals20.data = LKPKEOCIFAI.OEKNJOFHGNA.GetDataById(FNGJOOCFPDL);
		if (CS_0024_003C_003E8__locals20.data == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals20.commanderName = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "Player_M" : "Player_F");
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals20.commanderName, (string path, Object o, object u) =>
		{
			CS_0024_003C_003E8__locals20._003C_003E4__this.OHINFCCBHBP = (GameObject)o;
			if (!(CS_0024_003C_003E8__locals20._003C_003E4__this.OHINFCCBHBP == null))
			{
				CS_0024_003C_003E8__locals20._003C_003E4__this.CLJBBAKNJCO = CS_0024_003C_003E8__locals20._003C_003E4__this.OHINFCCBHBP.GetComponent<GFSpineUI>();
				if (CS_0024_003C_003E8__locals20._003C_003E4__this.CLJBBAKNJCO != null)
				{
					CS_0024_003C_003E8__locals20._003C_003E4__this.CLJBBAKNJCO.DFGBMGNIAOB(NMBFAHLNFFF: true);
					CS_0024_003C_003E8__locals20._003C_003E4__this.CLJBBAKNJCO.PBEDHJLFBHF(CS_0024_003C_003E8__locals20.commanderName);
					CS_0024_003C_003E8__locals20._003C_003E4__this.CLJBBAKNJCO.PADJHECFOCO("idle", EIJJJNEBLLN: true);
					CS_0024_003C_003E8__locals20._003C_003E4__this.CLJBBAKNJCO.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
					CS_0024_003C_003E8__locals20._003C_003E4__this.CLJBBAKNJCO.PADJHECFOCO(1, CS_0024_003C_003E8__locals20.data.FDJBBFIDIFC, EIJJJNEBLLN: true);
				}
				CS_0024_003C_003E8__locals20._003C_003E4__this.OHINFCCBHBP.transform.SetParent(CS_0024_003C_003E8__locals20._003C_003E4__this.IMMNKBPCEGH, worldPositionStays: false);
				CS_0024_003C_003E8__locals20._003C_003E4__this.OHINFCCBHBP.transform.localPosition = Vector3.zero;
			}
		});
	}
}
