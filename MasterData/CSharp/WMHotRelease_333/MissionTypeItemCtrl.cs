using UnityEngine;
using UnityEngine.UI;

public class MissionTypeItemCtrl : HotBehaviour
{
	public GameObject ShowObj;

	public GameObject HideObj;

	public Image SelectLogo;

	public Image UnSelectLogo;

	public Text SelectText;

	public Text UnSelectText;

	public GameObject TypeRedPoint;

	private bool _isSelect;

	private CallBackVoid _callback;

	public static MissionTypeItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Mission/MissionTypeItem.prefab", -1, string.Empty).GetHotComponent<MissionTypeItemCtrl>();
	}

	public void Init(string ImgName, string TypeName, CallBackVoid Callback)
	{
		_callback = Callback;
		SelectText.text = TypeName;
		UnSelectText.text = TypeName;
		WMResourcesHelper.LoadSpriteToImage(SelectLogo, "MissionSceneV2", "grey_" + ImgName);
		WMResourcesHelper.LoadSpriteToImage(UnSelectLogo, "MissionSceneV2", "light_" + ImgName);
		SelectLogo.gameObject.SetActive(value: true);
		UnSelectLogo.gameObject.SetActive(value: true);
		Hide();
		GetComponent<Toggle>().onValueChanged.AddListener(OnClick);
		RedPoint.Show(TypeRedPoint.transform);
		TypeRedPoint.SetActive(value: false);
	}

	private void Show()
	{
		ShowObj.SetActive(value: true);
		HideObj.SetActive(value: false);
	}

	private void Hide()
	{
		ShowObj.SetActive(value: false);
		HideObj.SetActive(value: true);
	}

	private void OnClick(bool ison)
	{
		if (_isSelect == ison)
		{
			return;
		}
		_isSelect = ison;
		if (ison)
		{
			Show();
			if (_callback != null)
			{
				_callback();
			}
		}
		else
		{
			Hide();
		}
	}

	public void ShowRedPoint(bool isShow)
	{
		TypeRedPoint.SetActive(isShow);
	}
}
