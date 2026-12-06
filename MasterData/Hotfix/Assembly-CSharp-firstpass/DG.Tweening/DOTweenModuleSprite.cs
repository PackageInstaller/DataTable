using System.Runtime.CompilerServices;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening;

public static class DOTweenModuleSprite
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public SpriteRenderer target;

		public _003C_003Ec__DisplayClass0_0()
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
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public SpriteRenderer target;

		public _003C_003Ec__DisplayClass1_0()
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
		public Color to;

		public SpriteRenderer target;

		public _003C_003Ec__DisplayClass3_0()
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

	public static TweenerCore<Color, Color, ColorOptions> DOColor(this SpriteRenderer target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass0_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass0_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.To(() => CS_0024_003C_003E8__locals4.target.color, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.color = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static TweenerCore<Color, Color, ColorOptions> DOFade(this SpriteRenderer target, float endValue, float duration)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals4.target = target;
		TweenerCore<Color, Color, ColorOptions> tweenerCore = DOTween.ToAlpha(() => CS_0024_003C_003E8__locals4.target.color, (Color x) =>
		{
			CS_0024_003C_003E8__locals4.target.color = x;
		}, endValue, duration);
		tweenerCore.SetTarget(CS_0024_003C_003E8__locals4.target);
		return tweenerCore;
	}

	public static Sequence DOGradientColor(this SpriteRenderer target, Gradient gradient, float duration)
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

	public static Tweener DOBlendableColor(this SpriteRenderer target, Color endValue, float duration)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass3_0();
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
}
