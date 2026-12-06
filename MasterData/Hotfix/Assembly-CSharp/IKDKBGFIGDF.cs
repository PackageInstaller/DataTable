using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKDKBGFIGDF
{
	[CompilerGenerated]
	private sealed class JMDLJCJJBKG
	{
		public IKDKBGFIGDF _003C_003E4__this;

		public bool favorite;

		internal void BLPLKIAAIKB(int errorCode)
		{
			_003C_003E4__this.HIPMLGIDIMJ = false;
			if (errorCode == -1000001)
			{
				_003C_003E4__this.AKGHPEDLDOI();
				PDOCNHDPILG.DBMKKEFBMDF(favorite ? HOMJKCMHFCE.OEFJKLGKDEC(802112) : HOMJKCMHFCE.OEFJKLGKDEC(802113));
			}
		}

		public JMDLJCJJBKG()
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

	private KJODNOPNGKC LKDNCKMKIJJ;

	private bool HIPMLGIDIMJ;

	private Action<long> FAPMMFAGJFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image DJFNGLGIKCD;

	private Image AIAAIEDJJII;

	private Text NJMNEIFLHJH;

	private Text LJFLAAFDLID;

	private Text FAAIAPONOAI;

	private GFButton KBHKAEHBHJN;

	private GFButton FFMKONOGMHJ;

	private RectTransform NLFOEKIMBPM;

	private Image NBGEINCADMC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DJFNGLGIKCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GunHead");
		AIAAIEDJJII = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weather");
		NJMNEIFLHJH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weather");
		LJFLAAFDLID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Message");
		FAAIAPONOAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Date");
		KBHKAEHBHJN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Favorite");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NLFOEKIMBPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Favorite");
		NBGEINCADMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeatherColor");
	}

	public void CJKGANADDOB(KJODNOPNGKC DKMPBDOFJNA)
	{
		LKDNCKMKIJJ = DKMPBDOFJNA;
		FJKIKMIMGEN dataById = LKPKEOCIFAI.GPGNAHINOGI.GetDataById(LKDNCKMKIJJ.DMLAAAJAFLL.KCLMEGHNBAH);
		if (dataById != null)
		{
			LJFLAAFDLID.text = dataById.KMCAAFOHALN.EFBNCCHMFCE;
			FAAIAPONOAI.text = LKDNCKMKIJJ.KFFJLLOPADB();
			DJFNGLGIKCD.sprite = APCFNMEIDEM.CDALNEDOMKA(dataById.KOPEKKOAHAD);
			IANFKFLLLAJ dataById2 = LKPKEOCIFAI.ONDECJDPHJB.GetDataById(dataById.OBMOLPPDAGM);
			if (dataById2 != null)
			{
				AIAAIEDJJII.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/Lobby/MessageBoard", dataById2.IDAHIGJHMAM);
				NJMNEIFLHJH.text = dataById2.PILCIILECJM.EFBNCCHMFCE;
				NBGEINCADMC.color = OGHFECDKBND.JPDCCPKBBJJ(dataById2.CBMKANNKFBB, NBGEINCADMC.color.a);
			}
			AKGHPEDLDOI();
		}
	}

	public IKDKBGFIGDF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(KBHKAEHBHJN).onClick = PEMDLAIGLHL;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = CFHIPHDPNFF;
	}

	public void MHEEICBDOEE()
	{
		HIPMLGIDIMJ = false;
		MHCKECCEIAH.DCCGIKDBLPO(KBHKAEHBHJN).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = null;
	}

	private void AKGHPEDLDOI()
	{
		HIPMLGIDIMJ = false;
		NLFOEKIMBPM.KJKHOEOBEPE(LKDNCKMKIJJ.NDPHLPMEBDI);
	}

	public void MPJLIKCKPBC(Action<long> OBCBPFPFOEO)
	{
		FAPMMFAGJFE = OBCBPFPFOEO;
	}

	private void CFHIPHDPNFF(GameObject ILBHDFODPJI)
	{
		FAPMMFAGJFE?.Invoke(LKDNCKMKIJJ.FJLPDJOIEAI);
	}

	private void PEMDLAIGLHL(GameObject ILBHDFODPJI)
	{
		JMDLJCJJBKG CS_0024_003C_003E8__locals6 = new JMDLJCJJBKG();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (LKDNCKMKIJJ == null || HIPMLGIDIMJ)
		{
			return;
		}
		HIPMLGIDIMJ = true;
		CS_0024_003C_003E8__locals6.favorite = !LKDNCKMKIJJ.NDPHLPMEBDI;
		Singleton<MNHIKANILBN>.Instance.CLBHJNGGAKC(LKDNCKMKIJJ.FJLPDJOIEAI, CS_0024_003C_003E8__locals6.favorite, (int errorCode) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.HIPMLGIDIMJ = false;
			if (errorCode == -1000001)
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.AKGHPEDLDOI();
				PDOCNHDPILG.DBMKKEFBMDF(CS_0024_003C_003E8__locals6.favorite ? HOMJKCMHFCE.OEFJKLGKDEC(802112) : HOMJKCMHFCE.OEFJKLGKDEC(802113));
			}
		});
	}
}
