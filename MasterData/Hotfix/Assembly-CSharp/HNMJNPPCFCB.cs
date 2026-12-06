using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HNMJNPPCFCB : global::OPNHILNJIEI<FCGCDNCLNIA>
{
	[CompilerGenerated]
	private sealed class GHECLCJJGAO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HNMJNPPCFCB _003C_003E4__this;

		public string name;

		public int safeCount;

		public bool posSync;

		public Vector3 position;

		private Vector3 _003CstartPosition_003E5__2;

		private float _003CstartNormalizedTime_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error near IL_0003: Read out of bounds.*/;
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
				_ = 6;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public GHECLCJJGAO(int _003C_003E1__state)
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
			HNMJNPPCFCB hNMJNPPCFCB = _003C_003E4__this;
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
					goto IL_01b1;
				}
				IL_0042:
				if (!hNMJNPPCFCB.LFPPIPOANDF.MJHNAKGINED(name) && safeCount-- > 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {name}动画出现预期外错误，容错跳过动画结束等待 当前信息 {hNMJNPPCFCB.LFPPIPOANDF}", hNMJNPPCFCB.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				_003CstartPosition_003E5__2 = hNMJNPPCFCB.JOPHHGNACBO.BMPKMJAHGJB;
				_003CstartNormalizedTime_003E5__3 = Math.Max(hNMJNPPCFCB.LFPPIPOANDF.KANFNBPGIFB().normalizedTime, 0.4f);
				goto IL_01b1;
				IL_01b1:
				if (hNMJNPPCFCB.LFPPIPOANDF.MJHNAKGINED(name))
				{
					if (hNMJNPPCFCB.LFPPIPOANDF.OIGOFJGGCIM())
					{
						float normalizedTime = hNMJNPPCFCB.LFPPIPOANDF.BANHLIMPBEM().normalizedTime;
						hNMJNPPCFCB.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(hNMJNPPCFCB.JOPHHGNACBO.KEDKDBNFCJF, hNMJNPPCFCB.GFKBKBMMPCO.KGNKCJJPFLB, normalizedTime);
					}
					if (posSync)
					{
						float t = Mathf.Clamp01((hNMJNPPCFCB.LFPPIPOANDF.KANFNBPGIFB().normalizedTime - _003CstartNormalizedTime_003E5__3) * 2f);
						hNMJNPPCFCB.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(_003CstartPosition_003E5__2, position, t);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003CstartPosition_003E5__2 = default;
				break;
			}
			hNMJNPPCFCB.JOPHHGNACBO.KEDKDBNFCJF = hNMJNPPCFCB.GFKBKBMMPCO.KGNKCJJPFLB;
			hNMJNPPCFCB.MHIOJJOMPLN();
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

	[CompilerGenerated]
	private sealed class KBCEHMMPPAE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HNMJNPPCFCB _003C_003E4__this;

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
				/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
				/*Error near IL_0003: Read out of bounds.*/;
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
				/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public KBCEHMMPPAE(int _003C_003E1__state)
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
			HNMJNPPCFCB hNMJNPPCFCB = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				hNMJNPPCFCB.LFPPIPOANDF.CIAEDPEJOJI("Reset");
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!hNMJNPPCFCB.LFPPIPOANDF.MJHNAKGINED(stateName) && safeCount > 0)
			{
				safeCount--;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (safeCount <= 0)
			{
				UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> 预期进入{stateName}动画，容错跳过动画结束等待 当前信息 {hNMJNPPCFCB.LFPPIPOANDF}", hNMJNPPCFCB.JOPHHGNACBO.JLJJLHALGAD);
			}
			hNMJNPPCFCB.MHIOJJOMPLN();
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

	[CompilerGenerated]
	private sealed class AELIAAEEDHO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HNMJNPPCFCB _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
				/*Error near IL_0003: Read out of bounds.*/;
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
				/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public AELIAAEEDHO(int _003C_003E1__state)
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
			HNMJNPPCFCB hNMJNPPCFCB = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if (hNMJNPPCFCB.FALGNIPPDMO < hNMJNPPCFCB.JGAGBHABJMB)
			{
				hNMJNPPCFCB.FALGNIPPDMO += Time.deltaTime;
				float iMBDBDFDNLH = hNMJNPPCFCB.FALGNIPPDMO / hNMJNPPCFCB.JGAGBHABJMB;
				hNMJNPPCFCB.JOPHHGNACBO.ACPDBHOHOEF?.FMIFFBLGHPL(iMBDBDFDNLH);
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			hNMJNPPCFCB.MHIOJJOMPLN();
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

	private float FALGNIPPDMO;

	private float JGAGBHABJMB;

	[IteratorStateMachine(typeof(GHECLCJJGAO))]
	protected IEnumerator BOHBHCCDGHF(string LOFOELMBDBM, int CNIFMIEAJAD, bool MGAJKIEMEMK, Vector3 OPADFCOKLIM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GHECLCJJGAO(0)
		{
			_003C_003E4__this = this,
			name = LOFOELMBDBM,
			safeCount = CNIFMIEAJAD,
			posSync = MGAJKIEMEMK,
			position = OPADFCOKLIM
		};
	}

	[IteratorStateMachine(typeof(KBCEHMMPPAE))]
	private IEnumerator LNADNLCCDCB(string BJJOMCGHLOM, int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KBCEHMMPPAE(0)
		{
			_003C_003E4__this = this,
			stateName = BJJOMCGHLOM,
			safeCount = CNIFMIEAJAD
		};
	}

	[IteratorStateMachine(typeof(AELIAAEEDHO))]
	protected IEnumerator GIOGEFKMFMO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new AELIAAEEDHO(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void HEDCNIKFCDC()
	{
		if (!OGAHJJLDFAI.GLIOILHONEK)
		{
			float num = GLOHNDDICHG.OEOEOIIONHD(JOPHHGNACBO.KEDKDBNFCJF, GFKBKBMMPCO.KGNKCJJPFLB);
			if (Mathf.Abs(num) < GFKBKBMMPCO.DCHHIFLAICD)
			{
				if (GFKBKBMMPCO.FLFJMOCKFGF)
				{
					JOPHHGNACBO.KEDKDBNFCJF = GFKBKBMMPCO.KGNKCJJPFLB;
				}
				AnimatorStateInfo animatorStateInfo = LFPPIPOANDF.DJPCDDEDMMM();
				string text = EGKLCIMIGDP.NCKJMBBKBOL.HighCoverIdle.ToString();
				string text2 = EGKLCIMIGDP.NCKJMBBKBOL.LowCoverIdle.ToString();
				if ((OGAHJJLDFAI.HCNPPNMBPCP == HHICNJACKJF.kStand && (LFPPIPOANDF.MJHNAKGINED(text) || LFPPIPOANDF.MJHNAKGINED(text2))) || ((animatorStateInfo.IsName(text) || animatorStateInfo.IsName(text2)) && LFPPIPOANDF.OIGOFJGGCIM()))
				{
					IKHAPCFFJFC(LNADNLCCDCB(EGKLCIMIGDP.NCKJMBBKBOL.Idle.ToString(), 200), ABNJEPNAJDH: true);
				}
				else
				{
					MHIOJJOMPLN();
				}
			}
			else
			{
				string lOFOELMBDBM = (GFKBKBMMPCO.CBCDJBIJOLP ? EGKLCIMIGDP.NCKJMBBKBOL.MoveRotate.ToString() : EGKLCIMIGDP.NCKJMBBKBOL.Rotate.ToString());
				if (GFKBKBMMPCO.CBCDJBIJOLP)
				{
					LFPPIPOANDF.MGHDDJJGMBG("_MoveAngle", num);
					LFPPIPOANDF.CIAEDPEJOJI("MoveRotate");
				}
				else
				{
					LFPPIPOANDF.MGHDDJJGMBG("_RotateAngle", num);
					LFPPIPOANDF.CIAEDPEJOJI("Rotate");
				}
				IKHAPCFFJFC(BOHBHCCDGHF(lOFOELMBDBM, 200, GFKBKBMMPCO.MKMFFIADEJB, GFKBKBMMPCO.IBFGEFDBCCI), ABNJEPNAJDH: true);
			}
		}
		else
		{
			FALGNIPPDMO = 0f;
			JGAGBHABJMB = JOPHHGNACBO.KHEOJPKDDPJ.IKWeightTransitionDuration;
			IKHAPCFFJFC(GIOGEFKMFMO());
		}
	}

	protected override void CPBMNOHGBKN()
	{
		//IL_001a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0003: Invalid metadata token*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ <= /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001c: Stack underflow*/ > -1)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001c: stloc 22 (out-of-bounds)*/;
		if (/*Error near IL_0020: Stack underflow*/ < /*Error near IL_0020: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (int)/*Error near IL_0021: Stack underflow*/;
			/*Error near IL_0021: stloc 0 (out-of-bounds)*/;
			_ = (ushort)4;
			_ = 8;
			/*Error near IL_0025: Invalid branch target*/;
		}
	}
}
