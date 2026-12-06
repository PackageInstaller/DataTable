using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHIJMDIHCDD
{
	[CompilerGenerated]
	private sealed class CHEBDPKMBEA
	{
		public GHIJMDIHCDD _003C_003E4__this;

		public bool favorite;

		public CHEBDPKMBEA()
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

		internal void BLPLKIAAIKB(int errorCode)
		{
			_003C_003E4__this.HIPMLGIDIMJ = false;
			if (errorCode == -1000001)
			{
				_003C_003E4__this.AKGHPEDLDOI();
				PDOCNHDPILG.DBMKKEFBMDF(favorite ? HOMJKCMHFCE.OEFJKLGKDEC(802112) : HOMJKCMHFCE.OEFJKLGKDEC(802113));
			}
		}
	}

	private uint KCLMEGHNBAH;

	private bool HIPMLGIDIMJ;

	private PMMKIDDAADL LKDNCKMKIJJ;

	private Action<uint> FAPMMFAGJFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image AIAAIEDJJII;

	private Text NJMNEIFLHJH;

	private Text FAAIAPONOAI;

	private Text LJFLAAFDLID;

	private GFButton KBHKAEHBHJN;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NABPEJGNHFA;

	private GFButton FFMKONOGMHJ;

	private RectTransform NLFOEKIMBPM;

	private RectTransform HDNOCBKKKCH;

	private Image NBGEINCADMC;

	private RectTransform PHEBIGAEBIA;

	private void CFHIPHDPNFF(GameObject ILBHDFODPJI)
	{
		Singleton<MNHIKANILBN>.Instance.LLCGELLGEJB(KCLMEGHNBAH);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		FAPMMFAGJFE?.Invoke(KCLMEGHNBAH);
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KBHKAEHBHJN).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = null;
	}

	private void PEMDLAIGLHL(GameObject ILBHDFODPJI)
	{
		CHEBDPKMBEA CS_0024_003C_003E8__locals6 = new CHEBDPKMBEA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (HIPMLGIDIMJ)
		{
			return;
		}
		HIPMLGIDIMJ = true;
		CS_0024_003C_003E8__locals6.favorite = !Singleton<MNHIKANILBN>.Instance.OGMLNEGHJPP(LKDNCKMKIJJ.FLEIMLDEGPM);
		Singleton<MNHIKANILBN>.Instance.CLBHJNGGAKC(LKDNCKMKIJJ.FLEIMLDEGPM, CS_0024_003C_003E8__locals6.favorite, (int errorCode) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.HIPMLGIDIMJ = false;
			if (errorCode == -1000001)
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.AKGHPEDLDOI();
				PDOCNHDPILG.DBMKKEFBMDF(CS_0024_003C_003E8__locals6.favorite ? HOMJKCMHFCE.OEFJKLGKDEC(802112) : HOMJKCMHFCE.OEFJKLGKDEC(802113));
			}
		});
	}

	public GHIJMDIHCDD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(KBHKAEHBHJN).onClick = PEMDLAIGLHL;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = CFHIPHDPNFF;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AIAAIEDJJII = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weather");
		NJMNEIFLHJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weather");
		FAAIAPONOAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Date");
		LJFLAAFDLID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Message");
		KBHKAEHBHJN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Favorite");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NLFOEKIMBPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Favorite");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NBGEINCADMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeatherColor");
		PHEBIGAEBIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FavoriteButton");
	}

	public void BIAOPJMJOEO(Action<uint> JJKNCOLEFOO)
	{
		FAPMMFAGJFE = JJKNCOLEFOO;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void AKGHPEDLDOI()
	{
		NLFOEKIMBPM.KJKHOEOBEPE(Singleton<MNHIKANILBN>.Instance.OGMLNEGHJPP(LKDNCKMKIJJ.FLEIMLDEGPM));
	}

	public void PKBKGFGNFBL(uint KCLMEGHNBAH)
	{
		this.KCLMEGHNBAH = KCLMEGHNBAH;
		FJKIKMIMGEN dataById = LKPKEOCIFAI.GPGNAHINOGI.GetDataById(KCLMEGHNBAH);
		IANFKFLLLAJ dataById2 = LKPKEOCIFAI.ONDECJDPHJB.GetDataById(dataById.OBMOLPPDAGM);
		if (dataById2 != null)
		{
			NJMNEIFLHJH.text = dataById2.PILCIILECJM.EFBNCCHMFCE;
			AIAAIEDJJII.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Lobby/MessageBoard", dataById2.IDAHIGJHMAM);
			NBGEINCADMC.color = OGHFECDKBND.JPDCCPKBBJJ(dataById2.CBMKANNKFBB, NBGEINCADMC.color.a);
		}
		LJFLAAFDLID.text = dataById.KMCAAFOHALN.EFBNCCHMFCE;
		if (Singleton<MNHIKANILBN>.Instance.KOJPJCKNLFC(KCLMEGHNBAH, out LKDNCKMKIJJ))
		{
			FAAIAPONOAI.text = LKDNCKMKIJJ.KFFJLLOPADB();
			FFMKONOGMHJ.interactable = true;
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			NABPEJGNHFA.KJKHOEOBEPE(JLDANEKNAAH: true);
			PHEBIGAEBIA.KJKHOEOBEPE(JLDANEKNAAH: true);
			AKGHPEDLDOI();
			HDNOCBKKKCH.KJKHOEOBEPE(Singleton<MNHIKANILBN>.Instance.IBDOBGHKIPA(KCLMEGHNBAH));
		}
		else
		{
			FFMKONOGMHJ.interactable = false;
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			NABPEJGNHFA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			PHEBIGAEBIA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
