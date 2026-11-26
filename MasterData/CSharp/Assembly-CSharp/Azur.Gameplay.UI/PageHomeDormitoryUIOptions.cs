namespace Azur.Gameplay.UI;

public class PageHomeDormitoryUIOptions : UIOptions
{
	public uint BuildingGuid;

	public int SelectHomeDormIndex;

	public override void OnReset()
	{
		base.OnReset();
		BuildingGuid = 0u;
		SelectHomeDormIndex = 0;
	}
}
