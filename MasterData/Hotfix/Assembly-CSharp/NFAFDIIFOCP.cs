using Google.Protobuf;
using UnityEngine;

public class NFAFDIIFOCP<T> : CJGDGOGJDFI where T : IMessage<T>, DJNHOCIIBMF
{
	private readonly T OJONEPKHCFD;

	private readonly FPMEMJGMAJF LCFOKDFLPPJ;

	public void CGOLMBEAJIA()
	{
		if (OJONEPKHCFD == null)
		{
			Debug.LogError("<color=red>NetGmCommand的Msg内容为空!</color>");
		}
		else if (!LMPEDABGEMK.CBAAJNBHAEL(IDJBPFAKFOL()))
		{
			LPODCIIGHID.PJJDODHEOAJ(OJONEPKHCFD, LCFOKDFLPPJ);
		}
	}

	private string IDJBPFAKFOL()
	{
		T oJONEPKHCFD = OJONEPKHCFD;
		if (oJONEPKHCFD != null)
		{
			if (oJONEPKHCFD is HGLGKEONNKK hGLGKEONNKK)
			{
				return hGLGKEONNKK.BJCJGFONDCH;
			}
			if (oJONEPKHCFD is JGGDICDAECD jGGDICDAECD)
			{
				return jGGDICDAECD.BJCJGFONDCH;
			}
			if (oJONEPKHCFD is EGAONPKPNEH eGAONPKPNEH)
			{
				return eGAONPKPNEH.BJCJGFONDCH;
			}
		}
		return null;
	}

	public void OMIJGGBAGBK()
	{
		Debug.LogError("<color=red>网络Gm命令的[撤销]暂未实现!</color>");
	}

	public NFAFDIIFOCP(T IHIJNGMLPPK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OJONEPKHCFD = IHIJNGMLPPK;
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}
}
