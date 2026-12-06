using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KEJABEAJKLM
{
	private PCLOBKKPDMP NEEBPPIPBBP;

	private readonly List<KeyValuePair<Text, PCLOBKKPDMP>> MOPGIFCNPFI = new List<KeyValuePair<Text, PCLOBKKPDMP>>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EPCMBLPKIEN;

	private Text ALECGJNLLNK;

	private Image GCLAMIDCKEG;

	private Button DCKKOFFKOJA;

	private RectTransform HFGHFMJGDEH;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform OEJJFBBMOGN;

	private Text KIOEOPHNODE;

	private Text PIBJCJNBECP;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	internal void PKBKGFGNFBL(PCLOBKKPDMP DMLAAAJAFLL, bool PCLAMOFNEKH, bool IPIAOBFFPPP, UnityAction OBCBPFPFOEO)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		if (DMLAAAJAFLL == null)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		if (EPCMBLPKIEN != null)
		{
			EPCMBLPKIEN.text = DMLAAAJAFLL.BHPCKKBDJKE ?? string.Empty;
		}
		if (KIOEOPHNODE != null)
		{
			KIOEOPHNODE.text = DMLAAAJAFLL.CBKAMNBKFLA ?? string.Empty;
		}
		OEJJFBBMOGN.KJKHOEOBEPE(!IPIAOBFFPPP & PCLAMOFNEKH);
		if (DCKKOFFKOJA != null)
		{
			DCKKOFFKOJA.onClick.RemoveAllListeners();
			DCKKOFFKOJA.interactable = true;
			if (!IPIAOBFFPPP && OBCBPFPFOEO != null)
			{
				DCKKOFFKOJA.onClick.AddListener(OBCBPFPFOEO);
			}
		}
		JFGDMKINGFK();
	}

	internal void JGDLJNCCNHI()
	{
		FAALMOIFKAC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCKKOFFKOJA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AttributeNum");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
		KIOEOPHNODE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BaseDes");
		PIBJCJNBECP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttributeName");
	}

	private void PGAHIKBNDOJ(Transform IIHMKDNGOAA, PCLOBKKPDMP MBGNAOPMGKG)
	{
		IDIJJABCKBF(MBGNAOPMGKG);
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		Text text = component?.GMBACJEEACH<Text>("mText_Name");
		Text text2 = component?.GMBACJEEACH<Text>("mText_Des");
		if (text != null)
		{
			text.text = MBGNAOPMGKG?.BHPCKKBDJKE + ":" + MBGNAOPMGKG?.KCPECHFCGDA;
			if (MBGNAOPMGKG != null)
			{
				MOPGIFCNPFI.Add(new KeyValuePair<Text, PCLOBKKPDMP>(text, MBGNAOPMGKG));
			}
		}
		if (text2 != null)
		{
			text2.text = MBGNAOPMGKG?.CBKAMNBKFLA ?? string.Empty;
		}
	}

	private static void IDIJJABCKBF(PCLOBKKPDMP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null && AMEBLODDNJB(DMLAAAJAFLL))
		{
			DMLAAAJAFLL.KCPECHFCGDA = PBBHPMGGMMH.CKNGPJBCGJK(DMLAAAJAFLL, (PCLOBKKPDMP row, int attributeId) => AJADJIHCDCN.DCIIIBHIMLG(attributeId));
		}
	}

	private void JFGDMKINGFK()
	{
		IDIJJABCKBF(NEEBPPIPBBP);
		if (ALECGJNLLNK != null)
		{
			ALECGJNLLNK.text = NEEBPPIPBBP.KCPECHFCGDA ?? string.Empty;
		}
		if (PIBJCJNBECP != null)
		{
			PIBJCJNBECP.text = NEEBPPIPBBP.BHPCKKBDJKE + ":" + NEEBPPIPBBP.KCPECHFCGDA;
		}
		if (NEEBPPIPBBP.EEIHHPDOLBF == 202 || NEEBPPIPBBP.EEIHHPDOLBF == 203)
		{
			DGCGFGFLLDL dGCGFGFLLDL = EKMHEBOOBIG.NLBGHMPNNMG(NEEBPPIPBBP.EEIHHPDOLBF == 203);
			string text = (string.IsNullOrEmpty(dGCGFGFLLDL.KBLHIALEANI) ? "0" : dGCGFGFLLDL.KBLHIALEANI);
			ALECGJNLLNK.text = text;
			EPCMBLPKIEN.text = dGCGFGFLLDL.MOLMKCBPIAH;
			PIBJCJNBECP.text = dGCGFGFLLDL.MOLMKCBPIAH + ":" + text;
			KIOEOPHNODE.text = HOMJKCMHFCE.OEFJKLGKDEC((NEEBPPIPBBP.EEIHHPDOLBF == 202) ? 2015011 : 2015012);
		}
	}

	internal void JFOPNOFFOEA(IList<PCLOBKKPDMP> AFNGPMOHCIG)
	{
		MOPGIFCNPFI.Clear();
		FAALMOIFKAC?.PNIJEOPHBEE();
		if (FAALMOIFKAC == null || AFNGPMOHCIG == null)
		{
			return;
		}
		foreach (PCLOBKKPDMP item in AFNGPMOHCIG)
		{
			Transform iIHMKDNGOAA = FAALMOIFKAC.JBJILGPFMHJ();
			PGAHIKBNDOJ(iIHMKDNGOAA, item);
		}
	}

	internal void CHHNILKHJAH()
	{
		FAALMOIFKAC.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	internal void AJAJGCBMDGJ()
	{
		if (NEEBPPIPBBP == null || !AMEBLODDNJB(NEEBPPIPBBP))
		{
			return;
		}
		JFGDMKINGFK();
		foreach (KeyValuePair<Text, PCLOBKKPDMP> item in MOPGIFCNPFI)
		{
			IDIJJABCKBF(item.Value);
			item.Key.text = item.Value.BHPCKKBDJKE + ":" + item.Value.KCPECHFCGDA;
		}
	}

	public KEJABEAJKLM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private static bool AMEBLODDNJB(PCLOBKKPDMP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.DDFILLABJKL != 1)
		{
			return DMLAAAJAFLL.DDFILLABJKL == 2;
		}
		return true;
	}
}
