using System;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class PersistentMsgBase
{
	public string m_targetGameUserId;

	public PersistentMsgType m_type;

	public override string ToString()
	{
		return $"TargetUserId={m_targetGameUserId} Type={m_type}";
	}
}
