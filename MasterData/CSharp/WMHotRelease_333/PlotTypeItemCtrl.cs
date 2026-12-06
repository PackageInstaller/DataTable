using UnityEngine;
using UnityEngine.UI;

public class PlotTypeItemCtrl : HotBehaviour
{
	public RawImage BG;

	public RawImage Logo;

	public Image NameBG;

	public Image Line;

	public Text Name;

	public Text EnglishName;

	public Text Count;

	public GameObject Lock;

	private CallBackInt _onSelectCallBack;

	private int _typeId;

	private string _name;

	private string _englishName;

	private bool _isLock;

	public static PlotTypeItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/FileScene/PlotTypeItem.prefab", -1, string.Empty).GetHotComponent<PlotTypeItemCtrl>();
	}

	public void Init(int typeId, string name, string englishName, int count, int maxCount, bool isLock, CallBackInt callBack)
	{
		_typeId = typeId;
		_name = name;
		_englishName = englishName;
		_onSelectCallBack = callBack;
		WMResourcesHelper.LoadTextureToRawImage(Logo, "Textures/FileScene/ui-jqhg-logo-" + _typeId + ".png", (Texture tex) =>
		{
			Logo.SetNativeSize();
		});
		Name.text = _name;
		EnglishName.text = _englishName;
		Count.text = count + "<color=#000000>/" + maxCount + "</color>";
		_isLock = isLock;
		if (isLock)
		{
			LockItem();
			return;
		}
		WMResourcesHelper.LoadTextureToRawImage(BG, "Textures/FileScene/ui-jqhg-light" + _typeId + ".png", (Texture tex) =>
		{
			BG.SetNativeSize();
		});
	}

	public void LockItem()
	{
		WMResourcesHelper.LoadTextureToRawImage(BG, "Textures/FileScene/ui-jqhg-hide" + _typeId + ".png", (Texture tex) =>
		{
			BG.SetNativeSize();
		});
		Name.text = "<color=#918e85>" + _name + "</color>";
		EnglishName.text = "<color=#918e85>" + _englishName + "</color>";
		Logo.color = new Color(Logo.color.r, Logo.color.g, Logo.color.b, 0.25f);
		NameBG.color = new Color(NameBG.color.r, NameBG.color.g, NameBG.color.b, 0.54f);
		Count.color = new Color(Count.color.r, Count.color.g, Count.color.b, 0.62f);
		Line.color = new Color(Line.color.r, Line.color.g, Line.color.b, 0.58f);
		Lock.SetActive(value: true);
	}

	public void OnClickItem()
	{
		if (_isLock)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1566"));
		}
		else if (_onSelectCallBack != null)
		{
			_onSelectCallBack(_typeId);
		}
	}
}
