using UnityEngine;

public class RepeatPlayHelper : StateMachineBehaviour
{
	public string exitTrigger;

	public float exitNormalizedTime = 1f;

	private bool m_TriggerDone;

	public override void OnStateEnter(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		m_TriggerDone = false;
	}

	public override void OnStateUpdate(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		if (!m_TriggerDone && IHCFCPEBGJG.normalizedTime >= exitNormalizedTime)
		{
			JODIKCJCEIP.SetTrigger(exitTrigger);
			m_TriggerDone = true;
		}
	}
}
