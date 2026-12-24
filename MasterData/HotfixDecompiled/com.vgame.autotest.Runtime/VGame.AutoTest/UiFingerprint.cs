namespace VGame.AutoTest
{
	internal static class UiFingerprint
	{
		private static readonly HashSet<string> s_volatileNames = new HashSet<string>(StringComparer.Ordinal);

		private static Dictionary<string, string> s_probePrev;

		private static readonly Dictionary<string, int> s_changeCounts = new Dictionary<string, int>(64, StringComparer.Ordinal);

		private static int s_probeSampleCount;

		public const int PROBE_SAMPLES_REQUIRED = 6;

		public const float PROBE_SAMPLE_INTERVAL_S = 0.35f;

		private const int VOLATILE_CHANGE_THRESHOLD = 2;

		private static readonly Stack<Transform> s_walkStack = new Stack<Transform>(256);

		private static readonly List<UnityEngine.Component> s_compBuffer = new List<UnityEngine.Component>(8);

		private static Transform s_cachedRoot;

		private static readonly Dictionary<Type, PropertyInfo> s_textPropCache = new Dictionary<Type, PropertyInfo>();

		public static int VolatileNameCount => s_volatileNames.Count;

		public static bool IsCalibrated => s_probeSampleCount >= 6;

		public static void ResetSession()
		{
			s_volatileNames.Clear();
			s_probePrev = null;
			s_changeCounts.Clear();
			s_probeSampleCount = 0;
			s_cachedRoot = null;
		}

		public static void RecalibrateForNewScene()
		{
			s_probePrev = null;
			s_changeCounts.Clear();
			s_probeSampleCount = 0;
		}

		public static bool ProbeVolatility()
		{
			Transform transform = ResolveRoot();
			if (transform == null)
			{
				return false;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(256, StringComparer.Ordinal);
			CollectText(transform, dictionary);
			s_probeSampleCount++;
			if (s_probePrev != null)
			{
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					if (s_probePrev.TryGetValue(item.Key, out var value) && !string.Equals(value, item.Value, StringComparison.Ordinal))
					{
						s_changeCounts.TryGetValue(item.Key, out var value2);
						value2++;
						s_changeCounts[item.Key] = value2;
						if (value2 >= 2 && s_volatileNames.Add(item.Key))
						{
							AutoTestLog.Info("UI fingerprint: excluding self-updating label '" + item.Key + "' " + $"(text changed {value2}x during calibration with no input dispatched).");
						}
					}
				}
			}
			s_probePrev = dictionary;
			if (s_probeSampleCount >= 6)
			{
				s_probePrev = null;
				s_changeCounts.Clear();
				return true;
			}
			return false;
		}

		public static int Compute(bool includeText)
		{
			int num = 17;
			Transform transform = ResolveRoot();
			if (transform != null)
			{
				return HashSubtree(transform, num, includeText);
			}
			Canvas[] array = UnityEngine.Object.FindObjectsOfType<Canvas>(includeInactive: true);
			for (int i = 0; i < array.Length; i++)
			{
				if (!(array[i] == null) && (!(array[i].transform.parent != null) || !(array[i].transform.parent.GetComponentInParent<Canvas>() != null)))
				{
					num = HashSubtree(array[i].transform, num, includeText);
				}
			}
			return num;
		}

		public static int HashSubtree(Transform root, int seed, bool includeText)
		{
			int num = seed;
			s_walkStack.Clear();
			s_walkStack.Push(root);
			while (s_walkStack.Count > 0)
			{
				Transform transform = s_walkStack.Pop();
				if (transform == null)
				{
					continue;
				}
				num = num * 31 + (transform.gameObject.activeInHierarchy ? 1 : 0);
				num = num * 31 + transform.childCount;
				if (includeText && !s_volatileNames.Contains(transform.name))
				{
					string text = ReadOwnText(transform.gameObject);
					if (text != null)
					{
						num = num * 31 + text.GetHashCode();
					}
				}
				for (int i = 0; i < transform.childCount; i++)
				{
					s_walkStack.Push(transform.GetChild(i));
				}
			}
			return num;
		}

		private static void CollectText(Transform root, Dictionary<string, string> into)
		{
			s_walkStack.Clear();
			s_walkStack.Push(root);
			while (s_walkStack.Count > 0)
			{
				Transform transform = s_walkStack.Pop();
				if (!(transform == null))
				{
					string text = ReadOwnText(transform.gameObject);
					if (text != null)
					{
						into[transform.name] = (into.TryGetValue(transform.name, out var value) ? (value + "\u0001" + text) : text);
					}
					for (int i = 0; i < transform.childCount; i++)
					{
						s_walkStack.Push(transform.GetChild(i));
					}
				}
			}
		}

		private static string ReadOwnText(GameObject go)
		{
			s_compBuffer.Clear();
			go.GetComponents(s_compBuffer);
			for (int i = 0; i < s_compBuffer.Count; i++)
			{
				UnityEngine.Component component = s_compBuffer[i];
				if (component == null)
				{
					continue;
				}
				PropertyInfo propertyInfo = ResolveTextProperty(component.GetType());
				if (propertyInfo == null)
				{
					continue;
				}
				try
				{
					if (propertyInfo.GetValue(component) is string { Length: >0 } text)
					{
						return text;
					}
				}
				catch
				{
				}
			}
			return null;
		}

		private static PropertyInfo ResolveTextProperty(Type type)
		{
			if (s_textPropCache.TryGetValue(type, out var value))
			{
				return value;
			}
			PropertyInfo propertyInfo = null;
			string name = type.Name;
			if (name == "Text" || name.IndexOf("TextMeshPro", StringComparison.Ordinal) >= 0 || name.IndexOf("TMP_Text", StringComparison.Ordinal) >= 0)
			{
				PropertyInfo property = type.GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
				if (property != null && property.PropertyType == typeof(string))
				{
					propertyInfo = property;
				}
			}
			s_textPropCache[type] = propertyInfo;
			return propertyInfo;
		}

		private static Transform ResolveRoot()
		{
			if (s_cachedRoot != null)
			{
				return s_cachedRoot;
			}
			string uiRootName = AutoTestProjectHooks.UiRootName;
			if (string.IsNullOrEmpty(uiRootName))
			{
				return null;
			}
			Transform[] array = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: true);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].name == uiRootName)
				{
					s_cachedRoot = array[i];
					return s_cachedRoot;
				}
			}
			return null;
		}
	}
}
