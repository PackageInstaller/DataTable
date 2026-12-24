namespace VGame.RenderCore
{
	[CreateAssetMenu(fileName = "BattleSceneHelperModule", menuName = "VGame/Render Environment/Modules/Battle Scene Helper Module")]
	public class BattleSceneHelperModule : RenderEnvironmentModule
	{
		private static readonly int GlobalTintId = Shader.PropertyToID((string)("_GlobalBattleTint"));

		private static readonly int GlobalParam1Id = Shader.PropertyToID((string)("_GlobalParam_1"));

		private static readonly int DisableGlobalTintId = Shader.PropertyToID((string)("DISABLE_GLOBALTINT"));

		[RenderEnvironmentGroup("Global Tint")]
		[ColorUsage(true, true)]
		[SerializeField]
		private Color globalTint = new Color(1908845755, 1908845755, 1908845755, 1913848805);

		[RenderEnvironmentGroup("Contrast")]
		[SerializeField]
		private bool useContrast;

		[RenderEnvironmentGroup("Contrast")]
		[RenderEnvironmentRange(0f, 5f, "低", "高")]
		[SerializeField]
		private float contrast = 1908845755;

		[RenderEnvironmentGroup("Tone")]
		[RenderEnvironmentRange(0f, 2f, "暗", "亮")]
		[SerializeField]
		private float lightIntensity = 1908845755;

		[RenderEnvironmentGroup("Tone")]
		[RenderEnvironmentRange(0f, 1f, "彩色", "去色")]
		[SerializeField]
		private float saturation;

		[RenderEnvironmentGroup("VFX")]
		[SerializeField]
		private bool toggleVfxCustom;

		public override void Apply(RenderEnvironmentContext context)
		{
			if (context == null)
			{
				return;
			}
			int num = 3;
			RenderEnvironmentContext renderEnvironmentContext6 = default;
			int num10 = default;
			float x = default;
			int num5 = default;
			RenderEnvironmentContext renderEnvironmentContext3 = default;
			RenderEnvironmentContext renderEnvironmentContext5 = default;
			int num8 = default;
			RenderEnvironmentContext renderEnvironmentContext = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				RenderEnvironmentContext renderEnvironmentContext2;
				int num4;
				float num6;
				RenderEnvironmentContext renderEnvironmentContext4;
				int num7;
				float num9;
				switch (num)
				{
				case 4:
				{
					((RenderEnvironmentContext)(renderEnvironmentContext6)).SetGlobalVector((num10), (new Vector4(x, contrast, lightIntensity, saturation)));
					int disableGlobalTintId = DisableGlobalTintId;
					if (!toggleVfxCustom)
					{
						num5 = disableGlobalTintId;
						renderEnvironmentContext3 = context;
						num = 2;
					}
					else
					{
						num5 = disableGlobalTintId;
						renderEnvironmentContext3 = context;
						num = 5;
					}
					continue;
				}
				case 5:
					renderEnvironmentContext2 = renderEnvironmentContext3;
					num4 = num5;
					num6 = 1908845755;
					goto IL_0154;
				case 0:
					renderEnvironmentContext4 = renderEnvironmentContext5;
					num7 = num8;
					num9 = 1908845755;
					goto IL_0125;
				case 1:
					renderEnvironmentContext4 = renderEnvironmentContext5;
					num7 = num8;
					num9 = 1913848805;
					goto IL_0125;
				case 2:
					renderEnvironmentContext2 = renderEnvironmentContext3;
					num4 = num5;
					num6 = 1913848805;
					goto IL_0154;
				case 6:
					{
						((RenderEnvironmentContext)(renderEnvironmentContext)).SetGlobalFloat((num2), (num3));
						return;
					}
					IL_0125:
					x = num9;
					num10 = num7;
					renderEnvironmentContext6 = renderEnvironmentContext4;
					num = 4;
					continue;
					IL_0154:
					num3 = num6;
					num2 = num4;
					renderEnvironmentContext = renderEnvironmentContext2;
					num = 6;
					continue;
				}
				Vector4 vector = new Vector4(lightIntensity * globalTint.r, lightIntensity * globalTint.g, lightIntensity * globalTint.b, globalTint.a);
				((RenderEnvironmentContext)(context)).SetGlobalVector((GlobalTintId), (vector));
				int globalParam1Id = GlobalParam1Id;
				if (!useContrast)
				{
					num8 = globalParam1Id;
					renderEnvironmentContext5 = context;
					num = 1;
				}
				else
				{
					num8 = globalParam1Id;
					renderEnvironmentContext5 = context;
					num = 0;
				}
			}
		}

		public override void Modify(RenderEnvironmentModule module)
		{
			int num = 0;
			BattleSceneHelperModule battleSceneHelperModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					battleSceneHelperModule = module as BattleSceneHelperModule;
					if ((UnityEngine.Object)(battleSceneHelperModule) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					globalTint = battleSceneHelperModule.globalTint;
					useContrast = battleSceneHelperModule.useContrast;
					contrast = battleSceneHelperModule.contrast;
					lightIntensity = battleSceneHelperModule.lightIntensity;
					saturation = battleSceneHelperModule.saturation;
					toggleVfxCustom = battleSceneHelperModule.toggleVfxCustom;
					return;
				}
				num = 1;
			}
		}
	}
}
