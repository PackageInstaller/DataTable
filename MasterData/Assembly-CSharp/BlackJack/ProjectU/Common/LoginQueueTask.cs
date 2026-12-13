using System;
using System.Globalization;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.UI;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.Networking;

namespace BlackJack.ProjectU.Common;

public class LoginQueueTask : Task
{
	public enum E_STATE
	{
		E_INIT,
		E_QUEUEING,
		E_CANENTER
	}

	private E_STATE _0024fab;

	private string _0024Fab = "";

	private DateTime _0024gab;

	private int _0024Gab;

	private int _0024hab;

	private string _0024Hab;

	private string _0024iab;

	private string _0024Iab;

	private string _0024jab;

	private string _0024Jab;

	private string _0024kab;

	private string _0024Kab;

	private Action _0024lab;

	private float _0024Lab;

	private const float _0024mab = 30f;

	private float _0024Mab;

	private const float _0024nab = 10f;

	private static LoginQueueTask _0024Nab;

	public static LoginQueueTask _0024Jvb()
	{
		if (_0024Nab == null)
		{
			_0024Nab = new LoginQueueTask();
			_0024Nab.Start();
		}
		return _0024Nab;
	}

	public float _0024kvb()
	{
		return 30f;
	}

	public E_STATE _0024Kvb()
	{
		return _0024fab;
	}

	public int _0024lvb()
	{
		return _0024Gab + 1;
	}

	public int _0024Lvb()
	{
		return _0024hab;
	}

	public string _0024mvb()
	{
		return _0024Kab;
	}

	public string _0024Mvb()
	{
		if (_0024fab == E_STATE.E_CANENTER)
		{
			return $"|{_0024kab}|{_0024Fab}";
		}
		return "";
	}

	public void _0024nvb(DateTime _1, string _1)
	{
		if (_1 != DateTime.MinValue)
		{
			_0024kab = LoginQueueHelper.GetTimeStrFromExpiredTime(_1);
			_0024Fab = _1;
		}
	}

	public LoginQueueTask()
		: base("LoginQueueTask")
	{
	}

	protected override void OnTick()
	{
		if (_0024fab == E_STATE.E_QUEUEING)
		{
			if (_0024Lab > _0024kvb())
			{
				string text = $"{_0024Jab}/query?channelId={_0024Hab}&platformName={_0024iab}&platformAuthId={_0024Iab}&sign={_0024jab}";
				HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024Mob(text);
				MonoSingleton<HttpManager>.Instance._0024Nob(httpRequest, (UnityWebRequest unityWebRequest) =>
				{
					Debug.Log("OnQuerySuccess" + unityWebRequest.downloadHandler.text);
					try
					{
						JsonData jsonData = JsonMapper.ToObject(unityWebRequest.downloadHandler.text);
						string text2 = jsonData["errorMsg"].ToString();
						if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
						{
							switch (((IJsonWrapper)jsonData["queryState"]).GetInt())
							{
							case 1:
								_0024Lab = 0f;
								_0024fab = E_STATE.E_CANENTER;
								_0024Fab = jsonData["sign"].ToString();
								_0024kab = jsonData["loginQueueTime"].ToString();
								if (!string.IsNullOrEmpty(_0024kab))
								{
									CultureInfo provider = new CultureInfo("en-US");
									DateTime.TryParseExact(_0024kab, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024gab);
								}
								Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
								if (_0024lab != null)
								{
									_0024lab();
								}
								break;
							case 2:
								_0024fab = E_STATE.E_QUEUEING;
								_0024Gab = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
								_0024hab = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
								Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_WAITING);
								break;
							}
							Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
						}
						else
						{
							Debug.LogError(text2);
							Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
							_0024fab = E_STATE.E_INIT;
						}
					}
					catch (Exception ex)
					{
						Debug.LogError(ex);
						_0024fab = E_STATE.E_INIT;
						Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
					}
				}, (UnityWebRequest unityWebRequest) =>
				{
					Debug.LogError("LoginQueue OnQueryFail: " + unityWebRequest.error);
					Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
					_0024fab = E_STATE.E_INIT;
				});
				_0024Lab = 0f;
			}
			else
			{
				_0024Lab += Time.deltaTime;
			}
		}
		base.OnTick();
	}

	public bool _0024Nvb(LoginUIServerInfo.AreaInfo _1, int _1)
	{
		LoginUIServerInfo.ServerInfo serverInfo = null;
		if (_1 != null)
		{
			foreach (LoginUIServerInfo.ServerInfo serverInfo2 in _1.m_serverInfoList)
			{
				if (serverInfo2.GetServerId() == _1)
				{
					serverInfo = serverInfo2;
					_0024Kab = serverInfo.m_serverName;
					break;
				}
			}
		}
		if (serverInfo != null && serverInfo.m_needLoginQueue)
		{
			return true;
		}
		return false;
	}

	public void _0024ovb(string _1, string _1, string _1, string _1, Action _1)
	{
		if (_0024fab == E_STATE.E_INIT || _0024fab == E_STATE.E_CANENTER)
		{
			_0024lab = _1;
			_0024Lab = 0f;
			if (_0024Mab > Time.realtimeSinceStartup && _0024fab == E_STATE.E_CANENTER)
			{
				Debug.Log("LoginQueue: StartQuery in cache!");
				Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
				if (_0024lab != null)
				{
					_0024lab();
				}
				return;
			}
			_0024Mab = Time.realtimeSinceStartup + 10f;
			_0024Hab = _1;
			_0024iab = _1;
			_0024Iab = _1;
			_0024Jab = _1;
			string text = LoginQueueHelper.MakeUrlSign("321.*-abc.*", _1, _1, _1);
			_0024jab = MD5Utility.GetStringMD5(text);
			string text2 = $"{_0024Jab}/query?channelId={_0024Hab}&platformName={_0024iab}&platformAuthId={_0024Iab}&sign={_0024jab}";
			HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024Mob(text2);
			MonoSingleton<HttpManager>.Instance._0024Nob(httpRequest, (UnityWebRequest unityWebRequest) =>
			{
				Debug.Log("OnQuerySuccess" + unityWebRequest.downloadHandler.text);
				try
				{
					JsonData jsonData = JsonMapper.ToObject(unityWebRequest.downloadHandler.text);
					string text3 = jsonData["errorMsg"].ToString();
					if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
					{
						switch (((IJsonWrapper)jsonData["queryState"]).GetInt())
						{
						case 1:
							_0024Lab = 0f;
							_0024fab = E_STATE.E_CANENTER;
							_0024Fab = jsonData["sign"].ToString();
							_0024kab = jsonData["loginQueueTime"].ToString();
							if (!string.IsNullOrEmpty(_0024kab))
							{
								CultureInfo provider = new CultureInfo("en-US");
								DateTime.TryParseExact(_0024kab, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024gab);
							}
							Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
							if (_0024lab != null)
							{
								_0024lab();
							}
							break;
						case 2:
							_0024fab = E_STATE.E_QUEUEING;
							_0024Gab = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
							_0024hab = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
							Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_WAITING);
							break;
						}
						Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
					}
					else
					{
						Debug.LogError(text3);
						Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
						_0024fab = E_STATE.E_INIT;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					_0024fab = E_STATE.E_INIT;
					Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				}
			}, (UnityWebRequest unityWebRequest) =>
			{
				Debug.LogError("LoginQueue OnQueryFail: " + unityWebRequest.error);
				Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				_0024fab = E_STATE.E_INIT;
			});
		}
		else
		{
			Debug.LogError("LoginQueue: State Error: " + _0024fab);
		}
	}

	public void _0024Ovb(Action _1 = null)
	{
		if (_0024fab != E_STATE.E_QUEUEING)
		{
			return;
		}
		string text = $"{_0024Jab}/cancelqueue?channelId={_0024Hab}&platformName={_0024iab}&platformAuthId={_0024Iab}&sign={_0024jab}";
		HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024Mob(text);
		MonoSingleton<HttpManager>.Instance._0024Nob(httpRequest, (UnityWebRequest unityWebRequest) =>
		{
			JsonData jsonData = JsonMapper.ToObject(unityWebRequest.downloadHandler.text);
			if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0 && _0024fab == E_STATE.E_QUEUEING)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_CANCEL_SUCCESS);
				_0024fab = E_STATE.E_INIT;
			}
			else
			{
				string text2 = jsonData["errorMsg"].ToString();
				Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
				Debug.LogError("LoginQueue OnCancelQuerySuccess: " + text2);
			}
		}, (UnityWebRequest unityWebRequest) =>
		{
			Debug.LogError("LoginQueue OnCancelQueryFail: " + unityWebRequest.error);
			Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
		});
	}

	public void _0024pvb(string _1)
	{
		if (_0024fab == E_STATE.E_QUEUEING)
		{
			if (_1 == _0024Hab)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_RETURN_SELECTSERVER);
			}
			else
			{
				_0024Ovb();
			}
		}
	}

	private void _0024Pvb(UnityWebRequest _1)
	{
		Debug.Log("OnQuerySuccess" + _1.downloadHandler.text);
		try
		{
			JsonData jsonData = JsonMapper.ToObject(_1.downloadHandler.text);
			string text = jsonData["errorMsg"].ToString();
			if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
			{
				switch (((IJsonWrapper)jsonData["queryState"]).GetInt())
				{
				case 1:
					_0024Lab = 0f;
					_0024fab = E_STATE.E_CANENTER;
					_0024Fab = jsonData["sign"].ToString();
					_0024kab = jsonData["loginQueueTime"].ToString();
					if (!string.IsNullOrEmpty(_0024kab))
					{
						CultureInfo provider = new CultureInfo("en-US");
						DateTime.TryParseExact(_0024kab, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024gab);
					}
					Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
					if (_0024lab != null)
					{
						_0024lab();
					}
					break;
				case 2:
					_0024fab = E_STATE.E_QUEUEING;
					_0024Gab = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
					_0024hab = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
					Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_WAITING);
					break;
				}
				Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
			}
			else
			{
				Debug.LogError(text);
				Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				_0024fab = E_STATE.E_INIT;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			_0024fab = E_STATE.E_INIT;
			Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
		}
	}

	private void _0024qvb(UnityWebRequest _1)
	{
		Debug.LogError("LoginQueue OnQueryFail: " + _1.error);
		Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
		_0024fab = E_STATE.E_INIT;
	}

	private void _0024Qvb(UnityWebRequest _1)
	{
		JsonData jsonData = JsonMapper.ToObject(_1.downloadHandler.text);
		if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0 && _0024fab == E_STATE.E_QUEUEING)
		{
			Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_CANCEL_SUCCESS);
			_0024fab = E_STATE.E_INIT;
		}
		else
		{
			string text = jsonData["errorMsg"].ToString();
			Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
			Debug.LogError("LoginQueue OnCancelQuerySuccess: " + text);
		}
	}

	private void _0024rvb(UnityWebRequest _1)
	{
		Debug.LogError("LoginQueue OnCancelQueryFail: " + _1.error);
		Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
	}

	private void _0024Rvb(UnityWebRequest _1)
	{
		JsonData jsonData = JsonMapper.ToObject(_1.downloadHandler.text);
		if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
		{
			Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_HEART_SUCCESS);
			return;
		}
		string text = jsonData["errorMsg"].ToString();
		Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_HEART_FAIL);
		Debug.LogError("LoginQueue OnHeartSuccess: " + text);
	}

	private void _0024svb(UnityWebRequest _1)
	{
		Debug.LogError("LoginQueue OnHeartFail: " + _1.error);
		Singleton<EventManager>.Instance._0024RNb(EventID.LOGIN_QUEUE_HEART_FAIL);
	}
}
