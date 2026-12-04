namespace CSnap.Client;

public class MonoSeasonRankShowTextItem : UIMonoBase
{
	public UITextMeshPro txtSeasonName;

	public UITextMeshPro txtDate;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtSeasonName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDate = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
