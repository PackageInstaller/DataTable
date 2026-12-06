using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DILNHMBCCLP : global::OPNHILNJIEI<MHAEKFPFOLE>
{
	[CompilerGenerated]
	private sealed class PNFIMDDINDC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DILNHMBCCLP _003C_003E4__this;

		public int safeCount;

		private int _003CnextWait_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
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
		public PNFIMDDINDC(int _003C_003E1__state)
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
			DILNHMBCCLP dILNHMBCCLP = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				dILNHMBCCLP.LFPPIPOANDF.Update();
				goto IL_0062;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0062;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_010b;
				}
				IL_0062:
				if (!dILNHMBCCLP.HLBOCGJEPJB() && safeCount > 0)
				{
					safeCount--;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					ICGIBJMKKJL.HCACLDKOOCC(string.Format("frame-<color={0}>{1}</color> {2}动画出现预期外错误，容错跳过动画结束等待 当前信息 {3}", DebugCenter.PCJGPPIKIKM(Time.frameCount), Time.frameCount, "Idle", dILNHMBCCLP.LFPPIPOANDF), dILNHMBCCLP.JOPHHGNACBO.JLJJLHALGAD);
					dILNHMBCCLP.MHIOJJOMPLN();
					return false;
				}
				if (dILNHMBCCLP.GFKBKBMMPCO.IJNHFHMLGKG)
				{
					break;
				}
				dILNHMBCCLP.DOLNIACGPML = 0f;
				_003CnextWait_003E5__2 = 200;
				goto IL_010b;
				IL_010b:
				if (!dILNHMBCCLP.ICBBECOBAAE() && _003CnextWait_003E5__2-- > 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			dILNHMBCCLP.MHIOJJOMPLN();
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

	private string OLNMLJJGLGE = string.Empty;

	private float DOLNIACGPML;

	private bool HLBOCGJEPJB()
	{
		return LFPPIPOANDF.MJHNAKGINED(OLNMLJJGLGE);
	}

	protected override void CPBMNOHGBKN()
	{
	}

	[IteratorStateMachine(typeof(PNFIMDDINDC))]
	private IEnumerator DEGMAAJBCNA(int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PNFIMDDINDC(0)
		{
			_003C_003E4__this = this,
			safeCount = CNIFMIEAJAD
		};
	}

	protected override void HEDCNIKFCDC()
	{
		COFHOEACJMF obj = GFKBKBMMPCO.GIHKAGKCKEL as COFHOEACJMF;
		HBEDBKCMDME jHANAKEJDOP = GFKBKBMMPCO.JHANAKEJDOP;
		obj.MDEJFEFODNH(jHANAKEJDOP);
		OLNMLJJGLGE = jHANAKEJDOP.ILMKGOBDKAN;
		if (string.IsNullOrEmpty(jHANAKEJDOP.ILMKGOBDKAN))
		{
			MHIOJJOMPLN();
		}
		IKHAPCFFJFC(DEGMAAJBCNA(200));
	}

	[Conditional("UNITY_EDITOR")]
	private void BHPBDAAIEKP(string BPNAMLNEDMJ)
	{
	}

	public bool ICBBECOBAAE()
	{
		float num = LFPPIPOANDF.KANFNBPGIFB().normalizedTime % 1f;
		if (num < DOLNIACGPML)
		{
			return true;
		}
		DOLNIACGPML = num;
		return num > 0.99f;
	}
}
