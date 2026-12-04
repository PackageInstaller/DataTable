using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.HotUpdate;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace IQIGame.Onigao.GamePlay;

public class LoginWebRequest<R> where R : LoginBaseResponse
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendRequest_003Ed__0 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<R> _003C_003Et__builder;

		public LoginRequestBaseData data;

		private UnityWebRequest _003Crequest_003E5__2;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			R result;
			try
			{
				string text3 = default;
				if (num != 0)
				{
					data.sdkName = ManagerCenter.ProjectSetting.BuildInfo.SDKName;
					data.channelNo = (Singleton<SDKModule>.Instance.IsSDKMode() ? Singleton<SDKModule>.Instance.GetChannelNo() : ManagerCenter.ProjectSetting.BuildInfo.ChannelName);
					data.version = Application.version;
					data.packageName = (string.IsNullOrEmpty(Application.identifier) ? "none" : Application.identifier);
					data.mtype = Application.platform.ToString();
					data.system = SystemInfo.operatingSystem;
					data.systype = SystemInfo.deviceModel;
					ref string nettype = ref data.nettype;
					string text;
					if (Application.internetReachability != NetworkReachability.NotReachable)
					{
						text = ((Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork) ? "Mobile" : "WiFi");
					}
					else
					{
						text = "NotReachable";
					}
					nettype = text;
					data.mac = DeviceInfoUtil.GetMacAddressFormat();
					data.idfa = "";
					data.assetVersion = ((!(PatchLogicUtility.CurrResVersion == null)) ? PatchLogicUtility.CurrResVersion.Revision : 0);
					string s = JsonConvert.SerializeObject(data);
					string text2 = Convert.ToBase64String(Encoding.UTF8.GetBytes(s));
					long num2 = DateTimeOffset.Now.ToUnixTimeMilliseconds();
					string arg = MD5Util.CalculateMD5(text2 + num2 + "iqigame0423");
					text3 = ManagerCenter.ProjectSetting.BuildInfo.LoginUrl + data.methodName;
					text3 += $"?data={UnityWebRequest.EscapeURL(text2)}&sign={arg}&timestamp={num2}";
					UnityEngine.Debug.Log("start http request " + text3);
				}
				try
				{
					if (num != 0)
					{
						_003Crequest_003E5__2 = new UnityWebRequest(text3, "GET");
					}
					try
					{
						UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter;
						if (num != 0)
						{
							_003Crequest_003E5__2.timeout = 5;
							_003Crequest_003E5__2.downloadHandler = new DownloadHandlerBuffer();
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
						if (_003Crequest_003E5__2.result != UnityWebRequest.Result.Success || _003Crequest_003E5__2.responseCode != 200)
						{
							LogGame.LogWarning($"Login network error, code: {_003Crequest_003E5__2.responseCode}");
							result = null;
						}
						else
						{
							R val = JsonConvert.DeserializeObject<R>(_003Crequest_003E5__2.downloadHandler.text);
							if (val == null)
							{
								LogGame.LogWarning("Login failed, body:" + _003Crequest_003E5__2.downloadHandler.text);
								result = null;
							}
							else if (val.code != 0)
							{
								LogGame.LogWarning($"Login failed, code = {val.code}");
								result = val;
							}
							else
							{
								result = val;
							}
						}
					}
					finally
					{
						if (num < 0 && _003Crequest_003E5__2 != null)
						{
							((IDisposable)_003Crequest_003E5__2).Dispose();
						}
					}
				}
				catch (UnityWebRequestException arg2)
				{
					LogGame.LogWarning($"Login network error, {arg2}");
					result = null;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					result = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[AsyncStateMachine(typeof(LoginWebRequest<>._003CSendRequest_003Ed__0))]
	public UniTask<R> SendRequest(LoginRequestBaseData data)
	{
		_003CSendRequest_003Ed__0 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<R>.Create();
		stateMachine.data = data;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
