using System.Collections.Generic;
using UnityEngine;

public class StateActivationHelper : StateMachineBehaviour
{
	public List<GameObject> targets;

	public List<string> targetPaths;

	public bool active = true;

	public bool includeEnterTransition = true;

	public bool includeExitTransition = true;

	private bool m_InState;

	public override void OnStateExit(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		ENLGDINJPDG(JODIKCJCEIP);
	}

	public override void OnStateUpdate(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		if (!m_InState)
		{
			if (!JODIKCJCEIP.IsInTransition(DBCJOJGIAGB) && NIDMCCLBGNE(JODIKCJCEIP, IHCFCPEBGJG, DBCJOJGIAGB))
			{
				NMEMMLDEEKB(JODIKCJCEIP);
			}
		}
		else if (!includeExitTransition && JODIKCJCEIP.IsInTransition(DBCJOJGIAGB) && NIDMCCLBGNE(JODIKCJCEIP, IHCFCPEBGJG, DBCJOJGIAGB))
		{
			ENLGDINJPDG(JODIKCJCEIP);
		}
	}

	private void ENLGDINJPDG(Animator JODIKCJCEIP)
	{
		if (!m_InState)
		{
			return;
		}
		if (targets != null)
		{
			foreach (GameObject target in targets)
			{
				if (target != null)
				{
					target.SetActive(!active);
				}
			}
		}
		m_InState = false;
	}

	private bool NIDMCCLBGNE(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		return JODIKCJCEIP.GetCurrentAnimatorStateInfo(DBCJOJGIAGB).fullPathHash == IHCFCPEBGJG.fullPathHash;
	}

	private void GNLOAAOOBNM()
	{
		if (targets == null || targets.Count <= 0)
		{
			return;
		}
		targetPaths = new List<string>();
		foreach (GameObject target in targets)
		{
			if (target != null)
			{
				Animator componentInParent = target.GetComponentInParent<Animator>();
				if (componentInParent != null)
				{
					targetPaths.Add(ENGMGLPAKGK.CKEJGMIPCCB(componentInParent.gameObject, target));
				}
			}
		}
		targets.Clear();
	}

	private void NMEMMLDEEKB(Animator JODIKCJCEIP)
	{
		if (m_InState)
		{
			return;
		}
		if (targets == null || targets.Count == 0)
		{
			targets = new List<GameObject>();
			foreach (string targetPath in targetPaths)
			{
				Transform transform = JODIKCJCEIP.transform.Find(targetPath);
				if (transform != null)
				{
					targets.Add(transform.gameObject);
				}
			}
		}
		if (targets != null)
		{
			foreach (GameObject target in targets)
			{
				if (target != null)
				{
					target.SetActive(active);
				}
			}
		}
		m_InState = true;
	}

	public override void OnStateEnter(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		m_InState = false;
		if (includeEnterTransition || NIDMCCLBGNE(JODIKCJCEIP, IHCFCPEBGJG, DBCJOJGIAGB))
		{
			NMEMMLDEEKB(JODIKCJCEIP);
		}
	}
}
