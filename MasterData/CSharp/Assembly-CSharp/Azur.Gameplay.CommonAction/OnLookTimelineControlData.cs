namespace Azur.Gameplay.CommonAction;

public class OnLookTimelineControlData : CommonActionDataBase
{
	public long TimelineID = -1L;

	public OnLookTimelineControlType type = OnLookTimelineControlType.Preload;

	public bool isAsync;

	public bool isHide;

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
