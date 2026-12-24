namespace RemoteFileExplorer
{
	public class FileExplorerWindow : MonoBehaviour
	{
		public ConnectWindowOrientation orientation;

		private bool showWindow;

		private string cacheKey = "FileExplorerClient_Host";

		private Vector2 designResolution = new Vector2(1334f, 750f);

		private Vector2 designLandscapeSize = new Vector2(480f, 240f);

		private Vector2 designPortraitSize = new Vector2(540f, 300f);

		private int fontSize = 24;

		private string hostText;

		private IPAddress address;

		private void Start()
		{
			OpenConnectWindow();
		}

		public void OpenConnectWindow()
		{
			showWindow = true;
		}

		private void OnGUI()
		{
			if (showWindow)
			{
				bool flag = orientation == ConnectWindowOrientation.Portrait;
				if (orientation == ConnectWindowOrientation.UseProjectSettings)
				{
					flag = Screen.orientation == ScreenOrientation.Portrait || Screen.orientation == ScreenOrientation.Portrait;
				}
				fontSize = (flag ? 30 : 24);
				Vector2 vector = (flag ? designPortraitSize : designLandscapeSize);
				float num = Mathf.Min((float)Screen.width / (flag ? designResolution.y : designResolution.x), (float)Screen.height / (flag ? designResolution.x : designResolution.y));
				vector *= num;
				fontSize = (int)((float)fontSize * num);
				Rect screenRect = new Rect((float)(Screen.width / 2) - vector.x / 2f, (float)(Screen.height / 2) - vector.y / 2f, vector.x, vector.y);
				GUILayout.Window(0, screenRect, DoMyWindow, "");
			}
		}

		private void DoMyWindow(int windowID)
		{
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = fontSize
			};
			gUIStyle.normal.textColor = Color.white;
			GUIStyle style = new GUIStyle(GUI.skin.textField)
			{
				fontSize = fontSize
			};
			GUIStyle style2 = new GUIStyle(GUI.skin.button)
			{
				fontSize = fontSize
			};
			GUILayout.Label("Enter Host to Connect: ", gUIStyle);
			if (hostText == null && PlayerPrefs.HasKey(cacheKey))
			{
				hostText = PlayerPrefs.GetString(cacheKey);
			}
			hostText = GUILayout.TextField(hostText, style);
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal();
			if (GUILayout.Button("Cancel", style2))
			{
				showWindow = false;
			}
			if (GUILayout.Button("Connect", style2))
			{
				if (IPAddress.TryParse(hostText, out address))
				{
					showWindow = false;
					PlayerPrefs.SetString(cacheKey, hostText);
					PlayerPrefs.Save();
					FileExplorerClient.Instance.host = hostText;
					FileExplorerClient.Instance.StartConnect();
				}
				else
				{
					hostText = "";
				}
			}
			GUILayout.EndHorizontal();
		}
	}
}
