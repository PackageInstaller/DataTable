using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UITrial : UIBaseData
{
	public TrialTabEnumType trialTab = TrialTabEnumType.Challenge;

	public int challengeID;

	public int towerID;

	public int petEggChallengeID;

	public int residentActivityID;

	public UD_UITrial Sync(TrialTabEnumType challengeTab, int challengeID = 0, int towerID = 0, int petEggChallengeID = 0, int residentActivityID = 0)
	{
		trialTab = challengeTab;
		this.challengeID = challengeID;
		this.towerID = towerID;
		this.petEggChallengeID = petEggChallengeID;
		this.residentActivityID = residentActivityID;
		return this;
	}

	public void Clear()
	{
		trialTab = TrialTabEnumType.Challenge;
		challengeID = 0;
		towerID = 0;
		petEggChallengeID = 0;
		residentActivityID = 0;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_UITrial NewFromPool()
	{
		return ClassPool<UD_UITrial>.Get();
	}
}
