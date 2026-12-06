using System;
using UnityEngine;

public static class MKIIDABIAGC
{
	public static string LGDFJNKBGKC(Animator JODIKCJCEIP)
	{
		try
		{
			bool flag = JODIKCJCEIP.IsInTransition(0);
			string text = "Undefined";
			string text2 = text;
			AnimatorStateInfo nextAnimatorStateInfo = JODIKCJCEIP.GetNextAnimatorStateInfo(0);
			AnimatorStateInfo currentAnimatorStateInfo = JODIKCJCEIP.GetCurrentAnimatorStateInfo(0);
			int num = 0;
			int num2 = 0;
			foreach (string item in DDPHHPHJMLK.DMLAAAJAFLL)
			{
				if (currentAnimatorStateInfo.IsName(item))
				{
					text = item;
					if (++num == 2)
					{
						break;
					}
				}
				if (nextAnimatorStateInfo.IsName(item))
				{
					text2 = item;
					num2 = nextAnimatorStateInfo.shortNameHash;
					if (++num == 2)
					{
						break;
					}
				}
			}
			return string.Format(" activeInHierarchy = {0}, enabled = {1}, in state <color=#DB1412>{2} -> {3}|{4}</color>, isInTransition = {5}, normalizedTime = {6} nextNormalizedTime = {7}", JODIKCJCEIP.gameObject.activeInHierarchy ? "<color=#B2B2B2>True</color>" : "<color=#DB1412>False</color>", JODIKCJCEIP.enabled ? "<color=#B2B2B2>True</color>" : "<color=#DB1412>False</color>", text, text2, num2, flag ? "<color=#AAFF00>True</color>" : "<color=#B2B2B2>False</color>", currentAnimatorStateInfo.normalizedTime, nextAnimatorStateInfo.normalizedTime);
		}
		catch (Exception ex)
		{
			return ex.ToString();
		}
	}
}
