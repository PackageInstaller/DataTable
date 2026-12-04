using CSnap.UIFramework;

namespace CSnap.Client;

public class WholeMaskPanelController : APanelController
{
	private MonoWholeMaskPanelController monoData;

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

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoWholeMaskPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
