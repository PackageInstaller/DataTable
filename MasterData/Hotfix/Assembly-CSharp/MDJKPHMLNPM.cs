using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MDJKPHMLNPM
{
	private LJJFLDCEHKI DMLAAAJAFLL;

	private long OJPLKLCBKDO;

	private UnityAction KKMNLPGIPCK;

	private UnityAction MOFFPOKBBLI;

	private AJKNCHEJGEA LHOHBODNCDL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GBPKIOJKBPO;

	private RectTransform DLKGNKNFGEA;

	private Text ALECGJNLLNK;

	private RectTransform DFEJNGCDMDK;

	private RectTransform HDNOCBKKKCH;

	private GFButton FFMKONOGMHJ;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	private Animator KNLOEPNJDIK;

	private Text PHNEDPKLJOL;

	private Text EADFINHPAHP;

	[CompilerGenerated]
	private void GANEDFLGDCF()
	{
		KNLOEPNJDIK.SetBool("CD_Rotation", value: true);
		OJPLKLCBKDO = DKPKAKAEJLO.IMEHFOJFKKB.CEEJPGMHBGK();
	}

	public void PKBKGFGNFBL(LJJFLDCEHKI DMLAAAJAFLL)
	{
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		OJPLKLCBKDO = DKPKAKAEJLO.IMEHFOJFKKB.CEEJPGMHBGK();
		PHNEDPKLJOL.text = DMLAAAJAFLL.CLPIBAHMDDP;
		EADFINHPAHP.text = DMLAAAJAFLL.CLPIBAHMDDP;
		DCLHIBHKHKB.text = DMLAAAJAFLL.LOFOELMBDBM.EFBNCCHMFCE;
		GBPKIOJKBPO.sprite = APCFNMEIDEM.AFIPGJBMFPD(DMLAAAJAFLL.HJANMMINPGN);
		HDNOCBKKKCH.gameObject.SetActive(value: false);
		uint num = Singleton<DMDCDBLCFBL>.Instance.NJHBDOOBKEF(DMLAAAJAFLL.IHCHOJFOAAJ);
		int num2 = Singleton<DMDCDBLCFBL>.Instance.OGINNACONFG(DMLAAAJAFLL.IHCHOJFOAAJ);
		ALECGJNLLNK.text = "<color=#f0af14>" + num + "</color>/" + num2;
		if (num >= num2)
		{
			DLKGNKNFGEA.gameObject.SetActive(value: false);
			DFEJNGCDMDK.gameObject.SetActive(value: true);
		}
		else
		{
			DLKGNKNFGEA.gameObject.SetActive(value: true);
			DFEJNGCDMDK.gameObject.SetActive(value: false);
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DMLAAAJAFLL.CICBJAGANKJ);
		if (dataById != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(dataById.IHCHOJFOAAJ);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void NNGIHBMCFCF()
	{
		float num = DKPKAKAEJLO.IMEHFOJFKKB.CEEJPGMHBGK() - OJPLKLCBKDO;
		float num2 = 2000f - num % 2000f;
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num2 / 1000f, (object MDLJCPCEJCM) =>
		{
			KNLOEPNJDIK.SetBool("CD_Rotation_Stop", value: true);
		});
	}

	[CompilerGenerated]
	private void APGCLGALGJA(GameObject MDLJCPCEJCM)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordPanelV2, new object[2] { 2, DMLAAAJAFLL });
	}

	public MDJKPHMLNPM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KKMNLPGIPCK = () =>
		{
			KNLOEPNJDIK.SetBool("CD_Rotation", value: true);
			OJPLKLCBKDO = DKPKAKAEJLO.IMEHFOJFKKB.CEEJPGMHBGK();
		};
		MOFFPOKBBLI = () =>
		{
			float num = DKPKAKAEJLO.IMEHFOJFKKB.CEEJPGMHBGK() - OJPLKLCBKDO;
			float num2 = 2000f - num % 2000f;
			LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num2 / 1000f, (object MDLJCPCEJCM) =>
			{
				KNLOEPNJDIK.SetBool("CD_Rotation_Stop", value: true);
			});
		};
		FFMKONOGMHJ.KNAIEHMMJBM.AddListener(KKMNLPGIPCK);
		FFMKONOGMHJ.JMEGNLBOCJG.AddListener(MOFFPOKBBLI);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterRecordPanelV2, new object[2] { 2, DMLAAAJAFLL });
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DFEJNGCDMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Center");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PHNEDPKLJOL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TopNum");
		EADFINHPAHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MidNum");
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			FFMKONOGMHJ.KNAIEHMMJBM.RemoveListener(KKMNLPGIPCK);
			FFMKONOGMHJ.JMEGNLBOCJG.RemoveListener(MOFFPOKBBLI);
			if (LHOHBODNCDL != null)
			{
				LHOHBODNCDL.OFCHJEBIIKP();
				LHOHBODNCDL = null;
			}
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	[CompilerGenerated]
	private void EOIHBJEAKEL(object MDLJCPCEJCM)
	{
		KNLOEPNJDIK.SetBool("CD_Rotation_Stop", value: true);
	}
}
