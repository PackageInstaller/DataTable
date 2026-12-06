using System.Globalization;
using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening;

public static class DOTweenModuleUI
{
	public static class Utils
	{
		public static Vector2 SwitchToRectTransform(RectTransform from, RectTransform to)
		{
			Vector2 vector = new Vector2(from.rect.width * 0.5f + from.rect.xMin, from.rect.height * 0.5f + from.rect.yMin);
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, from.position);
			screenPoint += vector;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(to, screenPoint, null, out var localPoint);
			Vector2 vector2 = new Vector2(to.rect.width * 0.5f + to.rect.xMin, to.rect.height * 0.5f + to.rect.yMin);
			return to.anchoredPosition + localPoint - vector2;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public CanvasGroup target;

		public _003C_003Ec__DisplayClass0_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal float _003CDOFade_003Eb__0()
		{
			return target.alpha;
		}

		internal void _003CDOFade_003Eb__1(float x)
		{
			target.alpha = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public Graphic target;

		public _003C_003Ec__DisplayClass1_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOColor_003Eb__0()
		{
			return target.color;
		}

		internal void _003CDOColor_003Eb__1(Color x)
		{
			target.color = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public Graphic target;

		public _003C_003Ec__DisplayClass2_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOFade_003Eb__0()
		{
			return target.color;
		}

		internal void _003CDOFade_003Eb__1(Color x)
		{
			target.color = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public Image target;

		public _003C_003Ec__DisplayClass3_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOColor_003Eb__0()
		{
			return target.color;
		}

		internal void _003CDOColor_003Eb__1(Color x)
		{
			target.color = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public Image target;

		public _003C_003Ec__DisplayClass4_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOFade_003Eb__0()
		{
			return target.color;
		}

		internal void _003CDOFade_003Eb__1(Color x)
		{
			target.color = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public Image target;

		public _003C_003Ec__DisplayClass5_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal float _003CDOFillAmount_003Eb__0()
		{
			return target.fillAmount;
		}

		internal void _003CDOFillAmount_003Eb__1(float x)
		{
			target.fillAmount = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public LayoutElement target;

		public _003C_003Ec__DisplayClass7_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOFlexibleSize_003Eb__0()
		{
			return new Vector2(target.flexibleWidth, target.flexibleHeight);
		}

		internal void _003CDOFlexibleSize_003Eb__1(Vector2 x)
		{
			target.flexibleWidth = x.x;
			target.flexibleHeight = x.y;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public LayoutElement target;

		public _003C_003Ec__DisplayClass8_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOMinSize_003Eb__0()
		{
			return new Vector2(target.minWidth, target.minHeight);
		}

		internal void _003CDOMinSize_003Eb__1(Vector2 x)
		{
			target.minWidth = x.x;
			target.minHeight = x.y;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public LayoutElement target;

		public _003C_003Ec__DisplayClass9_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOPreferredSize_003Eb__0()
		{
			return new Vector2(target.preferredWidth, target.preferredHeight);
		}

		internal void _003CDOPreferredSize_003Eb__1(Vector2 x)
		{
			target.preferredWidth = x.x;
			target.preferredHeight = x.y;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public Outline target;

		public _003C_003Ec__DisplayClass10_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOColor_003Eb__0()
		{
			return target.effectColor;
		}

		internal void _003CDOColor_003Eb__1(Color x)
		{
			target.effectColor = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public Outline target;

		public _003C_003Ec__DisplayClass11_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOFade_003Eb__0()
		{
			return target.effectColor;
		}

		internal void _003CDOFade_003Eb__1(Color x)
		{
			target.effectColor = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public Outline target;

		public _003C_003Ec__DisplayClass12_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOScale_003Eb__0()
		{
			return target.effectDistance;
		}

		internal void _003CDOScale_003Eb__1(Vector2 x)
		{
			target.effectDistance = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass13_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOAnchorPos_003Eb__0()
		{
			return target.anchoredPosition;
		}

		internal void _003CDOAnchorPos_003Eb__1(Vector2 x)
		{
			target.anchoredPosition = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass14_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOAnchorPosX_003Eb__0()
		{
			return target.anchoredPosition;
		}

		internal void _003CDOAnchorPosX_003Eb__1(Vector2 x)
		{
			target.anchoredPosition = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass15_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOAnchorPosY_003Eb__0()
		{
			return target.anchoredPosition;
		}

		internal void _003CDOAnchorPosY_003Eb__1(Vector2 x)
		{
			target.anchoredPosition = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass16_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOAnchorPos3D_003Eb__0()
		{
			return target.anchoredPosition3D;
		}

		internal void _003CDOAnchorPos3D_003Eb__1(Vector3 x)
		{
			target.anchoredPosition3D = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass17_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOAnchorPos3DX_003Eb__0()
		{
			return target.anchoredPosition3D;
		}

		internal void _003CDOAnchorPos3DX_003Eb__1(Vector3 x)
		{
			target.anchoredPosition3D = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass18_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOAnchorPos3DY_003Eb__0()
		{
			return target.anchoredPosition3D;
		}

		internal void _003CDOAnchorPos3DY_003Eb__1(Vector3 x)
		{
			target.anchoredPosition3D = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass19_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOAnchorPos3DZ_003Eb__0()
		{
			return target.anchoredPosition3D;
		}

		internal void _003CDOAnchorPos3DZ_003Eb__1(Vector3 x)
		{
			target.anchoredPosition3D = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass20_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOAnchorMax_003Eb__0()
		{
			return target.anchorMax;
		}

		internal void _003CDOAnchorMax_003Eb__1(Vector2 x)
		{
			target.anchorMax = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass21_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOAnchorMin_003Eb__0()
		{
			return target.anchorMin;
		}

		internal void _003CDOAnchorMin_003Eb__1(Vector2 x)
		{
			target.anchorMin = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass22_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOPivot_003Eb__0()
		{
			return target.pivot;
		}

		internal void _003CDOPivot_003Eb__1(Vector2 x)
		{
			target.pivot = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass23_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOPivotX_003Eb__0()
		{
			return target.pivot;
		}

		internal void _003CDOPivotX_003Eb__1(Vector2 x)
		{
			target.pivot = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass24_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOPivotY_003Eb__0()
		{
			return target.pivot;
		}

		internal void _003CDOPivotY_003Eb__1(Vector2 x)
		{
			target.pivot = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass25_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOSizeDelta_003Eb__0()
		{
			return target.sizeDelta;
		}

		internal void _003CDOSizeDelta_003Eb__1(Vector2 x)
		{
			target.sizeDelta = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass26_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOPunchAnchorPos_003Eb__0()
		{
			return target.anchoredPosition;
		}

		internal void _003CDOPunchAnchorPos_003Eb__1(Vector3 x)
		{
			target.anchoredPosition = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass27_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOShakeAnchorPos_003Eb__0()
		{
			return target.anchoredPosition;
		}

		internal void _003CDOShakeAnchorPos_003Eb__1(Vector3 x)
		{
			target.anchoredPosition = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass28_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector3 _003CDOShakeAnchorPos_003Eb__0()
		{
			return target.anchoredPosition;
		}

		internal void _003CDOShakeAnchorPos_003Eb__1(Vector3 x)
		{
			target.anchoredPosition = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public RectTransform target;

		public float startPosY;

		public bool offsetYSet;

		public float offsetY;

		public Sequence s;

		public Vector2 endValue;

		public _003C_003Ec__DisplayClass29_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOJumpAnchorPos_003Eb__0()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		internal void _003CDOJumpAnchorPos_003Eb__1(Vector2 x)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		internal void _003CDOJumpAnchorPos_003Eb__2()
		{
			startPosY = target.anchoredPosition.y;
		}

		internal Vector2 _003CDOJumpAnchorPos_003Eb__3()
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		internal void _003CDOJumpAnchorPos_003Eb__4(Vector2 x)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		internal void _003CDOJumpAnchorPos_003Eb__5()
		{
			if (!offsetYSet)
			{
				offsetYSet = true;
				offsetY = (s.isRelative ? endValue.y : (endValue.y - startPosY));
			}
			Vector2 anchoredPosition = target.anchoredPosition;
			anchoredPosition.y += DOVirtual.EasedValue(0f, offsetY, s.ElapsedDirectionalPercentage(), Ease.OutQuad);
			target.anchoredPosition = anchoredPosition;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public ScrollRect target;

		public _003C_003Ec__DisplayClass30_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDONormalizedPos_003Eb__0()
		{
			return new Vector2(target.horizontalNormalizedPosition, target.verticalNormalizedPosition);
		}

		internal void _003CDONormalizedPos_003Eb__1(Vector2 x)
		{
			target.horizontalNormalizedPosition = x.x;
			target.verticalNormalizedPosition = x.y;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public ScrollRect target;

		public _003C_003Ec__DisplayClass31_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal float _003CDOHorizontalNormalizedPos_003Eb__0()
		{
			return target.horizontalNormalizedPosition;
		}

		internal void _003CDOHorizontalNormalizedPos_003Eb__1(float x)
		{
			target.horizontalNormalizedPosition = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public ScrollRect target;

		public _003C_003Ec__DisplayClass32_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal float _003CDOVerticalNormalizedPos_003Eb__0()
		{
			return target.verticalNormalizedPosition;
		}

		internal void _003CDOVerticalNormalizedPos_003Eb__1(float x)
		{
			target.verticalNormalizedPosition = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public Slider target;

		public _003C_003Ec__DisplayClass33_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal float _003CDOValue_003Eb__0()
		{
			return target.value;
		}

		internal void _003CDOValue_003Eb__1(float x)
		{
			target.value = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public Text target;

		public _003C_003Ec__DisplayClass34_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOColor_003Eb__0()
		{
			return target.color;
		}

		internal void _003CDOColor_003Eb__1(Color x)
		{
			target.color = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public int v;

		public Text target;

		public bool addThousandsSeparator;

		public CultureInfo cInfo;

		public _003C_003Ec__DisplayClass35_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal int _003CDOCounter_003Eb__0()
		{
			return v;
		}

		internal void _003CDOCounter_003Eb__1(int x)
		{
			v = x;
			target.text = (addThousandsSeparator ? v.ToString("N0", cInfo) : v.ToString());
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public Text target;

		public _003C_003Ec__DisplayClass36_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOFade_003Eb__0()
		{
			return target.color;
		}

		internal void _003CDOFade_003Eb__1(Color x)
		{
			target.color = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public Text target;

		public _003C_003Ec__DisplayClass37_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal string _003CDOText_003Eb__0()
		{
			return target.text;
		}

		internal void _003CDOText_003Eb__1(string x)
		{
			target.text = x;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public Color to;

		public Graphic target;

		public _003C_003Ec__DisplayClass38_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOBlendableColor_003Eb__0()
		{
			return to;
		}

		internal void _003CDOBlendableColor_003Eb__1(Color x)
		{
			Color color = x - to;
			to = x;
			target.color += color;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public Color to;

		public Image target;

		public _003C_003Ec__DisplayClass39_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOBlendableColor_003Eb__0()
		{
			return to;
		}

		internal void _003CDOBlendableColor_003Eb__1(Color x)
		{
			Color color = x - to;
			to = x;
			target.color += color;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public Color to;

		public Text target;

		public _003C_003Ec__DisplayClass40_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Color _003CDOBlendableColor_003Eb__0()
		{
			return to;
		}

		internal void _003CDOBlendableColor_003Eb__1(Color x)
		{
			Color color = x - to;
			to = x;
			target.color += color;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass41_0
	{
		public RectTransform target;

		public _003C_003Ec__DisplayClass41_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}

		internal Vector2 _003CDOShapeCircle_003Eb__0()
		{
			return target.anchoredPosition;
		}

		internal void _003CDOShapeCircle_003Eb__1(Vector2 x)
		{
			target.anchoredPosition = x;
		}
	}

	public static TweenerCore<float, float, FloatOptions> DOFade(this CanvasGroup target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.alpha, (float x) =>
		{
			CS_0024_003C_003E8__locals4.target.alpha = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOColor(this Graphic target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.color, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.color = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOFade(this Graphic target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => CS_0024_003C_003E8__locals4.target.color, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.color = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOColor(this Image target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.color, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.color = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOFade(this Image target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => CS_0024_003C_003E8__locals4.target.color, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.color = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<float, float, FloatOptions> DOFillAmount(this Image target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals4.target = target;
		if (endValue > 1f)
		{
			endValue = 1f;
		}
		else if (endValue < 0f)
		{
			endValue = 0f;
		}
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.fillAmount, (float x) =>
		{
			CS_0024_003C_003E8__locals4.target.fillAmount = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static Sequence DOGradientColor(this Image target, Gradient gradient, float duration)
	{
		Sequence sequence = DOTween.Sequence();
		GradientColorKey[] colorKeys = gradient.colorKeys;
		int num = colorKeys.Length;
		for (int i = 0; i < num; i++)
		{
			GradientColorKey gradientColorKey = colorKeys[i];
			if (i == 0 && gradientColorKey.time <= 0f)
			{
				target.color = gradientColorKey.color;
				continue;
			}
			float duration2 = ((i == num - 1) ? (duration - sequence.Duration(includeLoops: false)) : (duration * ((i == 0) ? gradientColorKey.time : (gradientColorKey.time - colorKeys[i - 1].time))));
			sequence.Append(target.DOColor(gradientColorKey.color, duration2).SetEase(Ease.Linear));
		}
		sequence.SetTarget(target);
		return sequence;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOFlexibleSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals6.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => new Vector2(CS_0024_003C_003E8__locals6.target.flexibleWidth, CS_0024_003C_003E8__locals6.target.flexibleHeight), (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals6.target.flexibleWidth = x.x;
			CS_0024_003C_003E8__locals6.target.flexibleHeight = x.y;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals6.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOMinSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals6.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => new Vector2(CS_0024_003C_003E8__locals6.target.minWidth, CS_0024_003C_003E8__locals6.target.minHeight), (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals6.target.minWidth = x.x;
			CS_0024_003C_003E8__locals6.target.minHeight = x.y;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals6.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOPreferredSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals6.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => new Vector2(CS_0024_003C_003E8__locals6.target.preferredWidth, CS_0024_003C_003E8__locals6.target.preferredHeight), (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals6.target.preferredWidth = x.x;
			CS_0024_003C_003E8__locals6.target.preferredHeight = x.y;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals6.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOColor(this Outline target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.effectColor, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.effectColor = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOFade(this Outline target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => CS_0024_003C_003E8__locals4.target.effectColor, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.effectColor = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOScale(this Outline target, Vector2 endValue, float duration)
	{
		_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass12_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.effectDistance, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.effectDistance = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPos(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass13_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchoredPosition, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition = x;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosX(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass14_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchoredPosition, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition = x;
		}, new Vector2(endValue, 0f), duration);
		tweenerCore.SetOptions(AxisConstraint.X, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosY(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass15_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchoredPosition, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition = x;
		}, new Vector2(0f, endValue), duration);
		tweenerCore.SetOptions(AxisConstraint.Y, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3D(this RectTransform target, Vector3 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass16_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchoredPosition3D, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition3D = x;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DX(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass17_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchoredPosition3D, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition3D = x;
		}, new Vector3(endValue, 0f, 0f), duration);
		tweenerCore.SetOptions(AxisConstraint.X, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DY(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass18_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchoredPosition3D, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition3D = x;
		}, new Vector3(0f, endValue, 0f), duration);
		tweenerCore.SetOptions(AxisConstraint.Y, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DZ(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass19_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchoredPosition3D, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition3D = x;
		}, new Vector3(0f, 0f, endValue), duration);
		tweenerCore.SetOptions(AxisConstraint.Z, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMax(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass20_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass20_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchorMax, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchorMax = x;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMin(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass21_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.anchorMin, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchorMin = x;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivot(this RectTransform target, Vector2 endValue, float duration)
	{
		_003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass22_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.pivot, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.pivot = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotX(this RectTransform target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass23_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.pivot, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.pivot = x;
		}, new Vector2(endValue, 0f), duration);
		tweenerCore.SetOptions(AxisConstraint.X).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotY(this RectTransform target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass24_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.pivot, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.pivot = x;
		}, new Vector2(0f, endValue), duration);
		tweenerCore.SetOptions(AxisConstraint.Y).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> DOSizeDelta(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, VectorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.sizeDelta, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.sizeDelta = x;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static Tweener DOPunchAnchorPos(this RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
	{
		_003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass26_0();
		CS_0024_003C_003E8__locals4.target = target;
		return DOTween.Punch(() => CS_0024_003C_003E8__locals4.target.anchoredPosition, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition = x;
		}, punch, duration, vibrato, elasticity).SetTarget(CS_0024_003C_003E8__locals4.target).SetOptions(snapping);
	}

	public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, float strength = 100f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
	{
		_003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass27_0();
		CS_0024_003C_003E8__locals4.target = target;
		return DOTween.Shake(() => CS_0024_003C_003E8__locals4.target.anchoredPosition, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition = x;
		}, duration, strength, vibrato, randomness, ignoreZAxis: true, fadeOut).SetTarget(CS_0024_003C_003E8__locals4.target).SetSpecialStartupMode(SpecialStartupMode.SetShake)
			.SetOptions(snapping);
	}

	public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, Vector2 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
	{
		_003C_003Ec__DisplayClass28_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass28_0();
		CS_0024_003C_003E8__locals4.target = target;
		return DOTween.Shake(() => CS_0024_003C_003E8__locals4.target.anchoredPosition, (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition = x;
		}, duration, strength, vibrato, randomness, fadeOut).SetTarget(CS_0024_003C_003E8__locals4.target).SetSpecialStartupMode(SpecialStartupMode.SetShake)
			.SetOptions(snapping);
	}

	public static Sequence DOJumpAnchorPos(this RectTransform target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass29_0();
		CS_0024_003C_003E8__locals24.target = target;
		CS_0024_003C_003E8__locals24.endValue = endValue;
		if (numJumps < 1)
		{
			numJumps = 1;
		}
		CS_0024_003C_003E8__locals24.startPosY = 0f;
		CS_0024_003C_003E8__locals24.offsetY = -1f;
		CS_0024_003C_003E8__locals24.offsetYSet = false;
		CS_0024_003C_003E8__locals24.s = DOTween.Sequence();
		Tween t = DOTween.To(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}, (Vector2 x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}, new Vector2(0f, jumpPower), duration / (float)(numJumps * 2)).SetOptions(AxisConstraint.Y, snapping).SetEase(Ease.OutQuad)
			.SetRelative()
			.SetLoops(numJumps * 2, LoopType.Yoyo)
			.OnStart(() =>
			{
				CS_0024_003C_003E8__locals24.startPosY = CS_0024_003C_003E8__locals24.target.anchoredPosition.y;
			});
		CS_0024_003C_003E8__locals24.s.Append(DOTween.To(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}, (Vector2 x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}, new Vector2(CS_0024_003C_003E8__locals24.endValue.x, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetEase(Ease.Linear)).Join(t).SetTarget(CS_0024_003C_003E8__locals24.target)
			.SetEase(DOTween.defaultEaseType);
		CS_0024_003C_003E8__locals24.s.OnUpdate(() =>
		{
			if (!CS_0024_003C_003E8__locals24.offsetYSet)
			{
				CS_0024_003C_003E8__locals24.offsetYSet = true;
				CS_0024_003C_003E8__locals24.offsetY = (CS_0024_003C_003E8__locals24.s.isRelative ? CS_0024_003C_003E8__locals24.endValue.y : (CS_0024_003C_003E8__locals24.endValue.y - CS_0024_003C_003E8__locals24.startPosY));
			}
			Vector2 anchoredPosition = CS_0024_003C_003E8__locals24.target.anchoredPosition;
			anchoredPosition.y += DOVirtual.EasedValue(0f, CS_0024_003C_003E8__locals24.offsetY, CS_0024_003C_003E8__locals24.s.ElapsedDirectionalPercentage(), Ease.OutQuad);
			CS_0024_003C_003E8__locals24.target.anchoredPosition = anchoredPosition;
		});
		return CS_0024_003C_003E8__locals24.s;
	}

	public static Tweener DONormalizedPos(this ScrollRect target, Vector2 endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass30_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass30_0();
		CS_0024_003C_003E8__locals6.target = target;
		return DOTween.To(() => new Vector2(CS_0024_003C_003E8__locals6.target.horizontalNormalizedPosition, CS_0024_003C_003E8__locals6.target.verticalNormalizedPosition), (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals6.target.horizontalNormalizedPosition = x.x;
			CS_0024_003C_003E8__locals6.target.verticalNormalizedPosition = x.y;
		}, endValue, duration).SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals6.target);
	}

	public static Tweener DOHorizontalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass31_0();
		CS_0024_003C_003E8__locals4.target = target;
		return DOTween.To(() => CS_0024_003C_003E8__locals4.target.horizontalNormalizedPosition, (float x) =>
		{
			CS_0024_003C_003E8__locals4.target.horizontalNormalizedPosition = x;
		}, endValue, duration).SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
	}

	public static Tweener DOVerticalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass32_0();
		CS_0024_003C_003E8__locals4.target = target;
		return DOTween.To(() => CS_0024_003C_003E8__locals4.target.verticalNormalizedPosition, (float x) =>
		{
			CS_0024_003C_003E8__locals4.target.verticalNormalizedPosition = x;
		}, endValue, duration).SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
	}

	public static TweenerCore<float, float, FloatOptions> DOValue(this Slider target, float endValue, float duration, bool snapping = false)
	{
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.value, (float x) =>
		{
			CS_0024_003C_003E8__locals4.target.value = x;
		}, endValue, duration);
		tweenerCore.SetOptions(snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOColor(this Text target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass34_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.color, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.color = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<int, int, NoOptions> DOCounter(this Text target, int fromValue, int endValue, float duration, bool addThousandsSeparator = true, CultureInfo culture = null)
	{
		_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass35_0();
		CS_0024_003C_003E8__locals13.target = target;
		CS_0024_003C_003E8__locals13.addThousandsSeparator = addThousandsSeparator;
		CS_0024_003C_003E8__locals13.v = fromValue;
		CS_0024_003C_003E8__locals13.cInfo = ((!CS_0024_003C_003E8__locals13.addThousandsSeparator) ? null : (culture ?? CultureInfo.InvariantCulture));
		TweenerCore<int, int, NoOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals13.v, (int x) =>
		{
			CS_0024_003C_003E8__locals13.v = x;
			CS_0024_003C_003E8__locals13.target.text = (CS_0024_003C_003E8__locals13.addThousandsSeparator ? CS_0024_003C_003E8__locals13.v.ToString("N0", CS_0024_003C_003E8__locals13.cInfo) : CS_0024_003C_003E8__locals13.v.ToString());
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals13.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOFade(this Text target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass36_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass36_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => CS_0024_003C_003E8__locals4.target.color, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.color = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<string, string, StringOptions> DOText(this Text target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
	{
		_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass37_0();
		CS_0024_003C_003E8__locals4.target = target;
		if (endValue == null)
		{
			if (Debugger.logPriority > 0)
			{
				Debugger.LogWarning("You can't pass a NULL string to DOText: an empty string will be used instead to avoid errors");
			}
			endValue = "";
		}
		TweenerCore<string, string, StringOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.text, (string x) =>
		{
			CS_0024_003C_003E8__locals4.target.text = x;
		}, endValue, duration);
		tweenerCore.SetOptions(richTextEnabled, scrambleMode, scrambleChars).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static Tweener DOBlendableColor(this Graphic target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass38_0();
		CS_0024_003C_003E8__locals8.target = target;
		endValue -= CS_0024_003C_003E8__locals8.target.color;
		CS_0024_003C_003E8__locals8.to = new Color(0f, 0f, 0f, 0f);
		return DOTween.To(() => CS_0024_003C_003E8__locals8.to, (Color x) =>
		{
			Color color = x - CS_0024_003C_003E8__locals8.to;
			CS_0024_003C_003E8__locals8.to = x;
			CS_0024_003C_003E8__locals8.target.color += color;
		}, endValue, duration).Blendable().SetTarget(CS_0024_003C_003E8__locals8.target);
	}

	public static Tweener DOBlendableColor(this Image target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass39_0();
		CS_0024_003C_003E8__locals8.target = target;
		endValue -= CS_0024_003C_003E8__locals8.target.color;
		CS_0024_003C_003E8__locals8.to = new Color(0f, 0f, 0f, 0f);
		return DOTween.To(() => CS_0024_003C_003E8__locals8.to, (Color x) =>
		{
			Color color = x - CS_0024_003C_003E8__locals8.to;
			CS_0024_003C_003E8__locals8.to = x;
			CS_0024_003C_003E8__locals8.target.color += color;
		}, endValue, duration).Blendable().SetTarget(CS_0024_003C_003E8__locals8.target);
	}

	public static Tweener DOBlendableColor(this Text target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass40_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass40_0();
		CS_0024_003C_003E8__locals8.target = target;
		endValue -= CS_0024_003C_003E8__locals8.target.color;
		CS_0024_003C_003E8__locals8.to = new Color(0f, 0f, 0f, 0f);
		return DOTween.To(() => CS_0024_003C_003E8__locals8.to, (Color x) =>
		{
			Color color = x - CS_0024_003C_003E8__locals8.to;
			CS_0024_003C_003E8__locals8.to = x;
			CS_0024_003C_003E8__locals8.target.color += color;
		}, endValue, duration).Blendable().SetTarget(CS_0024_003C_003E8__locals8.target);
	}

	public static TweenerCore<Vector2, Vector2, CircleOptions> DOShapeCircle(this RectTransform target, Vector2 center, float endValueDegrees, float duration, bool relativeCenter = false, bool snapping = false)
	{
		_003C_003Ec__DisplayClass41_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass41_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Vector2, Vector2, CircleOptions> tweenerCore = DOTween.To(CirclePlugin.Get(), () => CS_0024_003C_003E8__locals4.target.anchoredPosition, (Vector2 x) =>
		{
			CS_0024_003C_003E8__locals4.target.anchoredPosition = x;
		}, center, duration);
		tweenerCore.SetOptions(endValueDegrees, relativeCenter, snapping).SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}
}
