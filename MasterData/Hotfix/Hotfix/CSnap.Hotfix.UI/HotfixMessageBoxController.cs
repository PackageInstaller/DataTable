using System;
using CSnap.Client;
using Com.CSnapHotfix.Hotfix;
using UnityEngine;

namespace CSnap.Hotfix.UI;

public class HotfixMessageBoxController : MonoBehaviour
{
	private MonoHotfixMessageBox monoData;

	private const ulong SureContentTextId = 162uL;

	private const ulong CancelContentTextId = 108uL;

	private const ulong TitleTextId = 711uL;

	private const ulong RecommendContentTextId = 9160uL;

	private const ulong NotEnoughContentTextId = 9161uL;

	private const ulong ErrorContentTextId = 9162uL;

	private const ulong ContentTextId = 9163uL;

	private const ulong HotfixAllowCarrierDataDownload = 190050uL;

	private Action _confirmCallBack;

	private Action _cancelCallBack;

	private Action<bool> _toggleCallBack;

	public void Awake()
	{
		AddMonoData();
		monoData.BtnConfirm.onClick.AddListener(OnSure);
		monoData.BtnCancel.onClick.AddListener(OnCancel);
	}

	private void OnClose()
	{
		gameObject.SetActive(value: false);
	}

	private void OnSure()
	{
		Debug.Log("OnSure method called");
		if (_confirmCallBack != null)
		{
			Debug.Log("Invoking _confirmCallBack");
			_confirmCallBack();
		}
		else
		{
			Debug.Log("_confirmCallBack is null");
		}
		OnClose();
	}

	private void OnCancel()
	{
		if (_cancelCallBack != null)
		{
			_cancelCallBack();
		}
		OnClose();
	}

	private void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoHotfixMessageBox>();
		}
	}

	private void ShowHotfixMessage(ulong messageId, ulong titleId = 711uL, MessageBoxType type = MessageBoxType.Normal, Action confirmCallBack = null, Action cancelCallBack = null)
	{
		LocalizationManager.Instance.TryGetLanguage(messageId, out var value);
		LocalizationManager.Instance.TryGetLanguage(titleId, out var value2);
		ShowHotfixMessage(value, value2, type, confirmCallBack, cancelCallBack);
	}

	private void ShowHotfixMessage(string message, string title, MessageBoxType type = MessageBoxType.Normal, Action confirmCallBack = null, Action cancelCallBack = null)
	{
		gameObject.SetActive(value: true);
		monoData.TxtConfirm.text = LocalizationManager.Instance.GetLanguage(162uL);
		monoData.TxtCancel.text = LocalizationManager.Instance.GetLanguage(108uL);
		switch (type)
		{
		case MessageBoxType.Normal:
			monoData.BtnConfirm.gameObject.SetActive(value: true);
			monoData.BtnCancel.gameObject.SetActive(value: true);
			break;
		case MessageBoxType.OnlyCancel:
			monoData.BtnConfirm.gameObject.SetActive(value: false);
			monoData.BtnCancel.gameObject.SetActive(value: true);
			break;
		case MessageBoxType.OnlyConfirm:
			monoData.BtnConfirm.gameObject.SetActive(value: true);
			monoData.BtnCancel.gameObject.SetActive(value: false);
			break;
		default:
			throw new ArgumentOutOfRangeException("type", type, null);
		}
		monoData.TxtTitle.text = title;
		monoData.TxtMessage.text = message;
		_confirmCallBack = confirmCallBack;
		_cancelCallBack = cancelCallBack;
	}

	private string GetText(ulong ulongID)
	{
		LocalizationManager.Instance.TryGetLanguage(ulongID, out var value);
		return value;
	}

	public void OnChoice(HotfixTips tips, WaitForYesOrNo yesOrNo, object param)
	{
		long num = 0L;
		if (param != null)
		{
			num = (long)param;
		}
		string text = tips switch
		{
			HotfixTips.RecommendDownload => LocalizationManager.Instance.GetLanguage(9160uL), 
			HotfixTips.HardDiskFull => GetText(9161uL), 
			HotfixTips.AllowViaCarrierData => GetText(190050uL), 
			_ => tips.ToString(), 
		};
		string text2 = "";
		if (num > 0)
		{
			text2 = (num / 1048576).ToString("0.00") + "MB";
		}
		ShowHotfixMessage(text + " " + text2, LocalizationManager.Instance.GetLanguage(711uL) ?? "", MessageBoxType.Normal, () =>
		{
			yesOrNo.YesOrNo(yes: true);
		}, () =>
		{
			yesOrNo.YesOrNo(yes: false);
		});
	}

	public void OnErrorChoice(HotfixError error, WaitForYesOrNo yesOrNo, object param)
	{
		ShowHotfixMessage(GetText(9162uL) + error, GetText(711uL), MessageBoxType.OnlyConfirm, () =>
		{
			yesOrNo.YesOrNo(yes: true);
		});
	}

	public void OnConfirm(HotfixTips tips, WaitForTrigger trigger, object param)
	{
		if (tips == HotfixTips.AppStoreDownload)
		{
			ShowHotfixMessage(GetText(9163uL), GetText(514uL), MessageBoxType.OnlyConfirm, () =>
			{
				Application.OpenURL((string)param);
				trigger.Trigger();
			});
		}
		else
		{
			trigger.Trigger();
		}
	}

	public void OnErrorConfirm(HotfixError error, WaitForTrigger trigger, object param)
	{
		if (error == HotfixError.NetError)
		{
			ShowHotfixMessage(GetText(935uL), GetText(711uL), MessageBoxType.Normal, trigger.Trigger, QuitApp);
		}
		else
		{
			trigger.Trigger();
		}
	}

	private static void QuitApp()
	{
		Application.Quit();
	}
}
