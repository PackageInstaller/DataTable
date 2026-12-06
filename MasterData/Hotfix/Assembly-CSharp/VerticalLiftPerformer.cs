using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Animations;

public class VerticalLiftPerformer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class JOOHKKHOCCB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VerticalLiftPerformer _003C_003E4__this;

		public bool up;

		private PositionConstraint _003CroleParentConstraint_003E5__2;

		private Transform _003Cm_transform_003E5__3;

		private Vector3 _003Cposition_003E5__4;

		private OILMPPCEINN _003CcommandInvoker_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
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
				_ = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public JOOHKKHOCCB(int _003C_003E1__state)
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
			VerticalLiftPerformer verticalLiftPerformer = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (verticalLiftPerformer.JKLMLNPNGKI != null)
				{
					_003CroleParentConstraint_003E5__2 = verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.LLCEPKCLHLM();
					_003CroleParentConstraint_003E5__2.translationAxis = Axis.Y;
					_003Cm_transform_003E5__3 = verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.FDDBKBEGBNL.parent;
					_003Cposition_003E5__4 = Vector3.zero;
					if (verticalLiftPerformer.JKLMLNPNGKI != null)
					{
						_003Cposition_003E5__4 = verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.FDDBKBEGBNL.position;
						_003CroleParentConstraint_003E5__2.constraintActive = true;
						ConstraintSource item = new ConstraintSource
						{
							sourceTransform = verticalLiftPerformer.m_RoleRoot,
							weight = 1f
						};
						_003CroleParentConstraint_003E5__2.SetSources(new List<ConstraintSource> { item });
						verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.FDDBKBEGBNL.SetParent(verticalLiftPerformer.m_RoleRoot);
						_003CcommandInvoker_003E5__5 = verticalLiftPerformer.JKLMLNPNGKI.IMGJCKONECM.NKGFNBPBCGI<OILMPPCEINN>();
						goto IL_012d;
					}
					verticalLiftPerformer.OKFLJFIDGIM.SetTrigger(up ? verticalLiftPerformer.triggerUp : verticalLiftPerformer.triggerDown);
					verticalLiftPerformer.OKFLJFIDGIM.Update(1f);
					verticalLiftPerformer.OKFLJFIDGIM.SetTrigger(up ? verticalLiftPerformer.triggerUp : verticalLiftPerformer.triggerDown);
					goto IL_0221;
				}
				verticalLiftPerformer.OKFLJFIDGIM.SetTrigger(up ? verticalLiftPerformer.triggerUp : verticalLiftPerformer.triggerDown);
				verticalLiftPerformer.OKFLJFIDGIM.Update(1f);
				verticalLiftPerformer.OKFLJFIDGIM.SetTrigger(up ? verticalLiftPerformer.triggerUp : verticalLiftPerformer.triggerDown);
				verticalLiftPerformer.CDNDGFCPGFK?.Play();
				_003C_003E2__current = null;
				_003C_003E1__state = 5;
				return true;
			case 1:
				_003C_003E1__state = -1;
				goto IL_012d;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0238;
			case 3:
				_003C_003E1__state = -1;
				goto IL_0238;
			case 4:
				_003C_003E1__state = -1;
				if (verticalLiftPerformer.JKLMLNPNGKI != null)
				{
					_003CroleParentConstraint_003E5__2.constraintActive = false;
					_003CroleParentConstraint_003E5__2.RemoveSource(0);
					verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.FDDBKBEGBNL.SetParent(_003Cm_transform_003E5__3);
					Vector3 vector = verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.FDDBKBEGBNL.position - _003Cposition_003E5__4;
					verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.FDDBKBEGBNL.position = _003Cposition_003E5__4;
					if (Mathf.Abs(verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.BMPKMJAHGJB.y - vector.y) > 1f)
					{
						verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.BMPKMJAHGJB = verticalLiftPerformer.JKLMLNPNGKI.JEMOHMDKCNI.BMPKMJAHGJB + vector;
					}
				}
				verticalLiftPerformer.ACOMHBOCJJH?.Invoke();
				_003CroleParentConstraint_003E5__2 = null;
				_003Cm_transform_003E5__3 = null;
				_003Cposition_003E5__4 = default;
				break;
			case 5:
				_003C_003E1__state = -1;
				goto IL_0408;
			case 6:
				_003C_003E1__state = -1;
				goto IL_0408;
			case 7:
				{
					_003C_003E1__state = -1;
					verticalLiftPerformer.ACOMHBOCJJH?.Invoke();
					break;
				}
				IL_0408:
				if (verticalLiftPerformer.OKFLJFIDGIM.IsInTransition(0) || !verticalLiftPerformer.OKFLJFIDGIM.GetCurrentAnimatorStateInfo(0).IsName(verticalLiftPerformer.idleState))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 6;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 7;
				return true;
				IL_0238:
				if (verticalLiftPerformer.OKFLJFIDGIM.IsInTransition(0) || !verticalLiftPerformer.OKFLJFIDGIM.GetCurrentAnimatorStateInfo(0).IsName(verticalLiftPerformer.idleState))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 4;
				return true;
				IL_012d:
				if (_003CcommandInvoker_003E5__5.KGMBFFGHNDI(verticalLiftPerformer.JKLMLNPNGKI.GPNEDNDNELJ))
				{
					verticalLiftPerformer.OKFLJFIDGIM.SetTrigger(up ? verticalLiftPerformer.triggerUp : verticalLiftPerformer.triggerDown);
					verticalLiftPerformer.OKFLJFIDGIM.Update(1f);
					verticalLiftPerformer.OKFLJFIDGIM.SetTrigger(up ? verticalLiftPerformer.triggerUp : verticalLiftPerformer.triggerDown);
					verticalLiftPerformer.CDNDGFCPGFK?.Play();
					_003CcommandInvoker_003E5__5 = null;
					goto IL_0221;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
				IL_0221:
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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
	private Transform m_RoleRoot;

	private Animator OKFLJFIDGIM;

	[SerializeField]
	private string triggerUp = "Up";

	[SerializeField]
	private string triggerDown = "Down";

	[SerializeField]
	private string triggerDownAwake = "AwakeDown";

	[SerializeField]
	private string triggerUpAwake = "AwakeUp";

	private string NPPEJFBBJME = "ResetUp";

	[SerializeField]
	private string idleState = "Idle";

	private ParticleSystem CDNDGFCPGFK;

	private Action ACOMHBOCJJH;

	private HCMEGELGGDA JKLMLNPNGKI;

	private void Awake()
	{
		OKFLJFIDGIM = gameObject.GetComponentInChildren<Animator>();
		CDNDGFCPGFK = GetComponentInChildren<ParticleSystem>();
	}

	public void PADJHECFOCO(bool PDOJHIHOJKC, HCMEGELGGDA APIIKFJDKKJ, Action JJKNCOLEFOO)
	{
		ACOMHBOCJJH = JJKNCOLEFOO;
		JKLMLNPNGKI = APIIKFJDKKJ;
		if (JKLMLNPNGKI != null)
		{
			JKLMLNPNGKI.DGALFMOKLOP();
		}
		StartCoroutine(NIDEGGDJLPB(PDOJHIHOJKC));
		Singleton<MessageSystemEx>.Instance.SendMessage(221042u, transform.position);
	}

	[IteratorStateMachine(typeof(JOOHKKHOCCB))]
	private IEnumerator NIDEGGDJLPB(bool PDOJHIHOJKC)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JOOHKKHOCCB(0)
		{
			_003C_003E4__this = this,
			up = PDOJHIHOJKC
		};
	}

	public void LJGMMCCJCNA(bool PDOJHIHOJKC)
	{
		if (!PDOJHIHOJKC)
		{
			OKFLJFIDGIM.SetTrigger(triggerDownAwake);
		}
		else
		{
			OKFLJFIDGIM.SetTrigger(NPPEJFBBJME);
		}
		float num = 1f / 60f;
		int num2 = (int)(5f / num);
		for (int i = 0; i < num2; i++)
		{
			OKFLJFIDGIM.Update(num);
		}
	}
}
