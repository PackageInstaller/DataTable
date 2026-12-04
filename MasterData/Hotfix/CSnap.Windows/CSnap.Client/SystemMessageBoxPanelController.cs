using System;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class SystemMessageBoxPanelController : APanelController
{
	private enum E_LanguageConst
	{
		Confirm = 100
	}

	private static int s_messageVersion;

	private int _instanceVersion;

	private E_MessageBox_Type _typeCache;

	private string _messageCache;

	private string _openCallStackCache;

	private MonoSystemMessageBoxPanelController monoData;

	private E_MessageBox_Type _type;

	private Action _confirmCallBack;

	private Action _cancelCallBack;

	private Action<bool> _toggleCallBack;

	private bool _hasConfirmCD;

	private float _confirmCD = 10f;

	private uint _confirmCDTimer;

	private float _showConfirmCD = 2f;

	private uint _showConfirmCDTimer;

	private float _curConfirmCDTime;

	protected override void OnOpen()
	{
		Signals.Get<SystemMessageBoxSignal>().AddListener(OnShowMessageBox);
	}

	protected override void OnClose()
	{
		monoData.txtConfirm.SetTBText(100);
		DestroyConfirmTimer(ref _confirmCDTimer);
		DestroyConfirmTimer(ref _showConfirmCDTimer);
		Signals.Get<SystemMessageBoxSignal>().RemoveListener(OnShowMessageBox);
		_instanceVersion = 0;
		_messageCache = string.Empty;
		_typeCache = E_MessageBox_Type.Normal;
		_openCallStackCache = string.Empty;
	}

	private void OnShowMessageBox(MessageBoxData data)
	{
		monoData.txtContent.text = data.message;
		_confirmCallBack = data.confirmCallBack;
		_cancelCallBack = data.cancelCallBack;
		monoData.txtTitle.text = data.title;
		_type = (E_MessageBox_Type)data.type;
		_hasConfirmCD = false;
		switch (_type)
		{
		case E_MessageBox_Type.Normal:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: true);
			monoData.btnCommon.gameObject.SetActive(value: false);
			break;
		case E_MessageBox_Type.Normal2:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: true);
			monoData.btnCommon.gameObject.SetActive(value: false);
			break;
		case E_MessageBox_Type.Select:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: true);
			monoData.btnCommon.gameObject.SetActive(value: false);
			break;
		case E_MessageBox_Type.Compulsion:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: false);
			monoData.btnCommon.gameObject.SetActive(value: false);
			break;
		case E_MessageBox_Type.Dofunction:
			monoData.btnConfirm.gameObject.SetActive(value: false);
			monoData.btnCancel.gameObject.SetActive(value: false);
			monoData.btnCommon.gameObject.SetActive(value: true);
			break;
		case E_MessageBox_Type.ToggleTip:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: true);
			monoData.btnCommon.gameObject.SetActive(value: false);
			break;
		case E_MessageBox_Type.CanClose:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: false);
			monoData.btnCommon.gameObject.SetActive(value: false);
			break;
		case E_MessageBox_Type.OnlyClose:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: false);
			monoData.btnCommon.gameObject.SetActive(value: false);
			break;
		case E_MessageBox_Type.blocked:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: false);
			monoData.btnCommon.gameObject.SetActive(value: false);
			Signals.Get<SystemMessageBoxSignal>().RemoveListener(OnShowMessageBox);
			break;
		case E_MessageBox_Type.BlockedWithCD:
			monoData.btnConfirm.gameObject.SetActive(value: false);
			monoData.btnCancel.gameObject.SetActive(value: false);
			monoData.btnCommon.gameObject.SetActive(value: false);
			_hasConfirmCD = true;
			Signals.Get<SystemMessageBoxSignal>().RemoveListener(OnShowMessageBox);
			break;
		}
		CheckConfirmCD();
	}

	private void CheckMessage(string message)
	{
		monoData.txtContent.text = message;
	}

	private void CheckConfirmCD()
	{
		if (_hasConfirmCD)
		{
			DestroyConfirmTimer(ref _showConfirmCDTimer);
			UIUtils.SetActive(monoData.btnConfirm.gameObject, flag: false);
			_showConfirmCDTimer = MonoSingleton<TimerManager>.Instance.AddTimer(DoConfirmCDTime, _showConfirmCD);
		}
	}

	private void DoConfirmCDTime()
	{
		DestroyConfirmTimer(ref _showConfirmCDTimer);
		UIUtils.SetActive(monoData.btnConfirm.gameObject, flag: true);
		_curConfirmCDTime = _confirmCD;
		DestroyConfirmTimer(ref _confirmCDTimer);
		_confirmCDTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshConfirmCD, 0f, -1);
	}

	private void RefreshConfirmCD()
	{
		_curConfirmCDTime -= Time.deltaTime;
		if (_curConfirmCDTime < 0f)
		{
			monoData.txtConfirm.SetTBText(100);
			DestroyConfirmTimer(ref _confirmCDTimer);
			OnBtnConfirmClick();
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage(100uL, out var value);
			monoData.txtConfirm.SetText($"{value}({Mathf.Ceil(_curConfirmCDTime)}s)");
		}
	}

	private void DestroyConfirmTimer(ref uint timerId)
	{
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
			timerId = 0u;
			_curConfirmCDTime = _confirmCD;
		}
	}

	private void OnBtnConfirmClick()
	{
		_confirmCallBack?.Invoke();
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SystemMessageBoxPanelController");
	}

	private void OnBtnCancelClick()
	{
		_cancelCallBack?.Invoke();
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SystemMessageBoxPanelController");
	}

	private void OnBtnCommonClick()
	{
		_confirmCallBack?.Invoke();
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SystemMessageBoxPanelController");
	}

	private void OnClickBgBtn()
	{
		switch (_type)
		{
		case E_MessageBox_Type.Normal:
		case E_MessageBox_Type.Select:
		case E_MessageBox_Type.ToggleTip:
			OnBtnCancelClick();
			break;
		case E_MessageBox_Type.Compulsion:
		case E_MessageBox_Type.Dofunction:
		case E_MessageBox_Type.CanClose:
		case E_MessageBox_Type.OnlyClose:
		case E_MessageBox_Type.blocked:
		case E_MessageBox_Type.BlockedWithCD:
		case E_MessageBox_Type.Normal2:
			break;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSystemMessageBoxPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCancel.onClick.AddListener(OnBtnCancelClick);
		monoData.btnCommon.onClick.AddListener(OnBtnCommonClick);
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCancel.onClick.RemoveListener(OnBtnCancelClick);
		monoData.btnCommon.onClick.RemoveListener(OnBtnCommonClick);
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
	}
}
