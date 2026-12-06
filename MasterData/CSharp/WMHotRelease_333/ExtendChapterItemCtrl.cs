using UnityEngine;
using UnityEngine.UI;

public class ExtendChapterItemCtrl : HotBehaviour
{
	public Button Btn;

	public RawImage Tittle;

	public RawImage Logo;

	private int _chapterId;

	private CallBackInt _callBack;

	public static ExtendChapterItemCtrl GetPanel(Transform parent, int chapterId, CallBackInt callBack)
	{
		ExtendChapterItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ChapterScene/ExtendChapter" + chapterId, -1, string.Empty).GetHotComponent<ExtendChapterItemCtrl>();
		hotComponent.Init(chapterId, callBack);
		return hotComponent;
	}

	private void OnEnable()
	{
		Btn.onClick.AddListener(EnterExtend);
	}

	private void OnDisable()
	{
		Btn.onClick.RemoveAllListeners();
	}

	public void Init(int chapterId, CallBackInt callBack)
	{
		_chapterId = chapterId;
		_callBack = callBack;
		string path = ReturnTittlePath(_chapterId);
		WMClientLanguage.SetLanguageTexture(Tittle, path, (Texture tex) =>
		{
			Tittle.SetNativeSize();
		});
		if (chapterId == 6)
		{
			string dateStr = LogicCache.DicExtendChapterStoryLineConfig.get_Item(chapterId + "_" + 12).get_Item("unlock_time");
			long num = LogicUtils.DateTimeToUnixTimeStamp(dateStr);
			int num2 = (int)(num - RpcClient.inst.ServerTime);
			string text = ((num2 > 0) ? "icon-h" : "icon-p");
			WMResourcesHelper.LoadTextureToRawImage(Logo, "Textures/RhineTigerActivityScene/" + text + ".png", (Texture tex) =>
			{
				Logo.SetNativeSize();
			});
		}
	}

	private string ReturnTittlePath(int chapterId)
	{
		return chapterId switch
		{
			1 => "Textures/Chapter/ui-zy-rshy-logo.png", 
			2 => "Textures/ActivityScene/ui_tkqs_zy_logo.png", 
			6 => "Textures/RhineTigerActivityScene/ui-lyzh-sy-btz.png", 
			5 => "Textures/MainScene/ui-activity-name-26.png", 
			10 => "Textures/MainScene/ui-activity-name-31.png", 
			_ => string.Empty, 
		};
	}

	public void EnterExtend()
	{
		if (_callBack != null)
		{
			_callBack(_chapterId);
		}
		switch (_chapterId)
		{
		case 1:
			WMSceneManager.inst.Forward(Scenes.ReShaActivityScene);
			break;
		case 2:
			WMSceneManager.inst.Forward(Scenes.SkyRiderActivityScene);
			break;
		case 6:
			WMSceneManager.inst.Forward(Scenes.RhineTigerActivityScene);
			break;
		case 5:
			WMSceneManager.inst.Forward(Scenes.LastStarPeopleActivityScene);
			break;
		case 10:
			WMSceneManager.inst.Forward(Scenes.FirstStarFireActivityScene);
			break;
		case 3:
		case 4:
		case 7:
		case 8:
		case 9:
			break;
		}
	}
}
