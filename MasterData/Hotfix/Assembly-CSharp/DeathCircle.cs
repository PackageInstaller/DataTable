using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class DeathCircle : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GMJKKIFJLJJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DeathCircle _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xCF*/;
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
				((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xCF*/;
			}
		}

		[DebuggerHidden]
		public GMJKKIFJLJJ(int _003C_003E1__state)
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
			DeathCircle CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				CS_0024_003C_003E8__locals10.LJCDACMECBD.isActive.SetValue(new BoolParameter(value: true));
				CS_0024_003C_003E8__locals10.LJCDACMECBD.Center.SetValue(new Vector2Parameter(Camera.main.WorldToScreenPoint(CS_0024_003C_003E8__locals10.transform.position) / new Vector2(Screen.width, Screen.height)));
				CS_0024_003C_003E8__locals10.LJCDACMECBD.Radius.SetValue(new FloatParameter(CS_0024_003C_003E8__locals10.maxRadius));
				DOTween.To(() => CS_0024_003C_003E8__locals10.LJCDACMECBD.Radius.value, (float MDLJCPCEJCM) =>
				{
					CS_0024_003C_003E8__locals10.LJCDACMECBD.Radius.value = MDLJCPCEJCM;
				}, CS_0024_003C_003E8__locals10.minRadius, CS_0024_003C_003E8__locals10.durationOutToIn);
				_003C_003E2__current = new WaitForSeconds(CS_0024_003C_003E8__locals10.durationOutToIn);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class JJIANHLNNGG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DeathCircle _003C_003E4__this;

		public float _durationOutToIn;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public JJIANHLNNGG(int _003C_003E1__state)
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
			DeathCircle CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				CS_0024_003C_003E8__locals8.LJCDACMECBD.isActive.SetValue(new BoolParameter(value: true));
				CS_0024_003C_003E8__locals8.LJCDACMECBD.Center.SetValue(new Vector2Parameter(Camera.main.WorldToScreenPoint(CS_0024_003C_003E8__locals8.transform.position) / new Vector2(Screen.width, Screen.height)));
				CS_0024_003C_003E8__locals8.LJCDACMECBD.Radius.SetValue(new FloatParameter(CS_0024_003C_003E8__locals8.maxRadius));
				DOTween.To(() => CS_0024_003C_003E8__locals8.LJCDACMECBD.Radius.value, (float MDLJCPCEJCM) =>
				{
					CS_0024_003C_003E8__locals8.LJCDACMECBD.Radius.value = MDLJCPCEJCM;
				}, CS_0024_003C_003E8__locals8.minRadius, _durationOutToIn);
				_003C_003E2__current = new WaitForSeconds(_durationOutToIn);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class KBFBMFDAPLC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DeathCircle _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (long)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xCF*/;
				}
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
				checked
				{
					_ = (long)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xCF*/;
				}
			}
		}

		[DebuggerHidden]
		public KBFBMFDAPLC(int _003C_003E1__state)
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
			DeathCircle CS_0024_003C_003E8__locals11 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				CS_0024_003C_003E8__locals11.LJCDACMECBD.Center.SetValue(new Vector2Parameter(Camera.main.WorldToScreenPoint(CS_0024_003C_003E8__locals11.transform.position) / new Vector2(Screen.width, Screen.height)));
				CS_0024_003C_003E8__locals11.LJCDACMECBD.Radius.SetValue(new FloatParameter(CS_0024_003C_003E8__locals11.minRadius));
				CS_0024_003C_003E8__locals11.LJCDACMECBD.isActive.SetValue(new BoolParameter(value: true));
				DOTween.To(() => CS_0024_003C_003E8__locals11.LJCDACMECBD.Radius.value, (float MDLJCPCEJCM) =>
				{
					CS_0024_003C_003E8__locals11.LJCDACMECBD.Radius.value = MDLJCPCEJCM;
				}, CS_0024_003C_003E8__locals11.maxRadius, CS_0024_003C_003E8__locals11.durationInToOut);
				_003C_003E2__current = new WaitForSeconds(CS_0024_003C_003E8__locals11.durationInToOut);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				CS_0024_003C_003E8__locals11.LJCDACMECBD.isActive.SetValue(new BoolParameter(value: false));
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

	private Volume NGIIIJKBPKB;

	private CircleVolumeComponent LJCDACMECBD;

	public float maxRadius = 1f;

	public float minRadius;

	public float durationInToOut = 0.5f;

	public float durationOutToIn = 1f;

	[CompilerGenerated]
	private float OBAJFJADOII()
	{
		return LJCDACMECBD.Radius.value;
	}

	[CompilerGenerated]
	private void LPAJKAIMOLF(float MDLJCPCEJCM)
	{
		LJCDACMECBD.Radius.value = MDLJCPCEJCM;
	}

	[CompilerGenerated]
	private float JHKDKFNAGJC()
	{
		return LJCDACMECBD.Radius.value;
	}

	public void CAGNCOKLOIN()
	{
		if (LJCDACMECBD == null)
		{
			NGIIIJKBPKB = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.volume;
			for (int i = 0; i < NGIIIJKBPKB.profile.components.Count; i++)
			{
				if (NGIIIJKBPKB.profile.components.get_Item(i).GetType() == typeof(CircleVolumeComponent))
				{
					LJCDACMECBD = NGIIIJKBPKB.profile.components.get_Item(i) as CircleVolumeComponent;
				}
			}
		}
		LJCDACMECBD.Radius.SetValue(new FloatParameter(0f));
	}

	private void Start()
	{
		NGIIIJKBPKB = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.volume;
		for (int i = 0; i < NGIIIJKBPKB.profile.components.Count; i++)
		{
			if (NGIIIJKBPKB.profile.components.get_Item(i).GetType() == typeof(CircleVolumeComponent))
			{
				LJCDACMECBD = NGIIIJKBPKB.profile.components.get_Item(i) as CircleVolumeComponent;
			}
		}
	}

	[CompilerGenerated]
	private float DDFPLAIALEB()
	{
		return LJCDACMECBD.Radius.value;
	}

	[CompilerGenerated]
	private void NOFKHOABNJE(float MDLJCPCEJCM)
	{
		LJCDACMECBD.Radius.value = MDLJCPCEJCM;
	}

	[IteratorStateMachine(typeof(GMJKKIFJLJJ))]
	public IEnumerator NFGADICJHDC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GMJKKIFJLJJ(0)
		{
			_003C_003E4__this = this
		};
	}

	public void FKBEHNIDJED()
	{
		LJCDACMECBD.Dispose();
	}

	[IteratorStateMachine(typeof(KBFBMFDAPLC))]
	public IEnumerator OFGBNBDECBN()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KBFBMFDAPLC(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(JJIANHLNNGG))]
	public IEnumerator NFGADICJHDC(float APPLKDLKANP)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JJIANHLNNGG(0)
		{
			_003C_003E4__this = this,
			_durationOutToIn = APPLKDLKANP
		};
	}

	[CompilerGenerated]
	private void EGCMLIBDLFJ(float MDLJCPCEJCM)
	{
		LJCDACMECBD.Radius.value = MDLJCPCEJCM;
	}
}
