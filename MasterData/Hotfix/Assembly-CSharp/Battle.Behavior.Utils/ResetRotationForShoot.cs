using UnityEngine;

namespace Battle.Behavior.Utils;

public class ResetRotationForShoot : StateMachineBehaviour
{
	private Vector3 m_OriginForward;

	private bool m_StateExit;

	public override void OnStateEnter(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		m_OriginForward = JODIKCJCEIP.gameObject.transform.forward;
		m_StateExit = false;
	}

	public override void OnStateExit(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		m_StateExit = true;
	}

	public override void OnStateMove(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		JODIKCJCEIP.ApplyBuiltinRootMotion();
		if (m_StateExit)
		{
			JODIKCJCEIP.gameObject.transform.forward = m_OriginForward;
		}
	}
}
