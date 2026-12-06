using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BubbleCellAni : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class HBOPJKCMNAC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BubbleCellAni _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public HBOPJKCMNAC(int _003C_003E1__state)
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
			BubbleCellAni CS_0024_003C_003E8__locals15 = _003C_003E4__this;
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
			{
				_003C_003E1__state = -1;
				RectTransform obj = CS_0024_003C_003E8__locals15.transform as RectTransform;
				float width = obj.rect.width;
				float height = obj.rect.height;
				CS_0024_003C_003E8__locals15.JKGFILGFJEF.preferredWidth = 0f;
				CS_0024_003C_003E8__locals15.JKGFILGFJEF.preferredHeight = 0f;
				FLDPHCBCHLC.BKEFJIPAPEF(CS_0024_003C_003E8__locals15.ANLHMGGEIIN, CS_0024_003C_003E8__locals15.CCNALBAPDMO, width, CS_0024_003C_003E8__locals15.AniTime).SetEase(Ease.InSine).OnComplete(() =>
				{
					CS_0024_003C_003E8__locals15.JKGFILGFJEF.preferredWidth = -1f;
					CS_0024_003C_003E8__locals15.DOBGCNIGHBB.alpha = 1f;
				});
				FLDPHCBCHLC.BKEFJIPAPEF(CS_0024_003C_003E8__locals15.DNLPLJBFCJE, CS_0024_003C_003E8__locals15.CMEDHBLKGCP, height, CS_0024_003C_003E8__locals15.AniTime).SetEase(Ease.InSine).OnComplete(() =>
				{
					CS_0024_003C_003E8__locals15.JKGFILGFJEF.preferredHeight = -1f;
					CS_0024_003C_003E8__locals15.DOBGCNIGHBB.alpha = 1f;
				});
				CS_0024_003C_003E8__locals15.DOBGCNIGHBB.DOFade(1f, CS_0024_003C_003E8__locals15.AniTime);
				return false;
			}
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

	public float AniTime = 0.1f;

	private LayoutElement JKGFILGFJEF;

	private Animation NGGAGLCLPCC;

	private CanvasGroup DOBGCNIGHBB;

	private void Awake()
	{
		JKGFILGFJEF = GetComponent<LayoutElement>();
		NGGAGLCLPCC = GetComponent<Animation>();
		DOBGCNIGHBB = GetComponent<CanvasGroup>();
	}

	private void CMEDHBLKGCP(float IMBDBDFDNLH)
	{
		JKGFILGFJEF.preferredHeight = IMBDBDFDNLH;
	}

	private void CCNALBAPDMO(float IMBDBDFDNLH)
	{
		JKGFILGFJEF.preferredWidth = IMBDBDFDNLH;
	}

	private float DNLPLJBFCJE()
	{
		return JKGFILGFJEF.preferredHeight;
	}

	private float ANLHMGGEIIN()
	{
		return JKGFILGFJEF.preferredWidth;
	}

	private void OnEnable()
	{
		DOBGCNIGHBB.alpha = 1f;
	}

	[CompilerGenerated]
	private void BMKBMDJFBHP()
	{
		JKGFILGFJEF.preferredHeight = -1f;
		DOBGCNIGHBB.alpha = 1f;
	}

	[CompilerGenerated]
	private void LBCGBGNGFOH()
	{
		JKGFILGFJEF.preferredWidth = -1f;
		DOBGCNIGHBB.alpha = 1f;
	}

	public void FJEIAKPMJMK(float NPCFOODEEHO = 0f)
	{
		DOBGCNIGHBB.alpha = 0f;
		StartCoroutine(HKFFJMDINEM());
	}

	[IteratorStateMachine(typeof(HBOPJKCMNAC))]
	private IEnumerator HKFFJMDINEM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HBOPJKCMNAC(0)
		{
			_003C_003E4__this = this
		};
	}
}
