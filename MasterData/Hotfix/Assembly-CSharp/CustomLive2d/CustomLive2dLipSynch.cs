using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utage;

namespace CustomLive2d;

public class CustomLive2dLipSynch : LipSynchBase
{
	[CompilerGenerated]
	private sealed class CDABNACKKMH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CustomLive2dLipSynch _003C_003E4__this;

		public float endValue;

		public float endTime;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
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
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
		}

		[DebuggerHidden]
		public CDABNACKKMH(int _003C_003E1__state)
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
			CustomLive2dLipSynch customLive2dLipSynch = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (customLive2dLipSynch.MIMPFCJMPKP < endTime)
			{
				customLive2dLipSynch.KENCAHHFCJN.MouthOpening = endValue * customLive2dLipSynch.MIMPFCJMPKP / endTime;
				customLive2dLipSynch.MIMPFCJMPKP += Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			customLive2dLipSynch.KENCAHHFCJN.enabled = false;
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

	public float timeAfterStop = 0.2f;

	private CustomLive2dMouthController OINGEAGOEFI;

	private CustomLive2dAudioMouthInput GKOLDPGENGJ;

	private CustomLive2dAutoMouthInput LDANIOHHOLC;

	private CustomLive2dExpressionController OCMDNBHCBEH;

	private float OIGJEKOIJOM;

	private Coroutine ANHLKLMAPOJ;

	private float MIMPFCJMPKP;

	private CustomLive2dMouthController KENCAHHFCJN => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref OINGEAGOEFI);

	public CustomLive2dAudioMouthInput PFMGBJIDGNE => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref GKOLDPGENGJ);

	private CustomLive2dAutoMouthInput CHBJNOKBBNG => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref LDANIOHHOLC);

	private CustomLive2dExpressionController EOKMEBKMKNC => LHNGKALMHLN.MCJFCCOOKJM(gameObject, ref OCMDNBHCBEH);

	public void MFJOBGPEMCP()
	{
		if (EOKMEBKMKNC.CurrentExpressionIndex > -1 && EOKMEBKMKNC.ExpressionsList != null && EOKMEBKMKNC.CurrentExpressionIndex < EOKMEBKMKNC.ExpressionsList.ListExpression.Length)
		{
			CustomLive2dExpressionData customLive2dExpressionData = EOKMEBKMKNC.ExpressionsList.ListExpression[EOKMEBKMKNC.CurrentExpressionIndex];
			if (customLive2dExpressionData != null)
			{
				OIGJEKOIJOM = customLive2dExpressionData.MouthOpenValue;
			}
			else
			{
				OIGJEKOIJOM = 0f;
			}
		}
		else
		{
			OIGJEKOIJOM = 0f;
		}
	}

	[IteratorStateMachine(typeof(CDABNACKKMH))]
	private IEnumerator PNCJPIDOHIG(float JIOKLLGBMKC, float GMOBBPEAJFL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CDABNACKKMH(0)
		{
			_003C_003E4__this = this,
			endTime = JIOKLLGBMKC,
			endValue = GMOBBPEAJFL
		};
	}

	protected override void OnUpdateLipSync()
	{
		if (CheckVoiceLipSync() && PFMGBJIDGNE.PGKEDIPBHFK != AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.AOJBGEFOJKO)
		{
			PFMGBJIDGNE.PGKEDIPBHFK = AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.AOJBGEFOJKO;
		}
	}

	protected override void OnStartLipSync()
	{
		StopAllCoroutines();
		KENCAHHFCJN.enabled = true;
		LipSynchMode lipSynchMode = LipSynchMode;
		if (lipSynchMode == LipSynchMode.Voice)
		{
			PFMGBJIDGNE.enabled = true;
			CHBJNOKBBNG.enabled = false;
		}
		else
		{
			PFMGBJIDGNE.enabled = false;
			CHBJNOKBBNG.enabled = true;
		}
		MFJOBGPEMCP();
	}

	protected override void OnStopLipSync()
	{
		MIMPFCJMPKP = 0f;
		StartCoroutine(PNCJPIDOHIG(timeAfterStop, OIGJEKOIJOM));
		PFMGBJIDGNE.enabled = false;
		CHBJNOKBBNG.enabled = false;
	}

	private void Awake()
	{
		KENCAHHFCJN.enabled = false;
		PFMGBJIDGNE.enabled = false;
		CHBJNOKBBNG.enabled = false;
	}

	protected override bool CheckVoiceLipSync()
	{
		//IL_001b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
		if ((int)/*Error near IL_001d: Stack underflow*/ == 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0020: Stack underflow*/;
		/*Error near IL_0020: Unknown opcode: 0xEA*/;
	}
}
