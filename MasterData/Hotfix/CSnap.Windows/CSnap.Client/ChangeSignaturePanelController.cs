using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ChangeSignaturePanelController : APanelController
{
	private MonoChangeSignaturePanelController monoData;

	protected override void OnOpen()
	{
		Signals.Get<ChangeSignatureSignal>().AddListener(OnChangeSignatureSignal);
		monoData.inputSignature.onValueChanged.AddListener(OnInputValueChange);
		Refresh();
	}

	protected override void OnClose()
	{
		Signals.Get<ChangeSignatureSignal>().RemoveListener(OnChangeSignatureSignal);
		monoData.inputSignature.onValueChanged.RemoveListener(OnInputValueChange);
	}

	private void Refresh()
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10008);
		if (gameConst != null)
		{
			monoData.inputSignature.SetCharacterLimit(gameConst.IntData);
		}
		else
		{
			monoData.inputSignature.SetCharacterLimit(50);
		}
		monoData.inputSignature.SetTextWithoutNotify(model.UserData.signature);
		OnInputValueChange(model.UserData.signature);
	}

	private void OnChangeSignatureSignal()
	{
		CloseUI();
	}

	private void OnButtonOKClick()
	{
		ModelFacade4All.GetModel<ModelPlayer>().CS_ChangeSignature(monoData.inputSignature.text);
	}

	private void OnInputValueChange(string str)
	{
		int num = monoData.inputSignature.CalculateEffectiveLength(str);
		if (str != null)
		{
			monoData.txtNumber.SetText($"{num}/{monoData.inputSignature.characterLimit}");
		}
		else
		{
			monoData.txtNumber.SetText($"0/{monoData.inputSignature.characterLimit}");
		}
	}

	private void OnButtonBgClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		monoData = GetComponent<MonoChangeSignaturePanelController>();
	}

	protected override void AddListeners()
	{
		monoData.btnOk.onClick.AddListener(OnButtonOKClick);
		monoData.btnBg.onClick.AddListener(OnButtonBgClick);
		monoData.btnCancel.onClick.AddListener(OnButtonBgClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnOk.onClick.RemoveListener(OnButtonOKClick);
		monoData.btnBg.onClick.RemoveListener(OnButtonBgClick);
		monoData.btnCancel.onClick.RemoveListener(OnButtonBgClick);
	}
}
