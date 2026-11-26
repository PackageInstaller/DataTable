namespace Azur.Gameplay.CommonAction;

public class HandleUnitDebugData : CommonActionDataBase
{
	public string extraDesc;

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
