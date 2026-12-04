using System;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ConfirmPopupCommonPanelController : APanelController
{
	private MonoConfirmPopupCommonPanelController monoData;

	private E_MessageBox_Type _type;

	private Action _confirmCallBack;

	private Action _cancelCallBack;

	private Action<bool> _toggleCallBack;

	private MessageBoxData _data;

	private char start = '<';

	private char end = '>';

	private new string tag = "img=";

	protected override void OnOpen()
	{
		Signals.Get<ShowMessageBoxSignal>().AddListener(OnShowMessageBox);
		Signals.Get<UpdateMessageBoxMessageSignal>().AddListener(UpdateContentMessage);
		monoData.toggleTips.isOn = false;
	}

	protected override void OnClose()
	{
		Signals.Get<ShowMessageBoxSignal>().RemoveListener(OnShowMessageBox);
		Signals.Get<UpdateMessageBoxMessageSignal>().RemoveListener(UpdateContentMessage);
	}

	private void OnShowMessageBox(MessageBoxData data)
	{
		_data = data;
		RefreshStyle((E_MessageBox_Type)data.type);
		RefreshContent(data);
		SetCallBackFuncs(data);
	}

	private void RefreshContent(MessageBoxData data)
	{
		bool flag = data.rewardList != null && data.rewardList.Count > 0;
		monoData.txtTitle.text = data.title;
		monoData.txtConfirmEnter.SetTBText((data.confirmTxt != 0) ? data.confirmTxt : 100);
		UIUtils.SetActive(monoData.goReward, flag);
		UIUtils.SetActive(monoData.contentLayoutGroup.gameObject, !flag);
		if (flag)
		{
			RefreshReward(data);
		}
		else
		{
			RefreshTextContent(data);
		}
		RefreshToggle(data);
		UIUtils.SetActive(monoData.imgContentIcon.gameObject, flag: false);
	}

	private void RefreshTextContent(MessageBoxData data)
	{
		monoData.txtContent.text = data.message;
	}

	private void SetCallBackFuncs(MessageBoxData data)
	{
		_confirmCallBack = data.confirmCallBack;
		_cancelCallBack = data.cancelCallBack;
		_toggleCallBack = data.toggleCallback;
	}

	private void RefreshToggle(MessageBoxData data)
	{
		bool flag = data.toggleCallback != null || !string.IsNullOrEmpty(data.toggleKey);
		UIUtils.SetActive(monoData.txtTips.gameObject, flag);
		UIUtils.SetActive(monoData.toggleTips.gameObject, flag);
		if (flag)
		{
			monoData.txtTips.text = data.toggleTip;
		}
	}

	private void RefreshStyle(E_MessageBox_Type type)
	{
		switch (type)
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
		case E_MessageBox_Type.ThreeButton:
			monoData.btnConfirm.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: true);
			monoData.btnCommon.gameObject.SetActive(value: true);
			break;
		case E_MessageBox_Type.blocked:
		case E_MessageBox_Type.BlockedWithCD:
			break;
		}
	}

	private void RefreshReward(MessageBoxData data)
	{
		monoData.scrollViewHead.Clear();
		monoData.scrollViewHead.UpdateScrollView(data.rewardList);
	}

	private void InvokeToggle()
	{
		if (_data.toggleCallback != null || !string.IsNullOrEmpty(_data.toggleKey))
		{
			_toggleCallBack?.Invoke(monoData.toggleTips.isOn);
			PlayerPrefsManager.SetTodayNoTips(_data.toggleKey);
		}
	}

	[ContextMenu("CheckMessage")]
	private void CheckMessage()
	{
		CheckMessage("XXX<img=1>YYY");
	}

	private void CheckMessage(string message)
	{
		UIUtils.SetActive(monoData.imgContentIcon.gameObject, flag: false);
		string text = null;
		string text2 = null;
		string text3 = null;
		int num = 0;
		int num2 = 0;
		bool flag = false;
		for (int i = 0; i < message.Length; i++)
		{
			if (!flag)
			{
				if (start == message.get_Chars(i))
				{
					flag = true;
				}
				continue;
			}
			if (tag.Equals(message.Substring(i, tag.Length)))
			{
				num = i - 1;
				i += tag.Length;
				num2 = message.IndexOf(end, i);
				text = message.Substring(i, num2 - i);
				text2 = message.Substring(0, num);
				text3 = message.Substring(num2 + 1);
				break;
			}
			flag = false;
		}
		if (num == 0)
		{
			monoData.txtContent.text = message;
		}
		else
		{
			monoData.txtContent.text = text2;
			monoData.txtContent2.text = text3;
			int result = 0;
			if (int.TryParse(text, out result))
			{
				UIUtils.SetActive(monoData.imgContentIcon.gameObject, UIUtils.SetImage(result, monoData.imgContentIcon, small: true));
			}
			else
			{
				Sprite sprite = AssetFacadeAdapter.LoadSprite(text);
				if (sprite != null)
				{
					monoData.imgContentIcon.sprite = sprite;
					UIUtils.SetActive(monoData.imgContentIcon.gameObject, flag: true);
				}
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.contentLayoutGroup as RectTransform);
	}

	public void UpdateContentMessage(string str1, string str2)
	{
		monoData.txtContent.text = str1;
		monoData.txtContent2.text = str2;
	}

	private void OnClickBtnConfirm()
	{
		InvokeToggle();
		_confirmCallBack?.Invoke();
		CloseUI();
	}

	private void OnClickBtnCancel()
	{
		InvokeToggle();
		_cancelCallBack?.Invoke();
		CloseUI();
	}

	private void OnClickBtnCommon()
	{
		_confirmCallBack?.Invoke();
		CloseUI();
	}

	private void OnClickBgBtn()
	{
		switch ((E_MessageBox_Type)_data.type)
		{
		case E_MessageBox_Type.Normal:
			OnClickBtnCancel();
			break;
		case E_MessageBox_Type.Select:
			OnClickBtnCancel();
			break;
		case E_MessageBox_Type.ToggleTip:
			OnClickBtnCancel();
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
			monoData = gameObject.GetComponent<MonoConfirmPopupCommonPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnClickBgBtn);
		monoData.btnConfirm.onClick.AddListener(OnClickBtnConfirm);
		monoData.btnCancel.onClick.AddListener(OnClickBtnCancel);
		monoData.btnCommon.onClick.AddListener(OnClickBtnCommon);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnClickBgBtn);
		monoData.btnConfirm.onClick.RemoveListener(OnClickBtnConfirm);
		monoData.btnCancel.onClick.RemoveListener(OnClickBtnCancel);
		monoData.btnCommon.onClick.RemoveListener(OnClickBtnCommon);
	}
}
