using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFEDILFDGLL
{
	[CompilerGenerated]
	private sealed class DCEKIAEEDEN
	{
		public Action<uint, uint> featureCallback;

		public DCEKIAEEDEN()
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
	private sealed class BCPCOBCILKD
	{
		public KeyValuePair<uint, uint> featureKv;

		public DCEKIAEEDEN CS_0024_003C_003E8__locals1;

		public BCPCOBCILKD()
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
	private sealed class FDJKFEOJHDG
	{
		public HBOKDKMIKMM masterEntryItem;

		public BCPCOBCILKD CS_0024_003C_003E8__locals2;

		internal void IONALCKIEOG(HBOKDKMIKMM _003Cp0_003E)
		{
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.featureCallback?.Invoke(CS_0024_003C_003E8__locals2.featureKv.Key, CS_0024_003C_003E8__locals2.featureKv.Value);
			masterEntryItem.DLJNLGFJHMH(GFDABLKFBKG: true);
		}

		public FDJKFEOJHDG()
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

	private List<HBOKDKMIKMM> NMADCNHILHG = new List<HBOKDKMIKMM>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild INLPHHCLGGH;

	private Image DEAACEKKILK;

	private Image GCLAMIDCKEG;

	private Image IGDLLOEKMBM;

	private Text POLLHGLNHMB;

	private Text BENCIODCELI;

	private ScrollListChild JOINBPPILBH;

	private RectTransform JOHNIBCPFII;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GFEDILFDGLL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(FKLGDKPLALF DMLAAAJAFLL, Action<uint, uint> KAMDKABENIP)
	{
		DCEKIAEEDEN dCEKIAEEDEN = new DCEKIAEEDEN();
		dCEKIAEEDEN.featureCallback = KAMDKABENIP;
		NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(DMLAAAJAFLL.NLCEOGLCJCH);
		IGDLLOEKMBM.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById.HJANMMINPGN);
		POLLHGLNHMB.text = HOMJKCMHFCE.OEFJKLGKDEC(398035);
		BENCIODCELI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(398055), dataById.LOFOELMBDBM.EFBNCCHMFCE);
		int num = (int)DMLAAAJAFLL.IPOLIIDKOEJ.First();
		NKIPIDONODB dataById2 = LKPKEOCIFAI.JHPPBKAKDBO.GetDataById(num);
		if (dataById2 != null)
		{
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.BJPNHDBKMPC(dataById2.BLLCDKMMMCF));
		}
		DCLHIBHKHKB.text = DMLAAAJAFLL.MOLMKCBPIAH;
		DEAACEKKILK.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)DMLAAAJAFLL.IILPPJKCLIO);
		JOINBPPILBH.PNIJEOPHBEE();
		NMADCNHILHG.Clear();
		using (Dictionary<uint, uint>.Enumerator enumerator = DMLAAAJAFLL.MFBLBECMLFK.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				BCPCOBCILKD bCPCOBCILKD = new BCPCOBCILKD();
				bCPCOBCILKD.CS_0024_003C_003E8__locals1 = dCEKIAEEDEN;
				bCPCOBCILKD.featureKv = enumerator.Current;
				FDJKFEOJHDG CS_0024_003C_003E8__locals10 = new FDJKFEOJHDG();
				CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2 = bCPCOBCILKD;
				CS_0024_003C_003E8__locals10.masterEntryItem = new HBOKDKMIKMM(JOINBPPILBH.JBJILGPFMHJ());
				NMADCNHILHG.Add(CS_0024_003C_003E8__locals10.masterEntryItem);
				CS_0024_003C_003E8__locals10.masterEntryItem.FLALNIJDPHE(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.featureKv.Key, CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.featureKv.Value, delegate
				{
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.featureCallback?.Invoke(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.featureKv.Key, CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.featureKv.Value);
					CS_0024_003C_003E8__locals10.masterEntryItem.DLJNLGFJHMH(GFDABLKFBKG: true);
				});
			}
		}
		INLPHHCLGGH.PNIJEOPHBEE();
		Dictionary<MFIBNDNAIKP, uint> dictionary = new Dictionary<MFIBNDNAIKP, uint>();
		dictionary.Clear();
		foreach (KeyValuePair<uint, uint> item in DMLAAAJAFLL.MFBLBECMLFK)
		{
			MFIBNDNAIKP nLCEOGLCJCH = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(item.Key).NLCEOGLCJCH;
			dictionary.TryGetValue(nLCEOGLCJCH, out var value);
			value += item.Value;
			dictionary.set_Item(nLCEOGLCJCH, value);
		}
		foreach (KeyValuePair<MFIBNDNAIKP, uint> item2 in dictionary)
		{
			ONMLNDAMDLL.PFIIFNHHGAE(item2.Key, item2.Value.ToString(), INLPHHCLGGH, Color.white);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void HIFIAFBPDFN()
	{
		foreach (HBOKDKMIKMM item in NMADCNHILHG)
		{
			item.DLJNLGFJHMH(GFDABLKFBKG: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		INLPHHCLGGH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_ProfessionalNum");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		IGDLLOEKMBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TypeIcon");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		JOINBPPILBH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Property");
		JOHNIBCPFII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PropertyEmpty");
	}
}
