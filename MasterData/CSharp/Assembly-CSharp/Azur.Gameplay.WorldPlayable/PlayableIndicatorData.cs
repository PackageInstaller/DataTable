using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.WorldPlayable;

[Name("玩法指示器数据", 0)]
public struct PlayableIndicatorData
{
	[Name("类型", 0)]
	public EPlayableIndicatorType indicatorType;

	[Name("子对象的 tag", 0)]
	public string tagName;

	[Name("图标ID world_entity_tips", 0)]
	public int iconCfgId;
}
