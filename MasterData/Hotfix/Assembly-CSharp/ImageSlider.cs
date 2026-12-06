using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ImageSlider : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class LGPKEDPPDKM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ImageSlider _003C_003E4__this;

		private float _003Ctime_003E5__2;

		private float _003CstartValue_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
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
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public LGPKEDPPDKM(int _003C_003E1__state)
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
			ImageSlider imageSlider = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				imageSlider.AJFOPBEKJPA = true;
				_003Ctime_003E5__2 = 0f;
				_003CstartValue_003E5__3 = imageSlider.OPECJMCDENM;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ctime_003E5__2 += Time.deltaTime;
				break;
			}
			if (_003Ctime_003E5__2 < imageSlider.duration)
			{
				imageSlider.CCMEHKNONNM(Mathf.Lerp(_003CstartValue_003E5__3, imageSlider.JDDJFLGAFHK, _003Ctime_003E5__2 / imageSlider.duration));
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			imageSlider.CCMEHKNONNM(imageSlider.JDDJFLGAFHK);
			imageSlider.AJFOPBEKJPA = false;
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

	private Image PJBHGKJADPJ;

	[SerializeField]
	private float duration;

	private float OPECJMCDENM;

	private float JDDJFLGAFHK;

	private bool AJFOPBEKJPA;

	public ImageSlider()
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

	public void HEFNMPNECFI(float IMBDBDFDNLH, bool CAHNGHENMPE = false)
	{
		JDDJFLGAFHK = IMBDBDFDNLH;
		if (CAHNGHENMPE)
		{
			if (!AJFOPBEKJPA)
			{
				StartCoroutine(OHAMIOEFCIB());
			}
		}
		else
		{
			CCMEHKNONNM(JDDJFLGAFHK);
		}
	}

	private void CCMEHKNONNM(float IMBDBDFDNLH)
	{
		OPECJMCDENM = IMBDBDFDNLH;
		PJBHGKJADPJ.fillAmount = OPECJMCDENM;
	}

	[IteratorStateMachine(typeof(LGPKEDPPDKM))]
	private IEnumerator OHAMIOEFCIB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LGPKEDPPDKM(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Awake()
	{
		PJBHGKJADPJ = GetComponent<Image>();
	}
}
