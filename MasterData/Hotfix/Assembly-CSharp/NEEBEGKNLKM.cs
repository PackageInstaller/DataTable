using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NEEBEGKNLKM : global::OPNHILNJIEI<FCGCDNCLNIA>
{
	[CompilerGenerated]
	private sealed class DGFOFDKJLLG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NEEBEGKNLKM _003C_003E4__this;

		public string name;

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
				/*Error near IL_0002: Unknown opcode: 0xB2*/;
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
				/*Error near IL_0002: Unknown opcode: 0xB2*/;
			}
		}

		[DebuggerHidden]
		public DGFOFDKJLLG(int _003C_003E1__state)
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
			NEEBEGKNLKM nEEBEGKNLKM = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_0042;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0042;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_0158;
				}
				IL_0042:
				if (!nEEBEGKNLKM.LFPPIPOANDF.MJHNAKGINED(name) && safeCount-- > 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {name}动画出现预期外错误，容错跳过动画结束等待 当前信息 {nEEBEGKNLKM.LFPPIPOANDF}", nEEBEGKNLKM.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				nEEBEGKNLKM.LFPPIPOANDF.KANFNBPGIFB();
				goto IL_0158;
				IL_0158:
				if (nEEBEGKNLKM.LFPPIPOANDF.MJHNAKGINED(name))
				{
					if (nEEBEGKNLKM.LFPPIPOANDF.OIGOFJGGCIM())
					{
						float normalizedTime = nEEBEGKNLKM.LFPPIPOANDF.BANHLIMPBEM().normalizedTime;
						nEEBEGKNLKM.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(nEEBEGKNLKM.JOPHHGNACBO.KEDKDBNFCJF, nEEBEGKNLKM.GFKBKBMMPCO.KGNKCJJPFLB, normalizedTime);
					}
					if (nEEBEGKNLKM.JOPHHGNACBO is HCHPLKAFICM hCHPLKAFICM)
					{
						hCHPLKAFICM.KAHCJIJEAMD = hCHPLKAFICM.KEDKDBNFCJF;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			if (nEEBEGKNLKM.JOPHHGNACBO is HCHPLKAFICM hCHPLKAFICM2 && Vector3.Angle(hCHPLKAFICM2.KEDKDBNFCJF, nEEBEGKNLKM.GFKBKBMMPCO.KGNKCJJPFLB) > 10f)
			{
				hCHPLKAFICM2.KEDKDBNFCJF = nEEBEGKNLKM.GFKBKBMMPCO.KGNKCJJPFLB;
				hCHPLKAFICM2.KAHCJIJEAMD = hCHPLKAFICM2.KEDKDBNFCJF;
			}
			nEEBEGKNLKM.MHIOJJOMPLN();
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

	[IteratorStateMachine(typeof(DGFOFDKJLLG))]
	protected IEnumerator BOHBHCCDGHF(string LOFOELMBDBM, int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DGFOFDKJLLG(0)
		{
			_003C_003E4__this = this,
			name = LOFOELMBDBM,
			safeCount = CNIFMIEAJAD
		};
	}

	protected override void CPBMNOHGBKN()
	{
	}

	protected override void HEDCNIKFCDC()
	{
		float num = GLOHNDDICHG.OEOEOIIONHD(JOPHHGNACBO.KEDKDBNFCJF, GFKBKBMMPCO.KGNKCJJPFLB);
		if (Mathf.Abs(num) < GFKBKBMMPCO.DCHHIFLAICD)
		{
			MHIOJJOMPLN();
			return;
		}
		string lOFOELMBDBM = EGKLCIMIGDP.NCKJMBBKBOL.Rotate.ToString();
		LFPPIPOANDF.MGHDDJJGMBG("_RotateAngle", num);
		LFPPIPOANDF.CIAEDPEJOJI("Rotate");
		IKHAPCFFJFC(BOHBHCCDGHF(lOFOELMBDBM, 200), ABNJEPNAJDH: true);
	}
}
