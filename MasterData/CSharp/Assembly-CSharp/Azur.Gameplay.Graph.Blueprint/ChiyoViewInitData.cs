using Lens.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

public abstract class ChiyoViewInitData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract EChiyoPerformanceViewType viewType { get; }

	public abstract void OnReset();
}
