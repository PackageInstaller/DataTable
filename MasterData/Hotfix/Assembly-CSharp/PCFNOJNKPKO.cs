using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PCFNOJNKPKO
{
	[CompilerGenerated]
	private sealed class AKDEJBJIKIB
	{
		public PBAGCMJFFDJ param;

		internal void ALOKIGGDNPI(int code)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(param);
		}

		public AKDEJBJIKIB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private uint DLAPGBMEGJK;

	private MOODOJDJEEL KCJIIEIBKBJ;

	private PNJFNFMIEAA AGJGCDIDOIH;

	private uint LJMLHMDBEPD;

	private uint NJFMMNAJADC;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCMKGBNOINA;

	private Text MDPHBEDHNFI;

	private Text JNIFLDMOINM;

	private GFButton HHLCCPMCHCB;

	private ScrollListChild OLNKONPOCHL;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private Animation JNOJKBHJDHI;

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject PJIBLJBPEAO)
	{
		EEHHBKIHLFL();
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NJFMMNAJADC = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, DLAPGBMEGJK);
		JNIFLDMOINM.text = HOMJKCMHFCE.OEFJKLGKDEC((NJFMMNAJADC < LJMLHMDBEPD) ? 3300108 : 3300109, KCJIIEIBKBJ.CBKAMNBKFLA.EFBNCCHMFCE, math.min(NJFMMNAJADC, LJMLHMDBEPD), LJMLHMDBEPD);
		AGJGCDIDOIH = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, DLAPGBMEGJK);
		if (AGJGCDIDOIH == PNJFNFMIEAA.NotComplete)
		{
			BPANIINPJPH.gameObject.SetActive(value: true);
			HHLCCPMCHCB.gameObject.SetActive(value: false);
			GMJGMENDLDL.gameObject.SetActive(value: false);
		}
		else if (AGJGCDIDOIH == PNJFNFMIEAA.CanReceive)
		{
			BPANIINPJPH.gameObject.SetActive(value: false);
			HHLCCPMCHCB.gameObject.SetActive(value: true);
			GMJGMENDLDL.gameObject.SetActive(value: false);
		}
		else if (AGJGCDIDOIH == PNJFNFMIEAA.Received)
		{
			BPANIINPJPH.gameObject.SetActive(value: false);
			HHLCCPMCHCB.gameObject.SetActive(value: false);
			GMJGMENDLDL.gameObject.SetActive(value: true);
		}
		else
		{
			Debug.LogError($"Invalid _state:{AGJGCDIDOIH} in UIControlFightScoresQuestItem.Refresh()");
		}
	}

	private void EEHHBKIHLFL()
	{
		AKDEJBJIKIB CS_0024_003C_003E8__locals2 = new AKDEJBJIKIB();
		JNOJKBHJDHI.playAutomatically = true;
		CS_0024_003C_003E8__locals2.param = new PBAGCMJFFDJ(HFFHPEPIKKH);
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, DLAPGBMEGJK, (int code) =>
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(CS_0024_003C_003E8__locals2.param);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCMKGBNOINA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardPoint");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		OLNKONPOCHL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRewardList");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		JNOJKBHJDHI = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_IconFinished");
	}

	public void AGBIEHDPONB(HMPJHAJHCPL BLBAOLKJKLI)
	{
		DLAPGBMEGJK = BLBAOLKJKLI.NCJEBBJBGDG;
		KCJIIEIBKBJ = BLBAOLKJKLI.KMJELMJOPGD;
		LJMLHMDBEPD = KCJIIEIBKBJ.JANBCAGKDBA;
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(KCJIIEIBKBJ.MOLMKCBPIAH);
		DCMKGBNOINA.text = HOMJKCMHFCE.OEFJKLGKDEC(3300107, KCJIIEIBKBJ.ICGIOOANFAI.ToString());
		for (int i = 0; i < OLNKONPOCHL.transform.childCount; i++)
		{
			Object.Destroy(OLNKONPOCHL.transform.GetChild(i).gameObject);
		}
		JHCFGJPMEPJ jHCFGJPMEPJ = KCJIIEIBKBJ.BAAFFGEDLBK;
		for (int j = 0; j < jHCFGJPMEPJ.OMLJOLDNBOE.Count; j++)
		{
			new MJHJCPICCOD(OLNKONPOCHL.GHHMGPGKEBD()).OEFDOBHINHI(jHCFGJPMEPJ.OMLJOLDNBOE[j], (int)jHCFGJPMEPJ.DNKINNAGKKE[j], 0L);
		}
		OOBMAFNFHCM(null);
	}

	private void HFFHPEPIKKH()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.TaskStatusChanged, null, "taskChanged");
	}

	public PCFNOJNKPKO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(HHLCCPMCHCB.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EEHHBKIHLFL();
		};
	}
}
