using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CJLAHOAIJGA : global::OPNHILNJIEI<MEHFDNDEDCA>
{
	[CompilerGenerated]
	private sealed class EBMKPNBAPBN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CJLAHOAIJGA _003C_003E4__this;

		public int safeCount;

		public string stateName;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF6*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF6*/;
			}
		}

		[DebuggerHidden]
		public EBMKPNBAPBN(int _003C_003E1__state)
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
			CJLAHOAIJGA cJLAHOAIJGA = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				cJLAHOAIJGA.OGAHJJLDFAI.NHPOFICHDFB(null);
				cJLAHOAIJGA.OGAHJJLDFAI.JILALONNJLE.PPLFOJFOEFD.CIAEDPEJOJI("Reset");
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!cJLAHOAIJGA.LFPPIPOANDF.MJHNAKGINED(stateName) && safeCount > 0)
			{
				safeCount--;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (safeCount <= 0)
			{
				UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> 预期进入{stateName}动画，容错跳过动画结束等待 当前信息 {cJLAHOAIJGA.LFPPIPOANDF}", cJLAHOAIJGA.JOPHHGNACBO.JLJJLHALGAD);
			}
			cJLAHOAIJGA.MHIOJJOMPLN();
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

	protected override void CPBMNOHGBKN()
	{
	}

	protected override void HEDCNIKFCDC()
	{
		if (OGAHJJLDFAI.HCNPPNMBPCP == HHICNJACKJF.kStand)
		{
			MHIOJJOMPLN();
		}
		else
		{
			IKHAPCFFJFC(LNADNLCCDCB(EGKLCIMIGDP.NCKJMBBKBOL.Idle.ToString(), 200), ABNJEPNAJDH: true);
		}
	}

	[IteratorStateMachine(typeof(EBMKPNBAPBN))]
	private IEnumerator LNADNLCCDCB(string BJJOMCGHLOM, int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EBMKPNBAPBN(0)
		{
			_003C_003E4__this = this,
			stateName = BJJOMCGHLOM,
			safeCount = CNIFMIEAJAD
		};
	}
}
