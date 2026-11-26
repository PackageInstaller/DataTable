using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class UIPerformanceCollecter : MonoBehaviour
{
	private class MonitorInstance
	{
		private string _uiName;

		private Coroutine coroutine;

		private float _totalFps;

		private float _minFps = float.PositiveInfinity;

		private int _frameCount;

		private float _duration;

		private int _uid;

		private Action<string> _endCb;

		private bool _isFirstCollect;

		private const float MaxDuration = 10f;

		public string uiName => _uiName;

		public int uid => _uid;

		public float totalFps => _totalFps;

		public float minFps => _minFps;

		public int frameCount => _frameCount;

		public float duration => _duration;

		public bool isFirstCollect => _isFirstCollect;

		public MonitorInstance(string ui, int uid, Action<string> callback, bool isFirstCollect)
		{
			_uiName = ui;
			_uid = uid;
			_endCb = callback;
			_isFirstCollect = isFirstCollect;
		}

		public void Start()
		{
			coroutine = Instance.StartCoroutine(Monitor());
		}

		public void StopAndSave()
		{
			if (coroutine != null)
			{
				Instance.StopCoroutine(coroutine);
			}
			SaveData();
		}

		private IEnumerator Monitor()
		{
			yield return null;
			while (_duration < 10f)
			{
				_duration += Time.deltaTime;
				float num = 1f / Time.deltaTime;
				_totalFps += num;
				_frameCount++;
				if (num < _minFps)
				{
					_minFps = num;
				}
				yield return null;
			}
			SaveData();
		}

		private void SaveData()
		{
			_endCb(uiName);
			if (_frameCount == 0)
			{
				UIPerformanceMgr.Instance.ReleaseOpenCostCache(_uid);
				return;
			}
			if (!_isFirstCollect)
			{
				UIPerformanceMgr.Instance.ReleaseOpenCostCache(_uid);
				return;
			}
			UIPerformanceData data = new UIPerformanceData
			{
				uiName = uiName,
				uid = _uid,
				lowestFps = _minFps,
				averageFps = _totalFps / (float)_frameCount,
				duration = _duration
			};
			UIPerformanceMgr.Instance.SaveData(data);
		}
	}

	public bool showDebugPanel;

	private Rect panelRect = new Rect(50f, 50f, 620f, 860f);

	private Vector2 scrollPos;

	private GUIStyle headerStyle;

	private GUIStyle labelStyle;

	private GUIStyle labelStyleRed;

	private static UIPerformanceCollecter instance;

	private Dictionary<string, MonitorInstance> monitors = new Dictionary<string, MonitorInstance>();

	public Dictionary<string, int> UICollected = new Dictionary<string, int>();

	public static UIPerformanceCollecter Instance
	{
		get
		{
			if (instance == null)
			{
				GameObject gameObject = new GameObject("UIPerformanceCollecter");
				instance = gameObject.AddComponent<UIPerformanceCollecter>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return instance;
		}
	}

	private void InitStyles()
	{
		if (headerStyle == null)
		{
			headerStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 22,
				fontStyle = FontStyle.Bold
			};
			labelStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 16
			};
			labelStyleRed = new GUIStyle(GUI.skin.label)
			{
				fontSize = 22,
				fontStyle = FontStyle.Bold
			};
			labelStyleRed.normal.textColor = Color.red;
		}
	}

	private void OnGUI()
	{
		if (showDebugPanel)
		{
			InitStyles();
			panelRect = GUI.Window(9988, panelRect, DrawPanelWindow, "UI Performance Monitor");
		}
	}

	private void DrawPanelWindow(int id)
	{
		GUILayout.BeginVertical();
		GUILayout.Label("正在统计的 UI（最多显示2个）:", headerStyle);
		GUILayout.Space(8f);
		if (monitors == null)
		{
			GUILayout.Label("monitors == null", labelStyle);
		}
		else
		{
			MonitorInstance[] array;
			try
			{
				array = new MonitorInstance[monitors.Count];
				int num = 0;
				foreach (KeyValuePair<string, MonitorInstance> monitor in monitors)
				{
					array[num++] = monitor.Value;
				}
			}
			catch (Exception)
			{
				array = new MonitorInstance[0];
			}
			MonitorInstance monitorInstance = null;
			MonitorInstance monitorInstance2 = null;
			foreach (MonitorInstance monitorInstance3 in array)
			{
				if (monitorInstance3 != null)
				{
					if (monitorInstance == null || monitorInstance3.uid > monitorInstance.uid)
					{
						monitorInstance2 = monitorInstance;
						monitorInstance = monitorInstance3;
					}
					else if (monitorInstance2 == null || monitorInstance3.uid > monitorInstance2.uid)
					{
						monitorInstance2 = monitorInstance3;
					}
				}
			}
			scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(280f));
			if (monitorInstance == null && monitorInstance2 == null)
			{
				GUILayout.Label("（无正在统计的 UI）", labelStyle);
			}
			else
			{
				DrawOne(monitorInstance);
				DrawOne(monitorInstance2);
			}
			GUILayout.EndScrollView();
		}
		GUILayout.Space(6f);
		GUILayout.Label("自动化遍历（JSON：pageName + options）", headerStyle);
		UIPerformanceAutoCollect.ConfigPath = GUILayout.TextField(UIPerformanceAutoCollect.ConfigPath ?? "", GUILayout.Height(24f));
		GUILayout.BeginHorizontal();
		GUI.enabled = !UIPerformanceAutoCollect.IsRunning;
		if (GUILayout.Button("开始自动化", GUILayout.Height(32f)))
		{
			UIPerformanceAutoCollect.Start();
		}
		GUI.enabled = UIPerformanceAutoCollect.IsRunning;
		if (GUILayout.Button("停止自动化", GUILayout.Height(32f)))
		{
			UIPerformanceAutoCollect.Stop();
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		GUILayout.Label(string.IsNullOrEmpty(UIPerformanceAutoCollect.StatusLine) ? "（未运行自动化）" : UIPerformanceAutoCollect.StatusLine, labelStyle);
		GUILayout.FlexibleSpace();
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("关闭面板", GUILayout.Height(38f)))
		{
			showDebugPanel = false;
		}
		if (GUILayout.Button("导出 CSV", GUILayout.Height(38f)) && UIPerformanceMgr.Instance != null)
		{
			UIPerformanceMgr.Instance.ExportCsv(Path.Combine(UIPerformanceAutoCollect.PerfDataDirectory, "UI性能数据.csv"));
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("开始收集", GUILayout.Height(38f)) && UIPerformanceMgr.Instance != null)
		{
			UIPerformanceMgr.Instance.IsCollecting = true;
		}
		if (GUILayout.Button("结束收集", GUILayout.Height(38f)) && UIPerformanceMgr.Instance != null)
		{
			UIPerformanceMgr.Instance.IsCollecting = false;
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("清空数据", GUILayout.Height(38f)) && UIPerformanceMgr.Instance != null)
		{
			UIPerformanceMgr.Instance.ClearData();
		}
		if (GUILayout.Button("复制到剪贴板", GUILayout.Height(38f)))
		{
			if (UIPerformanceMgr.Instance != null)
			{
				GUIUtility.systemCopyBuffer = UIPerformanceMgr.Instance.GetSummaryText();
			}
			else
			{
				GUIUtility.systemCopyBuffer = "UIPerformanceMgr.Instance is null";
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUILayout.EndVertical();
		GUI.DragWindow();
		void DrawOne(MonitorInstance m)
		{
			if (m != null)
			{
				string text = m.uiName ?? "(null)";
				int uid = m.uid;
				float duration = m.duration;
				int frameCount = m.frameCount;
				float totalFps = m.totalFps;
				float num2 = (float.IsInfinity(m.minFps) ? 0f : m.minFps);
				GUILayout.Label("UI：" + text, labelStyle);
				if (!m.isFirstCollect)
				{
					GUILayout.Label("非首次被统计，导出时不会输出到csv", labelStyleRed);
				}
				GUILayout.Label($"UID：{uid}", labelStyle);
				GUILayout.Label($"时长：{duration:F2} 秒", labelStyle);
				float num3 = ((frameCount > 0) ? (totalFps / (float)frameCount) : 0f);
				GUILayout.Label($"平均 FPS：{num3:F2}", labelStyle);
				GUILayout.Label($"最低 FPS：{num2:F2}", labelStyle);
				GUILayout.Space(6f);
				GUILayout.Box("", GUILayout.Height(1f), GUILayout.ExpandWidth(expand: true));
				GUILayout.Space(6f);
			}
		}
	}

	public void StartTimer(string uiName, int uid)
	{
		if (!UICollected.ContainsKey(uiName))
		{
			UICollected.set_Item(uiName, 0);
		}
		UICollected.get_Item(uiName)++;
		if (!monitors.ContainsKey(uiName))
		{
			MonitorInstance monitorInstance = new MonitorInstance(uiName, uid, InstCb, UICollected.get_Item(uiName) <= 1);
			monitors.Add(uiName, monitorInstance);
			monitorInstance.Start();
		}
	}

	private void InstCb(string uiName)
	{
		if (monitors.TryGetValue(uiName, out var _))
		{
			monitors.Remove(uiName);
		}
	}

	public void Close(string uiName)
	{
		if (monitors.TryGetValue(uiName, out var value))
		{
			monitors.Remove(uiName);
			value.StopAndSave();
		}
	}

	public void ClearData()
	{
		foreach (KeyValuePair<string, MonitorInstance> monitor in monitors)
		{
			monitor.Value.StopAndSave();
		}
		monitors.Clear();
		UICollected.Clear();
	}

	public bool IsUiBeingMonitored(string uiName)
	{
		if (!string.IsNullOrEmpty(uiName) && monitors != null)
		{
			return monitors.ContainsKey(uiName);
		}
		return false;
	}
}
