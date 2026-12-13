namespace BlackJack.ProjectU.Common;

public class CharAssistUint
{
	public int m_charId;

	public ControllerId m_controllerId;

	public override bool Equals(object _1)
	{
		if (!(_1 is CharAssistUint charAssistUint))
		{
			return false;
		}
		if (charAssistUint.m_charId == m_charId)
		{
			return charAssistUint.m_controllerId == m_controllerId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
