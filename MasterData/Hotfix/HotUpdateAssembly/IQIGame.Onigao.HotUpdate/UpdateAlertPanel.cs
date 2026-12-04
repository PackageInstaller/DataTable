using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using TMPro;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

public class UpdateAlertPanel
{
	private AutoResetUniTaskCompletionSource<AlertResult> _tcs;

	public TextMeshProUGUI text { get; protected set; }

	public ExButton buttonCancel { get; protected set; }

	public ExButton buttonConfirm { get; protected set; }

	public TextMeshProUGUI buttonCancelText { get; protected set; }

	public TextMeshProUGUI buttonConfirmText { get; protected set; }

	public GameObject gameObject { get; private set; }

	public virtual void InitBinding(ObjectBinding __binding)
	{
		__binding.TryGetVariableValue<TextMeshProUGUI>("text", out var value);
		text = value;
		__binding.TryGetVariableValue<ExButton>("buttonCancel", out var value2);
		buttonCancel = value2;
		__binding.TryGetVariableValue<ExButton>("buttonConfirm", out var value3);
		buttonConfirm = value3;
		__binding.TryGetVariableValue<TextMeshProUGUI>("buttonCancelText", out var value4);
		buttonCancelText = value4;
		__binding.TryGetVariableValue<TextMeshProUGUI>("buttonConfirmText", out var value5);
		buttonConfirmText = value5;
	}

	public void Init(GameObject gameObject)
	{
		this.gameObject = gameObject;
		InitBinding(this.gameObject.GetComponent<ObjectBinding>());
		AddListeners();
	}

	private void AddListeners()
	{
		buttonConfirm.onClick.AddListener(OnClickButtonConfirm);
		buttonCancel.onClick.AddListener(OnClickButtonCancel);
	}

	private void RemoveListeners()
	{
		buttonConfirm.onClick.RemoveListener(OnClickButtonConfirm);
		buttonCancel.onClick.RemoveListener(OnClickButtonCancel);
	}

	private void OnClickButtonConfirm()
	{
		Hide();
		AutoResetUniTaskCompletionSource<AlertResult> tcs = _tcs;
		_tcs = null;
		tcs.TrySetResult(AlertResult.Confirm);
	}

	private void OnClickButtonCancel()
	{
		Hide();
		AutoResetUniTaskCompletionSource<AlertResult> tcs = _tcs;
		_tcs = null;
		tcs.TrySetResult(AlertResult.Cancel);
	}

	public UniTask<AlertResult> Show(string msg, string confirmText, string cancelText)
	{
		if (_tcs != null)
		{
			AutoResetUniTaskCompletionSource<AlertResult> tcs = _tcs;
			_tcs = null;
			tcs.TrySetCanceled();
		}
		_tcs = AutoResetUniTaskCompletionSource<AlertResult>.Create();
		gameObject.SetActive(value: true);
		text.text = msg;
		buttonConfirmText.text = confirmText ?? UpdateUIMgr.i18nAset.TextButtonConform;
		buttonCancelText.text = cancelText ?? UpdateUIMgr.i18nAset.TextButtonCancel;
		buttonCancel.gameObject.SetActive(cancelText != null);
		return _tcs.Task;
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}

	public void Dispose()
	{
		RemoveListeners();
		Hide();
		gameObject = null;
		if (_tcs != null)
		{
			AutoResetUniTaskCompletionSource<AlertResult> tcs = _tcs;
			_tcs = null;
			tcs.TrySetResult(AlertResult.Abort);
		}
	}
}
