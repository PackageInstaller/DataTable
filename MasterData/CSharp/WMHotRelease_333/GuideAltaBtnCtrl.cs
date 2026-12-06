using UnityEngine;
using UnityEngine.UI;

public class GuideAltaBtnCtrl : HotBehaviour
{
	public Text FeatureName;

	public Toggle Toggle;

	public GameObject RePoint;

	private GuideDictionaryType _guideType;

	private CallBackVoid _callBack;

	private bool _isSelect;

	public static GuideAltaBtnCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Guide/GuideAltaBtn.prefab", -1, string.Empty).GetHotComponent<GuideAltaBtnCtrl>();
	}

	public void Init(GuideDictionaryType guideType, CallBackVoid callBack)
	{
		_callBack = callBack;
		_guideType = guideType;
		FeatureName.text = "·" + LogicCache.DicGuideDictionaryConfig.get_Item((int)_guideType).get_Item("atlas_name");
		FeatureName.rectTransform.sizeDelta = new Vector2(FeatureName.preferredWidth + 1f, FeatureName.preferredHeight + 1f);
		Toggle.onValueChanged.AddListener(OnClick);
	}

	public void OnClick(bool isOn)
	{
		if (isOn == _isSelect)
		{
			return;
		}
		Color color = default;
		if (isOn)
		{
			ColorUtility.TryParseHtmlString("#2c2b29", out color);
			FeatureName.color = color;
			if (_callBack != null)
			{
				_callBack();
			}
		}
		else
		{
			ColorUtility.TryParseHtmlString("#8b8a85", out color);
			FeatureName.color = color;
		}
		_isSelect = isOn;
		FeatureName.rectTransform.sizeDelta = new Vector2(FeatureName.preferredWidth + 1f, FeatureName.preferredHeight + 1f);
	}

	public GameObject ShowRedPoint()
	{
		RedPoint.ShowNew(RePoint.transform);
		RePoint.SetActive(value: true);
		return RePoint;
	}
}
