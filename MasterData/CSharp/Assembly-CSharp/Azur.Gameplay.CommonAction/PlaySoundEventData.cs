namespace Azur.Gameplay.CommonAction;

public class PlaySoundEventData : CommonActionDataBase
{
	public string eventStr;

	public string repelEventStr;

	private bool m_IsDirty;

	private void ValueChanged()
	{
		m_IsDirty = true;
	}

	protected override void OnSaveAsset()
	{
		m_IsDirty = false;
	}

	protected override bool OnGetEditorDirty()
	{
		return m_IsDirty;
	}
}
