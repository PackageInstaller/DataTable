using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NAGFJJABMAM
{
	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private uint IKFDAONOKLM;

	private bool OHFHIHBNLNP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton GGJIAFPOLGJ;

	private Component ACIABBNCKDJ;

	private Component HCCCMKBBEIF;

	private RectTransform HDNOCBKKKCH;

	private RectTransform BJBMLPGCAHJ;

	private Image DHAIJNHGOKM;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GGJIAFPOLGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_JiangyuPreheatRewardItem");
		ACIABBNCKDJ = EBPOFLJGDIC.GMBACJEEACH<Component>("mObj_Effect");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<Component>("mObj_RedPoint");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BJBMLPGCAHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinished");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint ALGICAGLJKD, uint DNFIFPEJNHB, uint AANMPNGHHHJ)
	{
		DJNFMGONDPM = ALGICAGLJKD;
		KDABBICNPDJ = DNFIFPEJNHB;
		IKFDAONOKLM = AANMPNGHHHJ;
		OHFHIHBNLNP = false;
		LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		MCIHNGKIJOG dataById = LKPKEOCIFAI.MFIHONGNCKB.GetDataById(IKFDAONOKLM);
		if (dataById != null)
		{
			ALECGJNLLNK.text = dataById.PLBJLNMMDCI.ToString();
			bool flag = Singleton<FDBHFFLALCK>.Instance.GDMHBEJLJMF(KDABBICNPDJ, dataById.LLHOLOLDGHL);
			bool flag2 = (Singleton<FDBHFFLALCK>.Instance.OOPABIJHGPA(KDABBICNPDJ)?.OOPCDMFNNIE ?? 0) >= dataById.PLBJLNMMDCI;
			OHFHIHBNLNP = flag2 && !flag;
			HDNOCBKKKCH.gameObject.KLCJCELOAKB(OHFHIHBNLNP);
			BJBMLPGCAHJ.gameObject.KLCJCELOAKB(flag);
		}
	}

	public NAGFJJABMAM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(GGJIAFPOLGJ).onClick = FDLJOFLLPCM;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FDLJOFLLPCM(GameObject PJIBLJBPEAO)
	{
		if (OHFHIHBNLNP)
		{
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			Singleton<FDBHFFLALCK>.Instance.LJFCCMFAJLK(KDABBICNPDJ, IKFDAONOKLM, (int errorCode) =>
			{
				//IL_0002: Invalid comparison between Unknown and I
				//IL_000a: Invalid comparison between Unknown and F4
				if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			});
		}
		else
		{
			MOKEBIKPENB.IEHAKCDEDPA lCHDHKPOFMB = new MOKEBIKPENB.IEHAKCDEDPA(DJNFMGONDPM, KDABBICNPDJ);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemePreheatRewardDialog, lCHDHKPOFMB);
		}
	}
}
