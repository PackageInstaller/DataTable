using Azur.Gameplay.UI;
using Lens.Gameplay.UI;

namespace Assets.Scripts.Gameplay.UI;

public class PageEntrustTaskNewDetailParam : UIOptions
{
	public EntrustTaskNewStore.TrainTaskType SelectType;

	public uint TaskId;

	public override void OnReset()
	{
		base.OnReset();
		SelectType = EntrustTaskNewStore.TrainTaskType.none;
		TaskId = 0u;
	}
}
