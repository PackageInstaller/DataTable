namespace Lens.Gameplay.Story.ResStream;

public class AssetResUnit : StoryResUnit
{
	protected override string LogTag => "【流式加载】资产";

	public AssetResUnit(AssetResEntry e)
		: base(e)
	{
	}
}
