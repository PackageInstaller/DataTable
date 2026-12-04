using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class PropertyDebugPanel : APanelController
{
	private MonoPropertyDebugPanel monoData;

	protected override void OnOpen()
	{
		base.OnOpen();
		monoData.btnOpenDebugPanel.onClick.AddListener(OnOpenDebugPanelClick);
		monoData.btnCloseDebugPanel.onClick.AddListener(OnCloseDebugPanelClick);
		monoData.btnAddProperty.onClick.AddListener(OnAddPropertyClick);
		monoData.btnRemoveProperty.onClick.AddListener(OnRemovePropertyClick);
	}

	protected override void OnClose()
	{
		base.OnClose();
		monoData.btnOpenDebugPanel.onClick.RemoveListener(OnOpenDebugPanelClick);
		monoData.btnCloseDebugPanel.onClick.RemoveListener(OnCloseDebugPanelClick);
		monoData.btnAddProperty.onClick.RemoveListener(OnAddPropertyClick);
		monoData.btnRemoveProperty.onClick.RemoveListener(OnRemovePropertyClick);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnOpenDebugPanelClick()
	{
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DebugUIPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("DebugUIPanelController");
		}
	}

	private void OnCloseDebugPanelClick()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DebugUIPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("DebugUIPanelController");
		}
	}

	private void OnAddPropertyClick()
	{
		PropertyGmInfo.PropertyList.Add(int.Parse(monoData.inputPropertyId.text));
	}

	private void OnRemovePropertyClick()
	{
		PropertyGmInfo.PropertyList.Remove(int.Parse(monoData.inputPropertyId.text));
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPropertyDebugPanel>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
