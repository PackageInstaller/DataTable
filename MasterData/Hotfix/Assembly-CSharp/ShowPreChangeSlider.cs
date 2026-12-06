using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[DisallowMultipleComponent]
public class ShowPreChangeSlider : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NFMACMNCCIO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ShowPreChangeSlider _003C_003E4__this;

		public Action onComplete;

		private float _003Ctime_003E5__2;

		private float _003CstartValue_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((short)(/*Error near IL_0003: Stack underflow*/ >> unchecked((int)/*Error near IL_0003: Stack underflow*/))))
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)checked((short)(/*Error near IL_0003: Stack underflow*/ >> unchecked((int)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NFMACMNCCIO(int _003C_003E1__state)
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
			ShowPreChangeSlider showPreChangeSlider = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctime_003E5__2 = 0f;
				_003CstartValue_003E5__3 = showPreChangeSlider.IMBDBDFDNLH;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ctime_003E5__2 += Time.deltaTime;
				break;
			}
			if (_003Ctime_003E5__2 < showPreChangeSlider.applyTime)
			{
				float num2 = _003Ctime_003E5__2 / showPreChangeSlider.applyTime;
				showPreChangeSlider.IMBDBDFDNLH = showPreChangeSlider.PGMLDKCMECP * num2 + _003CstartValue_003E5__3 * (1f - num2);
				showPreChangeSlider.FFEPMHOEBGL();
				showPreChangeSlider.NLGHKEIMJDB?.Invoke(showPreChangeSlider.IMBDBDFDNLH);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			showPreChangeSlider.IMBDBDFDNLH = showPreChangeSlider.PGMLDKCMECP;
			showPreChangeSlider.NLGHKEIMJDB?.Invoke(showPreChangeSlider.IMBDBDFDNLH);
			showPreChangeSlider.FFEPMHOEBGL();
			onComplete?.Invoke();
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
	private RectTransform fillTransform;

	[SerializeField]
	private RectTransform decreaseTransform;

	[SerializeField]
	private RectTransform increaseTransform;

	[SerializeField]
	[Header("数值应用时间")]
	private float applyTime;

	[Range(0f, 1f)]
	private float IMBDBDFDNLH;

	[Range(0f, 1f)]
	private float PGMLDKCMECP;

	private Action<float> NLGHKEIMJDB;

	private void AKFHPOCIHLG()
	{
		if (fillTransform != null)
		{
			fillTransform.anchoredPosition = Vector2.zero;
		}
		if (increaseTransform != null)
		{
			increaseTransform.anchoredPosition = Vector2.zero;
		}
		if (decreaseTransform != null)
		{
			decreaseTransform.anchoredPosition = Vector2.zero;
		}
	}

	public ShowPreChangeSlider()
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

	private void OnEnable()
	{
		if (fillTransform == null)
		{
			enabled = false;
		}
		else
		{
			fillTransform.anchoredPosition = Vector2.zero;
		}
	}

	public void HEFNMPNECFI(float IMBDBDFDNLH, float PGMLDKCMECP)
	{
		this.IMBDBDFDNLH = Mathf.Clamp01(IMBDBDFDNLH);
		this.PGMLDKCMECP = Mathf.Clamp01(PGMLDKCMECP);
		FFEPMHOEBGL();
		NLGHKEIMJDB?.Invoke(IMBDBDFDNLH);
	}

	private void FFEPMHOEBGL()
	{
		increaseTransform.KJKHOEOBEPE(JLDANEKNAAH: false);
		decreaseTransform.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (IMBDBDFDNLH > PGMLDKCMECP)
		{
			if (fillTransform != null)
			{
				fillTransform.anchorMin = new Vector2(0f, 0f);
				fillTransform.anchorMax = new Vector2(PGMLDKCMECP, 1f);
			}
			if (decreaseTransform != null)
			{
				decreaseTransform.anchorMin = new Vector2(PGMLDKCMECP, 0f);
				decreaseTransform.anchorMax = new Vector2(IMBDBDFDNLH, 1f);
				decreaseTransform.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		else if (IMBDBDFDNLH < PGMLDKCMECP)
		{
			if (fillTransform != null)
			{
				fillTransform.anchorMin = new Vector2(0f, 0f);
				fillTransform.anchorMax = new Vector2(IMBDBDFDNLH, 1f);
			}
			if (increaseTransform != null)
			{
				increaseTransform.anchorMin = new Vector2(IMBDBDFDNLH, 0f);
				increaseTransform.anchorMax = new Vector2(PGMLDKCMECP, 1f);
				increaseTransform.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		else if (fillTransform != null)
		{
			fillTransform.anchorMin = new Vector2(0f, 0f);
			fillTransform.anchorMax = new Vector2(IMBDBDFDNLH, 1f);
		}
	}

	[IteratorStateMachine(typeof(NFMACMNCCIO))]
	private IEnumerator GLPEGKJBOJN(Action NBMEINEPCOJ = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NFMACMNCCIO(0)
		{
			_003C_003E4__this = this,
			onComplete = NBMEINEPCOJ
		};
	}

	private void OnValidate()
	{
		AKFHPOCIHLG();
		FFEPMHOEBGL();
	}

	public void KHHAIAPMDAF(Action NBMEINEPCOJ = null)
	{
		if (Mathf.Abs(PGMLDKCMECP - IMBDBDFDNLH) < 1E-06f || applyTime <= 0f)
		{
			IMBDBDFDNLH = PGMLDKCMECP;
			FFEPMHOEBGL();
			NLGHKEIMJDB?.Invoke(IMBDBDFDNLH);
			NBMEINEPCOJ?.Invoke();
		}
		else
		{
			StartCoroutine(GLPEGKJBOJN(NBMEINEPCOJ));
		}
	}

	public void AFCECCHEKAL(Action<float> JJKNCOLEFOO)
	{
		NLGHKEIMJDB = JJKNCOLEFOO;
	}
}
