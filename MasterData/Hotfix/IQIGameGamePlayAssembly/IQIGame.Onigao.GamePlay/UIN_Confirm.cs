using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Confirm : UIBaseNode
{
	protected class UIB_UIN_Confirm
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public ExText textTitle { get; protected set; }

		public ExText textContent { get; protected set; }

		public ExToggle toggleIgnore { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value3);
			btnClose = value3;
			__binding.TryGetVariableValue<ExText>("textTitle", out var value4);
			textTitle = value4;
			__binding.TryGetVariableValue<ExText>("textContent", out var value5);
			textContent = value5;
			toggleIgnore = __binding.GetVariableByName("toggleIgnore")?.GetValue<ExToggle>();
		}
	}

	private Action<UIN_Confirm, NoticeResultType> _onHideSelf;

	private float ChooseTime = -1f;

	private bool isShowOneBtnCancel;

	private CfgNotice _cfgNotice;

	private Action _onConfirm;

	private Action _onCancel;

	private Action _onClose;

	public int id { get; private set; }

	protected UIB_UIN_Confirm ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public bool isIgnoreSelected
	{
		get
		{
			if (ui.toggleIgnore != null)
			{
				return ui.toggleIgnore.isOn;
			}
			return false;
		}
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Confirm();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearData();
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(OnClickClose);
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
		ui.btnCancel.onClick.AddListener(OnClickCancel);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		if (_cfgNotice.AutoChoose > 0 && ChooseTime <= Time.realtimeSinceStartup)
		{
			if (_cfgNotice.AutoChoose == 1 || string.IsNullOrEmpty(_cfgNotice.ButtonText1))
			{
				OnClickConfirm();
			}
			else
			{
				OnClickCancel();
			}
		}
	}

	public void Show(int id, CfgNotice cfgNotice, string finalDesc, Action callBtnConfirm, Action callBtnCancel, Action callBtnClose, Action<UIN_Confirm, NoticeResultType> onHideSelf)
	{
		Show();
		this.id = id;
		_cfgNotice = cfgNotice;
		_onConfirm = callBtnConfirm;
		_onCancel = callBtnCancel;
		_onClose = callBtnClose;
		_onHideSelf = onHideSelf;
		if (ui.toggleIgnore != null)
		{
			ui.toggleIgnore.SetActive(_cfgNotice.Type == NoticeType.Confirm && _cfgNotice.CanBeIgnored && GameDataCenter.PlayerData != null);
			ui.toggleIgnore.SetIsOnWithoutNotify(value: false);
		}
		ChooseTime = -1f;
		if (_cfgNotice.AutoChoose != 0)
		{
			ChooseTime = (float)_cfgNotice.AutoChooseTime + Time.realtimeSinceStartup;
		}
		bool flag = !string.IsNullOrEmpty(_cfgNotice.ButtonText1);
		bool flag2 = !string.IsNullOrEmpty(_cfgNotice.ButtonText2);
		isShowOneBtnCancel = flag && !flag2;
		ui.btnClose.SetActive(_cfgNotice.IsShowClose);
		ui.btnCancel.SetActive(flag);
		ui.btnConfirm.SetActive(flag2);
		if (flag)
		{
			ui.btnCancel.text = _cfgNotice.ButtonText1;
		}
		if (flag2)
		{
			ui.btnConfirm.text = _cfgNotice.ButtonText2;
		}
		ui.textTitle.text = _cfgNotice.Title;
		ui.textContent.text = finalDesc;
	}

	private void ClearData()
	{
		if (ui.toggleIgnore != null)
		{
			ui.toggleIgnore.SetIsOnWithoutNotify(value: false);
		}
		_cfgNotice = null;
		_onConfirm = null;
		_onCancel = null;
		_onClose = null;
		ChooseTime = -1f;
		isShowOneBtnCancel = false;
		_onHideSelf = null;
		id = 0;
	}

	private void OnClickConfirm()
	{
		Action onConfirm = _onConfirm;
		CallOnHideSelf(NoticeResultType.Confirm);
		onConfirm?.Invoke();
	}

	private void OnClickCancel()
	{
		Action action = _onCancel;
		if (action == null && isShowOneBtnCancel)
		{
			action = _onConfirm;
		}
		action?.Invoke();
		CallOnHideSelf(NoticeResultType.Cancel);
	}

	private void OnClickClose()
	{
		_onClose?.Invoke();
		CallOnHideSelf(NoticeResultType.Close);
	}

	private void CallOnHideSelf(NoticeResultType type)
	{
		_onHideSelf?.Invoke(this, type);
	}
}
