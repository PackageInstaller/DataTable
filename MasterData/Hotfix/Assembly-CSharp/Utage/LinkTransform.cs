using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Effect/LinkTransform")]
public class LinkTransform : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoUpdate_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LinkTransform _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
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
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoUpdate_003Ed__13(int _003C_003E1__state)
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
			LinkTransform linkTransform = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_0029;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0082;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0029;
				}
				IL_0029:
				if (!linkTransform.target.gameObject.activeSelf)
				{
					break;
				}
				if (!linkTransform.isInit && linkTransform.target.gameObject.activeSelf)
				{
					if (linkTransform.target as RectTransform != null)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_0082;
				}
				goto IL_0088;
				IL_0082:
				linkTransform.Init();
				goto IL_0088;
				IL_0088:
				if (linkTransform.target.transform.hasChanged)
				{
					linkTransform.CachedTransform.position = linkTransform.startPosition + (linkTransform.target.position - linkTransform.targetPosition);
					linkTransform.CachedTransform.localScale = linkTransform.startScale + (linkTransform.target.localScale - linkTransform.targetScale);
					linkTransform.CachedTransform.eulerAngles = linkTransform.startEuler + (linkTransform.target.eulerAngles - linkTransform.targetEuler);
				}
				break;
			}
			_003C_003E2__current = null;
			_003C_003E1__state = 2;
			return true;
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

	public Transform target;

	private bool isInit;

	private Vector3 targetPosition;

	private Vector3 targetScale;

	private Vector3 targetEuler;

	private Vector3 startPosition;

	private Vector3 startScale;

	private Vector3 startEuler;

	private Transform cachedTransform;

	private Transform CachedTransform
	{
		get
		{
			if (null == cachedTransform)
			{
				cachedTransform = transform;
			}
			return cachedTransform;
		}
	}

	private void Start()
	{
		StartCoroutine(CoUpdate());
	}

	private void Init()
	{
		targetPosition = target.position;
		targetScale = target.localScale;
		targetEuler = target.eulerAngles;
		startPosition = CachedTransform.position;
		startScale = CachedTransform.localScale;
		startEuler = CachedTransform.eulerAngles;
		isInit = true;
	}

	[IteratorStateMachine(typeof(_003CCoUpdate_003Ed__13))]
	private IEnumerator CoUpdate()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoUpdate_003Ed__13(0)
		{
			_003C_003E4__this = this
		};
	}

	public LinkTransform()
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
