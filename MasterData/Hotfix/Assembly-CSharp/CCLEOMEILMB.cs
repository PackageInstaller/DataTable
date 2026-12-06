using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public static class CCLEOMEILMB
{
	[GFFHCFGPBIM]
	public delegate void MJALKFIJNCN(int JJDBINEHHEK);

	[GFFHCFGPBIM]
	public delegate void IOGAOFEDPCJ();

	[CompilerGenerated]
	private sealed class PJHKBMKDCAC
	{
		public Image image;

		public float floatStart;

		public Image bgImage;

		public float floatEnd;

		public IOGAOFEDPCJ finish;

		internal void LDDIOEKIBOK()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE3*/;
		}

		internal void CDCOPGKGKJH()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE3*/;
		}

		public PJHKBMKDCAC()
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

		internal void FNDPLBPFMLF()
		{
			image.fillAmount = floatStart;
			if (null != bgImage)
			{
				bgImage.fillAmount = 1f;
			}
		}

		internal void BIFCOGKABFI()
		{
			image.fillAmount = 0f;
			if (null != bgImage)
			{
				bgImage.fillAmount = floatEnd;
			}
		}
	}

	[CompilerGenerated]
	private sealed class BBDNHLLCAJF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float start;

		public float end;

		public Image image;

		public float duration;

		public IOGAOFEDPCJ finish;

		public MJALKFIJNCN levelup;

		private int _003Clevel_003E5__2;

		private int _003Cstart_level_003E5__3;

		private float _003Cduration_per_level_003E5__4;

		private int _003Ci_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public BBDNHLLCAJF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			float num2;
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (!(start < end))
				{
					break;
				}
				_003Clevel_003E5__2 = (int)end - (int)start;
				if (_003Clevel_003E5__2 == 0)
				{
					image.fillAmount = start - (float)(int)start;
					image.DOFillAmount(end - (float)(int)end, duration);
					if (finish != null)
					{
						_003C_003E2__current = new WaitForSeconds(duration);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003Cstart_level_003E5__3 = (int)start;
				_003Cduration_per_level_003E5__4 = duration / (end - start);
				float num3 = start - (float)_003Cstart_level_003E5__3;
				image.fillAmount = num3;
				image.DOFillAmount(1f, _003Cduration_per_level_003E5__4 * (1f - num3));
				_003C_003E2__current = new WaitForSeconds(_003Cduration_per_level_003E5__4 * (1f - num3));
				_003C_003E1__state = 3;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				finish();
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				if (levelup != null)
				{
					levelup(_003Cstart_level_003E5__3 + 1);
				}
				if (_003Clevel_003E5__2 > 1)
				{
					_003Ci_003E5__5 = 1;
					goto IL_0223;
				}
				goto IL_0234;
			case 4:
			{
				_003C_003E1__state = -1;
				if (levelup != null)
				{
					levelup(_003Cstart_level_003E5__3 + 1 + _003Ci_003E5__5);
				}
				int num = _003Ci_003E5__5 + 1;
				_003Ci_003E5__5 = num;
				goto IL_0223;
			}
			case 5:
				{
					_003C_003E1__state = -1;
					finish();
					break;
				}
				IL_0234:
				num2 = end - (float)(int)end;
				if (num2 > 0f)
				{
					image.fillAmount = 0f;
					image.DOFillAmount(num2, _003Cduration_per_level_003E5__4 * num2);
					if (finish != null)
					{
						_003C_003E2__current = new WaitForSeconds(_003Cduration_per_level_003E5__4 * num2);
						_003C_003E1__state = 5;
						return true;
					}
				}
				else
				{
					image.fillAmount = 0f;
					if (finish != null)
					{
						finish();
					}
				}
				break;
				IL_0223:
				if (_003Ci_003E5__5 < _003Clevel_003E5__2)
				{
					image.fillAmount = 0f;
					image.DOFillAmount(1f, _003Cduration_per_level_003E5__4);
					_003C_003E2__current = new WaitForSeconds(_003Cduration_per_level_003E5__4);
					_003C_003E1__state = 4;
					return true;
				}
				goto IL_0234;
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

	[CompilerGenerated]
	private sealed class FNFALDLPKKH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float start;

		public float end;

		public Slider slider;

		public float duration;

		public IOGAOFEDPCJ finish;

		public MJALKFIJNCN levelup;

		private int _003Clevel_003E5__2;

		private int _003Cstart_level_003E5__3;

		private float _003Cduration_per_level_003E5__4;

		private int _003Ci_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public FNFALDLPKKH(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			float num3;
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (!(start < end))
				{
					break;
				}
				_003Clevel_003E5__2 = (int)end - (int)start;
				if (_003Clevel_003E5__2 == 0)
				{
					slider.value = start - (float)(int)start;
					slider.DOValue(end - (float)(int)end, duration);
					if (finish != null)
					{
						_003C_003E2__current = new WaitForSeconds(duration);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003Cstart_level_003E5__3 = (int)start;
				_003Cduration_per_level_003E5__4 = duration / (end - start);
				float num2 = start - (float)_003Cstart_level_003E5__3;
				slider.value = num2;
				slider.DOValue(1f, _003Cduration_per_level_003E5__4 * (1f - num2));
				_003C_003E2__current = new WaitForSeconds(_003Cduration_per_level_003E5__4 * (1f - num2));
				_003C_003E1__state = 3;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				finish();
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				if (levelup != null)
				{
					levelup(_003Cstart_level_003E5__3 + 1);
				}
				if (_003Clevel_003E5__2 > 1)
				{
					_003Ci_003E5__5 = 1;
					goto IL_021e;
				}
				goto IL_022f;
			case 4:
			{
				_003C_003E1__state = -1;
				levelup(_003Cstart_level_003E5__3 + 1 + _003Ci_003E5__5);
				int num = _003Ci_003E5__5 + 1;
				_003Ci_003E5__5 = num;
				goto IL_021e;
			}
			case 5:
				{
					_003C_003E1__state = -1;
					finish();
					break;
				}
				IL_021e:
				if (_003Ci_003E5__5 < _003Clevel_003E5__2)
				{
					slider.value = 0f;
					slider.DOValue(1f, _003Cduration_per_level_003E5__4);
					_003C_003E2__current = new WaitForSeconds(_003Cduration_per_level_003E5__4);
					_003C_003E1__state = 4;
					return true;
				}
				goto IL_022f;
				IL_022f:
				num3 = end - (float)(int)end;
				if (num3 > 0f)
				{
					slider.value = 0f;
					slider.DOValue(num3, _003Cduration_per_level_003E5__4 * num3);
					if (finish != null)
					{
						_003C_003E2__current = new WaitForSeconds(_003Cduration_per_level_003E5__4 * num3);
						_003C_003E1__state = 5;
						return true;
					}
				}
				else
				{
					slider.value = 0f;
					if (finish != null)
					{
						finish();
					}
				}
				break;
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

	public static void DOOHKINKCBK(Image HOLIGFLIEDK, Image JMAFDANBOPK, float CONEILLICCH, float JCECOLIPJCB, float MKLGCENPBKL, MJALKFIJNCN KCKDBMNFJGE = null, IOGAOFEDPCJ IDHNLKIIHLM = null)
	{
		PJHKBMKDCAC CS_0024_003C_003E8__locals27 = new PJHKBMKDCAC();
		CS_0024_003C_003E8__locals27.image = HOLIGFLIEDK;
		CS_0024_003C_003E8__locals27.bgImage = JMAFDANBOPK;
		CS_0024_003C_003E8__locals27.finish = IDHNLKIIHLM;
		int num = Mathf.FloorToInt(CONEILLICCH);
		int num2 = Mathf.FloorToInt(JCECOLIPJCB);
		CS_0024_003C_003E8__locals27.floatStart = CONEILLICCH - (float)num;
		CS_0024_003C_003E8__locals27.floatEnd = JCECOLIPJCB - (float)num2;
		if (num2 > num)
		{
			float num3 = 1f - CS_0024_003C_003E8__locals27.floatStart;
			float num4 = CS_0024_003C_003E8__locals27.floatEnd;
			float num5 = (num3 + num4) / MKLGCENPBKL;
			float duration = num3 / num5;
			float duration2 = num4 / num5;
			Sequence s = DOTween.Sequence();
			s.AppendCallback(() =>
			{
				CS_0024_003C_003E8__locals27.image.fillAmount = CS_0024_003C_003E8__locals27.floatStart;
				if (null != CS_0024_003C_003E8__locals27.bgImage)
				{
					CS_0024_003C_003E8__locals27.bgImage.fillAmount = 1f;
				}
			});
			s.Append(CS_0024_003C_003E8__locals27.image.DOFillAmount(1f, duration).SetEase(Ease.Linear));
			s.AppendCallback(() =>
			{
				CS_0024_003C_003E8__locals27.image.fillAmount = 0f;
				if (null != CS_0024_003C_003E8__locals27.bgImage)
				{
					CS_0024_003C_003E8__locals27.bgImage.fillAmount = CS_0024_003C_003E8__locals27.floatEnd;
				}
			});
			s.Append(CS_0024_003C_003E8__locals27.image.DOFillAmount(CS_0024_003C_003E8__locals27.floatEnd, duration2).SetEase(Ease.Linear));
			s.AppendCallback(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xE3*/;
			});
			return;
		}
		if (CS_0024_003C_003E8__locals27.floatEnd == 0f)
		{
			CS_0024_003C_003E8__locals27.floatEnd = 1f;
		}
		CS_0024_003C_003E8__locals27.image.fillAmount = CS_0024_003C_003E8__locals27.floatStart;
		if (null != CS_0024_003C_003E8__locals27.bgImage)
		{
			CS_0024_003C_003E8__locals27.bgImage.fillAmount = CS_0024_003C_003E8__locals27.floatEnd;
		}
		CS_0024_003C_003E8__locals27.image.DOFillAmount(CS_0024_003C_003E8__locals27.floatEnd, MKLGCENPBKL).SetEase(Ease.Linear).OnComplete(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xE3*/;
		});
	}

	public static void PADJHECFOCO(Image HOLIGFLIEDK, float CONEILLICCH, float JCECOLIPJCB, float MKLGCENPBKL, MJALKFIJNCN KCKDBMNFJGE = null, IOGAOFEDPCJ IDHNLKIIHLM = null)
	{
		if (Mathf.Approximately(CONEILLICCH, JCECOLIPJCB))
		{
			HOLIGFLIEDK.fillAmount = 0f;
			IDHNLKIIHLM?.Invoke();
		}
		else
		{
			GameRoot.Instance.StartCoroutine(NLBOFICJFLP(HOLIGFLIEDK, CONEILLICCH, JCECOLIPJCB, MKLGCENPBKL, KCKDBMNFJGE, IDHNLKIIHLM));
		}
	}

	[IteratorStateMachine(typeof(FNFALDLPKKH))]
	public static IEnumerator NLBOFICJFLP(Slider LOIEODPGAPK, float CONEILLICCH, float JCECOLIPJCB, float MKLGCENPBKL, MJALKFIJNCN KCKDBMNFJGE, IOGAOFEDPCJ IDHNLKIIHLM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FNFALDLPKKH(0)
		{
			slider = LOIEODPGAPK,
			start = CONEILLICCH,
			end = JCECOLIPJCB,
			duration = MKLGCENPBKL,
			levelup = KCKDBMNFJGE,
			finish = IDHNLKIIHLM
		};
	}

	[IteratorStateMachine(typeof(BBDNHLLCAJF))]
	public static IEnumerator NLBOFICJFLP(Image HOLIGFLIEDK, float CONEILLICCH, float JCECOLIPJCB, float MKLGCENPBKL, MJALKFIJNCN KCKDBMNFJGE, IOGAOFEDPCJ IDHNLKIIHLM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new BBDNHLLCAJF(0)
		{
			image = HOLIGFLIEDK,
			start = CONEILLICCH,
			end = JCECOLIPJCB,
			duration = MKLGCENPBKL,
			levelup = KCKDBMNFJGE,
			finish = IDHNLKIIHLM
		};
	}

	public static void PADJHECFOCO(Slider LPGEACGCFFG, float CONEILLICCH, float JCECOLIPJCB, float MKLGCENPBKL, MJALKFIJNCN KCKDBMNFJGE = null, IOGAOFEDPCJ IDHNLKIIHLM = null)
	{
		if (Mathf.Approximately(CONEILLICCH, JCECOLIPJCB))
		{
			IDHNLKIIHLM?.Invoke();
		}
		else
		{
			GameRoot.Instance.StartCoroutine(NLBOFICJFLP(LPGEACGCFFG, CONEILLICCH, JCECOLIPJCB, MKLGCENPBKL, KCKDBMNFJGE, IDHNLKIIHLM));
		}
	}
}
