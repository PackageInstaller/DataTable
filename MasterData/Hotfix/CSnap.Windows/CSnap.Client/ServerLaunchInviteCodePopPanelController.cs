using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using TMPro;

namespace CSnap.Client;

public class ServerLaunchInviteCodePopPanelController : AWindowController
{
	private MonoServerLaunchInviteCodePopPanelController monoData;

	private UserHeadItemView headItemView;

	private ModelInvite _modelInvite;

	private int step;

	private ComUserTitleItemView _userTitleItemView;

	protected override void OnOpen()
	{
		step = 0;
		if (headItemView == null)
		{
			headItemView = monoData.UserHeadItemView.gameObject.GetComponent<UserHeadItemView>();
		}
		if (_modelInvite == null)
		{
			_modelInvite = ModelFacade4Lobby.GetModel<ModelInvite>();
		}
		if (_userTitleItemView == null)
		{
			_userTitleItemView = monoData.transTitle.GetChild(0).GetComponent<ComUserTitleItemView>();
		}
		RefreshUI(nextStep: false);
		Signals.Get<UpdateBindPanel>().AddListener(RefreshUI);
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateBindPanel>().RemoveListener(RefreshUI);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void RefreshUI(bool nextStep)
	{
		if (nextStep)
		{
			UserBaseSimpleShow simpleShow = _modelInvite.GetSimpleShow(monoData.ComInputItem.GetComponent<TMP_InputField>().text);
			RefreshShowItem(simpleShow);
		}
		monoData.goInputCode.SetActive(!nextStep);
		monoData.goBindPlayer.SetActive(nextStep);
	}

	private void RefreshShowItem(UserBaseSimpleShow data)
	{
		int headId = data.Head.HeadId;
		int frameId = data.Head.FrameId;
		_ = data.Head.ProfileCardId;
		int honorificId = data.Head.HonorificId;
		int level = data.Level;
		monoData.UserHeadItemView.GetComponent<UserHeadItemView>().Refresh(headId, frameId, level);
		_userTitleItemView.Refresh(honorificId);
		_userTitleItemView.ResetRectTransLeftMid();
		monoData.txtPlayerName.text = UIUtils.ClientDisplayUserName(data.UserName);
	}

	private void OnBtnBgClick()
	{
		CloseUI();
	}

	private void OnBtnCancelClick()
	{
		CloseUI();
	}

	private void OnBtnConfirmClick()
	{
		if (string.IsNullOrEmpty(monoData.ComInputItem.GetComponent<TMP_InputField>().text))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(8493uL);
			return;
		}
		if (!monoData.goBindPlayer.gameObject.activeSelf)
		{
			_modelInvite.Req_CheckInviteCodeMsg(monoData.ComInputItem.GetComponent<TMP_InputField>().text);
			return;
		}
		_modelInvite.Req_BindInviteCode(monoData.ComInputItem.GetComponent<TMP_InputField>().text);
		CloseUI();
	}

	private bool CheckInviteCode()
	{
		_modelInvite.Req_CheckInviteCodeMsg(monoData.ComInputItem.GetComponent<TMP_InputField>().text);
		return true;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoServerLaunchInviteCodePopPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
