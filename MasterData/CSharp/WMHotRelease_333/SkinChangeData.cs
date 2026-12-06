public class SkinChangeData : BattlePerformData
{
	private BaseUnitView _view;

	private string _skinName;

	private string _lastSkin;

	public void Init(BaseUnitView view, string skinName)
	{
		_view = view;
		_skinName = skinName;
		_lastSkin = view.lastSkin;
	}

	public override void PreExcute()
	{
		_view.ChangeSkinForPreview(_skinName);
	}

	public override void OnPerform()
	{
		_view.ChangeSkin(_skinName);
	}

	public override void Clear()
	{
		base.Clear();
		_view = null;
		_skinName = null;
	}
}
