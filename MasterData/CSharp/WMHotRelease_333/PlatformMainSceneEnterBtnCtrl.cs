using UnityEngine;
using UnityEngine.UI;

public class PlatformMainSceneEnterBtnCtrl : HotBehaviour
{
	public Toggle Toggle;

	public GameObject SelectObj;

	public GameObject UnSelectObj;

	public Image SelectBgImg;

	public Image UnSelectBgImg;

	public Image SelectIconImg;

	public Image UnSelectIconImg;

	public Text SelectText;

	public Text UnSelectText;

	private CallBackInt _clickCallBack;

	private bool _isOn;

	private PlatformType _platformType;

	public static PlatformMainSceneEnterBtnCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/PlatformMainSceneEnterBtn", -1, string.Empty).GetHotComponent<PlatformMainSceneEnterBtnCtrl>();
	}

	public void Init(PlatformType platformType, CallBackInt clickCallBack)
	{
		_platformType = platformType;
		_clickCallBack = clickCallBack;
		Toggle.isOn = false;
		WMResourcesHelper.LoadSpriteToImage(SelectBgImg, "InfrastructureMainScene", "ui_se_btn_" + (int)platformType);
		SelectBgImg.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(UnSelectBgImg, "InfrastructureMainScene", "ui_unse_btn_" + (int)platformType);
		UnSelectBgImg.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(SelectIconImg, "InfrastructureMainScene", "ui_se_icon_" + (int)platformType);
		SelectIconImg.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(UnSelectIconImg, "InfrastructureMainScene", "ui_unse_icon_" + (int)platformType);
		UnSelectIconImg.SetNativeSize();
		string text = InfrastructController.Inst.GetPlatformData(platformType).PlatformConfig.get_Item("name");
		SelectText.text = text;
		UnSelectText.text = text;
		SelectObj.SetActive(value: false);
		UnSelectObj.SetActive(value: true);
		Toggle.onValueChanged.RemoveAllListeners();
		Toggle.onValueChanged.AddListener(OnToggleClick);
	}

	public void OnToggleClick(bool isOn)
	{
		if (_isOn != isOn)
		{
			_isOn = isOn;
			if (isOn)
			{
				SelectShow();
			}
			else
			{
				UnSelectShow();
			}
		}
	}

	private void SelectShow()
	{
		SelectObj.SetActive(value: true);
		UnSelectObj.SetActive(value: false);
		if (_clickCallBack != null)
		{
			_clickCallBack((int)_platformType);
		}
	}

	private void UnSelectShow()
	{
		SelectObj.SetActive(value: false);
		UnSelectObj.SetActive(value: true);
	}
}
