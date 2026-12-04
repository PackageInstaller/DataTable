using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class OutLineInfoComponent : BaseComponent
{
	public EOutlineState m_LastMask;

	public EOutlineState m_Mask;

	public override void OnReset()
	{
		m_Mask = EOutlineState.Disable;
		m_LastMask = EOutlineState.Disable;
	}

	public bool CompareToStorageSample()
	{
		if (m_LastMask != m_Mask)
		{
			m_LastMask = m_Mask;
			return true;
		}
		return false;
	}

	public void SetOutLineState(EOutlineState state)
	{
		m_Mask = state;
	}
}
