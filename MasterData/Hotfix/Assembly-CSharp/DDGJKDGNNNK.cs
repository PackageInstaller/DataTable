using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Battle.BattleDebug;
using Cinemachine;
using CommonFrameWork;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public abstract class DDGJKDGNNNK
{
	[CompilerGenerated]
	private sealed class HMFLAOFHNFK
	{
		public bool realesed;

		public GameObject timeline;

		public GameObject obj;

		public Action OnShowEnd;

		public DDGJKDGNNNK _003C_003E4__this;

		internal void NBEGEMMEBIC()
		{
			if (!realesed)
			{
				realesed = true;
				Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(timeline);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(obj);
				_003C_003E4__this.FEOCDAPELPG();
			}
		}

		public HMFLAOFHNFK()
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

		internal void EOLNDIGEBHF(PlayableDirector d)
		{
			OnShowEnd();
		}
	}

	[CompilerGenerated]
	private sealed class EENNNLFIOIE
	{
		public Action callback;

		public EENNNLFIOIE()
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

	[CompilerGenerated]
	private sealed class ODIEINPEDAM
	{
		public Transform trans;

		public EENNNLFIOIE CS_0024_003C_003E8__locals1;

		public ODIEINPEDAM()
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

	[CompilerGenerated]
	private sealed class OLMOBAEKODH
	{
		public bool enabled;

		public Canvas rootCanvas;

		public GameObject obj;

		public GameObject SkipCanvasPrefab;

		public Action OnStopTimeline;

		public ODIEINPEDAM CS_0024_003C_003E8__locals2;

		public OLMOBAEKODH()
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

		internal void GLCGDLKBPDG()
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = enabled;
			rootCanvas.enabled = true;
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
			UnityEngine.Object.Destroy(obj);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(SkipCanvasPrefab);
			CS_0024_003C_003E8__locals2.trans.gameObject.SetActive(value: false);
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.callback?.Invoke();
		}

		internal void CAMLJBAKINF(PlayableDirector d)
		{
			OnStopTimeline();
		}
	}

	[CompilerGenerated]
	private COFKOADEIAK BAFLMHDOPOO__BackingField;

	public const int JNGGCGJBECP = 100;

	public readonly HNOIJIAPLAD PLIAKPIMEOB;

	public readonly HHJMIOFNAOC GGOAFPJADHM;

	public bool JJPFELPADHE;

	public StageOther BPGBGHNBPBI;

	public bool JMGIPECJDGI;

	[CompilerGenerated]
	private readonly bool GDKFDFJHDGI__BackingField;

	public uint BNFDLPKJGHE;

	private JNPLIJFMHMB AMDENPJBNDF;

	[CompilerGenerated]
	private Camera PCALBOHPFME__BackingField;

	private bool GOLHHIBEAII;

	protected bool MELHJAGDAJC = true;

	public JJJNGNCGDNO AFIOIEHKIGF;

	private const string AFMMMHIJMGL = "GameStartShowRoot";

	public COFKOADEIAK LEADNIFHFPD
	{
		[CompilerGenerated]
		get
		{
			return BAFLMHDOPOO__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			BAFLMHDOPOO__BackingField = value;
		}
	}

	public bool NBBFFJLIFIC
	{
		[CompilerGenerated]
		get
		{
			return GDKFDFJHDGI__BackingField;
		}
	}

	public JNPLIJFMHMB BFNMHCFDELN
	{
		get
		{
			return AMDENPJBNDF;
		}
		set
		{
			AMDENPJBNDF = value;
		}
	}

	public Camera MNMDFEKCDNE
	{
		[CompilerGenerated]
		get
		{
			return PCALBOHPFME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PCALBOHPFME__BackingField = value;
		}
	}

	public bool JCKJOJMCEDB => MELHJAGDAJC;

	public virtual void GLLPCMMAMDM()
	{
	}

	private async void NEFPLAAJFNK()
	{
		await Task.Run((Action)FIJEMIMGMEB);
	}

	protected virtual void PKFDEHGGJHI()
	{
		switch ((IPJEBGDPLAL)PLIAKPIMEOB.PAPJDGEPNMB)
		{
		case IPJEBGDPLAL.NormalStage:
		case IPJEBGDPLAL.StoryStage:
		case IPJEBGDPLAL.CashStage:
		case IPJEBGDPLAL.TowerStage:
		case IPJEBGDPLAL.NrtpvpStage:
		case IPJEBGDPLAL.NrtpvpAdvanceStage:
		case IPJEBGDPLAL.RogueStage:
		case IPJEBGDPLAL.RougeStageV2:
			Singleton<KOOODOBOGBA>.Instance.EBBLDIHOAAK(LODPNJFOIBN.BattleSettingPanel);
			Singleton<KOOODOBOGBA>.Instance.EBBLDIHOAAK(LODPNJFOIBN.UICombatMainPanel);
			Singleton<KACKDCBAFGE>.Instance.IDJLLAONGIH();
			break;
		}
	}

	protected virtual void FEOCDAPELPG()
	{
		PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.HOEMHPKCMBO()}TouringScene{PLIAKPIMEOB.BJHIGAPDGBP}", 1);
	}

	protected void JDMEAEJNFII(INNEPKDCCGK LBAGFFMFJLC)
	{
		LBAGFFMFJLC.NKGFNBPBCGI<JPIBEPHOMCD>().Init(LBAGFFMFJLC);
		LBAGFFMFJLC.NKGFNBPBCGI<HFHPGDOKJOH>().GKPOKNNDMFJ();
		GEOBAEMHBHB gEOBAEMHBHB = LBAGFFMFJLC.NKGFNBPBCGI<GEOBAEMHBHB>();
		gEOBAEMHBHB.Init(LBAGFFMFJLC);
		gEOBAEMHBHB.GHDMGGBBJAC();
	}

	public DDGJKDGNNNK(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
	{
		DebugCenter.Instance.CurrentStageID = DMLAAAJAFLL.BJHIGAPDGBP;
		KCNALCBOMGF.NNGNGAOJGCB = false;
		PLIAKPIMEOB = DMLAAAJAFLL;
		MELHJAGDAJC = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("LoadConfigData")) ?? true;
		GGOAFPJADHM = HOMJKCMHFCE.JPIBJONFMDH(PLIAKPIMEOB.DABMILPHGHA);
		MNMDFEKCDNE = NKAPEHMHMDB;
		if (!MELHJAGDAJC)
		{
			GGOAFPJADHM.DBDDOHAJMDM = 0u;
			DPGFMPFLDLF dataById = LKPKEOCIFAI.AGIKAGIICKI.GetDataById(GGOAFPJADHM.OBABGIKACIM);
			uint num = dataById.BJHIGAPDGBP * 1000;
			int num2 = dataById.NIGKAKJPCEH;
			StringBuilder stringBuilder = new StringBuilder();
			uint num3 = dataById.GLCHINFPFJJ;
			uint num4 = dataById.AMMFOBCFMHN;
			uint num5 = dataById.PCPDBNHLMCE;
			uint num6 = dataById.OBKKACPJKOF;
			new List<Vector2>();
			ABEBCIAKEAE aBEBCIAKEAE = new ABEBCIAKEAE((ushort)num3, (ushort)num4, (ushort)num5, (ushort)num6);
			for (uint num7 = 0u; num7 < num2; num7++)
			{
				FHOACECHAHK dataById2 = LKPKEOCIFAI.MBHENJMLAOJ.GetDataById(num + num7);
				if ((dataById2.PAPJDGEPNMB & 4) != 0)
				{
					aBEBCIAKEAE.CHMBPKGNJAC(dataById2.IHCHOJFOAAJ);
				}
			}
			List<uint> list = aBEBCIAKEAE.JNIBKDIHGJA(uint.Parse(GGOAFPJADHM.GLMHEDCMLCJ.Split(FOLNGIKNDAM.BBGAPLBKDPF)[0].Split(FOLNGIKNDAM.JCPGMGCIBNJ)[0]));
			for (ushort num8 = (ushort)num3; num8 <= num4; num8++)
			{
				for (ushort num9 = (ushort)num5; num9 <= num6; num9++)
				{
					uint num10 = OEOECJDKKGM.OOMJHFMKNCA(num8, num9);
					if (list.Contains(num10))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("|");
						}
						stringBuilder.Append($"{num10}:{Vector3.zero}:");
					}
				}
			}
			GGOAFPJADHM.GLMHEDCMLCJ = stringBuilder.ToString();
			GGOAFPJADHM.IHALPGJFIBF = 999u;
			GGOAFPJADHM.OEKBLFGBIFF = "||";
			GGOAFPJADHM.JJEKKNJLJCA = string.Empty;
			GGOAFPJADHM.KGCGOMHGGGG.Clear();
			GGOAFPJADHM.IHBBCFGAKCH.Clear();
			GGOAFPJADHM.DMHCKOJOPNN = 0u;
			GGOAFPJADHM.HAFFAOACKHP = Array.Empty<BFDPPIABBHH>();
			GGOAFPJADHM.AOGJKLHMMBF = Array.Empty<uint>();
			GGOAFPJADHM.JHIDBJMKECC = Array.Empty<uint>();
			GGOAFPJADHM.OKFNIAPOOCF = Array.Empty<uint>();
			GGOAFPJADHM.PFOPKNPOBIA = Array.Empty<NAFDJLFBKBI>();
			PLIAKPIMEOB.EGJDDMCBANP = 0u;
			PLIAKPIMEOB.MDOHJIEDHKB = 0u;
			PLIAKPIMEOB.CMMIDOMAAOA = 0u;
			PLIAKPIMEOB.DEEHHMGDHMB = 1u;
		}
		JJPFELPADHE = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("TestMode")) ?? false;
		BPGBGHNBPBI = IAFDJEGAPCB.JOKJKBCBJAG("StageOther") as StageOther;
		GDKFDFJHDGI__BackingField = BPGBGHNBPBI?.HeroChapter?.BMHJNOCAMED ?? false;
		JMGIPECJDGI = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("BattleReconnect")) ?? false;
		BNFDLPKJGHE = ((uint?)IAFDJEGAPCB.JOKJKBCBJAG("StageAssociatedId")) ?? 0;
		GOLHHIBEAII = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("Restart")) ?? false;
		MNMDFEKCDNE.gameObject.AddComponent<CameraOcclusion>();
		GameObject gameObject = GameObject.Find("_PostEffect");
		if (gameObject != null)
		{
			gameObject.GGIKAPJFCNL<CameraPostEffect>();
			GBLCFIJGADE(gameObject);
		}
		ICIFKLCECDC.KCPAECCGIFG();
		if (!JMGIPECJDGI)
		{
			GameSettingConfig.SetInt("TurnBackTime", -1);
		}
		Singleton<BPKKMBMFOFD>.Instance.GBKJHIOLFOH = false;
	}

	protected void BNCLLPNEBGC(PJMCJFAEDFP MCFCFONAKIL)
	{
		StaticShadowCam.BNCLLPNEBGC(MCFCFONAKIL);
	}

	private void FIJEMIMGMEB()
	{
		FCFGBJGCAKC.DINPBADKNJN();
		JFPHANECBIP.DINPBADKNJN();
	}

	protected COFKOADEIAK CEKBLCKNGPI(bool LHENFEFLINE, GFLKEGMPCBF PBOFDIFKCJM = null)
	{
		IABCJINPGJE aGHDGOOHMNC = PJCECOHOGIC(LAGDGBCOLJP.Battle, PBOFDIFKCJM);
		IABCJINPGJE dHMDENIAGGF = PJCECOHOGIC(LAGDGBCOLJP.Estimate, PBOFDIFKCJM);
		COFKOADEIAK cOFKOADEIAK = GCLAMEBGLFH.CEKBLCKNGPI(PLIAKPIMEOB, aGHDGOOHMNC, dHMDENIAGGF);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.BattleVerify))
		{
			_ = !Application.isMobilePlatform;
		}
		else
			_ = 0;
		LOHGGOFENHJ lOHGGOFENHJ = LOHGGOFENHJ.TAKE_NONE;
		lOHGGOFENHJ |= LOHGGOFENHJ.TAKE_FRAME_HASHCODE;
		List<INNEPKDCCGK> list = global::CBJBMMNFNCJ<List<INNEPKDCCGK>>.BPNNBLKPKGL();
		cOFKOADEIAK.AKKOFPMMLNN.DODLONLADIJ(list);
		foreach (INNEPKDCCGK item in list)
		{
			item.NKGFNBPBCGI<MLMMDAEADBJ>().HNFFIMGKGLN(lOHGGOFENHJ);
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return cOFKOADEIAK;
	}

	public abstract void Update();

	public virtual void FJLLINDMFFE()
	{
		GCOIBHGFMOC();
	}

	protected COFKOADEIAK AMGKKDDDBIE(bool HFKMPBLPHBK, HNOIJIAPLAD PLIAKPIMEOB, MICJOAPKCJA HEFEFCDHPBD, int EFOMAPJJJGM)
	{
		GKFPIKBNCMA gKFPIKBNCMA = GCLAMEBGLFH.KDJFMLLKLDK(HFKMPBLPHBK, PLIAKPIMEOB, HEFEFCDHPBD, EFOMAPJJJGM);
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.BattleVerify))
		{
			_ = !Application.isMobilePlatform;
		}
		else
			_ = 0;
		LOHGGOFENHJ lOHGGOFENHJ = LOHGGOFENHJ.TAKE_NONE;
		lOHGGOFENHJ |= LOHGGOFENHJ.TAKE_FRAME_HASHCODE;
		List<INNEPKDCCGK> list = global::CBJBMMNFNCJ<List<INNEPKDCCGK>>.BPNNBLKPKGL();
		gKFPIKBNCMA.AKKOFPMMLNN.DODLONLADIJ(list);
		foreach (INNEPKDCCGK item in list)
		{
			item.NKGFNBPBCGI<MLMMDAEADBJ>().HNFFIMGKGLN(lOHGGOFENHJ);
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return gKFPIKBNCMA;
	}

	public virtual void OGOCLLGKOKB()
	{
		TextureStreamingSettings.MIELMPABENC(MNMDFEKCDNE);
	}

	public virtual void GCOIBHGFMOC()
	{
		JOLNKPIFMMJ.NIJCKENBIHJ();
		BEELPPBHJAN.NIJCKENBIHJ();
		Singleton<LEHIILJECNA>.Instance.GCOIBHGFMOC();
		Singleton<LEHIILJECNA>.Instance.HHDHEEPJKHB();
		Singleton<KACKDCBAFGE>.Instance.DGOEOCCBPME();
		Singleton<HPBJMNKEBKL>.Instance.Release();
		Singleton<HPBJMNKEBKL>.Instance.HHDHEEPJKHB();
		Singleton<BJLMJHMMGLF>.Instance.HHDHEEPJKHB();
	}

	[Conditional("UNITY_EDITOR")]
	private static void MHKFIDJNEGK(INNEPKDCCGK LBAGFFMFJLC)
	{
		DebugView.DBHKJCPNMLM(new GameObject("BattleCoreDebugEditorOnly").transform, LBAGFFMFJLC.GetType().Name, LBAGFFMFJLC, LBAGFFMFJLC.GetType());
	}

	public abstract void HOKBKJCEMDF();

	public virtual void PPBPGJPKPJB()
	{
	}

	private void GBLCFIJGADE(GameObject HABHLEHIKIP)
	{
		if (PLIAKPIMEOB.CBJELKJFKKC != 0 && HABHLEHIKIP.GetComponent<DepthScanManager>() == null)
		{
			UnityEngine.Object.Instantiate(Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>("Assets/ConfigPrefab/Config/DepthScan.prefab"), HABHLEHIKIP.transform);
		}
	}

	public abstract void KBIEPEIGKDF();

	protected void DBKEODOONIL(uint JFDBEBMJNEE, Action JJKNCOLEFOO)
	{
		EENNNLFIOIE eENNNLFIOIE = new EENNNLFIOIE();
		eENNNLFIOIE.callback = JJKNCOLEFOO;
		GameObject gameObject = GameObject.Find("GameStartShowRoot");
		if (gameObject != null)
		{
			ODIEINPEDAM oDIEINPEDAM = new ODIEINPEDAM();
			oDIEINPEDAM.CS_0024_003C_003E8__locals1 = eENNNLFIOIE;
			string text = $"GameStartShow_{JFDBEBMJNEE}";
			oDIEINPEDAM.trans = gameObject.transform.Find(text);
			if (oDIEINPEDAM.trans != null)
			{
				PlayableDirector componentInChildren = oDIEINPEDAM.trans.GetComponentInChildren<PlayableDirector>();
				if (componentInChildren != null)
				{
					OLMOBAEKODH CS_0024_003C_003E8__locals18 = new OLMOBAEKODH();
					CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2 = oDIEINPEDAM;
					CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.trans.gameObject.SetActive(value: true);
					CS_0024_003C_003E8__locals18.enabled = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM;
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
					CS_0024_003C_003E8__locals18.rootCanvas = Singleton<KOOODOBOGBA>.Instance.LCLMCDEGNKG.GetComponent<Canvas>();
					CS_0024_003C_003E8__locals18.rootCanvas.enabled = false;
					Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: false);
					CS_0024_003C_003E8__locals18.SkipCanvasPrefab = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/SkipCanvas.prefab", MOAEJIFDJCF: false);
					CS_0024_003C_003E8__locals18.obj = UnityEngine.Object.Instantiate(CS_0024_003C_003E8__locals18.SkipCanvasPrefab);
					SkipShowCtrl component = CS_0024_003C_003E8__locals18.obj.GetComponent<SkipShowCtrl>();
					CS_0024_003C_003E8__locals18.OnStopTimeline = () =>
					{
						Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = CS_0024_003C_003E8__locals18.enabled;
						CS_0024_003C_003E8__locals18.rootCanvas.enabled = true;
						Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LPKIKJLHIMG.MMMEBNLMPOD(ECACABAAFDJ: true);
						UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals18.obj);
						Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals18.SkipCanvasPrefab);
						CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.trans.gameObject.SetActive(value: false);
						CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.callback?.Invoke();
					};
					component.onSkip = CS_0024_003C_003E8__locals18.OnStopTimeline;
					componentInChildren.stopped += (PlayableDirector d) =>
					{
						CS_0024_003C_003E8__locals18.OnStopTimeline();
					};
					return;
				}
				UnityEngine.Debug.LogError(SceneManager.GetActiveScene().name + " 节点 GameStartShowRoot/" + text + " 找不到Timeline");
			}
			else
			{
				UnityEngine.Debug.LogError(SceneManager.GetActiveScene().name + " 找不到 GameStartShowRoot/" + text + " 节点");
			}
		}
		else
		{
			UnityEngine.Debug.LogError(SceneManager.GetActiveScene().name + " 找不到 GameStartShowRoot 节点");
		}
		eENNNLFIOIE.callback?.Invoke();
	}

	public virtual int CNPBKPOBKKB()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected void IPNCPAEOHNE()
	{
		if (EIDNMJOFNFF.FLICFJHGNAP(PLIAKPIMEOB))
		{
			KCNALCBOMGF.GICOILDBHMJ(PLIAKPIMEOB);
		}
		if (!GOLHHIBEAII && !string.IsNullOrEmpty(PLIAKPIMEOB.INHCFKICBGD) && (PLIAKPIMEOB.PPDCOPPPEGD == 0 || PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.HOEMHPKCMBO()}TouringScene{PLIAKPIMEOB.BJHIGAPDGBP}", 0) == 0))
		{
			HMFLAOFHNFK CS_0024_003C_003E8__locals14 = new HMFLAOFHNFK();
			CS_0024_003C_003E8__locals14._003C_003E4__this = this;
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
			CS_0024_003C_003E8__locals14.timeline = Singleton<JIHMNDGPNMF>.Instance.CGPCEHKGGOI(PLIAKPIMEOB.INHCFKICBGD);
			PlayableDirector componentInChildren = CS_0024_003C_003E8__locals14.timeline.GetComponentInChildren<PlayableDirector>();
			Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: false);
			CinemachineBrain cinemachineBrain = MNMDFEKCDNE.gameObject.GetComponent<CinemachineBrain>();
			if (cinemachineBrain == null)
			{
				cinemachineBrain = MNMDFEKCDNE.gameObject.AddComponent<CinemachineBrain>();
			}
			if (cinemachineBrain != null)
			{
				foreach (PlayableBinding output in componentInChildren.playableAsset.outputs)
				{
					if (output.outputTargetType == typeof(CinemachineBrain))
					{
						componentInChildren.SetGenericBinding(output.sourceObject, cinemachineBrain);
					}
				}
			}
			CS_0024_003C_003E8__locals14.obj = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/SkipCanvas.prefab");
			SkipShowCtrl component = CS_0024_003C_003E8__locals14.obj.GetComponent<SkipShowCtrl>();
			CS_0024_003C_003E8__locals14.realesed = false;
			CS_0024_003C_003E8__locals14.OnShowEnd = () =>
			{
				if (!CS_0024_003C_003E8__locals14.realesed)
				{
					CS_0024_003C_003E8__locals14.realesed = true;
					Singleton<KOOODOBOGBA>.Instance.ADODIJECHID(FMDHHEJLPML: true);
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals14.timeline);
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals14.obj);
					CS_0024_003C_003E8__locals14._003C_003E4__this.FEOCDAPELPG();
				}
			};
			component.onSkip = CS_0024_003C_003E8__locals14.OnShowEnd;
			componentInChildren.stopped += (PlayableDirector d) =>
			{
				CS_0024_003C_003E8__locals14.OnShowEnd();
			};
		}
		else
		{
			FEOCDAPELPG();
		}
	}

	public abstract void HPKAAMFOCCB();

	protected void ADJBIICJBGD()
	{
		if (PLIAKPIMEOB.CBJELKJFKKC != 0)
		{
			DepthScanManager.instance?.SetScanEnabled(isEnabled: true);
		}
	}

	private IABCJINPGJE PJCECOHOGIC(LAGDGBCOLJP IIOHAGGNGLE, GFLKEGMPCBF PBOFDIFKCJM = null)
	{
		bool flag = DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnemyAIBehaviorTreeDebug);
		bool mMGBJKIKIOI = DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.RoundLog);
		bool hOJHAOPENNA = DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableBattleCommandLog);
		bool jKAHCCHCLBK = DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.ToggleTriggerLog);
		bool hKPGCDCOCNC = false;
		int nDFKDKMGJPE = 0;
		IABCJINPGJE iABCJINPGJE = BKAKIPGNLIN.CEKBLCKNGPI(PLIAKPIMEOB, flag, flag, mMGBJKIKIOI, hOJHAOPENNA, null, IIOHAGGNGLE, hKPGCDCOCNC, jKAHCCHCLBK, nDFKDKMGJPE, null, PBOFDIFKCJM);
		iABCJINPGJE.NPDMGKJOMDO();
		return iABCJINPGJE;
	}

	public virtual void KOFOEHPFELD()
	{
	}
}
