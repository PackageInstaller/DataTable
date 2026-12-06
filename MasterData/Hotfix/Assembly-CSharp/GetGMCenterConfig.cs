using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using GF2.SDK;
using LitJson;
using LogEngine;
using MICASDK;
using UnityEngine.Networking;

public static class GetGMCenterConfig
{
	[CompilerGenerated]
	private sealed class _003CGetRequest_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action<string> callBack;

		private UnityWebRequest _003CwebRequest_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CGetRequest_003Ed__17(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003CwebRequest_003E5__2 = UnityWebRequest.Get(url);
					_003C_003E1__state = -3;
					_003C_003E2__current = _003CwebRequest_003E5__2.SendWebRequest();
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -3;
					if (_003CwebRequest_003E5__2.isNetworkError || _003CwebRequest_003E5__2.isHttpError)
					{
						callBack?.Invoke("");
						LoggerHelper.Info("[GetGMCenterConfig] Error: " + _003CwebRequest_003E5__2.error);
					}
					else
					{
						LoggerHelper.Info("[GetGMCenterConfig] Received: " + _003CwebRequest_003E5__2.downloadHandler.text);
						callBack?.Invoke(_003CwebRequest_003E5__2.downloadHandler.text);
					}
					_003C_003Em__Finally1();
					_003CwebRequest_003E5__2 = null;
					return false;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003CwebRequest_003E5__2 != null)
			{
				((IDisposable)_003CwebRequest_003E5__2).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static string _config;

	private static JsonData _configJson;

	public static string _channelType = "";

	public static string _url;

	private static string _PSGWUrl;

	public static string config
	{
		get
		{
			if (string.IsNullOrEmpty(_config))
			{
				string loginConfigJsonStr = "";
				try
				{
					loginConfigJsonStr = SplitConfigTypeClass.GetInstance().GetLoginJson(GameRootTypeClass.GetInstance().LoginTypeIdString());
				}
				catch (Exception message)
				{
					LoggerHelper.Error(message);
				}
				_config = Singlet<PlatformLoginManager>.Instance.GetCurrentServerConfig(loginConfigJsonStr);
			}
			return _config;
		}
	}

	private static JsonData configJson
	{
		get
		{
			if (_configJson == null && !string.IsNullOrEmpty(config))
			{
				_configJson = JsonMapper.ToObject(config);
			}
			return _configJson;
		}
	}

	public static string channelType
	{
		get
		{
			if (string.IsNullOrEmpty(_channelType) || _channelType == "")
			{
				string text = GameSettingConfig.GetResourceCachePath() + "cl.bin";
				LoggerHelper.Info("clPath:" + text);
				if (File.Exists(text))
				{
					_channelType = File.ReadAllText(text);
				}
			}
			return _channelType;
		}
	}

	public static string url
	{
		get
		{
			if (string.IsNullOrEmpty(_url))
			{
				string text = "1.0.0";
				try
				{
					text = $"{ClientConfig.ClientVersion.Major}.{ClientConfig.ClientVersion.Minor}.{ClientConfig.ClientVersion.Client}";
				}
				catch (Exception)
				{
					LoggerHelper.Error("------------------------------------");
					LoggerHelper.Error(ClientConfig.ClientVersion == null);
					LoggerHelper.Error((ClientConfig.ClientVersion != null) ? ClientConfig.ClientVersion.Major.ToString() : "1");
				}
				_url = string.Format("{0}client_environment_config?game_channel_id={1}&version={2}&type_id={3}&sub_id={4}", configJson.get_Item("SDK_ACCOUNT_BASE_URL").String, configJson.get_Item("GAME_CHANNEL_ID").String, text, "3", channelType);
				LoggerHelper.Info("GMCenter:" + _url);
			}
			return _url;
		}
	}

	public static string PSGWUrl
	{
		get
		{
			if (string.IsNullOrEmpty(_PSGWUrl))
			{
				string text = "1.0.0";
				try
				{
					text = $"{ClientConfig.ClientVersion.Major}.{ClientConfig.ClientVersion.Minor}.{ClientConfig.ClientVersion.Client}";
				}
				catch (Exception)
				{
					LoggerHelper.Error("------------------------------------");
					LoggerHelper.Error(ClientConfig.ClientVersion == null);
					LoggerHelper.Error((ClientConfig.ClientVersion != null) ? ClientConfig.ClientVersion.Major.ToString() : "1");
				}
				_PSGWUrl = string.Format("{0}psn_config?game_channel_id={1}&version={2}&type_id={3}", configJson.get_Item("SDK_ACCOUNT_BASE_URL").String, configJson.get_Item("GAME_CHANNEL_ID").String, text, "4");
				LoggerHelper.Info("GMCenter:" + _PSGWUrl);
			}
			return _PSGWUrl;
		}
	}

	public static string GameChannelID => configJson.get_Item("GAME_CHANNEL_ID").String;

	[IteratorStateMachine(typeof(_003CGetRequest_003Ed__17))]
	public static IEnumerator GetRequest(Action<string> callBack)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CGetRequest_003Ed__17(0)
		{
			callBack = callBack
		};
	}
}
