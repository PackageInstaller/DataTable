using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JALFHFEEPBJ : LAFHHMMEIFI
{
	private List<HMBLEAGLEFP> NMADCNHILHG = new List<HMBLEAGLEFP>();

	private AJKNCHEJGEA EFAIGMCHBIF;

	private bool MBDNBIGMALI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private ScrollListChild MLFEFOEBGHP;

	private ScrollRect JANNAICKDJP;

	private Image GBPKIOJKBPO;

	private Image DHAIJNHGOKM;

	private Image OIIBGJOGPKD;

	private Text KBADMONMIGD;

	private Text ALECGJNLLNK;

	private RectTransform CFHHCJPAGIG;

	private Text CODCJAHHAHH;

	private Button CLGCPGOHAND;

	private Text ODBKPPCJABF;

	private Button JIPGMNKEEDN;

	private RectTransform HFGHFMJGDEH;

	private RectTransform GOCCGKIDBLE;

	private GFGridLayoutGroup GNALLDOEICN;

	private RectTransform OPIAMCINHNL;

	public override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
	}

	private void EJHNCJPEFLN(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JDMIMBJNLIC>.Instance.OPMLAMAJBIF(FNGJOOCFPDL))
		{
			if (Singleton<JDMIMBJNLIC>.Instance.EAGFAKDGFOP(FNGJOOCFPDL).Count <= 0)
			{
				return;
			}
			Singleton<JDMIMBJNLIC>.Instance.NMHJPJGHAMH(FNGJOOCFPDL, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					COBIKCCDJCC();
					BBAHFHJFANH();
				}
			});
			return;
		}
		LKPKEOCIFAI.NMFNAFAPICH.GetDataById(30L).JDCBMGGIFPE(out var CHELPAKEKJD, out var _);
		int num = DKPKAKAEJLO.IMEHFOJFKKB.IMPDMOFAAAH(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), DFENLGALDEA, CHELPAKEKJD);
		int num2 = (int)Singleton<JDMIMBJNLIC>.Instance.ABIIAIHJPNL(FNGJOOCFPDL);
		int num3 = (int)Singleton<JDMIMBJNLIC>.Instance.AHGGPNEPCHM(FNGJOOCFPDL);
		LoggerHelper.Info($"actID {FNGJOOCFPDL} curCheckInDay {num3} maxNeedDay {num2} leftDay {num}");
		if (num + num3 >= num2)
		{
			JCMDFNOKPAA(null);
			return;
		}
		LoggerHelper.Info("open confirm message box");
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(260407), JCMDFNOKPAA);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		KBADMONMIGD.text = HOMJKCMHFCE.OEFJKLGKDEC(260403);
		ALECGJNLLNK.text = Singleton<JDMIMBJNLIC>.Instance.AHGGPNEPCHM(FNGJOOCFPDL).ToString();
		CFHHCJPAGIG.KJKHOEOBEPE(JLDANEKNAAH: true);
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = BMHGNAFGLNM;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		PMDGIFBOCHE dataById2 = LKPKEOCIFAI.EPEPOLLKOHG.GetDataById(FNGJOOCFPDL);
		ODBKPPCJABF.text = dataById2.GCDNAFAMKIJ.EFBNCCHMFCE;
		FOHIPPGHNPE();
		COBIKCCDJCC();
		BBAHFHJFANH();
	}

	private void JIENBHIFLOE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MBDNBIGMALI = true;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MLFEFOEBGHP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_RewardList");
		JANNAICKDJP = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Reward");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		OIIBGJOGPKD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DownLine");
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CFHHCJPAGIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Detail");
		CODCJAHHAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_1");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		JIPGMNKEEDN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Get");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		GOCCGKIDBLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTips");
		GNALLDOEICN = EBPOFLJGDIC.GMBACJEEACH<GFGridLayoutGroup>("mGFGridLayoutGroup_Content");
		OPIAMCINHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Viewport");
	}

	private void FOHIPPGHNPE()
	{
		if (EFAIGMCHBIF != null)
		{
			EFAIGMCHBIF.OFCHJEBIIKP();
			EFAIGMCHBIF = null;
		}
		if (!Singleton<JDMIMBJNLIC>.Instance.OPMLAMAJBIF(FNGJOOCFPDL))
		{
			return;
		}
		if (MBDNBIGMALI)
		{
			MBDNBIGMALI = false;
			return;
		}
		EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object PJIBLJBPEAO) =>
		{
			float num = GNALLDOEICN.spacing.x + GNALLDOEICN.cellSize.x;
			float num2 = 0f;
			uint num3 = Singleton<JDMIMBJNLIC>.Instance.FFMEDEIAHCD(FNGJOOCFPDL);
			if (num3 != 0)
			{
				num2 = num * (float)(num3 - 1);
				Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
				anchoredPosition.x -= num2;
				HFGHFMJGDEH.anchoredPosition = anchoredPosition;
			}
		});
	}

	private void HEADGKOJPDP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.PGLIFEADPLM != null && (uint)IHIJNGMLPPK.PGLIFEADPLM == FNGJOOCFPDL)
		{
			COBIKCCDJCC();
			BBAHFHJFANH();
		}
	}

	public JALFHFEEPBJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		Singleton<MessageSystemEx>.Instance.AddListener(41900u, CBCLEGAEAOJ);
		Singleton<MessageSystemEx>.Instance.AddListener(41901u, HEADGKOJPDP);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
		MBDNBIGMALI = false;
	}

	public override void CBNHIAGIGNK()
	{
	}

	[CompilerGenerated]
	private void HNAACLGNCHM(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			COBIKCCDJCC();
			BBAHFHJFANH();
		}
	}

	private void JCMDFNOKPAA(object BLBAOLKJKLI)
	{
		PMDGIFBOCHE dataById = LKPKEOCIFAI.EPEPOLLKOHG.GetDataById(FNGJOOCFPDL);
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById.NGLFBDAEJCB);
		if (lDLDDKKCPLH == null)
		{
			LoggerHelper.Error($"actid {FNGJOOCFPDL} storeid {dataById.NGLFBDAEJCB} invalid!");
		}
		else
		{
			Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(lDLDDKKCPLH.IHCHOJFOAAJ);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void COBIKCCDJCC()
	{
		PMDGIFBOCHE dataById = LKPKEOCIFAI.EPEPOLLKOHG.GetDataById(FNGJOOCFPDL);
		Text text = JIPGMNKEEDN.gameObject.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name");
		JIPGMNKEEDN.KJKHOEOBEPE(JLDANEKNAAH: true);
		MHCKECCEIAH.DCCGIKDBLPO(JIPGMNKEEDN).onClick = EJHNCJPEFLN;
		if (Singleton<JDMIMBJNLIC>.Instance.OPMLAMAJBIF(FNGJOOCFPDL))
		{
			GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (Singleton<JDMIMBJNLIC>.Instance.EAGFAKDGFOP(FNGJOOCFPDL).Count > 0)
			{
				text.text = HOMJKCMHFCE.OEFJKLGKDEC(260411);
			}
			else
			{
				JIPGMNKEEDN.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			GOCCGKIDBLE.KJKHOEOBEPE(JLDANEKNAAH: true);
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById.NGLFBDAEJCB);
			text.text = lDLDDKKCPLH.NPAELKKBLIA();
		}
	}

	[CompilerGenerated]
	private void ENOPJJNJCAB(object PJIBLJBPEAO)
	{
		float num = GNALLDOEICN.spacing.x + GNALLDOEICN.cellSize.x;
		float num2 = 0f;
		uint num3 = Singleton<JDMIMBJNLIC>.Instance.FFMEDEIAHCD(FNGJOOCFPDL);
		if (num3 != 0)
		{
			num2 = num * (float)(num3 - 1);
			Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
			anchoredPosition.x -= num2;
			HFGHFMJGDEH.anchoredPosition = anchoredPosition;
		}
	}

	private void BMHGNAFGLNM(GameObject PJIBLJBPEAO)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and F4
		if (/*Error near IL_0004: Stack underflow*/ >= checked(/*Error near IL_0002: Stack underflow*/ * 6))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/) >= 2.6461957E-09f)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6f;
		/*Error near IL_001a: Unknown opcode: 0xA8*/;
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(41900u, CBCLEGAEAOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41901u, HEADGKOJPDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
		if (EFAIGMCHBIF != null)
		{
			EFAIGMCHBIF.OFCHJEBIIKP();
			EFAIGMCHBIF = null;
		}
	}

	private void BBAHFHJFANH()
	{
		CEDFJMOJLMD dataById = LKPKEOCIFAI.PHALNOMHMDB.GetDataById(FNGJOOCFPDL);
		if (dataById.BJHIGAPDGBP == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return;
		}
		if (NMADCNHILHG == null)
		{
			NMADCNHILHG = new List<HMBLEAGLEFP>();
		}
		for (int i = NMADCNHILHG.Count; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			NMADCNHILHG.Add(null);
		}
		for (int j = 0; j < dataById.BJHIGAPDGBP.Count; j++)
		{
			JHGBKJOPBEF dataById2 = LKPKEOCIFAI.FPKNMNACICG.GetDataById(dataById.BJHIGAPDGBP[j]);
			if (dataById2 == null)
			{
				LoggerHelper.Error($"act {FNGJOOCFPDL} miss reward {dataById.BJHIGAPDGBP[j]}!");
				continue;
			}
			HMBLEAGLEFP hMBLEAGLEFP = null;
			if (NMADCNHILHG.get_Item(j) != null)
			{
				hMBLEAGLEFP = NMADCNHILHG.get_Item(j);
			}
			else
			{
				Transform transform = Object.Instantiate(MLFEFOEBGHP.childItem);
				MHCKECCEIAH.AEADHDGMMFL(transform.gameObject, HFGHFMJGDEH);
				hMBLEAGLEFP = new HMBLEAGLEFP(transform);
				NMADCNHILHG.set_Item(j, hMBLEAGLEFP);
			}
			hMBLEAGLEFP.PKBKGFGNFBL(dataById2);
		}
	}

	private void CBCLEGAEAOJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null && IHIJNGMLPPK.PGLIFEADPLM != null && (uint)IHIJNGMLPPK.PGLIFEADPLM == FNGJOOCFPDL)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260409));
			COBIKCCDJCC();
			BBAHFHJFANH();
		}
	}
}
