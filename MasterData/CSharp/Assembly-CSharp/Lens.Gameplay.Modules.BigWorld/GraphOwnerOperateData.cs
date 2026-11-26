using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class GraphOwnerOperateData : ITransmitArgs, IClass
{
	public enum OperateType
	{
		Pause,
		Resume,
		Stop,
		Start
	}

	public enum GraphOwnerType
	{
		flow,
		behaviourTree
	}

	public OperateType operateType;

	public GraphOwnerType graphOwnerType;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
