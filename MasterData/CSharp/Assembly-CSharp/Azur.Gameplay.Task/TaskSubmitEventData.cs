using System.Collections.Generic;
using Azur.Gameplay.Modules;

namespace Azur.Gameplay.Task;

public class TaskSubmitEventData
{
	public EItemType itemBigType;

	public int conditionId;

	public int indexInNode;

	public long conditionInfoId;

	public int itemSmallType;

	public int itemCount;

	public List<int> itemIds;

	public List<TaskSubItemData> itemDatas;
}
