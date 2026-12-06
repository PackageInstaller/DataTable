using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandImageEffectBase : AdvCommandEffectBase, IAdvCommandEffect
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public bool enableAnimation;

		public AdvCommandImageEffectBase _003C_003E4__this;

		public ImageEffectBase imageEffect;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass16_0()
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

		internal void _003COnStartEffect_003Eb__1(Timer x)
		{
			if (!enableAnimation)
			{
				_003C_003E4__this.Complete(imageEffect, thread);
			}
		}

		internal void _003COnStartEffect_003Eb__2()
		{
			_003C_003E4__this.Complete(imageEffect, thread);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_1
	{
		public IImageEffectStrength fade;

		public float start;

		public float end;

		public _003C_003Ec__DisplayClass16_1()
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
			fade.Strength = x.GetCurve(start, end);
		}
	}

	private string animationName;

	private float time;

	private bool inverse;

	private string imageEffectType { get; set; }

	private Timer Timer { get; set; }

	private AdvAnimationPlayer AnimationPlayer { get; set; }

	public AdvCommandImageEffectBase(StringGridRow row, AdvSettingDataManager dataManager, bool inverse)
		: base(row)
	{
		this.inverse = inverse;
		targetType = AdvEffectManager.TargetType.Camera;
		imageEffectType = RowData.ParseCell<string>(AdvColumnName.Arg2.ToString());
		animationName = ParseCellOptional(AdvColumnName.Arg3, "");
		time = ParseCellOptional(AdvColumnName.Arg6, 0f);
	}

	protected override void OnStartEffect(GameObject target, AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals31 = new _003C_003Ec__DisplayClass16_0();
		CS_0024_003C_003E8__locals31._003C_003E4__this = this;
		CS_0024_003C_003E8__locals31.thread = thread;
		if (imageEffectType == "All")
		{
			OnStartAll(target, engine, CS_0024_003C_003E8__locals31.thread);
			return;
		}
		Camera componentInChildren = target.GetComponentInChildren<Camera>(includeInactive: true);
		if (!ImageEffectUtil.TryGetComonentCreateIfMissing(imageEffectType, out CS_0024_003C_003E8__locals31.imageEffect, out var _, componentInChildren.gameObject))
		{
			Complete(CS_0024_003C_003E8__locals31.imageEffect, CS_0024_003C_003E8__locals31.thread);
			return;
		}
		if (!inverse)
		{
			CS_0024_003C_003E8__locals31.imageEffect.enabled = true;
		}
		CS_0024_003C_003E8__locals31.enableAnimation = !string.IsNullOrEmpty(animationName);
		bool flag = CS_0024_003C_003E8__locals31.imageEffect is IImageEffectStrength;
		if (!flag && !CS_0024_003C_003E8__locals31.enableAnimation)
		{
			Complete(CS_0024_003C_003E8__locals31.imageEffect, CS_0024_003C_003E8__locals31.thread);
			return;
		}
		if (flag)
		{
			_003C_003Ec__DisplayClass16_1 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass16_1();
			CS_0024_003C_003E8__locals24.fade = CS_0024_003C_003E8__locals31.imageEffect as IImageEffectStrength;
			CS_0024_003C_003E8__locals24.start = (inverse ? CS_0024_003C_003E8__locals24.fade.Strength : 0f);
			CS_0024_003C_003E8__locals24.end = ((!inverse) ? 1 : 0);
			Timer = componentInChildren.gameObject.AddComponent<Timer>();
			Timer.AutoDestroy = true;
			Timer.StartTimer(engine.Page.ToSkippedTime(time), engine.Time.Unscaled, null, (Timer x) =>
			{
				CS_0024_003C_003E8__locals24.fade.Strength = x.GetCurve(CS_0024_003C_003E8__locals24.start, CS_0024_003C_003E8__locals24.end);
			}, (Timer x) =>
			{
				if (!CS_0024_003C_003E8__locals31.enableAnimation)
				{
					CS_0024_003C_003E8__locals31._003C_003E4__this.Complete(CS_0024_003C_003E8__locals31.imageEffect, CS_0024_003C_003E8__locals31.thread);
				}
			});
		}
		if (!CS_0024_003C_003E8__locals31.enableAnimation)
		{
			return;
		}
		AdvAnimationData advAnimationData = engine.DataManager.SettingDataManager.AnimationSetting.Find(animationName);
		if (advAnimationData == null)
		{
			Debug.LogError(RowData.ToErrorString("Animation " + animationName + " is not found"));
			Complete(CS_0024_003C_003E8__locals31.imageEffect, CS_0024_003C_003E8__locals31.thread);
			return;
		}
		AnimationPlayer = componentInChildren.gameObject.AddComponent<AdvAnimationPlayer>();
		AnimationPlayer.AutoDestory = true;
		AnimationPlayer.EnableSave = true;
		AnimationPlayer.Play(advAnimationData.Clip, engine.Page.SkippedSpeed, () =>
		{
			CS_0024_003C_003E8__locals31._003C_003E4__this.Complete(CS_0024_003C_003E8__locals31.imageEffect, CS_0024_003C_003E8__locals31.thread);
		});
	}

	private void OnStartAll(GameObject target, AdvEngine engine, AdvScenarioThread thread)
	{
		ImageEffectBase[] components = target.GetComponentInChildren<Camera>(includeInactive: true).gameObject.GetComponents<ImageEffectBase>();
		if (components.Length == 0)
		{
			OnComplete(thread);
			return;
		}
		ImageEffectBase[] array = components;
		foreach (ImageEffectBase imageEffectBase in array)
		{
			if (!(imageEffectBase is ColorFade))
			{
				Object.DestroyImmediate(imageEffectBase);
			}
		}
		OnComplete(thread);
	}

	private void Complete(ImageEffectBase imageEffect, AdvScenarioThread thread)
	{
		if (inverse)
		{
			Object.DestroyImmediate(imageEffect);
		}
		OnComplete(thread);
	}

	public void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager)
	{
		if (Timer != null)
		{
			Timer.SkipToEnd();
		}
		if (AnimationPlayer != null)
		{
			AnimationPlayer.SkipToEnd();
		}
	}

	public void OnEffectFinalize()
	{
		Timer = null;
		AnimationPlayer = null;
	}
}
