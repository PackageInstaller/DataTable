using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace Utage;

[AddComponentMenu("Utage/Lib/System UI/SystemUi")]
public class SystemUi : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoGameExit_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xCB*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xCB*/;
			}
		}

		[DebuggerHidden]
		public _003CCoGameExit_003Ed__26(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			Application.Quit();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static SystemUi instance;

	[SerializeField]
	protected SystemUiDialog2Button dialogGameExit;

	[SerializeField]
	protected SystemUiDialog1Button dialog1Button;

	[SerializeField]
	protected SystemUiDialog2Button dialog2Button;

	[SerializeField]
	protected SystemUiDialog3Button dialog3Button;

	[SerializeField]
	protected IndicatorIcon indicator;

	[SerializeField]
	private bool isEnableInputEscape = true;

	public bool IsEnableInputEscape
	{
		get
		{
			return isEnableInputEscape;
		}
		set
		{
			isEnableInputEscape = value;
		}
	}

	public static SystemUi GetInstance()
	{
		return instance;
	}

	private void Awake()
	{
		if (null == instance)
		{
			instance = this;
			return;
		}
		UnityEngine.Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.SingletonError));
		UnityEngine.Object.Destroy(this);
	}

	public void OpenDialog(string text, List<ButtonEventInfo> buttons)
	{
		switch (buttons.Count)
		{
		case 1:
			OpenDialog1Button(text, buttons.get_Item(0));
			break;
		case 2:
			OpenDialog2Button(text, buttons.get_Item(0), buttons.get_Item(1));
			break;
		case 3:
			OpenDialog3Button(text, buttons.get_Item(0), buttons.get_Item(1), buttons.get_Item(2));
			break;
		default:
			UnityEngine.Debug.LogError(" Dilog Button Count over = " + buttons.Count);
			break;
		}
	}

	public void OpenDialog1Button(string text, ButtonEventInfo button1)
	{
		OpenDialog1Button(text, button1.text, button1.callBackClicked);
	}

	public void OpenDialog2Button(string text, ButtonEventInfo button1, ButtonEventInfo button2)
	{
		OpenDialog2Button(text, button1.text, button2.text, button1.callBackClicked, button2.callBackClicked);
	}

	public void OpenDialog3Button(string text, ButtonEventInfo button1, ButtonEventInfo button2, ButtonEventInfo button3)
	{
		OpenDialog3Button(text, button1.text, button2.text, button3.text, button1.callBackClicked, button2.callBackClicked, button3.callBackClicked);
	}

	public void OpenDialog1Button(string text, string buttonText1, UnityAction callbackOnClickButton1)
	{
		dialog1Button.Open(text, buttonText1, callbackOnClickButton1);
	}

	public void OpenDialog2Button(string text, string buttonText1, string buttonText2, UnityAction callbackOnClickButton1, UnityAction callbackOnClickButton2)
	{
		dialog2Button.Open(text, buttonText1, buttonText2, callbackOnClickButton1, callbackOnClickButton2);
	}

	public void OpenDialog3Button(string text, string buttonText1, string buttonText2, string buttonText3, UnityAction callbackOnClickButton1, UnityAction callbackOnClickButton2, UnityAction callbackOnClickButton3)
	{
		dialog3Button.Open(text, buttonText1, buttonText2, buttonText3, callbackOnClickButton1, callbackOnClickButton2, callbackOnClickButton3);
	}

	public void OpenDialogYesNo(string text, UnityAction callbackOnClickYes, UnityAction callbackOnClickNo)
	{
		OpenDialog2Button(text, LanguageSystemText.LocalizeText(SystemText.Yes), LanguageSystemText.LocalizeText(SystemText.No), callbackOnClickYes, callbackOnClickNo);
	}

	public void StartIndicator(UnityEngine.Object obj)
	{
		if ((bool)indicator)
		{
			indicator.StartIndicator(obj);
		}
	}

	public void StopIndicator(UnityEngine.Object obj)
	{
		if ((bool)indicator)
		{
			indicator.StopIndicator(obj);
		}
	}

	private void Update()
	{
		if (IsEnableInputEscape && (!(WrapperMoviePlayer.GetInstance() != null) || !WrapperMoviePlayer.IsPlaying()) && InputUtil.GetKeyDown(KeyCode.Escape))
		{
			OnOpenDialogExitGame();
		}
	}

	public virtual void OnOpenDialogExitGame()
	{
		InputUtil.EnableInput = false;
		dialogGameExit.Open(LanguageSystemText.LocalizeText(SystemText.QuitGame), LanguageSystemText.LocalizeText(SystemText.Yes), LanguageSystemText.LocalizeText(SystemText.No), OnDialogExitGameYes, OnDialogExitGameNo);
	}

	protected virtual void OnDialogExitGameYes()
	{
		InputUtil.EnableInput = true;
		StartCoroutine(CoGameExit());
	}

	protected virtual void OnDialogExitGameNo()
	{
		InputUtil.EnableInput = true;
	}

	[IteratorStateMachine(typeof(_003CCoGameExit_003Ed__26))]
	protected virtual IEnumerator CoGameExit()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoGameExit_003Ed__26(0);
	}
}
