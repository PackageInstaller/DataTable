using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AOILNLODMFK : global::ONKMKGKDLOA<HGDICKICMJB>
{
	private uint LNELHJPOFHG;

	private bool KIGKCGHENAJ;

	private List<IFAEABEDNLM> MOLLBAIAKEA = new List<IFAEABEDNLM>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PEKPBCIDFKH;

	private Text JHJIEDLKDNM;

	private Text MFEMFAOLBAF;

	private Text NGHIEICNNPO;

	private Text GDJOOLFCDOP;

	private Text CKDJANEPCKB;

	private Text BCBBPNKNPFE;

	private ScrollListChild FAHNHJHIINI;

	private RectTransform GIHDNDGHMAC;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public AOILNLODMFK(RectTransform IIHMKDNGOAA, uint BBADBPKMNDA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		CEPPPPGCPDB();
	}

	private void CEPPPPGCPDB()
	{
		if (KIGKCGHENAJ)
		{
			return;
		}
		KIGKCGHENAJ = true;
		uint num = BNDNAEHHCIL.KJCDGIMEPEC(LNELHJPOFHG);
		string text = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(num)?.EDIKABMMAOG?.EFBNCCHMFCE ?? "";
		PEKPBCIDFKH.text = text;
		GIHDNDGHMAC.KJKHOEOBEPE(!MFOJJCADFLK.FNGCCMMKDEK(text));
		GIFDFOAIMCE dataById = LKPKEOCIFAI.OCPNIPINBPO.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			ECDKGCALJHN dataById2 = LKPKEOCIFAI.CKKLEAFHALF.GetDataById(item);
			IFAEABEDNLM iFAEABEDNLM = new IFAEABEDNLM(FAHNHJHIINI.GHHMGPGKEBD());
			iFAEABEDNLM.PKBKGFGNFBL(dataById2);
			MOLLBAIAKEA.Add(iFAEABEDNLM);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PEKPBCIDFKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpTitleTitle");
		JHJIEDLKDNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpTitleContent");
		MFEMFAOLBAF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpTextTitle");
		NGHIEICNNPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpTextContent");
		GDJOOLFCDOP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpRewardTitle");
		CKDJANEPCKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TableTitleRanking");
		BCBBPNKNPFE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TableTitleReward");
		FAHNHJHIINI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpReward");
		GIHDNDGHMAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTittle");
	}

	public override void GCOIBHGFMOC()
	{
		foreach (IFAEABEDNLM item in MOLLBAIAKEA)
		{
			item.MHEEICBDOEE();
		}
		MOLLBAIAKEA.Clear();
	}

	public override void OOBMAFNFHCM()
	{
	}

	protected override void MOMDEMJBBCE(bool JPPCPLHNDAK, bool IFBAPAGJAPD)
	{
		OOBMAFNFHCM();
		IIOABMACGMK.KJKHOEOBEPE(IFBAPAGJAPD);
	}
}
