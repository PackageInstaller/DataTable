using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EGEDNPEKCND
{
	[CompilerGenerated]
	private sealed class KKAHANLMGAL
	{
		public OLHHEFFNOKP thisMissionCfg;

		public uint showRewardId;

		internal void AHJGIHDPLNG(GameObject o)
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(showRewardId), -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}

		internal void IONALCKIEOG(GameObject o)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(42251u, null, thisMissionCfg.IHCHOJFOAAJ);
		}

		public KKAHANLMGAL()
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

	private uint JDEJBDBHDCH;

	private uint HBCDHIJILEK;

	public const string KPJCAEBPFOE = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_Lock.png";

	public const string KGBJKIFAGHN = "Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTower_Num_{0}.png";

	private ELFHGMIKNKC BPJBPBFODAD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private Image FOBCCEGPHCE;

	private Image PAIPGPCJOIP;

	private Image DIAPNHPGNKD;

	private RectTransform EAAHJHKOGBK;

	private RectTransform MNJDGBIFNBD;

	private Image FONCMLOMEIN;

	private Image FBKJPHGGHNN;

	private Image AMLAOMBLGHE;

	private Image GEJDEBKKECA;

	private Image NLPCBGEDDHF;

	private Image APKEFCKICNF;

	private Image JGAFKHMMGJB;

	private Image ALIDAFPDJBA;

	private RectTransform GHIOOMOPKHC;

	private RectTransform FADLIAOMDFA;

	private Image PECOHJBOCGA;

	private GFButton GGMOOAPGDEF;

	private Image LMOJAIEHJMC;

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint JDOAEINPJFL, uint INBEPFFJIJG, uint KHHIBEFNAGE)
	{
		KKAHANLMGAL CS_0024_003C_003E8__locals17 = new KKAHANLMGAL();
		JDEJBDBHDCH = 0u;
		HBCDHIJILEK = INBEPFFJIJG;
		BHMBNPHKLKN.interactable = true;
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDOAEINPJFL);
		if (dataById == null)
		{
			return;
		}
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(dataById.CIJCPACCDMD.KBPCOLMMOPB());
		if (dataById2 == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals17.thisMissionCfg = EFEPLNMFCBB.BFGEOBCILMO(dataById2.FKFPPADFNOP, INBEPFFJIJG);
		if (CS_0024_003C_003E8__locals17.thisMissionCfg == null)
		{
			return;
		}
		JDEJBDBHDCH = CS_0024_003C_003E8__locals17.thisMissionCfg.IHCHOJFOAAJ;
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject o) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(42251u, null, CS_0024_003C_003E8__locals17.thisMissionCfg.IHCHOJFOAAJ);
		};
		if (Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(JDOAEINPJFL) == null)
		{
			return;
		}
		uint num = Singleton<EFEPLNMFCBB>.Instance.EEBOBBCFABK(JDOAEINPJFL);
		OLHHEFFNOKP dataById3 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num);
		if (dataById3 == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals17.showRewardId = CS_0024_003C_003E8__locals17.thisMissionCfg.IEGOIPBFDCL;
		if (CS_0024_003C_003E8__locals17.showRewardId != 0)
		{
			FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: true);
			GHIOOMOPKHC.KJKHOEOBEPE(INBEPFFJIJG < dataById3.INBEPFFJIJG);
			APCFNMEIDEM.KCDPEBICDPI((int)CS_0024_003C_003E8__locals17.showRewardId, PECOHJBOCGA);
		}
		else
		{
			FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		ButtonEventTriggerListener.GMBACJEEACH(GGMOOAPGDEF).onClick = (GameObject o) =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals17.showRewardId), -1, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		};
		uint num2 = INBEPFFJIJG;
		AMLAOMBLGHE.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTower_Num_{num2 % 10}.png");
		num2 /= 10;
		FBKJPHGGHNN.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTower_Num_{num2 % 10}.png");
		num2 /= 10;
		FONCMLOMEIN.sprite = APCFNMEIDEM.CBCCOEEJCOB($"Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTower_Num_{num2 % 10}.png");
		FONCMLOMEIN.EJIOKCJNFOL(num2 % 10 != 0);
		EFEPLNMFCBB.GMJECEOKGCM cNIAKPFKFJF = (EFEPLNMFCBB.GMJECEOKGCM)CS_0024_003C_003E8__locals17.thisMissionCfg.PMAGEGLADJP;
		if (EFEPLNMFCBB.PNKLPIEPNPL(cNIAKPFKFJF, out var DEMILDDLMBN))
		{
			APKEFCKICNF.color = DEMILDDLMBN;
			NLPCBGEDDHF.color = DEMILDDLMBN;
			JGAFKHMMGJB.color = DEMILDDLMBN;
			GEJDEBKKECA.color = DEMILDDLMBN;
			LMOJAIEHJMC.color = DEMILDDLMBN;
		}
		MNJDGBIFNBD.EJIOKCJNFOL(JMIBAFKJDJF: false);
		BDOHHLOOFPP.ResetTrigger("Normal");
		BDOHHLOOFPP.ResetTrigger("Highlighted");
		uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num4 = (uint)EFEPLNMFCBB.OIDKLDBLBPD(JDOAEINPJFL, CS_0024_003C_003E8__locals17.thisMissionCfg.DLNMMODBIIJ);
		uint num5 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(KHHIBEFNAGE)?.INBEPFFJIJG ?? 0;
		HLEGLIDMKEE(CS_0024_003C_003E8__locals17.thisMissionCfg.DLNMMODBIIJ == num5);
		bool flag = num3 >= num4;
		if (flag && CS_0024_003C_003E8__locals17.thisMissionCfg.DLNMMODBIIJ <= dataById3.DLNMMODBIIJ)
		{
			if (EFEPLNMFCBB.KFIKNGHEECH(cNIAKPFKFJF, out var DEMILDDLMBN2))
			{
				DIAPNHPGNKD.color = DEMILDDLMBN2;
			}
		}
		else
		{
			DIAPNHPGNKD.color = Color.white;
		}
		if (CS_0024_003C_003E8__locals17.thisMissionCfg.DLNMMODBIIJ < dataById3.DLNMMODBIIJ)
		{
			BDOHHLOOFPP.SetInteger("Switch", 2);
			FOBCCEGPHCE.sprite = EFEPLNMFCBB.EKOPNJOADMD(cNIAKPFKFJF, EFEPLNMFCBB.FMHAFFADOIH.Background);
		}
		else if (CS_0024_003C_003E8__locals17.thisMissionCfg.DLNMMODBIIJ == dataById3.DLNMMODBIIJ)
		{
			if (!flag)
			{
				BDOHHLOOFPP.SetInteger("Switch", 0);
				FOBCCEGPHCE.sprite = APCFNMEIDEM.CBCCOEEJCOB("Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_Lock.png");
			}
			else
			{
				BDOHHLOOFPP.SetInteger("Switch", 1);
				FOBCCEGPHCE.sprite = EFEPLNMFCBB.EKOPNJOADMD(cNIAKPFKFJF, EFEPLNMFCBB.FMHAFFADOIH.Background);
				if (MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals17.thisMissionCfg.GPCAEFFCAME))
				{
					MNJDGBIFNBD.EJIOKCJNFOL(JMIBAFKJDJF: false);
				}
				else
				{
					MNJDGBIFNBD.EJIOKCJNFOL(JMIBAFKJDJF: true);
					MNJDGBIFNBD.transform.GetComponent<CanvasGroup>().alpha = 1f;
					ALIDAFPDJBA.sprite = APCFNMEIDEM.CBCCOEEJCOB(CS_0024_003C_003E8__locals17.thisMissionCfg.GPCAEFFCAME);
				}
			}
		}
		else
		{
			BDOHHLOOFPP.SetInteger("Switch", 0);
			FOBCCEGPHCE.sprite = APCFNMEIDEM.CBCCOEEJCOB("Assets/_UI/UIRes/Atlas/EndlessTower/Img_EndlessTowerMain_Lock.png");
		}
		PAIPGPCJOIP.sprite = EFEPLNMFCBB.EKOPNJOADMD(cNIAKPFKFJF, EFEPLNMFCBB.FMHAFFADOIH.HighlightBackground);
		EAAHJHKOGBK.EJIOKCJNFOL(INBEPFFJIJG == 1);
	}

	public uint GCECIOKICMC()
	{
		return JDEJBDBHDCH;
	}

	public EGEDNPEKCND(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void HLEGLIDMKEE(bool JEJHGNMCAML)
	{
		BDOHHLOOFPP.ResetTrigger("Highlighted");
		BDOHHLOOFPP.ResetTrigger("Normal");
		BDOHHLOOFPP.SetTrigger(JEJHGNMCAML ? "Highlighted" : "Normal");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		PAIPGPCJOIP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HLPic");
		DIAPNHPGNKD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HL");
		EAAHJHKOGBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottomDeco");
		MNJDGBIFNBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBoss");
		FONCMLOMEIN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num1");
		FBKJPHGGHNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num2");
		AMLAOMBLGHE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num3");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		NLPCBGEDDHF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Arrow2");
		APKEFCKICNF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Arrow1");
		JGAFKHMMGJB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIconFinish");
		ALIDAFPDJBA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIconBoss");
		GHIOOMOPKHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardGet");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		PECOHJBOCGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RewardIcon");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
	}
}
