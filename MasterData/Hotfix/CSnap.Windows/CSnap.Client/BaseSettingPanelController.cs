using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BaseSettingPanelController : AUIItemView
{
	private float curAlpha;

	private float curPosX;

	private float curPosY;

	private float curScale;

	private bool isFirstOpen = true;

	[HideInInspector]
	public RectTransform rectTransform;

	public Image showImage;

	private CanvasGroup canvasGroup;

	public string ScreenId { get; private set; }

	public void SetData(string screenId, string imageName, bool canSelect)
	{
		rectTransform = GetComponent<RectTransform>();
		canvasGroup = GetComponent<CanvasGroup>();
		string text = (ScreenId = screenId);
		name = text;
		AddListeners();
		SetupImage(imageName, canSelect);
		SetupDraggable();
	}

	public void InitOperationSetting(string screenIds, OperationData data)
	{
		if (!(screenIds != ScreenId) && !(gameObject == null))
		{
			rectTransform = GetComponent<RectTransform>();
			gameObject.SetActive(!data.Hide);
			ApplySettingsToPanel(data);
			OnSettingChange();
		}
	}

	public void ResetSetting(int currentChoosePlan)
	{
		SettingLayoutConfig settingLayoutConfig = PbConfigManager.GetTables().TbSettingLayoutConfig.Get(ScreenId, currentChoosePlan);
		SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(settingLayoutConfig.UIControlType);
		InitOperationSetting(ScreenId, new OperationData
		{
			Hide = (settingLayoutConfig.IsInvisible || settingCustomizeConfig.CanInvisible),
			PosX = settingLayoutConfig.PosX,
			PosY = settingLayoutConfig.PosY,
			Scale = settingLayoutConfig.Scale,
			Alpha = settingLayoutConfig.Alpha,
			Layer = settingCustomizeConfig.Layer,
			AnchorTypeEnum = settingLayoutConfig.AnchorType,
			Pivot = new Vector2(settingLayoutConfig.RealPivot.get_Item(0), settingLayoutConfig.RealPivot.get_Item(1))
		});
	}

	public void BeClose()
	{
		RemoveListeners();
		isFirstOpen = true;
	}

	public void SetSelectComponent(Transform go)
	{
		go.SetParent(transform);
		go.GetComponent<SettingOperationSelectController>().SetImage(ScreenId);
		SetupTransform(go);
	}

	private void OnCheckSettingChange()
	{
		bool arg = !Mathf.Approximately(canvasGroup.alpha, curAlpha) || !Mathf.Approximately(curPosX, rectTransform.localPosition.x) || !Mathf.Approximately(curPosY, rectTransform.localPosition.y) || !Mathf.Approximately(curScale, rectTransform.localScale.x);
		Signals.Get<OperationSettingBroadcastChange>().Dispatch(arg);
	}

	protected void OnSettingChange()
	{
		if (isFirstOpen)
		{
			SignCurData();
			isFirstOpen = false;
		}
	}

	private void SignCurData()
	{
		curAlpha = ((canvasGroup != null) ? canvasGroup.alpha : 1f);
		curPosX = rectTransform.localPosition.x;
		curPosY = rectTransform.localPosition.y;
		curScale = rectTransform.localScale.x;
	}

	private void AddListeners()
	{
		Signals.Get<OperationSettingChangeBackSignal>().AddListener(InitOperationSetting);
		Signals.Get<OperationSettingIsChangeSignal>().AddListener(OnCheckSettingChange);
	}

	private void RemoveListeners()
	{
		Signals.Get<OperationSettingChangeBackSignal>().RemoveListener(InitOperationSetting);
		Signals.Get<OperationSettingIsChangeSignal>().RemoveListener(OnCheckSettingChange);
	}

	private void SetupImage(string imageName, bool canSelect)
	{
		showImage.raycastTarget = canSelect;
		UIUtils.SetImageAsync(imageName, showImage, setNativeSize: true);
	}

	private void SetupDraggable()
	{
		GetComponent<UISettingDragable>()?.SetBaseData(ScreenId);
	}

	private void ApplySettingsToPanel(OperationData data)
	{
		BaseSettingPanelUtil.SetPivot(data.Pivot, rectTransform);
		BaseSettingPanelUtil.UpdateAnchor(data.AnchorTypeEnum, rectTransform);
		BaseSettingPanelUtil.SetPosition(data.PosX, data.PosY, ScreenId, rectTransform);
		BaseSettingPanelUtil.SetFade(data.Alpha, ScreenId, gameObject);
		BaseSettingPanelUtil.SetScale(data.Scale, ScreenId, gameObject);
	}

	private void SetupTransform(Transform transform)
	{
		transform.localPosition = Vector3.zero;
		RectTransform component = transform.GetComponent<RectTransform>();
		component.anchoredPosition = Vector2.zero;
		component.sizeDelta = Vector2.zero;
		component.localScale = Vector3.one;
	}
}
