using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Newtonsoft.Json;
using UnityEngine;

namespace Lens.Gameplay.Story.StoryVideoRecord;

public class StoryVideoRecorder : MonoBehaviour
{
	public enum EStatus
	{
		None,
		Init,
		FindLaunchUI,
		Ready,
		End
	}

	[Serializable]
	public class RecordInfo
	{
		[JsonProperty(PropertyName = "story_index")]
		public int storyIndex;

		[JsonProperty(PropertyName = "story_count")]
		public int storyCount = -1;

		[JsonProperty(PropertyName = "account")]
		public string account = "";

		[JsonProperty(PropertyName = "resolution")]
		public string resolution = "1920x1080";

		[JsonProperty(PropertyName = "stories")]
		public List<StoryInfo> storyInfos = new List<StoryInfo>();
	}

	[Serializable]
	public class StoryInfo
	{
		[JsonProperty(PropertyName = "scene_id")]
		public int mapId;

		[JsonProperty(PropertyName = "story_id")]
		public int storyId;

		[JsonProperty(PropertyName = "position")]
		public int[] position = new int[3];

		[JsonProperty(PropertyName = "choice")]
		public List<int> choices = new List<int>();
	}

	public RecordInfo recordInfo;

	public int tryCount;

	public bool isRetrying;

	private EStatus m_Status;

	public Action<string> LogCallback;

	public Action OnUpdate;

	public Action<StoryVideoRecorder> OnReady;

	public Action<StoryVideoRecorder> OnEnd;

	private AppLaunchOptionsUI m_LaunchOptionsUI;

	private float m_WaitTIme = 1f;

	public void Run()
	{
		m_Status = EStatus.Init;
		LogInfo("启动");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
	}

	private void Update()
	{
		m_WaitTIme -= Time.deltaTime;
		if (m_WaitTIme > 0f)
		{
			return;
		}
		m_WaitTIme = 1f;
		if (m_Status == EStatus.Init)
		{
			if (m_LaunchOptionsUI == null)
			{
				m_LaunchOptionsUI = UnityEngine.Object.FindObjectOfType<AppLaunchOptionsUI>();
			}
			if (m_LaunchOptionsUI != null && m_LaunchOptionsUI.enabled)
			{
				LogInfo("找到 AppLaunchOptionsUI 组件");
				m_Status = EStatus.FindLaunchUI;
				m_WaitTIme = 2f;
			}
		}
		else if (m_Status == EStatus.FindLaunchUI)
		{
			RectTransform rectTransform = m_LaunchOptionsUI.transform as RectTransform;
			recordInfo.resolution = $"{Mathf.RoundToInt(rectTransform.rect.width)}x{Mathf.RoundToInt(rectTransform.rect.height)}";
			m_Status = EStatus.Ready;
			OnReady?.Invoke(this);
		}
		else if (m_Status == EStatus.Ready)
		{
			OnUpdate?.Invoke();
		}
	}

	private void OnDestroy()
	{
		LogInfo("结束");
		OnReady = null;
		OnEnd?.Invoke(this);
		OnEnd = null;
		LogCallback = null;
		OnUpdate = null;
		m_Status = EStatus.End;
	}

	private void LogInfo(string logStr)
	{
		if (LogCallback != null)
		{
			LogCallback($"[录制组件] {logStr}");
		}
	}
}
