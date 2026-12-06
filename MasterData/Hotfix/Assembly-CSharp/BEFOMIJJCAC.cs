using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BEFOMIJJCAC : LAFHHMMEIFI
{
	private AJKNCHEJGEA EFAIGMCHBIF;

	private bool MBDNBIGMALI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Button CLGCPGOHAND;

	private Text NHIAEIPHCGP;

	private Text HOCBFALEKIO;

	private Text GFJBLCOMEBL;

	private SuperGridScrollerController HNLFPGCFDHA;

	private ScrollListChild FAALMOIFKAC;

	private Button PPHOJFFLOEO;

	private GFButton GHDMDAPFCCB;

	private Text NGAJAJELKEO;

	private RectTransform ABFJBFIIGFE;

	private GFButton FJAFPNNICOK;

	private RectTransform OPIAMCINHNL;

	private RectTransform HFGHFMJGDEH;

	private RectTransform NCMINIMMKNO;

	private GFGridLayoutGroup GNALLDOEICN;

	private RectTransform ODDAPEMABAE;

	private RectTransform HCLKAEMHKOC;

	public void EMLCECHBIKH()
	{
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		HIBECECNPBA();
		BBAHFHJFANH();
	}

	[CompilerGenerated]
	private void BOBPGKGGCOM(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			HIBECECNPBA();
			BBAHFHJFANH();
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is GOJFJGCLGHP gOJFJGCLGHP)
		{
			gOJFJGCLGHP.PKBKGFGNFBL(FNGJOOCFPDL, JFDBEBMJNEE, EMLCECHBIKH);
		}
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void BDOLNDLPAAM(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<EAKKKCLKLJF>.Instance.JFADLPAKJEF(FNGJOOCFPDL, 0u, AKJFLNJEBCF: false, DHKPPLNLKMK: true, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				HIBECECNPBA();
				BBAHFHJFANH();
			}
		});
	}

	public void EKIFFOHJCLB()
	{
		EFNLPDMJCPL dataById = LKPKEOCIFAI.AAFMGOCPGIA.GetDataById(FNGJOOCFPDL);
		if (dataById != null && dataById.BJHIGAPDGBP.Count != 0)
		{
			HNLFPGCFDHA.PLPAJEHLGFB = IBKHNIKNMJB;
			HNLFPGCFDHA.FNDPOPNPFMI = KFPHNKPNIPP;
			HNLFPGCFDHA.NDHGHLJMJKB = dataById.BJHIGAPDGBP.Count;
			NCMINIMMKNO.EJIOKCJNFOL(JMIBAFKJDJF: false);
			BBAHFHJFANH();
		}
	}

	private void FOHIPPGHNPE()
	{
		if (EFAIGMCHBIF != null)
		{
			EFAIGMCHBIF.OFCHJEBIIKP();
			EFAIGMCHBIF = null;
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
			int num3 = Singleton<EAKKKCLKLJF>.Instance.IPIBBOLEBGJ(FNGJOOCFPDL);
			num2 = num * (float)num3;
			Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
			anchoredPosition.x = 0f - num2;
			HFGHFMJGDEH.anchoredPosition = anchoredPosition;
		});
	}

	public BEFOMIJJCAC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void DLOFEACKEEJ()
	{
		CLGCPGOHAND.transform.parent.EJIOKCJNFOL(JMIBAFKJDJF: true);
		CLGCPGOHAND.EJIOKCJNFOL(JMIBAFKJDJF: true);
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = BMHGNAFGLNM;
		MHCKECCEIAH.DCCGIKDBLPO(GHDMDAPFCCB).onClick = KHICDLIJBOM;
		MHCKECCEIAH.DCCGIKDBLPO(FJAFPNNICOK).onClick = KHICDLIJBOM;
		MHCKECCEIAH.DCCGIKDBLPO(PPHOJFFLOEO).onClick = BDOLNDLPAAM;
		PGLCMBEFDHM dataById = LKPKEOCIFAI.CEFNGOCAELP.GetDataById(FNGJOOCFPDL);
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById.NGLFBDAEJCB);
		if (lDLDDKKCPLH != null)
		{
			NGAJAJELKEO.text = lDLDDKKCPLH.NPAELKKBLIA();
		}
		HIBECECNPBA();
	}

	public void CALFKFGPOJI()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (dataById == null)
		{
			return;
		}
		HNHFGHCHKNF hNHFGHCHKNF = Singleton<EAKKKCLKLJF>.Instance.GHMPEKMPECH(FNGJOOCFPDL);
		if (hNHFGHCHKNF == null)
		{
			return;
		}
		PGLCMBEFDHM dataById2 = LKPKEOCIFAI.CEFNGOCAELP.GetDataById(FNGJOOCFPDL);
		if (dataById2 != null)
		{
			DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			if (hNHFGHCHKNF.IGEOKNILOCF)
			{
				AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
			}
			else
			{
				AEAEMNGPIFA.GMBABDPHHIL(EAKKKCLKLJF.PADLAGCCMCD(FNGJOOCFPDL));
			}
			NHIAEIPHCGP.text = dataById2.GCDNAFAMKIJ.EFBNCCHMFCE;
			uint num = uint.Parse(dataById.CIJCPACCDMD);
			HOCBFALEKIO.text = HOMJKCMHFCE.OEFJKLGKDEC(260422, num);
			HOCBFALEKIO.KJKHOEOBEPE(!hNHFGHCHKNF.IGEOKNILOCF);
			HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: true);
			ODDAPEMABAE.KJKHOEOBEPE(JLDANEKNAAH: true);
			GFJBLCOMEBL.text = hNHFGHCHKNF.CDLGLPAMBLK.Count.ToString();
		}
	}

	public override void CBNHIAGIGNK()
	{
		EFAIGMCHBIF?.OFCHJEBIIKP();
		Singleton<MessageSystemEx>.Instance.RemoveListener(42100u, CBCLEGAEAOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, JIENBHIFLOE);
	}

	[CompilerGenerated]
	private void BIKBCBDEPCJ(object PJIBLJBPEAO)
	{
		float num = GNALLDOEICN.spacing.x + GNALLDOEICN.cellSize.x;
		float num2 = 0f;
		int num3 = Singleton<EAKKKCLKLJF>.Instance.IPIBBOLEBGJ(FNGJOOCFPDL);
		num2 = num * (float)num3;
		Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
		anchoredPosition.x = 0f - num2;
		HFGHFMJGDEH.anchoredPosition = anchoredPosition;
	}

	private void CBCLEGAEAOJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK != null)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260409));
			HIBECECNPBA();
			FLOHIFNPDPH();
			BBAHFHJFANH();
		}
	}

	public void FLOHIFNPDPH()
	{
		HNHFGHCHKNF hNHFGHCHKNF = Singleton<EAKKKCLKLJF>.Instance.GHMPEKMPECH(FNGJOOCFPDL);
		if (hNHFGHCHKNF != null)
		{
			if (hNHFGHCHKNF.IGEOKNILOCF)
			{
				AEAEMNGPIFA?.ABFOOFJFPPN(DFENLGALDEA);
				HOCBFALEKIO.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			else
			{
				AEAEMNGPIFA?.ABFOOFJFPPN(EAKKKCLKLJF.PADLAGCCMCD(FNGJOOCFPDL));
				HOCBFALEKIO.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			GFJBLCOMEBL.text = hNHFGHCHKNF.CDLGLPAMBLK.Count.ToString();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		NHIAEIPHCGP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BackNum");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		GFJBLCOMEBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SignInDay");
		HNLFPGCFDHA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpRightList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PPHOJFFLOEO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GetAll");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		NGAJAJELKEO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Buy");
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		FJAFPNNICOK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Paid");
		OPIAMCINHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Viewport");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		NCMINIMMKNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpGreatReward");
		GNALLDOEICN = EBPOFLJGDIC.GMBACJEEACH<GFGridLayoutGroup>("mGFGridLayoutGroup_Content");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
	}

	private void BMHGNAFGLNM(GameObject PJIBLJBPEAO)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (dataById != null)
		{
			MessageBox.GDIJNFPJOMH(HOMJKCMHFCE.OEFJKLGKDEC(260220), dataById.BKAHAMONNIH.EFBNCCHMFCE);
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		CALFKFGPOJI();
		DLOFEACKEEJ();
		EKIFFOHJCLB();
		FOHIPPGHNPE();
		Singleton<MessageSystemEx>.Instance.AddListener(42100u, CBCLEGAEAOJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
	}

	private void KHICDLIJBOM(object BLBAOLKJKLI)
	{
		HNHFGHCHKNF hNHFGHCHKNF = Singleton<EAKKKCLKLJF>.Instance.GHMPEKMPECH(FNGJOOCFPDL);
		if (hNHFGHCHKNF != null && !hNHFGHCHKNF.IGEOKNILOCF)
		{
			PGLCMBEFDHM dataById = LKPKEOCIFAI.CEFNGOCAELP.GetDataById(FNGJOOCFPDL);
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
	}

	private void HIBECECNPBA()
	{
		bool jMIBAFKJDJF = Singleton<EAKKKCLKLJF>.Instance.IDIAMAHENBP(FNGJOOCFPDL);
		PPHOJFFLOEO.EJIOKCJNFOL(jMIBAFKJDJF);
		HNHFGHCHKNF hNHFGHCHKNF = Singleton<EAKKKCLKLJF>.Instance.GHMPEKMPECH(FNGJOOCFPDL);
		if (hNHFGHCHKNF != null)
		{
			GHDMDAPFCCB.EJIOKCJNFOL(!hNHFGHCHKNF.IGEOKNILOCF);
			FJAFPNNICOK.interactable = !hNHFGHCHKNF.IGEOKNILOCF;
			ABFJBFIIGFE.EJIOKCJNFOL(!hNHFGHCHKNF.IGEOKNILOCF);
		}
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		GOJFJGCLGHP iMBDBDFDNLH = new GOJFJGCLGHP(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public void BBAHFHJFANH()
	{
		HNLFPGCFDHA.OOBMAFNFHCM();
	}

	private void JIENBHIFLOE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MBDNBIGMALI = true;
	}
}
