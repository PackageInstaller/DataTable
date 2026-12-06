using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PlanarReflections3;

[RequireComponent(typeof(PlanarReflectionsRenderer))]
public class PlanarReflectionsCtrl : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class JGCEHGBKHNC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlanarReflectionsCtrl _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA9*/;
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
				/*Error near IL_0002: Unknown opcode: 0xA9*/;
			}
		}

		[DebuggerHidden]
		public JGCEHGBKHNC(int _003C_003E1__state)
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
			PlanarReflectionsCtrl planarReflectionsCtrl = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(planarReflectionsCtrl.JBKOHIBGBDA.delayDisableTime);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				planarReflectionsCtrl.PKOCOFNEEPE.SetColor("_ReflectionTint", new Color(0f, 0f, 0f, 0f));
				planarReflectionsCtrl.OLHGPLOGKCM.enabled = false;
				planarReflectionsCtrl.ACALEKHPJHP = null;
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

	private Renderer FEBIAHPNCFP;

	private PlanarReflectionsRenderer OLHGPLOGKCM;

	private float MJFBMGLPJEF;

	private bool AICPIIOMBMJ;

	private Coroutine ACALEKHPJHP;

	private PlanarReflectionsCtrlGlobal JBKOHIBGBDA;

	private Material PKOCOFNEEPE;

	private Color MNHGDGKODGN;

	[IteratorStateMachine(typeof(JGCEHGBKHNC))]
	private IEnumerator AMKOMBPNMBE()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JGCEHGBKHNC(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Update()
	{
		if (!(JBKOHIBGBDA == null) && Time.time - MJFBMGLPJEF >= JBKOHIBGBDA.checkInterval && AICPIIOMBMJ)
		{
			DLNKBDGHBIB();
			MJFBMGLPJEF = Time.time;
			AICPIIOMBMJ = false;
		}
	}

	private void Start()
	{
		OLHGPLOGKCM = GetComponent<PlanarReflectionsRenderer>();
		JBKOHIBGBDA = UnityEngine.Object.FindObjectOfType<PlanarReflectionsCtrlGlobal>();
		FEBIAHPNCFP = GetComponent<Renderer>();
		if ((bool)FEBIAHPNCFP)
		{
			PKOCOFNEEPE = FEBIAHPNCFP.material;
			MNHGDGKODGN = PKOCOFNEEPE.GetColor("_ReflectionTint");
			PKOCOFNEEPE.SetColor("_ReflectionTint", new Color(0f, 0f, 0f, 0f));
		}
	}

	private void OnWillRenderObject()
	{
		AICPIIOMBMJ = true;
	}

	private static Plane[] CJNDOFFJELF(Camera NBKOHMKKJII, float GLPEOFOHDGG)
	{
		float nearClipPlane = NBKOHMKKJII.nearClipPlane;
		float aspect = NBKOHMKKJII.aspect;
		float fieldOfView = NBKOHMKKJII.fieldOfView;
		Matrix4x4 worldToCameraMatrix = NBKOHMKKJII.worldToCameraMatrix;
		return GeometryUtility.CalculateFrustumPlanes(Matrix4x4.Perspective(fieldOfView, aspect, nearClipPlane, GLPEOFOHDGG) * worldToCameraMatrix);
	}

	private void DLNKBDGHBIB()
	{
		if (OLHGPLOGKCM == null)
		{
			OLHGPLOGKCM = GetComponent<PlanarReflectionsRenderer>();
		}
		if (OLHGPLOGKCM == null || Camera.main == null || FEBIAHPNCFP == null || PKOCOFNEEPE == null)
		{
			return;
		}
		Bounds bounds = FEBIAHPNCFP.bounds;
		bounds.size = new Vector3(bounds.size.x, bounds.size.y + 100f, bounds.size.z);
		if (bounds.Contains(Camera.main.transform.position))
		{
			OLHGPLOGKCM.OOHBLBIMLHK.targetFramerate = JBKOHIBGBDA.focusFramerate;
			PKOCOFNEEPE.SetColor("_ReflectionTint", MNHGDGKODGN);
			if (ACALEKHPJHP != null)
			{
				StopCoroutine(ACALEKHPJHP);
				ACALEKHPJHP = null;
			}
			OLHGPLOGKCM.enabled = true;
		}
		else if (GeometryUtility.TestPlanesAABB(CJNDOFFJELF(Camera.main, JBKOHIBGBDA.far), FEBIAHPNCFP.bounds))
		{
			float t = Mathf.Clamp01(bounds.SqrDistance(Camera.main.transform.position) / (JBKOHIBGBDA.far * JBKOHIBGBDA.far));
			float num = Mathf.Lerp(JBKOHIBGBDA.focusFramerate, JBKOHIBGBDA.outOfFocusFramerate, t);
			OLHGPLOGKCM.OOHBLBIMLHK.targetFramerate = (int)num;
			float a = Mathf.Lerp(MNHGDGKODGN.a, 0f, t);
			PKOCOFNEEPE.SetColor("_ReflectionTint", new Color(MNHGDGKODGN.r, MNHGDGKODGN.g, MNHGDGKODGN.b, a));
			if (ACALEKHPJHP != null)
			{
				StopCoroutine(ACALEKHPJHP);
				ACALEKHPJHP = null;
			}
			OLHGPLOGKCM.enabled = true;
		}
		else
		{
			OLHGPLOGKCM.OOHBLBIMLHK.targetFramerate = JBKOHIBGBDA.outOfFocusFramerate;
			if (OLHGPLOGKCM.enabled && ACALEKHPJHP == null)
			{
				ACALEKHPJHP = StartCoroutine(AMKOMBPNMBE());
			}
		}
	}
}
