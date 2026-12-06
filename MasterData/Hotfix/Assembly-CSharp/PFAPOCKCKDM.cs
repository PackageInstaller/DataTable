using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFAPOCKCKDM : LAFHHMMEIFI
{
	private struct PONLIPMLIKL
	{
		public int LMAOFPPAKDA;

		public string KJHHLOMMKOH;
	}

	private Dictionary<uint, PONLIPMLIKL> BGBMEBMOEOB = new Dictionary<uint, PONLIPMLIKL>
	{
		{
			21u,
			new PONLIPMLIKL
			{
				LMAOFPPAKDA = 4,
				KJHHLOMMKOH = "Icon_ActivityDropUpCash_L_WeaponExp"
			}
		},
		{
			31u,
			new PONLIPMLIKL
			{
				LMAOFPPAKDA = 3,
				KJHHLOMMKOH = "Icon_ActivityDropUpCash_L_ChrExp"
			}
		},
		{
			22u,
			new PONLIPMLIKL
			{
				LMAOFPPAKDA = 2,
				KJHHLOMMKOH = "Icon_ActivityDropUpCash_L_Equip"
			}
		},
		{
			41u,
			new PONLIPMLIKL
			{
				LMAOFPPAKDA = 1,
				KJHHLOMMKOH = "Icon_ActivityDropUpCash_L_WeaponPart"
			}
		},
		{
			20u,
			new PONLIPMLIKL
			{
				LMAOFPPAKDA = 0,
				KJHHLOMMKOH = "Icon_ActivityDropUpCash_L_Gold"
			}
		}
	};

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private List<MJHJCPICCOD> PBNPHDDDOHB = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PDBODOOLDOD;

	private Button CLGCPGOHAND;

	private UICountdown IEDAMBOBOGE;

	private Text JLANDIPLNBF;

	private ScrollListChild FAALMOIFKAC;

	private Button MFOACPGPPMN;

	private Image EFEGNMHMMLE;

	private Animator KNLOEPNJDIK;

	public PFAPOCKCKDM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		NFHBMIDOHMF();
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		PDBODOOLDOD.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		IEDAMBOBOGE.GMBABDPHHIL(DFENLGALDEA);
		NFHBMIDOHMF();
		GGOCFLDOGHF(dataById);
		BLHDLDCLKNG dataById2 = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(FNGJOOCFPDL);
		uint key = 0u;
		for (int i = 0; i < dataById2.JOFKANPGNHN.Count; i++)
		{
			key = dataById2.JOFKANPGNHN[i];
		}
		if (BGBMEBMOEOB.TryGetValue(key, out var value))
		{
			KNLOEPNJDIK.SetInteger(GGKJCGLJEKO, value.LMAOFPPAKDA);
			EFEGNMHMMLE.sprite = APCFNMEIDEM.ELMBHNGLMGJ("Activity/DropUp/" + value.KJHHLOMMKOH);
		}
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = BMHGNAFGLNM;
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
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

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NFHBMIDOHMF();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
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
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void GGOCFLDOGHF(IONLBPFBHCB BNJFJFHJADC)
	{
		if (!MFOJJCADFLK.FNGCCMMKDEK(BNJFJFHJADC.DCKHJEPAPOG))
		{
			string[] array = BNJFJFHJADC.DCKHJEPAPOG.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				uint iHCHOJFOAAJ = uint.Parse(array[i]);
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, 0, 0L);
				PBNPHDDDOHB.Add(mJHJCPICCOD);
			}
		}
	}

	private void NFHBMIDOHMF()
	{
		for (int num = PBNPHDDDOHB.Count - 1; num >= 0; num--)
		{
			PBNPHDDDOHB.get_Item(num).MHEEICBDOEE();
		}
		PBNPHDDDOHB.Clear();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void MHEEICBDOEE()
	{
	}
}
