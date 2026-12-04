using System;
using CSnap.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIListTeammateVolumeTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	private Slider slider;

	[SerializeField]
	private UITextMeshPro indexContent;

	[SerializeField]
	private UITextMeshPro percentContent;

	[SerializeField]
	private Image handlerImg;

	[SerializeField]
	private CanvasGroup muteImg;

	public Action<float, int> callback;

	private int _listIndex;

	protected override void OnOpen()
	{
		base.OnOpen();
		slider.minValue = 1f;
		slider.maxValue = 200f;
		slider.onValueChanged.AddListener(OnValueChanged);
		RefreshView(slider.value);
	}

	protected override void OnClose()
	{
		base.OnClose();
		slider.onValueChanged.RemoveAllListeners();
	}

	public void BindOnValueChangedEvent(Action<float, int> onValueChanged)
	{
		callback = onValueChanged;
	}

	private void OnValueChanged(float arg0)
	{
		RefreshView(arg0);
		callback?.Invoke(arg0, _listIndex);
	}

	private void RefreshView(float arg0)
	{
		int num = (int)arg0;
		percentContent.SetText(IntToStringCache.ToStringCached((num > 1) ? num : 0) + "%");
		muteImg.alpha = ((num <= 1) ? 1 : 0);
		handlerImg.color = ((num <= 1) ? new Color(0.5f, 0.5f, 0.5f) : Color.white);
	}

	public void RefreshValue(float value)
	{
		RefreshView(value);
		slider.SetValueWithoutNotify(value);
	}

	public void SetData(int listIndex, uint playerIndex)
	{
		_listIndex = listIndex;
		indexContent.text = IntToStringCache.ToStringCached((int)(playerIndex + 1));
	}
}
