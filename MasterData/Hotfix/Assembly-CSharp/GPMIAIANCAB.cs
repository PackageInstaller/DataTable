using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPMIAIANCAB
{
	[CompilerGenerated]
	private sealed class PBILHIPKLIE
	{
		public GPMIAIANCAB _003C_003E4__this;

		public uint curGunId;

		public GIIMHGCGMOP gunDevelopTipsData;

		public PBILHIPKLIE()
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

		internal void KGFOJENGCLF(GameObject go)
		{
			_003C_003E4__this.JKHFFKLLIMA(curGunId, gunDevelopTipsData, gunDevelopTipsData.IHCHOJFOAAJ, gunDevelopTipsData.HFECNFHCGGM.ToList());
		}
	}

	private KEPLFFCLLOM IDDEJNGLMKN;

	private List<BPACBECAGDI> GEAAHDPPBJN = new List<BPACBECAGDI>();

	private Action OGCANMHJFCE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text HKBFFCPCLEB;

	private Text LCDACNGIMNA;

	private GFButton PGPGDMDFONA;

	private RectTransform PNGGNMCHILN;

	private RectTransform DAJBNBJHDFK;

	private Text MDPHBEDHNFI;

	private RectTransform BLDJJFDKDJN;

	private ScrollListChild HIDEODJDDIF;

	private ScrollListChild BDADKCHEICL;

	private void JKHFFKLLIMA(uint FBDKOJGOHLN, GIIMHGCGMOP MMJPMPKICOD, uint FIJMMGKMNHF, List<uint> FLMNAEFGKGJ)
	{
		bool activeSelf = BLDJJFDKDJN.gameObject.activeSelf;
		OGCANMHJFCE();
		BLDJJFDKDJN.KJKHOEOBEPE(!activeSelf);
		if (activeSelf)
		{
			List<uint> fLMNAEFGKGJ = new List<uint>();
			Singleton<IPOOJMGOLIE>.Instance.JHBNNFFNLNF(FBDKOJGOHLN, 0u, fLMNAEFGKGJ);
		}
		else
		{
			Singleton<IPOOJMGOLIE>.Instance.JHBNNFFNLNF(FBDKOJGOHLN, FIJMMGKMNHF, FLMNAEFGKGJ);
			PDOCNHDPILG.DBMKKEFBMDF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(251042), MMJPMPKICOD.MDBODCGKMFL.EFBNCCHMFCE));
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1955u, null);
	}

	public GPMIAIANCAB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LDOJHHACOOK(GIIMHGCGMOP MMJPMPKICOD)
	{
		Transform iIHMKDNGOAA = ((BDADKCHEICL.transform.childCount <= 0) ? BDADKCHEICL.GHHMGPGKEBD() : BDADKCHEICL.transform.GetChild(0));
		IDDEJNGLMKN = new KEPLFFCLLOM(iIHMKDNGOAA);
		IDDEJNGLMKN.EGBJFJGCLAB(MMJPMPKICOD);
		MDPHBEDHNFI.text = MMJPMPKICOD.ILOLAMEKBFE.EFBNCCHMFCE;
		HKBFFCPCLEB.text = MMJPMPKICOD.EFMOKHLDPBF.EFBNCCHMFCE;
		PNGGNMCHILN.KJKHOEOBEPE(!string.IsNullOrEmpty(MMJPMPKICOD.EFMOKHLDPBF.EFBNCCHMFCE));
		LCDACNGIMNA.text = MMJPMPKICOD.JNJMJKINAEM.EFBNCCHMFCE;
		DAJBNBJHDFK.KJKHOEOBEPE(!string.IsNullOrEmpty(MMJPMPKICOD.JNJMJKINAEM.EFBNCCHMFCE));
		PGPGDMDFONA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void GNFBPKBGMAC()
	{
		BLDJJFDKDJN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		LCDACNGIMNA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail_1");
		PGPGDMDFONA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Hint");
		PNGGNMCHILN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend1");
		DAJBNBJHDFK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend2");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		HIDEODJDDIF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TalentRecommend");
		BDADKCHEICL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_WeaponRecommend");
	}

	public void BIOACNIEHNH(int OFIODIIEEBC)
	{
		bool flag = OFIODIIEEBC == 140047;
		bool flag2 = OFIODIIEEBC == 140046;
		IDDEJNGLMKN?.AGHHMENBCAK(flag2);
		foreach (BPACBECAGDI item in GEAAHDPPBJN)
		{
			item?.AGHHMENBCAK(flag);
		}
		HIDEODJDDIF.KJKHOEOBEPE(flag);
		BDADKCHEICL.KJKHOEOBEPE(flag2);
	}

	private void AHIJHFNJBPF(uint FBDKOJGOHLN, GIIMHGCGMOP MMJPMPKICOD)
	{
		PBILHIPKLIE CS_0024_003C_003E8__locals10 = new PBILHIPKLIE();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.curGunId = FBDKOJGOHLN;
		CS_0024_003C_003E8__locals10.gunDevelopTipsData = MMJPMPKICOD;
		PGPGDMDFONA.KJKHOEOBEPE(JLDANEKNAAH: true);
		uint num = Singleton<IPOOJMGOLIE>.Instance.IFMHAAACHCJ(CS_0024_003C_003E8__locals10.curGunId);
		BLDJJFDKDJN.KJKHOEOBEPE(num == CS_0024_003C_003E8__locals10.gunDevelopTipsData.IHCHOJFOAAJ);
		MHCKECCEIAH.DCCGIKDBLPO(PGPGDMDFONA.gameObject).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.JKHFFKLLIMA(CS_0024_003C_003E8__locals10.curGunId, CS_0024_003C_003E8__locals10.gunDevelopTipsData, CS_0024_003C_003E8__locals10.gunDevelopTipsData.IHCHOJFOAAJ, CS_0024_003C_003E8__locals10.gunDevelopTipsData.HFECNFHCGGM.ToList());
		};
	}

	public void ALDKOFPDFMP(uint FBDKOJGOHLN, GIIMHGCGMOP MMJPMPKICOD, List<PBABGDFGAPJ> OMEDKIIGANK)
	{
		for (int i = 0; i < MMJPMPKICOD.HFECNFHCGGM.Count; i++)
		{
			Transform iIHMKDNGOAA = ((HIDEODJDDIF.transform.childCount <= i) ? HIDEODJDDIF.GHHMGPGKEBD() : HIDEODJDDIF.transform.GetChild(i));
			BPACBECAGDI bPACBECAGDI = new BPACBECAGDI(iIHMKDNGOAA);
			bPACBECAGDI.GDIIBIAGCBC(MMJPMPKICOD.HFECNFHCGGM[i], OMEDKIIGANK);
			bPACBECAGDI.AGHHMENBCAK(IDJOLHPECMD: true);
			GEAAHDPPBJN.Add(bPACBECAGDI);
		}
		AHIJHFNJBPF(FBDKOJGOHLN, MMJPMPKICOD);
		MDPHBEDHNFI.text = MMJPMPKICOD.ILOLAMEKBFE.EFBNCCHMFCE;
		HKBFFCPCLEB.text = MMJPMPKICOD.EFMOKHLDPBF.EFBNCCHMFCE;
		PNGGNMCHILN.KJKHOEOBEPE(!string.IsNullOrEmpty(MMJPMPKICOD.EFMOKHLDPBF.EFBNCCHMFCE));
		LCDACNGIMNA.text = MMJPMPKICOD.JNJMJKINAEM.EFBNCCHMFCE;
		DAJBNBJHDFK.KJKHOEOBEPE(!string.IsNullOrEmpty(MMJPMPKICOD.JNJMJKINAEM.EFBNCCHMFCE));
	}

	public void MHEEICBDOEE()
	{
		foreach (BPACBECAGDI item in GEAAHDPPBJN)
		{
			item.MHEEICBDOEE();
		}
	}

	public void CEEMAEFHEEG(Action HFGAPPLFBHN)
	{
		OGCANMHJFCE = HFGAPPLFBHN;
	}
}
