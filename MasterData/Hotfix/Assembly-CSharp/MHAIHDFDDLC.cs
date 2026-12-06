using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MHAIHDFDDLC
{
	public class ECMOKNIOOPP
	{
		public uint MHLBFDCIHJG;

		public int HGNBOACBAOI;

		public bool MOMJPJODJGC => Singleton<OILGONAIODM>.Instance.GEGNMHGHCKA(MHLBFDCIHJG);

		public ECMOKNIOOPP()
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
	private sealed class BCDNKNMEKGD
	{
		public MHAIHDFDDLC _003C_003E4__this;

		public uint goodsId;

		internal void CMJLLCHFCFI(int errorCode)
		{
			if (errorCode != -1000001)
			{
				return;
			}
			for (int i = 0; i < _003C_003E4__this.LIAAFGPCLBL.Count; i++)
			{
				if (_003C_003E4__this.LIAAFGPCLBL.get_Item(i).MHLBFDCIHJG == goodsId)
				{
					_003C_003E4__this.LIAAFGPCLBL.RemoveAt(i);
					break;
				}
			}
			_003C_003E4__this.AHPFHELNOOI.FHFAPLPACHG(_003C_003E4__this.LIAAFGPCLBL.Count);
			_003C_003E4__this.AHPFHELNOOI.OOBMAFNFHCM();
			_003C_003E4__this.EFNBIPBOFOO();
			_003C_003E4__this.LLALJLKOKBF();
			_003C_003E4__this.NPDDJODJOGI();
		}

		public BCDNKNMEKGD()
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

	private List<ECMOKNIOOPP> LIAAFGPCLBL = new List<ECMOKNIOOPP>();

	private uint KBNNPFBJMDN;

	private bool AGGOPIGMBFM;

	private Color HLCCOMIMPOM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController AHPFHELNOOI;

	private RectTransform ABDALNLHEPI;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform BFMAEDMIKLJ;

	private GFButton KGMOIDGCJHC;

	private Image PGIFMLAOFJM;

	private Text EHJJHDDOCPM;

	private Button KLAODEHKLGD;

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KGMOIDGCJHC).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KLAODEHKLGD).onClick = null;
		AHPFHELNOOI.FNDPOPNPFMI = null;
		AHPFHELNOOI.PLPAJEHLGFB = null;
	}

	public MHAIHDFDDLC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HLCCOMIMPOM = EHJJHDDOCPM.color;
		BAPLPIKFMKH();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PALBNLIEHME(List<uint> KBBPAHNHHLC, bool BBIDFCCAKMM)
	{
		Singleton<OILGONAIODM>.Instance.NKCBNFJGOGL(KBBPAHNHHLC, BBIDFCCAKMM, (int JENJHNLHGFO) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: Stack underflow*/ > (int)(short)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Unknown opcode: 0x78*/;
		});
	}

	private void LLALJLKOKBF()
	{
		int num = 0;
		for (int i = 0; i < LIAAFGPCLBL.Count; i++)
		{
			ECMOKNIOOPP eCMOKNIOOPP = LIAAFGPCLBL.get_Item(i);
			if (eCMOKNIOOPP.MOMJPJODJGC)
			{
				JDJKFDGCPJN jDJKFDGCPJN = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(eCMOKNIOOPP.MHLBFDCIHJG).HPMPLIADEDJ(KBNNPFBJMDN);
				if (jDJKFDGCPJN != null && jDJKFDGCPJN.CFACBHFGIJJ)
				{
					num += (int)jDJKFDGCPJN.EPGNAMCNAKN * eCMOKNIOOPP.HGNBOACBAOI;
				}
				else
				{
					LoggerHelper.Error($"商品{eCMOKNIOOPP.MHLBFDCIHJG}不支持用指定货币({KBNNPFBJMDN})支付，请检查配表");
				}
			}
		}
		EHJJHDDOCPM.text = num.ToString();
		AGGOPIGMBFM = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KBNNPFBJMDN, 0L) >= num;
		if (AGGOPIGMBFM)
		{
			EHJJHDDOCPM.color = HLCCOMIMPOM;
		}
		else
		{
			EHJJHDDOCPM.color = OGHFECDKBND.PKGCJACBLPD;
		}
	}

	private void OPFLMIPMJIK(uint LBDGPDDJFGL, bool BBIDFCCAKMM)
	{
		PALBNLIEHME(LBDGPDDJFGL, BBIDFCCAKMM);
	}

	private void BLHAFHHIBIM(uint LBDGPDDJFGL, int INBEPFFJIJG)
	{
		for (int i = 0; i < LIAAFGPCLBL.Count; i++)
		{
			if (LIAAFGPCLBL.get_Item(i).MHLBFDCIHJG == LBDGPDDJFGL)
			{
				LIAAFGPCLBL.get_Item(i).HGNBOACBAOI = INBEPFFJIJG;
				break;
			}
		}
		LLALJLKOKBF();
	}

	[CompilerGenerated]
	private void ODJIILAOGOM(int JENJHNLHGFO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ > (int)(short)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0x78*/;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KGMOIDGCJHC).onClick = BCALHMJNPNP;
		MHCKECCEIAH.DCCGIKDBLPO(KLAODEHKLGD).onClick = DKOBKGGBFPB;
		AHPFHELNOOI.FNDPOPNPFMI = GMEFNBIMCGK;
		AHPFHELNOOI.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	private void NPDDJODJOGI()
	{
		bool jLDANEKNAAH = true;
		for (int i = 0; i < LIAAFGPCLBL.Count; i++)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LIAAFGPCLBL.get_Item(i).MHLBFDCIHJG);
			if (!lDLDDKKCPLH.NGIAOPAAMNG() && !lDLDDKKCPLH.NABCGPPIHOL() && !LIAAFGPCLBL.get_Item(i).MOMJPJODJGC)
			{
				jLDANEKNAAH = false;
			}
		}
		BFMAEDMIKLJ.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void BKJAKAAABGE(List<uint> KBBPAHNHHLC)
	{
		LIAAFGPCLBL.Clear();
		for (int i = 0; i < KBBPAHNHHLC.Count; i++)
		{
			LIAAFGPCLBL.Add(JEJGFOFKDNI(KBBPAHNHHLC.get_Item(i)));
		}
		EFNBIPBOFOO();
		if (LIAAFGPCLBL.Count > 0)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LIAAFGPCLBL.get_Item(0).MHLBFDCIHJG);
			JDJKFDGCPJN jDJKFDGCPJN = lDLDDKKCPLH.EKBNLNNDDCP();
			if (jDJKFDGCPJN != null && jDJKFDGCPJN.CFACBHFGIJJ)
			{
				KBNNPFBJMDN = jDJKFDGCPJN.ODKBAMLOAGJ;
				PGIFMLAOFJM.sprite = APCFNMEIDEM.JDOODAFMHIC(KBNNPFBJMDN);
			}
			else
			{
				LoggerHelper.Error($"商品{lDLDDKKCPLH.IHCHOJFOAAJ}不支持非现金支付，请检查配置");
			}
			LLALJLKOKBF();
			AHPFHELNOOI.NDHGHLJMJKB = LIAAFGPCLBL.Count;
			AHPFHELNOOI.OOBMAFNFHCM();
		}
		NPDDJODJOGI();
	}

	private void PALBNLIEHME(uint LBDGPDDJFGL, bool BBIDFCCAKMM)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		if (lDLDDKKCPLH.NGIAOPAAMNG() || lDLDDKKCPLH.NABCGPPIHOL())
		{
			return;
		}
		Singleton<OILGONAIODM>.Instance.NKCBNFJGOGL(LBDGPDDJFGL, BBIDFCCAKMM, (int JENJHNLHGFO) =>
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0008: Stack underflow*/ > (int)(short)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Unknown opcode: 0x78*/;
		});
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is JCDNNDKIOIE jCDNNDKIOIE)
		{
			ECMOKNIOOPP eCMOKNIOOPP = LIAAFGPCLBL.get_Item(JFDBEBMJNEE);
			jCDNNDKIOIE.JLKBIMOBHGE(eCMOKNIOOPP.MHLBFDCIHJG, KBNNPFBJMDN);
			jCDNNDKIOIE.MEPJOEOIKHJ(eCMOKNIOOPP.HGNBOACBAOI);
			jCDNNDKIOIE.OCJHPGDFPFE(eCMOKNIOOPP.MOMJPJODJGC);
		}
	}

	private ECMOKNIOOPP JEJGFOFKDNI(uint LBDGPDDJFGL)
	{
		ECMOKNIOOPP eCMOKNIOOPP = new ECMOKNIOOPP
		{
			MHLBFDCIHJG = LBDGPDDJFGL
		};
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		KHLHEMECDPM kHLHEMECDPM = lDLDDKKCPLH.MLJBDOFEPOG;
		uint hGNBOACBAOI = ((kHLHEMECDPM.ADMFKLMEHJJ < lDLDDKKCPLH.JFJCAGEAKFK) ? 1u : (kHLHEMECDPM.ADMFKLMEHJJ - lDLDDKKCPLH.JFJCAGEAKFK));
		eCMOKNIOOPP.HGNBOACBAOI = (int)hGNBOACBAOI;
		return eCMOKNIOOPP;
	}

	private void BCALHMJNPNP(GameObject ILBHDFODPJI)
	{
		bool flag = true;
		for (int i = 0; i < LIAAFGPCLBL.Count; i++)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LIAAFGPCLBL.get_Item(i).MHLBFDCIHJG);
			if (!lDLDDKKCPLH.NGIAOPAAMNG() && !lDLDDKKCPLH.NABCGPPIHOL() && !LIAAFGPCLBL.get_Item(i).MOMJPJODJGC)
			{
				flag = false;
			}
		}
		List<uint> list = new List<uint>();
		for (int j = 0; j < LIAAFGPCLBL.Count; j++)
		{
			LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LIAAFGPCLBL.get_Item(j).MHLBFDCIHJG);
			if (!lDLDDKKCPLH2.NGIAOPAAMNG() && !lDLDDKKCPLH2.NABCGPPIHOL() && LIAAFGPCLBL.get_Item(j).MOMJPJODJGC == flag)
			{
				list.Add(LIAAFGPCLBL.get_Item(j).MHLBFDCIHJG);
			}
		}
		PALBNLIEHME(list, !flag);
		BFMAEDMIKLJ.KJKHOEOBEPE(!flag);
	}

	public void MHEEICBDOEE()
	{
		GIJKHKOKNJF();
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		JCDNNDKIOIE jCDNNDKIOIE = (JCDNNDKIOIE)(OIAPNLFMIFI.DMLAAAJAFLL = new JCDNNDKIOIE(OIAPNLFMIFI.HEBBAPGFALO));
		jCDNNDKIOIE.OLBFOBCDOCN(OPFLMIPMJIK);
		jCDNNDKIOIE.FHFPJOJCBEK(LHDKGLHGPCD);
		jCDNNDKIOIE.MFDAGFDKHGA(BLHAFHHIBIM);
	}

	private void EFNBIPBOFOO()
	{
		bool flag = true;
		for (int i = 0; i < LIAAFGPCLBL.Count; i++)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LIAAFGPCLBL.get_Item(i).MHLBFDCIHJG);
			if (!lDLDDKKCPLH.NGIAOPAAMNG() && !lDLDDKKCPLH.NABCGPPIHOL())
			{
				flag = false;
				break;
			}
		}
		AHPFHELNOOI.KJKHOEOBEPE(LIAAFGPCLBL.Count > 0);
		AEJKHIPKDNJ.KJKHOEOBEPE(!flag);
		ABDALNLHEPI.KJKHOEOBEPE(LIAAFGPCLBL.Count <= 0);
	}

	public void CNKLBGJDCPN(bool JCKLKPMBLED)
	{
		AHPFHELNOOI.KJKHOEOBEPE(!JCKLKPMBLED);
		AEJKHIPKDNJ.KJKHOEOBEPE(!JCKLKPMBLED);
		ABDALNLHEPI.KJKHOEOBEPE(JCKLKPMBLED);
	}

	private void LHDKGLHGPCD(uint LBDGPDDJFGL)
	{
		BCDNKNMEKGD CS_0024_003C_003E8__locals13 = new BCDNKNMEKGD();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.goodsId = LBDGPDDJFGL;
		Singleton<OILGONAIODM>.Instance.KBPALNLBFAF(CS_0024_003C_003E8__locals13.goodsId, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				for (int i = 0; i < CS_0024_003C_003E8__locals13._003C_003E4__this.LIAAFGPCLBL.Count; i++)
				{
					if (CS_0024_003C_003E8__locals13._003C_003E4__this.LIAAFGPCLBL.get_Item(i).MHLBFDCIHJG == CS_0024_003C_003E8__locals13.goodsId)
					{
						CS_0024_003C_003E8__locals13._003C_003E4__this.LIAAFGPCLBL.RemoveAt(i);
						break;
					}
				}
				CS_0024_003C_003E8__locals13._003C_003E4__this.AHPFHELNOOI.FHFAPLPACHG(CS_0024_003C_003E8__locals13._003C_003E4__this.LIAAFGPCLBL.Count);
				CS_0024_003C_003E8__locals13._003C_003E4__this.AHPFHELNOOI.OOBMAFNFHCM();
				CS_0024_003C_003E8__locals13._003C_003E4__this.EFNBIPBOFOO();
				CS_0024_003C_003E8__locals13._003C_003E4__this.LLALJLKOKBF();
				CS_0024_003C_003E8__locals13._003C_003E4__this.NPDDJODJOGI();
			}
		});
	}

	[CompilerGenerated]
	private void IJINMODFBDK(int JENJHNLHGFO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ > (int)(short)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0x78*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AHPFHELNOOI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_List");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		BFMAEDMIKLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelectAll");
		KGMOIDGCJHC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SelectAll");
		PGIFMLAOFJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Cost");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		KLAODEHKLGD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Purchase");
	}

	public void BBAHFHJFANH()
	{
		List<LoopGridViewItem> list = AHPFHELNOOI.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = list.get_Item(i);
			if (loopGridViewItem.GHBBPPICJHA)
			{
				LHHHPBKIBJF(loopGridViewItem.CKBCDPFIMLH, loopGridViewItem);
			}
		}
	}

	private void DKOBKGGBFPB(GameObject ILBHDFODPJI)
	{
		if (!AGGOPIGMBFM)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KBNNPFBJMDN);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(450051, dataById.LOFOELMBDBM.EFBNCCHMFCE));
			}
			return;
		}
		FHLEEJCLMBL.PMKELNJPFJC pMKELNJPFJC = new FHLEEJCLMBL.PMKELNJPFJC();
		pMKELNJPFJC.EGAIGOOFGAF = new List<FHLEEJCLMBL.MEMCFLGBBIM>();
		for (int i = 0; i < LIAAFGPCLBL.Count; i++)
		{
			ECMOKNIOOPP eCMOKNIOOPP = LIAAFGPCLBL.get_Item(i);
			if (eCMOKNIOOPP.MOMJPJODJGC && eCMOKNIOOPP.HGNBOACBAOI > 0)
			{
				pMKELNJPFJC.EGAIGOOFGAF.Add(new FHLEEJCLMBL.MEMCFLGBBIM
				{
					LBDGPDDJFGL = eCMOKNIOOPP.MHLBFDCIHJG,
					INBEPFFJIJG = eCMOKNIOOPP.HGNBOACBAOI
				});
			}
		}
		if (pMKELNJPFJC.EGAIGOOFGAF.Count <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(450050));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreWishListDialog, pMKELNJPFJC);
		}
	}
}
