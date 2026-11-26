namespace Azur.Gameplay.Timeline;

public sealed class AssetLoadFlowResultItem
{
	public int DataIndex;

	public EAssetType AssetType;

	public bool Success;

	public LoadPipelineResult PipelineResult;
}
