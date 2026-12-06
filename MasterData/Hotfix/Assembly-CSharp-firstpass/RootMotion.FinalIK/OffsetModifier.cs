using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public abstract class OffsetModifier : MonoBehaviour
{
	[Serializable]
	public class OffsetLimits
	{
		[Tooltip("The effector type (this is just an enum)")]
		public FullBodyBipedEffector effector;

		[Tooltip("Spring force, if zero then this is a hard limit, if not, offset can exceed the limit.")]
		public float spring;

		[Tooltip("Which axes to limit the offset on?")]
		public bool x;

		[Tooltip("Which axes to limit the offset on?")]
		public bool y;

		[Tooltip("Which axes to limit the offset on?")]
		public bool z;

		[Tooltip("The limits")]
		public float minX;

		[Tooltip("The limits")]
		public float maxX;

		[Tooltip("The limits")]
		public float minY;

		[Tooltip("The limits")]
		public float maxY;

		[Tooltip("The limits")]
		public float minZ;

		[Tooltip("The limits")]
		public float maxZ;

		public OffsetLimits()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		private float NDKINCGAECE(float IMBDBDFDNLH, float ADMFKLMEHJJ, bool AGNFICODDFM)
		{
			float num = IMBDBDFDNLH - ADMFKLMEHJJ;
			float num2 = num * spring;
			if (AGNFICODDFM)
			{
				return IMBDBDFDNLH + Mathf.Clamp(0f - num2, 0f, 0f - num);
			}
			return IMBDBDFDNLH - Mathf.Clamp(num2, 0f, num);
		}

		private float ADPIDKKKNAN(float IMBDBDFDNLH, float AHODKMPDNEP, float HIDMHKCBMGC)
		{
			if (IMBDBDFDNLH > AHODKMPDNEP && IMBDBDFDNLH < HIDMHKCBMGC)
			{
				return IMBDBDFDNLH;
			}
			if (IMBDBDFDNLH < AHODKMPDNEP)
			{
				return NDKINCGAECE(IMBDBDFDNLH, AHODKMPDNEP, AGNFICODDFM: true);
			}
			return NDKINCGAECE(IMBDBDFDNLH, HIDMHKCBMGC, AGNFICODDFM: false);
		}

		public void KHHAIAPMDAF(IKEffector ILCDDLDDHCM, Quaternion LAFIAJOKKEL)
		{
			Vector3 vector = Quaternion.Inverse(LAFIAJOKKEL) * ILCDDLDDHCM.positionOffset;
			if (spring <= 0f)
			{
				if (x)
				{
					vector.x = Mathf.Clamp(vector.x, minX, maxX);
				}
				if (y)
				{
					vector.y = Mathf.Clamp(vector.y, minY, maxY);
				}
				if (z)
				{
					vector.z = Mathf.Clamp(vector.z, minZ, maxZ);
				}
			}
			else
			{
				if (x)
				{
					vector.x = ADPIDKKKNAN(vector.x, minX, maxX);
				}
				if (y)
				{
					vector.y = ADPIDKKKNAN(vector.y, minY, maxY);
				}
				if (z)
				{
					vector.z = ADPIDKKKNAN(vector.z, minZ, maxZ);
				}
			}
			ILCDDLDDHCM.positionOffset = LAFIAJOKKEL * vector;
		}
	}

	[CompilerGenerated]
	private sealed class DDPGGBLBFEF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OffsetModifier _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
				if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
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
				/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
				if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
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
		public DDPGGBLBFEF(int _003C_003E1__state)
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
			OffsetModifier offsetModifier = _003C_003E4__this;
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
			if (offsetModifier.ik == null)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			IKSolverFullBodyBiped solver = offsetModifier.ik.solver;
			solver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(offsetModifier.COIGKNDCLCC));
			offsetModifier.BILAIJGNGMJ = Time.time;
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

	[Tooltip("The master weight")]
	public float weight = 1f;

	[Tooltip("Reference to the FBBIK component")]
	public FullBodyBipedIK ik;

	protected float BILAIJGNGMJ;

	protected float PHLIBECGKMO => Time.time - BILAIJGNGMJ;

	[IteratorStateMachine(typeof(DDPGGBLBFEF))]
	private IEnumerator DIJEBFFMCGA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new DDPGGBLBFEF(0)
		{
			_003C_003E4__this = this
		};
	}

	protected virtual void OnDestroy()
	{
		if (ik != null)
		{
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPreUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPreUpdate, new IKSolver.BAOKIKPBPCC(COIGKNDCLCC));
		}
	}

	protected abstract void KHGICOIJGPG();

	protected void GCGMOBFPCKD(OffsetLimits[] LCJLMKKNLKN)
	{
		foreach (OffsetLimits offsetLimits in LCJLMKKNLKN)
		{
			offsetLimits.KHHAIAPMDAF(ik.solver.MFLOGMKLINF(offsetLimits.effector), transform.rotation);
		}
	}

	private void COIGKNDCLCC()
	{
		if (enabled && !(weight <= 0f) && !(PHLIBECGKMO <= 0f) && !(ik == null))
		{
			weight = Mathf.Clamp(weight, 0f, 1f);
			KHGICOIJGPG();
			BILAIJGNGMJ = Time.time;
		}
	}

	protected virtual void Start()
	{
		StartCoroutine(DIJEBFFMCGA());
	}
}
