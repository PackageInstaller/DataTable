using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NJKFIBFLHHE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum PKJHEIALINP
	{
		Buy,
		Sell
	}

	public enum PDGHJKEJCEK
	{
		BuyOverview,
		BuyDetail,
		SellOverview,
		SellDetail
	}

	private class GBGFEHPAFIO
	{
		private RectTransform OCJJGAOBAFC;

		private LuaBindingNew JPMCONNBFOB;

		private Text DCLHIBHKHKB;

		private GFButton LMPKOKEOFHB;

		private Animator COHNPMOFCIE;

		private PKJHEIALINP DPHKIJKNJMH;

		private Action<PKJHEIALINP> LCFOKDFLPPJ;

		private static readonly int MLOGMAKDOEA = Animator.StringToHash("Select");

		public void GCOIBHGFMOC()
		{
			if ((bool)OCJJGAOBAFC)
			{
				UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
			}
		}

		public void NACJGPJCCJF(Action<PKJHEIALINP> EKKHGACDHMG)
		{
			LCFOKDFLPPJ = EKKHGACDHMG;
		}

		[CompilerGenerated]
		private void DDNIAJLAHML(GameObject NAPOICNDPCB)
		{
			if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
			{
				LoggerHelper.Info("[Chess] 正在请求...");
			}
			else
			{
				LCFOKDFLPPJ?.Invoke(DPHKIJKNJMH);
			}
		}

		public void CEJLOKCKGEN(PKJHEIALINP PAPJDGEPNMB)
		{
			DPHKIJKNJMH = PAPJDGEPNMB;
			switch (DPHKIJKNJMH)
			{
			case PKJHEIALINP.Buy:
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(660157);
				break;
			case PKJHEIALINP.Sell:
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(660158);
				break;
			default:
				DCLHIBHKHKB.text = string.Empty;
				break;
			}
		}

		public void LECFCNOGMBM(bool ANNENDDNEDK)
		{
			LMPKOKEOFHB.interactable = ANNENDDNEDK;
			COHNPMOFCIE.SetBool(MLOGMAKDOEA, !ANNENDDNEDK);
		}

		public GBGFEHPAFIO(RectTransform IIHMKDNGOAA)
		{
			OCJJGAOBAFC = IIHMKDNGOAA;
			JPMCONNBFOB = OCJJGAOBAFC.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = JPMCONNBFOB.GMBACJEEACH<Text>("mText_Name");
			LMPKOKEOFHB = JPMCONNBFOB.GMBACJEEACH<GFButton>("mBtn_SettlementStatisticsTabItem");
			COHNPMOFCIE = JPMCONNBFOB.GMBACJEEACH<Animator>("mAnimator_SettlementStatisticsTabItem");
			ButtonEventTriggerListener.GMBACJEEACH(LMPKOKEOFHB).onClick = (GameObject NAPOICNDPCB) =>
			{
				if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
				{
					LoggerHelper.Info("[Chess] 正在请求...");
				}
				else
				{
					LCFOKDFLPPJ?.Invoke(DPHKIJKNJMH);
				}
			};
		}
	}

	[CompilerGenerated]
	private sealed class GAHPEGHIGMM
	{
		public NJKFIBFLHHE _003C_003E4__this;

		public uint cardId;

		public GAHPEGHIGMM()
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

		internal void FJLAMPKDMEK()
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0002: ldloc 92 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/% 6;
			/*Error near IL_000a: Invalid branch target*/;
		}

		internal void OEFNADPGMDL()
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0002: ldloc 92 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/% 6;
			/*Error near IL_000a: Invalid branch target*/;
		}
	}

	private FPBCEDOHOLD LNAEBKNBCLO;

	private int HMKNLBJNCHL;

	private PKJHEIALINP MCKCFJOPCNL;

	private PDGHJKEJCEK BPNEIOEJLPG;

	private bool CJGIMJDDJJN;

	private Dictionary<PKJHEIALINP, GBGFEHPAFIO> JKLDNGDCEBM = new Dictionary<PKJHEIALINP, GBGFEHPAFIO>();

	private AIPBIFJGDHG IOBGBDOCEBB;

	private CCCMFIBOOHJ MLGDALKLPII;

	private static string HMLAOFLAHJB = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_Chess_Store_Refresh_Goods";

	private static string CLMMAPDLALK = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_Chess_Store_Go_Next";

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private GFButton NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private GFButton CDMHCAJBMCM;

	private Image LBHEJMDLBEI;

	private Text KKCAKFGEILN;

	private Text CKKGBHLMKAM;

	private ScrollListChild PJELKAAHGML;

	private RectTransform OOMFNDCEKIO;

	private RectTransform NIEIKMGILCG;

	private RectTransform JLMJABOGPAE;

	private Button HLBCLDBCECP;

	private RectTransform DBMCIFJBEEO;

	private RectTransform HIEIPDHHCNL;

	private Button ENIHGNMFCMH;

	private Button LDCNPBDAFHA;

	private Button GHDMDAPFCCB;

	private Button DBAGCLFPPPE;

	private Text AOBNJPPFOIN;

	private Text HPNLODCKOPI;

	private Text IALLNECMNLK;

	private RectTransform COMMPNEGLEG;

	private RectTransform OEPILFIMIKF;

	private RectTransform CDABHHLPJGM;

	private ScrollRect ODDKEKFADEO;

	private Image ECJGLICKNGG;

	private Image PHKJOKMFHML;

	private Image DIDNMLHDHNO;

	private Text ALECGJNLLNK;

	private RectTransform MPDABOIJOGB;

	private RectTransform MIABIJNFBCN;

	[CompilerGenerated]
	private void DFLMHELOMNA()
	{
		Singleton<IKLGPGLPCHM>.Instance.GBHOCMELJPA(DCEJBBHADLK: true, (int ACLKPJIAEPK) =>
		{
			if (!ACLKPJIAEPK.PDGJBGCPCDD())
			{
				Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
			}
			Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
			OBBAHOMKLNP();
		});
	}

	private void PCHCNEKDIPB()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void BLENBFEBMHI(PDGHJKEJCEK DCNCKLOKFJM)
	{
		BPNEIOEJLPG = DCNCKLOKFJM;
		HFKCFAOAJPN();
	}

	[CompilerGenerated]
	private void BLPKKBALAHO(GameObject NAPOICNDPCB)
	{
		if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
		{
			LoggerHelper.Info("[Chess] 正在请求...");
		}
		else if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			NCBGHGBCPMN();
		}
	}

	[CompilerGenerated]
	private void OFHLIGBKBHA(GameObject NAPOICNDPCB)
	{
		if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
		{
			LoggerHelper.Info("[Chess] 正在请求...");
		}
		else if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			DCHKNKLFPOG();
		}
	}

	protected void PPFJLPBPNIJ()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(HKOJPDINBFE.gameObject, JLDANEKNAAH: false);
		HNPDKPBBNJF.EJIOKCJNFOL(MKFMPMFFOLA.gameObject, JLDANEKNAAH: false);
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = (GameObject NAPOICNDPCB) =>
		{
			PBJAAKKFACH();
		};
		ButtonEventTriggerListener.GMBACJEEACH(CDMHCAJBMCM).onClick = (GameObject NAPOICNDPCB) =>
		{
			PCHCNEKDIPB();
		};
		ButtonEventTriggerListener.GMBACJEEACH(LDCNPBDAFHA).onClick = (GameObject NAPOICNDPCB) =>
		{
			if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
			{
				LoggerHelper.Info("[Chess] 正在请求...");
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				CDOPDPJIFOG();
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP).onClick = (GameObject NAPOICNDPCB) =>
		{
			AHGLFPBHGNB();
		};
		ButtonEventTriggerListener.GMBACJEEACH(GHDMDAPFCCB).onClick = (GameObject NAPOICNDPCB) =>
		{
			if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
			{
				LoggerHelper.Info("[Chess] 正在请求...");
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				DCHKNKLFPOG();
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(DBAGCLFPPPE).onClick = (GameObject NAPOICNDPCB) =>
		{
			if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
			{
				LoggerHelper.Info("[Chess] 正在请求...");
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				KOCCBBHIAEB();
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(ENIHGNMFCMH).onClick = (GameObject NAPOICNDPCB) =>
		{
			if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
			{
				LoggerHelper.Info("[Chess] 正在请求...");
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				NCBGHGBCPMN();
			}
		};
	}

	[CompilerGenerated]
	private void NFHOILAECNC(GameObject NAPOICNDPCB)
	{
		PBJAAKKFACH();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Info");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		CKKGBHLMKAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrText");
		PJELKAAHGML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		NIEIKMGILCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuy");
		JLMJABOGPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRefresh");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		DBMCIFJBEEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuy_1");
		HIEIPDHHCNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSale");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Refresh");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Buy");
		DBAGCLFPPPE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sale");
		AOBNJPPFOIN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumRefresh");
		HPNLODCKOPI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBuy");
		IALLNECMNLK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumSell");
		COMMPNEGLEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cancel");
		OEPILFIMIKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Next");
		CDABHHLPJGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bought");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		ECJGLICKNGG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ItemRefresh");
		PHKJOKMFHML = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ItemBuy");
		DIDNMLHDHNO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ItemConsume");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MPDABOIJOGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemRefresh");
		MIABIJNFBCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemBuy");
	}

	private void NCBGHGBCPMN()
	{
		MessageBox.CEBEEOFFCCD(CLMMAPDLALK, HOMJKCMHFCE.OEFJKLGKDEC(660174), () =>
		{
			Singleton<IKLGPGLPCHM>.Instance.GBHOCMELJPA(DCEJBBHADLK: true, (int ACLKPJIAEPK) =>
			{
				if (!ACLKPJIAEPK.PDGJBGCPCDD())
				{
					Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
				}
				Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
				OBBAHOMKLNP();
			});
		});
	}

	public NJKFIBFLHHE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	[CompilerGenerated]
	private void ALJFEPEAGFK(GameObject NAPOICNDPCB)
	{
		PCHCNEKDIPB();
	}

	[CompilerGenerated]
	private void OMMNJGNDCCH(int ACLKPJIAEPK)
	{
		if (!ACLKPJIAEPK.PDGJBGCPCDD())
		{
			Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
			Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
		}
		else
		{
			Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
			BLENBFEBMHI(PDGHJKEJCEK.SellOverview);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(660170));
		}
	}

	[CompilerGenerated]
	private void KGHLLEKJGMC(int ACLKPJIAEPK)
	{
		if (!ACLKPJIAEPK.PDGJBGCPCDD())
		{
			Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
		}
		Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
		OBBAHOMKLNP();
	}

	private void LJEAEDCAHKL()
	{
		LKPKEOCIFAI.CJNOHEHMKHF.ForcePreLoadAll();
		int index = UnityEngine.Random.Range(0, (int)LKPKEOCIFAI.CJNOHEHMKHF.Count);
		NBPHFAMEMGK dataByIndex = LKPKEOCIFAI.CJNOHEHMKHF.GetDataByIndex(index);
		KKCAKFGEILN.text = dataByIndex.LOFOELMBDBM.EFBNCCHMFCE;
		CKKGBHLMKAM.text = dataByIndex.CKDEHPPKOEB.EFBNCCHMFCE;
	}

	private void AHGLFPBHGNB()
	{
		LNAEBKNBCLO = null;
		switch (MCKCFJOPCNL)
		{
		case PKJHEIALINP.Buy:
			BLENBFEBMHI(PDGHJKEJCEK.BuyOverview);
			break;
		case PKJHEIALINP.Sell:
			BLENBFEBMHI(PDGHJKEJCEK.SellOverview);
			break;
		}
	}

	private void DCHKNKLFPOG()
	{
		GAHPEGHIGMM CS_0024_003C_003E8__locals2 = new GAHPEGHIGMM();
		CS_0024_003C_003E8__locals2._003C_003E4__this = this;
		uint cPNDFIDKOMJ = Singleton<IKLGPGLPCHM>.Instance.CPNDFIDKOMJ;
		uint num = Singleton<IKLGPGLPCHM>.Instance.DFANAHMLAPI(LNAEBKNBCLO);
		if (cPNDFIDKOMJ < num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660167));
			return;
		}
		if (LNAEBKNBCLO.JKBFIAPPDKF.PAPJDGEPNMB == 2)
		{
			int count = Singleton<IKLGPGLPCHM>.Instance.CMCALDLFGIF(LCBLEONIMMM.Item).Count;
			uint num2 = Singleton<IKLGPGLPCHM>.Instance.IHKJGLOKOPE();
			if (count >= num2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660184));
				return;
			}
		}
		CS_0024_003C_003E8__locals2.cardId = LNAEBKNBCLO.BJHIGAPDGBP;
		if (LNAEBKNBCLO.JKBFIAPPDKF.BMFGKPOKFFP != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessChrSelectPanel, new EMABKICELEI.NDIJMIDNGOO
			{
				NEJFFKHNOIK = LNAEBKNBCLO,
				IPHEPNCMOJK = () =>
				{
					//IL_0009: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0002: ldloc 92 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_000a: Stack underflow*/% 6;
					/*Error near IL_000a: Invalid branch target*/;
				}
			});
			return;
		}
		Singleton<IKLGPGLPCHM>.Instance.EHCPJCDCFLI(LNAEBKNBCLO, () =>
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0002: ldloc 92 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/% 6;
			/*Error near IL_000a: Invalid branch target*/;
		});
	}

	[CompilerGenerated]
	private void MJNCGEHNPOF(int ACLKPJIAEPK)
	{
		if (!ACLKPJIAEPK.PDGJBGCPCDD())
		{
			Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
			Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
		}
		else
		{
			Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
			HFKCFAOAJPN();
		}
	}

	private void LBEJGJMOPAF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is CCGJGLPADKI)
		{
			FPBCEDOHOLD fKPCIPALPIM = (FPBCEDOHOLD)IHIJNGMLPPK.NGKDJOAJPGD;
			LBEJGJMOPAF(fKPCIPALPIM);
		}
	}

	private void ACDGKMODPCA()
	{
		uint cPNDFIDKOMJ = Singleton<IKLGPGLPCHM>.Instance.CPNDFIDKOMJ;
		bool flag = BPNEIOEJLPG == PDGHJKEJCEK.BuyOverview;
		HNPDKPBBNJF.EJIOKCJNFOL(JLMJABOGPAE, flag);
		if (flag)
		{
			uint num = Singleton<IKLGPGLPCHM>.Instance.ACMOKGCFKGC();
			MPDABOIJOGB.KJKHOEOBEPE(num != 0);
			if (num == 0)
			{
				AOBNJPPFOIN.text = HOMJKCMHFCE.OEFJKLGKDEC(660186);
			}
			else
			{
				AOBNJPPFOIN.text = ((cPNDFIDKOMJ >= num) ? $"{num}" : $"<color=#FF5E41>{num}</color>");
			}
		}
		HNPDKPBBNJF.EJIOKCJNFOL(COMMPNEGLEG, BPNEIOEJLPG == PDGHJKEJCEK.BuyDetail || BPNEIOEJLPG == PDGHJKEJCEK.SellDetail);
		bool flag2 = BPNEIOEJLPG == PDGHJKEJCEK.BuyDetail;
		bool flag3 = (LNAEBKNBCLO?.ELOKNFPNKHI ?? 0) == 0;
		bool flag4 = Singleton<IKLGPGLPCHM>.Instance.JAKAINHIGOB(LNAEBKNBCLO?.BJHIGAPDGBP ?? 0) >= (LNAEBKNBCLO?.JKBFIAPPDKF?.DICNBHAFLLM ?? 0);
		bool flag5 = !flag3 && !flag4;
		HNPDKPBBNJF.EJIOKCJNFOL(DBMCIFJBEEO, flag2 & flag5);
		HNPDKPBBNJF.EJIOKCJNFOL(CDABHHLPJGM, flag2 && !flag5);
		if (flag2 && !flag3)
		{
			uint num2 = Singleton<IKLGPGLPCHM>.Instance.DFANAHMLAPI(LNAEBKNBCLO);
			MIABIJNFBCN.KJKHOEOBEPE(num2 != 0);
			if (num2 == 0)
			{
				HPNLODCKOPI.text = HOMJKCMHFCE.OEFJKLGKDEC(660186);
			}
			else
			{
				HPNLODCKOPI.text = ((cPNDFIDKOMJ >= num2) ? $"{num2}" : $"<color=#FF5E41>{num2}</color>");
			}
		}
		bool flag6 = BPNEIOEJLPG == PDGHJKEJCEK.SellDetail;
		HNPDKPBBNJF.EJIOKCJNFOL(HIEIPDHHCNL, flag6);
		if (flag6)
		{
			JOJDJMDBNEA(1);
		}
		HNPDKPBBNJF.EJIOKCJNFOL(OEPILFIMIKF, BPNEIOEJLPG == PDGHJKEJCEK.BuyOverview || BPNEIOEJLPG == PDGHJKEJCEK.SellOverview);
	}

	[CompilerGenerated]
	private void CFKHJMFLADC()
	{
		Singleton<IKLGPGLPCHM>.Instance.GBHOCMELJPA(DCEJBBHADLK: false, (int ACLKPJIAEPK) =>
		{
			if (!ACLKPJIAEPK.PDGJBGCPCDD())
			{
				Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
				Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
			}
			else
			{
				Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
				HFKCFAOAJPN();
			}
		});
	}

	protected void HOACKIMNCJM()
	{
		IOBGBDOCEBB = new AIPBIFJGDHG(OOMFNDCEKIO);
		MLGDALKLPII = new CCCMFIBOOHJ(NIEIKMGILCG, JOJDJMDBNEA);
	}

	private void HFKCFAOAJPN()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(OOMFNDCEKIO, BPNEIOEJLPG == PDGHJKEJCEK.BuyOverview || BPNEIOEJLPG == PDGHJKEJCEK.SellOverview);
		HNPDKPBBNJF.EJIOKCJNFOL(NIEIKMGILCG, BPNEIOEJLPG == PDGHJKEJCEK.BuyDetail || BPNEIOEJLPG == PDGHJKEJCEK.SellDetail);
		switch (BPNEIOEJLPG)
		{
		case PDGHJKEJCEK.BuyOverview:
			IOBGBDOCEBB.PNEBGKOKILG(HAGLNLAFGNA: false);
			IOBGBDOCEBB.CLKJDCLGADI(Singleton<IKLGPGLPCHM>.Instance.EAHIMOKBJPC());
			break;
		case PDGHJKEJCEK.SellOverview:
			IOBGBDOCEBB.PNEBGKOKILG(HAGLNLAFGNA: true);
			IOBGBDOCEBB.CLKJDCLGADI(Singleton<IKLGPGLPCHM>.Instance.EHGOEDGHJDI());
			break;
		case PDGHJKEJCEK.BuyDetail:
			MLGDALKLPII.PKBKGFGNFBL(LNAEBKNBCLO);
			MLGDALKLPII.GCBECMFFNED(JMIBAFKJDJF: false);
			break;
		case PDGHJKEJCEK.SellDetail:
			MLGDALKLPII.PKBKGFGNFBL(LNAEBKNBCLO);
			if (LNAEBKNBCLO.IICDABKOBMN > 1)
			{
				MLGDALKLPII.GCBECMFFNED(JMIBAFKJDJF: true, 1, (int)LNAEBKNBCLO.IICDABKOBMN);
			}
			else
			{
				MLGDALKLPII.GCBECMFFNED(JMIBAFKJDJF: false);
			}
			break;
		}
		int count = Singleton<IKLGPGLPCHM>.Instance.CMCALDLFGIF(LCBLEONIMMM.Item).Count;
		uint num = Singleton<IKLGPGLPCHM>.Instance.IHKJGLOKOPE();
		ALECGJNLLNK.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(660162)}: {count}/{num}";
		ACDGKMODPCA();
		LJEAEDCAHKL();
	}

	[CompilerGenerated]
	private void JLMNIKCCKEK(GameObject NAPOICNDPCB)
	{
		if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
		{
			LoggerHelper.Info("[Chess] 正在请求...");
		}
		else if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			KOCCBBHIAEB();
		}
	}

	public void JOJDJMDBNEA(int FDLBEIBEHAA)
	{
		HMKNLBJNCHL = FDLBEIBEHAA;
		long num = LNAEBKNBCLO.JKBFIAPPDKF.ODJFMEBCBCH.KBPCOLMMOPB() * HMKNLBJNCHL;
		IALLNECMNLK.text = $"{num}";
	}

	private void JHLAFBJIHOF(uint MCIINMAPGGK)
	{
		Singleton<IKLGPGLPCHM>.Instance?.IOPOKNAIFCF(MCIINMAPGGK);
		if (!CJGIMJDDJJN)
		{
			BLENBFEBMHI(PDGHJKEJCEK.BuyOverview);
		}
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(660168));
	}

	private void KOCCBBHIAEB()
	{
		Singleton<IKLGPGLPCHM>.Instance.AMIOACBMCJD(LNAEBKNBCLO.BJHIGAPDGBP, (uint)HMKNLBJNCHL, (int ACLKPJIAEPK) =>
		{
			if (!ACLKPJIAEPK.PDGJBGCPCDD())
			{
				Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
				Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
			}
			else
			{
				Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
				BLENBFEBMHI(PDGHJKEJCEK.SellOverview);
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(660170));
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HOACKIMNCJM();
		PPFJLPBPNIJ();
		CDMLEBNBMNF();
		EEBDGNBKAHC();
		AGFAGCHLBPB(PKJHEIALINP.Buy);
		Singleton<MessageSystemEx>.Instance.AddListener(FAHAJLEKHAM.OnSelectStorePanelItem, LBEJGJMOPAF);
		int dOIGOCDGIPI = (int)LKPKEOCIFAI.NOLHIAKOPNH.LBCBCFACACE;
		ECJGLICKNGG.sprite = APCFNMEIDEM.JDOODAFMHIC(dOIGOCDGIPI);
		PHKJOKMFHML.sprite = APCFNMEIDEM.JDOODAFMHIC(dOIGOCDGIPI);
		DIDNMLHDHNO.sprite = APCFNMEIDEM.JDOODAFMHIC(dOIGOCDGIPI);
	}

	[CompilerGenerated]
	private void BOKNDHGKCIJ(GameObject NAPOICNDPCB)
	{
		if (Singleton<IKLGPGLPCHM>.Instance.BGMGABCPPFN)
		{
			LoggerHelper.Info("[Chess] 正在请求...");
		}
		else if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			CDOPDPJIFOG();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CJGIMJDDJJN = true;
		Singleton<MessageSystemEx>.Instance.RemoveListener(FAHAJLEKHAM.OnSelectStorePanelItem, LBEJGJMOPAF);
		IOBGBDOCEBB?.MHEEICBDOEE();
		MLGDALKLPII?.MHEEICBDOEE();
		foreach (GBGFEHPAFIO value in JKLDNGDCEBM.Values)
		{
			value.GCOIBHGFMOC();
		}
		ODDKEKFADEO.verticalNormalizedPosition = 1f;
	}

	protected void CDMLEBNBMNF()
	{
		LJEAEDCAHKL();
	}

	private void AGFAGCHLBPB(PKJHEIALINP PAPJDGEPNMB)
	{
		MCKCFJOPCNL = PAPJDGEPNMB;
		foreach (KeyValuePair<PKJHEIALINP, GBGFEHPAFIO> item in JKLDNGDCEBM)
		{
			item.Value.LECFCNOGMBM(item.Key != MCKCFJOPCNL);
		}
		switch (MCKCFJOPCNL)
		{
		case PKJHEIALINP.Buy:
			BLENBFEBMHI(PDGHJKEJCEK.BuyOverview);
			break;
		case PKJHEIALINP.Sell:
			BLENBFEBMHI(PDGHJKEJCEK.SellOverview);
			break;
		}
	}

	[CompilerGenerated]
	private void PLKALNPBBDB(GameObject NAPOICNDPCB)
	{
		AHGLFPBHGNB();
	}

	private void CDOPDPJIFOG()
	{
		uint cPNDFIDKOMJ = Singleton<IKLGPGLPCHM>.Instance.CPNDFIDKOMJ;
		uint num = Singleton<IKLGPGLPCHM>.Instance.ACMOKGCFKGC();
		if (cPNDFIDKOMJ < num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660167));
			return;
		}
		MessageBox.CEBEEOFFCCD(HMLAOFLAHJB, HOMJKCMHFCE.OEFJKLGKDEC(660173), () =>
		{
			Singleton<IKLGPGLPCHM>.Instance.GBHOCMELJPA(DCEJBBHADLK: false, (int ACLKPJIAEPK) =>
			{
				if (!ACLKPJIAEPK.PDGJBGCPCDD())
				{
					Singleton<IKLGPGLPCHM>.Instance.HLIFMPEAOFM();
					Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
				}
				else
				{
					Singleton<IKLGPGLPCHM>.Instance.INCLDHLDOCJ(HKHMJEHONJA: false);
					HFKCFAOAJPN();
				}
			});
		});
	}

	private void PBJAAKKFACH()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessPauseDialog, true);
	}

	private void LBEJGJMOPAF(FPBCEDOHOLD FKPCIPALPIM)
	{
		LNAEBKNBCLO = FKPCIPALPIM;
		switch (MCKCFJOPCNL)
		{
		case PKJHEIALINP.Buy:
			BLENBFEBMHI(PDGHJKEJCEK.BuyDetail);
			break;
		case PKJHEIALINP.Sell:
			BLENBFEBMHI(PDGHJKEJCEK.SellDetail);
			break;
		}
	}

	protected void EEBDGNBKAHC()
	{
		foreach (PKJHEIALINP value in Enum.GetValues(typeof(PKJHEIALINP)))
		{
			GBGFEHPAFIO gBGFEHPAFIO = new GBGFEHPAFIO(PJELKAAHGML.AGKMMNILDEP());
			gBGFEHPAFIO.CEJLOKCKGEN(value);
			gBGFEHPAFIO.NACJGPJCCJF(AGFAGCHLBPB);
			JKLDNGDCEBM.Add(value, gBGFEHPAFIO);
		}
	}
}
