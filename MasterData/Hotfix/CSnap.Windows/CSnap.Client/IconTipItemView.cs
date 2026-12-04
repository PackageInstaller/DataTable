using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class IconTipItemView : AUIItemView
{
	[SerializeField]
	private MonoIconTipItem monoData;

	[SerializeField]
	public MonoUserBuffDescItem monoUserBuffDescItem;

	[SerializeField]
	public UIPopMaskBlocker uiPopMaskBlocker;

	protected override void OnOpen()
	{
		monoData.btnShow.onClick.AddListener(OnButtonShowClick);
		uiPopMaskBlocker.SetOnClickFunc(OnButtonShowClick);
		UIUtils.SetImageAsync(2519, monoData.imgIcon);
		ShowDesc(bValue: false);
		MonoUserBuffDescItem component = monoData.goUserBuffDescItem.GetComponent<MonoUserBuffDescItem>();
		if (component != null)
		{
			UIUtils.SetImageAsync(2519, component.imgIcon);
		}
	}

	protected override void OnClose()
	{
		monoData.btnShow.onClick.RemoveListener(OnButtonShowClick);
	}

	private void OnButtonShowClick()
	{
		bool bValue = !monoData.goUserBuffDescItem.activeSelf;
		ShowDesc(bValue);
	}

	private void ShowDesc(bool bValue)
	{
		if (bValue)
		{
			monoData.goUserBuffDescItem.SetActive(value: true);
			uiPopMaskBlocker.CreateMaskBlocker();
		}
		else
		{
			monoData.goUserBuffDescItem.SetActive(value: false);
			uiPopMaskBlocker.ClearMaskBlocker();
		}
	}
}
