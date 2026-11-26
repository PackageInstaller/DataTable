using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_Task : GameEventData
{
	private int curOrder;

	private bool finish;

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		if (protoData.data != null && protoData.data.dailyTask != null)
		{
			DailyTask dailyTask = protoData.data.dailyTask;
			curOrder = (int)dailyTask.curOrder;
			finish = dailyTask.finish;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		curOrder = 0;
		finish = false;
	}
}
