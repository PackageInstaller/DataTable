using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Framework.Expression;
using Live2D.Cubism.Framework.MouthMovement;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Live2D/LipSynch")]
[RequireComponent(typeof(CubismMouthController), typeof(CubismAudioMouthInput), typeof(CubismAutoMouthInput))]
public class Live2DLipSynch : LipSynchBase
{
	[CompilerGenerated]
	private sealed class _003CAfterStop_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Live2DLipSynch _003C_003E4__this;

		public float endValue;

		public float endTime;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/))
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
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CAfterStop_003Ed__22(int _003C_003E1__state)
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
			Live2DLipSynch live2DLipSynch = _003C_003E4__this;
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
			if (live2DLipSynch.eclipsedTime < endTime)
			{
				live2DLipSynch.Controller.MouthOpening = endValue * live2DLipSynch.eclipsedTime / endTime;
				live2DLipSynch.eclipsedTime += Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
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

	public float timeAfterStop = 0.2f;

	private CubismMouthController controller;

	private CubismAudioMouthInput _audio;

	private CubismAutoMouthInput auto;

	private CubismExpressionController expression;

	private float lastMouthOpen;

	private Coroutine coroutine;

	private float eclipsedTime;

	private CubismMouthController Controller => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref controller);

	public CubismAudioMouthInput Audio => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref _audio);

	private CubismAutoMouthInput Auto => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref auto);

	private CubismExpressionController Expression => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref expression);

	private void Awake()
	{
		Controller.enabled = false;
		Audio.enabled = false;
		Auto.enabled = false;
	}

	protected override void OnStartLipSync()
	{
		StopAllCoroutines();
		Controller.enabled = true;
		LipSynchMode lipSynchMode = LipSynchMode;
		if (lipSynchMode == LipSynchMode.Voice)
		{
			Audio.enabled = true;
			Auto.enabled = false;
		}
		else
		{
			Audio.enabled = false;
			Auto.enabled = true;
		}
		RefreshLastMouthOpen();
	}

	public void RefreshLastMouthOpen()
	{
		if (Expression.CurrentExpressionIndex > -1 && Expression.ExpressionsList != null && Expression.CurrentExpressionIndex < Expression.ExpressionsList.CubismExpressionObjects.Length)
		{
			IEnumerable<CubismExpressionData.SerializableExpressionParameter> source = Expression.ExpressionsList.CubismExpressionObjects[Expression.CurrentExpressionIndex].Parameters.Where((CubismExpressionData.SerializableExpressionParameter p) => p.Id == "ParamMouthOpenY");
			if (source.Any())
			{
				lastMouthOpen = source.FirstOrDefault().Value;
			}
			else
			{
				lastMouthOpen = 0f;
			}
		}
		else
		{
			lastMouthOpen = 0f;
		}
	}

	protected override bool CheckVoiceLipSync()
	{
		//IL_001b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
		if ((int)/*Error near IL_001d: Stack underflow*/ == 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0020: Stack underflow*/;
		/*Error near IL_0020: Unknown opcode: 0xEA*/;
	}

	protected override void OnUpdateLipSync()
	{
		if (CheckVoiceLipSync() && Audio.PGKEDIPBHFK != AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.AOJBGEFOJKO)
		{
			Audio.PGKEDIPBHFK = AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.AOJBGEFOJKO;
		}
	}

	protected override void OnStopLipSync()
	{
		eclipsedTime = 0f;
		StartCoroutine(AfterStop(timeAfterStop, lastMouthOpen));
		Audio.enabled = false;
		Auto.enabled = false;
	}

	[IteratorStateMachine(typeof(_003CAfterStop_003Ed__22))]
	private IEnumerator AfterStop(float endTime, float endValue)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CAfterStop_003Ed__22(0)
		{
			_003C_003E4__this = this,
			endTime = endTime,
			endValue = endValue
		};
	}
}
