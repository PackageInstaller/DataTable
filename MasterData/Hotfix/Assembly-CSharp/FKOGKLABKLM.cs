using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKOGKLABKLM
{
	private LuaBindingNew EBPOFLJGDIC;

	public Text HFNPHAELKID;

	public Text ALECGJNLLNK;

	public Text MIFDJNKHAEC;

	public Text PHFCKFEONJG;

	public Text AMFPGGLMNAH;

	public Text APANKFHIIFA;

	public GFButton BJHMPLONKEM;

	public GFButton PKFDNBHHLNA;

	public GFButton OFOPHCKBDBP;

	public GFButton IOHDGICBDMA;

	public ScrollListChild FAALMOIFKAC;

	public SuperGridScrollerController HCJADDNCAFI;

	public Image GBPKIOJKBPO;

	public Image DIFJJGJIGCD;

	public Image DFPALKFMADL;

	public Button MDOKDHOMPNJ;

	public FKOGKLABKLM(Transform KMJIHGABOMM)
	{
		EBPOFLJGDIC = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		APANKFHIIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AddProgress");
		BJHMPLONKEM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnLeave");
		PKFDNBHHLNA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnRestart");
		OFOPHCKBDBP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnContinue");
		IOHDGICBDMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSettlement");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HCJADDNCAFI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTargetList");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DIFJJGJIGCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NewBar");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}
}
