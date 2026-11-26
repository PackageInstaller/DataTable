namespace Azur.Gameplay.CommonAction;

public class FallStepTransportData : CommonActionDataBase
{
	public bool useTaskConfigPoint;

	public int pointId;

	private bool m_IsDirty;

	protected override void OnSaveAsset()
	{
		m_IsDirty = false;
	}

	protected override bool OnGetEditorDirty()
	{
		return m_IsDirty;
	}
}
