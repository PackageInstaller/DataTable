using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKIEGKGIKAL : LAFHHMMEIFI
{
	[CompilerGenerated]
	private sealed class LCNLMNEOEDC
	{
		public uint gachaId;

		public LCNLMNEOEDC()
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

	[CompilerGenerated]
	private sealed class MBGEMAKFANE
	{
		public uint gunId;

		public PCODPEIDJAH gunData;

		public HNOIJIAPLAD stageData;

		public LCNLMNEOEDC CS_0024_003C_003E8__locals1;

		public MBGEMAKFANE()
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

		internal void DOACMCHNNFC(GameObject o)
		{
			PBFFJGGCJIH.LLCFHNLCHIG(gunData.IBFFILGEKIN + ".usm", DMOMGLOICFB.eVideoPath, () =>
			{
			}, KDENJOBHODO: true, 1f, IJNGEGFKAHO: false, -1, 0, new uint[2] { gunData.KBPLKHOKBIM, gunData.CNABKHFNNCE });
		}

		internal void HHOIMLNHKAD(GameObject o)
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				List<int> aAKOKEIHKDG = new List<int>
				{
					(int)gunId,
					4,
					(int)CS_0024_003C_003E8__locals1.gachaId
				};
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
			}
		}

		internal void FHPDKFEKMAJ(GameObject o)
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

	private GFButton PFGAJCDENDG;

	private Button AFKEKAJAIEM;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		OHFINPJHGHO();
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
		PFGAJCDENDG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Video");
		AFKEKAJAIEM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GotoB");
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

	public override void OHFINPJHGHO()
	{
		LCNLMNEOEDC lCNLMNEOEDC = new LCNLMNEOEDC();
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		Singleton<BMOCEHBGGKJ>.Instance.ONLOOCDFCOG(FNGJOOCFPDL);
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
		foreach (KeyValuePair<uint, uint> item in Singleton<BMOCEHBGGKJ>.Instance.ACDBAAPEGLC(FNGJOOCFPDL))
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
		BBGIGIOKOGF dataById2 = LKPKEOCIFAI.DIBAAMMFDBF.GetDataById(FNGJOOCFPDL);
		bool flag = dataById2.KBACEINNKIC == 0;
		MFOACPGPPMN.transform.parent.gameObject.SetActive(flag);
		AFKEKAJAIEM.transform.parent.gameObject.SetActive(!flag);
		foreach (KeyValuePair<uint, GameObject> item2 in GHGLAPICADB)
		{
			item2.Value.SetActive(item2.Key == FNGJOOCFPDL);
		}
		if (!GHGLAPICADB.ContainsKey(FNGJOOCFPDL))
		{
			BPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Activity/ChrTry/" + dataById2.FNGEAAMMHNN + ".prefab", MOAEJIFDJCF: false);
			if (BPNAMLNEDMJ != null)
			{
				GHGLAPICADB.Add(FNGJOOCFPDL, Object.Instantiate(BPNAMLNEDMJ, KEHGLNKGCKO));
			}
		}
		KNGEOLAIADA.sprite = APCFNMEIDEM.MNNDLLHFMMD(dataById2.BGJJBAPBFAA);
		lCNLMNEOEDC.gachaId = uint.Parse(dataById2.BCHKCJMBCJF);
		PPFOGGEBJNC dataById3 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(lCNLMNEOEDC.gachaId);
		if (dataById3 == null)
		{
			return;
		}
		MBGEMAKFANE CS_0024_003C_003E8__locals13 = new MBGEMAKFANE();
		CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1 = lCNLMNEOEDC;
		CS_0024_003C_003E8__locals13.gunId = uint.Parse(dataById3.MCMELFEKIFB);
		CS_0024_003C_003E8__locals13.gunData = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CS_0024_003C_003E8__locals13.gunId);
		NJEACMNLNFB dataById4 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(CS_0024_003C_003E8__locals13.gunData.NLICOIEBJDC);
		JLJOHOMBBEP.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById4.HJANMMINPGN + "_ChrTry");
		GHKFPDKJFFK.text = CS_0024_003C_003E8__locals13.gunData.LOFOELMBDBM.EFBNCCHMFCE;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ.gameObject).onClick = (GameObject o) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				List<int> aAKOKEIHKDG = new List<int>
				{
					(int)CS_0024_003C_003E8__locals13.gunId,
					4,
					(int)CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.gachaId
				};
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(4001, NKMHJCKPONM: false, aAKOKEIHKDG);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(PFGAJCDENDG.gameObject).onClick = (GameObject o) =>
		{
			PBFFJGGCJIH.LLCFHNLCHIG(CS_0024_003C_003E8__locals13.gunData.IBFFILGEKIN + ".usm", DMOMGLOICFB.eVideoPath, () =>
			{
			}, KDENJOBHODO: true, 1f, IJNGEGFKAHO: false, -1, 0, new uint[2]
			{
				CS_0024_003C_003E8__locals13.gunData.KBPLKHOKBIM,
				CS_0024_003C_003E8__locals13.gunData.CNABKHFNNCE
			});
		};
		uint num2 = uint.Parse(dataById3.JJJCIPHCKHN);
		CS_0024_003C_003E8__locals13.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num2);
		ButtonEventTriggerListener.KLCLKGNOJHB onClick = (GameObject o) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				Singleton<FBMILMFLJFI>.Instance.GKBGPPINPGA(CS_0024_003C_003E8__locals13.stageData);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = onClick;
		MHCKECCEIAH.DCCGIKDBLPO(AFKEKAJAIEM).onClick = onClick;
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num2);
		for (int num3 = 0; num3 < JHDGFPINPLC.Count; num3++)
		{
			JHDGFPINPLC.get_Item(num3).OEHACFHOMIH(oJKLJBHFLLF.IGAHIEELFOG != 0);
		}
	}

	public AKIEGKGIKAL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MHEEICBDOEE();
	}
}
