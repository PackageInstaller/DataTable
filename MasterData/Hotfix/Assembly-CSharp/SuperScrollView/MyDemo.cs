using GF2.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace SuperScrollView;

public class MyDemo : MonoBehaviour
{
	private class OFAIGBHDPMG : global::IEHFMHJIOKH<(GOMAMKBPEDM Msg, int Index)>
	{
		private RectTransform EKCGENGLBAB;

		private RectTransform ELDFGJDDNLF;

		private Image MLECCHPFNLO;

		private TextFit PENJMJLBHOM;

		private Image NGAGMBDLCFI;

		private Image LKFIPLBPIOC;

		private TextFit GBMOPLLKMAI;

		private Image NOACFIDDOII;

		private GFButton KCEICLPDFCD;

		private RectTransform OKLDBLBAHGG;

		private Text AEAEMNGPIFA;

		private RectTransform NGOKHHDOLDC;

		private RectTransform DIHIINOFJHH;

		private GFButton MPICFKCNLFO;

		private Text LAOBMNAJFMH;

		private RectTransform BCGJPMCLDDB;

		private RectTransform BBCBBODPBJP;

		private Text BHDCFDAEKLL;

		private Text BAPLFGPCAJA;

		private Text IHBAKCMOAAM;

		private Text NHJFEMLOBEB;

		private TextFit NDGEFOJJJCN;

		private Text BGILIGCIPCH;

		private Text PPHAFABAKDJ;

		private Text AAFDIABEFHI;

		private Text HKFIDJIJACH;

		private TextFit KGPDPFMGMMP;

		private GFButton FEKLGHEBLID;

		private GFButton LABIICAJFIK;

		private Image EFDLHCPNBDD;

		private Image LDLPADAHLKF;

		private RectTransform AMLEINOCCOG;

		private RectTransform CIPEOHIMKDA;

		private RectTransform MPOPMLCHJBH;

		private RectTransform OAMMGDPPMHL;

		private Image OJJDPPDKJDH;

		private Image DMGEHLLBINJ;

		public override void OOBMAFNFHCM()
		{
			ELDFGJDDNLF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			EKCGENGLBAB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			GOMAMKBPEDM item = JPCDKDEOKMG.Item1;
			int item2 = JPCDKDEOKMG.Item2;
			if (item.MHDKHAHALFJ == 0)
			{
				ELDFGJDDNLF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				NGOKHHDOLDC.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				PENJMJLBHOM.text = item2 + " - " + item.GAKBJLDDCFA;
			}
			else
			{
				EKCGENGLBAB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				DIHIINOFJHH.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				GBMOPLLKMAI.text = item2 + " - " + item.GAKBJLDDCFA;
			}
		}

		public OFAIGBHDPMG(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			EKCGENGLBAB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_OtherPlayer");
			ELDFGJDDNLF = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_PlayerSelf");
			MLECCHPFNLO = componentInChildren.GMBACJEEACH<Image>("mImg_SelfAvatar");
			PENJMJLBHOM = componentInChildren.GMBACJEEACH<TextFit>("mText_SelfContent");
			NGAGMBDLCFI = componentInChildren.GMBACJEEACH<Image>("mImg_SelfEmoji");
			LKFIPLBPIOC = componentInChildren.GMBACJEEACH<Image>("mImg_OtherAvatar");
			GBMOPLLKMAI = componentInChildren.GMBACJEEACH<TextFit>("mText_OtherContent");
			NOACFIDDOII = componentInChildren.GMBACJEEACH<Image>("mImg_OtherEmoji");
			KCEICLPDFCD = componentInChildren.GMBACJEEACH<GFButton>("mBtn_OtherAvatar");
			OKLDBLBAHGG = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Time");
			AEAEMNGPIFA = componentInChildren.GMBACJEEACH<Text>("mText_Time");
			NGOKHHDOLDC = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_SelfContent");
			DIHIINOFJHH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_OtherContent");
			MPICFKCNLFO = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Quote");
			LAOBMNAJFMH = componentInChildren.GMBACJEEACH<Text>("mText_Quote");
			BCGJPMCLDDB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_SelfQuest");
			BBCBBODPBJP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_OtherQuest");
			BHDCFDAEKLL = componentInChildren.GMBACJEEACH<Text>("mText_SelfTitle");
			BAPLFGPCAJA = componentInChildren.GMBACJEEACH<Text>("mText_SelfEnd");
			IHBAKCMOAAM = componentInChildren.GMBACJEEACH<Text>("mText_SelfTime");
			NHJFEMLOBEB = componentInChildren.GMBACJEEACH<Text>("mText_SelfSubtitle");
			NDGEFOJJJCN = componentInChildren.GMBACJEEACH<TextFit>("mText_SelfTeamContent");
			BGILIGCIPCH = componentInChildren.GMBACJEEACH<Text>("mText_OtherTitle");
			PPHAFABAKDJ = componentInChildren.GMBACJEEACH<Text>("mText_OtherEnd");
			AAFDIABEFHI = componentInChildren.GMBACJEEACH<Text>("mText_OtherTime");
			HKFIDJIJACH = componentInChildren.GMBACJEEACH<Text>("mText_OtherSubtitle");
			KGPDPFMGMMP = componentInChildren.GMBACJEEACH<TextFit>("mText_OtherTeamContent");
			FEKLGHEBLID = componentInChildren.GMBACJEEACH<GFButton>("mBtn_SelfTeam");
			LABIICAJFIK = componentInChildren.GMBACJEEACH<GFButton>("mBtn_OtherTeam");
			EFDLHCPNBDD = componentInChildren.GMBACJEEACH<Image>("mImg_SelfLine");
			LDLPADAHLKF = componentInChildren.GMBACJEEACH<Image>("mImg_OtherLine");
			AMLEINOCCOG = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_SelfBPFinish");
			CIPEOHIMKDA = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_OtherBPFinish");
			MPOPMLCHJBH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_SelfBPAccept");
			OAMMGDPPMHL = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_OtherBPAccept");
			OJJDPPDKJDH = componentInChildren.GMBACJEEACH<Image>("mImg_SelfAvatarFrame");
			DMGEHLLBINJ = componentInChildren.GMBACJEEACH<Image>("mImg_OtherAvatarFrame");
			EKCGENGLBAB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
			ELDFGJDDNLF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		}
	}

	[FormerlySerializedAs("mLoopListView")]
	public SuperChatScrollerController controller;

	private Button OODDCKHDNDP;

	private InputField LHDPDKMEHLK;

	private Button LOACCADJNCH;

	private Button NLFNHNDPHME;

	private void KFPHNKPNIPP(LoopListViewItem2ForChat HPPBJHDCLJE)
	{
		HPPBJHDCLJE.DMLAAAJAFLL = new OFAIGBHDPMG(HPPBJHDCLJE.HEBBAPGFALO);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopListViewItem2ForChat HPPBJHDCLJE)
	{
		if (HPPBJHDCLJE.DMLAAAJAFLL is OFAIGBHDPMG oFAIGBHDPMG)
		{
			GOMAMKBPEDM item = ChatMsgDataSourceMgr.GMBACJEEACH.KBJECODFKEC(JFDBEBMJNEE);
			oFAIGBHDPMG.PKBKGFGNFBL((item, JFDBEBMJNEE));
			oFAIGBHDPMG.OOBMAFNFHCM();
		}
	}

	private void NBFPIDJHHGA()
	{
		int result = 0;
		if (int.TryParse(LHDPDKMEHLK.text, out result) && result >= 0)
		{
			controller.NEFJKEMKFAH(result, () =>
			{
			});
		}
	}

	private void Start()
	{
		controller.FNDPOPNPFMI = KFPHNKPNIPP;
		controller.PLPAJEHLGFB = IBKHNIKNMJB;
		OODDCKHDNDP = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToButton").GetComponent<Button>();
		LHDPDKMEHLK = GameObject.Find("ButtonPanel/buttonGroup2/ScrollToInputField").GetComponent<InputField>();
		OODDCKHDNDP.onClick.AddListener(NBFPIDJHHGA);
		LOACCADJNCH = GameObject.Find("ButtonPanel/BackButton").GetComponent<Button>();
		LOACCADJNCH.onClick.AddListener(KEMKJGFDHFA);
		NLFNHNDPHME = GameObject.Find("ButtonPanel/buttonGroup1/AppendButton").GetComponent<Button>();
		controller.FHFAPLPACHG(ChatMsgDataSourceMgr.GMBACJEEACH.HKCELMFCHDO);
		controller.HCGEOCMKBIB();
	}

	private void KEMKJGFDHFA()
	{
		SceneManager.LoadScene("Menu");
	}

	public MyDemo()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
