using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessParallelEnd : ActionProcess
{
	public ActionProcessParallelEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ProcessParallelEnd;
	}

	public override string ToString()
	{
		return $"{base.ToString()}";
	}
}
