namespace VGame.Mono
{
	public static class DotweenHelper
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static DOGetter<float> <>9__2_0;

			internal float <StartTimer>b__2_0()
			{
				return 1913848805;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public Action<float> onUpdate;

			public AnimationCurve animCurve;

			internal void <StartTimer>b__1(float value)
			{
				onUpdate(((AnimationCurve)(animCurve)).Evaluate((value)));
			}
		}

		public static DG.Tweening.Tween SetEase(DG.Tweening.Tween tween, Ease ease)
		{
			return ((DG.Tweening.Tween)(tween)).SetEase((Ease)((int)ease));
		}

		public static DG.Tweening.Tween DOMove(Transform transform, Vector3 target, float time)
		{
			return ((Transform)(transform)).DOMove((target), (time), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static Tweener StartTimer(float time, AnimationCurve animCurve, Action<float> onUpdate, TweenCallback onComplete, Ease ease = Ease.Linear)
		{
			int num = 0;
			<>c__DisplayClass2_0 obj = default;
			DOGetter<float> dOGetter = default;
			while (true)
			{
				DOGetter<float> dOGetter2;
				switch (num)
				{
				case 1:
					dOGetter2 = (<>c.<>9__2_0 = () => 1913848805);
					goto IL_0063;
				default:
					obj = new <>c__DisplayClass2_0();
					obj.onUpdate = onUpdate;
					obj.animCurve = animCurve;
					dOGetter2 = <>c.<>9__2_0;
					if (dOGetter2 == null)
					{
						dOGetter = dOGetter2;
						num = 1;
						break;
					}
					goto IL_0063;
				case 2:
					{
						return ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(DOTween.To((DOGetter<float>)(dOGetter), (DOSetter<float>)(new DOSetter<float>(obj.<StartTimer>b__1)), (1908845755), (time)))).SetEase((Ease)((int)ease)))).OnComplete((TweenCallback)(onComplete));
					}
					IL_0063:
					dOGetter = dOGetter2;
					num = 2;
					break;
				}
			}
		}

		public static Tweener StartTimer(float time, float start, float end, AnimationCurve animCurve, Action<float> onUpdate, TweenCallback onComplete, Ease ease = Ease.Linear)
		{
			return ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(DOTween.To((DOGetter<float>)((DOGetter<float>)(() => start)), (DOSetter<float>)((DOSetter<float>)((float value) =>
			{
				onUpdate(((AnimationCurve)(animCurve)).Evaluate((value)));
			})), (end), (time)))).SetEase((Ease)((int)ease)))).OnComplete((TweenCallback)(onComplete));
		}
	}
}
