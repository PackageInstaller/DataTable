namespace Azur.Gameplay.CommonAction;

public class AirshipBerthActionData : CommonActionDataBase
{
	public float berthTime;

	protected override void OnSaveAsset()
	{
	}

	protected override bool OnGetEditorDirty()
	{
		return true;
	}
}
