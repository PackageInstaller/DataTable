using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BuildMenuCtrl : HotBehaviour
{
	public RectTransform Group;

	public RectTransform Headquarters;

	public RectTransform Logistics;

	public RectTransform Engineerino;

	public Toggle HeadquartersToggle;

	public Toggle LogisticsToggle;

	public Toggle EngineerinoToggle;

	private CallBackInt _callback;

	public void Show(CallBackInt callback)
	{
		_callback = callback;
		HeadquartersToggle.onValueChanged.AddListener(ToggleHead);
		LogisticsToggle.onValueChanged.AddListener(ToggleLogis);
		EngineerinoToggle.onValueChanged.AddListener(ToggleEng);
	}

	public void ToggleHead(bool isChange)
	{
		if (isChange)
		{
			Headquarters.DOSizeDelta(new Vector2(436f, 220f), 0.1f);
			Group.DOSizeDelta(new Vector2(436f, 480f), 0.1f);
		}
		else
		{
			Headquarters.DOSizeDelta(new Vector2(436f, 100f), 0.1f);
			Group.DOSizeDelta(new Vector2(436f, 360f), 0.1f);
		}
	}

	public void ToggleLogis(bool isChange)
	{
		if (isChange)
		{
			Logistics.DOSizeDelta(new Vector2(436f, 220f), 0.2f);
			Group.DOSizeDelta(new Vector2(436f, 480f), 0.1f);
		}
		else
		{
			Logistics.DOSizeDelta(new Vector2(436f, 100f), 0.2f);
			Group.DOSizeDelta(new Vector2(436f, 360f), 0.1f);
		}
	}

	public void ToggleEng(bool isChange)
	{
		if (isChange)
		{
			Engineerino.DOSizeDelta(new Vector2(436f, 330f), 0.2f);
			Group.DOSizeDelta(new Vector2(436f, 580f), 0.1f);
		}
		else
		{
			Engineerino.DOSizeDelta(new Vector2(436f, 100f), 0.2f);
			Group.DOSizeDelta(new Vector2(436f, 360f), 0.1f);
		}
	}

	public void HideAll()
	{
		Headquarters.DOSizeDelta(new Vector2(436f, 100f), 0f);
		Logistics.DOSizeDelta(new Vector2(436f, 100f), 0f);
		Engineerino.DOSizeDelta(new Vector2(436f, 100f), 0f);
	}

	public void OnClickControl()
	{
		BuildNewInfoPanelCtrl.Show(1, _callback);
	}

	public void OnClickMining()
	{
		BuildNewInfoPanelCtrl.Show(2, _callback);
	}

	public void OnClickPower()
	{
		BuildNewInfoPanelCtrl.Show(3, _callback);
	}

	public void OnClickDormitory()
	{
		BuildNewInfoPanelCtrl.Show(4, _callback);
	}
}
