namespace Extends.AnalyticalVolumetricLight
{
	public class AnalyticalVolumetricLightFeature : ScriptableRendererFeature
	{
		[SerializeField]
		private AnalyticalVolumetricLightSettings _settings;

		private AnalyticalVolumetricLightPass _avlPass;

		public override void Create()
		{
			int num = 1;
			AnalyticalVolumetricLightPass analyticalVolumetricLightPass = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_settings == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
				{
					AnalyticalVolumetricLightPass avlPass = _avlPass;
					if (avlPass == null)
					{
						analyticalVolumetricLightPass = avlPass;
						num = 4;
					}
					else
					{
						analyticalVolumetricLightPass = avlPass;
						num = 0;
					}
					break;
				}
				case 0:
					((AnalyticalVolumetricLightPass)(analyticalVolumetricLightPass)).Cleanup();
					goto case 4;
				case 4:
					num = 2;
					break;
				case 2:
					_avlPass = new AnalyticalVolumetricLightPass(_settings);
					return;
				}
			}
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((AnalyticalVolumetricLightSettings)(_settings)).IsValid)
					{
						break;
					}
					return;
				case 1:
					((AnalyticalVolumetricLightPass)(_avlPass)).Setup((ScriptableRenderer)(renderer));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_avlPass));
					return;
				}
				num = 1;
			}
		}

		protected override void Dispose(bool disposing)
		{
			int num = 2;
			AnalyticalVolumetricLightPass analyticalVolumetricLightPass = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 1;
					continue;
				case 0:
					((AnalyticalVolumetricLightPass)(analyticalVolumetricLightPass)).Cleanup();
					goto case 3;
				case 1:
					((ScriptableRendererFeature)(this)).Dispose(((disposing ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				AnalyticalVolumetricLightPass avlPass = _avlPass;
				if (avlPass == null)
				{
					analyticalVolumetricLightPass = avlPass;
					num = 3;
				}
				else
				{
					analyticalVolumetricLightPass = avlPass;
					num = 0;
				}
			}
		}
	}
}
