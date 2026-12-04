#define LOG_PUBLISH
using CSnap.Core;
using GME;
using UnityEngine;

public class GMEEnginePollHelper : MonoBehaviour
{
	public void Awake()
	{
		Object.DontDestroyOnLoad(gameObject);
	}

	public static GMEEnginePollHelper CreateEnginePollHelper()
	{
		GameObject gameObject = new GameObject("EnginePollHelper")
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		Object.DontDestroyOnLoad(gameObject);
		GMEEnginePollHelper gMEEnginePollHelper = gameObject.AddComponent<GMEEnginePollHelper>();
		CSnapLogInstance.Publish($"[GMEEnginePollHelper] CreateEnginePollHelper:{gameObject.GetInstanceID()},{gMEEnginePollHelper}");
		return gMEEnginePollHelper;
	}

	public static bool DestroyEnginePollHelper(GMEEnginePollHelper helper)
	{
		if ((bool)helper)
		{
			if ((bool)helper.gameObject)
			{
				Object.Destroy(helper.gameObject);
			}
			Object.Destroy(helper);
			CSnapLogInstance.Publish($"[GMEEnginePollHelper] DestroyEnginePollHelper:{helper.gameObject.name},{helper}");
		}
		return true;
	}

	public virtual void Update()
	{
		ITMGContext.GetInstance().Poll();
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		CSnapLogInstance.Publish($"[GMEEnginePollHelper] OnApplicationFocus {hasFocus}");
		if (hasFocus)
		{
			ITMGContext.GetInstance().Resume();
		}
		else
		{
			ITMGContext.GetInstance().Pause();
		}
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		Debug.Log($"OnApplicationPause {pauseStatus}");
	}
}
