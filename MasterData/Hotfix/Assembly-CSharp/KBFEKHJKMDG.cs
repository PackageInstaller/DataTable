using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBFEKHJKMDG
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MOOENHIBAMB
	{
		public KBFEKHJKMDG _003C_003E4__this;

		public int index;

		public uint clickIndex;

		public EOICOPLMKAL guncmdData;

		public KHPOCEKMDHI tarItem;
	}

	private List<KHPOCEKMDHI> KPNMPENKPAE = new List<KHPOCEKMDHI>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BGNCOCHMKDA;

	private RectTransform GNFHEGJOLAO;

	private Text EFPFMFCCGGF;

	private RectTransform GKIKCOIODJO;

	private RectTransform OOMFNDCEKIO;

	private RectTransform HFGHFMJGDEH;

	private RectTransform NFKIDPLLFGA;

	private Text MOEDAPCIJMG;

	private Text BENCIODCELI;

	private ScrollListChild FAALMOIFKAC;

	[CompilerGenerated]
	private void KAEMKHGGGCN(List<uint> JPFCMHEDDEJ, bool KMGFAAFKHKG, ref MOOENHIBAMB P_2)
	{
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			if (JPFCMHEDDEJ.get_Item(i) != 0)
			{
				if (KPNMPENKPAE.Count <= P_2.index)
				{
					KPNMPENKPAE.Add(new KHPOCEKMDHI(FAALMOIFKAC.GHHMGPGKEBD()));
				}
				KPNMPENKPAE.get_Item(P_2.index).AGHHMENBCAK(IDJOLHPECMD: true);
				KPNMPENKPAE.get_Item(P_2.index).PKBKGFGNFBL(JPFCMHEDDEJ.get_Item(i), P_2.clickIndex == i, P_2.guncmdData, KMGFAAFKHKG && IPOOJMGOLIE.BJDADCIAGOI(JPFCMHEDDEJ.get_Item(i), (uint)P_2.guncmdData.CMJCEJMNODO));
				if (P_2.clickIndex == i)
				{
					P_2.tarItem = KPNMPENKPAE.get_Item(P_2.index);
				}
				P_2.index++;
			}
		}
	}

	public void PKBKGFGNFBL(EOICOPLMKAL ANLDKKKCABK, uint IGPMDCMDFFH)
	{
		MOOENHIBAMB mOOENHIBAMB = default;
		mOOENHIBAMB._003C_003E4__this = this;
		mOOENHIBAMB.clickIndex = IGPMDCMDFFH;
		mOOENHIBAMB.guncmdData = ANLDKKKCABK;
		CEAEFDODDFO dHANAGEHHOM = mOOENHIBAMB.guncmdData.DHANAGEHHOM;
		uint num;
		if (dHANAGEHHOM.LBPJFICJPJO == MEIMFDABNLB.Preset)
		{
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(dHANAGEHHOM.BJHIGAPDGBP);
			num = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(dataById.PLGPDIPMBIF).HDHGKOEDENH).OOOMLDFDAFD;
		}
		else
		{
			num = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(dHANAGEHHOM.BJHIGAPDGBP).HDHGKOEDENH).OOOMLDFDAFD;
		}
		GCBPHKHPKBE dataById2 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(num);
		EFPFMFCCGGF.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		BENCIODCELI.text = dataById2.JNKJGPLPKNN.EFBNCCHMFCE;
		RepeatedField<uint> repeatedField = dHANAGEHHOM.FMJKKLNJBLA;
		if (repeatedField.Count <= 0)
		{
			repeatedField = new RepeatedField<uint> { 0u };
		}
		RepeatedField<uint> repeatedField2 = dHANAGEHHOM.NEBNEDNGIJN;
		if (repeatedField2.Count <= 0)
		{
			repeatedField2 = new RepeatedField<uint> { 0u };
		}
		List<uint> jPFCMHEDDEJ = dHANAGEHHOM.IPBAKPFEIOL.Concat(repeatedField).ToList();
		foreach (KHPOCEKMDHI item in KPNMPENKPAE)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		mOOENHIBAMB.index = 0;
		mOOENHIBAMB.tarItem = null;
		KAEMKHGGGCN(jPFCMHEDDEJ, false, ref mOOENHIBAMB);
		KAEMKHGGGCN(repeatedField2.ToList(), true, ref mOOENHIBAMB);
		List<uint> list = new List<uint>();
		foreach (uint item2 in dHANAGEHHOM.FIBMEDLEBAH)
		{
			if (item2 != 0)
			{
				NDODIDCKCDK dataById3 = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(item2);
				if (dataById3 != null && dataById3.KJIHEGPIOPH != 4)
				{
					list.Add(item2);
				}
			}
		}
		KAEMKHGGGCN(list, false, ref mOOENHIBAMB);
		NFKIDPLLFGA.gameObject.SetActive(mOOENHIBAMB.index == 0);
		if (mOOENHIBAMB.tarItem != null)
		{
			RectTransform component = mOOENHIBAMB.tarItem.IIOABMACGMK.GetComponent<RectTransform>();
			float y = Mathf.Max(14f - component.anchoredPosition.y - 406f + component.sizeDelta.y, 0f);
			FAALMOIFKAC.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, y);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BGNCOCHMKDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrTalentDescription");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
		EFPFMFCCGGF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_firstName");
		GKIKCOIODJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkillInfo");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	public KBFEKHJKMDG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}
}
