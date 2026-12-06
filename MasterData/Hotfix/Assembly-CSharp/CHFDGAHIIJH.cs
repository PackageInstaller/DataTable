using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHFDGAHIIJH
{
	private Action<MFPBCEEADJK, int> DALNIJFAHFB;

	private MFPBCEEADJK GHIBHHMOPPN;

	private int JFDBEBMJNEE;

	private uint MHINIHNAKLO;

	private CPCBPKGPFOG NLFDBCOBCIL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text OCDMEKAODLH;

	private Text MDPHBEDHNFI;

	private GFButton BBFJEPOBDCD;

	private RectTransform HCCCMKBBEIF;

	private Text KLHPLJKOFMF;

	private RectTransform LCAHHKANHKL;

	private Image NGKEEPMAKGK;

	private RectTransform OEFCOEKLHDI;

	private Text MIFMKMPOPPC;

	private Image AEONNBLDBLM;

	private Image DPLIACFIFMC;

	private RectTransform CGKOAIFALPC;

	private Image MGMLILIPNKK;

	private Text EAHHOBPCMBE;

	private Text JJIHIPDNMJP;

	private Text KMMOOJKANCD;

	private Text BMEBOJODMOC;

	private GFButton DILCLGDGLPF;

	private Text LLAAMKMDIEP;

	private Image MODEGPBFIEM;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OCDMEKAODLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpTimes");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BBFJEPOBDCD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BattleIndexDailyItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		KLHPLJKOFMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpExtraReward");
		LCAHHKANHKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockedIcon");
		NGKEEPMAKGK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ResourcesTypeIcon");
		OEFCOEKLHDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimes");
		MIFMKMPOPPC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Id");
		AEONNBLDBLM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Logo");
		DPLIACFIFMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_SmallLogo");
		CGKOAIFALPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpExtraReward");
		MGMLILIPNKK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ItemIcon");
		EAHHOBPCMBE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnLockTips");
		JJIHIPDNMJP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpExtraRewardMax");
		KMMOOJKANCD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpTimesMax");
		BMEBOJODMOC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumShow");
		DILCLGDGLPF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpDropup");
		LLAAMKMDIEP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DropupTimes");
		MODEGPBFIEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mText_DropupIcon");
	}

	[CompilerGenerated]
	private void NNGIHBMCFCF(GameObject BPNAMLNEDMJ)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDropUpDialog, new HAFHJLGFFCN
		{
			JOFKANPGNHN = GHIBHHMOPPN.IHCHOJFOAAJ
		});
	}

	private void PHKMMPGAKNC()
	{
		if (DALNIJFAHFB != null)
		{
			DALNIJFAHFB(GHIBHHMOPPN, JFDBEBMJNEE);
		}
	}

	private void EBBLAOMDLIA()
	{
		if (GHIBHHMOPPN == null)
		{
			return;
		}
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = Singleton<MKEEOCNKMMM>.Instance.JGDEDKIMMOI((int)GHIBHHMOPPN.IHCHOJFOAAJ);
		if (num3 != 0)
		{
			num += num3;
			num2 += (uint)Singleton<MKEEOCNKMMM>.Instance.ACHCJLMAABI(GHIBHHMOPPN.IHCHOJFOAAJ);
		}
		if (Singleton<FMGKANMIAHD>.Instance.JGDEDKIMMOI(GHIBHHMOPPN.IHCHOJFOAAJ, out var HIDMHKCBMGC))
		{
			num += (uint)(int)HIDMHKCBMGC;
			num2 += (uint)(int)Singleton<FMGKANMIAHD>.Instance.IOHOOJBNLDO(GHIBHHMOPPN.IHCHOJFOAAJ);
		}
		int hOPNIEACGGL = 100048;
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(hOPNIEACGGL) == 1)
		{
			uint iHCHOJFOAAJ = 9u;
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ);
			if (lDLDDKKCPLH == null)
			{
				return;
			}
			KHLHEMECDPM kHLHEMECDPM = lDLDDKKCPLH.NDNLKANMBJF();
			if (kHLHEMECDPM == null)
			{
				return;
			}
			uint num4 = 70000u;
			BLHDLDCLKNG dataById = LKPKEOCIFAI.AOPFAAMIJOP.GetDataById(num4);
			if (dataById == null)
			{
				return;
			}
			string[] array = kHLHEMECDPM.AGIAEBKPEIM.Substring(0, kHLHEMECDPM.AGIAEBKPEIM.Length - 1).Split(',');
			foreach (uint item in dataById.JOFKANPGNHN)
			{
				if (item != GHIBHHMOPPN.IHCHOJFOAAJ)
				{
					continue;
				}
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					uint iHCHOJFOAAJ2 = uint.Parse(array2[i].Split(':')[0]);
					uint num5 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
					KDPAGOKLCAH kDPAGOKLCAH = Singleton<AccountNetCmdHandler>.Instance.BMCMJCACAKM(iHCHOJFOAAJ2);
					if (kDPAGOKLCAH != null && kDPAGOKLCAH.CDBNNOBMGMK > num5)
					{
						num += dataById.MFBIJCHNECN;
						num2 += (uint)(int)Singleton<FMGKANMIAHD>.Instance.ILDJNFAHIEI(GHIBHHMOPPN.IHCHOJFOAAJ, num4);
					}
				}
			}
		}
		DILCLGDGLPF.gameObject.JMHGAPHAOEO(num != 0 || HIDMHKCBMGC > 0);
		LLAAMKMDIEP.text = num2 + "/" + num;
		string cLPIBAHMDDP = ((num2 != 0) ? "Icon_DropupL" : "Icon_Dropup_GreyL");
		if (!(APCFNMEIDEM.ACHCGHOFJCD(cLPIBAHMDDP) == null))
		{
			MODEGPBFIEM.sprite = APCFNMEIDEM.ACHCGHOFJCD(cLPIBAHMDDP);
		}
	}

	public CHFDGAHIIJH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BBFJEPOBDCD).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			PHKMMPGAKNC();
		};
		MHCKECCEIAH.DCCGIKDBLPO(DILCLGDGLPF).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDropUpDialog, new HAFHJLGFFCN
			{
				JOFKANPGNHN = GHIBHHMOPPN.IHCHOJFOAAJ
			});
		};
	}

	internal void OOBMAFNFHCM()
	{
		if (GHIBHHMOPPN == null)
		{
			return;
		}
		MDPHBEDHNFI.text = GHIBHHMOPPN.LOFOELMBDBM.EFBNCCHMFCE;
		AEONNBLDBLM.sprite = APCFNMEIDEM.JHNAGPKCIKA(GHIBHHMOPPN.HOLIGFLIEDK);
		DPLIACFIFMC.sprite = APCFNMEIDEM.JHNAGPKCIKA(GHIBHHMOPPN.HJANMMINPGN);
		if (JFDBEBMJNEE < 9)
		{
			MIFMKMPOPPC.text = HOMJKCMHFCE.OEFJKLGKDEC(103092, "0" + JFDBEBMJNEE);
		}
		else
		{
			MIFMKMPOPPC.text = HOMJKCMHFCE.OEFJKLGKDEC(103093, JFDBEBMJNEE);
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(GHIBHHMOPPN.AKJFLNJEBCF);
		LCAHHKANHKL.gameObject.JMHGAPHAOEO(!flag);
		if (!flag)
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(GHIBHHMOPPN.AKJFLNJEBCF);
			if (dataById != null)
			{
				string text = MHCKECCEIAH.HIGIFJNJEGD(dataById);
				EAHHOBPCMBE.text = text;
			}
		}
		MGMLILIPNKK.sprite = APCFNMEIDEM.JDOODAFMHIC(GHIBHHMOPPN.MKJLELJJMIJ);
		bool eCACABAAFDJ = Singleton<KILGDGPEMBF>.Instance.IMICCJEIDII(GHIBHHMOPPN.IHCHOJFOAAJ);
		HCCCMKBBEIF.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
		EBBLAOMDLIA();
		MBPAGFMMEDB();
	}

	private void LBPJKPPNHCF()
	{
		MFPBCEEADJK gHIBHHMOPPN = GHIBHHMOPPN;
		COLCDHCDNKK cOLCDHCDNKK = null;
		if (gHIBHHMOPPN.AKEPCIAHMJC != 0)
		{
			cOLCDHCDNKK = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(gHIBHHMOPPN.AKEPCIAHMJC);
		}
		uint value = 0u;
		cOLCDHCDNKK?.LNGFOILBKBF.TryGetValue(gHIBHHMOPPN.CICBJAGANKJ, out value);
		CGKOAIFALPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OEFCOEKLHDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		KMMOOJKANCD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OCDMEKAODLH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		if (GHIBHHMOPPN.IHCHOJFOAAJ == 20)
		{
			OCDMEKAODLH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103002));
		}
		else if (GHIBHHMOPPN.IHCHOJFOAAJ == 21)
		{
			OCDMEKAODLH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103003));
		}
		else if (GHIBHHMOPPN.IHCHOJFOAAJ == 22)
		{
			OCDMEKAODLH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103163));
		}
		else if (GHIBHHMOPPN.IHCHOJFOAAJ == 31)
		{
			OCDMEKAODLH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103162));
		}
		else if (GHIBHHMOPPN.IHCHOJFOAAJ == 41)
		{
			OCDMEKAODLH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103164));
		}
		if (gHIBHHMOPPN.CICBJAGANKJ == 0)
		{
			return;
		}
		CGKOAIFALPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OEFCOEKLHDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		KMMOOJKANCD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(gHIBHHMOPPN.CICBJAGANKJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		string text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		int num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(gHIBHHMOPPN.CICBJAGANKJ, KAFGHMIAFED: true, 0L);
		MapField<uint, KDPAGOKLCAH> mapField = Singleton<AccountNetCmdHandler>.Instance.DBCJFCMEBJG();
		bool flag = false;
		foreach (KeyValuePair<uint, KDPAGOKLCAH> item in mapField)
		{
			if (LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(item.Key).OGHCFDDBOEP.Count > 0)
			{
				flag = true;
			}
		}
		if (flag)
		{
			uint num2 = 0u;
			foreach (KeyValuePair<uint, KDPAGOKLCAH> item2 in mapField)
			{
				if (item2.Value.CDBNNOBMGMK > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					CFGJFMNHKLD dataById2 = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(item2.Key);
					if (dataById2.JCJHFIJDFOB.ContainsKey(gHIBHHMOPPN.CICBJAGANKJ))
					{
						num2 += dataById2.JCJHFIJDFOB[gHIBHHMOPPN.CICBJAGANKJ];
					}
				}
			}
			KMMOOJKANCD.text = text + "<color=#F0AF14>" + num + "</color>/" + value;
		}
		else
		{
			KMMOOJKANCD.text = text + num + "/" + value;
		}
	}

	private void MBPAGFMMEDB()
	{
		OEFCOEKLHDI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		CGKOAIFALPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (MGMNJJLODLN())
		{
			CGKOAIFALPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			KLHPLJKOFMF.text = HOMJKCMHFCE.OEFJKLGKDEC(103161);
			return;
		}
		CPCBPKGPFOG nLFDBCOBCIL = NLFDBCOBCIL;
		COLCDHCDNKK cOLCDHCDNKK = null;
		if (nLFDBCOBCIL.GCANBMFJJIN != 0)
		{
			cOLCDHCDNKK = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(nLFDBCOBCIL.GCANBMFJJIN);
		}
		uint value = 0u;
		if (cOLCDHCDNKK != null && nLFDBCOBCIL.EPKOKPLGNFI != 0)
		{
			cOLCDHCDNKK.LNGFOILBKBF.TryGetValue(nLFDBCOBCIL.EPKOKPLGNFI, out value);
		}
		CGKOAIFALPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		KLHPLJKOFMF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		JJIHIPDNMJP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (GHIBHHMOPPN.IHCHOJFOAAJ == 20)
		{
			KLHPLJKOFMF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103002));
		}
		else if (GHIBHHMOPPN.IHCHOJFOAAJ == 21)
		{
			KLHPLJKOFMF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103003));
		}
		else if (GHIBHHMOPPN.IHCHOJFOAAJ == 22)
		{
			KLHPLJKOFMF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103163));
		}
		else if (GHIBHHMOPPN.IHCHOJFOAAJ == 31)
		{
			KLHPLJKOFMF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103162));
		}
		else if (GHIBHHMOPPN.IHCHOJFOAAJ == 41)
		{
			KLHPLJKOFMF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103161), HOMJKCMHFCE.OEFJKLGKDEC(103164));
		}
		if (nLFDBCOBCIL.EPKOKPLGNFI != 0 && value != 0)
		{
			CGKOAIFALPC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(nLFDBCOBCIL.EPKOKPLGNFI, ignoreEmpty: true);
			if (dataById == null)
			{
				return;
			}
			string text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			int num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(nLFDBCOBCIL.EPKOKPLGNFI, KAFGHMIAFED: true, 0L);
			MapField<uint, KDPAGOKLCAH> mapField = Singleton<AccountNetCmdHandler>.Instance.DBCJFCMEBJG();
			bool flag = false;
			foreach (KeyValuePair<uint, KDPAGOKLCAH> item in mapField)
			{
				if (LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(item.Key).OGHCFDDBOEP.Count > 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				int num2 = 0;
				foreach (KeyValuePair<uint, KDPAGOKLCAH> item2 in mapField)
				{
					if (item2.Value.CDBNNOBMGMK > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
					{
						CFGJFMNHKLD dataById2 = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(item2.Key);
						if (dataById2.JCJHFIJDFOB.ContainsKey(nLFDBCOBCIL.EPKOKPLGNFI))
						{
							num2 += (int)dataById2.JCJHFIJDFOB[nLFDBCOBCIL.EPKOKPLGNFI];
						}
					}
				}
				JJIHIPDNMJP.text = text + "<color=#F0AF14>" + num + "</color>/" + value;
			}
			else
			{
				JJIHIPDNMJP.text = text + num + "/" + value;
			}
			if (num == 0)
			{
				LBPJKPPNHCF();
			}
		}
		else
		{
			LBPJKPPNHCF();
		}
	}

	private bool MGMNJJLODLN()
	{
		if (GHIBHHMOPPN.FBCOBKDKNDG.Count <= 1)
		{
			return false;
		}
		CPCBPKGPFOG dataById = LKPKEOCIFAI.NLLBDMOIFII.GetDataById(GHIBHHMOPPN.FBCOBKDKNDG[0]);
		for (int i = 1; i < GHIBHHMOPPN.FBCOBKDKNDG.Count; i++)
		{
			int num = (int)GHIBHHMOPPN.FBCOBKDKNDG[i];
			if (LKPKEOCIFAI.NLLBDMOIFII.GetDataById(num).EPKOKPLGNFI != dataById.EPKOKPLGNFI)
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject BPNAMLNEDMJ)
	{
		PHKMMPGAKNC();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	internal void PKBKGFGNFBL(MFPBCEEADJK JPJGJLAFKGL, int JFDBEBMJNEE)
	{
		GHIBHHMOPPN = JPJGJLAFKGL;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		MHINIHNAKLO = GHIBHHMOPPN.FBCOBKDKNDG[0];
		NLFDBCOBCIL = LKPKEOCIFAI.NLLBDMOIFII.GetDataById(MHINIHNAKLO);
	}

	internal void KFEHMMKEJLO(Action<MFPBCEEADJK, int> JNAMAKGHMJD)
	{
		DALNIJFAHFB = JNAMAKGHMJD;
	}

	public void MHEEICBDOEE()
	{
		DALNIJFAHFB = null;
		GHIBHHMOPPN = null;
		JFDBEBMJNEE = 0;
	}

	public void IIAPBAMBBHF(string EFBNCCHMFCE)
	{
		BMEBOJODMOC.text = EFBNCCHMFCE;
	}
}
