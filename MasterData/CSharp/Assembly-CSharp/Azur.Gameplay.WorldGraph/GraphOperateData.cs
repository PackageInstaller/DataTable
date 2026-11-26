using Lens.Framework;

namespace Azur.Gameplay.WorldGraph;

public abstract class GraphOperateData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract EOperateType GetOperateType();

	public void OnReset()
	{
		OnClear();
	}

	protected abstract void OnClear();
}
