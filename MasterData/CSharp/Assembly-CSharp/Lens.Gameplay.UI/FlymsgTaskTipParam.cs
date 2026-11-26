using Lens.Framework;

namespace Lens.Gameplay.UI;

public class FlymsgTaskTipParam : IClass
{
	public int taskId;

	public bool isOver;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		taskId = 0;
		isOver = false;
	}
}
