using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf;
using MICASDK;
using UnityEngine;

public class DebugCenter : MonoBehaviour
{
	public enum CNHEDBFPMHA
	{
		Common = 10001
	}

	public enum PHJBOCABHFC
	{
		none,
		cn,
		us,
		jp,
		kr,
		tw,
		intl,
		ps,
		vn
	}

	[CompilerGenerated]
	private sealed class GBONPIJPLID
	{
		public string path;

		internal void MHKJJIBIHPJ()
		{
			using Process process = new Process();
			IHFOGIDJFNP CS_0024_003C_003E8__locals4 = new IHFOGIDJFNP();
			process.StartInfo.FileName = "cmd.exe";
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.CreateNoWindow = false;
			process.StartInfo.RedirectStandardInput = true;
			process.StartInfo.RedirectStandardError = true;
			process.StartInfo.RedirectStandardOutput = true;
			CS_0024_003C_003E8__locals4.eOut = null;
			process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
				CS_0024_003C_003E8__locals4.eOut += e.Data;
			};
			process.Start();
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
			string value = "cd " + path;
			process.StandardInput.WriteLine(value);
			process.StandardInput.WriteLine("tables-parser -m=c# -p=false -c=config_tables_client.xml &exit");
			process.StandardInput.AutoFlush = true;
			process.WaitForExit();
			if (CS_0024_003C_003E8__locals4.eOut != string.Empty)
			{
				UnityEngine.Debug.LogError("导表失败！失败原因：" + CS_0024_003C_003E8__locals4.eOut);
			}
			process.Close();
		}

		public GBONPIJPLID()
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
	private sealed class IHFOGIDJFNP
	{
		public string eOut;

		public IHFOGIDJFNP()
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

		internal void DNFKIIAACAM(object sender, DataReceivedEventArgs e)
		{
			eOut += e.Data;
		}
	}

	private Color DNLJKNJLNKF = new Color(0f, 1f, 0f);

	private Color CINMADPJLKP = new Color(0.76f, 0.27f, 0.27f);

	public static DebugCenter Instance;

	public Vector3 CameraAimRotation = new Vector3(45f, -30f, 0f);

	public Vector3 gridStart;

	public Vector3 gridEnd;

	public int width = 1;

	public bool ShowGridGizmos;

	public float CameraSpeed = 180f;

	public bool RunTest;

	public const string AnimationLogTag = "[AnimationLog]";

	private GUIStyle BLIHFKCHCMM;

	private GUIStyle BHCOGEPPFAK;

	private GUIStyle EHACLAGMJNG;

	private Rect LDPDHCPMDDN = new Rect(Screen.width / 2 - 500, 0f, 150f, 50f);

	private Rect BBEIJHMJELK = new Rect(Screen.width / 2 - 340, 0f, 500f, 50f);

	private Rect ACLJCBBFOFM = new Rect(Screen.width / 2 + 170, 0f, 100f, 50f);

	private bool BKKKLEIJJFF;

	public bool SubStageSwitchLog;

	public CursorLockMode CursorLockMode;

	public PHJBOCABHFC RegionType;

	public bool SkipUltraSkill;

	public bool GUIEnable;

	public bool UseMobileLobbyTutorial;

	[JDIMOFDFJIA]
	public uint CurrentStageID;

	public uint StageId;

	public bool DirectEnterStage;

	public bool SupportSkillCutsceneDebug;

	[Range(0f, 60f)]
	[SerializeField]
	public int FrameRate = 60;

	[Range(0f, 5f)]
	public float TimeScale = 1f;

	[SerializeField]
	[Range(0f, 5f)]
	private float timeScaleMultiple = 1f;

	[SerializeField]
	public int RandomSeed;

	public int CombatWebSocketPort = 3000;

	public int CombatUDPPort = 9527;

	[SerializeField]
	[Range(30f, 600f)]
	public int TempSkillTotalFrame = 30;

	[Range(0f, 10f)]
	[SerializeField]
	public uint MaxPrewarmEstimateCount = 3u;

	[SerializeField]
	public NJMGMKJNMAH TableSource = NJMGMKJNMAH.Source_Static;

	[SerializeField]
	public string TableAddress;

	[SerializeField]
	[Tooltip("LocalCache/Data目录下查找Table_Version, 填写Version即可")]
	public uint BackupTableVersion;

	[SerializeField]
	public CNHEDBFPMHA Port = CNHEDBFPMHA.Common;

	[SerializeField]
	public GGKJNKLDCAO DarkZonePlayMode = GGKJNKLDCAO.SLG_SINGLEROUND_CAMP;

	public List<DebugSwitchToggle> DebugSwitchToggles;

	[SerializeField]
	[HideInInspector]
	public bool AudioDebugger;

	public bool BreakNetworkReadThread;

	public bool BreakNetworkWriteThread;

	public bool DisconnectNetwork;

	public bool UseEstimateResult = true;

	public bool RecordMessageInfo;

	public bool BanBattlePopMessage;

	public bool ReconnectAtBeginning;

	[NonSerialized]
	[Range(0f, 200f)]
	public int SleepTime;

	[NonSerialized]
	[Range(1f, 7200f)]
	public int DormTimeScale = 1;

	[NonSerialized]
	[JDIMOFDFJIA]
	public int RuntimeFPS;

	private float NGKCKNHNKBJ;

	private float AALAOCJJIDB = 1f;

	private Queue<int> INKIEIPMJKD = new Queue<int>();

	private int[] NFBBNOCKKCP = new int[20]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		1, 1, 1, 1, 1, 1, 1, 1, 1, 1
	};

	private static string[] BADPNMLOKKL = new string[21]
	{
		"#FFB6C1", "#FF1493", "#FF00FF", "#9932CC", "#6A5ACD", "#00008B", "#1E90FF", "#ADD8E6", "#D4F2E7", "#00FA9A",
		"#00FF00", "#ADFF2F", "#FFFF00", "#FFD700", "#FFA500", "#FFDEAD", "#FF8C00", "#8B4513", "#FF4500", "#F08080",
		"#8B0000"
	};

	private static int PPHPBLJOJPD = -1;

	private static string JPBHBOJLIIE = string.Empty;

	public bool DZCarMiniGameWin;

	private void KAHOMHGCCBG()
	{
		AEIIOPLHILH aEIIOPLHILH = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<AEIIOPLHILH>(LODPNJFOIBN.UIChessGmPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (aEIIOPLHILH == null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessGmPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			return;
		}
		if (aEIIOPLHILH.MLLNNPOCEDM.activeSelf)
		{
			aEIIOPLHILH.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		aEIIOPLHILH.FMIICAKJFJE();
		aEIIOPLHILH.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public static bool BGCHEGAFLBB(EBCNKEFEGNE KNJILPELPNJ)
	{
		if (Instance != null)
		{
			return Instance.FMHDOCKNKHF(KNJILPELPNJ);
		}
		return false;
	}

	private void GDGFLIGHNLK()
	{
		PCIINAAEJCL pCIINAAEJCL = new PCIINAAEJCL();
		pCIINAAEJCL.LPGHBBNLIFA();
		COFKOADEIAK cOFKOADEIAK = (COFKOADEIAK)Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LEADNIFHFPD;
		IABCJINPGJE jPJDLIOBCAB = cOFKOADEIAK.AKKOFPMMLNN;
		IABCJINPGJE jPJDLIOBCAB2 = cOFKOADEIAK.OFOEFOBAIOB;
		Stopwatch stopwatch = Stopwatch.StartNew();
		pCIINAAEJCL.MAOLDPLIAMO(jPJDLIOBCAB, 0L);
		stopwatch.Stop();
		Stopwatch stopwatch2 = Stopwatch.StartNew();
		pCIINAAEJCL.MMPLDGPFEHG(jPJDLIOBCAB2);
		stopwatch2.Stop();
		pCIINAAEJCL.GCOIBHGFMOC();
	}

	public void BMJMBCBLHOD()
	{
	}

	[Conditional("UNITY_EDITOR")]
	public void AAEBFIAGIAK(string OJONEPKHCFD)
	{
	}

	[Conditional("DEBUG")]
	private void MOFHFDEKMEG()
	{
		GGKJCGLJEKO(EBCNKEFEGNE.EnableAbilityLog, BNPBMFCMPDL: true);
	}

	private bool IOPILOKCEFC()
	{
		if (!Input.GetMouseButtonUp(0))
		{
			return false;
		}
		float num = (float)Screen.width / 2f;
		if (Time.time - NGKCKNHNKBJ > AALAOCJJIDB)
		{
			INKIEIPMJKD.Clear();
		}
		NGKCKNHNKBJ = Time.time;
		int item = ((!(Input.mousePosition.x < num)) ? 1 : 0);
		INKIEIPMJKD.Enqueue(item);
		if (INKIEIPMJKD.Count > NFBBNOCKKCP.Length)
		{
			INKIEIPMJKD.Dequeue();
		}
		if (INKIEIPMJKD.Count < NFBBNOCKKCP.Length)
		{
			return false;
		}
		int num2 = 0;
		foreach (int item2 in INKIEIPMJKD)
		{
			if (item2 != NFBBNOCKKCP[num2++])
			{
				return false;
			}
		}
		return true;
	}

	private void AJNCMDFKAPD()
	{
		KJGNPHHFEKO(null);
	}

	private void JNEHFIIDAMF()
	{
		if (FMHDOCKNKHF(EBCNKEFEGNE.EnablePoco))
		{
			try
			{
				UnityEngine.Object obj = UnityEngine.Object.FindObjectOfType(Type.GetType("PocoManager"));
				Assembly.Load("Assembly-CSharp").GetType("PocoManager").GetMethod("Initialize", BindingFlags.Instance | BindingFlags.Public)
					.Invoke(obj, null);
			}
			catch (Exception)
			{
			}
		}
	}

	public void MLOELOEPCIB(float FFABEPFMOEI)
	{
		if (FFABEPFMOEI < 0f)
		{
			FFABEPFMOEI = 0f;
		}
		TimeScale = FFABEPFMOEI;
	}

	private void OnDestroy()
	{
	}

	[Conditional("UNITY_EDITOR")]
	public void IEGECGJMBBG<T>(string FDLGDNLDOLH, Action<T> CLBLKEGJNCF, uint NFOHGCDNEBN, IMessage OJONEPKHCFD)
	{
		Type typeFromHandle = typeof(T);
		if (!(typeFromHandle == typeof(CFEOHNGFJMH)) && !(typeFromHandle == typeof(LAHKLMJFFCE)) && !(typeFromHandle == typeof(PGBBPBIPHNN)) && !(typeFromHandle == typeof(HJEKGHKIFMM)) && !(typeFromHandle == typeof(JEAGFNFKJJC)))
		{
			string oBOKDLDEBGN = null;
			if (CLBLKEGJNCF != null)
			{
				oBOKDLDEBGN = CLBLKEGJNCF?.ToString();
			}
			IEGECGJMBBG(FDLGDNLDOLH, oBOKDLDEBGN, NFOHGCDNEBN, OJONEPKHCFD);
		}
	}

	private void POBMHKHELHH(bool NBGPKFCBCMC, IBNIPDLJNJP CNHMNFDOLHH)
	{
	}

	private void OKMEEKFGMMA()
	{
		Singleton<LGDPLODHGED>.Instance.FPNOHLNDBLA(1, POBMHKHELHH, DNFFMKLIDME: true);
	}

	public static string PCJGPPIKIKM(int EKBHLHACOJD)
	{
		return BADPNMLOKKL[Math.Abs(((EKBHLHACOJD >> 16) | EKBHLHACOJD) * 3) % BADPNMLOKKL.Length];
	}

	public static string OAADOPOCHOI()
	{
		if (Time.frameCount != PPHPBLJOJPD)
		{
			PPHPBLJOJPD = Time.frameCount;
			JPBHBOJLIIE = MGLFOJFLOKG(PPHPBLJOJPD);
		}
		return JPBHBOJLIIE;
	}

	public void IEGECGJMBBG(string FDLGDNLDOLH, string OBOKDLDEBGN, uint NFOHGCDNEBN, IMessage OJONEPKHCFD)
	{
		if (FMHDOCKNKHF(EBCNKEFEGNE.ShowNetLog) && OJONEPKHCFD != null)
		{
			if (!string.IsNullOrEmpty(OBOKDLDEBGN))
			{
				CEEDDDDACJK.MHNDHHHNDFB("Net:  SequenceID = {0} | {1}:{2}\n{3}", NFOHGCDNEBN, FDLGDNLDOLH, OBOKDLDEBGN, JsonFormatter.ToDiagnosticString(OJONEPKHCFD));
			}
			else
			{
				CEEDDDDACJK.MHNDHHHNDFB("Net: SequenceID = {0} | {1}:{2}\n{3}", NFOHGCDNEBN, FDLGDNLDOLH, OBOKDLDEBGN, OJONEPKHCFD);
			}
		}
	}

	private void KEAOCLDIIJO()
	{
		if (GUI.Button(new Rect(0f, (float)Screen.height / 2f - 150f, 50f, 300f), "后退"))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(4294967294u, this);
		}
		if (GUI.Button(new Rect(Screen.width - 50, (float)Screen.height / 2f - 150f, 50f, 300f), "前进"))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(uint.MaxValue, this);
		}
		if (GUI.Button(new Rect((float)Screen.width / 2f - 150f, 0f, 300f, 50f), "快照"))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(4294967293u, this);
		}
	}

	private void GHKMHEKDEAP(float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH < 0f)
		{
			IMBDBDFDNLH = 0f;
		}
		timeScaleMultiple = IMBDBDFDNLH;
	}

	public void KJGNPHHFEKO(object BPHHALPPCME)
	{
		EBCNKEFEGNE[] array = (EBCNKEFEGNE[])Enum.GetValues(typeof(EBCNKEFEGNE));
		DebugSwitchToggles = new List<DebugSwitchToggle>();
		for (int i = 0; i < array.Length; i++)
		{
			DebugSwitchToggle item = new DebugSwitchToggle(array[i]);
			DebugSwitchToggles.Add(item);
		}
	}

	public void DAEMLMNLEMK(uint DHNAGLFEACD = 1u)
	{
		CCDAEFDOEMP cCDAEFDOEMP = new CCDAEFDOEMP
		{
			AGPKDLOOENP = DHNAGLFEACD,
			JJKNCOLEFOO = (CMDGNECGEKI o) =>
			{
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneGameCircuitDialog, cCDAEFDOEMP);
	}

	private void Awake()
	{
		if (Application.isPlaying && Instance != null)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	private void PLCPMAIDDNI()
	{
		Singleton<LGDPLODHGED>.Instance.BPJNEFCHFBJ(EPBALDGNFPO: false, BLBONJINFGD, StageSide.Player1, -1, -1, DNFFMKLIDME: true);
	}

	private void FJNCCNIEEBO()
	{
		AGGIKDFMEOO aGGIKDFMEOO = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<AGGIKDFMEOO>(LODPNJFOIBN.UIGameCommandDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		if (aGGIKDFMEOO == null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGameCommandDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
		}
		else if (aGGIKDFMEOO.MLLNNPOCEDM.activeSelf)
		{
			aGGIKDFMEOO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			aGGIKDFMEOO.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public static string MGLFOJFLOKG(int INBEPFFJIJG)
	{
		return $"<color={PCJGPPIKIKM(INBEPFFJIJG)}>{INBEPFFJIJG}</color>";
	}

	public void CFIFIOMGBHD(uint DHNAGLFEACD = 1u)
	{
		CCDAEFDOEMP cCDAEFDOEMP = new CCDAEFDOEMP
		{
			AGPKDLOOENP = DHNAGLFEACD,
			JJKNCOLEFOO = (CMDGNECGEKI o) =>
			{
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneGameTurntableDialog, cCDAEFDOEMP);
	}

	public void LBFMIBLPGAA()
	{
	}

	private void EJKJCGOFMEA()
	{
		if (!(Singleton<HAMNFKMOPPG>.Instance.HELNGEHAAAG == null))
		{
			Singleton<HAMNFKMOPPG>.Instance.HELNGEHAAAG.JCPJBBJIDAC();
		}
	}

	public void DMMGLMHOMDF()
	{
		foreach (DebugSwitchToggle debugSwitchToggle in DebugSwitchToggles)
		{
			PlayerPrefs.DeleteKey(debugSwitchToggle.OriginalName);
			KJGNPHHFEKO(null);
		}
	}

	public void GGKJCGLJEKO(EBCNKEFEGNE OEJOMDBFCEC, bool BNPBMFCMPDL)
	{
		DebugSwitchToggle value = DebugSwitchToggles.get_Item((int)OEJOMDBFCEC);
		value.Toggled = BNPBMFCMPDL;
		DebugSwitchToggles.set_Item((int)OEJOMDBFCEC, value);
	}

	[Conditional("UNITY_EDITOR")]
	public void JOBAJJDNDHM(uint FFEKBIMOLKK)
	{
		if (FMHDOCKNKHF(EBCNKEFEGNE.DarkOpNetLog))
		{
			List<uint> list = new List<uint>();
			list.Add(1000070u);
			list.Add(1000092u);
			list.Add(4003u);
			list.Add(4008u);
			list.Add(4009u);
			list.Add(1101006u);
			list.Add(1009u);
			list.Contains(FFEKBIMOLKK);
		}
	}

	public void NCEDKPDKKLC()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public void KPEIFOJEGOH()
	{
		MLOELOEPCIB(1f);
	}

	private void OnValidate()
	{
		Cursor.lockState = CursorLockMode;
	}

	public static Color JNAOEIEMMII(int JFDBEBMJNEE)
	{
		if (ColorUtility.TryParseHtmlString(PCJGPPIKIKM(JFDBEBMJNEE), out var color))
		{
			return color;
		}
		return Color.magenta;
	}

	private void DDJKOEPEJEM()
	{
	}

	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
		Cursor.lockState = CursorLockMode.Confined;
		CABDKIHGEDP.OBAIPLGAGJA = FMHDOCKNKHF(EBCNKEFEGNE.HoldBattleGMSetting);
		LBFMIBLPGAA();
		if (GameRootTypeClass.GetInstance().LoginServerType == -1)
		{
			JNEHFIIDAMF();
		}
	}

	private void MPAEDANGJOC()
	{
		_ = TableAddress + "/parsetool/";
	}

	private void LFDJCLOBBKL()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<HGNAHHMJPDP>();
		}
	}

	private void BLBONJINFGD(bool NBGPKFCBCMC, List<EGBMAKFBMOC> JPFCMHEDDEJ, int MAAAEGGLGON)
	{
	}

	[Conditional("UNITY_EDITOR")]
	private async void KDJMCBPEOCG(string LJOKKHADJFE)
	{
		GBONPIJPLID gBONPIJPLID = new GBONPIJPLID();
		gBONPIJPLID.path = LJOKKHADJFE;
		await Task.Run(() =>
		{
			using Process process = new Process();
			IHFOGIDJFNP CS_0024_003C_003E8__locals4 = new IHFOGIDJFNP();
			process.StartInfo.FileName = "cmd.exe";
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.CreateNoWindow = false;
			process.StartInfo.RedirectStandardInput = true;
			process.StartInfo.RedirectStandardError = true;
			process.StartInfo.RedirectStandardOutput = true;
			CS_0024_003C_003E8__locals4.eOut = null;
			process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
				CS_0024_003C_003E8__locals4.eOut += e.Data;
			};
			process.Start();
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
			string value = "cd " + gBONPIJPLID.path;
			process.StandardInput.WriteLine(value);
			process.StandardInput.WriteLine("tables-parser -m=c# -p=false -c=config_tables_client.xml &exit");
			process.StandardInput.AutoFlush = true;
			process.WaitForExit();
			if (CS_0024_003C_003E8__locals4.eOut != string.Empty)
			{
				UnityEngine.Debug.LogError("导表失败！失败原因：" + CS_0024_003C_003E8__locals4.eOut);
			}
			process.Close();
		});
	}

	private void Update()
	{
		if (Screen.fullScreen)
		{
			Cursor.lockState = CursorLockMode.Confined;
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
		}
		Time.timeScale = TimeScale * timeScaleMultiple;
		RuntimeFPS = (int)(1f / Time.deltaTime);
		if (SleepTime > 0)
		{
			Thread.Sleep(SleepTime);
		}
	}

	public static void BMPIGNHANKG(object BPNAMLNEDMJ, string IHIJNGMLPPK)
	{
		if (Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
		{
			IHIJNGMLPPK = string.Format("{0} frame-{1} {2}  : {3}", "[AnimationLog]", OAADOPOCHOI(), BPNAMLNEDMJ.GetType(), IHIJNGMLPPK);
			UnityEngine.Debug.LogWarning(IHIJNGMLPPK);
		}
	}

	public bool FMHDOCKNKHF(EBCNKEFEGNE OEJOMDBFCEC)
	{
		if (DebugSwitchToggles.Count <= (int)OEJOMDBFCEC)
		{
			return false;
		}
		return DebugSwitchToggles.get_Item((int)OEJOMDBFCEC).Toggled;
	}

	public void OnGUI()
	{
		if (AudioDebugger)
		{
			if (BLIHFKCHCMM == null)
			{
				BLIHFKCHCMM = new GUIStyle();
				BLIHFKCHCMM.normal.background = Texture2D.grayTexture;
				BLIHFKCHCMM.fontSize = 30;
				BLIHFKCHCMM.normal.textColor = Color.white;
			}
			if (BHCOGEPPFAK == null)
			{
				BHCOGEPPFAK = new GUIStyle();
				BHCOGEPPFAK.normal.background = Texture2D.grayTexture;
				BHCOGEPPFAK.fontSize = 30;
				BHCOGEPPFAK.normal.textColor = Color.white;
			}
			if (EHACLAGMJNG == null)
			{
				EHACLAGMJNG = new GUIStyle();
				EHACLAGMJNG.normal.background = Texture2D.grayTexture;
				EHACLAGMJNG.fontSize = 30;
				EHACLAGMJNG.normal.textColor = Color.white;
			}
			BLIHFKCHCMM.alignment = TextAnchor.MiddleCenter;
			GUI.Label(LDPDHCPMDDN, "音效调试", BLIHFKCHCMM);
			CGBMGEDJEOK.GLHDNKFANJI = GUI.TextField(BBEIJHMJELK, CGBMGEDJEOK.GLHDNKFANJI, BLIHFKCHCMM);
			if (GUI.Button(ACLJCBBFOFM, "查找", EHACLAGMJNG))
			{
				CGBMGEDJEOK.MBOIIFIOBIN(CGBMGEDJEOK.GLHDNKFANJI);
			}
		}
		if (GUIEnable)
		{
			KEAOCLDIIJO();
		}
	}

	public void OOMKENNLCKG()
	{
		ReconnectAtBeginning = false;
		Singleton<AccountNetCmdHandler>.Instance.CEPEOFDIBDN(null, LMHPDDMLPBM: true, IAAJJJKNHCJ: true, KOPEFMIMJMK: true);
	}

	public void GAMMHPGIMEG()
	{
	}
}
