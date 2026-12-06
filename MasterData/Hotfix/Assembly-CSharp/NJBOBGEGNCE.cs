using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NJBOBGEGNCE : NFPDBIOEFJF
{
	[CompilerGenerated]
	private sealed class DBNLIANMDBE
	{
		public NJBOBGEGNCE _003C_003E4__this;

		public uint costId;

		public uint costCount;

		internal void GPAPBOJHBBJ(object o)
		{
			if (_003C_003E4__this.ABKBDELOKMK())
			{
				MessageBox.ENGADFKMDHK();
				_003C_003E4__this.IDEJKPLIKFL();
			}
			else if (costId == 1)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog);
			}
			else if (costId == 11)
			{
				IJEJOMCEIAJ.OALOAIOFAPG(costCount - BNGMAKOMKFF.DLLEKFKKMOH);
			}
		}

		public DBNLIANMDBE()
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

	private uint HHIGMHJBDFC;

	private List<AJKNCHEJGEA> AIMJCDBEFOD = new List<AJKNCHEJGEA>();

	private List<uint> LCJAIDKJINL = new List<uint>();

	private List<KEDGMAMHLDG> PBNPHDDDOHB = new List<KEDGMAMHLDG>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button HHLCCPMCHCB;

	private GFButton HODGBGKGAPM;

	private SuperGridScrollerController NBICILNDJNH;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HFGHFMJGDEH;

	private AutoScrollFade JEIKEMHJMAN;

	private Image GCLAMIDCKEG;

	private Text GMDNGJAEOBJ;

	private Animation GGJHJIEAEDP;

	private CanvasGroup ABDMLPHPMIP;

	private RectTransform MDJMMBLOMJP;

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		uint iHCHOJFOAAJ = LCJAIDKJINL.get_Item(AJHOHMNKFJH);
		((KEDGMAMHLDG)MHKAFCPGLBK.DMLAAAJAFLL).PKBKGFGNFBL(HHIGMHJBDFC, iHCHOJFOAAJ);
	}

	private void IDEJKPLIKFL()
	{
		AJKNCHEJGEA item = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			Singleton<DKLFMKBIOFE>.Instance.BGEOGPMEDBK((int CLPIBAHMDDP) =>
			{
				if (CLPIBAHMDDP == -1000001)
				{
					Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
					AKLIJKLIEHG();
				}
			});
		});
		AIMJCDBEFOD.Add(item);
	}

	private void DMMIBEJELFK(GameObject PJIBLJBPEAO)
	{
		DBNLIANMDBE CS_0024_003C_003E8__locals10 = new DBNLIANMDBE();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(HHIGMHJBDFC).FKIOEOAJBEB;
		CS_0024_003C_003E8__locals10.costId = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).CICBJAGANKJ;
		CS_0024_003C_003E8__locals10.costCount = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).LJIKGLFJAPD;
		string arg = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals10.costId).MOLMKCBPIAH.EFBNCCHMFCE;
		string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260125), CS_0024_003C_003E8__locals10.costCount, arg);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(260126), fCMKJABEDAA, null, (object o) =>
		{
			if (CS_0024_003C_003E8__locals10._003C_003E4__this.ABKBDELOKMK())
			{
				MessageBox.ENGADFKMDHK();
				CS_0024_003C_003E8__locals10._003C_003E4__this.IDEJKPLIKFL();
			}
			else if (CS_0024_003C_003E8__locals10.costId == 1)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDiamondExchangeDialog);
			}
			else if (CS_0024_003C_003E8__locals10.costId == 11)
			{
				IJEJOMCEIAJ.OALOAIOFAPG(CS_0024_003C_003E8__locals10.costCount - BNGMAKOMKFF.DLLEKFKKMOH);
			}
		}, (object o) =>
		{
			MessageBox.ENGADFKMDHK();
		});
	}

	private void KKALEFILLMB(bool DKGJBHCCNCD)
	{
		uint num = Singleton<DKLFMKBIOFE>.Instance.PCMDHFCFMHC(HHIGMHJBDFC);
		int jFDBEBMJNEE = (int)Mathf.Max(0f, num - 3);
		NBICILNDJNH.CHMBEHKCGJE(jFDBEBMJNEE, DKGJBHCCNCD);
	}

	private void EINEAMBNHAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GMDNGJAEOBJ.color = (ABKBDELOKMK() ? OGHFECDKBND.JPDCCPKBBJJ("3D2D20") : OGHFECDKBND.PKGCJACBLPD);
	}

	private void KPODPGMNPBF()
	{
		for (int num = AIMJCDBEFOD.Count - 1; num >= 0; num--)
		{
			AIMJCDBEFOD.get_Item(num)?.OFCHJEBIIKP();
		}
		AIMJCDBEFOD.Clear();
	}

	public void PDENLNGLEIE()
	{
		uint num = Singleton<DKLFMKBIOFE>.Instance.NCFECPAOMHA(HHIGMHJBDFC);
		HPDONOMOAGN.MKOJKNBKGLE(num != 0);
		if (IIOABMACGMK.gameObject.activeSelf)
		{
			NBICILNDJNH.OOBMAFNFHCM();
			NBICILNDJNH.HCGEOCMKBIB();
			KKALEFILLMB(DKGJBHCCNCD: true);
			MDJMMBLOMJP.gameObject.SetActive(num != 0);
		}
	}

	public override void NOPMBLMMANO(uint IHCHOJFOAAJ)
	{
		base.NOPMBLMMANO(IHCHOJFOAAJ);
		HHIGMHJBDFC = IHCHOJFOAAJ;
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(HHIGMHJBDFC).FKIOEOAJBEB;
		bool flag = Singleton<DKLFMKBIOFE>.Instance.LCICAHPHHMB(HHIGMHJBDFC);
		DLKGNKNFGEA.gameObject.SetActive(!flag);
		uint num2 = Singleton<DKLFMKBIOFE>.Instance.NCFECPAOMHA(HHIGMHJBDFC);
		MDJMMBLOMJP.gameObject.SetActive(num2 != 0);
		FIEDDHHCKGO dataById = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num);
		RepeatedField<uint> repeatedField = dataById.PCILPNCKCPP;
		LCJAIDKJINL = repeatedField.ToList();
		NBICILNDJNH.NDHGHLJMJKB = repeatedField.Count;
		uint dOIGOCDGIPI = dataById.CICBJAGANKJ;
		uint num3 = dataById.LJIKGLFJAPD;
		GMDNGJAEOBJ.color = (ABKBDELOKMK() ? OGHFECDKBND.JPDCCPKBBJJ("3D2D20") : OGHFECDKBND.PKGCJACBLPD);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(dOIGOCDGIPI);
		GMDNGJAEOBJ.text = num3.ToString();
		IIOABMACGMK.gameObject.SetActive(value: true);
		KKALEFILLMB(DKGJBHCCNCD: false);
		PEFEECLIDJG();
	}

	private void AKLIJKLIEHG()
	{
		PDENLNGLEIE();
		Singleton<MessageSystemEx>.Instance.SendMessage(1507u, this, new JMILEDEKDOA
		{
			FOBDKPAKOBG = true
		});
		GGJHJIEAEDP.Play();
		AJKNCHEJGEA item = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(GGJHJIEAEDP.clip.length, (object BPHHALPPCME) =>
		{
			DLKGNKNFGEA.gameObject.SetActive(value: false);
		});
		AIMJCDBEFOD.Add(item);
	}

	[CompilerGenerated]
	private void GOLBIOOCGDA(object BPHHALPPCME)
	{
		Singleton<DKLFMKBIOFE>.Instance.BGEOGPMEDBK((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
				AKLIJKLIEHG();
			}
		});
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		KEDGMAMHLDG item = (KEDGMAMHLDG)(BPNAMLNEDMJ.DMLAAAJAFLL = new KEDGMAMHLDG(BPNAMLNEDMJ.transform));
		PBNPHDDDOHB.Add(item);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FHFFPEKHGMJ()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1508u, CFBENBPMCIC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, EINEAMBNHAB);
	}

	private void FGOEDHEHBGH()
	{
		for (int num = PBNPHDDDOHB.Count - 1; num >= 0; num--)
		{
			PBNPHDDDOHB.get_Item(num).MHEEICBDOEE();
		}
		PBNPHDDDOHB.Clear();
	}

	public override void LPEAOJJJELJ()
	{
		base.LPEAOJJJELJ();
		KPODPGMNPBF();
		FGOEDHEHBGH();
		FHFFPEKHGMJ();
		IIOABMACGMK.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void KDHAIABKCOL(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
			AKLIJKLIEHG();
		}
	}

	public NJBOBGEGNCE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = FHFNGGGOEKD;
		MHCKECCEIAH.DCCGIKDBLPO(HODGBGKGAPM).onClick = DMMIBEJELFK;
		NBICILNDJNH.FNDPOPNPFMI = KFPHNKPNIPP;
		NBICILNDJNH.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		Singleton<DKLFMKBIOFE>.Instance.HBABFDMAPMM((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1508u, CFBENBPMCIC);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, EINEAMBNHAB);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		HODGBGKGAPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Unlock");
		NBICILNDJNH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScrollCtrl");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		JEIKEMHJMAN = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mScroll_Fade");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GMDNGJAEOBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cost");
		GGJHJIEAEDP = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnim_Lock");
		ABDMLPHPMIP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
	}

	private void CFBENBPMCIC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PDENLNGLEIE();
	}

	private bool ABKBDELOKMK()
	{
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(HHIGMHJBDFC).FKIOEOAJBEB;
		uint kOKKEMABOMA = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).CICBJAGANKJ;
		uint num2 = LKPKEOCIFAI.PPLCBEKFEFF.GetDataById(num).LJIKGLFJAPD;
		return Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(kOKKEMABOMA, MDNIILLFDAD: false, 0L) >= num2;
	}

	[CompilerGenerated]
	private void ILLKMBCHMNA(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	[CompilerGenerated]
	private void GDIBJIIDEML()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1508u, this);
	}

	public void MHEEICBDOEE()
	{
		LPEAOJJJELJ();
		LCJAIDKJINL.Clear();
	}

	[CompilerGenerated]
	private void JDGPMNGHPCC(object BPHHALPPCME)
	{
		DLKGNKNFGEA.gameObject.SetActive(value: false);
	}
}
