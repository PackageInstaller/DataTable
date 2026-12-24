namespace Patch
{
	public class VersionWatermarkDisplay : MonoBehaviour
	{
		private const string GameObjectName = "VersionWatermarkGUI";

		private static VersionWatermarkDisplay _instance;

		private readonly GUIStyle _style = new GUIStyle();

		public int size = 16;

		public Color color = Color.green;

		public Vector2 margin = new Vector2(16f, 16f);

		private string _displayText;

		private string _lastResVersion;

		public static void Create()
		{
			if (WrappersManagerImpl.IsPatched(904))
			{
				WrappersManagerImpl.GetPatch(904).__Gen_Wrap_17();
			}
			else if (!(_instance != null) && GameOptions.EnableDebug)
			{
				GameObject gameObject = new GameObject("VersionWatermarkGUI");
				_instance = gameObject.AddComponent<VersionWatermarkDisplay>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(905))
			{
				WrappersManagerImpl.GetPatch(905).__Gen_Wrap_4(this);
			}
			else if (_instance != null && _instance != this)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				_instance = this;
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(906))
			{
				WrappersManagerImpl.GetPatch(906).__Gen_Wrap_4(this);
			}
			else if (_instance == this)
			{
				_instance = null;
			}
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(907))
			{
				WrappersManagerImpl.GetPatch(907).__Gen_Wrap_4(this);
				return;
			}
			_style.fontSize = size;
			_style.fontStyle = FontStyle.Bold;
			_style.normal.textColor = color;
		}

		private string GetVersionText()
		{
			if (WrappersManagerImpl.IsPatched(908))
			{
				return WrappersManagerImpl.GetPatch(908).__Gen_Wrap_8(this);
			}
			string resVersion = VersionManager.Instance.ResVersion;
			if (_displayText != null && resVersion == _lastResVersion)
			{
				return _displayText;
			}
			_lastResVersion = resVersion;
			_displayText = $"Ver: {VersionManager.AppVersion}  Res: {resVersion}";
			return _displayText;
		}

		private void OnGUI()
		{
			if (WrappersManagerImpl.IsPatched(909))
			{
				WrappersManagerImpl.GetPatch(909).__Gen_Wrap_4(this);
			}
			else if (GameOptions.EnableDebug)
			{
				string versionText = GetVersionText();
				Vector2 vector = _style.CalcSize(new GUIContent(versionText));
				float x = margin.x;
				float y = (float)Screen.height - margin.y - vector.y;
				GUI.Label(new Rect(x, y, vector.x + 8f, vector.y + 4f), versionText, _style);
			}
		}
	}
}
