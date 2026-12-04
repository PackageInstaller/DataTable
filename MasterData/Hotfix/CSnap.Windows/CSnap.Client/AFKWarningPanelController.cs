using CSnap.UIFramework;

namespace CSnap.Client;

public class AFKWarningPanelController : APanelController
{
	private MonoAFKWarningPanelController monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnButtonTapClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoAFKWarningPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnTap.onClick.AddListener(OnButtonTapClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnTap.onClick.RemoveListener(OnButtonTapClick);
	}
}
