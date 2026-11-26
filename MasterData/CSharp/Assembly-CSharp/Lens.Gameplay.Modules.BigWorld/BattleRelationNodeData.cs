using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleRelationNodeData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
