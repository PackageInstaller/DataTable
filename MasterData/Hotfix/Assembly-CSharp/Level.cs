using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public class Level : MonoSingleton<Level>
{
	[CompilerGenerated]
	private sealed class HBMGGHLHKHF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Level _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAE*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAE*/;
			}
		}

		[DebuggerHidden]
		public HBMGGHLHKHF(int _003C_003E1__state)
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
			Level level = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				Time.timeScale = 0f;
				MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.isPaused = true;
				_003C_003E2__current = new WaitForSecondsRealtime(level.BELDAPGMAEI);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Time.timeScale = 1f;
				MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.isPaused = false;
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

	[CompilerGenerated]
	private sealed class OKDGKEPCALN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Level _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((uint)((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] > 2u)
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
				if ((uint)((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] > 2u)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public OKDGKEPCALN(int _003C_003E1__state)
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
			Level level = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				Time.timeScale = 0.2f;
				_003C_003E2__current = new WaitForSecondsRealtime(level.BELDAPGMAEI);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Time.timeScale = 1f;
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

	public CinemachineBrain cinemachineBrain;

	private Room[] JAKMJNMKPHH;

	public bool isLastRoom;

	private float BELDAPGMAEI;

	private bool LDIKKALICGJ = true;

	private float IGGJIGCDGHA;

	public void LGBDIGJNPOM()
	{
		if (!LDIKKALICGJ)
		{
			StartCoroutine(CFCGNALCAKN());
		}
		else
		{
			LDIKKALICGJ = false;
		}
	}

	[IteratorStateMachine(typeof(HBMGGHLHKHF))]
	private IEnumerator GHLECOCMHFL()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HBMGGHLHKHF(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void Awake()
	{
		base.Awake();
		JAKMJNMKPHH = GetComponentsInChildren<Room>();
		Room[] jAKMJNMKPHH = JAKMJNMKPHH;
		for (int i = 0; i < jAKMJNMKPHH.Length; i++)
		{
			jAKMJNMKPHH[i].OnTriggerEnterEvent.AddListener(LGBDIGJNPOM);
		}
		BELDAPGMAEI = cinemachineBrain.m_DefaultBlend.m_Time;
	}

	[IteratorStateMachine(typeof(OKDGKEPCALN))]
	private IEnumerator CFCGNALCAKN()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OKDGKEPCALN(0)
		{
			_003C_003E4__this = this
		};
	}
}
