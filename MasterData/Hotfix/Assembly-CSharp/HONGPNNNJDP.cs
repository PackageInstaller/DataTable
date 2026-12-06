using System.Collections.Generic;
using UnityEngine;

public class HONGPNNNJDP
{
	private Dictionary<string, NMODOMMOFKK> MMACDCPCKPG = new Dictionary<string, NMODOMMOFKK>(10);

	private List<AnimatorStateInfo> HOFGJILDMPP = new List<AnimatorStateInfo>(5);

	private Animator PHKHDFMDGDC;

	public NMODOMMOFKK BGNHFCHAKGP;

	private static readonly int DNJEMNLCKME = DDIFFJADBIG.LJPIIIHIEOB;

	private int GCDGOOJDKKC;

	private void JBFGCCEJBJL(string EFKLPICPEEE, AnimatorControllerParameterType PAPJDGEPNMB)
	{
		BGNHFCHAKGP = NMODOMMOFKK.HFEKOMGOEBP(EFKLPICPEEE, PAPJDGEPNMB);
		BGNHFCHAKGP.BBHEPJMJGBF(PHKHDFMDGDC);
		MMACDCPCKPG.Add(EFKLPICPEEE, BGNHFCHAKGP);
	}

	public void PCBEFCKMKGD(Animator JODIKCJCEIP, float HJMKCLFPFAO)
	{
		foreach (KeyValuePair<string, NMODOMMOFKK> item in MMACDCPCKPG)
		{
			item.Value.ELCOEBPOOEJ(JODIKCJCEIP);
		}
		if (HOFGJILDMPP != null)
		{
			for (int i = 0; i < GCDGOOJDKKC; i++)
			{
				JODIKCJCEIP.playableGraph.Play();
				JODIKCJCEIP.CrossFade(HOFGJILDMPP.get_Item(i).shortNameHash, HJMKCLFPFAO, i);
			}
		}
	}

	public void HJBDIHHJFGD(Animator JODIKCJCEIP)
	{
		foreach (KeyValuePair<string, NMODOMMOFKK> item in MMACDCPCKPG)
		{
			item.Value.ELCOEBPOOEJ(JODIKCJCEIP);
		}
		if (HOFGJILDMPP != null)
		{
			for (int i = 0; i < GCDGOOJDKKC; i++)
			{
				float normalizedTime = HOFGJILDMPP.get_Item(i).normalizedTime % 1f;
				JODIKCJCEIP.Play(HOFGJILDMPP.get_Item(i).shortNameHash, i, normalizedTime);
			}
		}
	}

	public void HJBDIHHJFGD(GameObject BPNAMLNEDMJ)
	{
		Animator component = BPNAMLNEDMJ.GetComponent<Animator>();
		FMENMLDIJCB();
		HJBDIHHJFGD(component);
	}

	public void OHAKAAFFABA(Animator JODIKCJCEIP, bool ABGIDPCIHHI = false)
	{
		if (ABGIDPCIHHI)
		{
			JODIKCJCEIP?.Update(10f);
			JODIKCJCEIP?.Update(10f);
			JODIKCJCEIP?.Update(10f);
		}
		PHKHDFMDGDC = JODIKCJCEIP;
		MMACDCPCKPG.Clear();
		HOFGJILDMPP.Clear();
		GCDGOOJDKKC = JODIKCJCEIP.layerCount;
		for (int i = 0; i < GCDGOOJDKKC; i++)
		{
			AnimatorStateInfo currentAnimatorStateInfo = JODIKCJCEIP.GetCurrentAnimatorStateInfo(i);
			HOFGJILDMPP.Add(currentAnimatorStateInfo);
		}
		AnimatorControllerParameter[] parameters = JODIKCJCEIP.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Int || animatorControllerParameter.type == AnimatorControllerParameterType.Float || animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
			{
				JBFGCCEJBJL(animatorControllerParameter.name, animatorControllerParameter.type);
			}
		}
		PHKHDFMDGDC = null;
	}

	private void FMENMLDIJCB()
	{
		if (HOFGJILDMPP == null)
		{
			return;
		}
		for (int i = 0; i < GCDGOOJDKKC; i++)
		{
			foreach (string item in DDPHHPHJMLK.DMLAAAJAFLL)
			{
				int num = Animator.StringToHash(item);
				_ = HOFGJILDMPP.get_Item(i).shortNameHash;
			}
		}
	}

	public void OHAKAAFFABA(GameObject BPNAMLNEDMJ, bool ABGIDPCIHHI = false)
	{
		PHKHDFMDGDC = BPNAMLNEDMJ.GetComponent<Animator>();
		OHAKAAFFABA(PHKHDFMDGDC, ABGIDPCIHHI);
	}
}
