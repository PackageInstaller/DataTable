using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LLLCPKEEDBP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MFMKCHEOEKH
	{
		public LLLCPKEEDBP _003C_003E4__this;

		public bool isPopTip;

		public MFMKCHEOEKH()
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

		internal void EABBPFEKNCJ(int ErrorCode)
		{
			_003C_003E4__this.OCLJENNJLKC(ErrorCode, isPopTip);
		}
	}

	[CompilerGenerated]
	private sealed class NBIKLEGPLDE
	{
		public string spinePath;

		public uint gunId;

		public LLLCPKEEDBP _003C_003E4__this;

		public NBIKLEGPLDE()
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

		internal void MCLEJDDJNDJ(string s, UnityEngine.Object o, object arg3)
		{
			if (!(o == null))
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.name = spinePath + KOMNJBFFJKB.AHNFMBKGHAD;
				Canvas canvas = component.transform.GGIKAPJFCNL<Canvas>();
				canvas.overrideSorting = true;
				component.spine.enabled = true;
				canvas.sortingOrder = KOMNJBFFJKB.NJIEDNEAEDN;
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(gunId);
				string oAJMKJOAHPO = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN).ENLMGGLOEFO;
				try
				{
					component.PBEDHJLFBHF(oAJMKJOAHPO);
				}
				catch (Exception)
				{
					component.PBEDHJLFBHF("default");
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, _003C_003E4__this.PMABDJPOHOI.gameObject);
				_003C_003E4__this.BLKEKEBECPI(component);
				_003C_003E4__this.AAIGPLAIJPB.Add(gunId, component);
				_003C_003E4__this.CFOGOKHEIIC(gunId);
				_003C_003E4__this.HCBJHGPNHAF.KJKHOEOBEPE(_003C_003E4__this.IIGMBIBKIND);
			}
		}
	}

	private readonly List<IIMCOAJPHFF> BFACPFLMFCF = new List<IIMCOAJPHFF>();

	private List<EOICOPLMKAL> GNDDBFCGKMN = new List<EOICOPLMKAL>();

	private readonly List<List<FKCIOIHBONG>> HLDBBJNAHFK = new List<List<FKCIOIHBONG>>();

	private int BGPPMDLPCBM;

	private int BEBEIHFDJII;

	private List<FKCIOIHBONG> NIGLKGGFOKK;

	private IHPHEHGDGIB IJAACEMOCDK;

	private string AGJGCDIDOIH = "AvatarList_Close";

	private bool MKEFNEKPOBF;

	private uint HGLEDFLDFOE;

	private SortedDictionary<uint, uint> DMGLKHOJBBP = new SortedDictionary<uint, uint>();

	private string PJMEHANKLIK = Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString();

	private AJKNCHEJGEA HNOMMLHJOMO;

	private IIMCOAJPHFF KHKEMCMOEAH;

	private GFSpineUI HCBJHGPNHAF;

	private Dictionary<uint, GFSpineUI> KMJPIJLKPBL = new Dictionary<uint, GFSpineUI>();

	private readonly Dictionary<uint, GFSpineUI> AAIGPLAIJPB = new Dictionary<uint, GFSpineUI>();

	private bool IIGMBIBKIND;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IJAMLCELMFL;

	private GFButton EALJANMLKCJ;

	private GFButton HHLCCPMCHCB;

	private GFButton FFMKONOGMHJ;

	private GFButton AGELHEBFLLD;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button OEEINHEOHNM;

	private Button IMPEKHFOMMD;

	private Button OEHFEGDHIBB;

	private Button GOBJDDJFKMG;

	private RectTransform MPJBMEEPGLD;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild CPCHHOMEEGO;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Animator KNLOEPNJDIK;

	private RectTransform DDKJEHBNIIB;

	private RectTransform PMABDJPOHOI;

	private RectTransform JAILEGEKDNG;

	private RectTransform CDEPHLPOLII;

	private AutoScrollFade BNIGCEODGKC;

	private IIMCOAJPHFF CLEJJGBJBOJ => JFLNOOGGLMF(HGLEDFLDFOE);

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = BELMFFBCGBO;
		MHCKECCEIAH.DCCGIKDBLPO(AGELHEBFLLD).onClick = DHKANLEIBBF;
		MHCKECCEIAH.DCCGIKDBLPO(GOBJDDJFKMG).onClick = MNHEJLIKPGH;
		MHCKECCEIAH.DCCGIKDBLPO(OEHFEGDHIBB).onClick = CINLPEGELMJ;
		MHCKECCEIAH.DCCGIKDBLPO(EALJANMLKCJ).onClick = EFLCEAPLJIE;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = OJCCDAKGFGH;
		MHCKECCEIAH.DCCGIKDBLPO(IJAMLCELMFL).onClick = KDKKOEBOMIH;
	}

	private void EFCKPJBKNHN()
	{
		DMGLKHOJBBP.Clear();
		GNDDBFCGKMN = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		foreach (KeyValuePair<uint, KFBHDPPAPPF> item2 in Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE)
		{
			DMGLKHOJBBP.Add(item2.Key, item2.Value.OMPKIALFHKL);
			for (int num = GNDDBFCGKMN.Count - 1; num >= 0; num--)
			{
				EOICOPLMKAL eOICOPLMKAL = GNDDBFCGKMN.get_Item(num);
				if (item2.Value.OMPKIALFHKL != eOICOPLMKAL.OMPKIALFHKL && item2.Value.OMPKIALFHKL != 0)
				{
					uint num2 = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(eOICOPLMKAL.OMPKIALFHKL);
					uint num3 = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(item2.Value.OMPKIALFHKL);
					if (num2 == num3)
					{
						GNDDBFCGKMN.RemoveAt(num);
						EOICOPLMKAL item = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item2.Value.OMPKIALFHKL);
						GNDDBFCGKMN.Insert(num, item);
					}
				}
			}
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (DGCHPLEJHMC())
		{
			BELMFFBCGBO(null);
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	private void OONPFEHKJFE()
	{
		CMKMNMPAKDE.NDHGHLJMJKB = GNDDBFCGKMN.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void EGCHDIJOMLP()
	{
		NIGLKGGFOKK = LKPKEOCIFAI.BHDLOBOADPJ.GetList();
		NIGLKGGFOKK.Sort(PCLEDGPKGNI);
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < NIGLKGGFOKK.Count; i++)
		{
			if (i % 4 == 0)
			{
				num++;
				HLDBBJNAHFK.Add(new List<FKCIOIHBONG>());
			}
			HLDBBJNAHFK.get_Item(num).Add(NIGLKGGFOKK.get_Item(i));
			num2++;
		}
	}

	private void BLKEKEBECPI(GFSpineUI PHBOFJBIBFG)
	{
		Vector3 vector = Singleton<GKIBAODEDHB>.Instance.DNAPMHGODMK();
		RectTransformUtility.ScreenPointToLocalPointInRectangle(PMABDJPOHOI.GetComponent<RectTransform>(), vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
		localPoint.y -= KOMNJBFFJKB.BJJPBHLIEAB;
		PHBOFJBIBFG.GetComponent<RectTransform>().anchoredPosition = localPoint;
	}

	private void PCFFGHGLOBO(List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> FNBCLOOCJCD)
	{
		if (FNBCLOOCJCD.Count != 0)
		{
			Singleton<GKIBAODEDHB>.Instance.LJDFBGGCKFN(FNBCLOOCJCD, HHMCFFDGOJG, this);
		}
	}

	private List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> GNAMGMLFDDK()
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = new List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();
		SortedDictionary<uint, KFBHDPPAPPF> sortedDictionary = Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE;
		foreach (KeyValuePair<uint, uint> item2 in DMGLKHOJBBP)
		{
			if ((!sortedDictionary.TryGetValue(item2.Key, out var value) || value.OMPKIALFHKL != item2.Value) && item2.Value != 0 && Singleton<GKIBAODEDHB>.Instance.EEPMANICDLF(item2.Key))
			{
				uint value2 = item2.Value;
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(value2);
				if (eOICOPLMKAL != null && eOICOPLMKAL.JJDBINEHHEK >= IJAACEMOCDK.DHACAOLMDJO)
				{
					HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO item = new HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO
					{
						OMPKIALFHKL = item2.Value,
						NAKPBDEJJHN = item2.Key
					};
					list.Add(item);
				}
			}
		}
		return list;
	}

	private int OHLDLAJONCJ()
	{
		for (int i = 0; i < HLDBBJNAHFK.Count; i++)
		{
			List<FKCIOIHBONG> list = HLDBBJNAHFK.get_Item(i);
			for (int j = 0; j < list.Count; j++)
			{
				if (Singleton<GKIBAODEDHB>.Instance.KKGDPAAFLLI(list.get_Item(j)) == 1)
				{
					return i;
				}
			}
		}
		for (int k = 0; k < HLDBBJNAHFK.Count; k++)
		{
			List<FKCIOIHBONG> list2 = HLDBBJNAHFK.get_Item(k);
			for (int l = 0; l < list2.Count; l++)
			{
				if (Singleton<GKIBAODEDHB>.Instance.GNAFHFGIAGH(list2.get_Item(l).BJHIGAPDGBP))
				{
					return k;
				}
			}
		}
		return 0;
	}

	private bool ODIFEHLLPLJ()
	{
		foreach (FKCIOIHBONG item in NIGLKGGFOKK)
		{
			Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE.TryGetValue(item.BJHIGAPDGBP, out var value);
			if (BEBEIHFDJII >= item.IDHNKHMOEHN && Singleton<GKIBAODEDHB>.Instance.EEPMANICDLF(item.BJHIGAPDGBP) && (value == null || value.OMPKIALFHKL == 0))
			{
				return true;
			}
		}
		return false;
	}

	private void PJOIKIGJCEE(EOICOPLMKAL BPNAMLNEDMJ, int JFDBEBMJNEE)
	{
		uint num = (uint)BPNAMLNEDMJ.BJHIGAPDGBP;
		if (!Singleton<GKIBAODEDHB>.Instance.OHPBDFKGHNG(num))
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240902), IJAACEMOCDK.DHACAOLMDJO));
			return;
		}
		uint num2 = NCLPAOGCNBC(num);
		PPFJNPJDHCC(num, (num2 == 0) ? HGLEDFLDFOE : 0u);
	}

	private List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> HBMAGFPFEGL()
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = new List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();
		foreach (KeyValuePair<uint, KFBHDPPAPPF> item in Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE)
		{
			uint iMBDBDFDNLH = item.Value.NAKPBDEJJHN;
			uint num = item.Value.OMPKIALFHKL;
			if (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num).JJDBINEHHEK < IJAACEMOCDK.DHACAOLMDJO)
			{
				HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO lAGCPINMCAO = new HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO();
				lAGCPINMCAO.OMPKIALFHKL = num;
				lAGCPINMCAO.NAKPBDEJJHN = iMBDBDFDNLH;
				list.Add(lAGCPINMCAO);
			}
		}
		return list;
	}

	private void HIMAOLFMPAE(List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> FNBCLOOCJCD, bool AABJJODAFEN = true)
	{
		MFMKCHEOEKH CS_0024_003C_003E8__locals4 = new MFMKCHEOEKH();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.isPopTip = AABJJODAFEN;
		Singleton<GKIBAODEDHB>.Instance.JCKHLCPOAKJ(FNBCLOOCJCD, (int ErrorCode) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.OCLJENNJLKC(ErrorCode, CS_0024_003C_003E8__locals4.isPopTip);
		}, this);
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
	{
		EFCKPJBKNHN();
		OPNMEDEBJLH(LNNJAJPDCIK: false);
		HGNECGDEMLA();
		CLEJJGBJBOJ?.NGDOKFHPBFI(NMBFAHLNFFF: false);
	}

	private int PCLEDGPKGNI(FKCIOIHBONG MDLJCPCEJCM, FKCIOIHBONG JNMGEKPDOCF)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCB*/;
	}

	private bool NCJGGAEGIEC(FKCIOIHBONG OHEJDMOBHPN)
	{
		return MCIJBJOKHKF(OHEJDMOBHPN.BJHIGAPDGBP);
	}

	private void AIEPPFKEFMD()
	{
		JAILEGEKDNG.KJKHOEOBEPE(DMIAIOMHOJD(BGPPMDLPCBM) > 0);
		JAILEGEKDNG.parent.KJKHOEOBEPE(DMIAIOMHOJD(BGPPMDLPCBM) > 0);
		CDEPHLPOLII.KJKHOEOBEPE(JPIANIFLAMM(BGPPMDLPCBM) > 0);
		CDEPHLPOLII.parent.KJKHOEOBEPE(JPIANIFLAMM(BGPPMDLPCBM) > 0);
		CHENPBGHNIE();
	}

	private void OCLJENNJLKC(int JENJHNLHGFO, bool AABJJODAFEN = true)
	{
		if (JENJHNLHGFO == -1000001)
		{
			if (AABJJODAFEN)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(240214));
			}
			EFCKPJBKNHN();
			CALNGAOMKEA();
		}
	}

	private void CFOGOKHEIIC(uint IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<uint, GFSpineUI> item in AAIGPLAIJPB)
		{
			item.Value.gameObject.SetActive(item.Key == IHCHOJFOAAJ);
			if (item.Key == IHCHOJFOAAJ)
			{
				HCBJHGPNHAF = item.Value;
			}
		}
		HCBJHGPNHAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (HCBJHGPNHAF != null)
		{
			HCBJHGPNHAF.PADJHECFOCO(1, OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: true);
		}
	}

	private void CHENPBGHNIE(object BPHHALPPCME = null)
	{
		bool flag = MBAFMAEIDHM().Count > 0;
		HHLCCPMCHCB.interactable = flag;
		IMPEKHFOMMD.transform.parent.KJKHOEOBEPE(flag);
	}

	private IIMCOAJPHFF JFLNOOGGLMF(uint GKNKCDJLHBA)
	{
		for (int i = 0; i < BFACPFLMFCF.Count; i++)
		{
			if (BFACPFLMFCF.get_Item(i).MDOEPDEILIN.BJHIGAPDGBP == GKNKCDJLHBA)
			{
				return BFACPFLMFCF.get_Item(i);
			}
		}
		return null;
	}

	private void EFLCEAPLJIE(GameObject PJIBLJBPEAO)
	{
		AGHBEDFMNDD();
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = OEGBEDAGLBM();
		if (list.Count > 0)
		{
			HIMAOLFMPAE(list);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(112002));
		}
	}

	private void JAOKPDIDDAL(IIMCOAJPHFF BPNAMLNEDMJ)
	{
		if (DGCHPLEJHMC())
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			KHKEMCMOEAH = BPNAMLNEDMJ;
		}
	}

	private void LAPJKEEMGFK()
	{
		OEHFEGDHIBB.KJKHOEOBEPE(BGPPMDLPCBM != 0);
		GOBJDDJFKMG.KJKHOEOBEPE(BGPPMDLPCBM != HLDBBJNAHFK.Count - 1);
		EALJANMLKCJ.KJKHOEOBEPE(AFGLJCOHKCN().Count > 0 && ODIFEHLLPLJ());
	}

	private void BABDHFLPFDL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LAPJKEEMGFK();
		AIEPPFKEFMD();
	}

	private void MNHEJLIKPGH(GameObject PJIBLJBPEAO)
	{
		BGPPMDLPCBM++;
		if (BGPPMDLPCBM >= HLDBBJNAHFK.Count)
		{
			BGPPMDLPCBM = HLDBBJNAHFK.Count - 1;
		}
		BNIGCEODGKC.JIIOAIEHLDE();
		HGNECGDEMLA();
	}

	private void BLJMDPNFACJ()
	{
		int num = Mathf.Min(KOMNJBFFJKB.MJEHOMJNJNH, HLDBBJNAHFK.get_Item(BGPPMDLPCBM).Count);
		for (int i = 0; i < KOMNJBFFJKB.MJEHOMJNJNH; i++)
		{
			if (i >= num && i < BFACPFLMFCF.Count)
			{
				BFACPFLMFCF.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			else if (i < HLDBBJNAHFK.get_Item(BGPPMDLPCBM).Count)
			{
				FKCIOIHBONG fKCIOIHBONG = HLDBBJNAHFK.get_Item(BGPPMDLPCBM).get_Item(i);
				IIMCOAJPHFF iIMCOAJPHFF = null;
				if (i >= BFACPFLMFCF.Count)
				{
					iIMCOAJPHFF = new IIMCOAJPHFF(CPCHHOMEEGO.GHHMGPGKEBD());
					BFACPFLMFCF.Add(iIMCOAJPHFF);
				}
				else
				{
					iIMCOAJPHFF = BFACPFLMFCF.get_Item(i);
				}
				iIMCOAJPHFF.IIOABMACGMK.gameObject.name = $"slot{i}";
				uint gLMHFKJLMDP = OLHMBLCJADK(fKCIOIHBONG.BJHIGAPDGBP);
				bool flag = BEBEIHFDJII >= fKCIOIHBONG.IDHNKHMOEHN;
				iIMCOAJPHFF.GNPMEPJBKBM(NGIPCNFOHEO, JAOKPDIDDAL, KKHMIFDIENN, GDBPJJBMJJB, DGCHPLEJHMC);
				iIMCOAJPHFF.HBBCAOGAIGE(fKCIOIHBONG, gLMHFKJLMDP, flag, PMABDJPOHOI, in KMJPIJLKPBL);
				if (MKEFNEKPOBF)
				{
					iIMCOAJPHFF.MPBBNLMHLLC();
				}
				iIMCOAJPHFF.AGHHMENBCAK(IDJOLHPECMD: true);
				iIMCOAJPHFF.NGDOKFHPBFI((HGLEDFLDFOE == BFACPFLMFCF.get_Item(i).MDOEPDEILIN.BJHIGAPDGBP) & flag);
			}
		}
		foreach (IIMCOAJPHFF item in BFACPFLMFCF)
		{
			uint num2 = OLHMBLCJADK(item.MDOEPDEILIN.IHCHOJFOAAJ);
			item.MKHNEMMOCOG(num2 != 0);
		}
	}

	private bool DGCHPLEJHMC()
	{
		return AGJGCDIDOIH == "AvatarList_Open";
	}

	private int DMIAIOMHOJD(int LPEDKNDEODI)
	{
		for (int num = LPEDKNDEODI - 1; num >= 0; num--)
		{
			int num2 = 0;
			for (int i = 0; i < HLDBBJNAHFK.get_Item(num).Count; i++)
			{
				num2 += Singleton<GKIBAODEDHB>.Instance.KKGDPAAFLLI(HLDBBJNAHFK.get_Item(num).get_Item(i));
				if (num2 > 0)
				{
					return num2;
				}
			}
		}
		return 0;
	}

	private void GNGJNNJPNGI()
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> fNBCLOOCJCD = HBMAGFPFEGL();
		PCFFGHGLOBO(fNBCLOOCJCD);
	}

	private void NAEFLOABDDF(ONMGMANJOKN BPNAMLNEDMJ, int JFDBEBMJNEE)
	{
		IIGMBIBKIND = false;
		DLODMMBEMDK(NGADOECMJMP: true);
		HCBJHGPNHAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		HCBJHGPNHAF = null;
		if (!Singleton<GKIBAODEDHB>.Instance.OHPBDFKGHNG(BPNAMLNEDMJ.OMPKIALFHKL))
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(240902), IJAACEMOCDK.DHACAOLMDJO));
			return;
		}
		uint lPHANENHPIH = HAJLABDBJPA();
		PPFJNPJDHCC(BPNAMLNEDMJ.OMPKIALFHKL, lPHANENHPIH);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		DDLEEGHAMJF();
		EGCHDIJOMLP();
		CIBHKKGJLFC();
		GNGJNNJPNGI();
		Singleton<MessageSystemEx>.Instance.AddListener(41318u, BABDHFLPFDL);
	}

	private void HGNECGDEMLA()
	{
		BLJMDPNFACJ();
		LAPJKEEMGFK();
		AIEPPFKEFMD();
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = MBAFMAEIDHM();
		if (list.Count == 0)
		{
			CHENPBGHNIE();
			return;
		}
		HHLCCPMCHCB.interactable = false;
		PCFFGHGLOBO(list);
	}

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		MFGDPCEMNDN obj = MHKAFCPGLBK.DMLAAAJAFLL as MFGDPCEMNDN;
		EOICOPLMKAL eOICOPLMKAL = GNDDBFCGKMN.get_Item(AJHOHMNKFJH);
		bool jJBLGHEKMCD = DMGLKHOJBBP.ContainsValue((uint)eOICOPLMKAL.BJHIGAPDGBP);
		uint num = OLHMBLCJADK(HGLEDFLDFOE);
		obj?.NHEDOCHELFC(eOICOPLMKAL, PJOIKIGJCEE, HGLEDFLDFOE, AJHOHMNKFJH, jJBLGHEKMCD, num == GNDDBFCGKMN.get_Item(AJHOHMNKFJH).IHCHOJFOAAJ, MBKLIKKBBOI, NAEFLOABDDF, MJFAMBLDDBE, KCEPGJDLDNA, IJAACEMOCDK.DHACAOLMDJO);
		uint num2 = Singleton<GKIBAODEDHB>.Instance.BOKOBBLJPIO((uint)eOICOPLMKAL.BJHIGAPDGBP);
		string lJOKKHADJFE = KOMNJBFFJKB.NACJPCADBPO;
		if (num2 == 2)
		{
			lJOKKHADJFE = KOMNJBFFJKB.APNCLNAIHNN;
		}
		obj?.POCJKAIODJA(lJOKKHADJFE, num2 != 0);
	}

	private void MJFAMBLDDBE(uint GLMHFKJLMDP, string CHLDNALBNJM)
	{
		NBIKLEGPLDE CS_0024_003C_003E8__locals17 = new NBIKLEGPLDE();
		CS_0024_003C_003E8__locals17.spinePath = CHLDNALBNJM;
		CS_0024_003C_003E8__locals17.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		if (!Singleton<GKIBAODEDHB>.Instance.OHPBDFKGHNG(CS_0024_003C_003E8__locals17.gunId))
		{
			return;
		}
		IIGMBIBKIND = true;
		if (AAIGPLAIJPB.TryGetValue(CS_0024_003C_003E8__locals17.gunId, out var value))
		{
			BLKEKEBECPI(value);
			CFOGOKHEIIC(CS_0024_003C_003E8__locals17.gunId);
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals17.spinePath, (string s, UnityEngine.Object o, object arg3) =>
		{
			if (!(o == null))
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.name = CS_0024_003C_003E8__locals17.spinePath + KOMNJBFFJKB.AHNFMBKGHAD;
				Canvas canvas = component.transform.GGIKAPJFCNL<Canvas>();
				canvas.overrideSorting = true;
				component.spine.enabled = true;
				canvas.sortingOrder = KOMNJBFFJKB.NJIEDNEAEDN;
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CS_0024_003C_003E8__locals17.gunId);
				string oAJMKJOAHPO = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN).ENLMGGLOEFO;
				try
				{
					component.PBEDHJLFBHF(oAJMKJOAHPO);
				}
				catch (Exception)
				{
					component.PBEDHJLFBHF("default");
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, CS_0024_003C_003E8__locals17._003C_003E4__this.PMABDJPOHOI.gameObject);
				CS_0024_003C_003E8__locals17._003C_003E4__this.BLKEKEBECPI(component);
				CS_0024_003C_003E8__locals17._003C_003E4__this.AAIGPLAIJPB.Add(CS_0024_003C_003E8__locals17.gunId, component);
				CS_0024_003C_003E8__locals17._003C_003E4__this.CFOGOKHEIIC(CS_0024_003C_003E8__locals17.gunId);
				CS_0024_003C_003E8__locals17._003C_003E4__this.HCBJHGPNHAF.KJKHOEOBEPE(CS_0024_003C_003E8__locals17._003C_003E4__this.IIGMBIBKIND);
			}
		});
	}

	private void GDBPJJBMJJB(FKCIOIHBONG DMLAAAJAFLL)
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = new List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();
		uint num = DMLAAAJAFLL.BJHIGAPDGBP;
		if (Singleton<GKIBAODEDHB>.Instance.GNAFHFGIAGH(num))
		{
			HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO lAGCPINMCAO = new HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO();
			uint iMBDBDFDNLH = Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE.get_Item(num).OMPKIALFHKL;
			lAGCPINMCAO.OMPKIALFHKL = iMBDBDFDNLH;
			lAGCPINMCAO.NAKPBDEJJHN = num;
			list.Add(lAGCPINMCAO);
		}
		if (list.Count != 0)
		{
			PCFFGHGLOBO(list);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		for (int i = 0; i < BFACPFLMFCF.Count; i++)
		{
			BFACPFLMFCF.get_Item(i).CFHCDPHLFGL();
		}
		if (MKEFNEKPOBF)
		{
			BNIGCEODGKC.JIIOAIEHLDE();
			MKEFNEKPOBF = false;
		}
	}

	private List<uint> AFGLJCOHKCN()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < GNDDBFCGKMN.Count; i++)
		{
			uint num = (uint)GNDDBFCGKMN.get_Item(i).BJHIGAPDGBP;
			bool flag = Singleton<GKIBAODEDHB>.Instance.ODJDMGEJNIG(num);
			bool flag2 = Singleton<GKIBAODEDHB>.Instance.OHPBDFKGHNG(num);
			if (!flag & flag2)
			{
				list.Add(num);
			}
		}
		return list;
	}

	private void OPNMEDEBJLH(bool LNNJAJPDCIK)
	{
		string text = (LNNJAJPDCIK ? "AvatarList_Open" : "AvatarList_Close");
		string name = (LNNJAJPDCIK ? "AvatarList_Close" : "AvatarList_Open");
		KNLOEPNJDIK.ResetTrigger(name);
		KNLOEPNJDIK.ResetTrigger(text);
		KNLOEPNJDIK.SetTrigger(text);
		AGJGCDIDOIH = text;
		MKFMPMFFOLA.KJKHOEOBEPE(!DGCHPLEJHMC());
		MKFMPMFFOLA.transform.parent.KJKHOEOBEPE(!DGCHPLEJHMC());
	}

	private List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> MBAFMAEIDHM()
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = new List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();
		foreach (FKCIOIHBONG item in NIGLKGGFOKK)
		{
			uint num = item.BJHIGAPDGBP;
			if (Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE.TryGetValue(num, out var value) && MCIJBJOKHKF(num))
			{
				HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO lAGCPINMCAO = new HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO();
				lAGCPINMCAO.OMPKIALFHKL = value.OMPKIALFHKL;
				lAGCPINMCAO.NAKPBDEJJHN = num;
				list.Add(lAGCPINMCAO);
			}
		}
		return list;
	}

	private void CIBHKKGJLFC()
	{
		MKEFNEKPOBF = true;
		GNDDBFCGKMN = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		GNDDBFCGKMN.Sort(DPHHOAJIGJL);
		BGPPMDLPCBM = OHLDLAJONCJ();
		EFCKPJBKNHN();
		HGNECGDEMLA();
		NGIGHLIDBLC();
		CHENPBGHNIE();
	}

	private void KCEPGJDLDNA()
	{
		HCBJHGPNHAF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CINLPEGELMJ(GameObject PJIBLJBPEAO)
	{
		BGPPMDLPCBM--;
		if (BGPPMDLPCBM < 0)
		{
			BGPPMDLPCBM = 0;
		}
		BNIGCEODGKC.JIIOAIEHLDE();
		HGNECGDEMLA();
	}

	private void CALNGAOMKEA()
	{
		OPNMEDEBJLH(LNNJAJPDCIK: false);
		HGNECGDEMLA();
		if (CLEJJGBJBOJ != null)
		{
			CLEJJGBJBOJ.NGDOKFHPBFI(NMBFAHLNFFF: false);
		}
	}

	public LLLCPKEEDBP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		MFGDPCEMNDN iMBDBDFDNLH = new MFGDPCEMNDN(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void FICICAGLHCM(uint GKNKCDJLHBA, uint GLMHFKJLMDP)
	{
		DMGLKHOJBBP.set_Item(GKNKCDJLHBA, GLMHFKJLMDP);
	}

	private void NGIPCNFOHEO(FKCIOIHBONG DMLAAAJAFLL, IIMCOAJPHFF OIAPNLFMIFI)
	{
		if (!OIAPNLFMIFI.IDHNKHMOEHN)
		{
			PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(DMLAAAJAFLL.LFGKLDPELDJ));
			return;
		}
		CLEJJGBJBOJ?.NGDOKFHPBFI(NMBFAHLNFFF: false);
		HGLEDFLDFOE = OIAPNLFMIFI.MDOEPDEILIN.IHCHOJFOAAJ;
		OIAPNLFMIFI.NGDOKFHPBFI(NMBFAHLNFFF: true);
		if (DGCHPLEJHMC())
		{
			if (OLHMBLCJADK(DMLAAAJAFLL.BJHIGAPDGBP) != 0 && HGLEDFLDFOE == DMLAAAJAFLL.BJHIGAPDGBP)
			{
				FICICAGLHCM(DMLAAAJAFLL.BJHIGAPDGBP, 0u);
				OIAPNLFMIFI.EMNCNMIGLFD(0u);
			}
			OONPFEHKJFE();
		}
		else if (NCJGGAEGIEC(DMLAAAJAFLL))
		{
			GDBPJJBMJJB(DMLAAAJAFLL);
		}
		else
		{
			OPNMEDEBJLH(LNNJAJPDCIK: true);
			OONPFEHKJFE();
			BLJMDPNFACJ();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IJAMLCELMFL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RewardView");
		EALJANMLKCJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dispatch");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AGELHEBFLLD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root_1");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		OEHFEGDHIBB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PreGun");
		GOBJDDJFKMG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_NextGun");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		OEEINHEOHNM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPoint");
		IMPEKHFOMMD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPoint_1");
		MPJBMEEPGLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpViewSwitch");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		CPCHHOMEEGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPutList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		PMABDJPOHOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineRoot");
		CDEPHLPOLII = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointRight").GetComponent<RectTransform>();
		JAILEGEKDNG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointLeft").GetComponent<RectTransform>();
		BNIGCEODGKC = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mScrollFade_GrpPut");
	}

	private void KKHMIFDIENN()
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		if (KHKEMCMOEAH != null && KHKEMCMOEAH.OMPKIALFHKL != 0 && DGCHPLEJHMC())
		{
			uint lPHANENHPIH = HAJLABDBJPA();
			PPFJNPJDHCC(KHKEMCMOEAH.OMPKIALFHKL, lPHANENHPIH);
		}
	}

	private uint OLHMBLCJADK(uint GKNKCDJLHBA)
	{
		DMGLKHOJBBP.TryGetValue(GKNKCDJLHBA, out var value);
		return value;
	}

	private uint NCLPAOGCNBC(uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GLMHFKJLMDP);
		foreach (KeyValuePair<uint, uint> item in DMGLKHOJBBP)
		{
			if (Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(item.Value) == GLMHFKJLMDP)
			{
				return item.Key;
			}
		}
		return 0u;
	}

	private void PPFJNPJDHCC(uint KPNGBKEALDJ, uint LPHANENHPIH)
	{
		IIMCOAJPHFF iIMCOAJPHFF = JFLNOOGGLMF(LPHANENHPIH);
		if (iIMCOAJPHFF != null)
		{
			FKCIOIHBONG fKCIOIHBONG = iIMCOAJPHFF.MDOEPDEILIN;
			if (BEBEIHFDJII < fKCIOIHBONG.IDHNKHMOEHN)
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(fKCIOIHBONG.LFGKLDPELDJ));
				return;
			}
		}
		uint num = NCLPAOGCNBC(KPNGBKEALDJ);
		IIMCOAJPHFF iIMCOAJPHFF2 = JFLNOOGGLMF(num);
		DMGLKHOJBBP.TryGetValue(LPHANENHPIH, out var value);
		if (num != 0)
		{
			FICICAGLHCM(num, value);
		}
		if (LPHANENHPIH != 0)
		{
			FICICAGLHCM(LPHANENHPIH, KPNGBKEALDJ);
		}
		if (iIMCOAJPHFF2 != null && iIMCOAJPHFF != null)
		{
			iIMCOAJPHFF2.PIBBHIBHOGI(iIMCOAJPHFF);
		}
		else
		{
			iIMCOAJPHFF?.EMNCNMIGLFD(KPNGBKEALDJ);
			iIMCOAJPHFF2?.EMNCNMIGLFD(value);
		}
		for (int i = 0; i < GNDDBFCGKMN.Count; i++)
		{
			if (KPNGBKEALDJ == GNDDBFCGKMN.get_Item(i).IHCHOJFOAAJ || value == GNDDBFCGKMN.get_Item(i).IHCHOJFOAAJ)
			{
				CMKMNMPAKDE.GDHKJHHKLAN(i);
			}
		}
	}

	private void AGHBEDFMNDD()
	{
		foreach (FKCIOIHBONG item in NIGLKGGFOKK)
		{
			Singleton<GKIBAODEDHB>.Instance.GIMCAIKCAAC(item.IHCHOJFOAAJ);
		}
	}

	private int DPHHOAJIGJL(EOICOPLMKAL MDLJCPCEJCM, EOICOPLMKAL JNMGEKPDOCF)
	{
		bool flag = Singleton<GKIBAODEDHB>.Instance.OHPBDFKGHNG((uint)MDLJCPCEJCM.BJHIGAPDGBP);
		bool flag2 = Singleton<GKIBAODEDHB>.Instance.OHPBDFKGHNG((uint)JNMGEKPDOCF.BJHIGAPDGBP);
		if (flag != flag2)
		{
			return flag2.CompareTo(flag);
		}
		bool flag3 = Singleton<GKIBAODEDHB>.Instance.ODJDMGEJNIG((uint)MDLJCPCEJCM.BJHIGAPDGBP);
		bool flag4 = Singleton<GKIBAODEDHB>.Instance.ODJDMGEJNIG((uint)JNMGEKPDOCF.BJHIGAPDGBP);
		if (flag3 != flag4)
		{
			return flag4.CompareTo(flag3);
		}
		return JNMGEKPDOCF.EIBILALLMAF.CompareTo(MDLJCPCEJCM.EIBILALLMAF);
	}

	private List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> OEGBEDAGLBM()
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = new List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();
		List<uint> list2 = AFGLJCOHKCN();
		foreach (FKCIOIHBONG item in NIGLKGGFOKK)
		{
			if (list2.Count <= 0)
			{
				break;
			}
			bool flag = Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE.ContainsKey(item.BJHIGAPDGBP);
			bool flag2 = BEBEIHFDJII < item.IDHNKHMOEHN;
			bool flag3 = !Singleton<GKIBAODEDHB>.Instance.EEPMANICDLF(item.BJHIGAPDGBP);
			if (!(flag | flag2 | flag3))
			{
				HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO lAGCPINMCAO = new HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO();
				lAGCPINMCAO.OMPKIALFHKL = list2.get_Item(0);
				list2.RemoveAt(0);
				lAGCPINMCAO.NAKPBDEJJHN = item.BJHIGAPDGBP;
				list.Add(lAGCPINMCAO);
			}
		}
		return list;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		bool flag = true;
		for (int i = 0; i < NIGLKGGFOKK.Count; i++)
		{
			if (Singleton<GKIBAODEDHB>.Instance.EEPMANICDLF(NIGLKGGFOKK.get_Item(i).BJHIGAPDGBP))
			{
				flag = false;
			}
		}
		if (flag)
		{
			OBBAHOMKLNP();
		}
	}

	private void DDLEEGHAMJF()
	{
		BEBEIHFDJII = (int)MMCIMBBDCPD.CEGOMBCLFEM;
		IJAACEMOCDK = LKPKEOCIFAI.NOMDPEKBLPH.GetDataById((long)Singleton<GKIBAODEDHB>.Instance.MMDABBJGEAC);
	}

	private int JPIANIFLAMM(int LPEDKNDEODI)
	{
		for (int i = LPEDKNDEODI + 1; i < HLDBBJNAHFK.Count; i++)
		{
			int num = 0;
			for (int j = 0; j < HLDBBJNAHFK.get_Item(i).Count; j++)
			{
				num += Singleton<GKIBAODEDHB>.Instance.KKGDPAAFLLI(HLDBBJNAHFK.get_Item(i).get_Item(j));
				if (num > 0)
				{
					return num;
				}
			}
		}
		return 0;
	}

	private bool MCIJBJOKHKF(uint GKNKCDJLHBA)
	{
		if (Singleton<GKIBAODEDHB>.Instance.GNAFHFGIAGH(GKNKCDJLHBA))
		{
			return Singleton<GKIBAODEDHB>.Instance.EEPMANICDLF(GKNKCDJLHBA);
		}
		return false;
	}

	private void MBKLIKKBBOI(ONMGMANJOKN BPNAMLNEDMJ)
	{
		if (!(HCBJHGPNHAF == null))
		{
			Vector3 vector = Singleton<GKIBAODEDHB>.Instance.DNAPMHGODMK();
			RectTransformUtility.ScreenPointToLocalPointInRectangle(PMABDJPOHOI.GetComponent<RectTransform>(), vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			localPoint.y -= KOMNJBFFJKB.BJJPBHLIEAB;
			HCBJHGPNHAF.GetComponent<RectTransform>().anchoredPosition = localPoint;
			DLODMMBEMDK(NGADOECMJMP: false);
		}
	}

	private void FKBGKFPBKPK(List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> FNBCLOOCJCD)
	{
		for (int num = FNBCLOOCJCD.Count - 1; num >= 0; num--)
		{
			if (!Singleton<GKIBAODEDHB>.Instance.EEPMANICDLF(FNBCLOOCJCD.get_Item(num).NAKPBDEJJHN))
			{
				FNBCLOOCJCD.RemoveAt(num);
			}
		}
		if (FNBCLOOCJCD.Count > 0)
		{
			HIMAOLFMPAE(FNBCLOOCJCD, AABJJODAFEN: false);
			return;
		}
		EFCKPJBKNHN();
		CALNGAOMKEA();
	}

	private uint HAJLABDBJPA()
	{
		Vector3 vector = Singleton<GKIBAODEDHB>.Instance.DNAPMHGODMK();
		for (int i = 0; i < BFACPFLMFCF.Count; i++)
		{
			RectTransform component = BFACPFLMFCF.get_Item(i).IIOABMACGMK.GetComponent<RectTransform>();
			RectTransformUtility.ScreenPointToLocalPointInRectangle(component, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			if (component.rect.Contains(localPoint) && BFACPFLMFCF.get_Item(i).IIOABMACGMK.gameObject.activeSelf)
			{
				return BFACPFLMFCF.get_Item(i).MDOEPDEILIN.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	private List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> EPJHFKLGJOK()
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = new List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO>();
		foreach (FKCIOIHBONG item in NIGLKGGFOKK)
		{
			uint num = item.BJHIGAPDGBP;
			if (Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE.TryGetValue(num, out var value))
			{
				uint num2 = OLHMBLCJADK(num);
				if (MCIJBJOKHKF(num) || value.OMPKIALFHKL != num2)
				{
					HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO lAGCPINMCAO = new HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO();
					uint iMBDBDFDNLH = Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE.get_Item(num).OMPKIALFHKL;
					lAGCPINMCAO.OMPKIALFHKL = iMBDBDFDNLH;
					lAGCPINMCAO.NAKPBDEJJHN = num;
					list.Add(lAGCPINMCAO);
				}
			}
		}
		return list;
	}

	private void KDKKOEBOMIH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreQuestRewardDialog, DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>().MMDABBJGEAC);
	}

	protected override void FGIGFEIJEMG()
	{
		BNIGCEODGKC.JIIOAIEHLDE();
		EFCKPJBKNHN();
		HGNECGDEMLA();
		CHENPBGHNIE();
	}

	private void HHMCFFDGOJG(int FKIIPJDABHC)
	{
		if (FKIIPJDABHC == -1000001)
		{
			List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = GNAMGMLFDDK();
			if (Singleton<GKIBAODEDHB>.Instance.CDLGLPAMBLK.Count > 0)
			{
				BFOHGCILEOI.OILIKFBHKPD lCHDHKPOFMB = new BFOHGCILEOI.OILIKFBHKPD
				{
					PEIEIOMAKFM = list,
					MJGBAMNKGOK = FKBGKFPBKPK
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExplorePutRewardPanel, lCHDHKPOFMB);
			}
			else if (list.Count > 0)
			{
				HIMAOLFMPAE(list, AABJJODAFEN: false);
			}
			else
			{
				EFCKPJBKNHN();
				CALNGAOMKEA();
			}
		}
		else
		{
			CALNGAOMKEA();
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list = EPJHFKLGJOK();
		if (!PDOHBMDKNGL)
		{
			return;
		}
		if (list.Count > 0)
		{
			PCFFGHGLOBO(list);
			return;
		}
		List<HGMNOFCHBOL.GIAAMAJHBPL.LAGCPINMCAO> list2 = GNAMGMLFDDK();
		if (list2.Count > 0)
		{
			HIMAOLFMPAE(list2);
		}
		else
		{
			CALNGAOMKEA();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DLODMMBEMDK(NGADOECMJMP: true);
		HNOMMLHJOMO?.OFCHJEBIIKP();
		for (int i = 0; i < BFACPFLMFCF.Count; i++)
		{
			BFACPFLMFCF.get_Item(i).MHEEICBDOEE();
		}
		foreach (KeyValuePair<uint, GFSpineUI> item in KMJPIJLKPBL)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
			}
		}
		foreach (KeyValuePair<uint, GFSpineUI> item2 in AAIGPLAIJPB)
		{
			if (item2.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.Value.gameObject);
			}
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(41318u, BABDHFLPFDL);
	}

	private void NGIGHLIDBLC()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		OONPFEHKJFE();
	}
}
