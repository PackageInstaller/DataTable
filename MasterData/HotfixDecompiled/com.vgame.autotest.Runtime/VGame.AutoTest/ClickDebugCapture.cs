namespace VGame.AutoTest
{
	internal sealed class ClickDebugCapture
	{
		private sealed class Pending
		{
			public int Generation;

			public bool Ready;

			public bool Committed;

			public bool Dropped;

			public bool Written;

			public Texture2D Texture;

			public string ImageSource;

			public string Hierarchy;

			public string HierarchyLabel;

			public int EventIndex = -1;

			public float RecordTime;

			public string Action;

			public string Target;

			public string Vx;

			public string Vy;

			public string Button;

			public Vector2 ScreenPos;

			public bool HasCursor;

			public float CursorVx;

			public float CursorVy;

			public int CursorPx = -1;

			public int CursorPy = -1;
		}

		private const int NodeBudget = 8000;

		private const int ImageLongestSide = 720;

		private static readonly string[] RootPaths = new string[4] { "Index/Global/YIUIRoot", "Index/Gobal/YIUIRoot", "IndexBuild/Index/Global/YIUIRoot", "IndexBuild/Index/Gobal/YIUIRoot" };

		private readonly Dictionary<int, Pending> _pending = new Dictionary<int, Pending>(4);

		private readonly WaitForEndOfFrame _endOfFrame = new WaitForEndOfFrame();

		private readonly StringBuilder _tree = new StringBuilder(4096);

		private bool _sessionOpen;

		private string _directory;

		private int _generation;

		private int _sequence;

		private int _saved;

		private Transform _cachedRoot;

		private bool _loggedCaptureFailure;

		private const int CursorMarkSize = 3;

		private static readonly Color32 CursorMark = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

		private static bool s_loggedCursorFailure;

		private static bool s_loggedResizeFailure;

		public string OutputDirectory => _directory;

		public int SavedCount => _saved;

		private static bool SnapshotsEnabled()
		{
			AutoTestManager instance = AutoTestManager.Instance;
			if (instance != null)
			{
				return instance.RecordClickSnapshots;
			}
			return false;
		}

		public void Begin(string caseName)
		{
			if (_sessionOpen)
			{
				End();
			}
			_saved = 0;
			_sequence = 0;
			_loggedCaptureFailure = false;
			_cachedRoot = null;
			DropAllUncommitted();
			if (!SnapshotsEnabled())
			{
				return;
			}
			try
			{
				_directory = CreateSessionDirectory(caseName);
				WriteManifestHeader();
				_sessionOpen = true;
				AutoTestLog.Info("Click snapshots on. Each ui_click saves a Game View image and a YIUIRoot hierarchy (pointer-down frame) to: " + _directory);
			}
			catch (Exception ex)
			{
				_sessionOpen = false;
				_directory = null;
				AutoTestLog.Warn("Click snapshots disabled for this recording: " + ex.Message);
			}
		}

		public void End()
		{
			if (_sessionOpen || _saved != 0 || !string.IsNullOrEmpty(_directory))
			{
				DropAllUncommitted();
				_sessionOpen = false;
				if (!string.IsNullOrEmpty(_directory))
				{
					AutoTestLog.Info($"Click snapshots saved: {_saved} -> {_directory}");
				}
			}
		}

		public void OnHostDisabled()
		{
			List<int> list = new List<int>(_pending.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				if (_pending.TryGetValue(list[i], out var value))
				{
					_pending.Remove(list[i]);
					if (value.Committed && value.Ready)
					{
						Write(value);
					}
					else
					{
						Drop(value);
					}
				}
			}
		}

		public void Arm(MonoBehaviour host, int pointerId, Vector2 screenPos)
		{
			if (_sessionOpen && !(host == null))
			{
				if (_pending.TryGetValue(pointerId, out var value))
				{
					_pending.Remove(pointerId);
					Drop(value);
				}
				Pending pending = new Pending
				{
					Generation = ++_generation,
					ScreenPos = screenPos
				};
				_pending[pointerId] = pending;
				host.StartCoroutine(CaptureRoutine(pointerId, pending));
			}
		}

		public void CommitClick(int pointerId, RecordedEvent evt, float recordTime)
		{
			if (_sessionOpen && _pending.TryGetValue(pointerId, out var value))
			{
				_pending.Remove(pointerId);
				value.Committed = true;
				value.RecordTime = recordTime;
				if (evt != null)
				{
					value.EventIndex = evt.Index;
					Dictionary<string, object> payload = evt.Payload;
					value.Action = PayloadString(payload, "action");
					value.Target = PayloadString(payload, "target");
					value.Vx = PayloadString(payload, "vx");
					value.Vy = PayloadString(payload, "vy");
					value.Button = PayloadString(payload, "button");
				}
				if (value.Ready)
				{
					Write(value);
				}
			}
		}

		public void Discard(int pointerId)
		{
			if (_pending.TryGetValue(pointerId, out var value))
			{
				_pending.Remove(pointerId);
				Drop(value);
			}
		}

		private IEnumerator CaptureRoutine(int pointerId, Pending pending)
		{
			yield return _endOfFrame;
			if (pending.Dropped)
			{
				yield break;
			}
			if (_pending.TryGetValue(pointerId, out var value) && value != pending && !pending.Committed)
			{
				Drop(pending);
				yield break;
			}
			try
			{
				pending.Texture = ScaleLongestSide(CaptureGameView(out pending.ImageSource));
				pending.Hierarchy = DumpHierarchy(out pending.HierarchyLabel);
				StampCursor(pending);
			}
			catch (Exception ex)
			{
				if (!_loggedCaptureFailure)
				{
					_loggedCaptureFailure = true;
					AutoTestLog.Warn("Click snapshot capture failed: " + ex.Message);
				}
			}
			pending.Ready = true;
			if (pending.Dropped)
			{
				ReleaseTexture(pending);
			}
			else if (pending.Committed)
			{
				Write(pending);
			}
		}

		private void Write(Pending pending)
		{
			if (pending.Written || pending.Dropped)
			{
				return;
			}
			pending.Written = true;
			if (string.IsNullOrEmpty(_directory))
			{
				ReleaseTexture(pending);
				return;
			}
			int num = ++_sequence;
			string text = ((pending.EventIndex >= 0) ? string.Format(CultureInfo.InvariantCulture, "{0:D4}_e{1:D4}", num, pending.EventIndex) : num.ToString("D4", CultureInfo.InvariantCulture));
			string text2 = text + ".png";
			string text3 = text + ".txt";
			string path = Path.Combine(_directory, text2);
			string path2 = Path.Combine(_directory, text3);
			bool flag = false;
			try
			{
				if (pending.Texture != null)
				{
					byte[] array = pending.Texture.EncodeToPNG();
					if (array != null && array.Length != 0)
					{
						File.WriteAllBytes(path, array);
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("Click snapshot " + text + " image write failed: " + ex.Message);
			}
			finally
			{
				ReleaseTexture(pending);
			}
			try
			{
				File.WriteAllText(path2, BuildTreeFile(num, pending, flag ? text2 : null), Encoding.UTF8);
			}
			catch (Exception ex2)
			{
				AutoTestLog.Warn("Click snapshot " + text + " hierarchy write failed: " + ex2.Message);
				text3 = "";
			}
			try
			{
				string contents = string.Format(CultureInfo.InvariantCulture, "{0}\t{1}\t{2:F3}\t{3}\t{4}\t{5}\t{6}\n", num.ToString("D4", CultureInfo.InvariantCulture), pending.EventIndex, pending.RecordTime, SanitizeField(pending.Action), SanitizeField(pending.Target), flag ? text2 : "", SanitizeField(text3));
				File.AppendAllText(Path.Combine(_directory, "manifest.tsv"), contents, Encoding.UTF8);
			}
			catch (Exception ex3)
			{
				AutoTestLog.Warn("Click snapshot " + text + " manifest write failed: " + ex3.Message);
			}
			_saved++;
		}

		private static string BuildTreeFile(int seq, Pending pending, string imageName)
		{
			StringBuilder stringBuilder = new StringBuilder((pending.Hierarchy != null) ? (pending.Hierarchy.Length + 512) : 512);
			stringBuilder.Append("# seq ").Append(seq.ToString("D4", CultureInfo.InvariantCulture)).Append('\n');
			stringBuilder.Append("# eventIndex ").Append(pending.EventIndex.ToString(CultureInfo.InvariantCulture)).Append('\n');
			stringBuilder.Append("# time ").Append(pending.RecordTime.ToString("F3", CultureInfo.InvariantCulture)).Append('\n');
			stringBuilder.Append("# action ").Append(pending.Action ?? "").Append('\n');
			stringBuilder.Append("# target ").Append(pending.Target ?? "").Append('\n');
			stringBuilder.Append("# vx ").Append(pending.Vx ?? "").Append('\n');
			stringBuilder.Append("# vy ").Append(pending.Vy ?? "").Append('\n');
			if (pending.HasCursor)
			{
				stringBuilder.Append("# cursorMark 3x3 rgb(255,0,0) center is the pointer-down position, bottom-left origin\n");
				stringBuilder.Append("# cursorVx ").Append(pending.CursorVx.ToString("F4", CultureInfo.InvariantCulture)).Append('\n');
				stringBuilder.Append("# cursorVy ").Append(pending.CursorVy.ToString("F4", CultureInfo.InvariantCulture)).Append('\n');
				stringBuilder.Append("# cursorPx ").Append(pending.CursorPx.ToString(CultureInfo.InvariantCulture)).Append('\n');
				stringBuilder.Append("# cursorPy ").Append(pending.CursorPy.ToString(CultureInfo.InvariantCulture)).Append('\n');
			}
			if (!string.IsNullOrEmpty(pending.Button))
			{
				stringBuilder.Append("# button ").Append(pending.Button).Append('\n');
			}
			stringBuilder.Append("# hierarchy ").Append(pending.HierarchyLabel ?? "").Append('\n');
			stringBuilder.Append("# image ").Append(imageName ?? "FAILED").Append('\n');
			stringBuilder.Append("# imageSource ").Append(pending.ImageSource ?? "").Append('\n');
			stringBuilder.Append("# when pointer-down frame, before the click handler changes the UI\n");
			stringBuilder.Append("# marks: + activeInHierarchy, - activeSelf false, ~ parent inactive\n");
			stringBuilder.Append("# canvas group on that node: a0 alpha~0, noRay blocksRaycasts false, noHit interactable false\n");
			stringBuilder.Append(pending.Hierarchy ?? "(hierarchy unavailable)\n");
			return stringBuilder.ToString();
		}

		private string DumpHierarchy(out string label)
		{
			label = "";
			Transform transform = FindRoot();
			if (transform == null)
			{
				label = "(YIUIRoot not found)";
				return "(YIUIRoot not found)\n";
			}
			string text = HierarchyPath(transform);
			string text2 = (transform.gameObject.scene.IsValid() ? transform.gameObject.scene.name : "");
			label = (string.IsNullOrEmpty(text2) ? text : (text2 + "/" + text));
			_tree.Length = 0;
			int written = 0;
			bool truncated = false;
			WriteNode(transform, 0, 5, ref written, ref truncated);
			if (truncated)
			{
				_tree.Append("…truncated at ").Append(8000.ToString(CultureInfo.InvariantCulture)).Append(" nodes\n");
			}
			return _tree.ToString();
		}

		private void WriteNode(Transform node, int depth, int maxDepth, ref int written, ref bool truncated)
		{
			if ((node == null) | truncated)
			{
				return;
			}
			if (written >= 8000)
			{
				truncated = true;
				return;
			}
			for (int i = 0; i < depth; i++)
			{
				_tree.Append("  ");
			}
			_tree.Append(SiblingName(node));
			_tree.Append(' ');
			if (!node.gameObject.activeSelf)
			{
				_tree.Append('-');
			}
			else if (!node.gameObject.activeInHierarchy)
			{
				_tree.Append('~');
			}
			else
			{
				_tree.Append('+');
			}
			AppendCanvasGroupMarks(_tree, node);
			written++;
			if (depth >= maxDepth)
			{
				if (node.childCount > 0)
				{
					_tree.Append(" …");
					_tree.Append(node.childCount.ToString(CultureInfo.InvariantCulture));
				}
				_tree.Append('\n');
				return;
			}
			_tree.Append('\n');
			int childCount = node.childCount;
			for (int j = 0; j < childCount; j++)
			{
				if (truncated)
				{
					break;
				}
				WriteNode(node.GetChild(j), depth + 1, maxDepth, ref written, ref truncated);
			}
		}

		private static void AppendCanvasGroupMarks(StringBuilder sb, Transform node)
		{
			CanvasGroup component = node.GetComponent<CanvasGroup>();
			if (!(component == null))
			{
				if (component.alpha < 0.01f)
				{
					sb.Append(" a0");
				}
				if (!component.blocksRaycasts)
				{
					sb.Append(" noRay");
				}
				if (!component.interactable)
				{
					sb.Append(" noHit");
				}
			}
		}

		private Transform FindRoot()
		{
			if (_cachedRoot != null)
			{
				return _cachedRoot;
			}
			for (int i = 0; i < RootPaths.Length; i++)
			{
				GameObject gameObject = GameObject.Find(RootPaths[i]);
				if (gameObject != null)
				{
					_cachedRoot = gameObject.transform;
					return _cachedRoot;
				}
			}
			Transform transform = null;
			Transform[] array = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: true);
			foreach (Transform transform2 in array)
			{
				if (transform2 == null || transform2.name != "YIUIRoot")
				{
					continue;
				}
				if (transform == null)
				{
					transform = transform2;
				}
				Transform parent = transform2.parent;
				if (!(parent == null) && (!(parent.name != "Global") || !(parent.name != "Gobal")))
				{
					Transform parent2 = parent.parent;
					if (parent2 != null && parent2.name == "Index")
					{
						_cachedRoot = transform2;
						return _cachedRoot;
					}
				}
			}
			return transform;
		}

		private void DropAllUncommitted()
		{
			List<int> list = new List<int>(_pending.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				if (_pending.TryGetValue(list[i], out var value) && !value.Committed)
				{
					_pending.Remove(list[i]);
					Drop(value);
				}
			}
		}

		private static void Drop(Pending pending)
		{
			if (!pending.Committed)
			{
				pending.Dropped = true;
				ReleaseTexture(pending);
			}
		}

		private static void ReleaseTexture(Pending pending)
		{
			if (!(pending.Texture == null))
			{
				UnityEngine.Object.Destroy(pending.Texture);
				pending.Texture = null;
			}
		}

		private static string CreateSessionDirectory(string caseName)
		{
			string text = Path.Combine(Path.Combine(Application.persistentDataPath, "AutoTestClickDebug"), SanitizeFolder(caseName));
			try
			{
				if (Directory.Exists(text))
				{
					Directory.Delete(text, recursive: true);
				}
			}
			catch (Exception ex)
			{
				text = text + "_" + DateTime.Now.ToString("HHmmss", CultureInfo.InvariantCulture);
				AutoTestLog.Warn("Could not clear previous click snapshots (" + ex.Message + "). Writing to " + text + ".");
			}
			Directory.CreateDirectory(text);
			return text;
		}

		private void WriteManifestHeader()
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append("# seq = click order (1..N of ui_click only). eventIndex = JSON events[].index.\n");
			stringBuilder.Append("# Image and hierarchy are the pointer-down frame, before the click handler runs.\n");
			stringBuilder.Append("# cursorMark: saved PNG has a 3x3 block of pure red rgb(255,0,0). Its center pixel is the pointer-down position (bottom-left origin). The block is an annotation, not game UI.\n");
			stringBuilder.Append("# Hierarchy is YIUIRoot plus ").Append(5.ToString(CultureInfo.InvariantCulture)).Append(" descendant levels. + active, - inactive, ~ hidden by parent.\n");
			stringBuilder.Append("seq\teventIndex\ttime\taction\ttarget\timage\thierarchy\n");
			File.WriteAllText(Path.Combine(_directory, "manifest.tsv"), stringBuilder.ToString(), Encoding.UTF8);
		}

		private static string SanitizeFolder(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				return "unnamed";
			}
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			foreach (char c in name)
			{
				bool flag = false;
				for (int j = 0; j < invalidFileNameChars.Length; j++)
				{
					if (c == invalidFileNameChars[j])
					{
						flag = true;
						break;
					}
				}
				stringBuilder.Append(flag ? '_' : c);
			}
			string text = stringBuilder.ToString().Trim();
			if (text.Length != 0)
			{
				return text;
			}
			return "unnamed";
		}

		private static string SanitizeField(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "";
			}
			return value.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
		}

		private static string PayloadString(Dictionary<string, object> payload, string key)
		{
			if (payload == null || !payload.TryGetValue(key, out var value) || value == null)
			{
				return null;
			}
			return Convert.ToString(value, CultureInfo.InvariantCulture);
		}

		private static string SiblingName(Transform t)
		{
			if (t.parent == null)
			{
				return t.name;
			}
			int num = 0;
			int num2 = 0;
			Transform parent = t.parent;
			int childCount = parent.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (!(child.name != t.name))
				{
					if (child == t)
					{
						num2 = num;
					}
					num++;
				}
			}
			if (num <= 1)
			{
				return t.name;
			}
			return t.name + "[" + num2.ToString(CultureInfo.InvariantCulture) + "]";
		}

		private static string HierarchyPath(Transform t)
		{
			List<string> list = new List<string>(8);
			while (t != null)
			{
				list.Add(SiblingName(t));
				t = t.parent;
			}
			list.Reverse();
			return string.Join("/", list);
		}

		private static void StampCursor(Pending pending)
		{
			Texture2D texture = pending.Texture;
			if (texture == null)
			{
				return;
			}
			int width = Screen.width;
			int height = Screen.height;
			if (width <= 1 || height <= 1)
			{
				return;
			}
			try
			{
				int num = Mathf.Clamp(Mathf.FloorToInt(pending.ScreenPos.x / (float)width * (float)texture.width), 0, texture.width - 1);
				int num2 = Mathf.Clamp(Mathf.FloorToInt(pending.ScreenPos.y / (float)height * (float)texture.height), 0, texture.height - 1);
				pending.CursorVx = pending.ScreenPos.x / (float)width;
				pending.CursorVy = pending.ScreenPos.y / (float)height;
				pending.CursorPx = num;
				pending.CursorPy = num2;
				pending.HasCursor = true;
				int num3 = 1;
				Fill(texture, num - num3, num2 - num3, 3, 3, CursorMark);
				texture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
			}
			catch (Exception ex)
			{
				if (!s_loggedCursorFailure)
				{
					s_loggedCursorFailure = true;
					AutoTestLog.Warn("Click snapshot cursor stamp failed: " + ex.Message);
				}
			}
		}

		private static void Fill(Texture2D tex, int x, int y, int w, int h, Color32 color)
		{
			int num = x + w;
			int num2 = y + h;
			for (int i = y; i < num2; i++)
			{
				if ((uint)i >= (uint)tex.height)
				{
					continue;
				}
				for (int j = x; j < num; j++)
				{
					if ((uint)j < (uint)tex.width)
					{
						tex.SetPixel(j, i, color);
					}
				}
			}
		}

		private static Texture2D ScaleLongestSide(Texture2D source)
		{
			if (source == null)
			{
				return null;
			}
			int width = source.width;
			int height = source.height;
			int num = Mathf.Max(width, height);
			if (num <= 1 || num == 720)
			{
				return source;
			}
			float num2 = 720f / (float)num;
			int num3 = ((width >= height) ? 720 : Mathf.Max(1, Mathf.RoundToInt((float)width * num2)));
			int num4 = ((height > width) ? 720 : Mathf.Max(1, Mathf.RoundToInt((float)height * num2)));
			RenderTexture renderTexture = null;
			RenderTexture active = RenderTexture.active;
			Texture2D texture2D = null;
			try
			{
				source.filterMode = FilterMode.Bilinear;
				renderTexture = RenderTexture.GetTemporary(num3, num4, 0, RenderTextureFormat.ARGB32);
				Graphics.Blit(source, renderTexture);
				texture2D = new Texture2D(num3, num4, TextureFormat.RGBA32, mipChain: false);
				RenderTexture.active = renderTexture;
				texture2D.ReadPixels(new Rect(0f, 0f, num3, num4), 0, 0);
				texture2D.Apply();
				UnityEngine.Object.Destroy(source);
				return texture2D;
			}
			catch (Exception ex)
			{
				if (texture2D != null)
				{
					UnityEngine.Object.Destroy(texture2D);
				}
				if (!s_loggedResizeFailure)
				{
					s_loggedResizeFailure = true;
					AutoTestLog.Warn("Click snapshot resize failed, saving the original size: " + ex.Message);
				}
				return source;
			}
			finally
			{
				RenderTexture.active = active;
				if (renderTexture != null)
				{
					RenderTexture.ReleaseTemporary(renderTexture);
				}
			}
		}

		private static Texture2D CaptureGameView(out string source)
		{
			source = "";
			Texture2D texture2D = null;
			try
			{
				texture2D = ScreenCapture.CaptureScreenshotAsTexture();
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("CaptureScreenshotAsTexture failed: " + ex.Message);
			}
			if (texture2D != null && texture2D.width > 1 && texture2D.height > 1)
			{
				source = "gameview";
				return texture2D;
			}
			if (texture2D != null)
			{
				UnityEngine.Object.Destroy(texture2D);
			}
			source = "";
			return null;
		}
	}
}
