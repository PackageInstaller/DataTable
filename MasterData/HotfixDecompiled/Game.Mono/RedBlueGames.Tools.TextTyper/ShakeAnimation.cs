namespace RedBlueGames.Tools.TextTyper
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class ShakeAnimation : TextAnimation
	{
		[SerializeField]
		[Tooltip("The library of ShakePresets that can be used by this component.")]
		private ShakeLibrary shakeLibrary;

		[SerializeField]
		[Tooltip("The name (key) of the ShakePreset this animation should use.")]
		private string shakePresetKey;

		private ShakePreset shakePreset;

		public void LoadPreset(ShakeLibrary library, string presetKey)
		{
			shakeLibrary = library;
			shakePresetKey = presetKey;
			shakePreset = ((ShakeLibrary)(library))[(string)(presetKey)];
		}

		protected override void OnEnable()
		{
						goto __obf_state_14_default;
			__obf_state_14_3:
				if (!string.IsNullOrEmpty(shakePresetKey))
				{
					goto __obf_state_14_1;
				}
				goto IL_0063;
			__obf_state_14_default:
				if ((UnityEngine.Object)(shakeLibrary) != (UnityEngine.Object)(null))
				{
					goto __obf_state_14_3;
				}
				goto IL_0063;
			__obf_state_14_1:
				((ShakeAnimation)(this)).LoadPreset((ShakeLibrary)(shakeLibrary), (string)(shakePresetKey));
				goto IL_0063;
			__obf_state_14_0:
				{
					((TextAnimation)(this)).OnEnable();
					return;
				}
			IL_0063:
				goto __obf_state_14_0;


		}

		protected override void Animate(int characterIndex, out Vector2 translation, out float rotation, out float scale)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (characterIndex <= ((TextAnimation)(this)).LastCharToAnimate)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					float x = UnityEngine.Random.Range((0f - shakePreset.xPosStrength), (shakePreset.xPosStrength));
					float y = UnityEngine.Random.Range((0f - shakePreset.yPosStrength), (shakePreset.yPosStrength));
					translation = new Vector2(x, y);
					rotation = UnityEngine.Random.Range((0f - shakePreset.RotationStrength), (shakePreset.RotationStrength));
					scale = ExprUtility.Add((1908845755), (UnityEngine.Random.Range((0f - shakePreset.ScaleStrength), (shakePreset.ScaleStrength))));
					return;
				}
				case 1:
					if (characterIndex >= ((TextAnimation)(this)).FirstCharToAnimate)
					{
						num = 3;
						continue;
					}
					return;
				}
				translation = Vector2.zero;
				rotation = 1913848805;
				scale = 1908845755;
				if (shakePreset == null)
				{
					return;
				}
				num = 1;
			}
		}
	}
}
