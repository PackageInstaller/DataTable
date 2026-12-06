using System;
using System.Collections.Generic;
using GF.Trail;
using UnityEngine;

public class ActivationTimeline : StateMachineBehaviour
{
	[Serializable]
	public class Condition
	{
		public string Parameter;

		public Vector2 Range;

		public Condition()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Serializable]
	public struct AnimationTrack
	{
		public string Path;

		public List<Condition> Conditions;

		public List<Vector2Int> Keyframes;
	}

	[SerializeField]
	public List<AnimationTrack> Animations;

	[SerializeField]
	private int m_UniqueId;

	private bool m_Inited;

	private GameObject[] m_Targets;

	private int m_LastFrame = -1;

	public bool ParticleSystemMode;

	private bool m_DisableTimeline;

	public int UniqueId => m_UniqueId;

	public override void OnStateExit(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		/*Error near IL_0003: Unknown opcode: 0xF7*/;
	}

	private static void CFNKLKJEMFD(GameObject IEELGIJIDAL)
	{
		ParticleSystem[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Play();
		}
		CGNKJDPMNPL(IEELGIJIDAL);
	}

	public void PMKLMKCEIEE(bool PPHIDOPBEJG)
	{
		m_DisableTimeline = PPHIDOPBEJG;
	}

	public override void OnStateEnter(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		m_LastFrame = -1;
	}

	public override void OnStateUpdate(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		/*Error near IL_0003: Unknown opcode: 0xF7*/;
	}

	private static void JLEIANPILJJ(GameObject IEELGIJIDAL)
	{
		ParticleSystem[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
		}
		WeaponTrail[] componentsInChildren2 = IEELGIJIDAL.GetComponentsInChildren<WeaponTrail>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].OFCHJEBIIKP();
		}
	}

	private static void CGNKJDPMNPL(GameObject IEELGIJIDAL)
	{
		WeaponTrail[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<WeaponTrail>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].PADJHECFOCO();
		}
	}

	private bool AFLJLACBOCE(AnimationTrack ELNHEKLHDIE, Animator JODIKCJCEIP)
	{
		if (ELNHEKLHDIE.Conditions == null || ELNHEKLHDIE.Conditions.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < ELNHEKLHDIE.Conditions.Count; i++)
		{
			Condition condition = ELNHEKLHDIE.Conditions.get_Item(i);
			float num = JODIKCJCEIP.GetFloat(condition.Parameter);
			if (condition.Range.y <= num || num < condition.Range.x)
			{
				return false;
			}
		}
		return true;
	}

	private void CHKCPIJAAFC(Animator JODIKCJCEIP)
	{
		if (m_Inited)
		{
			return;
		}
		m_Inited = true;
		m_Targets = new GameObject[Animations.Count];
		for (int i = 0; i < Animations.Count; i++)
		{
			AnimationTrack animationTrack = Animations.get_Item(i);
			Transform transform = JODIKCJCEIP.transform.Find(animationTrack.Path);
			if (transform == null)
			{
				Debug.LogError(JODIKCJCEIP.gameObject.name + "下无法定位到节点" + animationTrack.Path + "！");
			}
			else
			{
				m_Targets[i] = transform.gameObject;
			}
		}
		if (!ParticleSystemMode)
		{
			return;
		}
		GameObject[] targets = m_Targets;
		foreach (GameObject gameObject in targets)
		{
			if (!(gameObject == null))
			{
				ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					ParticleSystem.MainModule main = componentsInChildren[k].main;
					main.playOnAwake = false;
				}
				WeaponTrail[] componentsInChildren2 = gameObject.GetComponentsInChildren<WeaponTrail>(includeInactive: true);
				for (int k = 0; k < componentsInChildren2.Length; k++)
				{
					componentsInChildren2[k].PlayOnEnable = false;
				}
			}
		}
	}

	private void HBBCDMFFPAK(Animator JODIKCJCEIP, int PMPFKPHJBBP)
	{
		CHKCPIJAAFC(JODIKCJCEIP);
		for (int i = 0; i < m_Targets.Length; i++)
		{
			GameObject gameObject = m_Targets[i];
			if (gameObject == null)
			{
				continue;
			}
			AnimationTrack eLNHEKLHDIE = Animations.get_Item(i);
			if (!AFLJLACBOCE(eLNHEKLHDIE, JODIKCJCEIP))
			{
				continue;
			}
			Vector2Int vector2Int = new Vector2Int(-1, -1);
			foreach (Vector2Int keyframe in eLNHEKLHDIE.Keyframes)
			{
				if (keyframe.x > m_LastFrame && keyframe.x <= PMPFKPHJBBP && keyframe.x > vector2Int.x)
				{
					vector2Int = keyframe;
				}
			}
			if (vector2Int.x == -1)
			{
				continue;
			}
			bool flag = vector2Int.y != 0;
			if (flag)
			{
				gameObject.SetActive(value: false);
			}
			if (gameObject.activeSelf == flag)
			{
				continue;
			}
			if (ParticleSystemMode)
			{
				gameObject.SetActive(value: true);
				if (flag)
				{
					CFNKLKJEMFD(gameObject);
				}
				else
				{
					JLEIANPILJJ(gameObject);
				}
			}
			else
			{
				gameObject.SetActive(flag);
				if (flag)
				{
					CGNKJDPMNPL(gameObject);
				}
			}
		}
		m_LastFrame = PMPFKPHJBBP;
	}
}
