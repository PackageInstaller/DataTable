using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Client;

namespace IQIGame.Onigao.GamePlay;

public class UIRemarkSet : UIBaseWindow
{
	protected class UIB_UIRemarkSet
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExText textName { get; protected set; }

		public ExButton btnBack { get; protected set; }

		public ExInputField nameInput { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExButton>("btnBack", out var value4);
			btnBack = value4;
			__binding.TryGetVariableValue<ExInputField>("nameInput", out var value5);
			nameInput = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIRemarkSet",
		layer = EUILayer.Pop
	};

	private long id;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIRemarkSet ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIRemarkSet();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_RemarkSet uD_RemarkSet = data as UD_RemarkSet;
		id = uD_RemarkSet.friendId;
		Singleton<FriendModule>.Instance.GetFriendListData().TryGetValue(id, out var value);
		ui.nameInput.SetTextWithoutNotify(value?.remark ?? string.Empty);
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnBack.AddClickEvent(OnClickBack);
		ui.btnCancel.AddClickEvent(OnClickBack);
		ui.btnConfirm.AddClickEvent(OnClickConfirm);
		ui.nameInput.onValueChanged.AddListener(OnInputEnd);
	}

	private void OnClickConfirm()
	{
		Remark().Forget();
	}

	private async UniTask Remark()
	{
		ui.btnConfirm.enabled = false;
		CNetCentralFriend.SetRemarkResultData setRemarkResultData = await FriendModule.NetCore.CS_setRemark(id, ui.textName.text);
		ui.btnConfirm.enabled = true;
		if (setRemarkResultData.IsSuccess)
		{
			Close();
		}
		else if (setRemarkResultData.code == 18007)
		{
			NoticeModule.ShowNoticeNoCall(APIUIFriend.Notice_Remark_Error);
		}
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBack()
	{
		Close();
	}

	private void OnInputEnd(string val)
	{
		if (val.Length > 6)
		{
			NoticeModule.ShowNotice(APIUIFriend.Notice_Edit_NickName);
			ui.nameInput.text = val.Substring(0, 6);
		}
	}
}
