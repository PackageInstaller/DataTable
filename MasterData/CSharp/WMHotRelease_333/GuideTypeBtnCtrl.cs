using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuideTypeBtnCtrl : HotBehaviour
{
	public Image Icon;

	public Text TypeName;

	public GameObject FeatureGroup;

	public Toggle Toggle;

	public Transform Tangle;

	public GameObject RePoint;

	private bool _isSelect;

	private int _childCount;

	public static GuideTypeBtnCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Guide/GuideTypeBtn.prefab", -1, string.Empty).GetHotComponent<GuideTypeBtnCtrl>();
	}

	public void Init(IReadOnlyDictionary<string, string> tempDic, int childCount, ToggleGroup group)
	{
		_childCount = childCount;
		TypeName.text = tempDic.get_Item("type_name");
		TypeName.rectTransform.sizeDelta = new Vector2(TypeName.preferredWidth + 1f, 65f);
		WMResourcesHelper.LoadSpriteToImage(Icon, "GuidePanel", tempDic.get_Item("icon_name"));
		Toggle.group = group;
		Toggle.onValueChanged.AddListener(OnClickTypeBtn);
	}

	public void OnClickTypeBtn(bool isOn)
	{
		if (!isOn || !_isSelect)
		{
			if (isOn)
			{
				Tangle.eulerAngles = new Vector3(0f, 0f, 0f);
				_isSelect = true;
				SetTrueSize();
			}
			else
			{
				Tangle.eulerAngles = new Vector3(0f, 0f, 90f);
				_isSelect = false;
				SetTrueSize();
			}
			FeatureGroup.GetComponent<CanvasGroup>().alpha = (isOn ? 1 : 0);
			FeatureGroup.transform.localScale = ((!isOn) ? Vector3.zero : Vector3.one);
		}
	}

	public void SetTrueSize()
	{
		if (_isSelect)
		{
			float num = (float)FeatureGroup.GetComponent<VerticalLayoutGroup>().padding.top + (float)(_childCount - 1) * FeatureGroup.GetComponent<VerticalLayoutGroup>().spacing + 76f * (float)_childCount;
			GetComponent<RectTransform>().sizeDelta = new Vector2(384f, 120f + num);
		}
		else
		{
			GetComponent<RectTransform>().sizeDelta = new Vector2(384f, 120f);
		}
	}

	public GameObject ShowRedPoint()
	{
		RedPoint.ShowNew(RePoint.transform);
		RePoint.SetActive(value: true);
		return RePoint;
	}
}
