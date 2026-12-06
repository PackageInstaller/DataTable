using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DEMNJMMKBOL
{
	private MKKFBLBNOOI LDCPNIMIOBP;

	private uint BDMBKCCDENA;

	private JBBELMPDNEK FIOKPPBLCEN;

	private RepeatedField<uint> DOJFFHFKHMA;

	private DIOOFOPGADF AGJGCDIDOIH;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton JCIEGIKBALK;

	private RectTransform HDNOCBKKKCH;

	private Animator KNLOEPNJDIK;

	private Animation PMMEILIBOMP;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		JCIEGIKBALK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ControlFightScoresQuestRewardItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PMMEILIBOMP = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Trans_Finished");
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject PJIBLJBPEAO)
	{
		FDLJOFLLPCM();
	}

	public DEMNJMMKBOL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(JCIEGIKBALK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FDLJOFLLPCM();
		};
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGBIEHDPONB(OEJNNDOLAMF BLBAOLKJKLI)
	{
		LDCPNIMIOBP = BLBAOLKJKLI.BFBOANGGIMC;
		BDMBKCCDENA = BLBAOLKJKLI.AIBKBCOCBHJ;
		FIOKPPBLCEN = BLBAOLKJKLI.GGPLDOMPEAJ;
		DOJFFHFKHMA = BLBAOLKJKLI.PLPJCFCGJME;
		OOBMAFNFHCM(null);
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(LDCPNIMIOBP.BJHIGAPDGBP).JNMBCMFDCOD < FIOKPPBLCEN.FMGBEOFMIDM)
		{
			AGJGCDIDOIH = DIOOFOPGADF.NotComplete;
			KNLOEPNJDIK.SetInteger("Switch", 0);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
		else
		{
			AGJGCDIDOIH = Singleton<JIOGEJPBIEP>.Instance.MEJECKHFAJK(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ControlFight, BDMBKCCDENA);
			if (AGJGCDIDOIH == DIOOFOPGADF.Received)
			{
				KNLOEPNJDIK.SetInteger("Switch", 2);
				HDNOCBKKKCH.gameObject.SetActive(value: false);
			}
			else
			{
				AGJGCDIDOIH = DIOOFOPGADF.CanReceive;
				KNLOEPNJDIK.SetInteger("Switch", 1);
				HDNOCBKKKCH.gameObject.SetActive(value: true);
			}
		}
		ALECGJNLLNK.text = FIOKPPBLCEN.FMGBEOFMIDM.ToString();
	}

	private void FDLJOFLLPCM()
	{
		if (AGJGCDIDOIH == DIOOFOPGADF.CanReceive)
		{
			PMMEILIBOMP.playAutomatically = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(GHJFOOCMCDJ.RewardItemClick, null, null);
		}
		else
		{
			LOKJCGHMLCP lCHDHKPOFMB = new LOKJCGHMLCP(LDCPNIMIOBP, DOJFFHFKHMA);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlFightScoresRewardlDialog, lCHDHKPOFMB);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
