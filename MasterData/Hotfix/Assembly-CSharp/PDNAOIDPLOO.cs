using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using Sirenix.Utilities;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDNAOIDPLOO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class DLGGMPNMBKE
	{
		public PDNAOIDPLOO _003C_003E4__this;

		public HNOIJIAPLAD stageData;

		public Action<Action, bool> _003C_003E9__1;

		internal void BKLNPGJFDFE(int ret)
		{
			_003C_003E4__this.NBGDMGDLJHG();
			if (ret != -1000001)
			{
				LoggerHelper.Info("RequestStageStart 请求失败");
				return;
			}
			Dictionary<string, uint> gGNEIDIDMEI = new Dictionary<string, uint> { ["interface_id"] = 1u };
			KECMOMBLHJL.MJCGJPPMLNB(stageData.IHCHOJFOAAJ, POAGNKEACJG.PLOT_POINT, (Action action, bool skip) =>
			{
				_003C_003E4__this.HJILLEJACJN.OOBMAFNFHCM();
			}, FJHIADICLKM: true, MIJOBIEIBDJ: true, gGNEIDIDMEI);
		}

		internal void MCLBCONPFJH(Action action, bool skip)
		{
			_003C_003E4__this.HJILLEJACJN.OOBMAFNFHCM();
		}

		public DLGGMPNMBKE()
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

	private uint EOKKEJFALAJ;

	private AAINJJBBNDM ADNKNDBNJJH;

	private NFGKOOLLNEM HNEKCNMBBOM;

	private List<CNIHEGJDDHA> PCDKHHDEELE = new List<CNIHEGJDDHA>();

	private bool ILICJIOOHBK = true;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController HJILLEJACJN;

	private RectTransform LGEFAPBNHFD;

	private Image EABNDNPKJFB;

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as FHINFDBPPJI).PKBKGFGNFBL(JFDBEBMJNEE, EOKKEJFALAJ, PCDKHHDEELE.get_Item(JFDBEBMJNEE), PCDKHHDEELE);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		FHINFDBPPJI fHINFDBPPJI = (FHINFDBPPJI)(OIAPNLFMIFI.DMLAAAJAFLL = new FHINFDBPPJI(OIAPNLFMIFI.transform));
		fHINFDBPPJI.PIKCCHICFAA(OBMDLOCEFHB);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (!ILICJIOOHBK)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < PCDKHHDEELE.Count; i++)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(PCDKHHDEELE.get_Item(i).IHCHOJFOAAJ);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				num = i;
			}
		}
		if (num < PCDKHHDEELE.Count - 1)
		{
			bool flag = true;
			for (int j = 0; j < PCDKHHDEELE.get_Item(num + 1).FHGHOBHELNK.Count; j++)
			{
				OJKLJBHFLLF oJKLJBHFLLF2 = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(PCDKHHDEELE.get_Item(num + 1).FHGHOBHELNK[j]);
				if (oJKLJBHFLLF2 == null)
				{
					flag = false;
				}
				else if (oJKLJBHFLLF2.IGAHIEELFOG <= 0)
				{
					flag = false;
				}
			}
			if (flag)
			{
				num++;
			}
		}
		if (num < 0)
		{
			num = 0;
		}
		HJILLEJACJN.CHMBEHKCGJE(num);
		ILICJIOOHBK = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		HJILLEJACJN.FNDPOPNPFMI = GMEFNBIMCGK;
		HJILLEJACJN.PLPAJEHLGFB = LONFKADMIAH;
		HJILLEJACJN.NDHGHLJMJKB = PCDKHHDEELE.Count;
	}

	[CompilerGenerated]
	private void GNBMAGLDOCO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public PDNAOIDPLOO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		EOKKEJFALAJ = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HJILLEJACJN = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpDetailsList");
		LGEFAPBNHFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpBg");
		EABNDNPKJFB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Title_BG");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		DNBBEIKFFEO();
		BECGLGNGOJH();
	}

	private void BECGLGNGOJH()
	{
		DKHODDEONKL.GHHMGPGKEBD($"Assets/_UI/ActivityTheme_B/Bg/{HNEKCNMBBOM.CLPIBAHMDDP}/{HNEKCNMBBOM.BAAHLOAKNJA}.prefab", LGEFAPBNHFD);
		string oICLNGFHCKK = $"UIRes/Sprites/ActivityTheme_B/{HNEKCNMBBOM.CLPIBAHMDDP}/Mental/{HNEKCNMBBOM.FPIPAJGJOPE}";
		EABNDNPKJFB.sprite = APCFNMEIDEM.CBCCOEEJCOB(oICLNGFHCKK);
		MDPHBEDHNFI.color = BJELBPNBMGF.JPDCCPKBBJJ(HNEKCNMBBOM.ICGKKIKCIJL);
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(HNEKCNMBBOM.JJGHGNGJPJN);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MPCNKJNKGOL()
	{
		ADNKNDBNJJH = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(EOKKEJFALAJ);
		HNEKCNMBBOM = LKPKEOCIFAI.FMCPPNKCBFL.GetDataById(ADNKNDBNJJH.JHBANJAIPGC);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.DHOMDOHFFCD.GetDataById(ADNKNDBNJJH.MGKMNPILIHJ)?.BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return;
		}
		repeatedField.Sort();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(repeatedField[i]);
			if (dataById.PAPJDGEPNMB == 12)
			{
				PCDKHHDEELE.Add(dataById);
			}
		}
	}

	private void OBMDLOCEFHB(uint IPOPMAMCKGL, DIDLMAOAOFH PKLHLHFFCLD)
	{
		DLGGMPNMBKE CS_0024_003C_003E8__locals6 = new DLGGMPNMBKE();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IPOPMAMCKGL);
		CS_0024_003C_003E8__locals6.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.GICFPAGICGE);
		switch (PKLHLHFFCLD)
		{
		case DIDLMAOAOFH.Lock:
		{
			CNIHEGJDDHA dataById2 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(dataById.FAKLGFMHKMI[0]);
			HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById2.GICFPAGICGE);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(274102), dataById3.FKDGELDHGHP));
			return;
		}
		case DIDLMAOAOFH.NeedPreLooked:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(274101));
			return;
		}
		Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(CS_0024_003C_003E8__locals6.stageData.IHCHOJFOAAJ, HAEDHHEFILE: false, null, (int ret) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.NBGDMGDLJHG();
			if (ret != -1000001)
			{
				LoggerHelper.Info("RequestStageStart 请求失败");
			}
			else
			{
				Dictionary<string, uint> gGNEIDIDMEI = new Dictionary<string, uint> { ["interface_id"] = 1u };
				KECMOMBLHJL.MJCGJPPMLNB(CS_0024_003C_003E8__locals6.stageData.IHCHOJFOAAJ, POAGNKEACJG.PLOT_POINT, (Action action, bool skip) =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.HJILLEJACJN.OOBMAFNFHCM();
				}, FJHIADICLKM: true, MIJOBIEIBDJ: true, gGNEIDIDMEI);
			}
		});
	}
}
