namespace Azur.Gameplay.CommonAction;

public class PlayAnimationByIndexActionData : CommonActionDataBase
{
	public int index;

	public string animName;

	public bool isWait;

	public float waitTime;

	protected override void OnSaveAsset()
	{
	}

	protected override bool OnGetEditorDirty()
	{
		return false;
	}
}
