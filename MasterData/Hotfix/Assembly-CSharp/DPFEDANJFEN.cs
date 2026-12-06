using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DPFEDANJFEN
{
	private Dictionary<EIJDILBKAGF, string> JOIENFAMAJP = new Dictionary<EIJDILBKAGF, string>
	{
		{
			EIJDILBKAGF.InvestigationTypeCollect,
			HOMJKCMHFCE.OEFJKLGKDEC(399499)
		},
		{
			EIJDILBKAGF.InvestigationTypeExploration,
			HOMJKCMHFCE.OEFJKLGKDEC(399500)
		},
		{
			EIJDILBKAGF.InvestigationTypeMapping,
			HOMJKCMHFCE.OEFJKLGKDEC(399501)
		}
	};

	private Dictionary<EIJDILBKAGF, string> JHBCCMLNIML = new Dictionary<EIJDILBKAGF, string>
	{
		{
			EIJDILBKAGF.InvestigationTypeCollect,
			HOMJKCMHFCE.OEFJKLGKDEC(399502)
		},
		{
			EIJDILBKAGF.InvestigationTypeExploration,
			HOMJKCMHFCE.OEFJKLGKDEC(399503)
		},
		{
			EIJDILBKAGF.InvestigationTypeMapping,
			HOMJKCMHFCE.OEFJKLGKDEC(399504)
		}
	};

	private Dictionary<EIJDILBKAGF, string> HKPMIHBEMIL = new Dictionary<EIJDILBKAGF, string>
	{
		{
			EIJDILBKAGF.InvestigationTypeCollect,
			"Icon_GuildWarMainPanel_Popup_Collect"
		},
		{
			EIJDILBKAGF.InvestigationTypeExploration,
			"Icon_GuildWarMainPanel_Popup_Exploration"
		},
		{
			EIJDILBKAGF.InvestigationTypeMapping,
			"Icon_GuildWarMainPanel_Popup_Survey"
		}
	};

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text DCMBJCNLOPN;

	private Image GCLAMIDCKEG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public DPFEDANJFEN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(EIJDILBKAGF HDMAOGAIIBI)
	{
		MDPHBEDHNFI.text = JOIENFAMAJP.get_Item(HDMAOGAIIBI);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.EIPHBBANMOD(HKPMIHBEMIL.get_Item(HDMAOGAIIBI));
		DCMBJCNLOPN.text = JHBCCMLNIML.get_Item(HDMAOGAIIBI);
	}

	public void MHEEICBDOEE()
	{
	}
}
