using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ELLKCALJLCB : global::OPNHILNJIEI<PLGIFNLGEFO>
{
	[CompilerGenerated]
	private sealed class NJGFCDLLHOI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ELLKCALJLCB _003C_003E4__this;

		public int safeCount;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBE*/;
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
				/*Error near IL_0002: Unknown opcode: 0xBE*/;
			}
		}

		[DebuggerHidden]
		public NJGFCDLLHOI(int _003C_003E1__state)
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
			ELLKCALJLCB eLLKCALJLCB = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				eLLKCALJLCB.LFPPIPOANDF.CIAEDPEJOJI(eLLKCALJLCB.GFKBKBMMPCO.DGCFBCBINGI);
				goto IL_00cf;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00cf;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_01fe;
				}
				IL_00cf:
				if (!eLLKCALJLCB.LFPPIPOANDF.MJHNAKGINED(eLLKCALJLCB.GFKBKBMMPCO.NECIDELINBC) && --safeCount > 0)
				{
					if (eLLKCALJLCB.LFPPIPOANDF.OIGOFJGGCIM() && eLLKCALJLCB.GFKBKBMMPCO.FMCEBPEEMEE && eLLKCALJLCB.GFKBKBMMPCO.BCAIJOKJOAN == BCAIJOKJOAN.kStand && eLLKCALJLCB.LFPPIPOANDF.DJPCDDEDMMM().IsName(eLLKCALJLCB.GFKBKBMMPCO.NECIDELINBC))
					{
						AnimatorTransitionInfo animatorTransitionInfo = eLLKCALJLCB.LFPPIPOANDF.BANHLIMPBEM();
						eLLKCALJLCB.JOPHHGNACBO.ACPDBHOHOEF?.FMIFFBLGHPL(animatorTransitionInfo.normalizedTime);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {eLLKCALJLCB.GFKBKBMMPCO.NECIDELINBC}动画出现预期外错误，容错跳过动画结束等待 当前信息 {eLLKCALJLCB.LFPPIPOANDF}", eLLKCALJLCB.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				if (eLLKCALJLCB.GFKBKBMMPCO.BCAIJOKJOAN != BCAIJOKJOAN.kStand)
				{
					eLLKCALJLCB.OGAHJJLDFAI.NHPOFICHDFB(eLLKCALJLCB.GFKBKBMMPCO.GLIINMBDFHA);
					eLLKCALJLCB.LFPPIPOANDF.CIAEDPEJOJI("OutWallEnd");
				}
				if (eLLKCALJLCB.GFKBKBMMPCO.FMCEBPEEMEE && eLLKCALJLCB.GFKBKBMMPCO.BCAIJOKJOAN == BCAIJOKJOAN.kStand)
				{
					eLLKCALJLCB.LFPPIPOANDF.DJPCDDEDMMM();
					eLLKCALJLCB.JOPHHGNACBO.ACPDBHOHOEF?.FMIFFBLGHPL(1f);
				}
				goto IL_01fe;
				IL_01fe:
				if (eLLKCALJLCB.LFPPIPOANDF.MJHNAKGINED(eLLKCALJLCB.GFKBKBMMPCO.NECIDELINBC) && !eLLKCALJLCB.LFPPIPOANDF.OIGOFJGGCIM())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			eLLKCALJLCB.MHIOJJOMPLN();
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

	[IteratorStateMachine(typeof(NJGFCDLLHOI))]
	private IEnumerator AFENMJKEMII(int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NJGFCDLLHOI(0)
		{
			_003C_003E4__this = this,
			safeCount = CNIFMIEAJAD
		};
	}

	protected override void HEDCNIKFCDC()
	{
		Vector3 vector = GFKBKBMMPCO.CCAGLCECIOB.BLHBGEOOKFB();
		Vector3 vector2 = OGAHJJLDFAI.JILALONNJLE.MPJKALMKEDE(PIMILFHPNJI.ChestNode).OPADFCOKLIM - vector;
		float y = vector2.y;
		vector2.y = 0f;
		float magnitude = vector2.magnitude;
		float iMBDBDFDNLH = Mathf.Atan(y / magnitude) * 57.29578f;
		LFPPIPOANDF.MGHDDJJGMBG("_AimDir_Ver", iMBDBDFDNLH);
		IKHAPCFFJFC(AFENMJKEMII(200));
	}

	public override void DEOLKPJOOIJ()
	{
		LFPPIPOANDF.CIAEDPEJOJI("SuppressFireForceStop");
		base.DEOLKPJOOIJ();
	}

	protected override void CPBMNOHGBKN()
	{
		if (GFKBKBMMPCO.FMCEBPEEMEE && GFKBKBMMPCO.BCAIJOKJOAN == BCAIJOKJOAN.kStand)
		{
			OGAHJJLDFAI.JILALONNJLE.ACPDBHOHOEF.JAGENCAIHDA();
		}
	}
}
