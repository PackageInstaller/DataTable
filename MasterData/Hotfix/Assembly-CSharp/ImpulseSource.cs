using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

[ExecuteAlways]
public class ImpulseSource : MonoBehaviour
{
	public enum CDFBJFCEBKC
	{
		Custom,
		Template
	}

	[CompilerGenerated]
	private sealed class BGOEJMEBFDB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ImpulseSource _003C_003E4__this;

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
					_ = (short)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF9*/;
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
					_ = (short)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xF9*/;
				}
			}
		}

		[DebuggerHidden]
		public BGOEJMEBFDB(int _003C_003E1__state)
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
			ImpulseSource impulseSource = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (impulseSource.delay > 0f)
				{
					_003C_003E2__current = new WaitForSeconds(impulseSource.delay);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 1:
				_003C_003E1__state = -1;
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			impulseSource.FPPMBFIHCFF();
			Singleton<MessageSystemEx>.Instance.SendMessage(221054u, impulseSource);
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
	private CDFBJFCEBKC type;

	public float force = 1f;

	public float delay;

	[SerializeField]
	[Space(6f)]
	private ImpulseSourceAsset m_TemplateSource;

	[SerializeField]
	[CinemachineImpulseDefinitionProperty]
	[Space(6f)]
	private CinemachineImpulseDefinition ImpulseDefinition;

	private void OnEnable()
	{
		StartCoroutine(OJIKFOOKFGI());
	}

	private void OnValidate()
	{
		if (type == CDFBJFCEBKC.Custom)
		{
			ImpulseDefinition?.OnValidate();
		}
	}

	public void CLCCMIDDDIO(Vector3 AMOBNGFOCBL, float NJPCFFBMAFP)
	{
		if (type == CDFBJFCEBKC.Custom && ImpulseDefinition != null)
		{
			ImpulseDefinition.CreateEvent(transform.position, AMOBNGFOCBL);
			ImpulseDefinition.m_AmplitudeGain = NJPCFFBMAFP;
		}
		FPPMBFIHCFF();
	}

	[IteratorStateMachine(typeof(BGOEJMEBFDB))]
	private IEnumerator OJIKFOOKFGI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BGOEJMEBFDB(0)
		{
			_003C_003E4__this = this
		};
	}

	public void FPPMBFIHCFF()
	{
		if (type == CDFBJFCEBKC.Custom)
		{
			ImpulseDefinition?.CreateEvent(transform.position, new Vector3(0f, 0f - force, 0f));
		}
		else if (type == CDFBJFCEBKC.Template && m_TemplateSource != null && m_TemplateSource.ImpulseDefinition != null)
		{
			m_TemplateSource.ImpulseDefinition.CreateEvent(transform.position, new Vector3(0f, 0f - force, 0f));
		}
	}
}
