[Serializable]
[VolumeComponentMenuForRenderPipeline("Post-processing/Second High Quality Bloom", new Type[] { typeof(UniversalRenderPipeline) })]
public class SecondHighQualityBloom : HighQualityBloom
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
}
