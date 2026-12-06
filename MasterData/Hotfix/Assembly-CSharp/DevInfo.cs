using System.Diagnostics;
using Framework.Helper;
using UnityEngine;

public class DevInfo : MonoBehaviour
{
	public UILabel infoLabel;

	private string _log;

	private float _time;

	[Conditional("DEBUG_LOG")]
	public static void Log(string content)
	{
		if (MonoSingleton<DevInfo>.Valid())
		{
			MonoSingleton<DevInfo>.Get()._log = content;
		}
	}

	private void Start()
	{
		enabled = false;
	}

	private void Update()
	{
		if (Time.realtimeSinceStartup - _time >= 0.1f)
		{
			_time = Time.realtimeSinceStartup;
			infoLabel.text = _log;
		}
	}

	protected virtual void RefreshInfo()
	{
	}

	protected virtual void ShowInfo()
	{
	}
}
