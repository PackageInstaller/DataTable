using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeMap : ActionProcess
{
	public int m_mapResIndex;

	public int m_mapResId;

	public ActionProcessChangeMap(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ChangeMap;
	}
}
