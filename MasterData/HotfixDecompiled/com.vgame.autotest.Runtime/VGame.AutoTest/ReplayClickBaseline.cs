namespace VGame.AutoTest
{
	internal static class ReplayClickBaseline
	{
		private static readonly HashSet<int> s_checked = new HashSet<int>();

		public static void CheckOnce(RecordedEvent evt)
		{
			if (evt != null && evt.Payload != null && evt.Payload.TryGetValue("action", out var value) && !(value?.ToString() != "ui_click") && s_checked.Add(evt.Index))
			{
				string text = PanelName((!evt.Payload.TryGetValue("target", out var value2)) ? null : value2?.ToString());
				if (!string.IsNullOrEmpty(text) && !IsPanelActive(text))
				{
					string text2 = FindSnapshot((AutoTestManager.Instance != null) ? AutoTestManager.Instance.CurrentTestCaseName : null, evt.Index);
					AutoTestLog.Warn("Click baseline mismatch idx " + evt.Index.ToString(CultureInfo.InvariantCulture) + ": recorded panel '" + text + "' is not active. " + (string.IsNullOrEmpty(text2) ? "No saved snapshot." : ("Snapshot: " + text2)));
				}
			}
		}

		public static string InactiveRecordedPanel(RecordedEvent evt)
		{
			if (evt?.Payload == null)
			{
				return null;
			}
			if (!evt.Payload.TryGetValue("target", out var value))
			{
				return null;
			}
			string text = PanelName(value as string);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (!IsPanelActive(text))
			{
				return text;
			}
			return null;
		}

		private static string PanelName(string target)
		{
			if (string.IsNullOrEmpty(target))
			{
				return null;
			}
			string[] array = target.Split('/');
			for (int num = array.Length - 1; num >= 0; num--)
			{
				string text = array[num];
				string text2 = text.Replace(" (Clone)", "");
				if (!(text2 == "Panel") && !(text2 == "BtnPanel") && !text2.StartsWith("Panel_", StringComparison.Ordinal) && text2.EndsWith("Panel", StringComparison.Ordinal))
				{
					return text;
				}
			}
			return null;
		}

		public static string TargetPanel(RecordedEvent evt)
		{
			if (evt?.Payload == null)
			{
				return null;
			}
			if (!evt.Payload.TryGetValue("target", out var value))
			{
				return null;
			}
			return PanelName(value as string);
		}

		public static bool IsLivePanelActive(string panelName)
		{
			if (!string.IsNullOrEmpty(panelName))
			{
				return IsPanelActive(panelName);
			}
			return false;
		}

		public static bool IsRecordedClickReady(RecordedEvent evt)
		{
			if (evt?.Payload == null)
			{
				return false;
			}
			if (!evt.Payload.TryGetValue("target", out var value))
			{
				return false;
			}
			string text = value as string;
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			string[] array = text.Split('/');
			if (array.Length < 2)
			{
				return false;
			}
			string text2 = array[array.Length - 1];
			string text3 = array[array.Length - 2].Replace(" (Clone)", "");
			int num = text3.IndexOf('[');
			if (num >= 0)
			{
				text3 = text3.Substring(0, num);
			}
			Transform[] array2 = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: false);
			foreach (Transform transform in array2)
			{
				if (!(transform == null) && !(transform.name != text2) && transform.gameObject.activeInHierarchy)
				{
					Transform parent = transform.parent;
					if (!(parent == null) && parent.name.Replace(" (Clone)", "") == text3)
					{
						return true;
					}
				}
			}
			return false;
		}

		private static bool IsPanelActive(string panelName)
		{
			string text = panelName.Replace(" (Clone)", "");
			Transform[] array = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: false);
			foreach (Transform transform in array)
			{
				if (!(transform == null) && transform.gameObject.activeInHierarchy)
				{
					string name = transform.name;
					if (name == panelName || name == text || name == text + " (Clone)")
					{
						return true;
					}
				}
			}
			return false;
		}

		public static string MissingNextPanel(RecordedEvent evt)
		{
			if (evt == null)
			{
				return null;
			}
			string text = SnapshotDir((AutoTestManager.Instance != null) ? AutoTestManager.Instance.CurrentTestCaseName : null);
			if (text == null)
			{
				return null;
			}
			int num = NextSnapshotIndex(text, evt.Index);
			if (num < 0)
			{
				return null;
			}
			HashSet<string> hashSet = ActivePanels(text, evt.Index);
			HashSet<string> hashSet2 = ActivePanels(text, num);
			if (hashSet == null || hashSet2 == null)
			{
				return null;
			}
			foreach (string item in hashSet2)
			{
				if (!hashSet.Contains(item) && !IsPanelActive(item))
				{
					return item;
				}
			}
			return null;
		}

		public static string LiveNewSnapshotPanel(RecordedEvent evt)
		{
			if (evt == null)
			{
				return null;
			}
			string text = SnapshotDir((AutoTestManager.Instance != null) ? AutoTestManager.Instance.CurrentTestCaseName : null);
			if (text == null)
			{
				return null;
			}
			int num = NextSnapshotIndex(text, evt.Index);
			if (num < 0)
			{
				return null;
			}
			HashSet<string> hashSet = ActivePanels(text, evt.Index);
			HashSet<string> hashSet2 = ActivePanels(text, num);
			if (hashSet == null || hashSet2 == null)
			{
				return null;
			}
			foreach (string item in hashSet2)
			{
				if (!hashSet.Contains(item) && !IsChromePanel(item) && IsPanelActive(item))
				{
					return item;
				}
			}
			return null;
		}

		public static bool IsChromePanel(string panelName)
		{
			if (string.IsNullOrEmpty(panelName))
			{
				return false;
			}
			string text = panelName.Replace(" (Clone)", "");
			switch (text)
			{
			default:
				return text == "MapLoadingPanel";
			case "GMEntryPanel":
			case "OpinionEntryPanel":
			case "TipsPanel":
			case "MiniLoadingPanel":
			case "LeftTopTipsPanel":
			case "PauseGameCoverPanel":
			case "ScreenTransitionPanel":
				return true;
			}
		}

		public static bool LiveScreenMatchesClickSnapshots(RecordedEvent evt)
		{
			if (evt == null)
			{
				return false;
			}
			if (InactiveRecordedPanel(evt) != null)
			{
				return false;
			}
			string text = SnapshotDir((AutoTestManager.Instance != null) ? AutoTestManager.Instance.CurrentTestCaseName : null);
			if (text == null)
			{
				return false;
			}
			HashSet<string> hashSet = ActivePanels(text, evt.Index);
			if (hashSet == null)
			{
				return false;
			}
			int num = NextSnapshotIndex(text, evt.Index);
			if (num < 0)
			{
				return false;
			}
			HashSet<string> hashSet2 = ActivePanels(text, num);
			if (hashSet2 == null)
			{
				return false;
			}
			foreach (string item in hashSet2)
			{
				if (!hashSet.Contains(item) && !IsPanelActive(item))
				{
					return false;
				}
			}
			return true;
		}

		private static string SnapshotDir(string caseName)
		{
			if (string.IsNullOrEmpty(caseName))
			{
				return null;
			}
			DirectoryInfo parent = Directory.GetParent(Application.dataPath);
			if (parent == null)
			{
				return null;
			}
			string text = Path.Combine(parent.FullName, "Logs", "AutoTestClickDebug", caseName);
			if (!Directory.Exists(text))
			{
				return null;
			}
			return text;
		}

		private static int NextSnapshotIndex(string dir, int eventIndex)
		{
			int num = -1;
			string[] files = Directory.GetFiles(dir, "*_e*.txt");
			for (int i = 0; i < files.Length; i++)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
				int num2 = fileNameWithoutExtension.LastIndexOf("_e", StringComparison.Ordinal);
				if (num2 >= 0 && int.TryParse(fileNameWithoutExtension.Substring(num2 + 2), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > eventIndex && (num < 0 || result < num))
				{
					num = result;
				}
			}
			return num;
		}

		private static HashSet<string> ActivePanels(string dir, int eventIndex)
		{
			string text = "_e" + eventIndex.ToString("D4", CultureInfo.InvariantCulture) + ".txt";
			string[] files = Directory.GetFiles(dir, "*" + text);
			if (files.Length == 0)
			{
				return null;
			}
			HashSet<string> hashSet = new HashSet<string>();
			string[] array = File.ReadAllLines(files[0]);
			foreach (string text2 in array)
			{
				if (text2.Length == 0 || text2[0] == '#')
				{
					continue;
				}
				int num = text2.IndexOf(" +", StringComparison.Ordinal);
				if (num >= 0)
				{
					string text3 = text2.Substring(0, num).Trim();
					if (text3.IndexOf("Panel", StringComparison.Ordinal) >= 0 && !text3.StartsWith("Panel_", StringComparison.Ordinal) && !text3.StartsWith("Layer", StringComparison.Ordinal))
					{
						hashSet.Add(text3);
					}
				}
			}
			return hashSet;
		}

		private static string FindSnapshot(string caseName, int eventIndex)
		{
			if (string.IsNullOrEmpty(caseName))
			{
				return null;
			}
			DirectoryInfo parent = Directory.GetParent(Application.dataPath);
			if (parent == null)
			{
				return null;
			}
			string path = Path.Combine(parent.FullName, "Logs", "AutoTestClickDebug", caseName);
			if (!Directory.Exists(path))
			{
				return null;
			}
			string text = "_e" + eventIndex.ToString("D4", CultureInfo.InvariantCulture) + ".png";
			string[] files = Directory.GetFiles(path, "*" + text);
			if (files.Length == 0)
			{
				return null;
			}
			return files[0];
		}
	}
}
