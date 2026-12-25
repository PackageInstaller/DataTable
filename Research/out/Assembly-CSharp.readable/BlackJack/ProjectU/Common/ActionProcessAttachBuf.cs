using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessAttachBuf : ActionProcess
{
	public BattleActorBase m_srcActor;

	public int m_bufInstanceId;

	public int m_bufId;

	public int m_bufLevel;

	public int m_lifeTime;

	public bool m_processImm;

	public bool m_isShowInScene;

	public List<int> m_disabledByNoSensationBufInstanceIdList;

	public ActionProcessAttachBuf(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_AttachBuf;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, bufId:{m_bufId}, bufInsId={m_bufInstanceId} bufLevel={m_bufLevel} lifeTime={m_lifeTime}";
	}
}
