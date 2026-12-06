using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class JPHOLOFMMHB : global::GHFAAMMIEKH<ALCHGKNLBOJ>
{
	[CompilerGenerated]
	private void GFBEGPMHGIO(bool NBGPKFCBCMC)
	{
		KIKIGOOBEJP();
	}

	public JPHOLOFMMHB(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void HPEMFOAJBLD()
	{
		if (!LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL).GLCJDLNIACG.BLKKMEFHGAC)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.MNEEDKFAEAC.Contains(FDGBMNHFJAL))
			{
				KIKIGOOBEJP();
				return;
			}
			Singleton<OGNDAJIEOHA>.Instance.MNEEDKFAEAC.Add(FDGBMNHFJAL);
		}
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			KIKIGOOBEJP();
			return;
		}
		Action<bool> content = (bool NBGPKFCBCMC) =>
		{
			KIKIGOOBEJP();
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(301007u, Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ, content);
	}
}
