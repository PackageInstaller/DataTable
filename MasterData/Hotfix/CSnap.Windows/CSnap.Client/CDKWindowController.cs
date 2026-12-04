using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class CDKWindowController : AWindowController
{
	private MonoCDKWindowController monoData;

	protected override void OnOpen()
	{
		Signals.Get<OnCDKRecieved>().AddListener(OnCDKRecieved);
		Refresh();
	}

	protected override void OnClose()
	{
		Signals.Get<OnCDKRecieved>().RemoveListener(OnCDKRecieved);
	}

	private void OnCDKRecieved()
	{
		Refresh();
	}

	private void Refresh()
	{
		monoData.inputCdk.text = "";
	}

	private void OnBtnConfirmClick()
	{
		ModelFacade4All.GetModel<ModelPlayer>().CS_SendCDK(monoData.inputCdk.text);
	}

	private void OnButtonCloseClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCDKWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnBg.onClick.AddListener(OnButtonCloseClick);
		monoData.btnCancel.onClick.AddListener(OnButtonCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnBg.onClick.RemoveListener(OnButtonCloseClick);
		monoData.btnCancel.onClick.RemoveListener(OnButtonCloseClick);
	}
}
