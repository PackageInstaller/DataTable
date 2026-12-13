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

	private E_STATE _0024Acb;

	private string _0024bcb = "";

	private DateTime _0024Bcb;

	private int _0024ccb;

	private int _0024Ccb;

	private string _0024dcb;

	private string _0024Dcb;

	private string _0024ecb;

	private string _0024Ecb;

	private string _0024fcb;

	private string _0024Fcb;

	private string _0024gcb;

	private Action _0024Gcb;

	private float _0024hcb;

	private const float _0024Hcb = 30f;

	private float _0024icb;

	private const float _0024Icb = 10f;

	private static LoginQueueTask _0024jcb;

	public static LoginQueueTask _0024ovb()
	{
		if (_0024jcb == null)
		{
			_0024jcb = new LoginQueueTask();
			_0024jcb.Start();
		}
		return _0024jcb;
	}

	public float _0024Ovb()
	{
		return 30f;
	}

	public E_STATE _0024pvb()
	{
		return _0024Acb;
	}

	public int _0024Pvb()
	{
		return _0024ccb + 1;
	}

	public int _0024qvb()
	{
		return _0024Ccb;
	}

	public string _0024Qvb()
	{
		return _0024gcb;
	}

	public string _0024rvb()
	{
		if (_0024Acb == E_STATE.E_CANENTER)
		{
			return $"|{_0024Fcb}|{_0024bcb}";
		}
		return "";
	}

	public void _0024Rvb(DateTime _1, string _1)
	{
		if (_1 != DateTime.MinValue)
		{
			_0024Fcb = LoginQueueHelper.GetTimeStrFromExpiredTime(_1);
			_0024bcb = _1;
		}
	}

	public LoginQueueTask()
		: base("LoginQueueTask")
	{
	}

	protected override void OnTick()
	{
		if (_0024Acb == E_STATE.E_QUEUEING)
		{
			if (_0024hcb > _0024Ovb())
			{
				string text = $"{_0024fcb}/query?channelId={_0024dcb}&platformName={_0024Dcb}&platformAuthId={_0024ecb}&sign={_0024Ecb}";
				HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024qob(text);
				MonoSingleton<HttpManager>.Instance._0024rob(httpRequest, (UnityWebRequest unityWebRequest) =>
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
								_0024hcb = 0f;
								_0024Acb = E_STATE.E_CANENTER;
								_0024bcb = jsonData["sign"].ToString();
								_0024Fcb = jsonData["loginQueueTime"].ToString();
								if (!string.IsNullOrEmpty(_0024Fcb))
								{
									CultureInfo provider = new CultureInfo("en-US");
									DateTime.TryParseExact(_0024Fcb, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024Bcb);
								}
								Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
								if (_0024Gcb != null)
								{
									_0024Gcb();
								}
								break;
							case 2:
								_0024Acb = E_STATE.E_QUEUEING;
								_0024ccb = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
								_0024Ccb = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
								Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_WAITING);
								break;
							}
							Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
						}
						else
						{
							Debug.LogError(text2);
							Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
							_0024Acb = E_STATE.E_INIT;
						}
					}
					catch (Exception ex)
					{
						Debug.LogError(ex);
						_0024Acb = E_STATE.E_INIT;
						Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
					}
				}, (UnityWebRequest unityWebRequest) =>
				{
					Debug.LogError("LoginQueue OnQueryFail: " + unityWebRequest.error);
					Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
					_0024Acb = E_STATE.E_INIT;
				});
				_0024hcb = 0f;
			}
			else
			{
				_0024hcb += Time.deltaTime;
			}
		}
		base.OnTick();
	}

	public bool _0024svb(LoginUIServerInfo.AreaInfo _1, int _1)
	{
		LoginUIServerInfo.ServerInfo serverInfo = null;
		if (_1 != null)
		{
			foreach (LoginUIServerInfo.ServerInfo serverInfo2 in _1.m_serverInfoList)
			{
				if (serverInfo2.GetServerId() == _1)
				{
					serverInfo = serverInfo2;
					_0024gcb = serverInfo.m_serverName;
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

	public void _0024Svb(string _1, string _1, string _1, string _1, Action _1)
	{
		if (_0024Acb == E_STATE.E_INIT || _0024Acb == E_STATE.E_CANENTER)
		{
			_0024Gcb = _1;
			_0024hcb = 0f;
			if (_0024icb > Time.realtimeSinceStartup && _0024Acb == E_STATE.E_CANENTER)
			{
				Debug.Log("LoginQueue: StartQuery in cache!");
				Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
				if (_0024Gcb != null)
				{
					_0024Gcb();
				}
				return;
			}
			_0024icb = Time.realtimeSinceStartup + 10f;
			_0024dcb = _1;
			_0024Dcb = _1;
			_0024ecb = _1;
			_0024fcb = _1;
			string text = LoginQueueHelper.MakeUrlSign("321.*-abc.*", _1, _1, _1);
			_0024Ecb = MD5Utility.GetStringMD5(text);
			string text2 = $"{_0024fcb}/query?channelId={_0024dcb}&platformName={_0024Dcb}&platformAuthId={_0024ecb}&sign={_0024Ecb}";
			HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024qob(text2);
			MonoSingleton<HttpManager>.Instance._0024rob(httpRequest, (UnityWebRequest unityWebRequest) =>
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
							_0024hcb = 0f;
							_0024Acb = E_STATE.E_CANENTER;
							_0024bcb = jsonData["sign"].ToString();
							_0024Fcb = jsonData["loginQueueTime"].ToString();
							if (!string.IsNullOrEmpty(_0024Fcb))
							{
								CultureInfo provider = new CultureInfo("en-US");
								DateTime.TryParseExact(_0024Fcb, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024Bcb);
							}
							Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
							if (_0024Gcb != null)
							{
								_0024Gcb();
							}
							break;
						case 2:
							_0024Acb = E_STATE.E_QUEUEING;
							_0024ccb = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
							_0024Ccb = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
							Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_WAITING);
							break;
						}
						Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
					}
					else
					{
						Debug.LogError(text3);
						Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
						_0024Acb = E_STATE.E_INIT;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					_0024Acb = E_STATE.E_INIT;
					Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				}
			}, (UnityWebRequest unityWebRequest) =>
			{
				Debug.LogError("LoginQueue OnQueryFail: " + unityWebRequest.error);
				Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				_0024Acb = E_STATE.E_INIT;
			});
		}
		else
		{
			Debug.LogError("LoginQueue: State Error: " + _0024Acb);
		}
	}

	public void _0024tvb(Action _1 = null)
	{
		if (_0024Acb != E_STATE.E_QUEUEING)
		{
			return;
		}
		string text = $"{_0024fcb}/cancelqueue?channelId={_0024dcb}&platformName={_0024Dcb}&platformAuthId={_0024ecb}&sign={_0024Ecb}";
		HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024qob(text);
		MonoSingleton<HttpManager>.Instance._0024rob(httpRequest, (UnityWebRequest unityWebRequest) =>
		{
			JsonData jsonData = JsonMapper.ToObject(unityWebRequest.downloadHandler.text);
			if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0 && _0024Acb == E_STATE.E_QUEUEING)
			{
				Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_CANCEL_SUCCESS);
				_0024Acb = E_STATE.E_INIT;
			}
			else
			{
				string text2 = jsonData["errorMsg"].ToString();
				Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
				Debug.LogError("LoginQueue OnCancelQuerySuccess: " + text2);
			}
		}, (UnityWebRequest unityWebRequest) =>
		{
			Debug.LogError("LoginQueue OnCancelQueryFail: " + unityWebRequest.error);
			Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
		});
	}

	public void _0024Tvb(string _1)
	{
		if (_0024Acb == E_STATE.E_QUEUEING)
		{
			if (_1 == _0024dcb)
			{
				Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_RETURN_SELECTSERVER);
			}
			else
			{
				_0024tvb();
			}
		}
	}

	private void _0024uvb(UnityWebRequest _1)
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
					_0024hcb = 0f;
					_0024Acb = E_STATE.E_CANENTER;
					_0024bcb = jsonData["sign"].ToString();
					_0024Fcb = jsonData["loginQueueTime"].ToString();
					if (!string.IsNullOrEmpty(_0024Fcb))
					{
						CultureInfo provider = new CultureInfo("en-US");
						DateTime.TryParseExact(_0024Fcb, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024Bcb);
					}
					Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
					if (_0024Gcb != null)
					{
						_0024Gcb();
					}
					break;
				case 2:
					_0024Acb = E_STATE.E_QUEUEING;
					_0024ccb = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
					_0024Ccb = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
					Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_WAITING);
					break;
				}
				Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
			}
			else
			{
				Debug.LogError(text);
				Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				_0024Acb = E_STATE.E_INIT;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			_0024Acb = E_STATE.E_INIT;
			Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
		}
	}

	private void _0024Uvb(UnityWebRequest _1)
	{
		Debug.LogError("LoginQueue OnQueryFail: " + _1.error);
		Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_QUERY_FAIL);
		_0024Acb = E_STATE.E_INIT;
	}

	private void _0024vvb(UnityWebRequest _1)
	{
		JsonData jsonData = JsonMapper.ToObject(_1.downloadHandler.text);
		if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0 && _0024Acb == E_STATE.E_QUEUEING)
		{
			Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_CANCEL_SUCCESS);
			_0024Acb = E_STATE.E_INIT;
		}
		else
		{
			string text = jsonData["errorMsg"].ToString();
			Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
			Debug.LogError("LoginQueue OnCancelQuerySuccess: " + text);
		}
	}

	private void _0024Vvb(UnityWebRequest _1)
	{
		Debug.LogError("LoginQueue OnCancelQueryFail: " + _1.error);
		Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
	}

	private void _0024wvb(UnityWebRequest _1)
	{
		JsonData jsonData = JsonMapper.ToObject(_1.downloadHandler.text);
		if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
		{
			Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_HEART_SUCCESS);
			return;
		}
		string text = jsonData["errorMsg"].ToString();
		Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_HEART_FAIL);
		Debug.LogError("LoginQueue OnHeartSuccess: " + text);
	}

	private void _0024Wvb(UnityWebRequest _1)
	{
		Debug.LogError("LoginQueue OnHeartFail: " + _1.error);
		Singleton<EventManager>.Instance._0024vNb(EventID.LOGIN_QUEUE_HEART_FAIL);
	}
}
