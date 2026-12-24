namespace VGame.Mono.VFX
{
	[ExecuteAlways]
	public class FogController : MonoBehaviour
	{
		private static int existControllerNum;

		private static Color originalColor;

		private static FogMode originalMode;

		private static float originalDensity;

		private static float originalStartDistance;

		private static float originalEndDistance;

		public Color Color;

		public FogMode Mode = (FogMode)(1);

		public float Density;

		public float Start;

		public float End;

		private void OnEnable()
		{
			int num;
			if (existControllerNum == 0)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				existControllerNum += ExprUtility.Xor((-2097817526), (-2097817525));
				return;
			}
			originalColor = RenderSettings.fogColor;
			originalMode = RenderSettings.fogMode;
			originalDensity = RenderSettings.fogDensity;
			originalStartDistance = RenderSettings.fogStartDistance;
			originalEndDistance = RenderSettings.fogEndDistance;
			goto IL_0076;
		}

		private void Update()
		{
			RenderSettings.fogColor = (Color);
			RenderSettings.fogMode = (FogMode)((int)Mode);
			RenderSettings.fogDensity = (Density);
			RenderSettings.fogStartDistance = (Start);
			RenderSettings.fogEndDistance = (End);
		}

		private void OnDisable()
		{
						goto __obf_state_197_default;
			__obf_state_197_0:
				RenderSettings.fogColor = (originalColor);
				RenderSettings.fogMode = (FogMode)((int)originalMode);
				RenderSettings.fogDensity = (originalDensity);
				RenderSettings.fogStartDistance = (originalStartDistance);
				RenderSettings.fogEndDistance = (originalEndDistance);
				return;
			__obf_state_197_default:
				existControllerNum -= 1;
				if (existControllerNum == 0)
				{
					goto __obf_state_197_0;
				}
				return;


		}
	}
}
