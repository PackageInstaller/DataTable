[Serializable]
[VolumeComponentMenuForRenderPipeline("Post-processing/Effect High Quality Bloom", new Type[] { typeof(UniversalRenderPipeline) })]
public class EffectHighQualityBloom : HighQualityBloom
{
	public new static BoolParameter enable = new BoolParameter(value: true);

	public new static RenderPriorityParameter renderPriority = new RenderPriorityParameter
	{
		value = RenderPriority.Balanced
	};

	public new static QualityParameter quality = new QualityParameter
	{
		value = Quality.High
	};

	public new bool IsActive()
	{
		if (WrappersManagerImpl.IsPatched(0))
		{
			return WrappersManagerImpl.GetPatch(0).__Gen_Wrap_0(this);
		}
		if (base.IsActive())
		{
			return (GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset).effectOffTheScreenFeatureState;
		}
		return false;
	}
}
