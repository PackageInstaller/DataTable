using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicLoader")]
public class AdvGraphicLoader : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoLoadWait_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvGraphicLoader _003C_003E4__this;

		public Action onComplete;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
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
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoLoadWait_003Ed__5(int _003C_003E1__state)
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
			AdvGraphicLoader advGraphicLoader = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (advGraphicLoader.IsLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			advGraphicLoader.OnComplete.Invoke();
			if (onComplete != null)
			{
				onComplete();
			}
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

	public UnityEvent OnComplete = new UnityEvent();

	private AdvGraphicInfo graphic;

	public bool IsLoading
	{
		get
		{
			if (graphic == null)
			{
				return false;
			}
			return !graphic.File.IsLoadEnd;
		}
	}

	public void LoadGraphic(AdvGraphicInfo graphic, Action onComplete)
	{
		Unload();
		this.graphic = graphic;
		AssetFileManager.Load(graphic.File, this);
		StartCoroutine(CoLoadWait(onComplete));
	}

	[IteratorStateMachine(typeof(_003CCoLoadWait_003Ed__5))]
	private IEnumerator CoLoadWait(Action onComplete)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoLoadWait_003Ed__5(0)
		{
			_003C_003E4__this = this,
			onComplete = onComplete
		};
	}

	public void Unload()
	{
		if (graphic != null)
		{
			graphic.File.Unuse(this);
			graphic = null;
		}
	}

	private void OnDestroy()
	{
		Unload();
	}
}
