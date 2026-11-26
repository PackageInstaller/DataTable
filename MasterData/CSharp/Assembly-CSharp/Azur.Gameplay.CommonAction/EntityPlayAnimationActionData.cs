using UnityEngine.Serialization;

namespace Azur.Gameplay.CommonAction;

public class EntityPlayAnimationActionData : CommonActionDataBase
{
	public string animName;

	[FormerlySerializedAs("waitTime")]
	public float defaultWaitTime = 10f;

	public int weaponeId;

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
