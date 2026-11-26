using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_Attendance : GameEventData
{
	private uint count;

	private uint time;

	private bool show = true;

	private bool dayChange;

	public override void PopulateEventData(Activity activityData)
	{
		base.PopulateEventData(activityData);
		Sign sign = activityData.data.sign;
		count = sign.count;
		time = sign.time;
		show = sign.show;
	}
}
