using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessParallelEnd : ActionProcess
{
	public ActionProcessParallelEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ProcessParallelEnd;
	}

	public override string ToString()
	{
		return $"{base.ToString()}";
	}
}
