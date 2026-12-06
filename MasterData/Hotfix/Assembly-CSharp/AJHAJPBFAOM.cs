using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using IWanna;
using UnityEngine;

public class AJHAJPBFAOM
{
	[CompilerGenerated]
	private sealed class EDKHAOJIALP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AJHAJPBFAOM _003C_003E4__this;

		private float _003CmaxLoadingProgress_003E5__2;

		private IEnumerator _003Chandler_003E5__3;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Expected F8, but got I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(double*)(nint)/*Error near IL_0004: Stack underflow*/ = (int)checked((byte)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Expected F8, but got I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(double*)(nint)/*Error near IL_0004: Stack underflow*/ = (int)checked((byte)/*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public EDKHAOJIALP(int _003C_003E1__state)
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
			AJHAJPBFAOM aJHAJPBFAOM = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				aJHAJPBFAOM.OAGOCGIFFLP.EFNODPDPDBH(0);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Resources.UnloadUnusedAssets();
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				aJHAJPBFAOM.OAGOCGIFFLP.EFNODPDPDBH(5);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				_003CmaxLoadingProgress_003E5__2 = 90f;
				_003Chandler_003E5__3 = aJHAJPBFAOM.OAGOCGIFFLP.ICGJEAKGOKI();
				goto IL_012b;
			case 4:
				_003C_003E1__state = -1;
				goto IL_012b;
			case 5:
				_003C_003E1__state = -1;
				GC.Collect();
				Resources.UnloadUnusedAssets();
				GC.Collect();
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				aJHAJPBFAOM.OAGOCGIFFLP.FNIOKFFFLFH();
				aJHAJPBFAOM.OAGOCGIFFLP.EFNODPDPDBH(100);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 7;
				return true;
			case 7:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_012b:
				if (_003Chandler_003E5__3 != null && _003Chandler_003E5__3.MoveNext())
				{
					if ((float)aJHAJPBFAOM.OAGOCGIFFLP.Progress < _003CmaxLoadingProgress_003E5__2)
					{
						float num2 = (float)aJHAJPBFAOM.OAGOCGIFFLP.Progress + Time.smoothDeltaTime * 25f;
						if (num2 > _003CmaxLoadingProgress_003E5__2)
						{
							num2 = _003CmaxLoadingProgress_003E5__2;
						}
						aJHAJPBFAOM.OAGOCGIFFLP.EFNODPDPDBH((int)num2);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 5;
				return true;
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

	public static AJHAJPBFAOM IMEHFOJFKKB;

	private StageBase OAGOCGIFFLP;

	public StageBase BPMPMKBOPDJ => OAGOCGIFFLP;

	public static DEOIBHBBLMJ EMLIFKNOFMP => IMEHFOJFKKB.BPMPMKBOPDJ?.StageDB;

	public void OKLKJLAPMGP()
	{
		OAGOCGIFFLP?.OKLKJLAPMGP();
	}

	public AJHAJPBFAOM()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public T DOEAHBKNDEB<T>(object PLIAKPIMEOB) where T : StageBase, new()
	{
		if (OAGOCGIFFLP != null)
		{
			LBMNNKIJNNM(OAGOCGIFFLP);
		}
		T val = (T)(OAGOCGIFFLP = new T());
		val.GKEEEMCJHEG(PLIAKPIMEOB);
		val.IEONIJGJMNH();
		GameWorld.Instance.StartCoroutine(MIOJDPAKIBI());
		return val;
	}

	[IteratorStateMachine(typeof(EDKHAOJIALP))]
	private IEnumerator MIOJDPAKIBI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new EDKHAOJIALP(0)
		{
			_003C_003E4__this = this
		};
	}

	public void LPGHBBNLIFA()
	{
		IMEHFOJFKKB = this;
	}

	public void FKBEHNIDJED()
	{
		LBMNNKIJNNM(OAGOCGIFFLP);
		OAGOCGIFFLP = null;
		IMEHFOJFKKB = null;
	}

	public void LBMNNKIJNNM(StageBase FGFDEEDIBAO)
	{
		FGFDEEDIBAO?.KAGOHILGKCA();
	}
}
