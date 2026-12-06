using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODFKJFIENLK : LAFHHMMEIFI
{
	private Transform PGEDIBINFDB;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LALKKEHDAJD;

	private UICountdown AEAEMNGPIFA;

	private Component JFNCFPMGOMF;

	private Animator IIELBLPBLKC;

	private Button CLGCPGOHAND;

	private Button MFOACPGPPMN;

	private TextFit EANMNJCIKNF;

	private ScrollListChild JDDFHDLEILD;

	private Image BDOPLJAAOCI;

	private Image IMGGGPHDNJB;

	private Image HHBAEEOPHAI;

	private Image HCFMOAOJPNG;

	private Image DDOHPDJENBG;

	private Image LODJHAIPGIN;

	private Image AIHGJBBBMLG;

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		LALKKEHDAJD.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		EANMNJCIKNF.text = dataById.OMIBMHHMEMM.EFBNCCHMFCE;
		PGEDIBINFDB = MFOACPGPPMN.transform.Find("Root/Trans_RedPoint");
		OJEBPCEDGBL();
		OKCIDFPCPOB();
		NBINKHNOFAH();
		JMIMJLGFKGJ();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (DFENLGALDEA < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260044));
			return;
		}
		PPHGMHJPLOG lCHDHKPOFMB = new PPHGMHJPLOG
		{
			BBADBPKMNDA = FNGJOOCFPDL
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAmoWishLiushihPanel, lCHDHKPOFMB);
	}

	private void JMIMJLGFKGJ()
	{
		uint num = Singleton<BNCAOIBMLMO>.Instance.FIHBBJAHPIM(FNGJOOCFPDL);
		PGEDIBINFDB.EJIOKCJNFOL(num != 0);
		if (num != 0 && PGEDIBINFDB.childCount == 0)
		{
			PGEDIBINFDB.GetComponent<ScrollListChild>()?.GHHMGPGKEBD();
		}
	}

	private void NBINKHNOFAH()
	{
		string text = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(FNGJOOCFPDL).JPAOADCNIAN;
		BDOPLJAAOCI.sprite = APCFNMEIDEM.ELMBHNGLMGJ("Activity/AmoWish/" + text + "/Img_3DAmoWishActivity_Chr1");
		IMGGGPHDNJB.sprite = APCFNMEIDEM.ELMBHNGLMGJ("Activity/AmoWish/" + text + "/Img_3DAmoWishActivity_Chr2");
		HHBAEEOPHAI.sprite = APCFNMEIDEM.ELMBHNGLMGJ("Activity/AmoWish/" + text + "/Img_3DAmoWishActivity_Chr3");
		HCFMOAOJPNG.sprite = APCFNMEIDEM.ELMBHNGLMGJ("Activity/AmoWish/" + text + "/Img_3DAmoWishActivity_Chr4");
		DDOHPDJENBG.sprite = APCFNMEIDEM.ELMBHNGLMGJ("Activity/AmoWish/" + text + "/Img_3DAmoWishActivity_Chr5");
		LODJHAIPGIN.sprite = APCFNMEIDEM.ELMBHNGLMGJ("Activity/AmoWish/" + text + "/Img_3DAmoWishActivity_Chr6");
		if (AIHGJBBBMLG != null)
		{
			AIHGJBBBMLG.sprite = APCFNMEIDEM.ELMBHNGLMGJ("Activity/AmoWish/" + text + "/Img_3DAmoWishActivity_Chr7");
		}
	}

	public void MHEEICBDOEE()
	{
		FFOIIHJFIBC();
	}

	public override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JMIMJLGFKGJ();
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LALKKEHDAJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextAcName");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		JFNCFPMGOMF = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_KVBg");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Info");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		BDOPLJAAOCI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgChr1");
		IMGGGPHDNJB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgChr2");
		HHBAEEOPHAI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgChr3");
		HCFMOAOJPNG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgChr4");
		DDOHPDJENBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgChr5");
		LODJHAIPGIN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgChr6");
		AIHGJBBBMLG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgChr7");
	}

	private void BMHGNAFGLNM(GameObject PJIBLJBPEAO)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JJCPCAMCGPJ.BJHIGAPDGBP);
		MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(260220), dataById.ENJJKNKAPML.EFBNCCHMFCE);
	}

	public ODFKJFIENLK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		FFOIIHJFIBC();
		JDDFHDLEILD.transform.localPosition = Vector3.zero;
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = BMHGNAFGLNM;
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
	}

	private void OKCIDFPCPOB()
	{
		FFOIIHJFIBC();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.DCKHJEPAPOG))
		{
			string[] array = dataById.DCKHJEPAPOG.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				uint iHCHOJFOAAJ = uint.Parse(array[i]);
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(JDDFHDLEILD.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, 0, 0L);
				JHDGFPINPLC.Add(mJHJCPICCOD);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
