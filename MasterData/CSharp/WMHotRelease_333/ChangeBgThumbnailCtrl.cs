using UnityEngine;
using UnityEngine.UI;

public class ChangeBgThumbnailCtrl : HotBehaviour
{
	public RawImage Bg;

	public Text BgName;

	public Transform Choose;

	public GameObject Lock;

	public Text UnlockCondition;

	public CallBackInt _changeBg;

	public RectTransform NameBg;

	public GameObject ChangeSkinPoint;

	private string _bgDescription;

	private int _bgId;

	public static ChangeBgThumbnailCtrl GetDialog(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardMainScene/ChangeBgThumbnail", -1, string.Empty).GetHotComponent<ChangeBgThumbnailCtrl>();
	}

	public void Init(int bgId, string previewPictureName, string name, bool isLock, string unlockCondition, CallBackInt ChangeBg, bool isNew, string bgDescription)
	{
		_bgId = bgId;
		_changeBg = ChangeBg;
		_bgDescription = bgDescription;
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/CardBoardScene/PanelThumbnailBg/" + previewPictureName + ".png");
		RedPoint.Show(ChangeSkinPoint.transform);
		if (isNew)
		{
			ChangeSkinPoint.SetActive(value: true);
		}
		else
		{
			ChangeSkinPoint.SetActive(value: false);
		}
		BgName.text = name;
		if (BgName.preferredWidth > NameBg.sizeDelta.x)
		{
			NameBg.sizeDelta = new Vector2(BgName.preferredWidth + 20f, NameBg.sizeDelta.y);
		}
		if (isLock)
		{
			Lock.SetActive(isLock);
			UnlockCondition.text = unlockCondition;
		}
		else
		{
			Lock.SetActive(isLock);
		}
		gameObject.GetComponent<Button>().onClick.AddListener(OnClick);
	}

	public void OnClick()
	{
		if (_changeBg != null)
		{
			_changeBg(_bgId);
		}
	}

	public string GetBgDescription()
	{
		return _bgDescription;
	}
}
