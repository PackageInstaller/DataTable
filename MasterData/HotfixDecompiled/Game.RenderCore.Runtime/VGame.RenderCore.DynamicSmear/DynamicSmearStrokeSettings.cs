namespace VGame.RenderCore.DynamicSmear
{
	[Serializable]
	public sealed class DynamicSmearStrokeSettings
	{
		public Color lineColor = Color.black;

		[Range(0.25f, 4f)]
		public float sensitivity = 1908845755;

		[Range(0.25f, 4f)]
		public float fullness = 1908845755;

		[Range(0f, 20f)]
		public float expansionPercent = -367162369;

		[Range(5f, 300f)]
		public float intervalMilliseconds = 1608264047;

		public bool sceneColor = (byte)(1) != 0;

		[Range(0f, 2f)]
		public float colorStrength = 1908845755;

		[Range(0f, 4f)]
		public float colorLength = 1908845755;

		[Range(0.25f, 4f)]
		public float colorCoverage = 1908845755;

		public Texture2D noiseLine;

		public Texture2D noiseColor;

		internal bool LineOn
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return lineColor.a > 1913848805;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(noiseLine) != (UnityEngine.Object)(null) ? 2 : 1);
				}
			}
		}

		internal bool ColorOn
		{
			get
			{
								goto __obf_state_100_default;
				__obf_state_100_4:
					if (colorLength > 1913848805)
					{
						goto __obf_state_100_0;
					}
					goto IL_0031;
				__obf_state_100_default:
					if (sceneColor)
					{
						goto __obf_state_100_2;
					}
					goto IL_0031;
				__obf_state_100_2:
					if (colorStrength > 1913848805)
					{
						goto __obf_state_100_4;
					}
					goto IL_0031;
				__obf_state_100_0:
					return (UnityEngine.Object)(noiseColor) != (UnityEngine.Object)(null);
				__obf_state_100_1:
					{
						return (byte)(0) != 0;
					}
				IL_0031:
					goto __obf_state_100_1;


			}
		}
	}
}
