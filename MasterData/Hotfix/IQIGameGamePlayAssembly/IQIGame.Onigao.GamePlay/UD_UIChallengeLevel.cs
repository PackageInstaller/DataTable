using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UIChallengeLevel : UIBaseData
{
	public int challengeType;

	public static UD_UIChallengeLevel Create(int challengeType)
	{
		UD_UIChallengeLevel uD_UIChallengeLevel = ClassPool<UD_UIChallengeLevel>.Get();
		uD_UIChallengeLevel.challengeType = challengeType;
		return uD_UIChallengeLevel;
	}

	public override void OnPoolReset()
	{
		challengeType = 0;
	}
}
