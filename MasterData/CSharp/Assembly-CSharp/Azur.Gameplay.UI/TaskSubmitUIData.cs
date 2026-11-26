using Azur.Gameplay.Task;

namespace Azur.Gameplay.UI;

public struct TaskSubmitUIData
{
	public bool canStack;

	public bool needSelect;

	public ESubmitPageShowType showType;

	public ESubmitItemShowType itemShowType;

	public int showTipsQuality;

	public string conditionDesc;

	public TaskSubmitEventData data;
}
