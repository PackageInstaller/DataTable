using System;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using MJUnionSDK;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
internal sealed class CloudGamingTextInputBridge : MonoBehaviour, IDeselectHandler, IEventSystemHandler, IPointerClickHandler, ICloudGamingTextInputTarget
{
	private InputField mInputField;

	private TMP_InputField mTmpInputField;

	private bool mActivatePending;

	private bool mReleasePending;

	string ICloudGamingTextInputTarget.Text => GetText();

	int ICloudGamingTextInputTarget.CaretPosition => GetCaretPosition();

	internal static void Attach(InputField inputField)
	{
		if (RuntimeConfigurationManager.IsCloudGame && !(inputField == null))
		{
			CloudGamingTextInputBridge cloudGamingTextInputBridge = inputField.GetComponent<CloudGamingTextInputBridge>();
			if (cloudGamingTextInputBridge == null)
			{
				cloudGamingTextInputBridge = inputField.gameObject.AddComponent<CloudGamingTextInputBridge>();
			}
			cloudGamingTextInputBridge.Bind(inputField);
		}
	}

	internal static void Attach(TMP_InputField inputField)
	{
		if (RuntimeConfigurationManager.IsCloudGame && !(inputField == null))
		{
			CloudGamingTextInputBridge cloudGamingTextInputBridge = inputField.GetComponent<CloudGamingTextInputBridge>();
			if (cloudGamingTextInputBridge == null)
			{
				cloudGamingTextInputBridge = inputField.gameObject.AddComponent<CloudGamingTextInputBridge>();
			}
			cloudGamingTextInputBridge.Bind(inputField);
		}
	}

	private void Bind(InputField inputField)
	{
		mInputField = inputField;
		mTmpInputField = null;
	}

	private void Bind(TMP_InputField inputField)
	{
		mTmpInputField = inputField;
		mInputField = null;
	}

	private void OnDisable()
	{
		CancelPendingRequests();
		CloudGamingTextInput.Deactivate(this);
	}

	public void OnDeselect(BaseEventData eventData)
	{
		RequestRelease();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData != null && eventData.button == PointerEventData.InputButton.Left)
		{
			RequestActivate();
		}
	}

	void ICloudGamingTextInputTarget.ApplyState(CloudGamingTextInputState state)
	{
		if (state == null)
		{
			return;
		}
		string text = state.Text;
		if (text == null)
		{
			text = string.Empty;
		}
		if (mInputField != null)
		{
			bool flag = !string.Equals(mInputField.text, text, StringComparison.Ordinal);
			mInputField.SetTextWithoutNotify(text);
			int num = NormalizeCaret(text, state.CaretPosition);
			mInputField.caretPosition = num;
			mInputField.selectionAnchorPosition = num;
			mInputField.selectionFocusPosition = num;
			if (flag)
			{
				mInputField.onValueChanged.Invoke(text);
			}
		}
		else if (!(mTmpInputField == null))
		{
			bool flag2 = !string.Equals(mTmpInputField.text, text, StringComparison.Ordinal);
			mTmpInputField.SetTextWithoutNotify(text);
			int stringPosition = NormalizeCaret(text, state.CaretPosition);
			mTmpInputField.stringPosition = stringPosition;
			if (flag2)
			{
				mTmpInputField.onValueChanged.Invoke(text);
			}
		}
	}

	private void RequestActivate()
	{
		if (!mActivatePending)
		{
			mActivatePending = true;
			ActivateAtEndOfFrame().Forget();
		}
	}

	private async UniTaskVoid ActivateAtEndOfFrame()
	{
		try
		{
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, this.GetCancellationTokenOnDestroy());
		}
		catch (OperationCanceledException)
		{
			return;
		}
		mActivatePending = false;
		if (!(this == null) && IsActiveAndFocused())
		{
			CloudGamingTextInput.Activate(this);
		}
	}

	private void RequestRelease()
	{
		if (!mReleasePending)
		{
			mReleasePending = true;
			ReleaseAtEndOfFrame().Forget();
		}
	}

	private async UniTaskVoid ReleaseAtEndOfFrame()
	{
		try
		{
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, this.GetCancellationTokenOnDestroy());
		}
		catch (OperationCanceledException)
		{
			return;
		}
		mReleasePending = false;
		if (this == null || IsActiveAndFocused())
		{
			return;
		}
		EventSystem current = EventSystem.current;
		if (current != null)
		{
			GameObject currentSelectedGameObject = current.currentSelectedGameObject;
			if (currentSelectedGameObject != null && currentSelectedGameObject != gameObject && currentSelectedGameObject.GetComponent<CloudGamingTextInputBridge>() != null)
			{
				return;
			}
		}
		CloudGamingTextInput.Deactivate(this);
	}

	private void CancelPendingRequests()
	{
		mActivatePending = false;
		mReleasePending = false;
	}

	private bool IsActiveAndFocused()
	{
		if (mInputField != null)
		{
			if (mInputField.isActiveAndEnabled && mInputField.IsInteractable())
			{
				return mInputField.isFocused;
			}
			return false;
		}
		if (mTmpInputField != null && mTmpInputField.isActiveAndEnabled && mTmpInputField.IsInteractable())
		{
			return mTmpInputField.isFocused;
		}
		return false;
	}

	private string GetText()
	{
		if (mInputField != null)
		{
			return mInputField.text;
		}
		if (mTmpInputField != null)
		{
			return mTmpInputField.text;
		}
		return string.Empty;
	}

	private int GetCaretPosition()
	{
		if (mInputField != null)
		{
			string text = mInputField.text;
			int caretPosition = mInputField.caretPosition;
			if (mInputField.selectionAnchorPosition == text.Length && mInputField.selectionFocusPosition == 0)
			{
				caretPosition = text.Length;
			}
			return NormalizeCaret(text, caretPosition);
		}
		if (mTmpInputField != null)
		{
			string text2 = mTmpInputField.text;
			int caretPosition2 = mTmpInputField.stringPosition;
			if (mTmpInputField.selectionStringAnchorPosition == text2.Length && mTmpInputField.selectionStringFocusPosition == 0)
			{
				caretPosition2 = text2.Length;
			}
			return NormalizeCaret(text2, caretPosition2);
		}
		return 0;
	}

	private static int NormalizeCaret(string text, int caretPosition)
	{
		if (caretPosition < 0)
		{
			return 0;
		}
		if (caretPosition > text.Length)
		{
			return text.Length;
		}
		if (caretPosition > 0 && caretPosition < text.Length && char.IsHighSurrogate(text.get_Chars(caretPosition - 1)) && char.IsLowSurrogate(text.get_Chars(caretPosition)))
		{
			return caretPosition - 1;
		}
		return caretPosition;
	}
}
