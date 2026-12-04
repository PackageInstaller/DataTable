using UnityEngine;

namespace Test;

public class TestInputKeyMonitor : MonoBehaviour
{
	public bool IsKeyDown_P;

	private static TestInputKeyMonitor _instance;

	public static TestInputKeyMonitor Instance
	{
		get
		{
			if (!Application.isPlaying)
			{
				return null;
			}
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("TestInputKeyMonitor");
				_instance = gameObject.AddComponent<TestInputKeyMonitor>();
				Object.DontDestroyOnLoad(gameObject);
			}
			return _instance;
		}
	}

	private void Awake()
	{
		Debug.LogError("如果你在测试bd相关工具, 那么请忽略, 否则不该出现本脚本");
	}

	private void Update()
	{
		IsKeyDown_P = Input.GetKeyDown(KeyCode.P);
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void DestroySelf()
	{
		Object.Destroy(gameObject);
	}
}
