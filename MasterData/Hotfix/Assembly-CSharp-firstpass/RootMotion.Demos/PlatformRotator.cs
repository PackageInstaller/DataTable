using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Demos;

public class PlatformRotator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class AKPMLPIBGFP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlatformRotator _003C_003E4__this;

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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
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
		public AKPMLPIBGFP(int _003C_003E1__state)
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
			PlatformRotator platformRotator = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				_003C_003E1__state = -1;
			}
			float angle = UnityEngine.Random.Range(0f - platformRotator.maxAngle, platformRotator.maxAngle);
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			platformRotator.AELNFPKJPCK = Quaternion.AngleAxis(angle, onUnitSphere) * platformRotator.ENFLKLCIGHE;
			_003C_003E2__current = new WaitForSeconds(platformRotator.switchRotationTime + UnityEngine.Random.value * platformRotator.random);
			_003C_003E1__state = 1;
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

	public float maxAngle = 70f;

	public float switchRotationTime = 0.5f;

	public float random = 0.5f;

	public float rotationSpeed = 50f;

	public Vector3 movePosition;

	public float moveSpeed = 5f;

	public int characterLayer;

	private Quaternion ENFLKLCIGHE;

	private Quaternion AELNFPKJPCK;

	private Vector3 AIKBEILBMJH;

	private Vector3 BIMLBBMNGDF;

	private Rigidbody JEOBKKJDPFE;

	private void Start()
	{
		ENFLKLCIGHE = transform.rotation;
		AIKBEILBMJH = transform.position + movePosition;
		JEOBKKJDPFE = GetComponent<Rigidbody>();
		StartCoroutine(NNGAEAADPPH());
	}

	private void OnCollisionExit(Collision BMALJDGNHOM)
	{
		if (BMALJDGNHOM.gameObject.layer == characterLayer)
		{
			CharacterThirdPerson component = BMALJDGNHOM.gameObject.GetComponent<CharacterThirdPerson>();
			if (!(component == null))
			{
				component.smoothPhysics = true;
			}
		}
	}

	[IteratorStateMachine(typeof(AKPMLPIBGFP))]
	private IEnumerator NNGAEAADPPH()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AKPMLPIBGFP(0)
		{
			_003C_003E4__this = this
		};
	}

	private void OnCollisionEnter(Collision BMALJDGNHOM)
	{
		if (BMALJDGNHOM.gameObject.layer == characterLayer)
		{
			CharacterThirdPerson component = BMALJDGNHOM.gameObject.GetComponent<CharacterThirdPerson>();
			if (!(component == null) && component.smoothPhysics)
			{
				component.smoothPhysics = false;
			}
		}
	}

	private void FixedUpdate()
	{
		JEOBKKJDPFE.MovePosition(Vector3.SmoothDamp(JEOBKKJDPFE.position, AIKBEILBMJH, ref BIMLBBMNGDF, 1f, moveSpeed));
		if (Vector3.Distance(GetComponent<Rigidbody>().position, AIKBEILBMJH) < 0.1f)
		{
			movePosition = -movePosition;
			AIKBEILBMJH += movePosition;
		}
		JEOBKKJDPFE.MoveRotation(Quaternion.RotateTowards(JEOBKKJDPFE.rotation, AELNFPKJPCK, rotationSpeed * Time.deltaTime));
	}
}
