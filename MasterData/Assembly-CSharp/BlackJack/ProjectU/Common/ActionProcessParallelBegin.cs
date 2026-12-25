using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessParallelBegin : ActionProcess
{
	public ActionProcessParallelBegin(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ProcessParallelBegin;
	}

	public override string ToString()
	{
		return $"{base.ToString()}";
	}
}
