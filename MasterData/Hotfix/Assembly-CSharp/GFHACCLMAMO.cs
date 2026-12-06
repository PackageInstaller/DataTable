using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class GFHACCLMAMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MNGLCKBNOEO : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string logLine;

		public string platform;

		public string logType;

		public string branch;

		public string clientVersion;

		public GFHACCLMAMO _003C_003E4__this;

		private UnityWebRequest _003Crequest_003E5__2;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			GFHACCLMAMO gFHACCLMAMO = _003C_003E4__this;
			try
			{
				string s = default;
				if (num != 0)
				{
					long num2 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 1000000;
					string deviceModel = SystemInfo.deviceModel;
					string deviceName = SystemInfo.deviceName;
					ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
					logLine = JsonConvert.ToString(logLine);
					s = $"\r\n{{\r\n  \"streams\": [\r\n    {{\r\n      \"stream\": {{\r\n        \"service\": \"unity3d-gf2-loghub\",\r\n        \"job\": \"gf2_log_hub\",\r\n        \"level\": \"err\",\r\n        \"platform\": \"{platform}\",\r\n        \"logType\": \"{logType}\",\r\n        \"branch\": \"{branch}\",\r\n        \"device\": \"{deviceModel}\",\r\n        \"deviceName\": \"{deviceName}\",\r\n        \"uid\": \"{uID}\",\r\n        \"clientVersion\": \"{clientVersion}\"\r\n      }},\r\n      \"values\": [\r\n        [ \"{num2}\", {logLine} ]\r\n      ]\r\n    }}\r\n  ]\r\n}}";
					_003Crequest_003E5__2 = new UnityWebRequest(gFHACCLMAMO.CKNMDPLLDHF, "POST");
				}
				try
				{
					UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter;
					if (num != 0)
					{
						byte[] bytes = Encoding.UTF8.GetBytes(s);
						_003Crequest_003E5__2.uploadHandler = new UploadHandlerRaw(bytes);
						_003Crequest_003E5__2.downloadHandler = new DownloadHandlerBuffer();
						_003Crequest_003E5__2.SetRequestHeader("Content-Type", "application/json");
						awaiter = _003Crequest_003E5__2.SendWebRequest().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
					if (_003Crequest_003E5__2.isNetworkError || _003Crequest_003E5__2.isHttpError)
					{
						UnityEngine.Debug.LogError("Failed to send log to Loki: " + _003Crequest_003E5__2.error + "\nResponse: " + _003Crequest_003E5__2.downloadHandler.text);
					}
				}
				finally
				{
					if (num < 0 && _003Crequest_003E5__2 != null)
					{
						((IDisposable)_003Crequest_003E5__2).Dispose();
					}
				}
				_003Crequest_003E5__2 = null;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public string CKNMDPLLDHF = "http://192.168.62.100:3100/loki/api/v1/push";

	public void CIADHEHLLEC()
	{
		Application.logMessageReceived -= IDHODHEOGKE;
		Application.logMessageReceived += IDHODHEOGKE;
	}

	[AsyncStateMachine(typeof(MNGLCKBNOEO))]
	public UniTask OAADHNPEFNI(string FOMFAONJJPG, string JPDHNALINPF, string DJDFEPCKGBA, string CPJDHEGDNIM, string NGMJNALKGGH)
	{
		MNGLCKBNOEO stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.platform = FOMFAONJJPG;
		stateMachine.logType = JPDHNALINPF;
		stateMachine.branch = DJDFEPCKGBA;
		stateMachine.clientVersion = CPJDHEGDNIM;
		stateMachine.logLine = NGMJNALKGGH;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskMethodBuilder asyncUniTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void IDHODHEOGKE(string OLHLOGNADFE, string OKCDJEBPNLL, LogType PAPJDGEPNMB)
	{
		if ((bool)GameRoot.Instance && (PAPJDGEPNMB == LogType.Exception || PAPJDGEPNMB == LogType.Error))
		{
			string nGMJNALKGGH = OLHLOGNADFE + "\\n" + OKCDJEBPNLL;
			string fOMFAONJJPG = Application.platform.ToString();
			string defaultBranch = GameRoot.Instance.DefaultBranch;
			string jPDHNALINPF = PAPJDGEPNMB.ToString();
			string cPJDHEGDNIM = GameRoot.Instance.ClientVersion;
			if (ClientConfig.ResVersion != null)
			{
				cPJDHEGDNIM = ClientConfig.ResVersion.ToString();
			}
			OAADHNPEFNI(fOMFAONJJPG, jPDHNALINPF, defaultBranch, cPJDHEGDNIM, nGMJNALKGGH);
		}
	}
}
