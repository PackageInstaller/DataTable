using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEKJMMPFOHH
{
	[CompilerGenerated]
	private sealed class IFJBPDLOPKD
	{
		public BGEEAGJOFJG showAttrSkill;

		public IFJBPDLOPKD()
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

		internal int IONALCKIEOG(uint a, uint b)
		{
			return (int)(showAttrSkill.AGMJEMCAGOH[b] - (int)showAttrSkill.AGMJEMCAGOH[a]);
		}
	}

	private int EINAHBABDDE;

	private JAINEELFHOE FCCAIMEGIKH;

	private List<PDLAMKDDOOC> AHKGNPPKPBO = new List<PDLAMKDDOOC>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image DHAIJNHGOKM;

	private Text IDELPIJMEEI;

	private Text DCLHIBHKHKB;

	private Text BOJBMFKGDHI;

	private Text EJFFECAHOBO;

	private RectTransform CEJBDEADMKN;

	private Image JDKNADPHCCC;

	private Button BPHMLOGBGNI;

	private ScrollListChild OOIPMKOBOMB;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		IDELPIJMEEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tag");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BOJBMFKGDHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvBefore");
		EJFFECAHOBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvNew");
		CEJBDEADMKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgArrow");
		JDKNADPHCCC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LevelChange");
		BPHMLOGBGNI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnDetails");
		OOIPMKOBOMB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpContent");
	}

	public EEKJMMPFOHH(Transform IIHMKDNGOAA, JAINEELFHOE POLLGDCLCJB)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FCCAIMEGIKH = POLLGDCLCJB;
		MHCKECCEIAH.DCCGIKDBLPO(BPHMLOGBGNI).onClick = (GameObject BPHHALPPCME) =>
		{
			FCCAIMEGIKH.EEPGGDIDDBO(EINAHBABDDE);
		};
		for (int num = 1; num <= 6; num++)
		{
			AHKGNPPKPBO.Add(new PDLAMKDDOOC(OOIPMKOBOMB.GHHMGPGKEBD()));
		}
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject BPHHALPPCME)
	{
		FCCAIMEGIKH.EEPGGDIDDBO(EINAHBABDDE);
	}

	public void PKBKGFGNFBL(ALFOOBAFOFO JCCCBANPOMA, ALFOOBAFOFO CMOCFIILKGI, int CBJNDIILHBB)
	{
		EINAHBABDDE = CBJNDIILHBB;
		DHAIJNHGOKM.color = OGHFECDKBND.JPDCCPKBBJJ((CBJNDIILHBB == 1) ? "F0AF16" : "325563");
		GBKBIPFDMCD dataById = LKPKEOCIFAI.FJCLMBEBJCD.GetDataById(CBJNDIILHBB);
		IDELPIJMEEI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.CKDEHPPKOEB);
		IDELPIJMEEI.color = OGHFECDKBND.JPDCCPKBBJJ((CBJNDIILHBB == 1) ? "0F1A1E" : "C9C8CE");
		JGBCBIELGPC jGBCBIELGPC = CMOCFIILKGI.GBAGPFHFPKB(CBJNDIILHBB).INPCDELNIBI();
		AGHHMENBCAK(jGBCBIELGPC != null);
		if (jGBCBIELGPC == null)
		{
			return;
		}
		IFJBPDLOPKD CS_0024_003C_003E8__locals8 = new IFJBPDLOPKD();
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(jGBCBIELGPC.NKJEENJHGMG);
		BGEEAGJOFJG bGEEAGJOFJG = JCCCBANPOMA.HBDKGMAGHGP(CBJNDIILHBB);
		BGEEAGJOFJG bGEEAGJOFJG2 = CMOCFIILKGI.HBDKGMAGHGP(CBJNDIILHBB);
		BOJBMFKGDHI.text = "Lv." + bGEEAGJOFJG.GMKDHNNCNDB;
		int num = bGEEAGJOFJG2.GMKDHNNCNDB.CompareTo(bGEEAGJOFJG.GMKDHNNCNDB);
		CEJBDEADMKN.KJKHOEOBEPE(num != 0);
		EJFFECAHOBO.KJKHOEOBEPE(num != 0);
		JDKNADPHCCC.KJKHOEOBEPE(num != 0);
		Color color = OGHFECDKBND.JPDCCPKBBJJ((num > 0) ? "26BACC" : "FF5E41");
		EJFFECAHOBO.text = "Lv." + bGEEAGJOFJG2.GMKDHNNCNDB;
		EJFFECAHOBO.color = color;
		JDKNADPHCCC.transform.localScale = new Vector3(1f, num, 1f);
		JDKNADPHCCC.color = color;
		CS_0024_003C_003E8__locals8.showAttrSkill = null;
		foreach (uint item in LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(bGEEAGJOFJG2.JNPDINAFDHC).BJHIGAPDGBP)
		{
			BGEEAGJOFJG dataById2 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item);
			if (dataById2.GMKDHNNCNDB == bGEEAGJOFJG2.GMKDHNNCNDB + 1)
			{
				CS_0024_003C_003E8__locals8.showAttrSkill = dataById2;
				break;
			}
		}
		if (CS_0024_003C_003E8__locals8.showAttrSkill == null)
		{
			CS_0024_003C_003E8__locals8.showAttrSkill = bGEEAGJOFJG2;
		}
		foreach (PDLAMKDDOOC item2 in AHKGNPPKPBO)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		int num2 = 0;
		IGPFNNLGMIN.GLKMFILFADO.Clear();
		foreach (KeyValuePair<uint, uint> item3 in CS_0024_003C_003E8__locals8.showAttrSkill.AGMJEMCAGOH)
		{
			if (item3.Value != 0)
			{
				IGPFNNLGMIN.GLKMFILFADO.Add(item3.Key);
			}
		}
		IGPFNNLGMIN.GLKMFILFADO.Sort((uint a, uint b) => (int)(CS_0024_003C_003E8__locals8.showAttrSkill.AGMJEMCAGOH[b] - (int)CS_0024_003C_003E8__locals8.showAttrSkill.AGMJEMCAGOH[a]));
		foreach (uint item4 in IGPFNNLGMIN.GLKMFILFADO)
		{
			PDLAMKDDOOC pDLAMKDDOOC = AHKGNPPKPBO.get_Item(num2);
			pDLAMKDDOOC.AGHHMENBCAK(IDJOLHPECMD: true);
			num2++;
			uint kFFADGEBFCD = item4;
			pDLAMKDDOOC.PKBKGFGNFBL((int)JCCCBANPOMA.JMJGDAGECHD(kFFADGEBFCD), (int)CMOCFIILKGI.JMJGDAGECHD(kFFADGEBFCD), (int)CS_0024_003C_003E8__locals8.showAttrSkill.AGMJEMCAGOH[item4], (int)kFFADGEBFCD, !bGEEAGJOFJG2.AGMJEMCAGOH.ContainsKey(item4) && num > 0);
		}
	}
}
