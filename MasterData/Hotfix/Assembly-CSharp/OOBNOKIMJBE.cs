using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class OOBNOKIMJBE : global::OPNHILNJIEI<FCGCDNCLNIA>
{
	[CompilerGenerated]
	private sealed class MJMFPOKIHKM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public OOBNOKIMJBE _003C_003E4__this;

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
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public MJMFPOKIHKM(int _003C_003E1__state)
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
			OOBNOKIMJBE oOBNOKIMJBE = _003C_003E4__this;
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
					goto IL_01bf;
				}
				IL_0042:
				if (!oOBNOKIMJBE.LFPPIPOANDF.MJHNAKGINED(name) && safeCount-- > 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {name}动画出现预期外错误，容错跳过动画结束等待 当前信息 {oOBNOKIMJBE.LFPPIPOANDF}", oOBNOKIMJBE.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				_003CstartPosition_003E5__2 = oOBNOKIMJBE.JOPHHGNACBO.BMPKMJAHGJB;
				_003CstartNormalizedTime_003E5__3 = Math.Max(oOBNOKIMJBE.LFPPIPOANDF.KANFNBPGIFB().normalizedTime, 0.4f);
				goto IL_01bf;
				IL_01bf:
				if (oOBNOKIMJBE.LFPPIPOANDF.MJHNAKGINED(name))
				{
					if (oOBNOKIMJBE.LFPPIPOANDF.OIGOFJGGCIM())
					{
						float normalizedTime = oOBNOKIMJBE.LFPPIPOANDF.BANHLIMPBEM().normalizedTime;
						oOBNOKIMJBE.JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(oOBNOKIMJBE.JOPHHGNACBO.KEDKDBNFCJF, oOBNOKIMJBE.GFKBKBMMPCO.KGNKCJJPFLB, normalizedTime);
					}
					AnimatorStateInfo animatorStateInfo = oOBNOKIMJBE.LFPPIPOANDF.KANFNBPGIFB();
					if (posSync)
					{
						float t = Mathf.Clamp01((animatorStateInfo.normalizedTime - _003CstartNormalizedTime_003E5__3) * 2f);
						oOBNOKIMJBE.JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(_003CstartPosition_003E5__2, position, t);
					}
					if (!(animatorStateInfo.normalizedTime > 0.9f))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
				}
				_003CstartPosition_003E5__2 = default;
				break;
			}
			oOBNOKIMJBE.MHIOJJOMPLN();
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
				MHIOJJOMPLN();
				return;
			}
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
		else
		{
			MHIOJJOMPLN();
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

	[IteratorStateMachine(typeof(MJMFPOKIHKM))]
	protected IEnumerator BOHBHCCDGHF(string LOFOELMBDBM, int CNIFMIEAJAD, bool MGAJKIEMEMK, Vector3 OPADFCOKLIM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MJMFPOKIHKM(0)
		{
			_003C_003E4__this = this,
			name = LOFOELMBDBM,
			safeCount = CNIFMIEAJAD,
			posSync = MGAJKIEMEMK,
			position = OPADFCOKLIM
		};
	}
}
