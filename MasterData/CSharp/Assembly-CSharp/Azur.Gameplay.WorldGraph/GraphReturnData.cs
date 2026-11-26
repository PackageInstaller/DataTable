using Lens.Framework;

namespace Azur.Gameplay.WorldGraph;

public abstract class GraphReturnData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		OnClear();
	}

	protected abstract void OnClear();
}
