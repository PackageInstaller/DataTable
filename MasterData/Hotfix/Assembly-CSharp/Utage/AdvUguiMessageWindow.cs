using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvUguiMessageWindow")]
public class AdvUguiMessageWindow : MonoBehaviour, IAdvMessageWindow, IAdvMessageWindowCaracterCountChecker
{
	protected enum ReadColorMode
	{
		None,
		Change
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public Action callback;

		public _003C_003Ec__DisplayClass44_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass44_1
	{
		public CanvasGroup canvasGroup;

		public _003C_003Ec__DisplayClass44_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass44_1()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CFadeOut_003Eb__0()
		{
			canvasGroup.blocksRaycasts = true;
			CS_0024_003C_003E8__locals1.callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003CDelayHideWindow_003Ed__56 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvUguiMessageWindow _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEC*/;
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
				/*Error near IL_0002: Unknown opcode: 0xEC*/;
			}
		}

		[DebuggerHidden]
		public _003CDelayHideWindow_003Ed__56(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvUguiMessageWindow advUguiMessageWindow = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				advUguiMessageWindow.Engine.UiManager.Status = AdvUiManager.UiStatus.HideMessageWindow;
				return false;
			}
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

	[SerializeField]
	protected AdvEngine engine;

	[SerializeField]
	private Animator autoAniHandler;

	[SerializeField]
	protected AdvBackLogStyle backLogStyle;

	[SerializeField]
	protected bool needHideDefaultTop;

	[SerializeField]
	protected ReadColorMode readColorMode;

	[SerializeField]
	protected Color readColor = new Color(0.8f, 0.8f, 0.8f);

	protected Color defaultTextColor = Color.white;

	protected Color defaultNameTextColor = Color.white;

	[SerializeField]
	protected UguiNovelText text;

	[SerializeField]
	protected Text nameText;

	[SerializeField]
	protected GameObject nameMask;

	[SerializeField]
	protected GameObject rootChildren;

	[SerializeField]
	[FormerlySerializedAs("transrateMessageWindowRoot")]
	protected CanvasGroup translateMessageWindowRoot;

	[SerializeField]
	protected GameObject iconWaitInput;

	[SerializeField]
	protected GameObject iconBrPage;

	[SerializeField]
	protected bool isLinkPositionIconBrPage = true;

	protected GameObject bottomObj;

	protected bool lastStatus;

	private UguiTextFade fade;

	private CanvasGroup rootCanvasGroup;

	protected UIFadeOutHelper uiFadeOutHelper;

	public AdvGamepadInputBinding GamepadInput;

	public AdvEngine Engine => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public UguiNovelText Text => text;

	public UIFadeOutHelper UiFadeOutHelper => LHNGKALMHLN.FGHENAKNPKN(this, ref uiFadeOutHelper);

	public bool IsCurrent { get; protected set; }

	public AdvBackLogStyle BackLogStyle => backLogStyle;

	public bool NeedHideDefaultTop => needHideDefaultTop;

	protected void OnEnable()
	{
		Engine.Page.OnEndText.AddListener(SkipFade);
	}

	public virtual void OnInit(AdvMessageWindowManager windowManager)
	{
		defaultTextColor = text.color;
		if ((bool)nameText)
		{
			defaultNameTextColor = nameText.color;
		}
		Clear();
	}

	protected virtual void Clear()
	{
		text.text = string.Empty;
		text.LengthOfView = 0;
		if ((bool)nameText)
		{
			nameText.text = string.Empty;
		}
		if ((bool)iconWaitInput)
		{
			iconWaitInput.SetActive(value: false);
		}
		if ((bool)iconBrPage)
		{
			iconBrPage.SetActive(value: false);
		}
		if (!gameObject.name.Equals(AdvMessageWindowManager.defaultWindowName))
		{
			rootChildren.SetActive(value: false);
		}
		bottomObj?.SetActive(value: false);
		lastStatus = false;
		Engine.Page.OnEndText.RemoveListener(SkipFade);
	}

	public virtual void OnReset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}

	public void SwitchAutoAni(bool isAuto)
	{
		if (!(null == autoAniHandler))
		{
			if (isAuto)
			{
				autoAniHandler.SetBool("Auto", value: true);
			}
			else
			{
				autoAniHandler.SetBool("Auto", value: false);
			}
		}
	}

	public virtual void OnChangeCurrent(bool isCurrent)
	{
		IsCurrent = isCurrent;
	}

	public virtual void OnChangeActive(bool isActive, bool needHideDefaultTop = false)
	{
		if (!gameObject.name.Equals(AdvMessageWindowManager.defaultWindowName))
		{
			gameObject.SetActive(isActive);
		}
		else if (needHideDefaultTop)
		{
			rootChildren.SetActive(value: false);
		}
		if (!isActive)
		{
			Clear();
		}
		else
		{
			rootChildren.SetActive(value: true);
			bottomObj?.SetActive(value: true);
			Engine.Page.OnEndText.AddListener(SkipFade);
		}
		if (NCLIFGJMABN.HMPIAHGAOHN() && iconBrPage != null)
		{
			iconBrPage.transform.localScale = Vector3.zero;
		}
	}

	public virtual void FadeOut(Action callback)
	{
		_003C_003Ec__DisplayClass44_0 obj = new _003C_003Ec__DisplayClass44_0();
		obj.callback = callback;
		if (UiFadeOutHelper.gameObject.activeInHierarchy)
		{
			_003C_003Ec__DisplayClass44_1 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass44_1();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = obj;
			CS_0024_003C_003E8__locals6.canvasGroup = UiFadeOutHelper.gameObject.GetComponent<CanvasGroup>();
			if ((bool)CS_0024_003C_003E8__locals6.canvasGroup)
			{
				CS_0024_003C_003E8__locals6.canvasGroup.blocksRaycasts = false;
			}
			UiFadeOutHelper.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
			{
				CS_0024_003C_003E8__locals6.canvasGroup.blocksRaycasts = true;
				CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.callback?.Invoke();
			});
		}
		else
		{
			obj.callback?.Invoke();
		}
	}

	public virtual void OnTextChanged(AdvMessageWindow window, float textFadeTime = 0f)
	{
		if ((bool)text)
		{
			text.text = "";
			if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
			{
				text.text = window.Text.OriginalText.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName()).Replace("|", "\n");
			}
			else
			{
				text.text = window.Text.OriginalText.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE).Replace("|", "\n");
			}
			if (fade == null)
			{
				fade = text.gameObject.GetComponent<UguiTextFade>();
			}
			if (fade != null)
			{
				fade.Init(engine.Config.GetTimeSendChar(read: false));
			}
			text.LengthOfView = window.TextLength;
		}
		if ((bool)nameText)
		{
			nameText.text = "";
			if (window.NameText == "###")
			{
				if ((bool)nameMask)
				{
					nameMask.SetActive(value: true);
				}
			}
			else if (window.NameText == AdvEngine.NameStrForReplace)
			{
				if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
				{
					nameText.text = window.NameText.Replace(AdvEngine.NameStrForReplace, Singleton<AccountNetCmdHandler>.Instance.GetName());
				}
				else
				{
					nameText.text = window.NameText.Replace(AdvEngine.NameStrForReplace, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE);
				}
				if ((bool)nameMask)
				{
					nameMask.SetActive(value: false);
				}
			}
			else
			{
				nameText.text = window.NameText;
				if ((bool)nameMask)
				{
					nameMask.SetActive(value: false);
				}
			}
		}
		ReadColorMode readColorMode = this.readColorMode;
		if (readColorMode != ReadColorMode.None && readColorMode == ReadColorMode.Change)
		{
			text.color = (Engine.Page.CheckReadPage() ? readColor : defaultTextColor);
			if ((bool)nameText)
			{
				nameText.color = (Engine.Page.CheckReadPage() ? readColor : defaultNameTextColor);
			}
		}
		LinkIcon();
	}

	public virtual void Pause()
	{
		if (fade != null)
		{
			fade.Pause = true;
		}
		if (GamepadInput != null)
		{
			GamepadInput.ShowButtons(show: false);
		}
	}

	public virtual void Resume()
	{
		if (fade != null)
		{
			fade.Pause = false;
		}
		if (GamepadInput != null)
		{
			GamepadInput.ShowButtons(show: true);
		}
	}

	protected virtual void Awake()
	{
		if (!rootChildren.activeSelf)
		{
			rootChildren.SetActive(value: true);
			rootChildren.SetActive(value: false);
		}
		if (gameObject.name.Equals(AdvMessageWindowManager.defaultWindowName))
		{
			bottomObj = rootChildren.transform.Find("GrpBottom").gameObject;
		}
		rootCanvasGroup = rootChildren.GetComponent<CanvasGroup>();
	}

	private bool IsDefault()
	{
		return gameObject.name.Equals(AdvMessageWindowManager.defaultWindowName);
	}

	protected virtual void SkipFade(AdvPage page)
	{
		if (fade == null)
		{
			fade = text.gameObject.GetComponent<UguiTextFade>();
		}
		if (fade != null && page.IsInputSendMessage())
		{
			fade.Skip();
		}
	}

	protected virtual void LateUpdate()
	{
		if (Engine.UiManager.Status == AdvUiManager.UiStatus.Default)
		{
			if (IsDefault())
			{
				bool flag = Engine.MessageWindowManager.CurrentWindow?.MessageWindow?.NeedHideDefaultTop ?? false;
				rootChildren.SetActive(Engine.UiManager.IsShowingMessageWindow && !flag);
			}
			else
			{
				rootChildren.SetActive(Engine.UiManager.IsShowingMessageWindow);
			}
			if (!lastStatus && Engine.UiManager.IsShowingMessageWindow && (gameObject.name.Equals(AdvMessageWindowManager.defaultWindowName) || gameObject.name.Equals(AdvMessageWindowManager.narratorWindowName)) && rootCanvasGroup != null)
			{
				rootCanvasGroup.alpha = 0f;
			}
			if (gameObject.name.Equals(AdvMessageWindowManager.defaultWindowName))
			{
				if (!lastStatus && Engine.UiManager.IsShowingMessageWindow)
				{
					AdvEngineController.IMEHFOJFKKB.BOMPOBOAJCD();
				}
				bottomObj.SetActive(IsCurrent && Engine.UiManager.IsShowingMessageWindow);
			}
		}
		lastStatus = Engine.UiManager.IsShowingMessageWindow;
		UpdateCurrent();
	}

	protected virtual void UpdateCurrent()
	{
		if (IsCurrent && Engine.UiManager.Status == AdvUiManager.UiStatus.Default)
		{
			if (Engine.UiManager.IsShowingMessageWindow)
			{
				text.LengthOfView = Engine.Page.CurrentTextLength;
			}
			LinkIcon();
		}
	}

	protected virtual void LinkIcon()
	{
		if (iconWaitInput == null)
		{
			LinkIconSub(iconBrPage, !Engine.Page.IsSendChar);
			return;
		}
		LinkIconSub(iconWaitInput, Engine.Page.IsWaitInputInPage);
		LinkIconSub(iconBrPage, !Engine.Page.IsSendChar);
	}

	protected virtual void LinkIconSub(GameObject icon, bool isActive)
	{
		if (icon == null)
		{
			return;
		}
		if (!Engine.UiManager.IsShowingMessageWindow)
		{
			icon.SetActive(value: false);
			return;
		}
		icon.SetActive((!Engine.Config.IsAutoBrPage & isActive) && !Engine.MessageWindowManager.ClickDisabled);
		if (isLinkPositionIconBrPage)
		{
			icon.transform.localPosition = text.CurrentEndPosition;
		}
	}

	public virtual void OnTapCloseWindow()
	{
		StartCoroutine(DelayHideWindow());
	}

	[IteratorStateMachine(typeof(_003CDelayHideWindow_003Ed__56))]
	private IEnumerator DelayHideWindow()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CDelayHideWindow_003Ed__56(0)
		{
			_003C_003E4__this = this
		};
	}

	public virtual void OnTapBackLog()
	{
		Engine.UiManager.Status = AdvUiManager.UiStatus.Backlog;
	}

	public virtual void OnTapAllSkip()
	{
		Engine.UiManager.Status = AdvUiManager.UiStatus.AllSkip;
	}

	public virtual string StartCheckCaracterCount()
	{
		if (text == null)
		{
			return "";
		}
		return text.text;
	}

	public virtual bool TryCheckCaracterCount(string text, out int count, out string errorString)
	{
		return this.text.TextGenerator.EditorCheckRect(text, out count, out errorString);
	}

	public virtual void EndCheckCaracterCount(string text)
	{
		if (!(this.text == null))
		{
			this.text.text = text;
		}
	}

	[SpecialName]
	GameObject IAdvMessageWindow.get_gameObject()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	GameObject IAdvMessageWindowCaracterCountChecker.get_gameObject()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
