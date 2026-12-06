using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiBoot")]
public class UtageUguiBoot : UguiView
{
	[CompilerGenerated]
	private sealed class EJDMLCGDFLJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiBoot _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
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
				/*Error near IL_0002: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public EJDMLCGDFLJ(int _003C_003E1__state)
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
			UtageUguiBoot utageUguiBoot = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (utageUguiBoot.isWaitSplashScreen)
				{
					goto IL_004e;
				}
				goto IL_0055;
			case 1:
				_003C_003E1__state = -1;
				goto IL_004e;
			case 2:
				_003C_003E1__state = -1;
				goto IL_009d;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_00cb;
				}
				IL_004e:
				if (!WrapperUnityVersion.IsFinishedSplashScreen())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0055;
				IL_00aa:
				if (!utageUguiBoot.isWaitBoot)
				{
					break;
				}
				goto IL_00cb;
				IL_0055:
				utageUguiBoot.Open();
				if ((bool)utageUguiBoot.fadeTextureStream)
				{
					utageUguiBoot.fadeTextureStream.gameObject.SetActive(value: true);
					utageUguiBoot.fadeTextureStream.Play();
					goto IL_009d;
				}
				goto IL_00aa;
				IL_00cb:
				if (utageUguiBoot.AFCNKFAELJK.IsWaitBootLoading)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				break;
				IL_009d:
				if (utageUguiBoot.fadeTextureStream.IsPlaying)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_00aa;
			}
			utageUguiBoot.Close();
			if (utageUguiBoot.isWaitDownLoad && utageUguiBoot.loadWait != null)
			{
				utageUguiBoot.loadWait.ALPOBPNGPCJ();
			}
			else
			{
				utageUguiBoot.title.Open();
			}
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

	[SerializeField]
	protected AdvEngine engine;

	public UguiFadeTextureStream fadeTextureStream;

	public UtageUguiTitle title;

	public UtageUguiLoadWait loadWait;

	public bool isWaitBoot;

	public bool isWaitDownLoad;

	public bool isWaitSplashScreen = true;

	public AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public virtual void Start()
	{
		title.gameObject.SetActive(value: false);
		StartCoroutine(BCINDAMLBIG());
	}

	[IteratorStateMachine(typeof(EJDMLCGDFLJ))]
	protected virtual IEnumerator BCINDAMLBIG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new EJDMLCGDFLJ(0)
		{
			_003C_003E4__this = this
		};
	}
}
