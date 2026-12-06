using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AVG3DSystem;
using CommonFrameWork;
using GF2.GM;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AGGIKDFMEOO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KOGKBGIHKNI
	{
		public int MNgameId;

		internal void BJOJPKOBBNG(int errCode)
		{
			if (errCode == -1000001)
			{
				Singleton<JBNKCOEAHKC>.Instance.KJCIKGFCDEP = (uint)MNgameId;
				Singleton<GOLDJKONGCB>.Instance.HIEEPMPIBJD();
				Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE = Singleton<JBNKCOEAHKC>.Instance.EDFGEJADKBM;
				Singleton<JBNKCOEAHKC>.Instance.IAJDKKFMHPP((uint)MNgameId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDoodleJumpEnterPanel);
			}
		}

		public KOGKBGIHKNI()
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

	private Button OBKBIDDADGI;

	private Button LHCCHCAFDAB;

	private Button KPAGGHPPOFD;

	private Button LOGKMBNICOB;

	private const string FDFCLAEOPBA = "Assets/ConfigPrefab/Dorm/Prop/Dumpling/Dumpling.prefab";

	private const string LCLPHKPAFAC = "Assets/ConfigPrefab/Dorm/Prop/Tableware/Tableware.prefab";

	private const string GLJJLHOFAMM = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch/Lobby_cook_gold.prefab";

	private const string PLLJBBHCHBJ = "Assets/ArtsResource/Dorm/Prop/Dumpling/Animations_CommanderBuff/Lobby_CommanderHand_Eating_Zhong_Dumpling_Idle.anim";

	private const string HEDIFECPPIK = "Assets/ArtsResource/Dorm/Prop/Tableware/Animations_CommanderBuff/Lobby_CommanderHand_Eating_Xi_Tableware_Idle.anim";

	private const string OCPNCPHCIKJ = "Lobby_Buff_Cook_10";

	private const string KHOCMBBFJHF = "Lobby_Buff_Cook_Empt_10";

	private const string EBPJEINHODA = "Lobby_Buff_Cook_00";

	private const string LFBNMCFNKBE = "Lobby_Buff_Cook_Empt_00";

	private const uint AHKEDFABFHK = 1u;

	private readonly List<GameObject> CBJGINEKKLC = new List<GameObject>();

	private ExcelGmPanel KPPIPIBAOLF;

	private RectTransform DMJGFDKOPFA;

	private Button OFFLPEGLICP;

	private Button HLDANFKJJEK;

	private Button MCBLJOBKHMM;

	private Button PGKMIBNGBEK;

	private Button JNOKDAFILHP;

	private Button AAMGAIFAOLC;

	private Button IJMDDKPFPMI;

	private Button HPCLPDBDILG;

	private Button CMNJKNKMOMB;

	private Image EHNNDLPNAPK;

	private Button KCPCFMCOKJK;

	private Button AJGOHNMAGOJ;

	private Button KPJNIPLCOJM;

	private Button IIFJFGPDKEE;

	private Button EALINFPEBPP;

	private Button BFOOILLMELK;

	private Button DBGDOOAHBLG;

	private Button JKBGLOJKLAA;

	private InputField PCELPBKFFNM;

	private InputField MEFODCHBNMH;

	private Button GCGIIDFDPPF;

	private InputField KEEPHHIFJFK;

	private Button GNHLIKIGMFC;

	private InputField BFFLIDBBBNK;

	private Button PFILHOLAEMC;

	private Button AHOMFHALKNH;

	private Button OGHGILAJFLI;

	private Button EGBBOELKPEH;

	private InputField DAPCDFKNPBG;

	private Button LFLFGHDJKIJ;

	private Button OANPBNCICEM;

	private Button GIOIGKEBNDN;

	private InputField JOPKGJEJNDB;

	private Button NFKAKDLEBCP;

	private InputField DOEFNHEPEJE;

	private Button PHHDGAJJEOJ;

	private Button KCBLBHLDJFC;

	private Button FCGEOHIKFCC;

	private Button KDDBBBHAPFF;

	private Button PGOHECKCCKJ;

	private Button MALOILJHPAL;

	private RectTransform IHNMAGLHLBB;

	private bool KGABCKEEJMA;

	private Button HPCOLDLFABP;

	private Button ACIGECLGECF;

	private Button FFBKGKBEMME;

	private Button HONMILKEKKP;

	private void GOOHNMHNOLF()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeMainPanel);
	}

	private void IGDDBHFLBFN()
	{
		OBBAHOMKLNP();
		if ((bool)JOPKGJEJNDB)
		{
			int nEJIDECLNML = JOPKGJEJNDB.text.BGEHJPHGIKO();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(nEJIDECLNML);
		}
	}

	private void OOIICDBHOLP()
	{
		Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(1025u);
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
		Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO ILNNHDBMNMF) =>
		{
			Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP()?.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.GM);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(554);
			OBBAHOMKLNP();
		});
	}

	private void FAGHKDKCKCP()
	{
		OBBAHOMKLNP();
		Singleton<FBMILMFLJFI>.Instance.BOLADDIJCOF();
	}

	private void PLJDKIDKMJP()
	{
		OBBAHOMKLNP();
		if (uint.TryParse(DAPCDFKNPBG.text, out var result))
		{
			Singleton<FBMILMFLJFI>.Instance.KNIMLPHPINM(result);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICandyCatchEnterPanel);
		}
	}

	private void DDDIDBADBIJ()
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGetClientVersionPanel);
	}

	private void LOIGLFADEGL()
	{
		OBBAHOMKLNP();
		if ((bool)DOEFNHEPEJE)
		{
			int iHCHOJFOAAJ = DOEFNHEPEJE.text.BGEHJPHGIKO();
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(iHCHOJFOAAJ);
		}
	}

	public void HJKOBMIENGD()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void GNENHOONKCG()
	{
		PlayerPrefs.SetString("MinigameTpsShoot", KEEPHHIFJFK.text);
		OBBAHOMKLNP();
		string[] array = KEEPHHIFJFK.text.Split(' ');
		if (array.Length >= 3)
		{
			uint.TryParse(array[0], out var result);
			uint.TryParse(array[1], out var result2);
			uint.TryParse(array[2], out var result3);
			if (result != 0 && result2 != 0 && result3 != 0)
			{
				uint result4 = 0u;
				if (array.Length >= 4)
				{
					uint.TryParse(array[3], out result4);
				}
				uint result5 = 0u;
				if (array.Length >= 5)
				{
					uint.TryParse(array[4], out result5);
				}
				Singleton<FBMILMFLJFI>.Instance.NDECJIJCGEB(1801u, result, result2, result3, 1u);
			}
		}
		else
		{
			FANDOJJEJKF.JLAGCKLLMEN();
		}
	}

	private void OCMAGCKLLMP()
	{
		OBBAHOMKLNP();
		Singleton<FBMILMFLJFI>.Instance.OPDJJJAIAIL();
	}

	private void KBIHPGNECNC()
	{
		bool flag = DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.TutorialDebug);
		DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.TutorialDebug, !flag);
		MMLNAOKJPCH();
	}

	private void PCALICKNMAF()
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIVideoTestPanel);
	}

	[CompilerGenerated]
	private void NNOHKJLELCF()
	{
		string text = KPAGGHPPOFD.transform.GetComponentInChildren<InputField>().text;
		uint kANBFHACCCK = 0u;
		foreach (LOAFHNPIJMJ item in LKPKEOCIFAI.GOLJKKHFKPG.GetList())
		{
			if (item.PGOIBKFGLIA == text || item.GPEKJDPNFKE == text)
			{
				kANBFHACCCK = item.BJHIGAPDGBP;
				break;
			}
		}
		IPKPLECGOKI(kANBFHACCCK);
		OBBAHOMKLNP();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MMLNAOKJPCH();
	}

	private void NLHNFMHHEKE()
	{
		KOGKBGIHKNI CS_0024_003C_003E8__locals4 = new KOGKBGIHKNI();
		OBBAHOMKLNP();
		CS_0024_003C_003E8__locals4.MNgameId = 3001;
		if ((bool)MEFODCHBNMH)
		{
			CS_0024_003C_003E8__locals4.MNgameId = MEFODCHBNMH.text.BGEHJPHGIKO();
		}
		if (Singleton<JBNKCOEAHKC>.Instance.FHIJJKLFAHG == 0)
		{
			return;
		}
		Singleton<JBNKCOEAHKC>.Instance.EJFPBJBDOGK((int errCode) =>
		{
			if (errCode == -1000001)
			{
				Singleton<JBNKCOEAHKC>.Instance.KJCIKGFCDEP = (uint)CS_0024_003C_003E8__locals4.MNgameId;
				Singleton<GOLDJKONGCB>.Instance.HIEEPMPIBJD();
				Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE = Singleton<JBNKCOEAHKC>.Instance.EDFGEJADKBM;
				Singleton<JBNKCOEAHKC>.Instance.IAJDKKFMHPP((uint)CS_0024_003C_003E8__locals4.MNgameId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDoodleJumpEnterPanel);
			}
		});
	}

	private void ENEFGGBIPCE()
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILevelSelectPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
	}

	private Vector3 NKMOINJJAOP(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		return LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN).JMEMMDFNENH switch
		{
			1u => new Vector3(-27.277f, 17.9847f, -50.1f), 
			2u => new Vector3(-27.277f, 17.8587f, -50.1f), 
			3u => new Vector3(-27.277f, 17.8267f, -50.1f), 
			_ => new Vector3(-27.277f, 17.8267f, -50.1f), 
		};
	}

	private void BJIALGCMNDM()
	{
		KPPIPIBAOLF.FCHGPGONDMM(KGLHBNLBMMA: true);
		EIDPDFOLFJB();
	}

	private void GOMOAEMGDIA()
	{
		for (int num = CBJGINEKKLC.Count - 1; num >= 0; num--)
		{
			if (CBJGINEKKLC.get_Item(num) != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CBJGINEKKLC.get_Item(num));
			}
		}
		CBJGINEKKLC.Clear();
	}

	public void IPKPLECGOKI(uint KANBFHACCCK)
	{
		LKPKEOCIFAI.KFMKALECNJI.ForcePreLoadAll();
		LKPKEOCIFAI.GCCFAOAADKO.ForcePreLoadAll();
		LKPKEOCIFAI.BKAOPPINNMM.ForcePreLoadAll();
		LKPKEOCIFAI.JKHDOMDDFHL.ForcePreLoadAll();
		Vector3 oPADFCOKLIM = Vector3.zero;
		Quaternion lLKOLAIIBDB = Quaternion.identity;
		foreach (KNJIPKOPCLH item in LKPKEOCIFAI.KFMKALECNJI.GetList())
		{
			if (item.IFMOHDAGFMB == KANBFHACCCK)
			{
				KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(item.IAIFFMAPALJ);
				oPADFCOKLIM = HJFIHDFHLNM.NFDAGKBGOFP(dataById);
				Vector3 vector = HJFIHDFHLNM.JHBLCFGLNKI(dataById);
				lLKOLAIIBDB = Quaternion.Euler(vector.x, vector.y, vector.z);
				break;
			}
		}
		foreach (IPBKBCBBFKC item2 in LKPKEOCIFAI.BKAOPPINNMM.GetList())
		{
			if ((from s in item2.EKAKCJAOLPC.Split(':')
				select s.KBPCOLMMOPB()).ToList().get_Item(0) == KANBFHACCCK)
			{
				oPADFCOKLIM = new Vector3((float)item2.BNIGNOEECPP[0], (float)item2.BNIGNOEECPP[1], (float)item2.BNIGNOEECPP[2]);
				lLKOLAIIBDB = Quaternion.Euler((float)item2.JNEIKAAOKFK[0], (float)item2.JNEIKAAOKFK[1], (float)item2.JNEIKAAOKFK[2]);
				break;
			}
		}
		foreach (GAFMNKPDBBB item3 in LKPKEOCIFAI.JKHDOMDDFHL.GetList())
		{
			if (item3.IHCHOJFOAAJ == KANBFHACCCK)
			{
				oPADFCOKLIM = new Vector3((float)item3.PAPLMJCIAEJ[0], (float)item3.PAPLMJCIAEJ[1], (float)item3.PAPLMJCIAEJ[2]);
				lLKOLAIIBDB = Quaternion.Euler((float)item3.KEGHJBDHOCF[0], (float)item3.KEGHJBDHOCF[1], (float)item3.KEGHJBDHOCF[2]);
				break;
			}
		}
		BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(oPADFCOKLIM, lLKOLAIIBDB, Vector3.one);
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(KANBFHACCCK, iKBICKDANDO);
		bIMHIAPDNGO.PMKMNHMBHOP = true;
		bIMHIAPDNGO.HPPLELFEEAN = false;
		Match match = Regex.Match(KANBFHACCCK.ToString(), "(^\\d{4})070\\d{1}$");
		if (match.Success)
		{
			uint num = match.Groups.get_Item(1).Value.KBPCOLMMOPB();
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
			uint gLMELCHINHI = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num)?.DECHLBKEAOK ?? dataById2?.LOOJIMMPAKK ?? 0;
			bIMHIAPDNGO.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
			{
				new BIMHIAPDNGO.NKPEAEEOLKI(num, gLMELCHINHI)
			});
			bIMHIAPDNGO.LEPHAKAHIEA = true;
			bIMHIAPDNGO.CJJPOLJCLFF = NKMOINJJAOP(num);
			bIMHIAPDNGO.CKLOMPDHLLF = new Vector3(0f, 270f, 0f);
			CMPPCEHOMKA(bIMHIAPDNGO, LDFKPHKGOMN(KANBFHACCCK));
		}
		AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
	}

	private void CPAMJFODAID()
	{
		DMJGFDKOPFA.KJKHOEOBEPE(JLDANEKNAAH: true);
		HONMILKEKKP = DMJGFDKOPFA.transform.Find("Root/BtnBack").GetComponent<Button>();
		HPCOLDLFABP = DMJGFDKOPFA.transform.Find("Root/UI_Btn_SentryGM").GetComponent<Button>();
		ACIGECLGECF = DMJGFDKOPFA.transform.Find("Root/UI_Btn_SentryGM1").GetComponent<Button>();
		FFBKGKBEMME = DMJGFDKOPFA.transform.Find("Root/UI_Btn_SentryGM2").GetComponent<Button>();
		if ((bool)HONMILKEKKP)
		{
			HONMILKEKKP.onClick.RemoveAllListeners();
			HONMILKEKKP.onClick.AddListener(() =>
			{
				DMJGFDKOPFA.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
		}
		if ((bool)HPCOLDLFABP)
		{
			HPCOLDLFABP.onClick.RemoveAllListeners();
			HPCOLDLFABP.onClick.AddListener(() =>
			{
				Utils.ForceCrash(ForcedCrashCategory.AccessViolation);
			});
		}
		if ((bool)ACIGECLGECF)
		{
			ACIGECLGECF.onClick.RemoveAllListeners();
			ACIGECLGECF.onClick.AddListener(() =>
			{
			});
		}
		if ((bool)FFBKGKBEMME)
		{
			FFBKGKBEMME.onClick.RemoveAllListeners();
			FFBKGKBEMME.onClick.AddListener(() =>
			{
				LoggerHelper.Error("Sentry LoggerHelper.Error Test Error Gm ...");
			});
		}
	}

	private void JPNGMNBJJMP()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarKovCommandGMDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	protected override void JGJOPCJFIDH()
	{
		OBBAHOMKLNP();
	}

	[CompilerGenerated]
	private void IJELGPCGKHA(IMHOCDOPHBO ILNNHDBMNMF)
	{
		Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP()?.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.GM);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(554);
		OBBAHOMKLNP();
	}

	protected override void FAGHHFMMNLH()
	{
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		KPPIPIBAOLF = component.GMBACJEEACH<ExcelGmPanel>("mExcelGmPanel_GMCommandList");
		OFFLPEGLICP = component.GMBACJEEACH<Button>("mBtn_Back");
		PGKMIBNGBEK = component.GMBACJEEACH<Button>("mBtn_BtnLogOut");
		RectTransform rectTransform = component.GMBACJEEACH<RectTransform>("mTrans_Content");
		HLDANFKJJEK = rectTransform.Find("UI_Btn_StageList").GetComponent<Button>();
		MCBLJOBKHMM = rectTransform.Find("UI_Btn_GMList").GetComponent<Button>();
		JNOKDAFILHP = rectTransform.Find("UI_VideoTest").GetComponent<Button>();
		AAMGAIFAOLC = rectTransform.Find("UI_AudioChecker").GetComponent<Button>();
		HPCLPDBDILG = rectTransform.Find("UI_Btn_AutoLevelTest").GetComponent<Button>();
		CMNJKNKMOMB = rectTransform.Find("UI_Btn_MonopolyTest").GetComponent<Button>();
		AJGOHNMAGOJ = rectTransform.Find("UI_Btn_Bugly").GetComponent<Button>();
		IJMDDKPFPMI = rectTransform.Find("UI_Jump360").GetComponent<Button>();
		KPJNIPLCOJM = rectTransform.Find("UI_Btn_VowAni").GetComponent<Button>();
		IIFJFGPDKEE = rectTransform.Find("UI_Btn_ActivityDungeon").GetComponent<Button>();
		EALINFPEBPP = rectTransform.Find("UI_Btn_BattleVictory").GetComponent<Button>();
		GIOIGKEBNDN = rectTransform.Find("UI_Btn_OpenUI").GetComponent<Button>();
		JOPKGJEJNDB = rectTransform.Find("UI_Btn_OpenUI/InputField").GetComponent<InputField>();
		NFKAKDLEBCP = rectTransform.Find("UI_Btn_Jump").GetComponent<Button>();
		DOEFNHEPEJE = rectTransform.Find("UI_Btn_Jump/InputField").GetComponent<InputField>();
		BFOOILLMELK = rectTransform.Find("UI_Btn_MinigameTest").GetComponent<Button>();
		PCELPBKFFNM = rectTransform.Find("UI_Btn_MinigameTest/InputField").GetComponent<InputField>();
		DBGDOOAHBLG = rectTransform.Find("UI_Btn_MiniDoodle").GetComponent<Button>();
		MEFODCHBNMH = rectTransform.Find("UI_Btn_MiniDoodle/InputField").GetComponent<InputField>();
		JKBGLOJKLAA = rectTransform.Find("UI_Btn_PerfGM").GetComponent<Button>();
		GCGIIDFDPPF = rectTransform.Find("UI_Btn_TpsShoot").GetComponent<Button>();
		KEEPHHIFJFK = rectTransform.Find("UI_Btn_TpsShoot/InputField").GetComponent<InputField>();
		GNHLIKIGMFC = rectTransform.Find("UI_Btn_Motorcycle").GetComponent<Button>();
		BFFLIDBBBNK = rectTransform.Find("UI_Btn_Motorcycle/InputField").GetComponent<InputField>();
		PFILHOLAEMC = rectTransform.Find("UI_Btn_Bicycle").GetComponent<Button>();
		DMJGFDKOPFA = MLLNNPOCEDM.transform.Find("Root/GMSentryCommandList").GetComponent<RectTransform>();
		AHOMFHALKNH = rectTransform.Find("UI_Btn_SentryGM").GetComponent<Button>();
		OGHGILAJFLI = rectTransform.Find("UI_Btn_Version")?.GetComponent<Button>();
		EGBBOELKPEH = rectTransform.Find("UI_Btn_CandyCatch")?.GetComponent<Button>();
		DAPCDFKNPBG = rectTransform.Find("UI_Btn_CandyCatch/InputField")?.GetComponent<InputField>();
		LFLFGHDJKIJ = rectTransform.Find("UI_Btn_Fireout").GetComponent<Button>();
		OANPBNCICEM = rectTransform.Find("UI_Btn_CompoundAnim").GetComponent<Button>();
		PHHDGAJJEOJ = rectTransform.Find("UI_AudioVisualization").GetComponent<Button>();
		KCBLBHLDJFC = rectTransform.Find("UI_KittyCafe").GetComponent<Button>();
		FCGEOHIKFCC = rectTransform.Find("UI_PlatformGame")?.GetComponent<Button>();
		KDDBBBHAPFF = rectTransform.Find("UI_EmptyScene")?.GetComponent<Button>();
		PGOHECKCCKJ = rectTransform.Find("UI_ExitEmptyScene")?.GetComponent<Button>();
		KEEPHHIFJFK.text = PlayerPrefs.GetString("MinigameTpsShoot");
		BFFLIDBBBNK.text = PlayerPrefs.GetString("MinigameMotorcycle");
		OFFLPEGLICP?.onClick.AddListener(FAONKLCMBEB);
		HLDANFKJJEK?.onClick.AddListener(ENEFGGBIPCE);
		MCBLJOBKHMM?.onClick.AddListener(BJIALGCMNDM);
		PGKMIBNGBEK?.onClick.AddListener(LNEOJPKGCOH);
		JNOKDAFILHP?.onClick.AddListener(PCALICKNMAF);
		AAMGAIFAOLC?.onClick.AddListener(POMKMENEKAL);
		HPCLPDBDILG?.onClick.AddListener(NGHMHINPFJL);
		CMNJKNKMOMB?.onClick.AddListener(CPADHNDIEKN);
		AJGOHNMAGOJ?.onClick.AddListener(GHBCAGGBIIP);
		KPJNIPLCOJM?.onClick.AddListener(OOIICDBHOLP);
		IIFJFGPDKEE?.onClick.AddListener(FJKGGIFLEFP);
		EALINFPEBPP?.onClick.AddListener(EMIDOJHKJBM);
		GIOIGKEBNDN?.onClick.AddListener(IGDDBHFLBFN);
		NFKAKDLEBCP?.onClick.AddListener(LOIGLFADEGL);
		BFOOILLMELK?.onClick.AddListener(EHEDPFDOFHN);
		DBGDOOAHBLG?.onClick.AddListener(NLHNFMHHEKE);
		JKBGLOJKLAA?.onClick.AddListener(BIDEBJDFGPN);
		IJMDDKPFPMI?.onClick.AddListener(MOBININKPKA);
		GCGIIDFDPPF?.onClick.AddListener(GNENHOONKCG);
		GNHLIKIGMFC?.onClick.AddListener(PIKMEALGEBE);
		PFILHOLAEMC?.onClick.AddListener(LOOGIBKIJBK);
		AHOMFHALKNH?.onClick.AddListener(CPAMJFODAID);
		OGHGILAJFLI?.onClick.AddListener(DDDIDBADBIJ);
		EGBBOELKPEH?.onClick.AddListener(PLJDKIDKMJP);
		LFLFGHDJKIJ?.onClick.AddListener(FHFCHNJEFCD);
		OANPBNCICEM?.onClick.AddListener(FAGHKDKCKCP);
		PHHDGAJJEOJ?.onClick.AddListener(HIBFIJLHKKJ);
		KCBLBHLDJFC?.onClick.AddListener(GOOHNMHNOLF);
		FCGEOHIKFCC?.onClick.AddListener(JDDECMFFLIN);
		KDDBBBHAPFF?.onClick.AddListener(OCMAGCKLLMP);
		PGOHECKCCKJ?.onClick.AddListener(ILGPOKBBNNN);
		MALOILJHPAL = LAFPBDIJGLN(rectTransform);
		MALOILJHPAL?.onClick.AddListener(JPNGMNBJJMP);
		EHNNDLPNAPK = component.GMBACJEEACH<Image>("mImage_TutorialBg");
		KCPCFMCOKJK = component.GMBACJEEACH<Button>("mBtn_Tutorial");
		if ((bool)KCPCFMCOKJK)
		{
			KCPCFMCOKJK.onClick.AddListener(KBIHPGNECNC);
		}
		Button iGFOELMFLOP = component.GMBACJEEACH<Button>("mBtn_LobbyCook");
		Button iGFOELMFLOP2 = component.GMBACJEEACH<Button>("mBtn_LobbyCafe");
		iGFOELMFLOP.ABKMCKCGHPF(AGLOEGJPNKB);
		iGFOELMFLOP2.ABKMCKCGHPF(BIAJIIAEDDA);
		IHNMAGLHLBB = MLLNNPOCEDM.transform.Find("Root/GMAVG3DCommandList").GetComponent<RectTransform>();
		component.GMBACJEEACH<Button>("mBtn_AVG3D").ABKMCKCGHPF(LIGEIEMBGJO);
	}

	private void FHFCHNJEFCD()
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFireOutGMDialog);
	}

	[CompilerGenerated]
	private void LMCNGCKPHCO()
	{
		uint.TryParse(LHCCHCAFDAB.transform.GetComponentInChildren<InputField>().text, out var result);
		IPKPLECGOKI(result);
		OBBAHOMKLNP();
	}

	public AGGIKDFMEOO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void HIBFIJLHKKJ()
	{
		OBBAHOMKLNP();
		GameObject gameObject = GameObject.Find("UICanvasRoot");
		Transform transform = gameObject.transform.Find("AudioDebugRoot");
		if (transform == null)
		{
			GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/AudioChecker/AudioDebugRoot.prefab", gameObject.transform);
			if (gameObject2 != null)
			{
				gameObject2.name = "AudioDebugRoot";
				transform = gameObject2.transform;
			}
		}
		GameObject gameObject3 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/AudioChecker/AudioVisualizationDebuggerPanel.prefab");
		if (gameObject3 != null)
		{
			gameObject3.name = "AudioVisualizationDebuggerPanel";
			if (transform != null)
			{
				Transform parent = transform.Find("AudioDebugCanvas");
				gameObject3.transform.SetParent(parent, worldPositionStays: false);
			}
		}
	}

	private void MMJKCPMAALA(Transform IEELGIJIDAL)
	{
		IEELGIJIDAL.SetPositionAndRotation(new Vector3(-29.113f, 17.9967f, -50.1f), Quaternion.Euler(0f, -90f, 0f));
		Animator animator = IEELGIJIDAL.PLEEIGGKEIJ<Animator>();
		AnimationClip animationClip = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AnimationClip>("Assets/ArtsResource/Dorm/Prop/Dumpling/Animations_CommanderBuff/Lobby_CommanderHand_Eating_Zhong_Dumpling_Idle.anim");
		if (!(animationClip == null) && !(animator.runtimeAnimatorController == null))
		{
			AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
			animatorOverrideController.set_Item("Idle", animationClip);
			animator.runtimeAnimatorController = animatorOverrideController;
		}
	}

	private void POMKMENEKAL()
	{
		OBBAHOMKLNP();
		Singleton<FBMILMFLJFI>.Instance.GIFCFIJJBJH();
	}

	private void NGHMHINPFJL()
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAutoLevelTestPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
	}

	private void ENDMMAIEMKE(GameObject CJDAJIFPNLO, JPHJIMGGMGB CPNEKCCOHAP)
	{
		Transform transform = CJDAJIFPNLO.transform.Find("effects_common");
		if (transform != null)
		{
			transform.KJKHOEOBEPE(CPNEKCCOHAP != JPHJIMGGMGB.Bad);
			transform.IDHJKFFKNME(JLDANEKNAAH: true);
		}
		Transform transform2 = CJDAJIFPNLO.transform.Find("effects_perfect");
		if (transform2 != null)
		{
			transform2.KJKHOEOBEPE(CPNEKCCOHAP == JPHJIMGGMGB.Good);
			transform2.IDHJKFFKNME(JLDANEKNAAH: true);
		}
		SfxLodCtrl component = CJDAJIFPNLO.GetComponent<SfxLodCtrl>();
		if (component != null)
		{
			JGEJNDODHIP.OPLINAHOOBD(component);
		}
	}

	public void LIGEIEMBGJO()
	{
		IHNMAGLHLBB.KJKHOEOBEPE(JLDANEKNAAH: true);
		OBKBIDDADGI = IHNMAGLHLBB.transform.Find("Root/BtnBack").GetComponent<Button>();
		LHCCHCAFDAB = IHNMAGLHLBB.transform.Find("Root/UI_Btn_AVG3D_Id").GetComponent<Button>();
		KPAGGHPPOFD = IHNMAGLHLBB.transform.Find("Root/UI_Btn_AVG3D_PlotId").GetComponent<Button>();
		LOGKMBNICOB = IHNMAGLHLBB.transform.Find("Root/UI_Btn_AVG3D_StopGame").GetComponent<Button>();
		if ((bool)OBKBIDDADGI)
		{
			OBKBIDDADGI.onClick.RemoveAllListeners();
			OBKBIDDADGI.onClick.AddListener(() =>
			{
				IHNMAGLHLBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
		}
		if ((bool)LHCCHCAFDAB)
		{
			LHCCHCAFDAB.onClick.RemoveAllListeners();
			LHCCHCAFDAB.onClick.AddListener(() =>
			{
				uint.TryParse(LHCCHCAFDAB.transform.GetComponentInChildren<InputField>().text, out var result);
				IPKPLECGOKI(result);
				OBBAHOMKLNP();
			});
		}
		if ((bool)KPAGGHPPOFD)
		{
			KPAGGHPPOFD.onClick.RemoveAllListeners();
			KPAGGHPPOFD.onClick.AddListener(() =>
			{
				string text = KPAGGHPPOFD.transform.GetComponentInChildren<InputField>().text;
				uint kANBFHACCCK = 0u;
				foreach (LOAFHNPIJMJ item in LKPKEOCIFAI.GOLJKKHFKPG.GetList())
				{
					if (item.PGOIBKFGLIA == text || item.GPEKJDPNFKE == text)
					{
						kANBFHACCCK = item.BJHIGAPDGBP;
						break;
					}
				}
				IPKPLECGOKI(kANBFHACCCK);
				OBBAHOMKLNP();
			});
		}
		if ((bool)LOGKMBNICOB)
		{
			LOGKMBNICOB.onClick.RemoveAllListeners();
			LOGKMBNICOB.onClick.AddListener(() =>
			{
				/*Error near IL_0002: Invalid metadata token*/;
			});
		}
	}

	private Button LAFPBDIJGLN(Transform FCMKJABEDAA)
	{
		if (MCBLJOBKHMM == null || !LMPEDABGEMK.AMMPLFAJLPB)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(MCBLJOBKHMM.gameObject, FCMKJABEDAA);
		gameObject.name = "UI_Btn_DarKovGm";
		gameObject.transform.SetAsFirstSibling();
		Text componentInChildren = gameObject.GetComponentInChildren<Text>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.text = "新暗区GM";
		}
		return gameObject.GetComponent<Button>();
	}

	public static void KLGIHLOCBBM()
	{
		AGGIKDFMEOO aGGIKDFMEOO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<AGGIKDFMEOO>(LODPNJFOIBN.UIGameCommandDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		if (aGGIKDFMEOO != null)
		{
			aGGIKDFMEOO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void CMPPCEHOMKA(BIMHIAPDNGO OCOBNKEAJOB, JPHJIMGGMGB CPNEKCCOHAP)
	{
		string arg = ((CPNEKCCOHAP == JPHJIMGGMGB.Bad) ? "Lobby_Buff_Cook_00" : "Lobby_Buff_Cook_10");
		string arg2 = ((CPNEKCCOHAP == JPHJIMGGMGB.Bad) ? "Lobby_Buff_Cook_Empt_00" : "Lobby_Buff_Cook_Empt_10");
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(string.Format(MMINMKOMMIA.KDLCEPHEBLA, arg));
		GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(string.Format(MMINMKOMMIA.KDLCEPHEBLA, arg2));
		GameObject gameObject3 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ConfigPrefab/Dorm/Prop/Dumpling/Dumpling.prefab");
		GameObject gameObject4 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch/Lobby_cook_gold.prefab");
		Vector3 oPADFCOKLIM = new Vector3(-28.264f, 18.825f, -50.1f);
		NIDPFNIPODN(gameObject, oPADFCOKLIM, Quaternion.identity, "Food");
		NIDPFNIPODN(gameObject2, oPADFCOKLIM, Quaternion.identity, "FoodEmpty");
		if (gameObject3 != null)
		{
			gameObject3.name = "[cookGM] kuaizi";
			MMJKCPMAALA(gameObject3.transform);
			CBJGINEKKLC.Add(gameObject3);
		}
		if (gameObject != null)
		{
			ENDMMAIEMKE(gameObject, CPNEKCCOHAP);
		}
		if (gameObject4 != null)
		{
			gameObject4.name = "[cookGM] CookEffect";
			if (gameObject != null)
			{
				gameObject4.transform.SetParent(gameObject.transform, worldPositionStays: false);
				gameObject4.transform.localPosition = Vector3.zero;
				gameObject4.transform.localRotation = Quaternion.identity;
			}
			gameObject4.KJKHOEOBEPE(JLDANEKNAAH: false);
			CBJGINEKKLC.Add(gameObject4);
		}
		List<BIMHIAPDNGO.GMIDAFLJADB> list = new List<BIMHIAPDNGO.GMIDAFLJADB>();
		if (gameObject != null)
		{
			list.Add(new BIMHIAPDNGO.GMIDAFLJADB("Food", gameObject, EBJEDACDLJL: false));
		}
		if (gameObject2 != null)
		{
			list.Add(new BIMHIAPDNGO.GMIDAFLJADB("FoodEmpty", gameObject2, EBJEDACDLJL: false));
		}
		if (gameObject4 != null)
		{
			list.Add(new BIMHIAPDNGO.GMIDAFLJADB("CookEffect", gameObject4, EBJEDACDLJL: false));
		}
		if (gameObject3 != null)
		{
			list.Add(new BIMHIAPDNGO.GMIDAFLJADB("kuaizi", gameObject3, EBJEDACDLJL: false));
			list.Add(new BIMHIAPDNGO.GMIDAFLJADB("daocha", gameObject3, EBJEDACDLJL: false));
		}
		if (list.Count > 0)
		{
			OCOBNKEAJOB.GKAKGENMOGH(list);
		}
		OCOBNKEAJOB.JAGIHOMJNHF(GOMOAEMGDIA);
	}

	private static JPHJIMGGMGB LDFKPHKGOMN(uint KANBFHACCCK)
	{
		return (KANBFHACCCK % 10) switch
		{
			1u => JPHJIMGGMGB.Good, 
			2u => JPHJIMGGMGB.Normal, 
			3u => JPHJIMGGMGB.Bad, 
			_ => JPHJIMGGMGB.Normal, 
		};
	}

	private void MOBININKPKA()
	{
		OBBAHOMKLNP();
	}

	private void EMIDOJHKJBM()
	{
		OBBAHOMKLNP();
		Singleton<MessageSystemEx>.Instance.SendMessage(230003u, this);
		PDOCNHDPILG.DLPJCGHFIBL("执行游戏直接胜利命令！");
	}

	[CompilerGenerated]
	private void OEBPOMMPOMB()
	{
		IHNMAGLHLBB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void FALCDMCOLAO()
	{
		OFFLPEGLICP?.onClick.RemoveListener(FAONKLCMBEB);
		HLDANFKJJEK?.onClick.RemoveListener(ENEFGGBIPCE);
		MALOILJHPAL?.onClick.RemoveListener(JPNGMNBJJMP);
		MCBLJOBKHMM?.onClick.RemoveListener(BJIALGCMNDM);
		PGKMIBNGBEK?.onClick.RemoveListener(LNEOJPKGCOH);
		JNOKDAFILHP?.onClick.RemoveListener(PCALICKNMAF);
		AAMGAIFAOLC?.onClick.RemoveListener(POMKMENEKAL);
		KCPCFMCOKJK?.onClick.RemoveListener(KBIHPGNECNC);
		AJGOHNMAGOJ?.onClick.RemoveListener(GHBCAGGBIIP);
		KPJNIPLCOJM?.onClick.RemoveListener(OOIICDBHOLP);
		IIFJFGPDKEE?.onClick.RemoveListener(FJKGGIFLEFP);
		EALINFPEBPP?.onClick.RemoveListener(EMIDOJHKJBM);
		IJMDDKPFPMI?.onClick.RemoveListener(MOBININKPKA);
		GIOIGKEBNDN?.onClick.RemoveListener(IGDDBHFLBFN);
		NFKAKDLEBCP?.onClick.RemoveListener(LOIGLFADEGL);
		GCGIIDFDPPF?.onClick.RemoveListener(GNENHOONKCG);
		GNHLIKIGMFC?.onClick.AddListener(PIKMEALGEBE);
		AHOMFHALKNH?.onClick.RemoveListener(CPAMJFODAID);
		OGHGILAJFLI?.onClick.RemoveListener(DDDIDBADBIJ);
		LFLFGHDJKIJ?.onClick.RemoveListener(FHFCHNJEFCD);
		OANPBNCICEM?.onClick.RemoveListener(FAGHKDKCKCP);
		KCBLBHLDJFC?.onClick.RemoveListener(GOOHNMHNOLF);
		FCGEOHIKFCC?.onClick.RemoveListener(JDDECMFFLIN);
		KDDBBBHAPFF?.onClick.RemoveListener(OCMAGCKLLMP);
		PGOHECKCCKJ?.onClick.RemoveListener(ILGPOKBBNNN);
	}

	private void MMLNAOKJPCH()
	{
		try
		{
			if ((bool)DebugCenter.Instance)
			{
				Color color = (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.TutorialDebug) ? Color.green : Color.red);
				if ((bool)EHNNDLPNAPK)
				{
					EHNNDLPNAPK.color = color;
				}
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"{arg}");
		}
	}

	private void GHBCAGGBIIP()
	{
	}

	private void ILGPOKBBNNN()
	{
		OBBAHOMKLNP();
		Singleton<FBMILMFLJFI>.Instance.DCJOIPMFIJI();
	}

	private void CPADHNDIEKN()
	{
		OBBAHOMKLNP();
		JNMMALADLIH.PGGIPMNNIKI();
		LKPKEOCIFAI.FMAENDIFGLI.ForcePreLoadAll();
		HashSet<string> hashSet = new HashSet<string>();
		foreach (FAFCPDMBAPK item in LKPKEOCIFAI.FMAENDIFGLI.GetList())
		{
			if (Singleton<KOOODOBOGBA>.Instance.JFDOBPEEBFL(item.GLMEDAKFFPC) == -1)
			{
				hashSet.Add(item.GLMEDAKFFPC);
			}
		}
		foreach (string item2 in hashSet)
		{
			LoggerHelper.Error("miss uitype " + item2);
		}
	}

	protected override void CGECMKLPJAO()
	{
		MMLNAOKJPCH();
	}

	[CompilerGenerated]
	private void FJOPGJOCBMJ()
	{
		DMJGFDKOPFA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void LNEOJPKGCOH()
	{
		OBBAHOMKLNP();
		Singleton<AccountNetCmdHandler>.Instance.PNIIGKDJKCO();
	}

	public void BIAJIIAEDDA()
	{
		uint.TryParse(MLLNNPOCEDM.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_LobbyCafe").transform.GetComponentInChildren<InputField>().text, out var result);
		OBBAHOMKLNP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CafeBarGunId = result;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EPPABIFNBOF();
	}

	private void FJKGGIFLEFP()
	{
		Singleton<FBMILMFLJFI>.Instance.DCHIIPGDCFH("Lobby_ASMR_Safehouse07B");
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(554);
		OBBAHOMKLNP();
	}

	public void AGLOEGJPNKB()
	{
		InputField[] componentsInChildren = MLLNNPOCEDM.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_LobbyCook").transform.GetComponentsInChildren<InputField>();
		int.TryParse(componentsInChildren[0].text, out var result);
		int.TryParse(componentsInChildren[1].text, out var result2);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.cookStartState = (JPHJIMGGMGB)result;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.cookEndState = (JPHJIMGGMGB)result2;
		OBBAHOMKLNP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.JKGAIAJHFLM();
	}

	private void JDDECMFFLIN()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformEnterPanel);
	}

	private void EHEDPFDOFHN()
	{
		OBBAHOMKLNP();
		if ((bool)PCELPBKFFNM)
		{
			int iGLEJGHONMF = PCELPBKFFNM.text.BGEHJPHGIKO();
			Singleton<DKLFMKBIOFE>.Instance.FDLIEDODHAH((uint)iGLEJGHONMF, EBNLBEPCOEP: true);
		}
		else
		{
			Singleton<DKLFMKBIOFE>.Instance.FDLIEDODHAH(2001u, EBNLBEPCOEP: true);
		}
	}

	private void BIDEBJDFGPN()
	{
		string lJOKKHADJFE = "Assets/Level/Timeline/30509_01.prefab";
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(lJOKKHADJFE, null);
		Debug.Log("LoadAssetAsync  30509_01  ");
		Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
		Debug.Log("LoadAsset  30509_01  ");
	}

	private void FAONKLCMBEB()
	{
		OBBAHOMKLNP();
	}

	private void PIKMEALGEBE()
	{
		PlayerPrefs.SetString("MinigameMotorcycle", BFFLIDBBBNK.text);
		OBBAHOMKLNP();
		string[] array = BFFLIDBBBNK.text.Split(' ');
		if (array.Length >= 2)
		{
			uint.TryParse(array[0], out var result);
			uint.TryParse(array[1], out var result2);
			if (result != 0 && result2 != 0)
			{
				Singleton<FBMILMFLJFI>.Instance.FGNEMFCCPED(0u, result, result2);
			}
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMotorcycleMainPanel);
		}
	}

	private void NIDPFNIPODN(GameObject PJIBLJBPEAO, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, string LOFOELMBDBM)
	{
		if (!(PJIBLJBPEAO == null))
		{
			PJIBLJBPEAO.name = "[cookGM] " + LOFOELMBDBM;
			PJIBLJBPEAO.transform.SetPositionAndRotation(OPADFCOKLIM, LLKOLAIIBDB);
			CBJGINEKKLC.Add(PJIBLJBPEAO);
		}
	}

	private new void OBBAHOMKLNP()
	{
		MLLNNPOCEDM.JMHGAPHAOEO(ECACABAAFDJ: false);
		CEKNHAPFAOK();
	}

	private void LOOGIBKIJBK()
	{
		OBBAHOMKLNP();
		Singleton<FBMILMFLJFI>.Instance.AHGFALNNMAI();
	}

	private void LGKIEPPIJJA(object BPNAMLNEDMJ)
	{
	}
}
