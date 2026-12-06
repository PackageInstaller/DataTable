using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NIIMNIIMCAK
{
	private static readonly int[] DLDDHOJIDJM = new int[4] { 70017, 70013, 70014, 70022 };

	private Text CCLNEGHMPOF;

	private UIRichText ENAKGLKIOLA;

	private Text GANGLENLCIJ;

	private Transform DJDFMHJALCB;

	private Text GEEHFFDAFAC;

	private CMNMBFLLOEL DNCKBKMADAG;

	[CompilerGenerated]
	private Transform EIJPCJIILFC__BackingField;

	public Transform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EIJPCJIILFC__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(DGBHFPIMCAC LPKOOABGPFF)
	{
		LJDMKEIMDCM lJDMKEIMDCM = LPKOOABGPFF.GNMPEMELNBJ;
		CCLNEGHMPOF.text = JPKBLHJDOAI.MEKONCAOKFG(lJDMKEIMDCM.NBAIOLMDMDJ);
		DJDFMHJALCB.gameObject.SetActive(LPKOOABGPFF.ECPHDCOPOIK != 0);
		GEEHFFDAFAC.text = ((LPKOOABGPFF.ECPHDCOPOIK == -1) ? "--" : LPKOOABGPFF.ECPHDCOPOIK.ToString());
		string text = "";
		int num = 0;
		if (LPKOOABGPFF.HPMLIOLJFFH == StageSide.Player3)
		{
			num = DLDDHOJIDJM[lJDMKEIMDCM.LFMLCDBAPPE];
			text = lJDMKEIMDCM.GGHKACKJIHA.EFBNCCHMFCE;
		}
		else
		{
			StageSide stageSide = FEIGEFKHBMM.GIDOKNDIBFL(LPKOOABGPFF.HPMLIOLJFFH);
			StageSide stageSide2 = Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
			num = (((stageSide & stageSide2) != stageSide2) ? DLDDHOJIDJM[lJDMKEIMDCM.KGJOHEDLFPN] : DLDDHOJIDJM[lJDMKEIMDCM.HAELFPMPAFO]);
			text = (((stageSide & stageSide2) == stageSide2) ? lJDMKEIMDCM.MFGLAMKGPCN.EFBNCCHMFCE : lJDMKEIMDCM.MFMDFJBNLAE.EFBNCCHMFCE);
		}
		ENAKGLKIOLA.text = FKMFKJHEBJL.HILLBIENGDC(lJDMKEIMDCM.IHCHOJFOAAJ, text, lJDMKEIMDCM.EKLCJLPPFLD);
		ENAKGLKIOLA.EDGMLECEGOB(null, LMIFAPIKJAL: true, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		GANGLENLCIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(num);
	}

	public void FPNPPHIPMGF(bool IDJOLHPECMD, bool GJNONNLBMBE = false, bool HFHBKAIPEHN = true)
	{
		if (DNCKBKMADAG == null)
		{
			DNCKBKMADAG = new CMNMBFLLOEL(MEEDMDMIPFM.gameObject, BNNFHJFCMOF: false);
		}
		if (IDJOLHPECMD)
		{
			DNCKBKMADAG.FJCKNDEFDKB(HFHBKAIPEHN);
		}
		else
		{
			DNCKBKMADAG.AKPGFBCHOBE(GJNONNLBMBE);
		}
	}

	public NIIMNIIMCAK(Transform IIHMKDNGOAA)
	{
		MEEDMDMIPFM = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CCLNEGHMPOF = component.GMBACJEEACH<Text>("mText_Name");
		ENAKGLKIOLA = component.GMBACJEEACH<UIRichText>("mText_Des");
		GANGLENLCIJ = component.GMBACJEEACH<Text>("mText_Type");
		GEEHFFDAFAC = component.GMBACJEEACH<Text>("mText_Round");
		DJDFMHJALCB = component.GMBACJEEACH<Transform>("mTrans_Round");
		IIHMKDNGOAA.gameObject.SetActive(value: false);
	}
}
