using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BEOOOJEHFDD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OJAEMJINOLK
	{
		public readonly RolePublicCmdData NABHKIKNLIL;

		public uint IEFPFLIBAOM;

		public uint LMFBCJMOKHP;

		public OJAEMJINOLK(RolePublicCmdData IJADJAEMHJE)
		{
			NABHKIKNLIL = IJADJAEMHJE;
		}
	}

	[CompilerGenerated]
	private sealed class HBKFHHCLECI
	{
		public ulong uid;

		public bool isInApplicationList;

		internal bool LELODPIJBNE(RolePublicCmdData rolePublicCmdData)
		{
			return rolePublicCmdData.FMMHLGLPKKM == uid;
		}

		public HBKFHHCLECI()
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

		internal void HIHOLNFMIKJ(int ret)
		{
			if (ret.PDGJBGCPCDD())
			{
				if (isInApplicationList)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(391043));
				}
				else
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(391049));
				}
			}
		}
	}

	private HMAEJLAHCHP LLHCHAKCKHA;

	private HMHFJLADFII FNFLFGCNMFC;

	private OJAEMJINOLK ADDKIFNONCJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private ScrollListChild AJJFNEBDMKK;

	private GFButton GNDFPJKMCKC;

	private GFButton OJFNFNIBFDE;

	private Button GDAFPBPJKPG;

	private Button KEKEMJHFJHH;

	private Button BBFLFFAIFLJ;

	private Button AGEKDLIMBGF;

	private RectTransform MLCCGLPIJPG;

	private UIReplaceSkin PHCECPODPJA;

	private RectTransform DIMILDMKKAK;

	private RectTransform DPBCDHFCDKL;

	private RectTransform AEJKHIPKDNJ;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		ADDKIFNONCJ = MMCIMBBDCPD.CEGOMBCLFEM as OJAEMJINOLK;
		if (ADDKIFNONCJ?.NABHKIKNLIL == null)
		{
			LoggerHelper.Error("名片参数传空");
			return;
		}
		LBOIMNHJOBI lBOIMNHJOBI = null;
		if (ADDKIFNONCJ.NABHKIKNLIL.COLCLFFJDDI)
		{
			JCICHBFMCLE jCICHBFMCLE = JCICHBFMCLE.CPHAJOBJLKL();
			jCICHBFMCLE.DDNEBKNOAPK = false;
			lBOIMNHJOBI = jCICHBFMCLE;
			if (ADDKIFNONCJ.IEFPFLIBAOM != 0)
			{
				jCICHBFMCLE.FJGANKOOOFD(ADDKIFNONCJ.IEFPFLIBAOM);
			}
			if (ADDKIFNONCJ.LMFBCJMOKHP != 0)
			{
				jCICHBFMCLE.MLCHGHOCGKN(ADDKIFNONCJ.LMFBCJMOKHP);
			}
		}
		else
		{
			lBOIMNHJOBI = new FALCBODPJIG(ADDKIFNONCJ.NABHKIKNLIL);
		}
		AEJKHIPKDNJ.KJKHOEOBEPE(!lBOIMNHJOBI.COLCLFFJDDI);
		LLHCHAKCKHA.INABEPNOPIG(lBOIMNHJOBI);
		AKCGLEODELE(lBOIMNHJOBI.HLCEPNJOOLH);
	}

	private void EACGJAKKDPJ(uint LCHBIFICKIB)
	{
		if (LCHBIFICKIB == 0)
		{
			return;
		}
		IKHLLNMKHGP dataById = LKPKEOCIFAI.CENANFMKJCH.GetDataById(LCHBIFICKIB);
		if (dataById == null)
		{
			LoggerHelper.Error($"[PlayerCard]没有给定主题({LCHBIFICKIB})的配置。");
			return;
		}
		Color color = default;
		color = dataById.KBACEINNKIC switch
		{
			0u => LIDHFIKMHGB.CLMBPFLCMDI(MHCNEIAEAKH.Black), 
			1u => LIDHFIKMHGB.CLMBPFLCMDI(MHCNEIAEAKH.Default), 
			_ => LIDHFIKMHGB.CLMBPFLCMDI(MHCNEIAEAKH.Default), 
		};
		Transform transform = GDAFPBPJKPG.transform.Find("ImgNormal");
		if (!(transform == null))
		{
			Image component = transform.GetComponent<Image>();
			if (!(component == null))
			{
				component.color = color;
			}
		}
	}

	private async void HPMBIKBJBDE(GameObject PJIBLJBPEAO)
	{
		if (ADDKIFNONCJ.NABHKIKNLIL == null)
		{
			return;
		}
		ulong fJLPDJOIEAI = ADDKIFNONCJ.NABHKIKNLIL.FMMHLGLPKKM;
		if (!Singleton<PDAFHONNGIH>.Instance.GJKJMMODDDK(fJLPDJOIEAI) || !Singleton<PDAFHONNGIH>.Instance.GDDINOJELIL(MKLNFGLDDGM: true))
		{
			return;
		}
		if (Singleton<PDAFHONNGIH>.Instance.BKHNKLLMEEC(fJLPDJOIEAI))
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			global::GCIKIDGGLHL<FJBLBPKDBBC> gCIKIDGGLHL = await Singleton<PDAFHONNGIH>.Instance.MHOODLGFGDN(fJLPDJOIEAI, ECACABAAFDJ: false);
			DLODMMBEMDK(NGADOECMJMP: true);
			if (gCIKIDGGLHL.FFLPOHGNOJL())
			{
				CGECMKLPJAO();
			}
		}
		else if (Singleton<PDAFHONNGIH>.Instance.CMMAHDKKNMI >= LKPKEOCIFAI.NFHGNKKDPII.BANKBNOPMGL)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391083));
		}
		else
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			global::GCIKIDGGLHL<FJBLBPKDBBC> gCIKIDGGLHL2 = await Singleton<PDAFHONNGIH>.Instance.MHOODLGFGDN(fJLPDJOIEAI, ECACABAAFDJ: true);
			DLODMMBEMDK(NGADOECMJMP: true);
			if (gCIKIDGGLHL2.FFLPOHGNOJL())
			{
				CGECMKLPJAO();
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		LLHCHAKCKHA.AKPGFBCHOBE();
	}

	private void BOIMEANKLNI(GameObject PJIBLJBPEAO)
	{
		HBKFHHCLECI CS_0024_003C_003E8__locals7 = new HBKFHHCLECI();
		if (ADDKIFNONCJ.NABHKIKNLIL == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals7.uid = ADDKIFNONCJ.NABHKIKNLIL.FMMHLGLPKKM;
		if (Singleton<PDAFHONNGIH>.Instance.GJKJMMODDDK(CS_0024_003C_003E8__locals7.uid))
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(391076));
			return;
		}
		CS_0024_003C_003E8__locals7.isInApplicationList = false;
		List<RolePublicCmdData> list = Singleton<PDAFHONNGIH>.Instance.CNAHBKLIKJN;
		if (list != null && list.Any((RolePublicCmdData rolePublicCmdData) => rolePublicCmdData.FMMHLGLPKKM == CS_0024_003C_003E8__locals7.uid))
		{
			CS_0024_003C_003E8__locals7.isInApplicationList = true;
		}
		if (Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD().Count >= LKPKEOCIFAI.NFHGNKKDPII.PNNHILLLLCK)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391095));
			return;
		}
		Singleton<PDAFHONNGIH>.Instance.HNPHMJEHIEO(CS_0024_003C_003E8__locals7.uid, (int ret) =>
		{
			if (ret.PDGJBGCPCDD())
			{
				if (CS_0024_003C_003E8__locals7.isInApplicationList)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(391043));
				}
				else
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(391049));
				}
			}
		});
	}

	protected override void CGECMKLPJAO()
	{
		if (ADDKIFNONCJ.NABHKIKNLIL != null)
		{
			ulong fJLPDJOIEAI = ADDKIFNONCJ.NABHKIKNLIL.FMMHLGLPKKM;
			if (Singleton<PDAFHONNGIH>.Instance.GJKJMMODDDK(fJLPDJOIEAI))
			{
				GNDFPJKMCKC.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				OJFNFNIBFDE.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				KEKEMJHFJHH.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				AGEKDLIMBGF.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				bool flag = Singleton<PDAFHONNGIH>.Instance.BKHNKLLMEEC(fJLPDJOIEAI);
				DIMILDMKKAK.KJKHOEOBEPE(flag);
				DPBCDHFCDKL.KJKHOEOBEPE(!flag);
			}
			else
			{
				KEKEMJHFJHH.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				AGEKDLIMBGF.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				BBFLFFAIFLJ.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			}
			LLHCHAKCKHA.IPPHGLHMOEI();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		LLHCHAKCKHA.IPPHGLHMOEI();
		CGECMKLPJAO();
	}

	private void AKCGLEODELE(uint LCHBIFICKIB)
	{
		LLHCHAKCKHA.IOGCLGKELPJ(LCHBIFICKIB);
		FNFLFGCNMFC.PKMBMEGGPAJ(LCHBIFICKIB);
		JFEDNJNHILL.AKCGLEODELE(PHCECPODPJA, LCHBIFICKIB);
		JFEDNJNHILL.AKCGLEODELE(KEKEMJHFJHH?.transform, LCHBIFICKIB);
		JFEDNJNHILL.AKCGLEODELE(AGEKDLIMBGF?.transform, LCHBIFICKIB);
		JFEDNJNHILL.AKCGLEODELE(BBFLFFAIFLJ?.transform, LCHBIFICKIB);
		EACGJAKKDPJ(LCHBIFICKIB);
	}

	private void PMOIPDMKJLK(GameObject PJIBLJBPEAO)
	{
		if (ADDKIFNONCJ.NABHKIKNLIL != null)
		{
			KJFPIPDILKP.AODFJAEHMPC aODFJAEHMPC = new KJFPIPDILKP.AODFJAEHMPC();
			aODFJAEHMPC.GJKJMMODDDK = true;
			aODFJAEHMPC.ABMPPHLKAPF = ADDKIFNONCJ.NABHKIKNLIL.ABMPPHLKAPF;
			if (aODFJAEHMPC.ABMPPHLKAPF == null)
			{
				PDOCNHDPILG.LMNJKPJOPIG(630043);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandmadeShowPanel, aODFJAEHMPC);
			}
		}
	}

	public BEOOOJEHFDD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		AJJFNEBDMKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChildItem_PlayerInfo");
		GNDFPJKMCKC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Delete");
		OJFNFNIBFDE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Follow");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KEKEMJHFJHH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ShowRoom");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Add");
		AGEKDLIMBGF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Handmade");
		MLCCGLPIJPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ScreenThemeBg");
		PHCECPODPJA = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
		DIMILDMKKAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Follow");
		DPBCDHFCDKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnFollow");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
	}

	private void MJCJFAPAIMO(GameObject PJIBLJBPEAO)
	{
		if (ADDKIFNONCJ.NABHKIKNLIL != null)
		{
			HLGAMALNMCM.PMNJELMKOPG pMNJELMKOPG = new HLGAMALNMCM.PMNJELMKOPG();
			pMNJELMKOPG.GJKJMMODDDK = true;
			pMNJELMKOPG.GEAIOJGLFHB = ADDKIFNONCJ.NABHKIKNLIL.FHGJBNACENE;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeaponShowPanel, pMNJELMKOPG);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
		LLHCHAKCKHA.CCCEDIBMMAM();
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		CABFAEFNFJI();
		KEKEMJHFJHH.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		AGEKDLIMBGF.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		GNDFPJKMCKC.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		OJFNFNIBFDE.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		BBFLFFAIFLJ.transform.parent.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(OJFNFNIBFDE).onClick = HPMBIKBJBDE;
		MHCKECCEIAH.DCCGIKDBLPO(KEKEMJHFJHH).onClick = MJCJFAPAIMO;
		MHCKECCEIAH.DCCGIKDBLPO(AGEKDLIMBGF).onClick = PMOIPDMKJLK;
		MHCKECCEIAH.DCCGIKDBLPO(GNDFPJKMCKC).onClick = OGDOPNLJFCE;
		MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = BOIMEANKLNI;
		LLHCHAKCKHA = new HMAEJLAHCHP(AJJFNEBDMKK.JBJILGPFMHJ());
		FNFLFGCNMFC = new HMHFJLADFII(MLCCGLPIJPG);
	}

	[CompilerGenerated]
	private void AOEAGNFNKII(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO.PDGJBGCPCDD())
		{
			OBBAHOMKLNP();
		}
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void KPGPICCMCHA(object BLBAOLKJKLI)
	{
		if (ADDKIFNONCJ.NABHKIKNLIL == null)
		{
			return;
		}
		ulong fJLPDJOIEAI = ADDKIFNONCJ.NABHKIKNLIL.FMMHLGLPKKM;
		Singleton<PDAFHONNGIH>.Instance.GFMKGLAKLJA(fJLPDJOIEAI, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO.PDGJBGCPCDD())
			{
				OBBAHOMKLNP();
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		LLHCHAKCKHA.MHEEICBDOEE();
		FNFLFGCNMFC.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}

	private void OGDOPNLJFCE(GameObject PJIBLJBPEAO)
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(208);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(391045);
		MessageBox.DAMHDGAOLMP(fGEANDDHBBM, fCMKJABEDAA, null, (object BLBAOLKJKLI) =>
		{
			if (ADDKIFNONCJ.NABHKIKNLIL != null)
			{
				ulong fJLPDJOIEAI = ADDKIFNONCJ.NABHKIKNLIL.FMMHLGLPKKM;
				Singleton<PDAFHONNGIH>.Instance.GFMKGLAKLJA(fJLPDJOIEAI, (int FBALCCPOKGO) =>
				{
					if (FBALCCPOKGO.PDGJBGCPCDD())
					{
						OBBAHOMKLNP();
					}
				});
			}
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}
}
