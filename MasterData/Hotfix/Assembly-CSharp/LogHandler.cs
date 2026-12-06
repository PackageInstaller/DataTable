using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class LogHandler : MonoBehaviour
{
	public string url = "http://api-cls.vaneplusgame.com/release/";

	public bool isShowError;

	public bool isShowAssert;

	public bool isShowWarning;

	public bool isShowLog;

	public bool isShowException;

	private static GameObject _logGameobject;

	private void Awake()
	{
		Object.DontDestroyOnLoad(gameObject);
		_loginGame();
	}

	private void OnEnable()
	{
		Application.logMessageReceived += _handleLog;
	}

	private void OnDisable()
	{
		Application.logMessageReceived -= _handleLog;
	}

	public static void InitLogHandler()
	{
		if (!(_logGameobject != null))
		{
			_logGameobject = new GameObject("LogHandle");
			_logGameobject.AddComponent<LogHandler>();
		}
	}

	public static void UnInitLogHandler()
	{
		if (_logGameobject != null)
		{
			Object.Destroy(_logGameobject);
			_logGameobject = null;
		}
	}

	public void SetLevelType(LogType type, bool isEnabel)
	{
		switch (type)
		{
		case LogType.Error:
			isShowError = isEnabel;
			break;
		case LogType.Assert:
			isShowAssert = isEnabel;
			break;
		case LogType.Warning:
			isShowWarning = isEnabel;
			break;
		case LogType.Log:
			isShowLog = isEnabel;
			break;
		case LogType.Exception:
			isShowException = isEnabel;
			break;
		}
	}

	public bool GetLevelType(LogType type)
	{
		return type switch
		{
			LogType.Error => isShowError, 
			LogType.Assert => isShowAssert, 
			LogType.Warning => isShowWarning, 
			LogType.Log => isShowLog, 
			LogType.Exception => isShowException, 
			_ => false, 
		};
	}

	private void _handleLog(string logString, string stackTrace, LogType type)
	{
		switch (type)
		{
		case LogType.Error:
			if (!isShowError)
			{
				return;
			}
			break;
		case LogType.Assert:
			if (!isShowAssert)
			{
				return;
			}
			break;
		case LogType.Warning:
			if (!isShowWarning)
			{
				return;
			}
			break;
		case LogType.Log:
			if (!isShowLog)
			{
				return;
			}
			break;
		case LogType.Exception:
			if (!isShowException)
			{
				return;
			}
			break;
		}
		LogData logData = new LogData();
		logData.Project = "VGAME-R";
		logData.Level = type.ToString();
		logData.Message = logString;
		logData.Stack_Trace = stackTrace;
		logData.Device_Model = SystemInfo.deviceName;
		StartCoroutine(_sendData(logData));
	}

	private IEnumerator _sendData(LogData logmsg)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(logmsg));
		using UnityWebRequest webRequest = new UnityWebRequest(url, "POST");
		webRequest.timeout = 1;
		webRequest.uploadHandler = new UploadHandlerRaw(bytes);
		webRequest.downloadHandler = new DownloadHandlerBuffer();
		webRequest.SetRequestHeader("Content-Type", "application/json");
		yield return webRequest.SendWebRequest();
	}

	private void _loginGame()
	{
		_handleLog("login", "vr", LogType.Error);
	}
}
