using Framework.Helper;
using Framework.Resource;
using GameLogic.UI;
using Naninovel;
using UnityEngine;

public class cuComicPage : Command
{
	public StringParameter pageName;

	private static ComicPage _cp;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		ClearCurrentPage();
		if (MonoSingleton<NaniCameraMgr>.Valid())
		{
			Transform transform = MonoSingleton<NaniCameraMgr>.Get().transform;
			if (transform.parent != null && transform.parent.parent != null && transform.parent.parent.parent != null)
			{
				string path = ComicManager.PATH_COMIC_PAGE_RESOURCE + pageName;
				GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
				if (gameObject != null)
				{
					GameObject gameObject2 = Object.Instantiate(gameObject, transform.parent.parent.parent);
					if (gameObject2 != null)
					{
						_cp = gameObject2.GetComponent<ComicPage>();
						Canvas component = gameObject2.GetComponent<Canvas>();
						component.renderMode = RenderMode.ScreenSpaceCamera;
						component.worldCamera = MonoSingleton<NaniCamera>.Get().transform.GetComponentInChildren<Camera>();
						component.overrideSorting = true;
						Misc.SetLayer(gameObject2, 6);
					}
				}
			}
		}
		if (_cp == null)
		{
			Debug.LogError("open comic page fail: " + pageName);
			return UniTask.CompletedTask;
		}
		return UniTask.WaitUntil(waitOver);
	}

	private bool waitOver()
	{
		if (_cp == null)
		{
			return true;
		}
		if (_cp.IsViewOver)
		{
			ClearCurrentPage();
			return true;
		}
		return false;
	}

	public static void ClearCurrentPage()
	{
		if (_cp != null)
		{
			_cp.ReleaseAllModelImage();
			_cp.transform.SetParent(null);
			Object.Destroy(_cp.gameObject);
			_cp = null;
		}
	}
}
