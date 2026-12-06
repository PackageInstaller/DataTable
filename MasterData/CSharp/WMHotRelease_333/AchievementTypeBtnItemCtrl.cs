using UnityEngine;
using UnityEngine.UI;

public class AchievementTypeBtnItemCtrl : HotBehaviour
{
	public GameObject SelectUI;

	public Text SelectItemName;

	public Toggle ToggleItem;

	public Image TypeImage;

	public Transform RedParent;

	public Image Slider;

	public Text SliderText;

	private int _type;

	private bool _onShowSelectUI;

	private Color _hideColor;

	private Color _selectColor;

	private Color _hideText;

	private string _name;

	private CallBackInt _onSelectCallBack;

	public static AchievementTypeBtnItemCtrl GetItem(Transform parent, string path)
	{
		return LogicUtils.AddGameObjectChild(parent, path, -1, string.Empty).GetHotComponent<AchievementTypeBtnItemCtrl>();
	}

	public void Init(int type, string name, ToggleGroup group, CallBackInt onSelectCallBack)
	{
		_type = type;
		_onSelectCallBack = onSelectCallBack;
		_name = name;
		SelectItemName.text = "<color=#7B7A76>" + _name + "</color>";
		_onShowSelectUI = false;
		ToggleItem.onValueChanged.AddListener(ToggleChange);
		ToggleItem.group = group;
		WMResourcesHelper.LoadSpriteToImage(TypeImage, "Achievement", "cj-tb" + _type);
		TypeImage.SetNativeSize();
		TypeImage.gameObject.SetActive(value: false);
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
		ColorUtility.TryParseHtmlString("#7b7a76", out _hideColor);
		ColorUtility.TryParseHtmlString("#d46d2c", out _selectColor);
		ColorUtility.TryParseHtmlString("#cccccc", out _hideText);
		Slider.color = _hideColor;
	}

	public void RefreshProgress(float progress)
	{
		Slider.fillAmount = progress;
		SliderText.text = Mathf.Round(progress * 100f) + "%";
	}

	public void ChangeLight(bool isNew)
	{
		RedParent.gameObject.SetActive(isNew);
	}

	public void ToggleChange(bool isChange)
	{
		if (!_onShowSelectUI && isChange)
		{
			ShowSelectUI();
			if (_onSelectCallBack != null)
			{
				_onSelectCallBack(_type);
			}
		}
		else if (_onShowSelectUI && !isChange)
		{
			ShowDeselectUI();
		}
	}

	public void ShowSelectUI()
	{
		_onShowSelectUI = true;
		SelectItemName.text = "<color=#d46d2c>" + _name + "</color>";
		Slider.color = _selectColor;
		SliderText.color = Color.white;
		TypeImage.gameObject.SetActive(value: true);
		SelectUI.SetActive(value: true);
	}

	public void ShowDeselectUI()
	{
		_onShowSelectUI = false;
		SelectItemName.text = "<color=#7b7a76>" + _name + "</color>";
		Slider.color = _hideColor;
		SliderText.color = _hideText;
		TypeImage.gameObject.SetActive(value: false);
		SelectUI.SetActive(value: false);
	}
}
