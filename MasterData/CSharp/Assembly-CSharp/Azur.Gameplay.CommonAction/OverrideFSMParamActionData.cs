using Azur.Gameplay.World.Object;

namespace Azur.Gameplay.CommonAction;

public class OverrideFSMParamActionData : CommonActionDataBase
{
	public string paramName;

	public EPropertyValueType propertyValueType;

	public int intValue;

	public float floatValue;

	public bool boolValue;

	public string strValue;

	public int unitID;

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
