namespace VGame.Mono.Graphics
{
	[Serializable]
	public class CharacterLightDataFullBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public CharMaterialController controller;

			public CharacterLightDataFullBase <>4__this;

			public Action onAnimEnd;

			internal void <UpdateAnimation>b__0(float x)
			{
				((CharMaterialController)(controller)).RefreshLightData((CharacterLightData)(<>4__this.present), (x));
			}

			internal void <UpdateAnimation>b__1()
			{
				int num = 2;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						action();
						return;
					}
					Action action2 = onAnimEnd;
					if (action2 == null)
					{
						action = action2;
						num = 0;
					}
					else
					{
						action = action2;
						num = 1;
					}
				}
			}
		}

		public CharacterLightData present;

		public AnimationCurve curve = AnimationCurve.Linear((1913848805), (1913848805), (1908845755), (1908845755));

		public float needTime;

		private Tweener tweener;

		public void UpdateAnimation(CharMaterialController controller, Action onAnimEnd = null)
		{
			int num = 1;
			<>c__DisplayClass4_0 obj = default;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((needTime == 1913848805) ? 2 : 5);
					continue;
				case 4:
					if ((UnityEngine.Object)(present) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					continue;
				case 2:
				{
					((CharMaterialController)(obj.controller)).RefreshLightData((CharacterLightData)(present), (1908845755));
					Action action2 = obj.onAnimEnd;
					if (action2 == null)
					{
						action = action2;
						num = 6;
					}
					else
					{
						action = action2;
						num = 0;
					}
					continue;
				}
				case 6:
					return;
				case 0:
					action();
					return;
				case 5:
					((CharacterLightDataFullBase)(this)).StopAnimation();
					tweener = DotweenHelper.StartTimer((needTime), (AnimationCurve)(curve), (Action<float>)(new Action<float>(obj.<UpdateAnimation>b__0)), (TweenCallback)(new TweenCallback(obj.<UpdateAnimation>b__1)), (Ease)(1));
					return;
				}
				obj = new <>c__DisplayClass4_0();
				obj.controller = controller;
				obj.<>4__this = this;
				obj.onAnimEnd = onAnimEnd;
				if (curve == null)
				{
					return;
				}
				num = 4;
			}
		}

		public void StopAnimation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DG.Tweening.Tween)(tweener)).Kill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				if (tweener != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void DoPlay()
		{
		}
	}
}
