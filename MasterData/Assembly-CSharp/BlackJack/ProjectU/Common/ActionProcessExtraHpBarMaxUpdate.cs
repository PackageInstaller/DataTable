using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExtraHpBarMaxUpdate : ActionProcess
{
	public int m_hpMax;

	public int m_hpCur;

	public ActionProcessExtraHpBarMaxUpdate(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ExtraHpBarMaxUpdate;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, hpCur:{m_hpCur}, hpMax:{m_hpMax}";
	}
}
