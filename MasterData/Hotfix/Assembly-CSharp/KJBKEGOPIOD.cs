using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class KJBKEGOPIOD : global::OPNHILNJIEI<JMNDPFCIHON>
{
	[CompilerGenerated]
	private sealed class EGGBEHELOJK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KJBKEGOPIOD _003C_003E4__this;

		public string stateName;

		public int safeCount;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_003F val = checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
				if (val < val)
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_003F val = checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
				if (val < val)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public EGGBEHELOJK(int _003C_003E1__state)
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
			KJBKEGOPIOD kJBKEGOPIOD = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				kJBKEGOPIOD.LFPPIPOANDF.CIAEDPEJOJI("KnockBack");
				kJBKEGOPIOD.LFPPIPOANDF.Update();
				goto IL_00a1;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00a1;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0199;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_0229;
				}
				IL_00a1:
				if (!kJBKEGOPIOD.LFPPIPOANDF.MJHNAKGINED(stateName) && safeCount > 0 && (!kJBKEGOPIOD.LFPPIPOANDF.OIGOFJGGCIM() || !kJBKEGOPIOD.LFPPIPOANDF.DJPCDDEDMMM().IsName(stateName)))
				{
					safeCount--;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (safeCount <= 0)
				{
					UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> 预期进入{stateName}动画，容错跳过动画结束等待 当前信息 {kJBKEGOPIOD.LFPPIPOANDF}", kJBKEGOPIOD.JOPHHGNACBO.JLJJLHALGAD);
					break;
				}
				goto IL_0199;
				IL_0199:
				if (kJBKEGOPIOD.LFPPIPOANDF.OIGOFJGGCIM())
				{
					AnimatorStateInfo animatorStateInfo = kJBKEGOPIOD.LFPPIPOANDF.DJPCDDEDMMM();
					if (animatorStateInfo.IsName(stateName))
					{
						float normalizedTime = animatorStateInfo.normalizedTime;
						Vector3 iMBDBDFDNLH = Vector3.Lerp(kJBKEGOPIOD.KBOBFCDBMMI, kJBKEGOPIOD.GFKBKBMMPCO.JGHHIKAGEDC, normalizedTime);
						iMBDBDFDNLH.y = kJBKEGOPIOD.JOPHHGNACBO.BMPKMJAHGJB.y;
						kJBKEGOPIOD.JOPHHGNACBO.BMPKMJAHGJB = iMBDBDFDNLH;
						_003C_003E2__current = null;
						_003C_003E1__state = 2;
						return true;
					}
				}
				goto IL_0229;
				IL_0229:
				if (kJBKEGOPIOD.LFPPIPOANDF.MJHNAKGINED(stateName) && !kJBKEGOPIOD.LFPPIPOANDF.OIGOFJGGCIM())
				{
					float normalizedTime2 = kJBKEGOPIOD.LFPPIPOANDF.KANFNBPGIFB().normalizedTime;
					Vector3 iMBDBDFDNLH2 = Vector3.Lerp(kJBKEGOPIOD.KBOBFCDBMMI, kJBKEGOPIOD.GFKBKBMMPCO.JGHHIKAGEDC, normalizedTime2);
					iMBDBDFDNLH2.y = kJBKEGOPIOD.JOPHHGNACBO.BMPKMJAHGJB.y;
					kJBKEGOPIOD.JOPHHGNACBO.BMPKMJAHGJB = iMBDBDFDNLH2;
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				break;
			}
			kJBKEGOPIOD.JOPHHGNACBO.BMPKMJAHGJB = kJBKEGOPIOD.GFKBKBMMPCO.JGHHIKAGEDC;
			kJBKEGOPIOD.MHIOJJOMPLN();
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

	private Vector3 KBOBFCDBMMI;

	private Vector3 MAFGBGEHLBJ;

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		if (OGAHJJLDFAI.GFBBPOKJGNF != GFBBPOKJGNF.kAlive)
		{
			MHIOJJOMPLN();
		}
	}

	protected override void CPBMNOHGBKN()
	{
		GFKBKBMMPCO.HBDJGJCBFJC?.NKIKONFMCMG(NACNOEBLAGK.Knockback);
		if (!GFKBKBMMPCO.PLKAJAAHIKJ && GFKBKBMMPCO.BHHDFGNPJGE != null)
		{
			NCNLJOAEJGK jCMPGFFGENB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(GFKBKBMMPCO.BHHDFGNPJGE.GPNEDNDNELJ);
			GFKBKBMMPCO.GIHKAGKCKEL.BEPDNMEENHG(jCMPGFFGENB);
			if (GFKBKBMMPCO.GIHKAGKCKEL is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.DIFFLAMCCHH(jCMPGFFGENB);
			}
		}
	}

	[IteratorStateMachine(typeof(EGGBEHELOJK))]
	private IEnumerator OCPBHMLHAHJ(string BJJOMCGHLOM, int CNIFMIEAJAD)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EGGBEHELOJK(0)
		{
			_003C_003E4__this = this,
			stateName = BJJOMCGHLOM,
			safeCount = CNIFMIEAJAD
		};
	}

	protected override void HEDCNIKFCDC()
	{
		KBOBFCDBMMI = OGAHJJLDFAI.JILALONNJLE.BMPKMJAHGJB;
		MAFGBGEHLBJ = GFKBKBMMPCO.NLNIOFKGBOH;
		OGAHJJLDFAI.JILALONNJLE.KEDKDBNFCJF = -MAFGBGEHLBJ;
		GFKBKBMMPCO.HBDJGJCBFJC?.LBDBKENKPGC(NACNOEBLAGK.Knockback);
		IKHAPCFFJFC(OCPBHMLHAHJ(EGKLCIMIGDP.NCKJMBBKBOL.KnockBack.ToString(), 200), ABNJEPNAJDH: true);
	}
}
