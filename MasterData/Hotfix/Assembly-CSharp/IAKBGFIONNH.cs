using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IAKBGFIONNH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text BKIILIBOOFE;

	private Text NDLCMFPAEJK;

	private Text NJIJNHMACJJ;

	private Text AGJPLNGDACD;

	private Text AOKPOIPIECP;

	private Button LNBCPIMEHFM;

	private Transform KPPPHEIFOFH;

	private Transform MANBCLAJEPJ;

	private ScrollListChild LNCGECFOJDD;

	private AutoScrollFade NOCEPGPDJKI;

	private Transform FHCBECPDMLN;

	private Image MFGAMHIFGNP;

	private Animator LFPFLPLHOIG;

	private Transform DBJKNEKGCJP;

	private Transform OLOGEPBAGOD;

	private Button FHIHAPFOIDE;

	private JDENBPILABA BAPDFOEIGBL;

	private RepeatedField<uint> FCMDMHLJJAP;

	private int CIHMJFPLGGF;

	private int MHGDJIMDONI;

	private int NBACKHKAGPL;

	private List<KLJJAMDFOGG> ANAJBHBDCCK = new List<KLJJAMDFOGG>();

	private EOODKKILEIK ONJDHHJFOHA;

	private Color IBOIACJAHHA = new Color32(87, 119, 132, byte.MaxValue);

	private Color GKIPMPCLNFO = new Color32(242, 108, 28, byte.MaxValue);

	private Vector3 JAGLDCMFIFB = new Vector3(105.5f, -41f, 0f);

	private Vector3 JKJJOGBNCPI = new Vector3(0f, -41f, 0f);

	[CompilerGenerated]
	private void CEAEAMJJGKG(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO.PDGJBGCPCDD())
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, KKNJLMGPEDA);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void AHBFDFNEPFG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FCMDMHLJJAP = null;
		for (int i = 0; i < ANAJBHBDCCK.Count; i++)
		{
			ANAJBHBDCCK.get_Item(i).MHEEICBDOEE();
		}
		ANAJBHBDCCK = null;
		ONJDHHJFOHA = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1801u, OKCFENAJICA);
	}

	private void IAGDDHMMIKN()
	{
		if (CIHMJFPLGGF < FCMDMHLJJAP.Count - 1)
		{
			CIHMJFPLGGF++;
			LOMLPPMLFJB dataById = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(FCMDMHLJJAP[CIHMJFPLGGF]);
			BJNMDBJIDGJ(dataById);
		}
	}

	private void HAAGEDCLABE()
	{
		OLOGEPBAGOD.parent.EJIOKCJNFOL(JMIBAFKJDJF: false);
		for (int i = 0; i < ANAJBHBDCCK.Count; i++)
		{
			if (ANAJBHBDCCK.get_Item(i).OMFPOKKFHHO().DBLDNHLFAPJ == EFJILGDHKJF.CanGet)
			{
				OLOGEPBAGOD.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
				break;
			}
		}
	}

	private void AJKMMEKKFND()
	{
		if (CIHMJFPLGGF > 0)
		{
			CIHMJFPLGGF--;
			LOMLPPMLFJB dataById = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(FCMDMHLJJAP[CIHMJFPLGGF]);
			BJNMDBJIDGJ(dataById);
		}
	}

	private void HIEMDABPFOM(GameObject BPHHALPPCME)
	{
		Singleton<KILGDGPEMBF>.Instance.FAHOLNGGCCN(BAPDFOEIGBL.PHFCPKNENHD, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO.PDGJBGCPCDD())
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, KKNJLMGPEDA);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private LOMLPPMLFJB DEOOFLOCODE()
	{
		LOMLPPMLFJB result = null;
		uint num = BAPDFOEIGBL.EGMICGKCMMH;
		FCMDMHLJJAP = LKPKEOCIFAI.OLOCHPFLEGH.GetDataById(num)?.BJHIGAPDGBP;
		if (FCMDMHLJJAP != null)
		{
			result = LKPKEOCIFAI.FBLJGIGHLOF.GetDataById(FCMDMHLJJAP[0]);
			CIHMJFPLGGF = 0;
			MHGDJIMDONI = 0;
		}
		NBACKHKAGPL = Singleton<KILGDGPEMBF>.Instance.GMNKIEGONGM(BAPDFOEIGBL.PHFCPKNENHD);
		return result;
	}

	private void KKNJLMGPEDA()
	{
		Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG((int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO.PDGJBGCPCDD())
			{
				JDENBPILABA value = null;
				Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(BAPDFOEIGBL.PHFCPKNENHD, out value);
				BAPDFOEIGBL = value;
				LAOPFPOCGPL(DEOOFLOCODE());
			}
		});
	}

	public IAKBGFIONNH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = true;
		NGHOELNANMG = false;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		BAPDFOEIGBL = BLBAOLKJKLI.CEGOMBCLFEM as JDENBPILABA;
	}

	[CompilerGenerated]
	private void BKNGEGJHMHK(GameObject PJIBLJBPEAO)
	{
		HIEMDABPFOM(PJIBLJBPEAO);
	}

	private void MPALHBJAGOM(int CJMOHNKPPKA, string GPGOMKHAMLK)
	{
		KLJJAMDFOGG kLJJAMDFOGG = new KLJJAMDFOGG(LNCGECFOJDD.GHHMGPGKEBD());
		MHBNKNGCEKE dMLAAAJAFLL = new MHBNKNGCEKE
		{
			HOMMEDIGBKJ = NBACKHKAGPL,
			BMEIDPOBFAE = CJMOHNKPPKA,
			JABHDJIOGKD = GPGOMKHAMLK,
			FMOGPEGGEMF = (MHGDJIMDONI == CIHMJFPLGGF),
			DBLDNHLFAPJ = DBLDNHLFAPJ(CJMOHNKPPKA),
			PHFCPKNENHD = BAPDFOEIGBL.PHFCPKNENHD,
			CMHJOIDCDIC = HAAGEDCLABE
		};
		kLJJAMDFOGG.NDKIIECELIC(dMLAAAJAFLL);
		ANAJBHBDCCK.Add(kLJJAMDFOGG);
	}

	private void LAOPFPOCGPL(LOMLPPMLFJB ILIEJECHCID)
	{
		if (CIHMJFPLGGF == MHGDJIMDONI)
		{
			FHCBECPDMLN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			MFGAMHIFGNP.color = GKIPMPCLNFO;
			DBJKNEKGCJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			AOKPOIPIECP.text = HOMJKCMHFCE.OEFJKLGKDEC(310024);
			AOKPOIPIECP.transform.localPosition = JAGLDCMFIFB;
		}
		else
		{
			FHCBECPDMLN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			MFGAMHIFGNP.color = IBOIACJAHHA;
			DBJKNEKGCJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			AOKPOIPIECP.text = HOMJKCMHFCE.OEFJKLGKDEC(310093);
			AOKPOIPIECP.transform.localPosition = JKJJOGBNCPI;
		}
		if (ILIEJECHCID == null)
		{
			return;
		}
		if (ILIEJECHCID.JJDBINEHHEK[0] == ILIEJECHCID.JJDBINEHHEK[1])
		{
			NDLCMFPAEJK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310098), ILIEJECHCID.JJDBINEHHEK[0]);
		}
		else
		{
			NDLCMFPAEJK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310026), ILIEJECHCID.JJDBINEHHEK[0], ILIEJECHCID.JJDBINEHHEK[1]);
		}
		int count = ILIEJECHCID.CJMOHNKPPKA.Count;
		int count2 = ANAJBHBDCCK.Count;
		string[] array = ILIEJECHCID.FEJHPDMBNJH.Split(';');
		if (count >= count2)
		{
			for (int i = 0; i < count; i++)
			{
				if (i >= count2)
				{
					MPALHBJAGOM((int)ILIEJECHCID.CJMOHNKPPKA[i], array[i]);
				}
				else
				{
					KHJNDPLFLLP(ANAJBHBDCCK.get_Item(i), (int)ILIEJECHCID.CJMOHNKPPKA[i], array[i]);
				}
			}
		}
		else
		{
			for (int j = 0; j < count2; j++)
			{
				if (j < count)
				{
					KHJNDPLFLLP(ANAJBHBDCCK.get_Item(j), (int)ILIEJECHCID.CJMOHNKPPKA[j], array[j]);
				}
				else
				{
					ANAJBHBDCCK.get_Item(j).KKOIANBFKKA();
				}
			}
		}
		EEKGFPMCLEP();
		HAAGEDCLABE();
	}

	private EFJILGDHKJF DBLDNHLFAPJ(int CCFFEFJLDPB)
	{
		if (MHGDJIMDONI != CIHMJFPLGGF)
		{
			return EFJILGDHKJF.None;
		}
		if (NBACKHKAGPL >= CCFFEFJLDPB)
		{
			for (int i = 0; i < BAPDFOEIGBL.PLDIIMJJKNK.Count; i++)
			{
				if (CCFFEFJLDPB == BAPDFOEIGBL.PLDIIMJJKNK[i])
				{
					return EFJILGDHKJF.Getted;
				}
			}
			return EFJILGDHKJF.CanGet;
		}
		return EFJILGDHKJF.DnotGet;
	}

	private void MPCNKJNKGOL()
	{
		BJNMDBJIDGJ(DEOOFLOCODE());
		Singleton<MessageSystemEx>.Instance.AddListener(1801u, OKCFENAJICA);
	}

	private void KHJNDPLFLLP(KLJJAMDFOGG GLDNHPMNLLD, int CJMOHNKPPKA, string GPGOMKHAMLK)
	{
		MHBNKNGCEKE mHBNKNGCEKE = GLDNHPMNLLD.OMFPOKKFHHO();
		mHBNKNGCEKE.BMEIDPOBFAE = CJMOHNKPPKA;
		mHBNKNGCEKE.JABHDJIOGKD = GPGOMKHAMLK;
		mHBNKNGCEKE.HOMMEDIGBKJ = NBACKHKAGPL;
		mHBNKNGCEKE.FMOGPEGGEMF = MHGDJIMDONI == CIHMJFPLGGF;
		mHBNKNGCEKE.DBLDNHLFAPJ = DBLDNHLFAPJ(CJMOHNKPPKA);
		mHBNKNGCEKE.PHFCPKNENHD = BAPDFOEIGBL.PHFCPKNENHD;
		GLDNHPMNLLD.NDKIIECELIC(mHBNKNGCEKE);
	}

	private async Task BJNMDBJIDGJ(LOMLPPMLFJB ILIEJECHCID)
	{
		NOCEPGPDJKI.EMIDGKKCKEG();
		LFPFLPLHOIG.SetTrigger("Switch");
		await UniTask.DelayFrame(2);
		LAOPFPOCGPL(ILIEJECHCID);
	}

	[CompilerGenerated]
	private void PKEOEILCKBM(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO.PDGJBGCPCDD())
		{
			JDENBPILABA value = null;
			Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(BAPDFOEIGBL.PHFCPKNENHD, out value);
			BAPDFOEIGBL = value;
			LAOPFPOCGPL(DEOOFLOCODE());
		}
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
	}

	private void EEKGFPMCLEP()
	{
		if (CIHMJFPLGGF <= 0)
		{
			ONJDHHJFOHA.KMBLDIGLCBL(0, KGLHBNLBMMA: false);
			if (CIHMJFPLGGF >= FCMDMHLJJAP.Count - 1)
			{
				ONJDHHJFOHA.KMBLDIGLCBL(1, KGLHBNLBMMA: false);
			}
		}
		else if (CIHMJFPLGGF >= FCMDMHLJJAP.Count - 1)
		{
			ONJDHHJFOHA.KMBLDIGLCBL(1, KGLHBNLBMMA: false);
		}
		else
		{
			ONJDHHJFOHA.KMBLDIGLCBL(0, KGLHBNLBMMA: true);
			ONJDHHJFOHA.KMBLDIGLCBL(1, KGLHBNLBMMA: true);
		}
	}

	private void CABFAEFNFJI()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BKIILIBOOFE = componentInChildren.GMBACJEEACH<Text>("mText_Text");
		NDLCMFPAEJK = componentInChildren.GMBACJEEACH<Text>("mText_Text1");
		NJIJNHMACJJ = componentInChildren.GMBACJEEACH<Text>("mText_Text2");
		AGJPLNGDACD = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		AOKPOIPIECP = componentInChildren.GMBACJEEACH<Text>("mText_Info");
		LNBCPIMEHFM = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		KPPPHEIFOFH = componentInChildren.GMBACJEEACH<Transform>("mBtn_GrpClose");
		MANBCLAJEPJ = componentInChildren.GMBACJEEACH<Transform>("mObj_GrpViewSwitch");
		LNCGECFOJDD = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NOCEPGPDJKI = LNCGECFOJDD.GetComponent<AutoScrollFade>();
		FHCBECPDMLN = componentInChildren.GMBACJEEACH<Transform>("mGrpNow");
		MFGAMHIFGNP = componentInChildren.GMBACJEEACH<Image>("mImgTopLine");
		LFPFLPLHOIG = componentInChildren.GMBACJEEACH<Animator>("mRoot_anima");
		DBJKNEKGCJP = componentInChildren.GMBACJEEACH<Transform>("mGrp_Lv");
		OLOGEPBAGOD = componentInChildren.GMBACJEEACH<Transform>("mTrans_BtnReceive");
		FHIHAPFOIDE = OLOGEPBAGOD.GetComponent<UIContainer>().BAELAHFIHKD();
		FHIHAPFOIDE.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			HIEMDABPFOM(PJIBLJBPEAO);
		});
		FHIHAPFOIDE.forbidRedundantClick = true;
		KPPPHEIFOFH.GetComponent<UIContainer>().BAELAHFIHKD().onClick.AddListener(AHBFDFNEPFG);
		MHCKECCEIAH.DCCGIKDBLPO(LNBCPIMEHFM).onClick = NODMPBIEKNK;
		GameObject gameObject = MANBCLAJEPJ.GetComponent<UICommonContainer>().HFMJBAMEBMN();
		ONJDHHJFOHA = new EOODKKILEIK(gameObject.transform, AJKMMEKKFND, IAGDDHMMIKN);
	}

	private void OKCFENAJICA(object BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
