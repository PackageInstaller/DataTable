using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BanPickCmd
{
	public BanPickCmdType m_cmdType;

	public ControllerId m_controllerId;

	public List<int> m_paramList = new List<int>();
}
