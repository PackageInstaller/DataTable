using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LPOLLHFAGGM
{
	private List<MBABDDGNGDK> IIHJOKBNIHJ = new List<MBABDDGNGDK>();

	private NFPAIHFKCCO IABBBHBNBJO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild PCCJDPBNNFO;

	private Text OODGPMEPIMG;

	private Button PCIJNOPJACG;

	private void PIFEODEPDGD()
	{
		int num = (int)LKPKEOCIFAI.EKBDJOKEDPG.FHENMOIINNK;
		int num2 = Singleton<KEOFKJALCNO>.Instance.IBEKJDADCMN();
		OODGPMEPIMG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390419), num2, num);
		PCIJNOPJACG.gameObject.JMHGAPHAOEO(Singleton<KEOFKJALCNO>.Instance.EHIHKIKCNMB() && num2 < num);
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(250010u, GIEBBGKJIFB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(250011u, GAPBEBNNLFG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(210005u, NKMEGLAMMOF);
	}

	private void LBDONGCLNPC(string BFMLOLHOLPC)
	{
		if (IABBBHBNBJO == null)
		{
			return;
		}
		if (BFMLOLHOLPC == null || BFMLOLHOLPC.Length <= 0 || BFMLOLHOLPC == string.Empty || BFMLOLHOLPC == HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.EKBDJOKEDPG.NOPLNEHAOCO))
		{
			BFMLOLHOLPC = "";
		}
		Singleton<KEOFKJALCNO>.Instance.HACKBGBHGNC(IABBBHBNBJO.KHBLDMLHILE.OEEJMMKLOLE, BFMLOLHOLPC, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonSignModifyPanel);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				for (int i = 0; i < Singleton<KEOFKJALCNO>.Instance.LPJCDFNOEFB.Count; i++)
				{
					if (Singleton<KEOFKJALCNO>.Instance.LPJCDFNOEFB.get_Item(i).KHBLDMLHILE.OEEJMMKLOLE == IABBBHBNBJO.KHBLDMLHILE.OEEJMMKLOLE)
					{
						Singleton<KEOFKJALCNO>.Instance.LPJCDFNOEFB.get_Item(i).JHOIKBGPPNG = NFPAIHFKCCO.BMLIILCBEON.JOJMEBNLOBC.Send;
						break;
					}
				}
				IABBBHBNBJO = null;
				MPCNKJNKGOL();
			}
		});
	}

	[CompilerGenerated]
	private void HGKIFLILFPG(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonSignModifyPanel);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		for (int i = 0; i < Singleton<KEOFKJALCNO>.Instance.LPJCDFNOEFB.Count; i++)
		{
			if (Singleton<KEOFKJALCNO>.Instance.LPJCDFNOEFB.get_Item(i).KHBLDMLHILE.OEEJMMKLOLE == IABBBHBNBJO.KHBLDMLHILE.OEEJMMKLOLE)
			{
				Singleton<KEOFKJALCNO>.Instance.LPJCDFNOEFB.get_Item(i).JHOIKBGPPNG = NFPAIHFKCCO.BMLIILCBEON.JOJMEBNLOBC.Send;
				break;
			}
		}
		IABBBHBNBJO = null;
		MPCNKJNKGOL();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PCCJDPBNNFO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_content");
		OODGPMEPIMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BlessTimes");
		PCIJNOPJACG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnBlessAll");
	}

	[CompilerGenerated]
	private void BCIAGIGPGGB(int FBALCCPOKGO)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, POIPBGHNMCK);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void MPCNKJNKGOL()
	{
		for (int i = 0; i < Singleton<KEOFKJALCNO>.Instance.LPJCDFNOEFB.Count; i++)
		{
			MBABDDGNGDK mBABDDGNGDK = null;
			if (i >= IIHJOKBNIHJ.Count)
			{
				mBABDDGNGDK = new MBABDDGNGDK(PCCJDPBNNFO.GHHMGPGKEBD());
				IIHJOKBNIHJ.Add(mBABDDGNGDK);
			}
			else
			{
				mBABDDGNGDK = IIHJOKBNIHJ.get_Item(i);
			}
			mBABDDGNGDK.PKBKGFGNFBL(i, Singleton<KEOFKJALCNO>.Instance.LPJCDFNOEFB.get_Item(i));
			mBABDDGNGDK.BBHKCMPPLOE(IMJNAAEAGKM);
		}
		PIFEODEPDGD();
	}

	private void NKMEGLAMMOF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/)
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

	private void FNFPIKOFGHP()
	{
		JKKBMDDFBFH.LOFCBCMDFHI lOFCBCMDFHI = new JKKBMDDFBFH.LOFCBCMDFHI();
		lOFCBCMDFHI.NJJGBKBEEOJ = LBDONGCLNPC;
		lOFCBCMDFHI.OHDCDGHMLOG = HOMJKCMHFCE.OEFJKLGKDEC(390420);
		lOFCBCMDFHI.AEKPKNMDGKC = HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.EKBDJOKEDPG.NOPLNEHAOCO);
		lOFCBCMDFHI.NDABNHDHFDK = HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.EKBDJOKEDPG.NOPLNEHAOCO);
		lOFCBCMDFHI.AJKFCPJPDHH = (int)LKPKEOCIFAI.EKBDJOKEDPG.CCDIKGPNBJO;
		lOFCBCMDFHI.AMJAGHKLPGE = false;
		lOFCBCMDFHI.AKNLIKMFIPN = () =>
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390463), (int)LKPKEOCIFAI.EKBDJOKEDPG.CCDIKGPNBJO));
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommonSignModifyPanel, lOFCBCMDFHI);
	}

	private void MKNIJINDBHL(GameObject PJIBLJBPEAO)
	{
		Singleton<KEOFKJALCNO>.Instance.OHIGMGBHNJK((int FBALCCPOKGO) =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, POIPBGHNMCK);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		});
	}

	private void GIEBBGKJIFB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (IIOABMACGMK.gameObject.activeSelf)
		{
			Singleton<KEOFKJALCNO>.Instance.CHBFLAGOJOO();
		}
	}

	public LPOLLHFAGGM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(PCIJNOPJACG).onClick = MKNIJINDBHL;
		PCIJNOPJACG.forbidRedundantClick = true;
		Singleton<MessageSystemEx>.Instance.AddListener(250010u, GIEBBGKJIFB);
		Singleton<MessageSystemEx>.Instance.AddListener(250011u, GAPBEBNNLFG);
		Singleton<MessageSystemEx>.Instance.AddListener(210005u, NKMEGLAMMOF);
	}

	public unsafe void CNOJEBGJKCK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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

	private void GAPBEBNNLFG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/)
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

	private unsafe void POIPBGHNMCK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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

	private void IMJNAAEAGKM(int JFDBEBMJNEE, NFPAIHFKCCO BBGONEENAKE)
	{
		FNFPIKOFGHP();
		IABBBHBNBJO = BBGONEENAKE;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
