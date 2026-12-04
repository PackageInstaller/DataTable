using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UIPetEggChallengeLevel : UIBaseData
{
	public int petEggChallengeCid { get; set; }

	public static UD_UIPetEggChallengeLevel Create(int petEggChallengeLevel)
	{
		UD_UIPetEggChallengeLevel uD_UIPetEggChallengeLevel = ClassPool<UD_UIPetEggChallengeLevel>.Get();
		uD_UIPetEggChallengeLevel.petEggChallengeCid = petEggChallengeLevel;
		return uD_UIPetEggChallengeLevel;
	}

	public override void OnPoolReset()
	{
		petEggChallengeCid = 0;
	}
}
