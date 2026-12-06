using UnityEngine;
using UnityEngine.UI;

public class PlatformEnterBtnCtrl : HotBehaviour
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

	public Text LevelNumText;

	public Text LevelTitleText;

	public GameObject RedPointObj;

	private CallBackInt _clickCallBack;

	private bool _isOn;

	private PlatformType _platformType;

	private void OnEnable()
	{
		ClientCache.GetInfrasContainer().OnPlatfromUpgraded += RefreshLvInfo;
		ClientCache.GetResourceContainer().OnChanged += RefreshRedPointInfo;
	}

	private void OnDisable()
	{
		ClientCache.GetInfrasContainer().OnPlatfromUpgraded -= RefreshLvInfo;
		ClientCache.GetResourceContainer().OnChanged -= RefreshRedPointInfo;
	}

	public static PlatformEnterBtnCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/PlatformEnterBtn", -1, string.Empty).GetHotComponent<PlatformEnterBtnCtrl>();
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
		LevelTitleText.text = HotBehaviour.LANG("20") + "/";
		LevelNumText.text = InfrastructController.Inst.GetPlatformData(platformType).Lv.ToString("00");
		LevelTitleText.gameObject.SetActive(value: true);
		LevelNumText.gameObject.SetActive(value: true);
		RedPointObj.SetActive(value: true);
		RefreshLvInfo();
		RefreshRedPointInfo(null);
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

	private void RefreshLvInfo()
	{
		LevelTitleText.text = HotBehaviour.LANG("20") + "/";
		LevelNumText.text = InfrastructController.Inst.GetPlatformData(_platformType).Lv.ToString("00");
		RefreshRedPointInfo(null);
	}

	private void RefreshRedPointInfo(ResourceModel resModel)
	{
		PlatformBaseData platformData = InfrastructController.Inst.GetPlatformData(_platformType);
		if (platformData.Lv >= platformData.MaxLv)
		{
			RedPointObj.SetActive(value: false);
			return;
		}
		if (_platformType != PlatformType.Control)
		{
			int num = platformData.Lv + 1;
			int lv = InfrastructController.Inst.GetPlatformData(PlatformType.Control).Lv;
			int num2 = int.Parse(LogicCache.DicPlatformUnlockConfig.get_Item(lv).get_Item(InfrastructController._unlockIndexDic.get_Item(_platformType)));
			if (num > num2)
			{
				RedPointObj.SetActive(value: false);
				return;
			}
		}
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		string[] array = platformData.PlatformConfig.get_Item("sub_res").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('-');
			int id = int.Parse(array2[1]);
			int num3 = int.Parse(array2[2]);
			long r_num = resourceContainer.GetResById(id).r_num;
			if (r_num < num3)
			{
				RedPointObj.SetActive(value: false);
				return;
			}
		}
		RedPointObj.SetActive(value: true);
	}
}
