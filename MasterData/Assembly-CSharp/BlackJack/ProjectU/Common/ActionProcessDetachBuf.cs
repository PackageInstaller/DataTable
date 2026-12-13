using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessDetachBuf : ActionProcess
{
	public int m_bufInstanceId;

	public int m_bufId;

	public List<int> m_disabledByNoSensationBufInstanceIdList;

	public ActionProcessDetachBuf(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_DetachBuf;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, bufId:{m_bufId} bufInsId={m_bufInstanceId}";
	}
}
