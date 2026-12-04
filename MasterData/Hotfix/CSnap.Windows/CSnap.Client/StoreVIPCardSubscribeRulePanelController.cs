using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class StoreVIPCardSubscribeRulePanelController : APanelController
{
	private MonoStoreVIPCardSubscribeRulePanelController monoData;

	private VIPCardIds _cardType;

	protected override void OnOpen()
	{
		_cardType = (Data as StoreVIPCardSubscribeRulePanelParam).CardType;
		monoData.txtFirstSubscribeTip.SetText(ModelVIP.GetFirstSubscribeRewardTipStr(_cardType));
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

	private void OnBtnConfirmClick()
	{
		ModelFacade4All.GetModel<ModelVIP>().ReqSubscribe(_cardType);
		Close();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStoreVIPCardSubscribeRulePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
