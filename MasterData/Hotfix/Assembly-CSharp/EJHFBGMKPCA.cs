using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EJHFBGMKPCA : global::OPNHILNJIEI<FGGBJIIKPLN>
{
	[CompilerGenerated]
	private sealed class JOONHHCHCBH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EJHFBGMKPCA _003C_003E4__this;

		public string name;

		public int safeCount;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF8*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xF8*/;
			}
		}

		[DebuggerHidden]
		public JOONHHCHCBH(int _003C_003E1__state)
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
			EJHFBGMKPCA eJHFBGMKPCA = _003C_003E4__this;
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
					goto IL_0150;
				}
				IL_0042:
				if (!eJHFBGMKPCA.LFPPIPOANDF.MJHNAKGINED(name) && safeCount-- > 0)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {name}动画出现预期外错误，容错跳过动画结束等待 当前信息 {eJHFBGMKPCA.LFPPIPOANDF}", eJHFBGMKPCA.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				goto IL_0150;
				IL_0150:
				if (eJHFBGMKPCA.LFPPIPOANDF.MJHNAKGINED(name) && !eJHFBGMKPCA.LFPPIPOANDF.OIGOFJGGCIM())
				{
					if (eJHFBGMKPCA.JOPHHGNACBO.ACPDBHOHOEF != null && eJHFBGMKPCA.GFKBKBMMPCO.POKJCIPCKFO && eJHFBGMKPCA.GFKBKBMMPCO.KEGGDENOAGC > 0)
					{
						float normalizedTime = eJHFBGMKPCA.LFPPIPOANDF.KANFNBPGIFB().normalizedTime;
						eJHFBGMKPCA.JOPHHGNACBO.ACPDBHOHOEF.FMIFFBLGHPL(Mathf.Clamp01((normalizedTime - 0.5f) / 0.3f));
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				if (eJHFBGMKPCA.JOPHHGNACBO.ACPDBHOHOEF != null && eJHFBGMKPCA.GFKBKBMMPCO.POKJCIPCKFO && eJHFBGMKPCA.GFKBKBMMPCO.KEGGDENOAGC > 0)
				{
					eJHFBGMKPCA.JOPHHGNACBO.ACPDBHOHOEF.FMIFFBLGHPL(1f);
				}
				break;
			}
			eJHFBGMKPCA.MHIOJJOMPLN();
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

	private const float IOPOMDJLBFE = 0.5f;

	private const float LEKPJNICFAH = 0.8f;

	protected override void HEDCNIKFCDC()
	{
		if (GFKBKBMMPCO.HBHKMDAIGDL.GPNEDNDNELJ == OGAHJJLDFAI.BHHDFGNPJGE.GPNEDNDNELJ)
		{
			NCNLJOAEJGK nCNLJOAEJGK = OGAHJJLDFAI.BHHDFGNPJGE;
			if (OGAHJJLDFAI is HCMEGELGGDA hCMEGELGGDA)
			{
				nCNLJOAEJGK = hCMEGELGGDA.HCPKAHOHHNO;
			}
			UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> 出掩体状态异常 AttackGrid = {GFKBKBMMPCO.HBHKMDAIGDL.DNDDFBCEICN} Grid = {OGAHJJLDFAI.BHHDFGNPJGE} LogicGrid = {nCNLJOAEJGK.DNDDFBCEICN}，容错跳过出掩体动画", JOPHHGNACBO.JLJJLHALGAD);
			MHIOJJOMPLN();
		}
		else
		{
			if (ICIFKLCECDC.BDCJABPHONE(DMOOGPNJBGB.CoverInteraction, CEHCLMLECAF: false))
			{
				OGAHJJLDFAI.NHPOFICHDFB(null);
			}
			LFPPIPOANDF.CIAEDPEJOJI("OutWallStart");
			string lOFOELMBDBM = EGKLCIMIGDP.NCKJMBBKBOL.OutWallStart.ToString();
			IKHAPCFFJFC(LEMPLKJIOGJ(lOFOELMBDBM, 200));
		}
	}

	[IteratorStateMachine(typeof(JOONHHCHCBH))]
	protected IEnumerator LEMPLKJIOGJ(string LOFOELMBDBM, int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JOONHHCHCBH(0)
		{
			_003C_003E4__this = this,
			name = LOFOELMBDBM,
			safeCount = CNIFMIEAJAD
		};
	}

	protected override void CPBMNOHGBKN()
	{
	}
}
