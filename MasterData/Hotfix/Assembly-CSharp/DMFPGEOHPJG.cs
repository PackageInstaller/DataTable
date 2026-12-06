using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMFPGEOHPJG
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private RectTransform LCJBOPKNICI;

	private Text ODBKPPCJABF;

	private Animation EEDNBGAEAAL;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public void FEFCMDCNIAL(string HJANMMINPGN, string LOFOELMBDBM, string DGHIOOJCBNJ)
	{
		if (!string.IsNullOrEmpty(HJANMMINPGN))
		{
			Sprite sprite = APCFNMEIDEM.EBHDBNMGPPG(HJANMMINPGN);
			GCLAMIDCKEG.sprite = sprite;
		}
		DCLHIBHKHKB.text = LOFOELMBDBM;
		LCJBOPKNICI.gameObject.SetActive(!string.IsNullOrEmpty(DGHIOOJCBNJ));
		if (string.IsNullOrEmpty(DGHIOOJCBNJ))
		{
			LCJBOPKNICI.gameObject.SetActive(value: false);
			return;
		}
		LCJBOPKNICI.gameObject.SetActive(value: true);
		ODBKPPCJABF.text = DGHIOOJCBNJ;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		EEDNBGAEAAL = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation");
	}

	public void EKPALGJNNIE()
	{
		EEDNBGAEAAL?.Play();
	}

	public DMFPGEOHPJG(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
