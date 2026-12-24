namespace VGame.AutoTest
{
	internal static class UiProbe
	{
		public static GameObject FindByPath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			GameObject gameObject = GameObject.Find(path);
			if (gameObject != null)
			{
				return gameObject;
			}
			string text = LeafOf(path);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			Transform[] array = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: true);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].name == text)
				{
					return array[i].gameObject;
				}
			}
			return null;
		}

		public static string PathOf(Transform t)
		{
			if (t == null)
			{
				return null;
			}
			List<string> list = new List<string>(8);
			while (t != null)
			{
				list.Add(t.name);
				t = t.parent;
			}
			list.Reverse();
			return string.Join("/", list);
		}

		public static string LeafOf(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return path;
			}
			int num = path.LastIndexOf('/');
			if (num < 0)
			{
				return path;
			}
			return path.Substring(num + 1);
		}

		public static bool IsVisible(string path)
		{
			GameObject gameObject = FindByPath(path);
			if (gameObject != null)
			{
				return gameObject.activeInHierarchy;
			}
			return false;
		}

		public static int ChildCount(string path)
		{
			GameObject gameObject = FindByPath(path);
			if (!(gameObject != null))
			{
				return -1;
			}
			return gameObject.transform.childCount;
		}

		public static string ReadText(string path)
		{
			GameObject gameObject = FindByPath(path);
			if (!(gameObject != null))
			{
				return null;
			}
			return ReadTextOf(gameObject);
		}

		public static string ReadTextOf(GameObject go)
		{
			if (go == null)
			{
				return null;
			}
			string text = ReadTextDirect(go);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!(componentsInChildren[i] == null) && !(componentsInChildren[i].gameObject == go))
				{
					string text2 = ReadTextDirect(componentsInChildren[i].gameObject);
					if (!string.IsNullOrEmpty(text2))
					{
						return text2;
					}
				}
			}
			return null;
		}

		private static string ReadTextDirect(GameObject go)
		{
			UnityEngine.Component[] components = go.GetComponents<UnityEngine.Component>();
			for (int i = 0; i < components.Length; i++)
			{
				string text = ReadTextFromComponent(components[i]);
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			return null;
		}

		private static string ReadTextFromComponent(UnityEngine.Component c)
		{
			if (c == null)
			{
				return null;
			}
			Type type = c.GetType();
			string name = type.Name;
			if (!(name == "Text") && name.IndexOf("TextMeshPro", StringComparison.Ordinal) < 0 && name.IndexOf("TMP_Text", StringComparison.Ordinal) < 0)
			{
				return null;
			}
			PropertyInfo property = type.GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
			if (property == null || property.PropertyType != typeof(string))
			{
				return null;
			}
			try
			{
				return property.GetValue(c) as string;
			}
			catch
			{
				return null;
			}
		}

		public static Transform FindPanelScope(GameObject target)
		{
			if (target == null)
			{
				return null;
			}
			Transform transform = target.transform;
			Transform result = transform;
			while (transform != null)
			{
				if (LooksLikePanel(transform.name))
				{
					result = transform;
				}
				transform = transform.parent;
			}
			return result;
		}

		private static bool LooksLikePanel(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			if (name.IndexOf("Panel", StringComparison.Ordinal) < 0 && name.IndexOf("View", StringComparison.Ordinal) < 0)
			{
				return name.IndexOf("Popup", StringComparison.Ordinal) >= 0;
			}
			return true;
		}

		public static bool HasOwnPointerHandler(GameObject go)
		{
			if (go == null)
			{
				return false;
			}
			UnityEngine.Component[] components = go.GetComponents<UnityEngine.Component>();
			foreach (UnityEngine.Component component in components)
			{
				if (!(component == null))
				{
					if (component is IPointerClickHandler)
					{
						return true;
					}
					if (component is IPointerDownHandler)
					{
						return true;
					}
					if (component is IPointerUpHandler)
					{
						return true;
					}
					if (component is IDragHandler)
					{
						return true;
					}
					if (component is IBeginDragHandler)
					{
						return true;
					}
					if (component is IScrollHandler)
					{
						return true;
					}
					if (component is ISubmitHandler)
					{
						return true;
					}
					if (component is Selectable)
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}
