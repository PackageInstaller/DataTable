using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DPDEMCJKFGP
{
	private KCLHJMIBIGJ GFJNGDNPIGM;

	private List<KOBLCCEFINH> AJGGDJHAKLA = new List<KOBLCCEFINH>();

	private List<OGJFCMMBCIC> MIHCLADIFCJ = new List<OGJFCMMBCIC>();

	private List<COCAFHBMANJ> LOMIOLHHOKK = new List<COCAFHBMANJ>();

	private List<uint> JNFKHHJOLHK = new List<uint>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CDMHCAJBMCM;

	private ScrollListChild ENBMIBOJFBM;

	private ScrollListChild NEONGKPCNIL;

	private RectTransform ABDALNLHEPI;

	private ScrollListChild BALPBKHILMJ;

	private RectTransform ECCDNIIODOI;

	private RectTransform AEJKHIPKDNJ;

	private Button GGCMCLBPNOA;

	private Text IMKIHMAHPHJ;

	private GFButton DLGIJCBELIG;

	private ScrollListChild APDELJLGFOP;

	public void MHEEICBDOEE()
	{
	}

	private void BLNADMDHGNK()
	{
		for (int i = 0; i < Singleton<DJPFBGFCPHG>.Instance.PDCPMLDAHLM.Count; i++)
		{
			new GHBINKHFDAP(APDELJLGFOP.GHHMGPGKEBD()).PKBKGFGNFBL(Singleton<DJPFBGFCPHG>.Instance.PDCPMLDAHLM[i].BJHIGAPDGBP, Singleton<DJPFBGFCPHG>.Instance.PDCPMLDAHLM[i].JNOOCBHKNPD, i == 0);
		}
		Singleton<DJPFBGFCPHG>.Instance.LKOPDMJNOOD(Singleton<DJPFBGFCPHG>.Instance.CAPDKMPMLEC.BJHIGAPDGBP, Singleton<DJPFBGFCPHG>.Instance.CAPDKMPMLEC.CBLHHMLLKCE);
		Singleton<DJPFBGFCPHG>.Instance.MFPIBKPBIJA(Singleton<DJPFBGFCPHG>.Instance.CAPDKMPMLEC.BJHIGAPDGBP, Singleton<DJPFBGFCPHG>.Instance.CAPDKMPMLEC.CBLHHMLLKCE);
		List<EIJDILBKAGF> list = new List<EIJDILBKAGF>
		{
			EIJDILBKAGF.InvestigationTypeCollect,
			EIJDILBKAGF.InvestigationTypeExploration,
			EIJDILBKAGF.InvestigationTypeMapping
		};
		for (int j = 0; j < list.Count; j++)
		{
			if (AJGGDJHAKLA.Count <= j)
			{
				KOBLCCEFINH item = new KOBLCCEFINH(ENBMIBOJFBM.GHHMGPGKEBD());
				AJGGDJHAKLA.Add(item);
			}
			AJGGDJHAKLA.get_Item(j).PKBKGFGNFBL(list.get_Item(j));
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0;
		BALPBKHILMJ.KJKHOEOBEPE(flag);
		ECCDNIIODOI.KJKHOEOBEPE(!flag);
		AEJKHIPKDNJ.KJKHOEOBEPE(!flag);
		if (!flag)
		{
			return;
		}
		JNFKHHJOLHK = Singleton<DJPFBGFCPHG>.Instance.NPGHOFPJJEH(Singleton<DJPFBGFCPHG>.Instance.BMIIHMFMMMA);
		for (int k = 0; k < JNFKHHJOLHK.Count; k++)
		{
			if (LOMIOLHHOKK.Count <= k)
			{
				COCAFHBMANJ item2 = new COCAFHBMANJ(BALPBKHILMJ.GHHMGPGKEBD());
				LOMIOLHHOKK.Add(item2);
			}
			LOMIOLHHOKK.get_Item(k).PBGMGGFDEEJ(JNFKHHJOLHK.get_Item(k));
			if (Singleton<DJPFBGFCPHG>.Instance.BMIIHMFMMMA.TryGetValue(JNFKHHJOLHK.get_Item(k), out var value))
			{
				LOMIOLHHOKK.get_Item(k).CBHNBBGNINH(value.DLNMMODBIIJ);
				LOMIOLHHOKK.get_Item(k).GGHHALOKJPF(IDJOLHPECMD: false);
			}
			LOMIOLHHOKK.get_Item(k).BBHKCMPPLOE(k, CFHIPHDPNFF);
		}
		BALPBKHILMJ.KJKHOEOBEPE(JNFKHHJOLHK.Count >= 0);
		ECCDNIIODOI.KJKHOEOBEPE(JNFKHHJOLHK.Count <= 0);
		IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(399444);
	}

	public DPDEMCJKFGP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GFJNGDNPIGM = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(Singleton<DJPFBGFCPHG>.Instance.MGHAHEAOMCA);
		if (GFJNGDNPIGM == null)
		{
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM).onClick = OCGCEDMNPNB;
		MHCKECCEIAH.DCCGIKDBLPO(GGCMCLBPNOA).onClick = LKJIDGHAHIN;
		MHCKECCEIAH.DCCGIKDBLPO(DLGIJCBELIG).onClick = NFHBCDGDBPG;
		for (int num = Singleton<DJPFBGFCPHG>.Instance.BJAMLOIFLBD.Count - 1; num >= 0; num--)
		{
			if (Singleton<DJPFBGFCPHG>.Instance.BJAMLOIFLBD[num].JJPKPKAPMCI - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < 0)
			{
				Singleton<DJPFBGFCPHG>.Instance.BJAMLOIFLBD.RemoveAt(num);
			}
		}
		BLNADMDHGNK();
	}

	private void NFHBCDGDBPG(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void LFLOKFMOHOK(int JFDBEBMJNEE)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarBuffDetailsDialog);
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarCollectionDetailsDialog, new IEDCOPPPLFJ
		{
			MMABGJHKGAM = JNFKHHJOLHK.get_Item(JFDBEBMJNEE)
		});
	}

	private void OCGCEDMNPNB(GameObject PJIBLJBPEAO)
	{
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected I4, but got Obj
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ == /*Error near IL_000c: Stack underflow*/)
		{
			/*Error near IL_000c: Unknown opcode: 0xE2*/;
		}
		MOHDKPICDFM mOHDKPICDFM = (MOHDKPICDFM)/*Error near IL_0059: Stack underflow*/;
		if ((int)/*Error near IL_005c: Stack underflow*/ > (int)checked((sbyte)/*Error near IL_005a: Stack underflow*/))
		{
			_ = /*Error near IL_005d: Stack underflow*/- /*Error near IL_005d: Stack underflow*/;
			switch ((int)this)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			case 3:
				/*Error: Invalid branch target*/;
			case 4:
				/*Error: Invalid branch target*/;
			case 5:
				/*Error: Invalid branch target*/;
			case 6:
				/*Error: Invalid branch target*/;
			case 7:
				/*Error: Invalid branch target*/;
			case 8:
				/*Error: Invalid branch target*/;
			case 9:
				/*Error: Invalid branch target*/;
			case 10:
				/*Error: Invalid branch target*/;
			case 11:
				/*Error: Invalid branch target*/;
			case 12:
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0096: Stack underflow*/ <= /*Error near IL_0096: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 1;
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Info");
		ENBMIBOJFBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentSupport");
		NEONGKPCNIL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentBuff");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		BALPBKHILMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentItem");
		ECCDNIIODOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty1");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		GGCMCLBPNOA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Join");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
		DLGIJCBELIG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Details");
		APDELJLGFOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_List");
	}

	private void LKJIDGHAHIN(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(19000) && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(50000) == 1 && Singleton<BGOLELMCJCK>.Instance.JOOBFFIAAOM())
		{
			Singleton<BGOLELMCJCK>.Instance.OIJBOIMLFEE();
		}
	}

	public void LKOLLIOIEBI()
	{
		for (int i = 0; i < MIHCLADIFCJ.Count; i++)
		{
			MIHCLADIFCJ.get_Item(i).LHHNLIMKJJO();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
