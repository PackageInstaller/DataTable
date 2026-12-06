using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COHKDBEIIOP
{
	[CompilerGenerated]
	private sealed class GKLLNIOAJLO
	{
		public Action<MHJIIPMGNOD.JEAMNEOFEDK, COHKDBEIIOP> clickWeaponCallback;

		public NJEDNGHNLKB currentWeapon;

		public GDHAKPPDOJN info;

		public int weaponIndex;

		public COHKDBEIIOP _003C_003E4__this;

		public GKLLNIOAJLO()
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

		internal void EGDEBFPACOD(GameObject o)
		{
			clickWeaponCallback?.Invoke(new MHJIIPMGNOD.JEAMNEOFEDK
			{
				BBIPLPPPFFN = currentWeapon,
				MHKODMDMAPH = HJIDLMLOJGF.Weapon,
				OMPKIALFHKL = info.OMPKIALFHKL,
				DMPHBCMIKDG = weaponIndex
			}, _003C_003E4__this);
		}
	}

	[CompilerGenerated]
	private ulong CBFMGDFICKJ__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton DPHBNEMPNOC;

	private Image PIHHNALLFAB;

	private Image GNFGNIFLLDD;

	private Image BMIFFOHEMKA;

	private Text GCDGLCMACHP;

	private RectTransform EAKMIDEBFMN;

	private Image DFKGDBCBFBH;

	private Image KNEPLADMJJJ;

	private Image JFKBBCKJPND;

	private RectTransform CNEGMEEDHDC;

	private Image FEDBMNCILAF;

	private RectTransform HABOABEPCHI;

	private RectTransform EIALGGBGIHH;

	private RectTransform CHJEAOGDJPG;

	private RectTransform FJPJFPHCHBD;

	public ulong ALPBFMIOKNP
	{
		[CompilerGenerated]
		get
		{
			return CBFMGDFICKJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CBFMGDFICKJ__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(GDHAKPPDOJN CBJNHMPKKCN, int HLHBEDGOJFC, Action<MHJIIPMGNOD.JEAMNEOFEDK, COHKDBEIIOP> ALFDBHLGEPB)
	{
		NJEDNGHNLKB mINDPGAINJK = null;
		if (CBJNHMPKKCN?.ACIDBBLGGGK != null && HLHBEDGOJFC >= 0 && HLHBEDGOJFC < CBJNHMPKKCN.ACIDBBLGGGK.Count)
		{
			mINDPGAINJK = CBJNHMPKKCN.ACIDBBLGGGK[HLHBEDGOJFC];
		}
		OJKBDANOAGH(CBJNHMPKKCN, mINDPGAINJK, HLHBEDGOJFC, ALFDBHLGEPB);
	}

	public void KIMIMNKIKJF(bool DNICENLELLB)
	{
		HABOABEPCHI.KJKHOEOBEPE(DNICENLELLB);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CNFFJKJFNIN(bool HKFCBABODJJ)
	{
		FEDBMNCILAF.KJKHOEOBEPE(HKFCBABODJJ);
	}

	public COHKDBEIIOP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DPHBNEMPNOC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SelectWeapon");
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		GNFGNIFLLDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Color");
		BMIFFOHEMKA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DollHead");
		GCDGLCMACHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BulletNum");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		DFKGDBCBFBH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DurabilityMax");
		KNEPLADMJJJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DurabilityCurrentMax");
		JFKBBCKJPND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DurabilityCurrent");
		CNEGMEEDHDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAmmo");
		FEDBMNCILAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgSel");
		HABOABEPCHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSelMultiple");
		EIALGGBGIHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Condition");
		CHJEAOGDJPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAdvanceGun");
		FJPJFPHCHBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBroken");
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(GDHAKPPDOJN CBJNHMPKKCN, Action<MHJIIPMGNOD.JEAMNEOFEDK, COHKDBEIIOP> ALFDBHLGEPB)
	{
		int JFDBEBMJNEE = 0;
		NJEDNGHNLKB mINDPGAINJK = ((CBJNHMPKKCN == null) ? null : Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(CBJNHMPKKCN.OMPKIALFHKL, out JFDBEBMJNEE));
		OJKBDANOAGH(CBJNHMPKKCN, mINDPGAINJK, JFDBEBMJNEE, ALFDBHLGEPB);
	}

	private void OJKBDANOAGH(GDHAKPPDOJN CBJNHMPKKCN, NJEDNGHNLKB MINDPGAINJK, int HLHBEDGOJFC, Action<MHJIIPMGNOD.JEAMNEOFEDK, COHKDBEIIOP> ALFDBHLGEPB)
	{
		GKLLNIOAJLO CS_0024_003C_003E8__locals26 = new GKLLNIOAJLO();
		CS_0024_003C_003E8__locals26.clickWeaponCallback = ALFDBHLGEPB;
		CS_0024_003C_003E8__locals26.currentWeapon = MINDPGAINJK;
		CS_0024_003C_003E8__locals26.info = CBJNHMPKKCN;
		CS_0024_003C_003E8__locals26.weaponIndex = HLHBEDGOJFC;
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		ALPBFMIOKNP = 0uL;
		KIMIMNKIKJF(DNICENLELLB: false);
		CNFFJKJFNIN(HKFCBABODJJ: false);
		FJPJFPHCHBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (CS_0024_003C_003E8__locals26.info == null || CS_0024_003C_003E8__locals26.currentWeapon == null || CS_0024_003C_003E8__locals26.currentWeapon.PEHCALJNMGF == null)
		{
			CHJEAOGDJPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			LoggerHelper.Error("当前人形没有装备武器，武器维修界面不应该显示");
			return;
		}
		ALPBFMIOKNP = CS_0024_003C_003E8__locals26.currentWeapon.MEGFONCMLPG;
		CHJEAOGDJPG.KJKHOEOBEPE(Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(CS_0024_003C_003E8__locals26.currentWeapon.LPPNHNIELOA));
		if (MHJIIPMGNOD.IJPDNGCJAKA(CS_0024_003C_003E8__locals26.currentWeapon.LPPNHNIELOA) == null)
		{
			LoggerHelper.Error($"武器配置表中没有id为{CS_0024_003C_003E8__locals26.currentWeapon.LPPNHNIELOA}的武器数据，武器维修界面不应该显示");
			return;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(CS_0024_003C_003E8__locals26.currentWeapon.LPPNHNIELOA);
		if (dataById == null)
		{
			LoggerHelper.Error($"武器配置表中没有id为{CS_0024_003C_003E8__locals26.currentWeapon.LPPNHNIELOA}的武器数据，武器维修界面不应该显示");
			return;
		}
		CNEGMEEDHDC.EJIOKCJNFOL(JMIBAFKJDJF: false);
		PIHHNALLFAB.sprite = APCFNMEIDEM.LHBOAKNAHIG(MHJIIPMGNOD.POGBFONKPDI(CS_0024_003C_003E8__locals26.currentWeapon.LPPNHNIELOA));
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals26.currentWeapon.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById2 != null)
		{
			GNFGNIFLLDD.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById2.LLHOLOLDGHL);
		}
		BMIFFOHEMKA.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(CS_0024_003C_003E8__locals26.info.OMPKIALFHKL));
		uint num = Singleton<LOFJLNJOJHC>.Instance.EGJIMMJDCPM();
		EAKMIDEBFMN.EJIOKCJNFOL(num == CS_0024_003C_003E8__locals26.info.OMPKIALFHKL);
		MHCKECCEIAH.DCCGIKDBLPO(DPHBNEMPNOC).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals26.clickWeaponCallback?.Invoke(new MHJIIPMGNOD.JEAMNEOFEDK
			{
				BBIPLPPPFFN = CS_0024_003C_003E8__locals26.currentWeapon,
				MHKODMDMAPH = HJIDLMLOJGF.Weapon,
				OMPKIALFHKL = CS_0024_003C_003E8__locals26.info.OMPKIALFHKL,
				DMPHBCMIKDG = CS_0024_003C_003E8__locals26.weaponIndex
			}, CS_0024_003C_003E8__locals26._003C_003E4__this);
		};
		if (dataById.GFEEDLACBNG != 0 && CS_0024_003C_003E8__locals26.currentWeapon.PEHCALJNMGF != null)
		{
			EIALGGBGIHH.KJKHOEOBEPE(JLDANEKNAAH: true);
			int num2 = CS_0024_003C_003E8__locals26.currentWeapon.PEHCALJNMGF.FGJNLDPGLHB;
			int num3 = CS_0024_003C_003E8__locals26.currentWeapon.PEHCALJNMGF.ODKBLGEPPDD;
			JFKBBCKJPND.fillAmount = (float)num2 / (float)dataById.GFEEDLACBNG;
			KNEPLADMJJJ.fillAmount = (float)num3 / (float)dataById.GFEEDLACBNG;
			int num4 = (int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG);
			FJPJFPHCHBD.KJKHOEOBEPE(num4 <= 0);
		}
	}
}
