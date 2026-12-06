using System;
using System.Diagnostics;
using System.IO;
using CommonFrameWork;
using UnityEngine;

public class CombatDebugCenter : MonoBehaviour
{
	public enum MMEFDINAFGP
	{
		UDP,
		Log4Net
	}

	public const float LogBoxRed = 1f;

	public const float LogBoxGreen = 175f / 255f;

	public const float LogBoxBlue = 0f;

	public const string LogTitle = "战斗日志";

	public const string BattlefieldGM = "战场GM";

	private static CombatDebugCenter DLFFJDGAKOM;

	[HideInInspector]
	public const int WebSocketPort = 3000;

	[HideInInspector]
	public const int UDPPort = 9527;

	[HideInInspector]
	public MMEFDINAFGP LogSyncMode;

	public static CombatDebugCenter IMEHFOJFKKB => DLFFJDGAKOM;

	private void BHNKOJCMPJJ()
	{
		((DKEDLAFMGNI)Singleton<OGNDAJIEOHA>.Instance.APKALADMIMI).BHNKOJCMPJJ();
	}

	public CombatDebugCenter()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LPAOJCKMCIB()
	{
		if (Singleton<OGNDAJIEOHA>.Instance != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.EDEEJPGNJDP();
		}
	}

	public static void FGPAMOGGBNO()
	{
		string text = Directory.GetParent(Application.dataPath)?.FullName;
		if (text == null)
		{
			return;
		}
		string text2 = Path.Combine(text, "Tools", "ClientTools", "CombatLogger_WebVer", "release", "start.vbs ");
		if (File.Exists(text2))
		{
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "wscript",
				Arguments = $"\"{text2}\" --web-port={3000} --udp-port={9527}",
				WorkingDirectory = text,
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = false,
				RedirectStandardError = false
			};
			try
			{
				Process process = Process.Start(startInfo);
				UnityEngine.Debug.Log("已启动 wscript，PID: " + process.Id);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("启动失败: " + ex);
			}
		}
	}

	private void AFFHOPAMHGG()
	{
		((DKEDLAFMGNI)Singleton<OGNDAJIEOHA>.Instance.APKALADMIMI).ONILMCOAJCH();
	}

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
		DLFFJDGAKOM = this;
	}

	private void POGNFJMCKCO()
	{
		((DKEDLAFMGNI)Singleton<OGNDAJIEOHA>.Instance.APKALADMIMI).FDFMENEOEJK(IJGFEIPLPLK: false);
	}

	private void NKPCCEBEFAA()
	{
		((DKEDLAFMGNI)Singleton<OGNDAJIEOHA>.Instance.APKALADMIMI).FDFMENEOEJK(IJGFEIPLPLK: true);
	}
}
