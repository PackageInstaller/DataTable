using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class ResetInteractionObject : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class LDNMLCEHPNL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float resetTime;

		public ResetInteractionObject _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public LDNMLCEHPNL(int _003C_003E1__state)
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
			ResetInteractionObject resetInteractionObject = _003C_003E4__this;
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
			if (Time.time < resetTime)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			Poser component = resetInteractionObject.transform.parent.GetComponent<Poser>();
			if (component != null)
			{
				component.poseRoot = null;
				component.weight = 0f;
			}
			resetInteractionObject.transform.parent = resetInteractionObject.BCDPINDKJNF;
			resetInteractionObject.transform.position = resetInteractionObject.NBBJGIPKCJN;
			resetInteractionObject.transform.rotation = resetInteractionObject.ENFLKLCIGHE;
			if (resetInteractionObject.JEOBKKJDPFE != null)
			{
				resetInteractionObject.JEOBKKJDPFE.isKinematic = false;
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
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public float resetDelay = 1f;

	private Vector3 NBBJGIPKCJN;

	private Quaternion ENFLKLCIGHE;

	private Transform BCDPINDKJNF;

	private Rigidbody JEOBKKJDPFE;

	[IteratorStateMachine(typeof(LDNMLCEHPNL))]
	private IEnumerator GJKLPCDDBHB(float AGPKINONLLJ)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LDNMLCEHPNL(0)
		{
			_003C_003E4__this = this,
			resetTime = AGPKINONLLJ
		};
	}

	private void OPHMNNCJPMH(Transform GIANBBJADPH)
	{
		StopAllCoroutines();
		StartCoroutine(GJKLPCDDBHB(Time.time + resetDelay));
	}

	private void Start()
	{
		NBBJGIPKCJN = transform.position;
		ENFLKLCIGHE = transform.rotation;
		BCDPINDKJNF = transform.parent;
		JEOBKKJDPFE = GetComponent<Rigidbody>();
	}
}
