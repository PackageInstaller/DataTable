using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LogEngine;
using Spine;
using UnityEngine;

public class UIGuildWarFastBattleSpineAnimation : MonoBehaviour
{
	[Serializable]
	private class SpineAnimationSequence
	{
		[Header("动画名")]
		public string animationName;

		[Header("动画速度")]
		public float animationSpeed = 1f;

		[Header("是否循环")]
		public bool isLoop;

		[Header("持续时间(循环动画用，非循环动画为延迟时间)")]
		public float time = 1f;
	}

	[CompilerGenerated]
	private sealed class EOBLAIAHOAN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UIGuildWarFastBattleSpineAnimation _003C_003E4__this;

		public Action onComplete;

		public SpineAnimationSequence[] animationSequence;

		private int _003Ci_003E5__2;

		private SpineAnimationSequence _003Cinfo_003E5__3;

		private TrackEntry _003Centry_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFB*/;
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
				/*Error near IL_0002: Unknown opcode: 0xFB*/;
			}
		}

		[DebuggerHidden]
		public EOBLAIAHOAN(int _003C_003E1__state)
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
			UIGuildWarFastBattleSpineAnimation uIGuildWarFastBattleSpineAnimation = _003C_003E4__this;
			int num2;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_0046;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0046;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0118;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_015d;
				}
				IL_0046:
				if (uIGuildWarFastBattleSpineAnimation.DHBGLLGMPDB)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (uIGuildWarFastBattleSpineAnimation.BMDPNPNHGGK == null)
				{
					LoggerHelper.Info("<color=red>加载的资源为空，无法播放动画</color>");
					onComplete?.Invoke();
					return false;
				}
				if (animationSequence == null)
				{
					onComplete?.Invoke();
					return false;
				}
				_003Ci_003E5__2 = 0;
				goto IL_017b;
				IL_015d:
				_003Cinfo_003E5__3 = null;
				_003Centry_003E5__4 = null;
				num2 = _003Ci_003E5__2 + 1;
				_003Ci_003E5__2 = num2;
				goto IL_017b;
				IL_0125:
				if (_003Cinfo_003E5__3.time > 0f)
				{
					_003C_003E2__current = new WaitForSeconds(_003Cinfo_003E5__3.time);
					_003C_003E1__state = 3;
					return true;
				}
				goto IL_015d;
				IL_0118:
				if (!_003Centry_003E5__4.IsComplete)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_0125;
				IL_017b:
				if (_003Ci_003E5__2 < animationSequence.Length)
				{
					_003Cinfo_003E5__3 = animationSequence[_003Ci_003E5__2];
					_003Centry_003E5__4 = uIGuildWarFastBattleSpineAnimation.BMDPNPNHGGK.PADJHECFOCO(_003Cinfo_003E5__3.animationName, _003Cinfo_003E5__3.isLoop);
					uIGuildWarFastBattleSpineAnimation.BMDPNPNHGGK.GMLNMKJCLGK = _003Cinfo_003E5__3.animationSpeed;
					if (!_003Cinfo_003E5__3.isLoop)
					{
						goto IL_0118;
					}
					goto IL_0125;
				}
				onComplete?.Invoke();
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

	[SerializeField]
	private SpineAnimationSequence[] victoryAnimationSequences;

	[SerializeField]
	private SpineAnimationSequence[] failureAnimationSequences;

	private GFSpineUI BMDPNPNHGGK;

	private bool DHBGLLGMPDB;

	[IteratorStateMachine(typeof(EOBLAIAHOAN))]
	private IEnumerator GOJOBBKMKAB(SpineAnimationSequence[] MMOIJHKFGJH, Action NBMEINEPCOJ = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EOBLAIAHOAN(0)
		{
			_003C_003E4__this = this,
			animationSequence = MMOIJHKFGJH,
			onComplete = NBMEINEPCOJ
		};
	}

	public void KIIGADALIKD(Action NBMEINEPCOJ = null)
	{
		StartCoroutine(GOJOBBKMKAB(victoryAnimationSequences, NBMEINEPCOJ));
	}

	public UIGuildWarFastBattleSpineAnimation()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PKBOPPHBMCE(GFSpineUI ENLMGGLOEFO)
	{
		BMDPNPNHGGK = ENLMGGLOEFO;
		if (BMDPNPNHGGK != null)
		{
			BMDPNPNHGGK.transform.SetParent(transform, worldPositionStays: false);
		}
	}

	public void LGHBDFADPPD()
	{
		BMDPNPNHGGK = null;
	}

	private void OnDestroy()
	{
		LGHBDFADPPD();
	}

	public GFSpineUI KBDKKIBILPH()
	{
		return BMDPNPNHGGK;
	}

	public void KFPPMHFFKPK(Action NBMEINEPCOJ = null)
	{
		StartCoroutine(GOJOBBKMKAB(failureAnimationSequences, NBMEINEPCOJ));
	}
}
