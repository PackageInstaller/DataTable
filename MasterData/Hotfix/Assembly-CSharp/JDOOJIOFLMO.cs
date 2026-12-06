using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class JDOOJIOFLMO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class EKPKHJDOGBC
	{
		public FMAJOMGLFGL skill;

		public JDOOJIOFLMO _003C_003E4__this;

		internal void CMELNMLBHAH(GameObject go)
		{
			_003C_003E4__this.CBIFMLKFELD(go, skill);
		}

		public EKPKHJDOGBC()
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

	public Dictionary<NKONCBCFKGA, List<int>> KEKEAMCDLGK = new Dictionary<NKONCBCFKGA, List<int>>();

	private List<int> DEEMLNLEKGN = new List<int>();

	private List<int> IEEHJHFAEJJ = new List<int>();

	private FMAJOMGLFGL OIALOJKHIAP;

	private List<List<int>> HIHEBIDDNAP;

	private List<Image> OELHMDJDMAM;

	private List<Transform> HJMJAFJKLDO;

	private List<List<Image>> PKMMFGFIDJC;

	private List<JELENDCGHKO> EMFGKDDKKAA;

	private JELENDCGHKO OPDNMIEGHNP;

	private JELENDCGHKO AJAOFHJKKHL;

	private List<uint> NMENGEMAOGO = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text HEKKHOILICA;

	private Text FLJIMDLIJEN;

	private GFButton LNBCPIMEHFM;

	private GFButton KPPPHEIFOFH;

	private GFButton AFAIJIMOKJK;

	private Transform EPBDIDEAHAO;

	private ScrollListChild LNBCJKEIFPK;

	private Transform EHKDOEEHDAP;

	private Transform IAJNKFMIKND;

	private Transform IHIDGIAKIMM;

	private Image EKCOENKKJKK;

	private Image ANJALPFGMPN;

	private Image HNNPFLLIGCK;

	private Transform ENDIHNCJJGP;

	private Text PCFFNMHABPM;

	private Text AOGCDJHAHFI;

	private void LADKHKGGOPN()
	{
		int num = Mathf.Min(DEEMLNLEKGN.Count, 5);
		for (int i = 0; i < num; i++)
		{
			IEEHJHFAEJJ.Add(OMMJIBKJKGE.IDCFILBFBKG(NMENGEMAOGO));
		}
	}

	public static bool NIJLGGLAHCI(int CMIJCFHPPEM)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0004: Stack underflow*/ < (int)((short[])/*Error near IL_0002: Stack underflow*/)[4])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		throw /*Error near IL_000c: Stack underflow*/- /*Error near IL_000c: Stack underflow*/;
	}

	public JDOOJIOFLMO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
	}

	protected override void FAGHHFMMNLH()
	{
		HIHEBIDDNAP = new List<List<int>>();
		HJMJAFJKLDO = new List<Transform>();
		OELHMDJDMAM = new List<Image>();
		PKMMFGFIDJC = new List<List<Image>>();
		EMFGKDDKKAA = new List<JELENDCGHKO>();
		for (int i = OMMJIBKJKGE.NJABNCGAMEC; i < OMMJIBKJKGE.BHHGCKKFGGB; i++)
		{
			HIHEBIDDNAP.Add(new List<int>());
			PKMMFGFIDJC.Add(new List<Image>());
		}
		KJFGJDCLECJ();
		PDLONJBLECA(DEEMLNLEKGN, KEKEAMCDLGK, NMENGEMAOGO);
		CIBHKKGJLFC();
		EAIELJDFLDI();
		Singleton<LLDABKLNGOM>.Instance.MKPNBMJNFIL--;
		Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(AFAIJIMOKJK).onClick = KLGLDCMIGNL;
	}

	private void FHGELJJFDBJ()
	{
		ENDIHNCJJGP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ENDIHNCJJGP.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<LLDABKLNGOM>.Instance.OELEHFLJJDP();
		if (OPDNMIEGHNP != null)
		{
			OPDNMIEGHNP.NIALENCKBPJ.interactable = true;
		}
		if (AJAOFHJKKHL != null)
		{
			AJAOFHJKKHL.NIALENCKBPJ.interactable = true;
		}
		for (int i = 0; i < PKMMFGFIDJC.Count; i++)
		{
			for (int j = 0; j < PKMMFGFIDJC.get_Item(i).Count; j++)
			{
				Object.Destroy(PKMMFGFIDJC.get_Item(i).get_Item(j).gameObject);
			}
		}
		for (int k = 0; k < EMFGKDDKKAA.Count; k++)
		{
			EMFGKDDKKAA.get_Item(k).MHEEICBDOEE();
		}
		EMFGKDDKKAA.Clear();
		PKMMFGFIDJC.Clear();
		if (Singleton<LLDABKLNGOM>.Instance.MKPNBMJNFIL > 0)
		{
			Singleton<LLDABKLNGOM>.Instance.ABHPKLOCFDF++;
			DEEMLNLEKGN.Clear();
			PDLONJBLECA(DEEMLNLEKGN, KEKEAMCDLGK, NMENGEMAOGO);
			if (DEEMLNLEKGN.Count > 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStspShootBuffSelDialog);
			}
		}
		else if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIStspShootPauseDialog))
		{
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: false);
		}
	}

	public void JMPBLLDDPIK(int CMIJCFHPPEM)
	{
		FMAJOMGLFGL dataById = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(CMIJCFHPPEM);
		for (int i = OMMJIBKJKGE.NJABNCGAMEC; i < OMMJIBKJKGE.BHHGCKKFGGB; i++)
		{
			NKONCBCFKGA nKONCBCFKGA = new NKONCBCFKGA();
			nKONCBCFKGA.NLNIODAMACF = dataById.NLNIODAMACF;
			nKONCBCFKGA.JJDBINEHHEK = (uint)i;
			KEKEAMCDLGK.TryGetValue(nKONCBCFKGA, out var value);
			if (value != null)
			{
				HIHEBIDDNAP.get_Item(i - 1).AddRange(value);
			}
		}
	}

	public static int IGIFFFCLGGO()
	{
		_ = ((ushort[])/*Error near IL_0002: Stack underflow*/)[3];
		/*Error near IL_0002: Invalid branch target*/;
	}

	private void FJIBCINGEMN(FMAJOMGLFGL OIALOJKHIAP, JELENDCGHKO LCBIKJLIHFI, int JFDBEBMJNEE)
	{
		this.OIALOJKHIAP = OIALOJKHIAP;
		for (int i = 0; i < 3; i++)
		{
			HIHEBIDDNAP.get_Item(i).Clear();
		}
		JMPBLLDDPIK(OIALOJKHIAP.BJHIGAPDGBP);
		for (int j = 0; j < HJMJAFJKLDO.Count; j++)
		{
			List<int> list = HIHEBIDDNAP.get_Item(j);
			HJMJAFJKLDO.get_Item(j).KJKHOEOBEPE(list.Count > 0);
			for (int k = 0; k < list.Count; k++)
			{
				EKPKHJDOGBC CS_0024_003C_003E8__locals9 = new EKPKHJDOGBC();
				CS_0024_003C_003E8__locals9._003C_003E4__this = this;
				Image image = null;
				if (k >= PKMMFGFIDJC.get_Item(j).Count)
				{
					image = Object.Instantiate(OELHMDJDMAM.get_Item(j), HJMJAFJKLDO.get_Item(j));
					PKMMFGFIDJC.get_Item(j).Add(image);
				}
				else
				{
					image = PKMMFGFIDJC.get_Item(j).get_Item(k);
				}
				CS_0024_003C_003E8__locals9.skill = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(list.get_Item(k));
				image.gameObject.SetActive(value: true);
				image.sprite = APCFNMEIDEM.EGIALEOFLPD(CS_0024_003C_003E8__locals9.skill.AJCPDFKMMIH);
				image.transform.Find("Trans_ImgSel").KJKHOEOBEPE(OIALOJKHIAP.IHCHOJFOAAJ == CS_0024_003C_003E8__locals9.skill.IHCHOJFOAAJ);
				GFButton component = image.GetComponent<GFButton>();
				component.interactable = OIALOJKHIAP.IHCHOJFOAAJ != CS_0024_003C_003E8__locals9.skill.IHCHOJFOAAJ;
				MHCKECCEIAH.DCCGIKDBLPO(component).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals9._003C_003E4__this.CBIFMLKFELD(go, CS_0024_003C_003E8__locals9.skill);
				};
				image.transform.Find("Trans_GrpAvatar").gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals9.skill.EBDAIPJIGCC);
				if (CS_0024_003C_003E8__locals9.skill.EBDAIPJIGCC)
				{
					int num = Singleton<BDFHNBHCONP>.Instance.DFDPHAEAPJB.PEPIMFCFBBO;
					MAILIGGMICF dataById = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(num);
					if (dataById == null)
					{
						return;
					}
					image.transform.Find("Trans_GrpAvatar/ImgAvaatar/Img_Avatar").GetComponent<Image>().sprite = APCFNMEIDEM.ICELCMNAENC(dataById.BBMNEBPFMPL);
				}
			}
			if (list.Count < PKMMFGFIDJC.get_Item(j).Count)
			{
				for (int num2 = list.Count; num2 < PKMMFGFIDJC.get_Item(j).Count; num2++)
				{
					PKMMFGFIDJC.get_Item(j).get_Item(num2).gameObject.SetActive(value: false);
				}
			}
		}
		HEKKHOILICA.text = OIALOJKHIAP.EDNDKJEHOFC.EFBNCCHMFCE;
		FLJIMDLIJEN.text = OIALOJKHIAP.BFMLOLHOLPC.EFBNCCHMFCE;
		if (AJAOFHJKKHL != null)
		{
			OPDNMIEGHNP = AJAOFHJKKHL;
			OPDNMIEGHNP.NIALENCKBPJ.interactable = true;
		}
		AJAOFHJKKHL = LCBIKJLIHFI;
		AJAOFHJKKHL.NIALENCKBPJ.interactable = false;
	}

	public void CIBHKKGJLFC()
	{
		ENDIHNCJJGP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ENDIHNCJJGP.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ENDIHNCJJGP.parent.GetComponent<UIBlockHepler>().MGPCJJANMAI(ENDIHNCJJGP.GetComponent<RectTransform>(), EBPOFLJGDIC.GetComponent<RectTransform>(), FHGELJJFDBJ);
		KPPPHEIFOFH.gameObject.SetActive(value: false);
		LADKHKGGOPN();
		IABFCGFMNAE();
	}

	protected void KJFGJDCLECJ()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HEKKHOILICA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FLJIMDLIJEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		LNBCPIMEHFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		KPPPHEIFOFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpClose");
		AFAIJIMOKJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnConfirm");
		EPBDIDEAHAO = EBPOFLJGDIC.GMBACJEEACH<Transform>("mObj_GrpBg");
		LNBCJKEIFPK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBuffList");
		EHKDOEEHDAP = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_Buff1");
		IAJNKFMIKND = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_Buff2");
		IHIDGIAKIMM = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_Buff3");
		EKCOENKKJKK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Buff1");
		ANJALPFGMPN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Buff2");
		HNNPFLLIGCK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Buff3");
		ENDIHNCJJGP = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTrans_DesTip");
		PCFFNMHABPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mDesTip_Name");
		AOGCDJHAHFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mDesTip_Desc");
		HJMJAFJKLDO.Add(EHKDOEEHDAP);
		HJMJAFJKLDO.Add(IAJNKFMIKND);
		HJMJAFJKLDO.Add(IHIDGIAKIMM);
		OELHMDJDMAM.Add(EKCOENKKJKK);
		OELHMDJDMAM.Add(ANJALPFGMPN);
		OELHMDJDMAM.Add(HNNPFLLIGCK);
		EKCOENKKJKK.gameObject.SetActive(value: false);
		ANJALPFGMPN.gameObject.SetActive(value: false);
		HNNPFLLIGCK.gameObject.SetActive(value: false);
	}

	private void CBIFMLKFELD(GameObject PJIBLJBPEAO, FMAJOMGLFGL PAICNDDONKG)
	{
		ENDIHNCJJGP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ENDIHNCJJGP.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		Vector3 vector = Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA.WorldToScreenPoint(PJIBLJBPEAO.transform.position);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ENDIHNCJJGP.parent.GetComponent<RectTransform>(), vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint))
		{
			ENDIHNCJJGP.localPosition = new Vector3(localPoint.x, 8f, 0f);
		}
		PCFFNMHABPM.text = JPKBLHJDOAI.MEKONCAOKFG(PAICNDDONKG.NAMLFGPIBPA);
		AOGCDJHAHFI.text = JPKBLHJDOAI.MEKONCAOKFG(PAICNDDONKG.LFGKLDPELDJ);
	}

	public static void PDLONJBLECA(List<int> DMGCHCEAPGG, Dictionary<NKONCBCFKGA, List<int>> DLLEBNEJIMN, List<uint> JFLFFFDNPMI)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		List<uint> list = Singleton<LLDABKLNGOM>.Instance.JALIJKLJJOA();
		for (int i = OMMJIBKJKGE.NJABNCGAMEC; i < OMMJIBKJKGE.BHHGCKKFGGB; i++)
		{
			DBEMBEJCKII dataById = LKPKEOCIFAI.EGCDHEHPKFK.GetDataById(i);
			for (int j = 0; j < dataById.BJHIGAPDGBP.Count; j++)
			{
				FMAJOMGLFGL dataById2 = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(dataById.BJHIGAPDGBP[j]);
				if ((dataById2.PAPJDGEPNMB == 0 || dataById2.PAPJDGEPNMB == Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO) && !dataById2.EBDAIPJIGCC)
				{
					hashSet.Add(dataById2.BJHCINKIEBB);
				}
				else if (list.IndexOf(dataById2.BJHCINKIEBB) > -1)
				{
					hashSet.Add(dataById2.BJHCINKIEBB);
				}
			}
		}
		DLLEBNEJIMN.Clear();
		foreach (uint item in hashSet)
		{
			GAKNIEKAEPJ dataById3 = LKPKEOCIFAI.FFMICMKOFEI.GetDataById(item);
			for (int k = 0; k < dataById3.BJHIGAPDGBP.Count; k++)
			{
				FMAJOMGLFGL dataById4 = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(dataById3.BJHIGAPDGBP[k]);
				NKONCBCFKGA nKONCBCFKGA = new NKONCBCFKGA();
				nKONCBCFKGA.NLNIODAMACF = item;
				nKONCBCFKGA.JJDBINEHHEK = dataById4.JJDBINEHHEK;
				if (DLLEBNEJIMN.TryGetValue(nKONCBCFKGA, out var value))
				{
					value.Add(dataById4.BJHIGAPDGBP);
					continue;
				}
				value = new List<int>();
				value.Add(dataById4.BJHIGAPDGBP);
				DLLEBNEJIMN.Add(nKONCBCFKGA, value);
			}
		}
		int num = 0;
		int num2 = IGIFFFCLGGO();
		foreach (uint item2 in hashSet)
		{
			LKPKEOCIFAI.FFMICMKOFEI.GetDataById(item2);
			for (int l = OMMJIBKJKGE.NJABNCGAMEC; l < OMMJIBKJKGE.BHHGCKKFGGB; l++)
			{
				NKONCBCFKGA nKONCBCFKGA2 = new NKONCBCFKGA();
				nKONCBCFKGA2.NLNIODAMACF = item2;
				nKONCBCFKGA2.JJDBINEHHEK = (uint)l;
				bool flag = true;
				if (!DLLEBNEJIMN.TryGetValue(nKONCBCFKGA2, out var value2))
				{
					break;
				}
				for (int m = 0; m < value2.Count; m++)
				{
					FMAJOMGLFGL dataById5 = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(value2.get_Item(m));
					if (!NIJLGGLAHCI(value2.get_Item(m)) && num2 >= dataById5.JKFLKCJPHNA && num2 <= dataById5.MDECIIJKBMJ)
					{
						flag = false;
						num += (int)dataById5.CHDBDNOHNOD;
						DMGCHCEAPGG.Add(value2.get_Item(m));
						JFLFFFDNPMI.Add(dataById5.CHDBDNOHNOD);
					}
				}
				if (!flag)
				{
					break;
				}
			}
		}
	}

	private void IABFCGFMNAE()
	{
		FMAJOMGLFGL fMAJOMGLFGL = null;
		int num = Mathf.Min(IEEHJHFAEJJ.Count, 5);
		for (int i = 0; i < num; i++)
		{
			int num2 = 0;
			num2 = DEEMLNLEKGN.get_Item(IEEHJHFAEJJ.get_Item(i));
			FMAJOMGLFGL dataById = LKPKEOCIFAI.HNNIHDEPNOJ.GetDataById(num2);
			if (fMAJOMGLFGL == null)
			{
				fMAJOMGLFGL = dataById;
			}
			JELENDCGHKO jELENDCGHKO = new JELENDCGHKO(LNBCJKEIFPK.childItem, LNBCJKEIFPK.transform);
			jELENDCGHKO.FFAFHIPONJA(dataById, FJIBCINGEMN, i);
			EMFGKDDKKAA.Add(jELENDCGHKO);
		}
		if (fMAJOMGLFGL != null)
		{
			FJIBCINGEMN(fMAJOMGLFGL, EMFGKDDKKAA.get_Item(0), 0);
		}
	}

	private void KLGLDCMIGNL(GameObject BPNAMLNEDMJ)
	{
		Singleton<LLDABKLNGOM>.Instance.JAAOFNCOEEA((uint)OIALOJKHIAP.BJHIGAPDGBP);
		OBBAHOMKLNP();
	}
}
