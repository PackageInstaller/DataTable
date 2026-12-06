using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKLGGCHBLKF
{
	[CompilerGenerated]
	private sealed class KCMOFDNJLBA
	{
		public FKLGGCHBLKF _003C_003E4__this;

		public NDHMMAOAIGH presetTeam;

		public KCMOFDNJLBA()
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
	private sealed class FIPFDNNMGJF
	{
		public uint gunId;

		public KCMOFDNJLBA CS_0024_003C_003E8__locals1;

		internal void IONALCKIEOG(EOICOPLMKAL data)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.KACDDAOBABA?.Invoke(CS_0024_003C_003E8__locals1.presetTeam, gunId);
		}

		public FIPFDNNMGJF()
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

	private NDHMMAOAIGH AOOMDAPOHIG;

	private List<MFGDPCEMNDN> KGDLBEPCJAH = new List<MFGDPCEMNDN>();

	private List<NNEPKCPFIJJ> EKCNIGFGFNM = new List<NNEPKCPFIJJ>();

	private Action<NDHMMAOAIGH> NOJOPIIBAPM;

	private Action<NDHMMAOAIGH, uint> KACDDAOBABA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LNHCHHAPOEN;

	private Text DCLHIBHKHKB;

	private ScrollListChild NFIHCEODBIO;

	private GFButton JBBIBPGPNAF;

	private ScrollListChild NCJMMLJDPFO;

	private RectTransform NJLPDBCNGDN;

	private Text GKCACPOKEEB;

	private RectTransform PFFBJCGBJHG;

	private Text JFINPIFABFH;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(NDHMMAOAIGH MCMOABFFIMA)
	{
		KCMOFDNJLBA kCMOFDNJLBA = new KCMOFDNJLBA();
		kCMOFDNJLBA._003C_003E4__this = this;
		kCMOFDNJLBA.presetTeam = MCMOABFFIMA;
		AOOMDAPOHIG = kCMOFDNJLBA.presetTeam;
		int num = AOOMDAPOHIG.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			JABKANNGELA jABKANNGELA = AOOMDAPOHIG.POAEDOKBCBL(i);
			MFGDPCEMNDN mFGDPCEMNDN = null;
			if (i < KGDLBEPCJAH.Count)
			{
				mFGDPCEMNDN = KGDLBEPCJAH.get_Item(i);
			}
			else
			{
				mFGDPCEMNDN = new MFGDPCEMNDN(NFIHCEODBIO.JBJILGPFMHJ());
				mFGDPCEMNDN.KOIJIFPHLHP(LHAKAMMMCHM: false);
				KGDLBEPCJAH.Add(mFGDPCEMNDN);
			}
			mFGDPCEMNDN.AGHHMENBCAK(IDJOLHPECMD: true);
			EOICOPLMKAL eOICOPLMKAL = ((jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0) ? EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA) : null);
			if (eOICOPLMKAL != null)
			{
				FIPFDNNMGJF CS_0024_003C_003E8__locals5 = new FIPFDNNMGJF();
				CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1 = kCMOFDNJLBA;
				CS_0024_003C_003E8__locals5.gunId = jABKANNGELA.OMPKIALFHKL;
				mFGDPCEMNDN.PKBKGFGNFBL(eOICOPLMKAL, (EOICOPLMKAL data) =>
				{
					CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1._003C_003E4__this.KACDDAOBABA?.Invoke(CS_0024_003C_003E8__locals5.CS_0024_003C_003E8__locals1.presetTeam, CS_0024_003C_003E8__locals5.gunId);
				});
				mFGDPCEMNDN.PMIBPHFKOAG(LHAKAMMMCHM: false);
				mFGDPCEMNDN.OPCIOJCIFHG(JMIBAFKJDJF: true);
			}
			else
			{
				mFGDPCEMNDN.OPCIOJCIFHG(JMIBAFKJDJF: false);
				mFGDPCEMNDN.PMIBPHFKOAG(LHAKAMMMCHM: false);
			}
		}
		for (int num2 = num; num2 < KGDLBEPCJAH.Count; num2++)
		{
			KGDLBEPCJAH.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		uint gKFKBKOLDIF = AOOMDAPOHIG.GKFKBKOLDIF;
		NCJMMLJDPFO.KJKHOEOBEPE(gKFKBKOLDIF != 0);
		if (gKFKBKOLDIF != 0)
		{
			ALFOOBAFOFO aLFOOBAFOFO = Singleton<CHBCOICEBKF>.Instance.DMGLCPKIPOI((int)gKFKBKOLDIF);
			for (int num3 = 1; num3 <= 3; num3++)
			{
				uint gNJBJFIDANB = aLFOOBAFOFO.FIIBMIKDFLK[num3 - 1];
				EKCNIGFGFNM.get_Item(num3 - 1).PKBKGFGNFBL(num3, gNJBJFIDANB);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LNHCHHAPOEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Index");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NFIHCEODBIO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_GunRoot");
		JBBIBPGPNAF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TeamDetail");
		NCJMMLJDPFO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpChipList");
		NJLPDBCNGDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Team");
		GKCACPOKEEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Team");
		PFFBJCGBJHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_End");
		JFINPIFABFH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_End");
	}

	public void ENGADFKMDHK()
	{
		NFIHCEODBIO.PNIJEOPHBEE();
		AOOMDAPOHIG = null;
		NOJOPIIBAPM = null;
		MHCKECCEIAH.DCCGIKDBLPO(JBBIBPGPNAF).onClick = null;
	}

	public FKLGGCHBLKF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(JBBIBPGPNAF).onClick = PLGDIHGBDNJ;
		NJLPDBCNGDN.KJKHOEOBEPE(JLDANEKNAAH: false);
		PFFBJCGBJHG.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (KGDLBEPCJAH.Count == 0)
		{
			int num = 6;
			for (int i = 0; i < num; i++)
			{
				MFGDPCEMNDN mFGDPCEMNDN = new MFGDPCEMNDN(NFIHCEODBIO.JBJILGPFMHJ());
				mFGDPCEMNDN.KOIJIFPHLHP(LHAKAMMMCHM: false);
				KGDLBEPCJAH.Add(mFGDPCEMNDN);
			}
		}
		NCJMMLJDPFO.PNIJEOPHBEE();
		for (int j = 1; j <= 3; j++)
		{
			EKCNIGFGFNM.Add(new NNEPKCPFIJJ(NCJMMLJDPFO.JBJILGPFMHJ()));
		}
	}

	public void NAGDHAJOFOB(HashSet<long> CIFLGIIJNDE, HashSet<long> KHCIOABMCFN, bool KOJJKJJNPOA, HashSet<long> NEKOFNPLPAE = null, int MMFFAPGKOMK = 310122, int MAPHKMBFLKN = 390504)
	{
		if (AOOMDAPOHIG == null)
		{
			return;
		}
		string text = HOMJKCMHFCE.OEFJKLGKDEC(MMFFAPGKOMK);
		string text2 = HOMJKCMHFCE.OEFJKLGKDEC(MAPHKMBFLKN);
		int num = AOOMDAPOHIG.HKBCLHLLPBK();
		for (int i = 0; i < num && i < KGDLBEPCJAH.Count; i++)
		{
			JABKANNGELA jABKANNGELA = AOOMDAPOHIG.POAEDOKBCBL(i);
			if (jABKANNGELA != null && jABKANNGELA.OMPKIALFHKL != 0)
			{
				MFGDPCEMNDN mFGDPCEMNDN = KGDLBEPCJAH.get_Item(i);
				bool flag = NEKOFNPLPAE?.Contains(jABKANNGELA.OMPKIALFHKL) ?? false;
				bool flag2 = CIFLGIIJNDE?.Contains(jABKANNGELA.OMPKIALFHKL) ?? false;
				mFGDPCEMNDN.OFHLJEKPPBE(flag | flag2, flag ? text2 : text);
				bool lHAKAMMMCHM = KHCIOABMCFN?.Contains(jABKANNGELA.OMPKIALFHKL) ?? false;
				mFGDPCEMNDN.FDCCAGAIPBJ(lHAKAMMMCHM);
				mFGDPCEMNDN.ELFBCDHENMN(lHAKAMMMCHM);
				mFGDPCEMNDN.PMIBPHFKOAG(KOJJKJJNPOA && !flag2 && !flag);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JFOOMDJNDKI(Action<NDHMMAOAIGH, uint> EKKHGACDHMG)
	{
		KACDDAOBABA = EKKHGACDHMG;
	}

	private void PLGDIHGBDNJ(GameObject PJIBLJBPEAO)
	{
		if (AOOMDAPOHIG != null)
		{
			NOJOPIIBAPM?.Invoke(AOOMDAPOHIG);
		}
	}

	public void JGAHHOKJHJJ(Action<NDHMMAOAIGH> EKKHGACDHMG)
	{
		NOJOPIIBAPM = EKKHGACDHMG;
	}

	public void DJNAAPLBGFE(int HGBKGKIJFCN)
	{
		bool flag = HGBKGKIJFCN >= 0;
		NJLPDBCNGDN.KJKHOEOBEPE(flag);
		if (flag)
		{
			GKCACPOKEEB.text = HOMJKCMHFCE.OEFJKLGKDEC(108091) + (HGBKGKIJFCN + 1).ToString("00");
		}
	}

	public void OOBMAFNFHCM()
	{
		if (AOOMDAPOHIG != null)
		{
			LNHCHHAPOEN.text = AOOMDAPOHIG.BJHIGAPDGBP.ToString();
			DCLHIBHKHKB.text = AOOMDAPOHIG.NHPNKOLHADO();
		}
	}
}
