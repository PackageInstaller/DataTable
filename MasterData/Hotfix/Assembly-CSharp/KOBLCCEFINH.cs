using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KOBLCCEFINH
{
	private Dictionary<EIJDILBKAGF, string> JOIENFAMAJP = new Dictionary<EIJDILBKAGF, string>
	{
		{
			EIJDILBKAGF.InvestigationTypeCollect,
			HOMJKCMHFCE.OEFJKLGKDEC(399156)
		},
		{
			EIJDILBKAGF.InvestigationTypeExploration,
			HOMJKCMHFCE.OEFJKLGKDEC(399157)
		},
		{
			EIJDILBKAGF.InvestigationTypeMapping,
			HOMJKCMHFCE.OEFJKLGKDEC(399158)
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

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	public KOBLCCEFINH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(EIJDILBKAGF HDMAOGAIIBI)
	{
		DCLHIBHKHKB.text = JOIENFAMAJP.get_Item(HDMAOGAIIBI);
		Singleton<DJPFBGFCPHG>.Instance.CDEGEMGMABC.TryGetValue((uint)HDMAOGAIIBI, out var value);
		ALECGJNLLNK.text = string.Format("+{0}%", ((float)(value - 10000) / 100f).ToString("0.#"));
		GCLAMIDCKEG.sprite = APCFNMEIDEM.EIPHBBANMOD(HKPMIHBEMIL.get_Item(HDMAOGAIIBI));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void MHEEICBDOEE()
	{
	}
}
