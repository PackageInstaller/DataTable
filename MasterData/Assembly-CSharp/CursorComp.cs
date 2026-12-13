using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;

public class CursorComp : MonoBehaviour
{
	public Texture2D mCursor;

	public Vector2 mHotspot = new Vector2(0.1f, 0.1f);

	private void Start()
	{
		Singleton<EventManager>.Instance._0024QNb<bool>(EventID.SDK_WEBVIEW, OpenWebview);
	}

	private void OpenWebview(bool _1)
	{
		if (!_1)
		{
			Cursor.SetCursor(mCursor, mHotspot, CursorMode.Auto);
			Cursor.visible = true;
		}
	}
}
