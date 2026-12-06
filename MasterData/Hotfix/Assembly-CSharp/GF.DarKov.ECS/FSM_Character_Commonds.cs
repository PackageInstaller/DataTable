using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Animancer;
using UnityEngine;

namespace GF.DarKov.ECS;

public class FSM_Character_Commonds : MonoBehaviour
{
	[Serializable]
	public class SimJoyStickInput
	{
		[CompilerGenerated]
		private sealed class PNDALHCBPOC : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SimJoyStickInput _003C_003E4__this;

			private float _003Celapsed_003E5__2;

			private float _003CcurrentAngle_003E5__3;

			private float _003CdeltaAngle_003E5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (double)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xFE34*/;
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
					_ = (double)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xFE34*/;
				}
			}

			[DebuggerHidden]
			public PNDALHCBPOC(int _003C_003E1__state)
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
				SimJoyStickInput simJoyStickInput = _003C_003E4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -1;
					goto IL_014f;
				}
				_003C_003E1__state = -1;
				goto IL_0021;
				IL_014f:
				if (_003Celapsed_003E5__2 < simJoyStickInput.duration)
				{
					float f = _003CcurrentAngle_003E5__3 * ((float)Math.PI / 180f);
					float x = Mathf.Cos(f);
					float y = Mathf.Sin(f);
					simJoyStickInput.CurrentInput = new Vector2(x, y);
					simJoyStickInput.CurrentInput = new Vector2(x, y);
					simJoyStickInput.action?.Invoke(simJoyStickInput.CurrentInput);
					Transform transform = simJoyStickInput.mono.transform;
					UnityEngine.Debug.DrawLine(transform.position, transform.position + new Vector3(simJoyStickInput.CurrentInput.x, 0f, simJoyStickInput.CurrentInput.y) * 2f, simJoyStickInput.debugColor);
					_003CcurrentAngle_003E5__3 += _003CdeltaAngle_003E5__4 * Time.deltaTime;
					if (_003CcurrentAngle_003E5__3 >= 360f)
					{
						_003CcurrentAngle_003E5__3 -= 360f;
					}
					_003Celapsed_003E5__2 += Time.deltaTime;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (!simJoyStickInput.loop)
				{
					return false;
				}
				goto IL_0021;
				IL_0021:
				_003Celapsed_003E5__2 = 0f;
				_003CcurrentAngle_003E5__3 = simJoyStickInput.startAngle;
				_003CdeltaAngle_003E5__4 = 360f / simJoyStickInput.duration;
				goto IL_014f;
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

		private Coroutine _simCoroutine;

		[Range(0f, 1f)]
		public float duration = 0.5f;

		public bool loop;

		public Color debugColor = Color.red;

		public float startAngle;

		private MonoBehaviour mono;

		private Action<Vector2> action;

		public Vector2 CurrentInput { get; private set; }

		public void BGFJHADGALL(MonoBehaviour LABLEGMFPDM, Action<Vector2> EKKHGACDHMG)
		{
			mono = LABLEGMFPDM;
			action = EKKHGACDHMG;
			GHFPIDPJKDM();
			_simCoroutine = LABLEGMFPDM.StartCoroutine(JGLFBBCAIEN());
		}

		public void GHFPIDPJKDM()
		{
			if (_simCoroutine != null)
			{
				mono.StopCoroutine(_simCoroutine);
				_simCoroutine = null;
			}
			CurrentInput = Vector2.zero;
		}

		[IteratorStateMachine(typeof(PNDALHCBPOC))]
		private IEnumerator JGLFBBCAIEN()
		{
			//yield-return decompiler failed: Could not find currentField
			return new PNDALHCBPOC(0)
			{
				_003C_003E4__this = this
			};
		}
	}

	[CompilerGenerated]
	private sealed class IDACKJKHLGG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FSM_Character_Commonds _003C_003E4__this;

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
				/*Error near IL_0003: Unknown opcode: 0xFE34*/;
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
				/*Error near IL_0003: Unknown opcode: 0xFE34*/;
			}
		}

		[DebuggerHidden]
		public IDACKJKHLGG(int _003C_003E1__state)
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
			FSM_Character_Commonds fSM_Character_Commonds = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				fSM_Character_Commonds.AGFOOEIJDHF.KOFHIBEDIJO.HAIABPHKMIA(LDIKKALICGJ: false);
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

	private NOIBENINIII AGFOOEIJDHF;

	public Vector2 direction = new Vector2(0f, 1f);

	public SimJoyStickInput simMoveInput;

	public SimJoyStickInput simFarwordInput;

	public string AniTag;

	public int layerIndex;

	public float fadeDuration;

	private KOGLJBPFAHL CMAJNHBPGNA => AGFOOEIJDHF?.DIMLPEDMIBI.NNGDJJABHDA;

	private void BGFJHADGALL()
	{
		simMoveInput.BGFJHADGALL(this, MEEEPGDIAEK);
	}

	private void LGBNOGIAJCC()
	{
		AGFOOEIJDHF.KOFHIBEDIJO.COGBCHDNIFL();
	}

	private void GENIBJPHOCE()
	{
		AGFOOEIJDHF.KOFHIBEDIJO.HAIABPHKMIA(LDIKKALICGJ: true);
	}

	[IteratorStateMachine(typeof(IDACKJKHLGG))]
	private IEnumerator PDPBHGNJDFF()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IDACKJKHLGG(0)
		{
			_003C_003E4__this = this
		};
	}

	private void EHCOFBMEIKA()
	{
		simFarwordInput.BGFJHADGALL(this, NMEMPNFCFNJ);
	}

	private void LBFEBPCDHIN()
	{
		BAGDELDIAIK bAGDELDIAIK = AGFOOEIJDHF.DIMLPEDMIBI.KEKHHLLMHOM;
		if (bAGDELDIAIK != null)
		{
			AnimancerState animancerState = bAGDELDIAIK.EFLNMFNCJEM(AniTag, layerIndex);
			animancerState.Time = 0f;
			bAGDELDIAIK.PADJHECFOCO(animancerState, layerIndex, fadeDuration);
		}
	}

	private void GEMOEBIKCMA()
	{
		AGFOOEIJDHF.KOFHIBEDIJO.DALGFFBNBCC();
	}

	private void FMCNECMHCIJ(Vector2 IMBDBDFDNLH)
	{
		AGFOOEIJDHF.KOFHIBEDIJO.FEEJPOONKEC(IMBDBDFDNLH);
	}

	private void MEEEPGDIAEK(Vector2 IMBDBDFDNLH)
	{
		direction = IMBDBDFDNLH;
		AGFOOEIJDHF.KOFHIBEDIJO.FEEJPOONKEC(direction);
	}

	private void Update()
	{
	}

	private void LKIFLPLCOGB()
	{
		AGFOOEIJDHF.KOFHIBEDIJO.BMIHLKDEJDB();
	}

	public void LPGHBBNLIFA(NOIBENINIII AGFOOEIJDHF)
	{
		this.AGFOOEIJDHF = AGFOOEIJDHF;
	}

	private void FJNFEIBCKGF()
	{
		AGFOOEIJDHF.KOFHIBEDIJO.FEEJPOONKEC(direction);
	}

	private void JGFKCBONKNK()
	{
		if (AGFOOEIJDHF.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB("IsMove"))
		{
			if (!AGFOOEIJDHF.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB("IsRun"))
			{
				AGFOOEIJDHF.KOFHIBEDIJO.LNKGGAMBIDN();
			}
			else
			{
				AGFOOEIJDHF.KOFHIBEDIJO.PODPJLKEOIK();
			}
		}
	}

	private void NMEMPNFCFNJ(Vector2 IMBDBDFDNLH)
	{
		AGFOOEIJDHF.KOFHIBEDIJO.MIFAMMMJPLH(IMBDBDFDNLH);
		AGFOOEIJDHF.HPMHAMDGPII.JMPFMEIHELG.NDAOGGFFPGD("InputForwardKey", IMBDBDFDNLH);
	}
}
