using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollRectEx : ScrollRect
{
	[CompilerGenerated]
	private sealed class KCPNHDBDFBO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ScrollRectEx _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}
		}

		[DebuggerHidden]
		public KCPNHDBDFBO(int _003C_003E1__state)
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
			ScrollRectEx scrollRectEx = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (scrollRectEx.fadeInDuration <= 0.001f && scrollRectEx.firstDelay <= 0.001f && scrollRectEx.nextItemFadeIn <= 0.001f)
				{
					return false;
				}
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				int num2 = 0;
				foreach (Transform item in scrollRectEx.content.transform)
				{
					CanvasGroup component = item.GetComponent<CanvasGroup>();
					FLDPHCBCHLC.KHCAGBCHCJF(LDFDKFBCNIF: scrollRectEx.firstDelay + (float)num2 * scrollRectEx.nextItemFadeIn, PPJGFEAOAKE: component.GetComponent<RectTransform>(), FEJNILNCPEL: 0f, BHPNAHLMIHE: 1f, MKLGCENPBKL: scrollRectEx.fadeInDuration);
					num2++;
				}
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

	[CompilerGenerated]
	private sealed class LBCCKPMCEBH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float speed;

		public ScrollRectEx _003C_003E4__this;

		public int index;

		private bool _003CisScrolling_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAD*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAD*/;
			}
		}

		[DebuggerHidden]
		public LBCCKPMCEBH(int _003C_003E1__state)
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
			ScrollRectEx scrollRectEx = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_004e;
			}
			_003C_003E1__state = -1;
			_003CisScrolling_003E5__2 = true;
			goto IL_02cc;
			IL_02d7:
			scrollRectEx.StopMovement();
			scrollRectEx.UpdatePrevData();
			return false;
			IL_004e:
			if (!scrollRectEx.AMKJGNABEGM)
			{
				float num2 = 0f;
				if (index < 0)
				{
					num2 = (0f - Time.deltaTime) * speed;
				}
				else if (index > scrollRectEx.content.childCount)
				{
					num2 = Time.deltaTime * speed;
				}
				else
				{
					scrollRectEx.BKNBFELGHNJ = new Bounds(scrollRectEx.viewRect.rect.center, scrollRectEx.viewRect.rect.size);
					Bounds bounds = scrollRectEx.BDKIEEHNHGH(index - 1);
					float num3 = 0f;
					num3 = (scrollRectEx.horizontal ? (bounds.min.x - scrollRectEx.BKNBFELGHNJ.min.x) : (scrollRectEx.BKNBFELGHNJ.max.y - bounds.max.y));
					num3 -= (float)scrollRectEx.NOJDGLMNGDB;
					if (scrollRectEx.content.childCount >= 0)
					{
						if (num3 > 0f)
						{
							bounds = scrollRectEx.BDKIEEHNHGH(scrollRectEx.content.childCount - 1);
							if ((!scrollRectEx.horizontal && bounds.min.y > scrollRectEx.BKNBFELGHNJ.min.y) || (scrollRectEx.horizontal && bounds.max.x < scrollRectEx.BKNBFELGHNJ.max.x))
							{
								_003CisScrolling_003E5__2 = false;
								goto IL_02d7;
							}
						}
						else if (num3 < 0f)
						{
							bounds = scrollRectEx.BDKIEEHNHGH(0);
							if ((!scrollRectEx.horizontal && bounds.max.y < scrollRectEx.BKNBFELGHNJ.max.y) || (scrollRectEx.horizontal && bounds.min.x > scrollRectEx.BKNBFELGHNJ.min.x))
							{
								_003CisScrolling_003E5__2 = false;
								goto IL_02d7;
							}
						}
					}
					float num4 = Time.deltaTime * speed;
					if (Mathf.Abs(num3) < num4 || speed == 0f)
					{
						_003CisScrolling_003E5__2 = false;
						num2 = num3;
					}
					else
					{
						num2 = Mathf.Sign(num3) * num4;
					}
				}
				if (num2 != 0f)
				{
					Vector2 vector = (scrollRectEx.horizontal ? new Vector2(0f - num2, 0f) : new Vector2(0f, num2));
					scrollRectEx.content.anchoredPosition += vector;
					scrollRectEx.m_ContentStartPosition += vector;
				}
			}
			goto IL_02cc;
			IL_02cc:
			if (_003CisScrolling_003E5__2)
			{
				if (speed != 0f)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_004e;
			}
			goto IL_02d7;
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

	private Bounds BKNBFELGHNJ;

	private bool AMKJGNABEGM;

	private int JGMIBBMFDKC = -1;

	private float JBMLGDMNKAH;

	private bool JHOLBIFPKFB = true;

	public RectTransform lineViewPort;

	public float fadeInDuration;

	public float nextItemFadeIn;

	public float firstDelay;

	public Action OnDrugCallBack;

	private readonly Vector3[] JKBEIHODHAK = new Vector3[4];

	protected int NOJDGLMNGDB
	{
		get
		{
			if (JGMIBBMFDKC >= 0)
			{
				return JGMIBBMFDKC;
			}
			JGMIBBMFDKC = 0;
			if (content != null)
			{
				LayoutGroup component = content.GetComponent<LayoutGroup>();
				if (component != null)
				{
					JGMIBBMFDKC = (horizontal ? component.padding.left : component.padding.top);
				}
			}
			return JGMIBBMFDKC;
		}
	}

	public override void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		base.OnEndDrag(IKDKPBFGCLO);
		AMKJGNABEGM = false;
		JHOLBIFPKFB = false;
	}

	public void NBPHDFLEDKE(int JFDBEBMJNEE, float GMLNMKJCLGK = 0f)
	{
		if (content.childCount >= 0 && (JFDBEBMJNEE < 0 || JFDBEBMJNEE > content.childCount))
		{
			UnityEngine.Debug.LogWarningFormat("invalid index {0}", JFDBEBMJNEE);
		}
		else if (GMLNMKJCLGK < 0f)
		{
			UnityEngine.Debug.LogWarningFormat("invalid speed {0}", GMLNMKJCLGK);
		}
		else
		{
			StopAllCoroutines();
			StartCoroutine(HBPHKBLEKIH(JFDBEBMJNEE, GMLNMKJCLGK));
		}
	}

	private Bounds BDKIEEHNHGH(int JFDBEBMJNEE)
	{
		if (content == null)
		{
			return default;
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = viewRect.worldToLocalMatrix;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= content.childCount)
		{
			return default;
		}
		RectTransform rectTransform = content.GetChild(JFDBEBMJNEE) as RectTransform;
		if (rectTransform == null)
		{
			return default;
		}
		rectTransform.GetWorldCorners(JKBEIHODHAK);
		for (int i = 0; i < 4; i++)
		{
			Vector3 lhs = worldToLocalMatrix.MultiplyPoint3x4(JKBEIHODHAK[i]);
			vector = Vector3.Min(lhs, vector);
			vector2 = Vector3.Max(lhs, vector2);
		}
		Bounds result = new Bounds(vector, Vector3.zero);
		result.Encapsulate(vector2);
		return result;
	}

	[IteratorStateMachine(typeof(LBCCKPMCEBH))]
	private IEnumerator HBPHKBLEKIH(int JFDBEBMJNEE, float GMLNMKJCLGK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LBCCKPMCEBH(0)
		{
			_003C_003E4__this = this,
			index = JFDBEBMJNEE,
			speed = GMLNMKJCLGK
		};
	}

	public bool BPOEJJICJHD(RectTransform IIFNEBFEMAN)
	{
		if (IIFNEBFEMAN != null && lineViewPort != null)
		{
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(lineViewPort, IIFNEBFEMAN);
			if (horizontal)
			{
				if (bounds.center.x - lineViewPort.rect.x < 0.01f || bounds.center.x - lineViewPort.rect.width / 2f > 0.01f)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(KCPNHDBDFBO))]
	private IEnumerator CCCEDIBMMAM()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KCPNHDBDFBO(0)
		{
			_003C_003E4__this = this
		};
	}

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		base.OnBeginDrag(IKDKPBFGCLO);
		AMKJGNABEGM = true;
		StopAllCoroutines();
		StopMovement();
		OnDrugCallBack?.Invoke();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		StartCoroutine(CCCEDIBMMAM());
	}

	protected override void Start()
	{
		base.Start();
	}

	private void Update()
	{
		if (!JHOLBIFPKFB && !AMKJGNABEGM)
		{
			float num = (horizontal ? content.anchoredPosition.x : content.anchoredPosition.y);
			if ((int)Math.Abs(JBMLGDMNKAH - num) == 0)
			{
				JHOLBIFPKFB = true;
				JBMLGDMNKAH = num;
			}
			else
			{
				JBMLGDMNKAH = num;
			}
		}
	}
}
