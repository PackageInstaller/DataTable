using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class IFHHCHIMNOD : global::OPNHILNJIEI<IFEDPKPKMGA>
{
	[CompilerGenerated]
	private sealed class IBPMKDPDINK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delayTime;

		public IFHHCHIMNOD _003C_003E4__this;

		private float _003Ctemp_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF0*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF0*/;
			}
		}

		[DebuggerHidden]
		public IBPMKDPDINK(int _003C_003E1__state)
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
			IFHHCHIMNOD iFHHCHIMNOD = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctemp_003E5__2 = delayTime;
				goto IL_0071;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0071;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0071:
				if (_003Ctemp_003E5__2 > 0f)
				{
					_003Ctemp_003E5__2 -= Time.deltaTime * iFHHCHIMNOD.OGAHJJLDFAI.EELCGOKKNAE;
					_003C_003E2__current = iFHHCHIMNOD.OLMLDHPGFDG;
					_003C_003E1__state = 1;
					return true;
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(101190u, false, iFHHCHIMNOD.OGAHJJLDFAI.GPNEDNDNELJ);
				_003Ctemp_003E5__2 = delayTime;
				break;
			}
			if (_003Ctemp_003E5__2 > 0f)
			{
				_003Ctemp_003E5__2 -= Time.deltaTime * iFHHCHIMNOD.OGAHJJLDFAI.EELCGOKKNAE;
				_003C_003E2__current = iFHHCHIMNOD.OLMLDHPGFDG;
				_003C_003E1__state = 2;
				return true;
			}
			iFHHCHIMNOD.NMFGBMANIHM();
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

	private int HCOJGPBLJKH;

	private float OOCJAGGINDA;

	private float JMAFIDKAPFL = 1f;

	private WaitForEndOfFrame OLMLDHPGFDG = new WaitForEndOfFrame();

	private void NMFGBMANIHM()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(611u, OGAHJJLDFAI);
		OGAHJJLDFAI.JILALONNJLE.PPLFOJFOEFD.CIAEDPEJOJI("NormalSkill");
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(FCJDEAAHIDN(JOPHHGNACBO, OOCJAGGINDA, 0.5f));
	}

	protected override void CPBMNOHGBKN()
	{
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
		if (OOCJAGGINDA > 0f)
		{
			OOCJAGGINDA -= Time.deltaTime * OGAHJJLDFAI.EELCGOKKNAE;
		}
		else
		{
			MHIOJJOMPLN();
		}
	}

	private void BEPMFLIMHHC()
	{
		OOCJAGGINDA += JMAFIDKAPFL;
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(FOLHPOPCLIO(0.5f));
	}

	[IteratorStateMachine(typeof(IBPMKDPDINK))]
	private IEnumerator FOLHPOPCLIO(float NEBCDGGKCNO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new IBPMKDPDINK(0)
		{
			_003C_003E4__this = this,
			delayTime = NEBCDGGKCNO
		};
	}

	private void COHCJJONAHE()
	{
		OOCJAGGINDA = 0f;
		HGDAPNHKOBM hGDAPNHKOBM = JOPHHGNACBO.CIENNEBFEHB;
		float num = (float)hGDAPNHKOBM.AJDNAGJKMMN / 60f;
		float num2 = (float)hGDAPNHKOBM.GCAPPLMMMCK / 60f;
		OOCJAGGINDA = num + num2;
	}

	protected override void HEDCNIKFCDC()
	{
		COHCJJONAHE();
		BEPMFLIMHHC();
	}
}
