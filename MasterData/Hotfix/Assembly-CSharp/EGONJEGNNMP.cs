using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EGONJEGNNMP
{
	[CompilerGenerated]
	private sealed class PDCDDCPHELK
	{
		public Action<uint> onClick;

		public uint weaponId;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(weaponId);
		}

		public PDCDDCPHELK()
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

	public uint EICKOKPLAJM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton MPDJMDIHPFE;

	private Image PIHHNALLFAB;

	private Image DEAACEKKILK;

	private Text DOAJLEEHMAH;

	private RectTransform NIJKCOOEHPG;

	private RectTransform DLKGNKNFGEA;

	private RectTransform PDHBFCALDGD;

	private RectTransform DODAPLABOAF;

	private RectTransform JEPNMGAFHOF;

	private RectTransform IPEOHNBAJBC;

	private RectTransform BOKJIDJEBHI;

	private RectTransform HDNOCBKKKCH;

	private RectTransform NLMHDFBNIDP;

	private Image GBAMFAAOPBD;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void ALGBFHIJPNH(uint EICKOKPLAJM)
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
		bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeaponLevel);
		PDHBFCALDGD.KJKHOEOBEPE(flag);
		DODAPLABOAF.KJKHOEOBEPE(!flag & flag2);
		if (!flag && flag2)
		{
			uint num = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.BMEIDPOBFAE ?? 0;
			JEPNMGAFHOF.KJKHOEOBEPE(num >= 1);
			IPEOHNBAJBC.KJKHOEOBEPE(num >= 2);
			BOKJIDJEBHI.KJKHOEOBEPE(num >= 3);
		}
	}

	private void NHMHHMKIOGN(GDHAKPPDOJN HPAIIEKCBNN)
	{
		uint num = HPAIIEKCBNN?.CMNLKANEFNO ?? 0;
		bool flag = num != 0;
		NLMHDFBNIDP.KJKHOEOBEPE(flag);
		if (!flag || GBAMFAAOPBD == null)
		{
			return;
		}
		MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(num, ignoreEmpty: true);
		int num2;
		string text;
		if (dataById != null)
		{
			num2 = (dataById.IICELMMHJHB ? 1 : 0);
			if (num2 != 0)
			{
				text = "UIRes/Sprites/GeneralUI/Icon_WeaponSkin_Effect";
				goto IL_0059;
			}
		}
		else
		{
			num2 = 0;
		}
		text = "UIRes/Sprites/GeneralUI/Icon_WeaponSkin";
		goto IL_0059;
		IL_0059:
		string oICLNGFHCKK = text;
		GBAMFAAOPBD.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(oICLNGFHCKK));
		TextImgColorList component = GBAMFAAOPBD.GetComponent<TextImgColorList>();
		List<Color> list = ((component != null) ? component.ImageColor : null);
		int num3 = ((num2 != 0) ? 1 : 0);
		if (list != null && num3 < list.Count)
		{
			GBAMFAAOPBD.color = list.get_Item(num3);
		}
	}

	public void PHDHBNPCAKB(bool FMDHHEJLPML)
	{
		MPDJMDIHPFE.interactable = !FMDHHEJLPML;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MPDJMDIHPFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrWeaponItemV3");
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
		NIJKCOOEHPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equiped");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		PDHBFCALDGD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AdvanceGun1");
		DODAPLABOAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStarList");
		JEPNMGAFHOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStar1");
		IPEOHNBAJBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStar2");
		BOKJIDJEBHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStar3");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NLMHDFBNIDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Skin");
		GBAMFAAOPBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkinIcon");
	}

	public EGONJEGNNMP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void JMIMJLGFKGJ()
	{
		uint gLMHFKJLMDP = MHJIIPMGNOD.EOCCLCPLHGG(EICKOKPLAJM);
		HDNOCBKKKCH.KJKHOEOBEPE(MHJIIPMGNOD.KMPBPBKIIOO(EICKOKPLAJM) || MHJIIPMGNOD.PHGDEAIPMMI(EICKOKPLAJM) || MHJIIPMGNOD.CCJIODPFGED(EICKOKPLAJM) || MHJIIPMGNOD.MOAPFFLLMNO(gLMHFKJLMDP, EICKOKPLAJM));
	}

	public void PKBKGFGNFBL(uint EICKOKPLAJM, Action<uint> FAPMMFAGJFE)
	{
		PDCDDCPHELK CS_0024_003C_003E8__locals13 = new PDCDDCPHELK();
		CS_0024_003C_003E8__locals13.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals13.weaponId = EICKOKPLAJM;
		this.EICKOKPLAJM = CS_0024_003C_003E8__locals13.weaponId;
		EJNIMGOPKGL eJNIMGOPKGL = MHJIIPMGNOD.IJPDNGCJAKA(CS_0024_003C_003E8__locals13.weaponId);
		if (eJNIMGOPKGL == null)
		{
			return;
		}
		uint num = MHJIIPMGNOD.EOCCLCPLHGG(CS_0024_003C_003E8__locals13.weaponId);
		if (num != 0)
		{
			this.EICKOKPLAJM = CS_0024_003C_003E8__locals13.weaponId;
			PIHHNALLFAB.sprite = APCFNMEIDEM.DFDJADKKMKI(MHJIIPMGNOD.POGBFONKPDI(CS_0024_003C_003E8__locals13.weaponId));
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals13.weaponId);
			if (dataById != null)
			{
				DOAJLEEHMAH.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			else
			{
				DOAJLEEHMAH.text = eJNIMGOPKGL.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			DEAACEKKILK.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById.LLHOLOLDGHL);
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(CS_0024_003C_003E8__locals13.weaponId);
			ALGBFHIJPNH(CS_0024_003C_003E8__locals13.weaponId);
			bool flag = Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(CS_0024_003C_003E8__locals13.weaponId);
			DLKGNKNFGEA.EJIOKCJNFOL(!flag);
			GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(num);
			bool jMIBAFKJDJF = flag && gDHAKPPDOJN != null && nJEDNGHNLKB != null && gDHAKPPDOJN.HHKIACNNHCK == nJEDNGHNLKB.MEGFONCMLPG;
			NIJKCOOEHPG.EJIOKCJNFOL(jMIBAFKJDJF);
			NHMHHMKIOGN(gDHAKPPDOJN);
			JMIMJLGFKGJ();
			MPDJMDIHPFE.interactable = true;
			MHCKECCEIAH.DCCGIKDBLPO(MPDJMDIHPFE).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals13.onClick?.Invoke(CS_0024_003C_003E8__locals13.weaponId);
			};
		}
	}
}
