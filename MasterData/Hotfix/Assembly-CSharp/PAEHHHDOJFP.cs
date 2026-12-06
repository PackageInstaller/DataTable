using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAEHHHDOJFP
{
	private KOMLADGNAHH JPCDKDEOKMG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DLKGNKNFGEA;

	private Image GBPKIOJKBPO;

	private Text ACHMCPDFFNM;

	private Text HKBFFCPCLEB;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
	}

	public void CJCNLDHHCFA()
	{
		if (JPCDKDEOKMG.AKJFLNJEBCF != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(JPCDKDEOKMG.AKJFLNJEBCF))
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(JPCDKDEOKMG.AKJFLNJEBCF);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
			}
		}
		else if (JPCDKDEOKMG.BJHIGAPDGBP == 1)
		{
			Singleton<DMDCDBLCFBL>.Instance.MELOMFOFOEF((int ret) =>
			{
				if (ret == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrEnterPanelV2);
				}
			});
		}
		else if (JPCDKDEOKMG.BJHIGAPDGBP == 2)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterAtlasPanelV2);
		}
		else if (JPCDKDEOKMG.IHCHOJFOAAJ == 4)
		{
			KBFHKGOLKCE.BMIIKJPJNBL();
		}
		else if (JPCDKDEOKMG.IHCHOJFOAAJ == 5)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeHandbookPanel, new NKINECPCMLK.OIBCJJHAMLC
			{
				KBIJKOGOPAO = true
			});
		}
	}

	[CompilerGenerated]
	private void GBAHAGEINEN(GameObject MDLJCPCEJCM)
	{
		CJCNLDHHCFA();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public PAEHHHDOJFP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(KOMLADGNAHH DMLAAAJAFLL)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		if (DMLAAAJAFLL.AKJFLNJEBCF != 0 && (DMLAAAJAFLL.AKJFLNJEBCF == 0 || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(DMLAAAJAFLL.AKJFLNJEBCF)))
		{
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
		else
		{
			DLKGNKNFGEA.gameObject.SetActive(value: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			CJCNLDHHCFA();
		};
		GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("ArchivesCenter/" + DMLAAAJAFLL.HJANMMINPGN);
		ACHMCPDFFNM.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		HKBFFCPCLEB.text = DMLAAAJAFLL.BFMLOLHOLPC.EFBNCCHMFCE;
		if (DMLAAAJAFLL.BJHIGAPDGBP == 1)
		{
			HDNOCBKKKCH.gameObject.SetActive(Singleton<DMDCDBLCFBL>.Instance.MJLGOJHMLGM() > 0);
		}
		else if (DMLAAAJAFLL.BJHIGAPDGBP == 2)
		{
			HDNOCBKKKCH.gameObject.SetActive(Singleton<DMDCDBLCFBL>.Instance.LEFFGHBDIIE() || Singleton<AccountNetCmdHandler>.Instance.BBMIIFMIFIC() || Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN("Main/Archives/ArchivesCenterAtlas/Archives_FestivalCare"));
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
