using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MGMPJBGLNGL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MKKOMAPMIMN
	{
		public MGMPJBGLNGL _003C_003E4__this;

		public int index;

		public MKKOMAPMIMN()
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

		internal void GOPODIJPIII(object obj)
		{
			_003C_003E4__this.MNPFLMBDKEK.BAKMEAMJNJG(index, IBNEEGGFFAD: true, 0.2f);
		}
	}

	private static int EAFLHPHMLBF;

	private int AGABAINNCEO = -1;

	private uint DHDKPCMOLND;

	private int CIIOGPDAHMH;

	private List<GOHABFIOHJL> NGBGMOECBMD = new List<GOHABFIOHJL>();

	private List<FFAPIIHGKIG> OLADDELOFOF = new List<FFAPIIHGKIG>();

	private Action<int> PMDIGANMNFH;

	private uint OOJOGCOECGI;

	private ELFHGMIKNKC CMOFLNMMJFL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button KNLDCCFGPJA;

	private GFButton EHEHFLOKMCG;

	private GFButton GGMOOAPGDEF;

	private Button LKCDBAIEFKO;

	private Button GHDMDAPFCCB;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private RectTransform JBAEGKLNBLD;

	private RectTransform OIPBBKAMALJ;

	private ScrollRectWrap MNPFLMBDKEK;

	private ScrollListChild PPOCIDJDMMH;

	private RectTransform HDNOCBKKKCH;

	private GFButton JIDEFFKBLJA;

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41313u, BOFJPACLILI);
		Singleton<MessageSystemEx>.Instance.AddListener(1135u, NEBDCCACGHK);
		Singleton<MessageSystemEx>.Instance.AddListener(41609u, FMBLGBAHKPD);
	}

	private void ONPCGBCCECK(bool FFLOBPPFHPI)
	{
		MKKOMAPMIMN CS_0024_003C_003E8__locals8 = new MKKOMAPMIMN();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		BMDACKBIMJD();
		NKKLEONPOMG();
		CS_0024_003C_003E8__locals8.index = CIIOGPDAHMH;
		if (FFLOBPPFHPI)
		{
			CS_0024_003C_003E8__locals8.index = EAFLHPHMLBF;
		}
		else
		{
			for (int i = 0; i < OLADDELOFOF.Count; i++)
			{
				if (OLADDELOFOF.get_Item(i).KBELKNMPHPB)
				{
					BNKLMFHDFIM dOBPJKAEKBP = OLADDELOFOF.get_Item(i).DOBPJKAEKBP;
					FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(dOBPJKAEKBP.BJHIGAPDGBP);
					int num = PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{GOHABFIOHJL.PEJIDIHKOJF}_{dOBPJKAEKBP.BJHIGAPDGBP}", 0);
					if (dataById.BPDMFDJPNKJ && num == 0)
					{
						CS_0024_003C_003E8__locals8.index = i;
					}
				}
			}
		}
		MNPFLMBDKEK.verticalNormalizedPosition = 1f;
		OBGMEJHHPEB();
		KFMFAONGONG(CS_0024_003C_003E8__locals8.index, OLADDELOFOF.get_Item(CS_0024_003C_003E8__locals8.index).DOBPJKAEKBP.BJHIGAPDGBP);
		OIPBBKAMALJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		CMOFLNMMJFL?.OFCHJEBIIKP();
		CMOFLNMMJFL = null;
		CMOFLNMMJFL = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object obj) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.MNPFLMBDKEK.BAKMEAMJNJG(CS_0024_003C_003E8__locals8.index, IBNEEGGFFAD: true, 0.2f);
		});
	}

	private void BPKIHIAEBEK(GameObject PJIBLJBPEAO)
	{
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = NBENLKACODI;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = AMDENPPJGMA;
		MHCKECCEIAH.DCCGIKDBLPO(EHEHFLOKMCG).onClick = CJHIEHJBEBA;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = KCLICGIKMFJ;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = JNAJPKKOOHG;
		MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = PPGMJMFADFM;
		MHCKECCEIAH.DCCGIKDBLPO(JIDEFFKBLJA).onClick = HFMAGMNKDOP;
		EOEFCKDNDBN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EOEFCKDNDBN.interactable = false;
		BKLNOBHICGJ();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MAIFJPCNBGP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
	}

	private void CJHIEHJBEBA(GameObject PJIBLJBPEAO)
	{
		switch (LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(DHDKPCMOLND).NJOEKMNNHKL)
		{
		case 1u:
			LAOOLOKIKIO();
			break;
		case 2u:
			FOJKDMNBMJO();
			break;
		}
	}

	public void OBGMEJHHPEB()
	{
		float height = PPOCIDJDMMH.transform.parent.GetComponent<RectTransform>().rect.height;
		float minHeight = PPOCIDJDMMH.childItem.GetComponent<LayoutElement>().minHeight;
		float num = (height - minHeight) * 0.5f;
		VerticalLayoutGroup component = PPOCIDJDMMH.GetComponent<VerticalLayoutGroup>();
		component.padding.top = (int)num;
		component.padding.bottom = (int)num;
		MNPFLMBDKEK.LPGHBBNLIFA(116f);
		PMDIGANMNFH = (int JFDBEBMJNEE) =>
		{
			NAGKJHMEFBB(JFDBEBMJNEE);
		};
		MNPFLMBDKEK.NAGKJHMEFBB += PMDIGANMNFH;
		MNPFLMBDKEK.PMMPIGJLONJ += NLCMKHAFEDB;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		MAIFJPCNBGP();
	}

	private void NPDIIDCNIGD()
	{
		BNKLMFHDFIM dOBPJKAEKBP = OLADDELOFOF.get_Item(AGABAINNCEO).DOBPJKAEKBP;
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(DHDKPCMOLND);
		EHEHFLOKMCG.transform.parent.gameObject.JMHGAPHAOEO(dOBPJKAEKBP.GKOCPPCFGLO.IDHNKHMOEHN);
		GGMOOAPGDEF.transform.parent.gameObject.JMHGAPHAOEO(dOBPJKAEKBP.GKOCPPCFGLO.IDHNKHMOEHN);
		LKCDBAIEFKO.transform.parent.gameObject.JMHGAPHAOEO(dOBPJKAEKBP.GKOCPPCFGLO.IDHNKHMOEHN);
		JBAEGKLNBLD.transform.gameObject.JMHGAPHAOEO(!dOBPJKAEKBP.GKOCPPCFGLO.IDHNKHMOEHN && dataById.ECEKAPFPMDI);
		if (dataById.ECEKAPFPMDI && dataById.IDHNKHMOEHN.Count > 0)
		{
			uint key = dataById.IDHNKHMOEHN.First().Key;
			uint value = dataById.IDHNKHMOEHN.First().Value;
			int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(key, MDNIILLFDAD: false, 0L);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(dataById.IDHNKHMOEHN.First().Key);
			if (num >= value)
			{
				ALECGJNLLNK.text = $"{num}/{value}";
			}
			else
			{
				ALECGJNLLNK.text = $"<color=#FF5E41>{num}</color>/{value}";
			}
		}
	}

	private void NBENLKACODI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyMiniGameEnterPanel);
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(41605u, null);
	}

	[CompilerGenerated]
	private void GDPGJLNIMJA(int JFDBEBMJNEE)
	{
		NAGKJHMEFBB(JFDBEBMJNEE);
	}

	private void NKKLEONPOMG()
	{
		List<BNKLMFHDFIM> list = Singleton<BFCFEOIOHLE>.Instance.FIFGAJNPBNC;
		OLADDELOFOF.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			OLADDELOFOF.Add(new FFAPIIHGKIG
			{
				KBELKNMPHPB = true,
				DOBPJKAEKBP = list.get_Item(i)
			});
		}
		for (int j = 0; j < OLADDELOFOF.Count; j++)
		{
			if (j >= NGBGMOECBMD.Count)
			{
				NGBGMOECBMD.Add(new GOHABFIOHJL(PPOCIDJDMMH.GHHMGPGKEBD()));
			}
			NGBGMOECBMD.get_Item(j).PKBKGFGNFBL(j, OLADDELOFOF.get_Item(j), KFMFAONGONG);
			NGBGMOECBMD.get_Item(j).MAIFJPCNBGP();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(PPOCIDJDMMH.transform as RectTransform);
	}

	private unsafe void FOJKDMNBMJO()
	{
		if (AKBBEMAHOBB.JFOFLEACLHM())
		{
			AKBBEMAHOBB.LBKGEJBOKOA();
			Singleton<BFCFEOIOHLE>.Instance.JFMDIINDDKD(2u, FLGNOCOJBGK.JDMJHNDKKEA.AGLOHJMFIBK.RankGun, null, (int code3) =>
			{
				//IL_0001: Invalid comparison between Unknown and I4
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)(*(byte*)(nint)/*Error near IL_0001: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0008: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = /*Error near IL_0009: Stack underflow*/- /*Error near IL_0009: Stack underflow*/;
					/*Error near IL_0009: Unknown opcode: 0xE2*/;
				}
			});
		}
		else
		{
			DFPNANHHJIJ lCHDHKPOFMB = new DFPNANHHJIJ
			{
				NCOMDIFMKLO = KMAGFDJFJOP.LobbyDoodlejump,
				BEBCKBIEIDE = Singleton<NBKALKLCGJC>.Instance.FOANHFLDAIN
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameRankDialog, lCHDHKPOFMB);
		}
	}

	private void KKKNJMIHNIC()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyShootEnterPanel);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BOFJPACLILI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NKKLEONPOMG();
		KFMFAONGONG(AGABAINNCEO, DHDKPCMOLND);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ONPCGBCCECK(FFLOBPPFHPI: false);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41313u, BOFJPACLILI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, NEBDCCACGHK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41609u, FMBLGBAHKPD);
	}

	private void MAIFJPCNBGP()
	{
		for (int i = 0; i < NGBGMOECBMD.Count; i++)
		{
			NGBGMOECBMD.get_Item(i).MAIFJPCNBGP();
		}
	}

	public override void KOEBHNEGABE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool CEHPAIFMFEJ = false, bool HCBGDFJMKCK = false)
	{
		base.KOEBHNEGABE(CALAGKJPPDG, LCHDHKPOFMB, CEHPAIFMFEJ, HCBGDFJMKCK);
		MAIFJPCNBGP();
		ONPCGBCCECK(FFLOBPPFHPI: true);
	}

	private void HFMAGMNKDOP(GameObject PJIBLJBPEAO)
	{
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(DHDKPCMOLND);
		if (dataById.IDHNKHMOEHN.Count > 0)
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(dataById.IDHNKHMOEHN.First().Key, GCKPICGHAPN: true), -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	public MGMPJBGLNGL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
		OOJOGCOECGI = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void BMDACKBIMJD()
	{
		if (OOJOGCOECGI != 0)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(OOJOGCOECGI).GBNCDMBLKMC().transform.Find("MiniGameCameraPoint");
			if (transform != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(transform.transform, null, 30f);
			}
		}
	}

	private unsafe void LAOOLOKIKIO()
	{
		if (APINDAPFNOF.JFOFLEACLHM())
		{
			APINDAPFNOF.LBKGEJBOKOA();
			Singleton<BFCFEOIOHLE>.Instance.JFMDIINDDKD(1u, FLGNOCOJBGK.JDMJHNDKKEA.AGLOHJMFIBK.RankGun, null, (int code3) =>
			{
				//IL_0001: Invalid comparison between Unknown and I4
				//IL_000b: Invalid comparison between Unknown and F4
				if ((int)/*Error near IL_0006: Stack underflow*/ <= (int)(*(byte*)(nint)/*Error near IL_0001: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_0010: Stack underflow*/ >= 0.00043269445f)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0014: Stack underflow*/)[/*Error near IL_0014: Stack underflow*/] = *(float*)(nint)/*Error near IL_0013: Stack underflow*/;
				if (/*Error near IL_001b: Stack underflow*/ >= /*Error near IL_0014: ldarg 57 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 8;
				/*Error near IL_001e: Unknown opcode: 0xE1*/;
			});
		}
		else
		{
			DFPNANHHJIJ lCHDHKPOFMB = new DFPNANHHJIJ
			{
				NCOMDIFMKLO = KMAGFDJFJOP.LobbyShootspace,
				BEBCKBIEIDE = Singleton<BMDIPEFJKEB>.Instance.HDMOJMJNJHN
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameRankDialog, lCHDHKPOFMB);
		}
	}

	public void NAGKJHMEFBB(int DAPLHMPBLLP)
	{
	}

	private void AMDENPPJGMA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.EFKBALBLACF();
		Singleton<MessageSystemEx>.Instance.SendMessage(41605u, null);
	}

	private void NEBDCCACGHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BMDACKBIMJD();
	}

	private void JNAJPKKOOHG(GameObject PJIBLJBPEAO)
	{
		EAFLHPHMLBF = AGABAINNCEO;
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(DHDKPCMOLND);
		PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{GOHABFIOHJL.PEJIDIHKOJF}_{DHDKPCMOLND}", 1);
		switch (dataById.NJOEKMNNHKL)
		{
		case 1u:
			KKKNJMIHNIC();
			break;
		case 2u:
			JGIEBPLLEFD();
			break;
		}
	}

	private void NLCMKHAFEDB(PointerEventData BPNAMLNEDMJ)
	{
		int num = Mathf.Clamp(MNPFLMBDKEK.NKFICFEJFPB, 0, OLADDELOFOF.Count - 1);
		KFMFAONGONG(num, OLADDELOFOF.get_Item(num).DOBPJKAEKBP.BJHIGAPDGBP);
	}

	private void FMBLGBAHKPD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(DHDKPCMOLND);
		bool eCACABAAFDJ = false;
		if (dataById.NJOEKMNNHKL == 1)
		{
			Singleton<BMDIPEFJKEB>.Instance.CJFMCDMJPLB(DHDKPCMOLND);
			eCACABAAFDJ = Singleton<BMDIPEFJKEB>.Instance.KCNIJFGPIBM();
		}
		else if (dataById.NJOEKMNNHKL == 2)
		{
			Singleton<NBKALKLCGJC>.Instance.NPEJJBGHLMD(DHDKPCMOLND);
			eCACABAAFDJ = Singleton<NBKALKLCGJC>.Instance.KCNIJFGPIBM();
		}
		HDNOCBKKKCH.parent.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
		MNPFLMBDKEK.NAGKJHMEFBB -= PMDIGANMNFH;
		MNPFLMBDKEK.PMMPIGJLONJ -= NLCMKHAFEDB;
	}

	private void JGIEBPLLEFD()
	{
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(DHDKPCMOLND);
		Singleton<NBKALKLCGJC>.Instance.KJCIKGFCDEP = dataById.CIMJNDGGMHA;
		Singleton<CELCHKNHOEB>.Instance.HIEEPMPIBJD();
		Singleton<CELCHKNHOEB>.Instance.MGOPBLGIHCE = Singleton<NBKALKLCGJC>.Instance.EDFGEJADKBM;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyDoodleJumpEnterPanel, new GLHFFCCMCDH.KCCCEGMKKFN(DHDKPCMOLND));
	}

	private void PPGMJMFADFM(GameObject PJIBLJBPEAO)
	{
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(DHDKPCMOLND);
		if (dataById.IDHNKHMOEHN.Count > 0)
		{
			uint key = dataById.IDHNKHMOEHN.First().Key;
			uint value = dataById.IDHNKHMOEHN.First().Value;
			if (Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(key, MDNIILLFDAD: false, 0L) < value)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(252007));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameBuyDialog, DHDKPCMOLND);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		KNLDCCFGPJA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Des");
		EHEHFLOKMCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rank");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Buy");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		JBAEGKLNBLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrp_Buy");
		OIPBBKAMALJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpAction");
		MNPFLMBDKEK = EBPOFLJGDIC.GMBACJEEACH<ScrollRectWrap>("mGrpList");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		JIDEFFKBLJA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CostItem");
	}

	private void KFMFAONGONG(int JFDBEBMJNEE, uint IHCHOJFOAAJ)
	{
		if (AGABAINNCEO >= 0 && AGABAINNCEO != JFDBEBMJNEE)
		{
			NGBGMOECBMD.get_Item(AGABAINNCEO).ABDJHMBFMBN(JFFBEPDOIGE: true);
		}
		MNPFLMBDKEK.BAKMEAMJNJG(JFDBEBMJNEE, IBNEEGGFFAD: true, 0.2f);
		NGBGMOECBMD.get_Item(JFDBEBMJNEE).ABDJHMBFMBN(JFFBEPDOIGE: false);
		AGABAINNCEO = JFDBEBMJNEE;
		DHDKPCMOLND = IHCHOJFOAAJ;
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(IHCHOJFOAAJ);
		bool eCACABAAFDJ = false;
		if (dataById.NJOEKMNNHKL == 1)
		{
			Singleton<BMDIPEFJKEB>.Instance.CJFMCDMJPLB(DHDKPCMOLND);
			eCACABAAFDJ = Singleton<BMDIPEFJKEB>.Instance.KCNIJFGPIBM();
		}
		else if (dataById.NJOEKMNNHKL == 2)
		{
			Singleton<NBKALKLCGJC>.Instance.NPEJJBGHLMD(DHDKPCMOLND);
			eCACABAAFDJ = Singleton<NBKALKLCGJC>.Instance.KCNIJFGPIBM();
		}
		HDNOCBKKKCH.parent.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		NPDIIDCNIGD();
		Singleton<MessageSystemEx>.Instance.SendMessage(41315u, null, DHDKPCMOLND);
	}

	private void KCLICGIKMFJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMiniGameRewardDialog, DHDKPCMOLND);
	}
}
