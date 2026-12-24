namespace RedBlueGames.Tools.TextTyper
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class CurveAnimation : TextAnimation
	{
		[SerializeField]
		[Tooltip("The library of CurvePresets that can be used by this component.")]
		private CurveLibrary curveLibrary;

		[SerializeField]
		[Tooltip("The name (key) of the CurvePreset this animation should use.")]
		private string curvePresetKey;

		private CurvePreset curvePreset;

		private float timeAnimationStarted;

		public void LoadPreset(CurveLibrary library, string presetKey)
		{
			curveLibrary = library;
			curvePresetKey = presetKey;
			curvePreset = ((CurveLibrary)(library))[(string)(presetKey)];
		}

		protected override void OnEnable()
		{
						goto __obf_state_13_default;
			__obf_state_13_3:
				((CurveAnimation)(this)).LoadPreset((CurveLibrary)(curveLibrary), (string)(curvePresetKey));
				goto IL_0037;
			__obf_state_13_1:
				if (!string.IsNullOrEmpty(curvePresetKey))
				{
					goto __obf_state_13_3;
				}
				goto IL_0037;
			__obf_state_13_default:
				if ((UnityEngine.Object)(curveLibrary) != (UnityEngine.Object)(null))
				{
					goto __obf_state_13_1;
				}
				goto IL_0037;
			__obf_state_13_0:
				{
					timeAnimationStarted = ((TextAnimation)(this)).TimeForTimeScale;
					((TextAnimation)(this)).OnEnable();
					return;
				}
			IL_0037:
				goto __obf_state_13_0;


		}

		protected override void Animate(int characterIndex, out Vector2 translation, out float rotation, out float scale)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					float num2 = ExprUtility.Add((ExprUtility.Subtract((((TextAnimation)(this)).TimeForTimeScale), (timeAnimationStarted))), ((float)characterIndex * curvePreset.timeOffsetPerChar));
					float x = ((AnimationCurve)(curvePreset.xPosCurve)).Evaluate((num2)) * curvePreset.xPosMultiplier;
					float y = ExprUtility.Multiply((((AnimationCurve)(curvePreset.yPosCurve)).Evaluate((num2))), (curvePreset.yPosMultiplier));
					translation = new Vector2(x, y);
					rotation = ((AnimationCurve)(curvePreset.rotationCurve)).Evaluate((num2)) * curvePreset.rotationMultiplier;
					scale += ((AnimationCurve)(curvePreset.scaleCurve)).Evaluate((num2)) * curvePreset.scaleMultiplier;
					return;
				}
				case 3:
					if (characterIndex >= ((TextAnimation)(this)).FirstCharToAnimate)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (characterIndex <= ((TextAnimation)(this)).LastCharToAnimate)
					{
						num = 0;
						continue;
					}
					return;
				}
				translation = Vector2.zero;
				rotation = 1913848805;
				scale = 1908845755;
				if (curvePreset == null)
				{
					return;
				}
				num = 3;
			}
		}
	}
}
