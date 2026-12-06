using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace Utage;

[RequireComponent(typeof(CanvasGroup))]
public abstract class UguiView : MonoBehaviour
{
	public enum Status
	{
		None,
		Opening,
		Opened,
		Closing,
		Closed
	}

	[CompilerGenerated]
	private sealed class _003CCoOpening_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UguiView _003C_003E4__this;

		private ITransition[] _003Ctransitions_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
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
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public _003CCoOpening_003Ed__22(int _003C_003E1__state)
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
			UguiView uguiView = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003Ctransitions_003E5__2 = uguiView.gameObject.GetComponents<ITransition>();
				ITransition[] array = _003Ctransitions_003E5__2;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Open();
				}
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!Array.TrueForAll(_003Ctransitions_003E5__2, (ITransition item) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 7;
				/*Error near IL_0004: Invalid branch target*/;
			}))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			uguiView.RestoreCanvasGroupInput();
			uguiView.status = Status.Opened;
			uguiView.gameObject.SendMessage("OnEndOpen", SendMessageOptions.DontRequireReceiver);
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

	[CompilerGenerated]
	private sealed class _003CCoClosing_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UguiView _003C_003E4__this;

		private ITransition[] _003Ctransitions_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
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
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public _003CCoClosing_003Ed__24(int _003C_003E1__state)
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
			UguiView uguiView = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				uguiView.status = Status.Closing;
				uguiView.StoreAndChangeCanvasGroupInput(isActive: true);
				_003Ctransitions_003E5__2 = uguiView.gameObject.GetComponents<ITransition>();
				ITransition[] array = _003Ctransitions_003E5__2;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Close();
				}
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!Array.TrueForAll(_003Ctransitions_003E5__2, (ITransition item) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 7;
				/*Error near IL_0004: Invalid branch target*/;
			}))
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			uguiView.RestoreCanvasGroupInput();
			uguiView.EndClose();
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
	protected UguiView prevView;

	[SerializeField]
	protected AudioClip bgm;

	[SerializeField]
	private float introTime;

	[SerializeField]
	private bool isStopBgmIfNoneBgm;

	public UnityEvent onOpen;

	public UnityEvent onClose;

	[NonSerialized]
	private CanvasGroup canvasGroup;

	protected Status status;

	protected bool storedCanvasGroupInteractable;

	protected bool storedCanvasGroupBlocksRaycasts;

	protected bool isStoredCanvasGroupInfo;

	public AudioClip Bgm
	{
		get
		{
			return bgm;
		}
		set
		{
			bgm = value;
		}
	}

	public float IntroTime
	{
		get
		{
			return introTime;
		}
		set
		{
			introTime = value;
		}
	}

	public bool IsStopBgmIfNoneBgm
	{
		get
		{
			return isStopBgmIfNoneBgm;
		}
		set
		{
			isStopBgmIfNoneBgm = value;
		}
	}

	public CanvasGroup CanvasGroup => LHNGKALMHLN.MCJFCCOOKJM(this, ref canvasGroup);

	public virtual void Open()
	{
		Open(prevView);
	}

	public virtual void Open(UguiView prevView)
	{
		if (status == Status.Closing)
		{
			CancelClosing();
		}
		status = Status.Opening;
		this.prevView = prevView;
		gameObject.SetActive(value: true);
		ChangeBgm();
		gameObject.SendMessage("EBEDBEBLEND", SendMessageOptions.DontRequireReceiver);
		onOpen.Invoke();
		StartCoroutine(CoOpening());
	}

	[IteratorStateMachine(typeof(_003CCoOpening_003Ed__22))]
	protected virtual IEnumerator CoOpening()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoOpening_003Ed__22(0)
		{
			_003C_003E4__this = this
		};
	}

	public virtual void Close()
	{
		if (gameObject.activeSelf)
		{
			gameObject.SendMessage("OnBeginClose", SendMessageOptions.DontRequireReceiver);
			StartCoroutine(CoClosing());
		}
	}

	[IteratorStateMachine(typeof(_003CCoClosing_003Ed__24))]
	protected virtual IEnumerator CoClosing()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoClosing_003Ed__24(0)
		{
			_003C_003E4__this = this
		};
	}

	protected virtual void CancelClosing()
	{
		ITransition[] components = gameObject.GetComponents<ITransition>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].CancelClosing();
		}
		RestoreCanvasGroupInput();
		EndClose();
	}

	protected virtual void EndClose()
	{
		gameObject.SendMessage("FALCDMCOLAO", SendMessageOptions.DontRequireReceiver);
		onClose.Invoke();
		gameObject.SetActive(value: false);
		status = Status.Closed;
	}

	protected void StoreAndChangeCanvasGroupInput(bool isActive)
	{
		storedCanvasGroupInteractable = CanvasGroup.interactable;
		storedCanvasGroupBlocksRaycasts = CanvasGroup.blocksRaycasts;
		CanvasGroup.interactable = false;
		CanvasGroup.blocksRaycasts = false;
		isStoredCanvasGroupInfo = true;
	}

	protected void RestoreCanvasGroupInput()
	{
		if (isStoredCanvasGroupInfo)
		{
			CanvasGroup.interactable = storedCanvasGroupInteractable;
			CanvasGroup.blocksRaycasts = storedCanvasGroupBlocksRaycasts;
			isStoredCanvasGroupInfo = false;
		}
	}

	public virtual void ToggleOpen(bool isOpen)
	{
		if (isOpen)
		{
			Open();
		}
		else
		{
			Close();
		}
	}

	public virtual void Back()
	{
		Close();
		if (null != prevView)
		{
			prevView.Open(prevView.prevView);
		}
	}

	public virtual void OnTapBack()
	{
		Back();
	}

	protected virtual void ChangeBgm()
	{
		if ((bool)Bgm)
		{
			if ((bool)SoundManager.GetInstance())
			{
				if (IntroTime > 0f)
				{
					SoundManager.GetInstance().PlayBgm(bgm, IntroTime);
				}
				else
				{
					SoundManager.GetInstance().PlayBgm(bgm, isLoop: true);
				}
			}
		}
		else if (IsStopBgmIfNoneBgm && (bool)SoundManager.GetInstance())
		{
			SoundManager.GetInstance().StopBgm();
		}
	}

	protected UguiView()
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
