using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvUguiBacklogManager")]
public class AdvUguiBacklogManager : MonoBehaviour
{
	public enum BacklogType
	{
		MessageWindow,
		FullScreenText
	}

	[CompilerGenerated]
	private sealed class _003CSetList_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvUguiBacklogManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xE7*/;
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
				_ = ((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: Unknown opcode: 0xE7*/;
			}
		}

		[DebuggerHidden]
		public _003CSetList_003Ed__22(int _003C_003E1__state)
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
			AdvUguiBacklogManager advUguiBacklogManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!advUguiBacklogManager.ListView.gameObject.activeInHierarchy)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			advUguiBacklogManager.ListView.ScrollToBottom();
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

	[SerializeField]
	private BacklogType type;

	[SerializeField]
	protected AdvEngine engine;

	[SerializeField]
	private UguiListView listView;

	[SerializeField]
	private UguiNovelText fullScreenLogText;

	public bool isCloseScrollWheelDown;

	private UIFadeOutHelper m_FadeOutHelper;

	private GrabScreen m_GrabScreen;

	private BacklogType Type => type;

	public UguiListView ListView => listView;

	public UguiNovelText FullScreenLogText => fullScreenLogText;

	protected AdvBacklogManager BacklogManager => engine.BacklogManager;

	public virtual bool IsOpen => gameObject.activeSelf;

	private void Awake()
	{
		m_FadeOutHelper = transform.Find("Root").GetComponent<UIFadeOutHelper>();
		m_GrabScreen = transform.Find("Root").GetComponent<GrabScreen>();
	}

	public virtual void Close()
	{
		if (ListView != null)
		{
			ListView.ClearItems();
		}
		if (FullScreenLogText != null)
		{
			FullScreenLogText.text = "";
		}
		if (!gameObject.activeSelf)
		{
			return;
		}
		m_FadeOutHelper.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
		{
			if (m_GrabScreen != null)
			{
				m_GrabScreen.EGINPECIHKM(MCHCBNJDIDL: false);
			}
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
			engine.SoundManager.ResumeGroups(new string[2] { "Se", "Voice" });
			AdvEngineController.IMEHFOJFKKB.BOMPOBOAJCD();
			iTween.EKELMLFAEFL();
			AdvGraphicObject[] componentsInChildren = engine.GraphicManager.GetComponentsInChildren<AdvGraphicObject>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				foreach (Timer timer in componentsInChildren[i].Timers)
				{
					if (timer.IsDelayWaiting)
					{
						timer.Resume();
					}
				}
			}
		});
	}

	public virtual void Open()
	{
		gameObject.SetActive(value: true);
		BacklogType backlogType = Type;
		if (backlogType != BacklogType.MessageWindow && backlogType == BacklogType.FullScreenText)
		{
			InitialzeAsFullScreenText();
		}
		else
		{
			InitialzeAsMessageWindow();
		}
		engine.SoundManager.PauseGroups(new string[2] { "Se", "Voice" });
		AdvGraphicObject[] componentsInChildren = engine.GraphicManager.GetComponentsInChildren<AdvGraphicObject>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			foreach (Timer timer in componentsInChildren[i].Timers)
			{
				if (timer.IsDelayWaiting)
				{
					timer.PauseOrSkip();
				}
			}
		}
		iTween.FANBMNGPLKC();
		if (!engine.Config.IsSkip && engine.Page.IsSendChar)
		{
			engine.Page.InputSendMessage();
		}
	}

	protected virtual void InitialzeAsMessageWindow()
	{
		if (!engine.Page.IsLastPage)
		{
			ListView.CreateItems(BacklogManager.Backlogs.Count + 1, CallbackCreateItem);
		}
		else
		{
			ListView.CreateItems(BacklogManager.Backlogs.Count, CallbackCreateItem);
		}
		StartCoroutine(SetList());
	}

	[IteratorStateMachine(typeof(_003CSetList_003Ed__22))]
	private IEnumerator SetList()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CSetList_003Ed__22(0)
		{
			_003C_003E4__this = this
		};
	}

	protected virtual void InitialzeAsFullScreenText()
	{
		ListView.CreateItems(BacklogManager.Backlogs.Count, CallbackCreateItem);
	}

	protected virtual void CallbackCreateItem(GameObject go, int index)
	{
		AdvBacklog advBacklog = null;
		if (index >= BacklogManager.Backlogs.Count)
		{
			advBacklog = new AdvBacklog();
			advBacklog.AddData(new AdvBacklog.AdvBacklogDataInPage(". . . . . .  . . . . . .", needAni: true));
		}
		else
		{
			advBacklog = BacklogManager.Backlogs.get_Item(index);
		}
		go.GetComponent<AdvUguiBacklog>().Init(advBacklog);
	}

	public void OnTapBack()
	{
		Back();
	}

	protected virtual void Update()
	{
		if (InputUtil.IsMouseRightButtonDown() || IsInputBottomEndScrollWheelDown() || InputUtil.IsInputKeyboardEscapeDown())
		{
			Back();
		}
	}

	protected virtual void Back()
	{
		Close();
		engine.UiManager.Status = AdvUiManager.UiStatus.Default;
	}

	protected virtual bool IsInputBottomEndScrollWheelDown()
	{
		if (isCloseScrollWheelDown && InputUtil.IsInputScrollWheelDown())
		{
			Scrollbar verticalScrollbar = ListView.ScrollRect.verticalScrollbar;
			if ((bool)verticalScrollbar)
			{
				return verticalScrollbar.value <= 0f;
			}
		}
		return false;
	}

	public AdvUguiBacklogManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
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
