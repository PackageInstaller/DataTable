namespace VGame.RenderCore
{
	[CreateAssetMenu(fileName = "CharMaterialGlobalModule", menuName = "VGame/Render Environment/Modules/Char Material Global Module")]
	public class CharMaterialGlobalModule : RenderEnvironmentModule
	{
		private static readonly int ContrastShaderId = Shader.PropertyToID((string)("_ContrastAmountGlobal"));

		private static readonly int SkylightShaderId = Shader.PropertyToID((string)("_GlobalSkylightIntensity"));

		private static readonly int UseGlobalShaderId = Shader.PropertyToID((string)("_UseGlobalLight"));

		private static readonly int LightColorShaderId = Shader.PropertyToID((string)("_GlobalLightCol"));

		private static readonly int ShadowColorShaderId = Shader.PropertyToID((string)("_GlobalShadowCol"));

		private static readonly int DisableSceneShadowShaderId = Shader.PropertyToID((string)("_GlobalDisableSceneShadow"));

		[RenderEnvironmentGroup("Character Global")]
		[RenderEnvironmentRange(0f, 1f, "无", "强")]
		[SerializeField]
		private float decolorization;

		[RenderEnvironmentGroup("Character Global")]
		[RenderEnvironmentRange(0f, 1f, "暗", "亮")]
		[SerializeField]
		private float skylightIntensity;

		[RenderEnvironmentGroup("Character Global")]
		[ColorUsage(true, true)]
		[SerializeField]
		private Color globalLightColor = Color.white;

		[RenderEnvironmentGroup("Character Global")]
		[ColorUsage(true, true)]
		[SerializeField]
		private Color globalShadowColor = Color.white;

		[RenderEnvironmentGroup("Shadow")]
		[SerializeField]
		private bool globalDisableSceneShadow;

		public override void Apply(RenderEnvironmentContext context)
		{
			if (context == null)
			{
				return;
			}
			int num = 2;
			RenderEnvironmentContext renderEnvironmentContext3 = default;
			int num5 = default;
			RenderEnvironmentContext renderEnvironmentContext = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				RenderEnvironmentContext renderEnvironmentContext2;
				int num4;
				float num6;
				switch (num)
				{
				case 3:
					renderEnvironmentContext2 = renderEnvironmentContext3;
					num4 = num5;
					num6 = 1913848805;
					goto IL_00e3;
				case 0:
					renderEnvironmentContext2 = renderEnvironmentContext3;
					num4 = num5;
					num6 = 1908845755;
					goto IL_00e3;
				case 1:
					{
						((RenderEnvironmentContext)(renderEnvironmentContext)).SetGlobalFloat((num2), (num3));
						return;
					}
					IL_00e3:
					num3 = num6;
					num2 = num4;
					renderEnvironmentContext = renderEnvironmentContext2;
					num = 1;
					continue;
				}
				((RenderEnvironmentContext)(context)).SetGlobalFloat((UseGlobalShaderId), (1908845755));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((ContrastShaderId), (decolorization));
				((RenderEnvironmentContext)(context)).SetGlobalFloat((SkylightShaderId), (skylightIntensity));
				((RenderEnvironmentContext)(context)).SetGlobalColor((LightColorShaderId), (globalLightColor));
				((RenderEnvironmentContext)(context)).SetGlobalColor((ShadowColorShaderId), (globalShadowColor));
				int disableSceneShadowShaderId = DisableSceneShadowShaderId;
				if (!globalDisableSceneShadow)
				{
					num5 = disableSceneShadowShaderId;
					renderEnvironmentContext3 = context;
					num = 3;
				}
				else
				{
					num5 = disableSceneShadowShaderId;
					renderEnvironmentContext3 = context;
					num = 0;
				}
			}
		}

		public override void Modify(RenderEnvironmentModule module)
		{
			int num = 0;
			CharMaterialGlobalModule charMaterialGlobalModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					charMaterialGlobalModule = module as CharMaterialGlobalModule;
					if ((UnityEngine.Object)(charMaterialGlobalModule) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					decolorization = charMaterialGlobalModule.decolorization;
					skylightIntensity = charMaterialGlobalModule.skylightIntensity;
					globalLightColor = charMaterialGlobalModule.globalLightColor;
					globalShadowColor = charMaterialGlobalModule.globalShadowColor;
					globalDisableSceneShadow = charMaterialGlobalModule.globalDisableSceneShadow;
					return;
				}
				num = 1;
			}
		}
	}
}
