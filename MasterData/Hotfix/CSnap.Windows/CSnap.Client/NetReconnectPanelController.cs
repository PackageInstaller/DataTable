using CSnap.UIFramework;

namespace CSnap.Client;

public class NetReconnectPanelController : APanelController
{
	private MonoNetReconnectPanelController monoData;

	protected override void OnOpen()
	{
		monoData.txtReconnect.text = LocalizationManager.Instance.GetLanguage(9117uL);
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
			monoData = GetComponent<MonoNetReconnectPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
