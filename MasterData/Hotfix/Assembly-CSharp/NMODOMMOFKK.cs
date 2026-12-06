using LogEngine;
using UnityEngine;

public struct NMODOMMOFKK
{
	public int PKMFHELEFJL;

	public KBCCFPEPHBO IMBDBDFDNLH;

	public AnimatorControllerParameterType PAPJDGEPNMB;

	public void ELCOEBPOOEJ(Animator JODIKCJCEIP)
	{
		if (null == JODIKCJCEIP)
		{
			LoggerHelper.Error("ApplyParam Animator = null");
			return;
		}
		switch (PAPJDGEPNMB)
		{
		case AnimatorControllerParameterType.Int:
			JODIKCJCEIP.SetInteger(PKMFHELEFJL, KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH));
			break;
		case AnimatorControllerParameterType.Float:
			JODIKCJCEIP.SetFloat(PKMFHELEFJL, KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH));
			break;
		case AnimatorControllerParameterType.Bool:
			JODIKCJCEIP.SetBool(PKMFHELEFJL, KBCCFPEPHBO.MEKONCAOKFG(IMBDBDFDNLH));
			break;
		default:
			LoggerHelper.Error($"ApplyParam 不支持该参数 = {PAPJDGEPNMB}");
			break;
		}
	}

	public void BBHEPJMJGBF(Animator JODIKCJCEIP)
	{
		if (null == JODIKCJCEIP)
		{
			LoggerHelper.Error("CopyParam Animator = null");
			return;
		}
		switch (PAPJDGEPNMB)
		{
		case AnimatorControllerParameterType.Int:
			IMBDBDFDNLH = KBCCFPEPHBO.MEKONCAOKFG(JODIKCJCEIP.GetInteger(PKMFHELEFJL));
			break;
		case AnimatorControllerParameterType.Float:
			IMBDBDFDNLH = KBCCFPEPHBO.MEKONCAOKFG(JODIKCJCEIP.GetFloat(PKMFHELEFJL));
			break;
		case AnimatorControllerParameterType.Bool:
			IMBDBDFDNLH = KBCCFPEPHBO.MEKONCAOKFG(JODIKCJCEIP.GetBool(PKMFHELEFJL));
			break;
		default:
			LoggerHelper.Error($"CopyParam 不支持该参数 = {PAPJDGEPNMB}");
			break;
		}
	}

	public static NMODOMMOFKK HFEKOMGOEBP(string FEDMEPKKFNC, AnimatorControllerParameterType PAPJDGEPNMB)
	{
		NMODOMMOFKK result = default;
		result.PKMFHELEFJL = Animator.StringToHash(FEDMEPKKFNC);
		result.PAPJDGEPNMB = PAPJDGEPNMB;
		result.IMBDBDFDNLH = default;
		return result;
	}
}
