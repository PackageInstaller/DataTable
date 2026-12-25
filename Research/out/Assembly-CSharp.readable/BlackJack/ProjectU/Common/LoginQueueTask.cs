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

	private E_STATE _0024ycb;

	private string _0024Ycb = "";

	private DateTime _0024zcb;

	private int _0024Zcb;

	private int _0024aCb;

	private string _0024ACb;

	private string _0024bCb;

	private string _0024BCb;

	private string _0024cCb;

	private string _0024CCb;

	private string _0024dCb;

	private string _0024DCb;

	private Action _0024eCb;

	private float _0024ECb;

	private const float _0024fCb = 30f;

	private float _0024FCb;

	private const float _0024gCb = 10f;

	private static LoginQueueTask _0024GCb;

	public static LoginQueueTask _0024VVb()
	{
		if (_0024GCb == null)
		{
			_0024GCb = new LoginQueueTask();
			_0024GCb.Start();
		}
		return _0024GCb;
	}

	public float _0024wVb()
	{
		return 30f;
	}

	public E_STATE _0024WVb()
	{
		return _0024ycb;
	}

	public int _0024xVb()
	{
		return _0024Zcb + 1;
	}

	public int _0024XVb()
	{
		return _0024aCb;
	}

	public string _0024yVb()
	{
		return _0024DCb;
	}

	public string _0024YVb()
	{
		if (_0024ycb == E_STATE.E_CANENTER)
		{
			return $"|{_0024dCb}|{_0024Ycb}";
		}
		return "";
	}

	public void _0024zVb(DateTime p1, string p2)
	{
		if (p1 != DateTime.MinValue)
		{
			_0024dCb = LoginQueueHelper.GetTimeStrFromExpiredTime(p1);
			_0024Ycb = p2;
		}
	}

	public LoginQueueTask()
		: base("LoginQueueTask")
	{
	}

	protected override void OnTick()
	{
		if (_0024ycb == E_STATE.E_QUEUEING)
		{
			if (_0024ECb > _0024wVb())
			{
				string p = $"{_0024CCb}/query?channelId={_0024ACb}&platformName={_0024bCb}&platformAuthId={_0024BCb}&sign={_0024cCb}";
				HttpRequest p2 = MonoSingleton<HttpManager>.Instance._0024wOb(p);
				MonoSingleton<HttpManager>.Instance._0024xOb(p2, (UnityWebRequest unityWebRequest) =>
				{
					Debug.Log("OnQuerySuccess" + unityWebRequest.downloadHandler.text);
					try
					{
						JsonData jsonData = JsonMapper.ToObject(unityWebRequest.downloadHandler.text);
						string p3 = jsonData["errorMsg"].ToString();
						if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
						{
							switch (((IJsonWrapper)jsonData["queryState"]).GetInt())
							{
							case 1:
								_0024ECb = 0f;
								_0024ycb = E_STATE.E_CANENTER;
								_0024Ycb = jsonData["sign"].ToString();
								_0024dCb = jsonData["loginQueueTime"].ToString();
								if (!string.IsNullOrEmpty(_0024dCb))
								{
									CultureInfo provider = new CultureInfo("en-US");
									DateTime.TryParseExact(_0024dCb, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024zcb);
								}
								Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
								if (_0024eCb != null)
								{
									_0024eCb();
								}
								break;
							case 2:
								_0024ycb = E_STATE.E_QUEUEING;
								_0024Zcb = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
								_0024aCb = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
								Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_WAITING);
								break;
							}
							Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
						}
						else
						{
							Debug.LogError(p3);
							Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
							_0024ycb = E_STATE.E_INIT;
						}
					}
					catch (Exception ex)
					{
						Debug.LogError(ex);
						_0024ycb = E_STATE.E_INIT;
						Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
					}
				}, (UnityWebRequest unityWebRequest) =>
				{
					Debug.LogError("LoginQueue OnQueryFail: " + unityWebRequest.error);
					Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
					_0024ycb = E_STATE.E_INIT;
				});
				_0024ECb = 0f;
			}
			else
			{
				_0024ECb += Time.deltaTime;
			}
		}
		base.OnTick();
	}

	public bool _0024ZVb(LoginUIServerInfo.AreaInfo p1, int p2)
	{
		LoginUIServerInfo.ServerInfo serverInfo = null;
		if (p1 != null)
		{
			foreach (LoginUIServerInfo.ServerInfo serverInfo2 in p1.m_serverInfoList)
			{
				if (serverInfo2.GetServerId() == p2)
				{
					serverInfo = serverInfo2;
					_0024DCb = serverInfo.m_serverName;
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

	public void _0024awb(string p1, string p2, string p3, string p4, Action p5)
	{
		if (_0024ycb == E_STATE.E_INIT || _0024ycb == E_STATE.E_CANENTER)
		{
			_0024eCb = p5;
			_0024ECb = 0f;
			if (_0024FCb > Time.realtimeSinceStartup && _0024ycb == E_STATE.E_CANENTER)
			{
				Debug.Log("LoginQueue: StartQuery in cache!");
				Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
				if (_0024eCb != null)
				{
					_0024eCb();
				}
				return;
			}
			_0024FCb = Time.realtimeSinceStartup + 10f;
			_0024ACb = p2;
			_0024bCb = p3;
			_0024BCb = p4;
			_0024CCb = p1;
			string p6 = LoginQueueHelper.MakeUrlSign("321.*-abc.*", p2, p3, p4);
			_0024cCb = MD5Utility.GetStringMD5(p6);
			string p7 = $"{_0024CCb}/query?channelId={_0024ACb}&platformName={_0024bCb}&platformAuthId={_0024BCb}&sign={_0024cCb}";
			HttpRequest p8 = MonoSingleton<HttpManager>.Instance._0024wOb(p7);
			MonoSingleton<HttpManager>.Instance._0024xOb(p8, (UnityWebRequest unityWebRequest) =>
			{
				Debug.Log("OnQuerySuccess" + unityWebRequest.downloadHandler.text);
				try
				{
					JsonData jsonData = JsonMapper.ToObject(unityWebRequest.downloadHandler.text);
					string p9 = jsonData["errorMsg"].ToString();
					if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
					{
						switch (((IJsonWrapper)jsonData["queryState"]).GetInt())
						{
						case 1:
							_0024ECb = 0f;
							_0024ycb = E_STATE.E_CANENTER;
							_0024Ycb = jsonData["sign"].ToString();
							_0024dCb = jsonData["loginQueueTime"].ToString();
							if (!string.IsNullOrEmpty(_0024dCb))
							{
								CultureInfo provider = new CultureInfo("en-US");
								DateTime.TryParseExact(_0024dCb, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024zcb);
							}
							Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
							if (_0024eCb != null)
							{
								_0024eCb();
							}
							break;
						case 2:
							_0024ycb = E_STATE.E_QUEUEING;
							_0024Zcb = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
							_0024aCb = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
							Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_WAITING);
							break;
						}
						Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
					}
					else
					{
						Debug.LogError(p9);
						Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
						_0024ycb = E_STATE.E_INIT;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					_0024ycb = E_STATE.E_INIT;
					Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				}
			}, (UnityWebRequest unityWebRequest) =>
			{
				Debug.LogError("LoginQueue OnQueryFail: " + unityWebRequest.error);
				Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				_0024ycb = E_STATE.E_INIT;
			});
		}
		else
		{
			Debug.LogError("LoginQueue: State Error: " + _0024ycb);
		}
	}

	public void _0024Awb(Action p1 = null)
	{
		if (_0024ycb != E_STATE.E_QUEUEING)
		{
			return;
		}
		string p2 = $"{_0024CCb}/cancelqueue?channelId={_0024ACb}&platformName={_0024bCb}&platformAuthId={_0024BCb}&sign={_0024cCb}";
		HttpRequest p3 = MonoSingleton<HttpManager>.Instance._0024wOb(p2);
		MonoSingleton<HttpManager>.Instance._0024xOb(p3, (UnityWebRequest unityWebRequest) =>
		{
			JsonData jsonData = JsonMapper.ToObject(unityWebRequest.downloadHandler.text);
			if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0 && _0024ycb == E_STATE.E_QUEUEING)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_CANCEL_SUCCESS);
				_0024ycb = E_STATE.E_INIT;
			}
			else
			{
				string text = jsonData["errorMsg"].ToString();
				Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
				Debug.LogError("LoginQueue OnCancelQuerySuccess: " + text);
			}
		}, (UnityWebRequest unityWebRequest) =>
		{
			Debug.LogError("LoginQueue OnCancelQueryFail: " + unityWebRequest.error);
			Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
		});
	}

	public void _0024bwb(string p1)
	{
		if (_0024ycb == E_STATE.E_QUEUEING)
		{
			if (p1 == _0024ACb)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_RETURN_SELECTSERVER);
			}
			else
			{
				_0024Awb();
			}
		}
	}

	private void _0024Bwb(UnityWebRequest p1)
	{
		Debug.Log("OnQuerySuccess" + p1.downloadHandler.text);
		try
		{
			JsonData jsonData = JsonMapper.ToObject(p1.downloadHandler.text);
			string p2 = jsonData["errorMsg"].ToString();
			if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
			{
				switch (((IJsonWrapper)jsonData["queryState"]).GetInt())
				{
				case 1:
					_0024ECb = 0f;
					_0024ycb = E_STATE.E_CANENTER;
					_0024Ycb = jsonData["sign"].ToString();
					_0024dCb = jsonData["loginQueueTime"].ToString();
					if (!string.IsNullOrEmpty(_0024dCb))
					{
						CultureInfo provider = new CultureInfo("en-US");
						DateTime.TryParseExact(_0024dCb, "yyyy-MM-dd-HH-mm-ss", provider, DateTimeStyles.None, out _0024zcb);
					}
					Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_CAN_ENTER);
					if (_0024eCb != null)
					{
						_0024eCb();
					}
					break;
				case 2:
					_0024ycb = E_STATE.E_QUEUEING;
					_0024Zcb = ((IJsonWrapper)jsonData["queueNums"]).GetInt();
					_0024aCb = ((IJsonWrapper)jsonData["WaitMin"]).GetInt();
					Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_WAITING);
					break;
				}
				Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_SUCCESS);
			}
			else
			{
				Debug.LogError(p2);
				Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
				_0024ycb = E_STATE.E_INIT;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			_0024ycb = E_STATE.E_INIT;
			Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
		}
	}

	private void _0024cwb(UnityWebRequest p1)
	{
		Debug.LogError("LoginQueue OnQueryFail: " + p1.error);
		Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_QUERY_FAIL);
		_0024ycb = E_STATE.E_INIT;
	}

	private void _0024Cwb(UnityWebRequest p1)
	{
		JsonData jsonData = JsonMapper.ToObject(p1.downloadHandler.text);
		if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0 && _0024ycb == E_STATE.E_QUEUEING)
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_CANCEL_SUCCESS);
			_0024ycb = E_STATE.E_INIT;
		}
		else
		{
			string text = jsonData["errorMsg"].ToString();
			Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
			Debug.LogError("LoginQueue OnCancelQuerySuccess: " + text);
		}
	}

	private void _0024dwb(UnityWebRequest p1)
	{
		Debug.LogError("LoginQueue OnCancelQueryFail: " + p1.error);
		Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_CANCEL_FAIL);
	}

	private void _0024Dwb(UnityWebRequest p1)
	{
		JsonData jsonData = JsonMapper.ToObject(p1.downloadHandler.text);
		if (((IJsonWrapper)jsonData["errorCode"]).GetInt() == 0)
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_HEART_SUCCESS);
			return;
		}
		string text = jsonData["errorMsg"].ToString();
		Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_HEART_FAIL);
		Debug.LogError("LoginQueue OnHeartSuccess: " + text);
	}

	private void _0024ewb(UnityWebRequest p1)
	{
		Debug.LogError("LoginQueue OnHeartFail: " + p1.error);
		Singleton<EventManager>.Instance._0024bOb(EventID.LOGIN_QUEUE_HEART_FAIL);
	}
}
