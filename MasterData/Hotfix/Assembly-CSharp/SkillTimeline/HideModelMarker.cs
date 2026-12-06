using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Timeline;

namespace SkillTimeline;

[HideInMenu]
[JDLGJJPAOKN(typeof(UtilityTrack))]
[CustomStyle("SignalEmitter")]
public class HideModelMarker : SkillMarkerBase, AHOBGNHAEDL
{
	[CompilerGenerated]
	private sealed class EAELODBPFMH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delayTime;

		public ENCNFDNCNNN model;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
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
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public EAELODBPFMH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(delayTime);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (model != null && model.JLJJLHALGAD != null)
				{
					model.FPNPPHIPMGF(IMBDBDFDNLH: false);
				}
				return false;
			}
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

	public KEIJPIPDDOM method;

	public HideModelMarker()
	{
		//IL_0004: Invalid comparison between F4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0003: Stack underflow*/ >= (float)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override AHOBGNHAEDL ILMADLPMDFK(GDEKFHEBPLB DMLAAAJAFLL)
	{
		return this;
	}

	public void GIIBKAMBJND(BOKIHGAIAGG ENHHDNEJIAF)
	{
		GDEKFHEBPLB gDEKFHEBPLB = ENHHDNEJIAF.HMCIPCHCCCH;
		if (gDEKFHEBPLB != null && gDEKFHEBPLB.HDNOFLPMLOE != null && gDEKFHEBPLB.HDNOFLPMLOE.JILALONNJLE != null)
		{
			switch (method)
			{
			case KEIJPIPDDOM.kDistactive:
				gDEKFHEBPLB.HDNOFLPMLOE.JILALONNJLE.FPNPPHIPMGF(IMBDBDFDNLH: false);
				break;
			case KEIJPIPDDOM.kDissolve:
			{
				HGDAPNHKOBM hGDAPNHKOBM = gDEKFHEBPLB.HDNOFLPMLOE.JILALONNJLE.CIENNEBFEHB;
				float num = (float)hGDAPNHKOBM.AJDNAGJKMMN / 60f;
				float num2 = (float)hGDAPNHKOBM.GCAPPLMMMCK / 60f;
				gDEKFHEBPLB.HDNOFLPMLOE.JILALONNJLE.KDOLFPLKILA(num, num2);
				Singleton<MessageSystemEx>.Instance.SendMessage(611u, gDEKFHEBPLB.HDNOFLPMLOE);
				Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(FCJDEAAHIDN(gDEKFHEBPLB.HDNOFLPMLOE.JILALONNJLE, num + num2));
				break;
			}
			}
		}
	}

	[IteratorStateMachine(typeof(EAELODBPFMH))]
	protected IEnumerator FCJDEAAHIDN(ENCNFDNCNNN FPGEFLMBLHH, float NEBCDGGKCNO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EAELODBPFMH(0)
		{
			model = FPGEFLMBLHH,
			delayTime = NEBCDGGKCNO
		};
	}
}
