using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BKIFAIBMNGH : LAFHHMMEIFI
{
	[CompilerGenerated]
	private sealed class HJGFIDMENPO
	{
		public uint gunId;

		public JDNDJIONECO chrData;

		internal void BIFAFJADAIB(GameObject o)
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)chrData.LEEOJJADBJO);
			}
		}

		public HJGFIDMENPO()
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

		internal void LOMFICAGPKM(GameObject o)
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				List<int> aAKOKEIHKDG = new List<int>
				{
					(int)gunId,
					4,
					0
				};
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
			}
		}
	}

	[CompilerGenerated]
	private sealed class INLEKLCGFMI
	{
		public HNOIJIAPLAD stageData;

		public INLEKLCGFMI()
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

		internal void PPFLDILJKGP(GameObject o)
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<FBMILMFLJFI>.Instance.GKBGPPINPGA(stageData);
			}
		}
	}

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	private Dictionary<uint, GameObject> GHGLAPICADB = new Dictionary<uint, GameObject>();

	private GameObject BPNAMLNEDMJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private RectTransform HFGHFMJGDEH;

	private RectTransform KEHGLNKGCKO;

	private Button MFOACPGPPMN;

	private GFButton NAOJFEMEPIJ;

	private Image JLJOHOMBBEP;

	private Text GHKFPDKJFFK;

	private Image KNGEOLAIADA;

	private Component PFGAJCDENDG;

	private GFButton PPPLBMMNGGH;

	private Image CFADIOFLMKN;

	private Image EGMJHKAAIDG;

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (dataById == null)
		{
			return;
		}
		JDNDJIONECO dataById2 = LKPKEOCIFAI.KBFPGFKFICN.GetDataById(FNGJOOCFPDL);
		if (dataById2 == null)
		{
			return;
		}
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		Singleton<BCACCKEAKGB>.Instance.KPAHIJLHPAA(FNGJOOCFPDL);
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		foreach (KeyValuePair<uint, uint> item in Singleton<BCACCKEAKGB>.Instance.ACDBAAPEGLC(FNGJOOCFPDL))
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
		foreach (KeyValuePair<uint, GameObject> item2 in GHGLAPICADB)
		{
			item2.Value.SetActive(item2.Key == FNGJOOCFPDL);
		}
		if (!GHGLAPICADB.ContainsKey(FNGJOOCFPDL))
		{
			BPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Activity/ChrModification/" + dataById2.FNGEAAMMHNN + ".prefab", MOAEJIFDJCF: false);
			if (BPNAMLNEDMJ != null)
			{
				GHGLAPICADB.Add(FNGJOOCFPDL, Object.Instantiate(BPNAMLNEDMJ, KEHGLNKGCKO));
			}
		}
		KNGEOLAIADA.sprite = APCFNMEIDEM.MNNDLLHFMMD(dataById2.BGJJBAPBFAA);
		if (ColorUtility.TryParseHtmlString("#" + dataById2.AKEBAKCOFIB, out var color))
		{
			EGMJHKAAIDG.color = color;
		}
		if (ColorUtility.TryParseHtmlString("#" + dataById2.ADBGBECDIDJ, out var color2))
		{
			color2.a = CFADIOFLMKN.color.a;
			CFADIOFLMKN.color = color2;
		}
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		JLJOHOMBBEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Duty");
		GHKFPDKJFFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunName");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		PFGAJCDENDG = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Video");
		PPPLBMMNGGH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Modification");
		CFADIOFLMKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Mask");
		EGMJHKAAIDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconBg");
	}

	private void EDCDDBDGCMD()
	{
		HJGFIDMENPO CS_0024_003C_003E8__locals14 = new HJGFIDMENPO();
		CS_0024_003C_003E8__locals14.chrData = LKPKEOCIFAI.KBFPGFKFICN.GetDataById(FNGJOOCFPDL);
		if (CS_0024_003C_003E8__locals14.chrData == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals14.gunId = CS_0024_003C_003E8__locals14.chrData.MNOGGNIFMED;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CS_0024_003C_003E8__locals14.gunId);
		NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(dataById.NLICOIEBJDC);
		JLJOHOMBBEP.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById2.HJANMMINPGN + "_ChrTry");
		GHKFPDKJFFK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ.gameObject).onClick = (GameObject o) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				List<int> aAKOKEIHKDG = new List<int>
				{
					(int)CS_0024_003C_003E8__locals14.gunId,
					4,
					0
				};
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
			}
		};
		if (CS_0024_003C_003E8__locals14.chrData.AKLDKDNDKIP != null && CS_0024_003C_003E8__locals14.chrData.AKLDKDNDKIP.Count > 0)
		{
			INLEKLCGFMI CS_0024_003C_003E8__locals13 = new INLEKLCGFMI();
			uint num = CS_0024_003C_003E8__locals14.chrData.AKLDKDNDKIP[0];
			CS_0024_003C_003E8__locals13.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
			MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = (GameObject o) =>
			{
				if (!CPCHHGOFGPK.NADKMOPHAHO())
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
					Singleton<FBMILMFLJFI>.Instance.GKBGPPINPGA(CS_0024_003C_003E8__locals13.stageData);
				}
			};
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num);
			for (int num2 = 0; num2 < JHDGFPINPLC.Count; num2++)
			{
				JHDGFPINPLC.get_Item(num2).OEHACFHOMIH(oJKLJBHFLLF.IGAHIEELFOG != 0);
			}
		}
		if (Singleton<JPNCPBHPNLA>.Instance.BPIBNCCDKOJ(CS_0024_003C_003E8__locals14.chrData.MNOGGNIFMED))
		{
			PPPLBMMNGGH.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(PPPLBMMNGGH).onClick = (GameObject o) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals14.chrData.LEEOJJADBJO);
			}
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public BKIFAIBMNGH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OHFINPJHGHO();
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
		EDCDDBDGCMD();
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MHEEICBDOEE();
	}

	public void MHEEICBDOEE()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		foreach (KeyValuePair<uint, GameObject> item in GHGLAPICADB)
		{
			Object.Destroy(item.Value);
		}
		GHGLAPICADB.Clear();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BPNAMLNEDMJ);
	}
}
