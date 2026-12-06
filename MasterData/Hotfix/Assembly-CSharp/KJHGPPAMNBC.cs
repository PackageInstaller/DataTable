using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.SDK;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KJHGPPAMNBC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum GLEONBOCKDL
	{
		None = 0,
		PlayerInfo = 1,
		Barrack = 12000,
		Gacha = 13000,
		Store = 16000,
		Repository = 17000,
		Archives = 20000,
		Checkin = 26002,
		OutfitCollection = 45001,
		Mail = 21000,
		Notice = 22000,
		Battlepass = 29101,
		Activity = 30001,
		BattleSim = 10999,
		BattleDaily = 10998,
		BattleTemporary = 10997,
		BattleMainEasy = 11001,
		RecentActivity = 29202,
		TeachPPT = 36001,
		Community = 30002,
		Friend = 23000,
		Guild = 19000,
		Recreationdeck = 15200,
		Formation = 41002,
		Lobby = 44001
	}

	public bool IHEIJKAGIKA = true;

	private List<string> BAHMDMPOBAA = new List<string>
	{
		"Main/Activity", "Main/Barracks", "Main/PlayerInfo", "Main/TeachPPT", "Main/Mail", "Main/Repository", "Main/BattlePass", "Main/Store", "Main/Archives", "Main/Notice",
		"Main/NewCardBackground", "Main/RecentActivity", "Main/Chapters/StoryBattleStage", "Main/Chapters/SimResourceStageIndex", "Main/Chapters/SimulateBattle", "Main/Community", "Main/SocialHub", "Main/Guild/ChatEntryInGuild", "Main/Guild", "Main/Recreationdeck",
		"Main/Chapters", "Main/OnlyLobby"
	};

	private bool NCBKICPGAGB;

	private bool DODIOJALIDM;

	private AJKNCHEJGEA FMPBHNLLGHF;

	private bool BACGNEOEOPF;

	private Dictionary<GLEONBOCKDL, HKOLINKKINI.BKJICKJCNKP> HABOAPFCCHG = new Dictionary<GLEONBOCKDL, HKOLINKKINI.BKJICKJCNKP>();

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GDAFPBPJKPG;

	private Text KHGHOLHKKCM;

	private Text GAPBBEOBNKF;

	private GFButton LJHOJBNIPLB;

	private Image ACFECLEGEHJ;

	private SmoothMask EKHJOEKNPCP;

	private RectTransform BJNGCPBGLAK;

	private RectTransform LFNIOCFMDGM;

	private RectTransform LLGDBAECAJF;

	private RectTransform GBHBILDFCJG;

	private RectTransform DGOEHNLFOCN;

	private RectTransform ANNFECJMFNM;

	private RectTransform POOAFLHDGOA;

	private RectTransform DANEGGNLLID;

	private ScrollListChild JDENIPKOOCE;

	private RectTransform IAJPECLMKHL;

	private ScrollListChild FIKDKHOBKKD;

	private RectTransform AJICGEMDODC;

	private RectTransform JAPELCIBOFF;

	private RectTransform PKDJCPFFKCO;

	private Animator LPKKGANKEML;

	private Text FALHNOGCJGO;

	private RectTransform CKIMNCEKIPP;

	private Image NGJDMLNEAKG;

	private RectTransform MPHCPDEGMGF;

	private RectTransform NGBJNMOMJOC;

	private RectTransform EOHKHMDPCFD;

	private RectTransform OLFDCPEMDHH;

	private RectTransform FEFMAFELLDN;

	private void MDEIPODANFN()
	{
		if (!(EANLGNOHIBE.gameObject == null) && HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Activity) && !(HABOAPFCCHG.get_Item(GLEONBOCKDL.Activity).CMKFLNLEABM == null))
		{
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(30001u);
			bool flag2 = Singleton<AGGGDPHMFMI>.Instance.MPFMAJLCFGE();
			HABOAPFCCHG.get_Item(GLEONBOCKDL.Activity).CMKFLNLEABM.gameObject.KLCJCELOAKB(flag & flag2);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		LJHOJBNIPLB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PlayerAvatar");
		ACFECLEGEHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_PlayerAvatar");
		EKHJOEKNPCP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImage_PlayerExp");
		BJNGCPBGLAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPointAvatar");
		LFNIOCFMDGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerAvatar");
		LLGDBAECAJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_MonthCard");
		GBHBILDFCJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Gacha");
		DGOEHNLFOCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Shop");
		ANNFECJMFNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Archives");
		POOAFLHDGOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Repository");
		DANEGGNLLID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Barrack");
		JDENIPKOOCE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabSwitch");
		IAJPECLMKHL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_RecentActivity");
		FIKDKHOBKKD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpHudBottom");
		AJICGEMDODC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chat");
		JAPELCIBOFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_Chat");
		PKDJCPFFKCO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChatInfo");
		LPKKGANKEML = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChatText");
		FALHNOGCJGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChatText");
		CKIMNCEKIPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChatTitle");
		NGJDMLNEAKG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_AvatarFrame");
		MPHCPDEGMGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivitieOpen");
		NGBJNMOMJOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_DormEntrance");
		EOHKHMDPCFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Battle");
		OLFDCPEMDHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DynamicHead");
		FEFMAFELLDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DynamicHeadFrame");
	}

	private void BJPJIJJDPFC(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Recreationdeck))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Recreationdeck);
			if (!(text == ""))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
			return;
		}
		KOLLBCBJPCF?.BMEMGGNDHLN();
		DKJLAHHEPNA(0f);
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xED*/;
		});
	}

	private void EHEJJLLGLCE(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(41002))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
		}
	}

	private void FNHOIPPPNIL()
	{
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Activity))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Activity).LLEGIIIFCBI, "Main/Activity", (string LJOKKHADJFE, int INBEPFFJIJG) =>
			{
				MDEIPODANFN();
			});
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Barrack))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Barrack).LLEGIIIFCBI, "Main/Barracks");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.PlayerInfo))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.PlayerInfo).LLEGIIIFCBI, "Main/PlayerInfo");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.TeachPPT))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.TeachPPT).LLEGIIIFCBI, "Main/TeachPPT");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Mail))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Mail).LLEGIIIFCBI, "Main/Mail");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.OutfitCollection))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.OutfitCollection).LLEGIIIFCBI, "Main/OutfitCollection");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Repository))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Repository).LLEGIIIFCBI, "Main/Repository");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Battlepass))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Battlepass).LLEGIIIFCBI, "Main/BattlePass");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Store))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Store).LLEGIIIFCBI, "Main/Store");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Archives))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Archives).LLEGIIIFCBI, "Main/Archives");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Notice))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Notice).LLEGIIIFCBI, "Main/Notice");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.RecentActivity))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.RecentActivity).LLEGIIIFCBI, "Main/RecentActivity");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.BattleMainEasy))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleMainEasy).LLEGIIIFCBI, "Main/Chapters");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.BattleDaily))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleDaily).LLEGIIIFCBI, "Main/Chapters/SimResourceStageIndex");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.BattleSim))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleSim).LLEGIIIFCBI, "Main/Chapters/SimulateBattle");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Community))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Community).LLEGIIIFCBI, "Main/Community");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Friend))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Friend).LLEGIIIFCBI, "Main/SocialHub");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Guild))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Guild).LLEGIIIFCBI, "Main/Guild");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Recreationdeck))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Recreationdeck).LLEGIIIFCBI, "Main/Recreationdeck");
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Lobby))
		{
			UIRedPointWatcher.FNHOIPPPNIL(HABOAPFCCHG.get_Item(GLEONBOCKDL.Lobby).LLEGIIIFCBI, "Main/OnlyLobby");
		}
	}

	private void LJFALDAGKCI(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(10999))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				EJMLHLEFBMP dataById = LKPKEOCIFAI.LDBAGHEAJAE.GetDataById(10999L);
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.HJKPCMBFLKK);
			});
		}
	}

	private void HFNPDHIHHLB()
	{
		LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM);
		IFFHGPEIJDB()?.IEHELNOGDLE();
	}

	private void IGDODANMDNF(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(26002) && !DODIOJALIDM)
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			BPFCJBEBMJD(JLDANEKNAAH: false);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<BLFOMBOIOLM>.Instance.LBKCPMMGAKD();
			});
		}
	}

	private void DAJDKLIPEEE(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(20000))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
		}
	}

	private void INFPBDCBPIO()
	{
		HABOAPFCCHG.Clear();
		JMPLEOBDJOE();
		FCLHMHCFNFP();
		ILIKGDLHFKI();
		CDINHFAGNLN();
		AJICGEMDODC.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
	}

	private void CGKDPFNPBHP(HKOLINKKINI.BKJICKJCNKP HLIPHBIPNJE)
	{
		if (HLIPHBIPNJE.DMIOBCMDCGG != 0)
		{
			bool flag = NKMGHFOFNDB(HLIPHBIPNJE.DMIOBCMDCGG);
			if (HLIPHBIPNJE.DMIOBCMDCGG == 10997)
			{
				MAKGECFLEKF(flag);
			}
			else
			{
				HLIPHBIPNJE.HOBEMOAPPDO?.SetBool("Unlock", !flag);
			}
		}
	}

	private void DNNLNFLEMFD(GameObject PJIBLJBPEAO)
	{
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(21000) || DODIOJALIDM)
		{
			return;
		}
		KOLLBCBJPCF?.BMEMGGNDHLN();
		DKJLAHHEPNA(0f);
		BPFCJBEBMJD(JLDANEKNAAH: false);
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			Singleton<BPFIACAHPME>.Instance.NPLADIPBHDM((int o) =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
		});
	}

	private void HNMAMFADBBE(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(19000) && Singleton<BGOLELMCJCK>.Instance.JOOBFFIAAOM(KHGIGPAOPDF: true))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<BGOLELMCJCK>.Instance.ELEDMLNOOIE();
			});
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		OHAGNAIBKPJ();
		HFNPDHIHHLB();
	}

	private void CFCPHOOPCEL(GameObject PJIBLJBPEAO)
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100027) == 1 && !Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(22000) && !DODIOJALIDM)
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			BPFCJBEBMJD(JLDANEKNAAH: false);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPostBrowser);
			});
		}
	}

	private void KAINGPKAIFK(KeyCode CLPIBAHMDDP, GLEONBOCKDL HLIPHBIPNJE)
	{
		if (HABOAPFCCHG.TryGetValue(HLIPHBIPNJE, out var value))
		{
			KOLLBCBJPCF.FIEKLPCOAKP(CLPIBAHMDDP, value.CMKFLNLEABM);
		}
	}

	private void GKMGCILNFFK(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(17000))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		INFPBDCBPIO();
		EAIELJDFLDI();
		PEFEECLIDJG();
		FNHOIPPPNIL();
	}

	private CLGELBDAINI IFFHGPEIJDB()
	{
		return Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as CLGELBDAINI;
	}

	private void JMPLEOBDJOE()
	{
		foreach (KeyValuePair<GLEONBOCKDL, string> item in new Dictionary<GLEONBOCKDL, string>
		{
			[GLEONBOCKDL.Community] = "BBS",
			[GLEONBOCKDL.TeachPPT] = "PPT",
			[GLEONBOCKDL.Checkin] = "CheckIn",
			[GLEONBOCKDL.OutfitCollection] = "Handbook",
			[GLEONBOCKDL.Mail] = "Mail",
			[GLEONBOCKDL.Notice] = "Post",
			[GLEONBOCKDL.Battlepass] = "BP",
			[GLEONBOCKDL.Activity] = "Activity"
		})
		{
			if ((item.Key != GLEONBOCKDL.Community || !KBEBLHEANKM.LHPJEEKKJCE()) && (item.Key != GLEONBOCKDL.Notice || Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100027) == 1) && (item.Key != GLEONBOCKDL.Activity || Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100029) == 1) && (item.Key != GLEONBOCKDL.Friend || Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(23000) == 1) && (item.Key != GLEONBOCKDL.Guild || Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(50000) == 1))
			{
				HKOLINKKINI.GGAFHHBNOFM gGAFHHBNOFM = new HKOLINKKINI.GGAFHHBNOFM();
				gGAFHHBNOFM.LPGHBBNLIFA(JDENIPKOOCE, (uint)item.Key, item.Value);
				HABOAPFCCHG.Add(item.Key, gGAFHHBNOFM);
			}
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Battlepass))
		{
			bool flag = Singleton<AFAFONNFOPA>.Instance.LKGHDPDFPGJ();
			HABOAPFCCHG.get_Item(GLEONBOCKDL.Battlepass).CMKFLNLEABM.gameObject.KLCJCELOAKB(flag && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(29101u));
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Guild))
		{
			bool flag2 = Singleton<BGOLELMCJCK>.Instance.JOOBFFIAAOM();
			HABOAPFCCHG.get_Item(GLEONBOCKDL.Guild).CMKFLNLEABM.gameObject.KLCJCELOAKB(flag2 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(19000u));
		}
	}

	private void PMLLEPKACHO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OHAGNAIBKPJ();
		EHGDNHLENON();
	}

	private void EHGDNHLENON()
	{
		foreach (KeyValuePair<GLEONBOCKDL, HKOLINKKINI.BKJICKJCNKP> item in HABOAPFCCHG)
		{
			CGKDPFNPBHP(item.Value);
		}
	}

	private void CKIMPKPABEG(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(12000))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			if (Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == EBENCENPCAO.BGGGBIECFDL)
			{
				NCBKICPGAGB = true;
			}
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				BarrackHelper.JNODPEICECO.IFCMBCDCDEO();
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrPowerUpPanelV3);
			});
		}
	}

	private void PAKAFEEIFAC(GameObject PJIBLJBPEAO)
	{
		if (!BACGNEOEOPF)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(210005));
		}
		else if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(10997))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				PICGKEGKANA lCHDHKPOFMB = new PICGKEGKANA
				{
					DDAFKJLJKMB = 1u,
					DEJHKFNMLIE = 5u
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleIndexPanel, lCHDHKPOFMB);
			});
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		NCBKICPGAGB = true;
		DKJLAHHEPNA(0f);
		KOLLBCBJPCF?.BMEMGGNDHLN();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void IEJBABDCJJE(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001 && Singleton<PDAFHONNGIH>.Instance.GDDINOJELIL(MKLNFGLDDGM: true))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<PDAFHONNGIH>.Instance.KANDPMCOBNL();
			});
		}
	}

	[CompilerGenerated]
	private void GJKMFJFDNMJ(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		Singleton<AFAFONNFOPA>.Instance.POIPADNFMPF();
		KOLLBCBJPCF?.BMEMGGNDHLN();
		DKJLAHHEPNA(0f);
		BPFCJBEBMJD(JLDANEKNAAH: false);
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			if (3 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Unknown opcode: 0xC8*/;
		});
	}

	private void KIMLGGGBJFJ(GameObject PJIBLJBPEAO)
	{
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(29101) || DODIOJALIDM)
		{
			return;
		}
		if (Singleton<AFAFONNFOPA>.Instance.LKGHDPDFPGJ())
		{
			Singleton<AFAFONNFOPA>.Instance.JHNLMAPOJPH((int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<AFAFONNFOPA>.Instance.POIPADNFMPF();
					KOLLBCBJPCF?.BMEMGGNDHLN();
					DKJLAHHEPNA(0f);
					BPFCJBEBMJD(JLDANEKNAAH: false);
					HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
					{
						if (3 == 0)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0006: Unknown opcode: 0xC8*/;
					});
				}
			});
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113047));
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OHAGNAIBKPJ();
		HFNPDHIHHLB();
	}

	private void ILIKGDLHFKI()
	{
		List<EJMLHLEFBMP> list = LKPKEOCIFAI.LDBAGHEAJAE.GetList();
		list.Sort((EJMLHLEFBMP a, EJMLHLEFBMP b) => a.IEHIOEDNFAH.CompareTo(b.IEHIOEDNFAH));
		List<EJMLHLEFBMP> list2 = new List<EJMLHLEFBMP>();
		for (int num = 0; num < list.Count; num++)
		{
			EJMLHLEFBMP eJMLHLEFBMP = list.get_Item(num);
			if (eJMLHLEFBMP.PAPJDGEPNMB == 3)
			{
				list2.Add(eJMLHLEFBMP);
			}
		}
		IAJPECLMKHL.KJKHOEOBEPE(JLDANEKNAAH: false);
		long num2 = 11001L;
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			EJMLHLEFBMP eJMLHLEFBMP2 = list2.get_Item(num3);
			if (((ulong)eJMLHLEFBMP2.IHCHOJFOAAJ == 23000 && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(23000) != 1) || ((ulong)eJMLHLEFBMP2.IHCHOJFOAAJ == 19000 && Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(50000) != 1) || eJMLHLEFBMP2.IHCHOJFOAAJ == num2)
			{
				continue;
			}
			if (eJMLHLEFBMP2.IHCHOJFOAAJ == 29202)
			{
				HKOLINKKINI.BKJICKJCNKP bKJICKJCNKP = new HKOLINKKINI.BKJICKJCNKP();
				bKJICKJCNKP.DMIOBCMDCGG = eJMLHLEFBMP2.IHCHOJFOAAJ;
				bKJICKJCNKP.CMKFLNLEABM = IAJPECLMKHL.Find("Root").GetComponent<GFButton>();
				bKJICKJCNKP.HOBEMOAPPDO = IAJPECLMKHL.Find("Root").GetComponent<Animator>();
				bKJICKJCNKP.HOBEMOAPPDO.SetBool("Unlock", Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.RecentActivity));
				bKJICKJCNKP.LLEGIIIFCBI = bKJICKJCNKP.CMKFLNLEABM.transform.Find("Trans_RedPoint").GetComponent<RectTransform>();
				IAJPECLMKHL.KJKHOEOBEPE(JLDANEKNAAH: true);
				HABOAPFCCHG.Add(GLEONBOCKDL.RecentActivity, bKJICKJCNKP);
				continue;
			}
			HKOLINKKINI.IDDFGHFCDFM iDDFGHFCDFM = new HKOLINKKINI.IDDFGHFCDFM();
			iDDFGHFCDFM.LPGHBBNLIFA(FIKDKHOBKKD, eJMLHLEFBMP2.IHCHOJFOAAJ, eJMLHLEFBMP2.LOFOELMBDBM.EFBNCCHMFCE);
			HABOAPFCCHG.Add((GLEONBOCKDL)eJMLHLEFBMP2.IHCHOJFOAAJ, iDDFGHFCDFM);
			if (eJMLHLEFBMP2.IHCHOJFOAAJ == 10997)
			{
				if (HHAPOIFGEMN.NCICHELCNFC())
				{
					iDDFGHFCDFM.AMGEEMKONGM.KLCJCELOAKB(JMIBAFKJDJF: false);
					continue;
				}
				MAKGECFLEKF(NKMGHFOFNDB(eJMLHLEFBMP2.IHCHOJFOAAJ));
				iDDFGHFCDFM.AMGEEMKONGM.KLCJCELOAKB(JMIBAFKJDJF: true);
			}
		}
		HKOLINKKINI.IDDFGHFCDFM iDDFGHFCDFM2 = new HKOLINKKINI.IDDFGHFCDFM();
		EJMLHLEFBMP dataById = LKPKEOCIFAI.LDBAGHEAJAE.GetDataById(num2);
		iDDFGHFCDFM2.LPGHBBNLIFA(FIKDKHOBKKD, dataById.IHCHOJFOAAJ, dataById.LOFOELMBDBM.EFBNCCHMFCE, EOHKHMDPCFD);
		iDDFGHFCDFM2.AMGEEMKONGM.transform.SetSiblingIndex(list2.Count);
		HABOAPFCCHG.Add(GLEONBOCKDL.BattleMainEasy, iDDFGHFCDFM2);
	}

	private void BPFCJBEBMJD(bool JLDANEKNAAH)
	{
		IFFHGPEIJDB()?.HMDDKPINEJH(JLDANEKNAAH);
	}

	private unsafe bool NKMGHFOFNDB(uint BIHGBDDFFIH)
	{
		//IL_0002: Invalid comparison between Unknown and Obj
		object obj = Unsafe.Read<object>((void*)4);
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0004: Stack underflow*/) <= Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/] = (short)/*Error near IL_000a: Stack underflow*/;
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0x24*/;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		DKJLAHHEPNA(1f);
		OHAGNAIBKPJ();
		HFNPDHIHHLB();
		EHGDNHLENON();
		LHONBKLMPGA();
		BPFCJBEBMJD(JLDANEKNAAH: true);
		foreach (string item in BAHMDMPOBAA)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(item);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass/Task");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass/Main");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass/Collection");
		MPHCPDEGMGF.gameObject.KLCJCELOAKB(Singleton<MGAKAMGODCN>.Instance.OHOCEAENMAO() != 3 && Singleton<MGAKAMGODCN>.Instance.HLPBHBNBAJL());
		IFFHGPEIJDB().NBHMHMBKFDF();
	}

	public KJHGPPAMNBC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		IFGEENAEJBN = false;
	}

	[CompilerGenerated]
	private void PAEOFIACBCD(string LJOKKHADJFE, int INBEPFFJIJG)
	{
		MDEIPODANFN();
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2020u, PMLLEPKACHO);
		Singleton<MessageSystemEx>.Instance.AddListener(5017u, POFLECJBOCM);
	}

	private void BBBBEAHBMJA(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(13000))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaMainPanel, true);
			});
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OHAGNAIBKPJ();
		HFNPDHIHHLB();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		Transform transform = MLLNNPOCEDM.transform.Find("Root");
		if (transform != null)
		{
			MDEIPODANFN();
			DODIOJALIDM = true;
			FMPBHNLLGHF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				DODIOJALIDM = false;
			});
			transform.GetComponent<Animator>()?.SetTrigger("FadeIn");
		}
		BPFCJBEBMJD(JLDANEKNAAH: true);
	}

	protected override float GOHGCLHMAKJ()
	{
		if (NCBKICPGAGB)
		{
			return 0.01f;
		}
		return 0f;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		if (NCBKICPGAGB)
		{
			NCBKICPGAGB = false;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DKJLAHHEPNA(0f);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2020u, PMLLEPKACHO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5017u, POFLECJBOCM);
		foreach (KeyValuePair<GLEONBOCKDL, HKOLINKKINI.BKJICKJCNKP> item in HABOAPFCCHG)
		{
			if (item.Key != GLEONBOCKDL.BattleMainEasy)
			{
				item.Value.MHEEICBDOEE();
			}
		}
		HABOAPFCCHG.Clear();
		BPFCJBEBMJD(JLDANEKNAAH: false);
		if (FMPBHNLLGHF != null)
		{
			FMPBHNLLGHF.OFCHJEBIIKP();
			FMPBHNLLGHF = null;
			DODIOJALIDM = false;
		}
	}

	private void OHAGNAIBKPJ()
	{
		KHGHOLHKKCM.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		uint num = Singleton<AccountNetCmdHandler>.Instance.HBKAIPKJONM();
		if (num == 0 || num == LKPKEOCIFAI.HJEOEEHIBHG.NLAOMNEIFFE)
		{
			NGJDMLNEAKG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		else
		{
			NGJDMLNEAKG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			JHGMLCBBPHM.FNOACFNLKJI(NGJDMLNEAKG, FEFMAFELLDN, num);
		}
		JHGMLCBBPHM.HKNFIHOKLMN(ACFECLEGEHJ, OLFDCPEMDHH, Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO?.GDCAAELMKBE ?? 0, Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Female);
		GAPBBEOBNKF.text = Singleton<AccountNetCmdHandler>.Instance.GetLevel().ToString();
		EKHJOEKNPCP.FillAmount = Singleton<AccountNetCmdHandler>.Instance.DPAOBPBONMP();
		LLGDBAECAJF.gameObject.KLCJCELOAKB(Singleton<AccountNetCmdHandler>.Instance.KNKHBGHONKN());
	}

	private void KDLONDCKMAG(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(10998))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				EJMLHLEFBMP dataById = LKPKEOCIFAI.LDBAGHEAJAE.GetDataById(10998L);
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.HJKPCMBFLKK);
			});
		}
	}

	private void AAFDLIPMDPL(GameObject PJIBLJBPEAO)
	{
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(23000))
		{
			return;
		}
		Singleton<PDAFHONNGIH>.Instance.HCGNIFBJPLO((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001 && Singleton<PDAFHONNGIH>.Instance.GDDINOJELIL(MKLNFGLDDGM: true))
			{
				KOLLBCBJPCF?.BMEMGGNDHLN();
				DKJLAHHEPNA(0f);
				HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
				{
					Singleton<PDAFHONNGIH>.Instance.KANDPMCOBNL();
				});
			}
		});
	}

	private void POFLECJBOCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OHAGNAIBKPJ();
	}

	private void KLFPMFPDMBC(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(16000) && Singleton<OILGONAIODM>.Instance.JBNMJLEICCM())
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN();
			});
		}
	}

	private void NLOCAKEFODA(GameObject PJIBLJBPEAO)
	{
		PlayerPrefs.SetString($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_CommunityLogin_{DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.KOEPFFMKOGI}_{DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.DIABDOHFGNK}_{DKPKAKAEJLO.IMEHFOJFKKB.NCLNHAFKGOG.HKGOGPJKHJK}", "save");
		HELGKFALMAF.FJCKNDEFDKB(LKPKEOCIFAI.NFHGNKKDPII.KHCJCODAANG + "?token=" + LOPMFJMEELF.PMPPMDLOMOA(Singlet<PlatformLoginManager>.Instance.Token), DBCBNIIACHO.OutSourceURL);
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Community))
		{
			HABOAPFCCHG.get_Item(GLEONBOCKDL.Community).LLEGIIIFCBI.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
	}

	private void LHONBKLMPGA()
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100027) == 1)
		{
			KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.O, HABOAPFCCHG.get_Item(GLEONBOCKDL.Notice).CMKFLNLEABM);
		}
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.J, HABOAPFCCHG.get_Item(GLEONBOCKDL.Checkin).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.V, HABOAPFCCHG.get_Item(GLEONBOCKDL.Battlepass).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.M, HABOAPFCCHG.get_Item(GLEONBOCKDL.Mail).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.H, HABOAPFCCHG.get_Item(GLEONBOCKDL.OutfitCollection).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.F, HABOAPFCCHG.get_Item(GLEONBOCKDL.Activity).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.D, HABOAPFCCHG.get_Item(GLEONBOCKDL.RecentActivity).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.B, HABOAPFCCHG.get_Item(GLEONBOCKDL.Repository).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.G, HABOAPFCCHG.get_Item(GLEONBOCKDL.Gacha).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.C, HABOAPFCCHG.get_Item(GLEONBOCKDL.Barrack).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.E, HABOAPFCCHG.get_Item(GLEONBOCKDL.Store).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.K, HABOAPFCCHG.get_Item(GLEONBOCKDL.Archives).CMKFLNLEABM);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.I, HABOAPFCCHG.get_Item(GLEONBOCKDL.PlayerInfo).CMKFLNLEABM);
		if (IHEIJKAGIKA)
		{
			KAINGPKAIFK(KeyCode.L, GLEONBOCKDL.Lobby);
		}
		else
		{
			KAINGPKAIFK(KeyCode.L, GLEONBOCKDL.Recreationdeck);
		}
		if (HABOAPFCCHG.TryGetValue(GLEONBOCKDL.Guild, out var value))
		{
			KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.T, value.CMKFLNLEABM);
		}
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
	}

	private unsafe void CFDFJBDGLPM(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby))
		{
			string text = HOMJKCMHFCE.MLEHGIHHCMN(PIMBOIHDNAI.Lobby);
			if (!(text == ""))
			{
				PDOCNHDPILG.DLPJCGHFIBL(text);
			}
			return;
		}
		KOLLBCBJPCF?.BMEMGGNDHLN();
		DKJLAHHEPNA(0f);
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			//IL_0002: Invalid comparison between Unknown and F8
			if ((double)/*Error near IL_0004: Stack underflow*/ <= *(double*)5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Unknown opcode: 0xAD*/;
		});
	}

	private void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
		IFFHGPEIJDB()?.DKJLAHHEPNA(IMBDBDFDNLH);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void EIAKFOEJACN(object BPHHALPPCME)
	{
		DODIOJALIDM = false;
	}

	protected override float JOAAKFCOFED()
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().LLODOHKONNJ.NHKPCEKHMKG == 554)
		{
			return 0.01f;
		}
		return 0f;
	}

	private void ADJLGOHJHIO(GameObject PJIBLJBPEAO)
	{
		KOLLBCBJPCF?.BMEMGGNDHLN();
		DKJLAHHEPNA(0f);
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidePPTDialog, new OIEOAAKHNDM
			{
				NIGNAOPNOIE = 0u,
				CEDDLMPJLJD = false
			});
		});
	}

	private unsafe void JKJCLDFBNLI(GameObject PJIBLJBPEAO)
	{
		if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(29202))
		{
			return;
		}
		KOLLBCBJPCF?.BMEMGGNDHLN();
		DKJLAHHEPNA(0f);
		HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
		{
			//IL_0002: Invalid comparison between Unknown and I
			if ((nint)/*Error near IL_0004: Stack underflow*/ != (nint)5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (Unsafe.Read<object>((void*)(nint)/*Error near IL_0007: Stack underflow*/) == null)
			{
				/*Error: Invalid branch target*/;
			}
			((IntPtr[])/*Error near IL_0010: Stack underflow*/)[1529160738] = (IntPtr)/*Error near IL_000e: ldarg 2 (out-of-bounds)*/;
			if (/*Error near IL_0011: Stack underflow*/ == /*Error near IL_0011: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0013: Read out of bounds.*/;
		});
	}

	private void FMCMPJIPPLO(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(45001) && !DODIOJALIDM)
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			BPFCJBEBMJD(JLDANEKNAAH: false);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
		}
	}

	private void MAKGECFLEKF(bool MKEAFHKCNOO)
	{
		BACGNEOEOPF = false;
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(5L);
		if (dataById != null && dataById.GILKJABBCCK.Count > 0)
		{
			for (int i = 0; i < dataById.GILKJABBCCK.Count; i++)
			{
				AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.GILKJABBCCK[i]);
				if (dataById2 != null)
				{
					FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.JCBIJCJMMHJ);
					if (dataById3 != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById3.PJGLDKEOBNI && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById3.DPNEGCDHJHI)
					{
						BACGNEOEOPF = true;
						break;
					}
				}
			}
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.BattleTemporary))
		{
			if (!MKEAFHKCNOO && BACGNEOEOPF)
			{
				HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleTemporary).HOBEMOAPPDO?.SetBool("Unlock", value: true);
			}
			else
			{
				HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleTemporary).HOBEMOAPPDO?.SetBool("Unlock", value: false);
			}
		}
	}

	private void CDINHFAGNLN()
	{
		HKOLINKKINI.BKJICKJCNKP bKJICKJCNKP = new HKOLINKKINI.BKJICKJCNKP();
		bKJICKJCNKP.DMIOBCMDCGG = 0u;
		bKJICKJCNKP.CMKFLNLEABM = LJHOJBNIPLB;
		bKJICKJCNKP.LLEGIIIFCBI = BJNGCPBGLAK;
		HABOAPFCCHG.Add(GLEONBOCKDL.PlayerInfo, bKJICKJCNKP);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.PlayerInfo) && HABOAPFCCHG.get_Item(GLEONBOCKDL.PlayerInfo).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.PlayerInfo).CMKFLNLEABM).onClick = MOFPEDHBDHH;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Gacha) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Gacha).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Gacha).CMKFLNLEABM).onClick = BBBBEAHBMJA;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Barrack) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Barrack).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Barrack).CMKFLNLEABM).onClick = CKIMPKPABEG;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Store) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Store).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Store).CMKFLNLEABM).onClick = KLFPMFPDMBC;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Archives) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Archives).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Archives).CMKFLNLEABM).onClick = DAJDKLIPEEE;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Repository) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Repository).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Repository).CMKFLNLEABM).onClick = GKMGCILNFFK;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Notice) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Notice).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Notice).CMKFLNLEABM).onClick = CFCPHOOPCEL;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Mail) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Mail).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Mail).CMKFLNLEABM).onClick = DNNLNFLEMFD;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.OutfitCollection) && HABOAPFCCHG.get_Item(GLEONBOCKDL.OutfitCollection).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.OutfitCollection).CMKFLNLEABM).onClick = FMCMPJIPPLO;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Checkin) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Checkin).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Checkin).CMKFLNLEABM).onClick = IGDODANMDNF;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Battlepass) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Battlepass).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Battlepass).CMKFLNLEABM).onClick = KIMLGGGBJFJ;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Activity) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Activity).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Activity).CMKFLNLEABM).onClick = DPONBBGKGDL;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Community) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Community).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Community).CMKFLNLEABM).onClick = NLOCAKEFODA;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.BattleSim) && HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleSim).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleSim).CMKFLNLEABM).onClick = LJFALDAGKCI;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.BattleDaily) && HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleDaily).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleDaily).CMKFLNLEABM).onClick = KDLONDCKMAG;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.BattleTemporary) && HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleTemporary).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleTemporary).CMKFLNLEABM).onClick = PAKAFEEIFAC;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.BattleMainEasy) && HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleMainEasy).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.BattleMainEasy).CMKFLNLEABM).onClick = MGKECOBIHJG;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.RecentActivity) && HABOAPFCCHG.get_Item(GLEONBOCKDL.RecentActivity).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.RecentActivity).CMKFLNLEABM).onClick = JKJCLDFBNLI;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.TeachPPT) && HABOAPFCCHG.get_Item(GLEONBOCKDL.TeachPPT).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.TeachPPT).CMKFLNLEABM).onClick = ADJLGOHJHIO;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Friend) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Friend).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Friend).CMKFLNLEABM).onClick = AAFDLIPMDPL;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Guild) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Guild).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Guild).CMKFLNLEABM).onClick = HNMAMFADBBE;
		}
		if (IHEIJKAGIKA)
		{
			if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Lobby) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Lobby).CMKFLNLEABM != null)
			{
				MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Lobby).CMKFLNLEABM).onClick = CFDFJBDGLPM;
			}
		}
		else if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Recreationdeck) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Recreationdeck).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Recreationdeck).CMKFLNLEABM).onClick = BJPJIJJDPFC;
		}
		if (HABOAPFCCHG.ContainsKey(GLEONBOCKDL.Formation) && HABOAPFCCHG.get_Item(GLEONBOCKDL.Formation).CMKFLNLEABM != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HABOAPFCCHG.get_Item(GLEONBOCKDL.Formation).CMKFLNLEABM).onClick = EHEJJLLGLCE;
		}
	}

	private void MGKECOBIHJG(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(11001))
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				EJMLHLEFBMP dataById = LKPKEOCIFAI.LDBAGHEAJAE.GetDataById(11001L);
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.HJKPCMBFLKK);
			});
		}
	}

	private void MOFPEDHBDHH(GameObject PJIBLJBPEAO)
	{
		KOLLBCBJPCF?.BMEMGGNDHLN();
		if (Singleton<AccountNetCmdHandler>.Instance.HNLNBLPJINH())
		{
			DKJLAHHEPNA(0f);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				OOKFJGMHLJB.NIJFPKFILIB lCHDHKPOFMB = new OOKFJGMHLJB.NIJFPKFILIB(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoPanel, lCHDHKPOFMB);
			});
		}
	}

	private void FCLHMHCFNFP()
	{
		Dictionary<GLEONBOCKDL, RectTransform> dictionary = new Dictionary<GLEONBOCKDL, RectTransform>
		{
			[GLEONBOCKDL.Gacha] = GBHBILDFCJG,
			[GLEONBOCKDL.Store] = DGOEHNLFOCN,
			[GLEONBOCKDL.Repository] = POOAFLHDGOA,
			[GLEONBOCKDL.Archives] = ANNFECJMFNM,
			[GLEONBOCKDL.Barrack] = DANEGGNLLID
		};
		if (IHEIJKAGIKA)
		{
			dictionary.set_Item(GLEONBOCKDL.Lobby, NGBJNMOMJOC);
		}
		else
		{
			dictionary.set_Item(GLEONBOCKDL.Recreationdeck, NGBJNMOMJOC);
		}
		foreach (KeyValuePair<GLEONBOCKDL, RectTransform> item in dictionary)
		{
			HKOLINKKINI.FFGMAKCCLJH fFGMAKCCLJH = new HKOLINKKINI.FFGMAKCCLJH();
			fFGMAKCCLJH.LPGHBBNLIFA(item.Value.gameObject, (uint)item.Key);
			HABOAPFCCHG.Add(item.Key, fFGMAKCCLJH);
		}
	}

	private void DPONBBGKGDL(GameObject PJIBLJBPEAO)
	{
		if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100029) != 1 || Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(30001) || DODIOJALIDM)
		{
			return;
		}
		if (Singleton<AGGGDPHMFMI>.Instance.MPFMAJLCFGE())
		{
			KOLLBCBJPCF?.BMEMGGNDHLN();
			DKJLAHHEPNA(0f);
			BPFCJBEBMJD(JLDANEKNAAH: false);
			HKOLINKKINI.FGCNFDHGHBN(MLLNNPOCEDM.transform, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityDialog);
			});
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113048));
		}
	}
}
