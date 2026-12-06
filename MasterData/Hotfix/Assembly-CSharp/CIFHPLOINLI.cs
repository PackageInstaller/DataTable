using System.Collections.Generic;
using Animancer;
using UnityEngine;

public static class CIFHPLOINLI
{
	private struct ICBFCDJMMMA
	{
		public int IHCHOJFOAAJ;

		public AnimatorControllerParameterType PAPJDGEPNMB;

		public KBCCFPEPHBO IMBDBDFDNLH;

		public void HEFNMPNECFI(Animator JODIKCJCEIP)
		{
			switch (PAPJDGEPNMB)
			{
			case AnimatorControllerParameterType.Float:
				JODIKCJCEIP.SetFloat(IHCHOJFOAAJ, KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH));
				break;
			case AnimatorControllerParameterType.Int:
				JODIKCJCEIP.SetInteger(IHCHOJFOAAJ, KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH));
				break;
			case AnimatorControllerParameterType.Bool:
				JODIKCJCEIP.SetBool(IHCHOJFOAAJ, KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH));
				break;
			case AnimatorControllerParameterType.Trigger:
				if (KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH))
				{
					JODIKCJCEIP.SetTrigger(IHCHOJFOAAJ);
				}
				break;
			}
		}

		public ICBFCDJMMMA(int LEPFEOJODJI, AnimatorControllerParameterType PAPJDGEPNMB, KBCCFPEPHBO IMBDBDFDNLH)
		{
			IHCHOJFOAAJ = LEPFEOJODJI;
			this.PAPJDGEPNMB = PAPJDGEPNMB;
			this.IMBDBDFDNLH = IMBDBDFDNLH;
		}
	}

	public static void LMJEEKKJPBE(Animator JODIKCJCEIP)
	{
		JODIKCJCEIP.Update(Time.deltaTime);
		Vector3 rootPosition = JODIKCJCEIP.rootPosition;
		Quaternion rootRotation = JODIKCJCEIP.rootRotation;
		AnimatorControllerParameter[] parameters = JODIKCJCEIP.parameters;
		List<ICBFCDJMMMA> list = new List<ICBFCDJMMMA>(parameters.Length);
		AnimatorControllerParameter[] array = parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in array)
		{
			switch (animatorControllerParameter.type)
			{
			case AnimatorControllerParameterType.Float:
				list.Add(new ICBFCDJMMMA(animatorControllerParameter.nameHash, animatorControllerParameter.type, KBCCFPEPHBO.MEKONCAOKFG(JODIKCJCEIP.GetFloat(animatorControllerParameter.nameHash))));
				break;
			case AnimatorControllerParameterType.Int:
				list.Add(new ICBFCDJMMMA(animatorControllerParameter.nameHash, animatorControllerParameter.type, KBCCFPEPHBO.MEKONCAOKFG(JODIKCJCEIP.GetInteger(animatorControllerParameter.nameHash))));
				break;
			case AnimatorControllerParameterType.Bool:
				list.Add(new ICBFCDJMMMA(animatorControllerParameter.nameHash, animatorControllerParameter.type, KBCCFPEPHBO.MEKONCAOKFG(JODIKCJCEIP.GetBool(animatorControllerParameter.nameHash))));
				break;
			case AnimatorControllerParameterType.Trigger:
				list.Add(new ICBFCDJMMMA(animatorControllerParameter.nameHash, animatorControllerParameter.type, KBCCFPEPHBO.MEKONCAOKFG(JODIKCJCEIP.GetBool(animatorControllerParameter.nameHash))));
				break;
			}
		}
		int layerCount = JODIKCJCEIP.layerCount;
		AnimatorStateInfo[] array2 = new AnimatorStateInfo[layerCount];
		AnimatorStateInfo[] array3 = new AnimatorStateInfo[layerCount];
		AnimatorTransitionInfo[] array4 = new AnimatorTransitionInfo[layerCount];
		for (int j = 0; j < layerCount; j++)
		{
			array2[j] = JODIKCJCEIP.GetCurrentAnimatorStateInfo(j);
			array3[j] = JODIKCJCEIP.GetNextAnimatorStateInfo(j);
			array4[j] = JODIKCJCEIP.GetAnimatorTransitionInfo(j);
		}
		JODIKCJCEIP.Rebind();
		JODIKCJCEIP.rootPosition = rootPosition;
		JODIKCJCEIP.rootRotation = rootRotation;
		foreach (ICBFCDJMMMA item in list)
		{
			item.HEFNMPNECFI(JODIKCJCEIP);
		}
		for (int k = 0; k < layerCount; k++)
		{
			AnimatorStateInfo animatorStateInfo = array2[k];
			if (animatorStateInfo.shortNameHash != 0)
			{
				JODIKCJCEIP.Play(animatorStateInfo.shortNameHash, k, animatorStateInfo.normalizedTime % 1f);
			}
			AnimatorTransitionInfo animatorTransitionInfo = array4[k];
			AnimatorStateInfo animatorStateInfo2 = array3[k];
			if (animatorTransitionInfo.nameHash != 0 && animatorStateInfo2.shortNameHash != 0)
			{
				JODIKCJCEIP.Update(0f);
				JODIKCJCEIP.CrossFade(animatorStateInfo2.shortNameHash, 0f, k, animatorStateInfo2.normalizedTime % 1f, animatorTransitionInfo.normalizedTime % 1f);
				JODIKCJCEIP.Update(0f);
			}
		}
		AnimancerComponent component = JODIKCJCEIP.GetComponent<AnimancerComponent>();
		if (component != null && component.IsPlayableInitialized)
		{
			component.Evaluate(0f);
		}
		Debug.LogWarning("Rebind Animator " + JODIKCJCEIP.gameObject.name);
	}
}
