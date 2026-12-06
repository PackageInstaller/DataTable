using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

public class COGGGBLEAJK : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	public enum FNPAFPMOOOP
	{
		Auto,
		Manual,
		Default
	}

	[GFFHCFGPBIM]
	public delegate bool LNJMPJHLACL(Dictionary<uint, uint> ACCGGGPIHAM);

	[CompilerGenerated]
	private sealed class LMFEPHICPPI
	{
		public int index;

		public GameObject chrEquipSuitDropdownItem;

		public COGGGBLEAJK _003C_003E4__this;

		internal void CNOECGKFCMH()
		{
			_003C_003E4__this.BBEGHJDADEJ(index, chrEquipSuitDropdownItem.transform);
		}

		public LMFEPHICPPI()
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

	private CEBLKBOHEJN AJFFIPEEMKH;

	private uint JBDLLNCHEOF;

	private uint KCPFHOJPKMK;

	private uint GOMCBCPLBKF;

	private RepeatedField<uint> NLMFJJDEAON;

	private uint NCICHDBEMPG;

	private uint LLOOEFEBHCH;

	private List<uint> AIIOHPILOOI;

	private const int KIELCCJHJFO = 1;

	private const int KFLMCMLIDJK = 99;

	private List<ECNNCBEJBOJ> GBALEDADJAF;

	private UIBlockHepler FCFMIALNAJC;

	public Text BDINMGKOCFC;

	private FEJPFCACMMI GHLKOBEFPLK;

	private int MOJBCNGLHNJ;

	private List<GameObject> LMIEHIJAOEM = new List<GameObject>();

	private RectTransform HPOIIFJAJJO;

	private GameObject DNEFMNPHGJM;

	public COGGGBLEAJK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void EBHEPAKNHOD(float IMBDBDFDNLH)
	{
		LLOOEFEBHCH = (uint)Math.Ceiling(IMBDBDFDNLH);
		JMOOGGLCNAN();
	}

	private string ALGMJBGGHAP(uint KOKKEMABOMA, bool JLKKIELGBJL)
	{
		if (JLKKIELGBJL)
		{
			return "∞";
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(KOKKEMABOMA, MDNIILLFDAD: false, 0L);
		if (num == 0)
		{
			return "<color=#FF5E41>0</color>";
		}
		if (num > 999)
		{
			return "999+";
		}
		return num.ToString();
	}

	private void MPCNKJNKGOL()
	{
		LFIPAPHDPCE();
		IOAHPGBIFOF();
	}

	private void ECLBCMNKPOH()
	{
		AJFFIPEEMKH.ANNFFKPFFMJ.gameObject.SetActive(value: true);
	}

	private void IOAHPGBIFOF()
	{
		AIIOHPILOOI.Clear();
		GBALEDADJAF.Clear();
		List<FEJPFCACMMI> list = LKPKEOCIFAI.BGHJFEJJFNB.GetList();
		list.Sort((FEJPFCACMMI x, FEJPFCACMMI y) => x.BJHIGAPDGBP.CompareTo(y.BJHIGAPDGBP));
		foreach (FEJPFCACMMI item in list)
		{
			if (!NLMFJJDEAON.Contains(item.NLCEOGLCJCH))
			{
				AIIOHPILOOI.Add(item.IHCHOJFOAAJ);
			}
		}
		MMJCJHGDHGJ.CFNPGNKOOJG(AJFFIPEEMKH.HKPHMECOHBG);
		int num = 0;
		foreach (uint item2 in AIIOHPILOOI)
		{
			FEJPFCACMMI dataById = LKPKEOCIFAI.BGHJFEJJFNB.GetDataById(item2);
			if (dataById != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Supply/SupplyBoxItem.prefab", MOAEJIFDJCF: false));
				gameObject.transform.SetParent(AJFFIPEEMKH.HKPHMECOHBG, worldPositionStays: false);
				ECNNCBEJBOJ eCNNCBEJBOJ = new ECNNCBEJBOJ(gameObject.transform);
				eCNNCBEJBOJ.PKBKGFGNFBL(dataById, KCPFHOJPKMK);
				GBALEDADJAF.Add(eCNNCBEJBOJ);
				num++;
			}
		}
		MLOMIKPBAIC(KCPFHOJPKMK);
	}

	private void LBAPPJGECKH(bool JMIBAFKJDJF)
	{
		foreach (GameObject item in LMIEHIJAOEM)
		{
			item.transform.Find("GrpSel").gameObject.SetActive(value: false);
			BJELBPNBMGF.HFDJAMHIMAA<Text>(item.transform, "GrpText/Text_SuitName").color = item.GetComponent<TextImgColor>().BeforeSelected;
		}
		GameObject gameObject = LMIEHIJAOEM.get_Item((int)Singleton<AccountNetCmdHandler>.Instance.LDNANNBGLLI());
		gameObject.transform.Find("GrpSel").gameObject.SetActive(value: true);
		AJFFIPEEMKH.MMECMFEGJCL.gameObject.SetActive(JMIBAFKJDJF);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "GrpText/Text_SuitName").color = gameObject.GetComponent<TextImgColor>().AfterSelected;
	}

	private void FEDEEEMEKGJ()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void JIFIFOFEFND()
	{
		if (LLOOEFEBHCH < MOJBCNGLHNJ && MOJBCNGLHNJ > 1)
		{
			LLOOEFEBHCH++;
			AJFFIPEEMKH.CBIIIPEBECF.value = LLOOEFEBHCH;
			JMOOGGLCNAN();
		}
	}

	private void LFIPAPHDPCE()
	{
		DNEFMNPHGJM = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComScreenItemV2.prefab", MOAEJIFDJCF: false));
		Button button = BJELBPNBMGF.HFDJAMHIMAA<Button>(DNEFMNPHGJM.transform, "Btn_Dropdown");
		BDINMGKOCFC = BJELBPNBMGF.HFDJAMHIMAA<Text>(DNEFMNPHGJM.transform, "Btn_Dropdown/Text_SuitName");
		uint iPHIGCPAMGO = 80310 + Singleton<AccountNetCmdHandler>.Instance.LDNANNBGLLI();
		BDINMGKOCFC.text = HOMJKCMHFCE.OEFJKLGKDEC((int)iPHIGCPAMGO);
		button.onClick.AddListener(() =>
		{
			LBAPPJGECKH(JMIBAFKJDJF: true);
		});
		DNEFMNPHGJM.transform.Find("Btn_Screen").gameObject.SetActive(value: false);
		new ComScreenItem(DNEFMNPHGJM.transform, AJFFIPEEMKH.MOPJIGGHDDM);
		HPOIIFJAJJO = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComScreenDropdownListItemV2.prefab", MOAEJIFDJCF: false)).GetComponent<RectTransform>();
		HPOIIFJAJJO.SetParent(AJFFIPEEMKH.MMECMFEGJCL, worldPositionStays: false);
		FCFMIALNAJC = MHCKECCEIAH.KHEEFADOJEE(AJFFIPEEMKH.DGNGLABNLHI.GetComponent<RectTransform>(), HPOIIFJAJJO, () =>
		{
			LBAPPJGECKH(JMIBAFKJDJF: false);
		});
		Transform parent = HPOIIFJAJJO.Find("Content");
		LMIEHIJAOEM.Clear();
		for (int num = 0; num < 3; num++)
		{
			LMFEPHICPPI CS_0024_003C_003E8__locals9 = new LMFEPHICPPI();
			CS_0024_003C_003E8__locals9._003C_003E4__this = this;
			CS_0024_003C_003E8__locals9.chrEquipSuitDropdownItem = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ChrEquipSuitDropdownItemV2.prefab", MOAEJIFDJCF: false), parent, worldPositionStays: false);
			int iPHIGCPAMGO2 = 80310 + num;
			BJELBPNBMGF.HFDJAMHIMAA<Text>(CS_0024_003C_003E8__locals9.chrEquipSuitDropdownItem.transform, "GrpText/Text_SuitName").text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO2);
			CS_0024_003C_003E8__locals9.index = num;
			BJELBPNBMGF.HFDJAMHIMAA<Button>(CS_0024_003C_003E8__locals9.chrEquipSuitDropdownItem.transform).onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.BBEGHJDADEJ(CS_0024_003C_003E8__locals9.index, CS_0024_003C_003E8__locals9.chrEquipSuitDropdownItem.transform);
			});
			LMIEHIJAOEM.Add(CS_0024_003C_003E8__locals9.chrEquipSuitDropdownItem);
		}
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101129u, EDENMMAHAEC);
		AJFFIPEEMKH.PJMPPHACKOG.onClick.AddListener(FEDEEEMEKGJ);
		AJFFIPEEMKH.CBFKLNKKAKD.onClick.AddListener(FEDEEEMEKGJ);
		AJFFIPEEMKH.CIFDFKPAFCM.onClick.AddListener(ECLBCMNKPOH);
		AJFFIPEEMKH.OKEJJGOBLIK.onClick.AddListener(BAKJLBOOAIM);
		AJFFIPEEMKH.JOHHEJONBLL.onClick.AddListener(JIFIFOFEFND);
		AJFFIPEEMKH.MCOIMBBGKMO.onClick.AddListener(JOHOGGDPEEA);
		AJFFIPEEMKH.JLHEIBPELFI.onClick.AddListener(BBJPIKKPKDI);
		AJFFIPEEMKH.CBIIIPEBECF.onValueChanged.AddListener(EBHEPAKNHOD);
		MHCKECCEIAH.KHEEFADOJEE(AJFFIPEEMKH.DGNGLABNLHI.GetComponent<RectTransform>(), AJFFIPEEMKH.ANNFFKPFFMJ.GetComponent<RectTransform>(), () =>
		{
			AJFFIPEEMKH.ANNFFKPFFMJ.gameObject.SetActive(value: false);
		});
	}

	private void ABOHFCGKDEA()
	{
		int mOJBCNGLHNJ = 0;
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(2u, MDNIILLFDAD: false, 0L);
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(NCICHDBEMPG);
		MOJBCNGLHNJ = mOJBCNGLHNJ;
		if (oIJFLKHENML != null)
		{
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(oIJFLKHENML.CGAJBPEBJML, ignoreEmpty: true);
			if (dataById != null)
			{
				MOJBCNGLHNJ = (int)(num / dataById.IAFBGHFNOMM);
				MOJBCNGLHNJ = ((MOJBCNGLHNJ > 99) ? 99 : MOJBCNGLHNJ);
				AJFFIPEEMKH.CBIIIPEBECF.maxValue = MOJBCNGLHNJ;
				AJFFIPEEMKH.NFFAKKOHOIG.text = MOJBCNGLHNJ.ToString();
			}
		}
		AJFFIPEEMKH.CBIIIPEBECF.minValue = 1f;
		AJFFIPEEMKH.NPIHAAEBPJI.text = 1.ToString();
		AJFFIPEEMKH.CBIIIPEBECF.value = 1f;
		if (MOJBCNGLHNJ < 1)
		{
			AJFFIPEEMKH.CBIIIPEBECF.maxValue = 0f;
			AJFFIPEEMKH.CBIIIPEBECF.minValue = 0f;
			AJFFIPEEMKH.NPIHAAEBPJI.text = "0";
			AJFFIPEEMKH.CBIIIPEBECF.value = 0f;
			AJFFIPEEMKH.MCOIMBBGKMO.interactable = false;
			AJFFIPEEMKH.JOHHEJONBLL.interactable = false;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LBCCEJJHPBL();
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101129u, EDENMMAHAEC);
		AJFFIPEEMKH.PJMPPHACKOG.onClick.RemoveListener(FEDEEEMEKGJ);
		AJFFIPEEMKH.CBFKLNKKAKD.onClick.RemoveListener(FEDEEEMEKGJ);
		AJFFIPEEMKH.CIFDFKPAFCM.onClick.RemoveListener(ECLBCMNKPOH);
		AJFFIPEEMKH.OKEJJGOBLIK.onClick.RemoveListener(BAKJLBOOAIM);
		AJFFIPEEMKH.JOHHEJONBLL.onClick.RemoveListener(JIFIFOFEFND);
		AJFFIPEEMKH.MCOIMBBGKMO.onClick.RemoveListener(JOHOGGDPEEA);
		AJFFIPEEMKH.JLHEIBPELFI.onClick.RemoveListener(BBJPIKKPKDI);
		AJFFIPEEMKH.CBIIIPEBECF.onValueChanged.RemoveListener(EBHEPAKNHOD);
	}

	private void JOHOGGDPEEA()
	{
		if (LLOOEFEBHCH > 1 && MOJBCNGLHNJ > 1)
		{
			LLOOEFEBHCH--;
			AJFFIPEEMKH.CBIIIPEBECF.value = LLOOEFEBHCH;
			JMOOGGLCNAN();
		}
	}

	protected override void MHEEICBDOEE()
	{
		AJFFIPEEMKH = null;
		Singleton<KOOODOBOGBA>.Instance.EHFNLIDPIFM(ToString(), null);
	}

	private void MLOMIKPBAIC(uint EKDCLHOIBIJ)
	{
		NCICHDBEMPG = EKDCLHOIBIJ;
		GHLKOBEFPLK = LKPKEOCIFAI.BGHJFEJJFNB.GetDataById(NCICHDBEMPG);
		if (GHLKOBEFPLK != null)
		{
			AJFFIPEEMKH.FPLOPAFPHBB.text = JPKBLHJDOAI.MEKONCAOKFG(GHLKOBEFPLK.MOLMKCBPIAH);
			AJFFIPEEMKH.GDHAIEDCLNK.sprite = APCFNMEIDEM.JDOODAFMHIC((int)EKDCLHOIBIJ);
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(GHLKOBEFPLK.IHCHOJFOAAJ);
			if (oIJFLKHENML != null)
			{
				AJFFIPEEMKH.EBMOAEHCPGO.sprite = APCFNMEIDEM.BJDNIBENKLM(oIJFLKHENML.LLHOLOLDGHL);
			}
			NHGFFOCIDGF dataById = LKPKEOCIFAI.NCBADNCKGNG.GetDataById(GHLKOBEFPLK.NLCEOGLCJCH);
			AJFFIPEEMKH.DBJBADLEJAH.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
			MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(GHLKOBEFPLK.NLCEOGLCJCH);
			AJFFIPEEMKH.NCPKHOPLFNB.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN);
			AJFFIPEEMKH.GHCJIMJFFMH.text = JPKBLHJDOAI.MEKONCAOKFG(GHLKOBEFPLK.EDGEAJMFEFM);
			AJFFIPEEMKH.FLDLFMDGGPP.text = ALGMJBGGHAP(EKDCLHOIBIJ, GHLKOBEFPLK.MMLHNPDFMOJ);
			AJFFIPEEMKH.NNNPGINJGOG.gameObject.SetActive(GHLKOBEFPLK.MMLHNPDFMOJ);
			AJFFIPEEMKH.AMIMPDEGOND.gameObject.SetActive(KCPFHOJPKMK == EKDCLHOIBIJ);
			AJFFIPEEMKH.JLHEIBPELFI.transform.parent.gameObject.SetActive(KCPFHOJPKMK != EKDCLHOIBIJ);
			AJFFIPEEMKH.ANNFFKPFFMJ.gameObject.SetActive(value: false);
			LLOOEFEBHCH = 1u;
			AJFFIPEEMKH.CIFDFKPAFCM.transform.parent.gameObject.SetActive(!GHLKOBEFPLK.MMLHNPDFMOJ);
			AJFFIPEEMKH.HIDOOAPCHKC.text = "1";
			ABOHFCGKDEA();
			JMOOGGLCNAN();
			AJFFIPEEMKH.ANNFFKPFFMJ.gameObject.SetActive(value: false);
		}
	}

	private void BBEGHJDADEJ(int JFDBEBMJNEE, Transform DDOPNAPOLMD)
	{
		int iPHIGCPAMGO = 80310 + JFDBEBMJNEE;
		BDINMGKOCFC.text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
		LBAPPJGECKH(JMIBAFKJDJF: false);
		Singleton<AccountNetCmdHandler>.Instance.PNHGHLHGKFJ((uint)JFDBEBMJNEE);
	}

	private void PNMFHFJOIEK(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			KCPFHOJPKMK = NCICHDBEMPG;
			PDOCNHDPILG.DBMKKEFBMDF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80314L).EIMFKKINHMG));
			Singleton<MessageSystemEx>.Instance.SendMessage(101132u, NCICHDBEMPG);
			LBCCEJJHPBL();
		}
	}

	private void LBCCEJJHPBL()
	{
		foreach (ECNNCBEJBOJ item in GBALEDADJAF)
		{
			item.PIFEODEPDGD(KCPFHOJPKMK);
		}
		MLOMIKPBAIC(NCICHDBEMPG);
	}

	private void JMOOGGLCNAN()
	{
		AJFFIPEEMKH.HIDOOAPCHKC.text = ((LLOOEFEBHCH == 0) ? "<color=#FF5E41>0</color>" : LLOOEFEBHCH.ToString());
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(NCICHDBEMPG);
		if (oIJFLKHENML != null)
		{
			KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(oIJFLKHENML.CGAJBPEBJML, ignoreEmpty: true);
			if (dataById != null)
			{
				uint num = LLOOEFEBHCH * dataById.IAFBGHFNOMM;
				AJFFIPEEMKH.LBFIFONDBJF.text = ((num == 0) ? "<color=#FF5E41>0</color>" : num.ToString());
				AJFFIPEEMKH.MCOIMBBGKMO.interactable = LLOOEFEBHCH > 1;
				AJFFIPEEMKH.JOHHEJONBLL.interactable = LLOOEFEBHCH < MOJBCNGLHNJ;
			}
		}
	}

	[CompilerGenerated]
	private void HCHLMAFLNEN()
	{
		LBAPPJGECKH(JMIBAFKJDJF: false);
	}

	private void OBJDJIMFGIO(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80313L).EIMFKKINHMG));
			LBCCEJJHPBL();
		}
	}

	private void EDENMMAHAEC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint num = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		foreach (ECNNCBEJBOJ item in GBALEDADJAF)
		{
			item.NKKEJDKGIKJ(num != item.FBEKKMDJBPE.IHCHOJFOAAJ);
		}
		MLOMIKPBAIC(num);
	}

	private void BAKJLBOOAIM()
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(NCICHDBEMPG);
		if (oIJFLKHENML == null)
		{
			return;
		}
		if (LLOOEFEBHCH == 0)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80315L).EIMFKKINHMG));
			return;
		}
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(2u, MDNIILLFDAD: false, 0L);
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(oIJFLKHENML.CGAJBPEBJML);
		if (dataById != null && dataById.IAFBGHFNOMM * LLOOEFEBHCH > num)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80315L).EIMFKKINHMG));
		}
		else
		{
			new Dictionary<uint, uint>().set_Item(oIJFLKHENML.IHCHOJFOAAJ, LLOOEFEBHCH);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		AJFFIPEEMKH = new CEBLKBOHEJN(KMJIHGABOMM);
		GBALEDADJAF = new List<ECNNCBEJBOJ>();
		AIIOHPILOOI = new List<uint>();
		object[] array = (object[])MDOEPDEILIN;
		if (array[0].GetType() == typeof(long))
		{
			GOMCBCPLBKF = (uint)(long)array[0];
		}
		else
		{
			GOMCBCPLBKF = (uint)array[0];
		}
		if (array[1].GetType() == typeof(long))
		{
			KCPFHOJPKMK = (uint)(long)array[1];
		}
		else
		{
			KCPFHOJPKMK = (uint)array[1];
		}
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GOMCBCPLBKF);
		NLMFJJDEAON = pCODPEIDJAH.NIENKBDPLJL;
		FEJPFCACMMI dataById = LKPKEOCIFAI.BGHJFEJJFNB.GetDataById(KCPFHOJPKMK);
		if (dataById != null)
		{
			JBDLLNCHEOF = dataById.NLCEOGLCJCH;
		}
		MPCNKJNKGOL();
		BKLNOBHICGJ();
	}

	[CompilerGenerated]
	private void BFOPPODPFJD()
	{
		LBAPPJGECKH(JMIBAFKJDJF: true);
	}

	protected override void INBCAKGPCNG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BBJPIKKPKDI()
	{
		Singleton<DPOMKBCAHFP>.Instance.OJEFNGMKHEJ(GOMCBCPLBKF, NCICHDBEMPG, PNMFHFJOIEK);
	}

	[CompilerGenerated]
	private void KPGHBGCIHLI()
	{
		AJFFIPEEMKH.ANNFFKPFFMJ.gameObject.SetActive(value: false);
	}

	protected override void FALCDMCOLAO()
	{
		UnityEngine.Object.Destroy(HPOIIFJAJJO.gameObject);
		UnityEngine.Object.Destroy(DNEFMNPHGJM.gameObject);
		base.FALCDMCOLAO();
		MODICEEOPPK();
		AIIOHPILOOI = null;
		GBALEDADJAF = null;
	}
}
