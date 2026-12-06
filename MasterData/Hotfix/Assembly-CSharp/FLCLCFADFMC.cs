using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class FLCLCFADFMC : global::OPNHILNJIEI<EEABLGFJIFP>
{
	[CompilerGenerated]
	private sealed class OPGENIMMAIF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FLCLCFADFMC _003C_003E4__this;

		public string name;

		public int safeCount;

		public Vector3 endPos;

		public Vector3 endDir;

		private bool _003CstartMarch_003E5__2;

		private float _003CstartMarchTargetNormalizedTime_003E5__3;

		private float _003ClastScale_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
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
				/*Error near IL_0002: Unknown opcode: 0xE8*/;
			}
		}

		[DebuggerHidden]
		public OPGENIMMAIF(int _003C_003E1__state)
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
			FLCLCFADFMC fLCLCFADFMC = _003C_003E4__this;
			float value;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_00ec;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00ec;
			case 2:
				_003C_003E1__state = -1;
				goto IL_01ce;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_0355;
				}
				IL_00ec:
				if (!fLCLCFADFMC.LFPPIPOANDF.MJHNAKGINED(name) && safeCount-- > 0)
				{
					if (fLCLCFADFMC.LFPPIPOANDF.OIGOFJGGCIM())
					{
						if (!fLCLCFADFMC.LFPPIPOANDF.DJPCDDEDMMM().IsName(name))
						{
							goto IL_00d5;
						}
					}
					else
					{
						bool flag = fLCLCFADFMC.LFPPIPOANDF.HMJGALHBBFB("OutWallEnd");
						if ((!fLCLCFADFMC.LFPPIPOANDF.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.Idle.ToString()) && !fLCLCFADFMC.LFPPIPOANDF.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.LowCoverIdle.ToString()) && !fLCLCFADFMC.LFPPIPOANDF.MJHNAKGINED(EGKLCIMIGDP.NCKJMBBKBOL.HighCoverIdle.ToString())) || flag)
						{
							goto IL_00d5;
						}
					}
				}
				if (safeCount <= 0)
				{
					if (fLCLCFADFMC.LFPPIPOANDF.HMJGALHBBFB("OutWallEnd"))
					{
						fLCLCFADFMC.LFPPIPOANDF.EHMDJBPDNHP("OutWallEnd");
					}
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color>  {name}动画出现预期外错误，容错跳过动画结束等待 当前信息 {fLCLCFADFMC.LFPPIPOANDF}", fLCLCFADFMC.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				goto IL_01ce;
				IL_0355:
				if (fLCLCFADFMC.LFPPIPOANDF.MJHNAKGINED(name))
				{
					if (fLCLCFADFMC.LFPPIPOANDF.OIGOFJGGCIM())
					{
						AnimatorTransitionInfo animatorTransitionInfo = fLCLCFADFMC.LFPPIPOANDF.BANHLIMPBEM();
						value = _003ClastScale_003E5__4 + animatorTransitionInfo.normalizedTime / (1f - _003ClastScale_003E5__4);
						value = Mathf.Clamp01(value);
						fLCLCFADFMC.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(fLCLCFADFMC.JOPHHGNACBO.BMPKMJAHGJB, endPos, value);
						fLCLCFADFMC.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(fLCLCFADFMC.JOPHHGNACBO.KEDKDBNFCJF, endDir, value);
					}
					else
					{
						value = fLCLCFADFMC.LFPPIPOANDF.KANFNBPGIFB().normalizedTime;
						value = Mathf.Clamp01(value);
						if (!_003CstartMarch_003E5__2)
						{
							if (value >= _003CstartMarchTargetNormalizedTime_003E5__3)
							{
								_003CstartMarch_003E5__2 = true;
							}
						}
						else
						{
							value = (value - _003CstartMarchTargetNormalizedTime_003E5__3) / (1f - _003CstartMarchTargetNormalizedTime_003E5__3);
							fLCLCFADFMC.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(fLCLCFADFMC.JOPHHGNACBO.BMPKMJAHGJB, endPos, value);
							fLCLCFADFMC.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(fLCLCFADFMC.JOPHHGNACBO.KEDKDBNFCJF, endDir, value);
						}
						_003ClastScale_003E5__4 = value;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				fLCLCFADFMC.JOPHHGNACBO.BMPKMJAHGJB = endPos;
				fLCLCFADFMC.JOPHHGNACBO.KEDKDBNFCJF = endDir;
				break;
				IL_01ce:
				if (fLCLCFADFMC.LFPPIPOANDF.OIGOFJGGCIM() && fLCLCFADFMC.LFPPIPOANDF.DJPCDDEDMMM().IsName(name))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003CstartMarch_003E5__2 = false;
				value = 0f;
				_003CstartMarchTargetNormalizedTime_003E5__3 = fLCLCFADFMC.JOPHHGNACBO.KHEOJPKDDPJ.BackCoverMchTgtNormalizedTime;
				_003ClastScale_003E5__4 = 0f;
				goto IL_0355;
				IL_00d5:
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			fLCLCFADFMC.MHIOJJOMPLN();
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
		Singleton<MessageSystemEx>.Instance.SendMessage(599u, OGAHJJLDFAI);
	}

	protected override void HEDCNIKFCDC()
	{
		Vector3 ePCAJBAMPPC = GFKBKBMMPCO.EPCAJBAMPPC;
		Vector3 iGKKGCNKDPN = GFKBKBMMPCO.IGKKGCNKDPN;
		string lOFOELMBDBM = EGKLCIMIGDP.NCKJMBBKBOL.OutWallEnd.ToString();
		IKHAPCFFJFC(CAGBHPOAPPJ(lOFOELMBDBM, 200, iGKKGCNKDPN, ePCAJBAMPPC), ABNJEPNAJDH: true);
	}

	[IteratorStateMachine(typeof(OPGENIMMAIF))]
	protected IEnumerator CAGBHPOAPPJ(string LOFOELMBDBM, int CNIFMIEAJAD, Vector3 LLMIPOFIFOC, Vector3 NJOBGBMNBPG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OPGENIMMAIF(0)
		{
			_003C_003E4__this = this,
			name = LOFOELMBDBM,
			safeCount = CNIFMIEAJAD,
			endPos = LLMIPOFIFOC,
			endDir = NJOBGBMNBPG
		};
	}
}
