using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal abstract class AdvCommandFadeBase : AdvCommandEffectBase, IAdvCommandEffect
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public IImageEffectStrength effectStrength;

		public float start;

		public float end;

		public AdvCommandFadeBase _003C_003E4__this;

		public AdvScenarioThread thread;

		public ImageEffectBase imageEffect;

		public _003C_003Ec__DisplayClass11_0()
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

		internal void _003COnStartEffect_003Eb__0(Timer x)
		{
			effectStrength.Strength = x.GetCurve(start, end);
		}

		internal void _003COnStartEffect_003Eb__1(Timer x)
		{
			_003C_003E4__this.OnComplete(thread);
			if (_003C_003E4__this.inverse)
			{
				imageEffect.enabled = false;
				LHNGKALMHLN.OPLINAHOOBD(imageEffect);
			}
		}
	}

	private float time;

	private bool inverse;

	private Color color;

	private string ruleImage;

	private float vague;

	private Timer Timer { get; set; }

	public AdvCommandFadeBase(StringGridRow row, bool inverse)
		: base(row)
	{
		this.inverse = inverse;
	}

	protected override void OnParse()
	{
		color = ParseCellOptional(AdvColumnName.Arg1, Color.white);
		if (IsEmptyCell(AdvColumnName.Arg2))
		{
			targetName = "SpriteCamera";
		}
		else
		{
			targetName = ParseCell<string>(AdvColumnName.Arg2);
		}
		time = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		ruleImage = ParseCellOptional(AdvColumnName.Arg3, "");
		vague = ParseCellOptional(AdvColumnName.Arg4, 0.2f);
		targetType = AdvEffectManager.TargetType.Camera;
		ParseWait(AdvColumnName.WaitType);
	}

	protected override void OnStartEffect(GameObject target, AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals28 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals28._003C_003E4__this = this;
		CS_0024_003C_003E8__locals28.thread = thread;
		Camera componentInChildren = target.GetComponentInChildren<Camera>(includeInactive: true);
		CS_0024_003C_003E8__locals28.imageEffect = null;
		CS_0024_003C_003E8__locals28.effectStrength = null;
		if (string.IsNullOrEmpty(ruleImage))
		{
			bool flag = componentInChildren.gameObject.GetComponent<RuleFade>();
			if (flag)
			{
				LHNGKALMHLN.PEFIOHEKKED<RuleFade>(componentInChildren.gameObject);
			}
			ImageEffectUtil.TryGetComonentCreateIfMissing(ImageEffectType.ColorFade.ToString(), out CS_0024_003C_003E8__locals28.imageEffect, out var alreadyEnabled, componentInChildren.gameObject);
			CS_0024_003C_003E8__locals28.effectStrength = CS_0024_003C_003E8__locals28.imageEffect as IImageEffectStrength;
			ColorFade colorFade = CS_0024_003C_003E8__locals28.imageEffect as ColorFade;
			if (inverse)
			{
				CS_0024_003C_003E8__locals28.start = (flag ? 1f : colorFade.color.a);
				CS_0024_003C_003E8__locals28.end = 0f;
			}
			else
			{
				CS_0024_003C_003E8__locals28.start = (alreadyEnabled ? colorFade.Strength : 0f);
				CS_0024_003C_003E8__locals28.end = color.a;
			}
			colorFade.enabled = true;
			colorFade.color = color;
		}
		else
		{
			LHNGKALMHLN.PEFIOHEKKED<ColorFade>(componentInChildren.gameObject);
			ImageEffectUtil.TryGetComonentCreateIfMissing(ImageEffectType.RuleFade.ToString(), out CS_0024_003C_003E8__locals28.imageEffect, out var alreadyEnabled2, componentInChildren.gameObject);
			CS_0024_003C_003E8__locals28.effectStrength = CS_0024_003C_003E8__locals28.imageEffect as IImageEffectStrength;
			RuleFade ruleFade = CS_0024_003C_003E8__locals28.imageEffect as RuleFade;
			ruleFade.ruleTexture = engine.EffectManager.FindRuleTexture(ruleImage);
			ruleFade.vague = vague;
			if (inverse)
			{
				CS_0024_003C_003E8__locals28.start = 1f;
				CS_0024_003C_003E8__locals28.end = 0f;
			}
			else
			{
				CS_0024_003C_003E8__locals28.start = (alreadyEnabled2 ? ruleFade.Strength : 0f);
				CS_0024_003C_003E8__locals28.end = 1f;
			}
			ruleFade.enabled = true;
			ruleFade.color = color;
		}
		Timer = componentInChildren.gameObject.AddComponent<Timer>();
		Timer.AutoDestroy = true;
		Timer.StartTimer(engine.Page.ToSkippedTime(time), engine.Time.Unscaled, null, (Timer x) =>
		{
			CS_0024_003C_003E8__locals28.effectStrength.Strength = x.GetCurve(CS_0024_003C_003E8__locals28.start, CS_0024_003C_003E8__locals28.end);
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals28._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals28.thread);
			if (CS_0024_003C_003E8__locals28._003C_003E4__this.inverse)
			{
				CS_0024_003C_003E8__locals28.imageEffect.enabled = false;
				LHNGKALMHLN.OPLINAHOOBD(CS_0024_003C_003E8__locals28.imageEffect);
			}
		});
	}

	public void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager)
	{
		if (!(Timer == null))
		{
			Timer.SkipToEnd();
		}
	}

	public void OnEffectFinalize()
	{
		Timer = null;
	}
}
