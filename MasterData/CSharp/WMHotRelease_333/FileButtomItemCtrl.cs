using UnityEngine;
using UnityEngine.UI;

public class FileButtomItemCtrl : HotBehaviour
{
	public Toggle ToggleItem;

	public GameObject SelectUI;

	public GameObject Line;

	public Text Name;

	public Text EnglishName;

	public TextSizeScaler TextSize;

	public CanvasGroup Canvas;

	public Button Lock;

	private CallBackInt _onSelectCallBack;

	private int _typeId;

	private string _name;

	private string _englishName;

	public static FileButtomItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/FileScene/FileTypeItem.prefab", -1, string.Empty).GetHotComponent<FileButtomItemCtrl>();
	}

	private void Awake()
	{
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			GetComponent<TextSizeScaler>().Distance = 120f;
		}
	}

	private void OnDisable()
	{
		Lock.onClick.RemoveAllListeners();
	}

	public void Init(int typeId, string name, string englishName, ToggleGroup group, CallBackInt onSelectCallBack)
	{
		_typeId = typeId;
		_onSelectCallBack = onSelectCallBack;
		_name = name;
		_englishName = englishName;
		ToggleItem.onValueChanged.AddListener(OnSelect);
		ToggleItem.group = group;
		OnSelect(isChange: false);
	}

	public void OnSelect(bool isChange)
	{
		SelectUI.gameObject.SetActive(isChange);
		if (isChange)
		{
			if (_onSelectCallBack != null)
			{
				_onSelectCallBack(_typeId);
			}
			Name.text = "<color=#ffffff>" + _name + "</color>";
			EnglishName.text = "<color=#e2dcc6>" + _englishName + "</color>";
		}
		else
		{
			Name.text = "<color=#9b9892>" + _name + "</color>";
			EnglishName.text = "<color=#9b9892>" + _englishName + "</color>";
		}
		TextSize.FontAreaChangesWidth();
	}

	public void LockItem()
	{
		Lock.gameObject.SetActive(value: true);
		Lock.onClick.AddListener(OnClickLock);
		Canvas.alpha = 0.5f;
	}

	public void OnClickLock()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("104"));
	}

	public void HideLine()
	{
		Line.SetActive(value: false);
	}
}
