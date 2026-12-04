using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PetEggChallengeModuleData
{
	public int lastChallengePetEggTime { get; set; }

	public List<PetEggChallengeData> petEggChallengeDatas { get; set; }

	public int nextChallengeTime => TableCenter.global.PetEggChallengeCD + lastChallengePetEggTime;

	public static PetEggChallengeModuleData Create(int lastChallengePetEggTime)
	{
		PetEggChallengeModuleData petEggChallengeModuleData = new PetEggChallengeModuleData();
		petEggChallengeModuleData.Init(lastChallengePetEggTime);
		return petEggChallengeModuleData;
	}

	private void Init(int lastChallengePetEggTime)
	{
		this.lastChallengePetEggTime = lastChallengePetEggTime;
		petEggChallengeDatas = new List<PetEggChallengeData>();
		foreach (CfgPetEggChallenge data in TableCenter.petEggChallenge.DataList)
		{
			PetEggChallengeData item = ClassPool<PetEggChallengeData>.Get().Update(data.Id);
			petEggChallengeDatas.Add(item);
		}
	}

	public void Clear()
	{
		lastChallengePetEggTime = 0;
		foreach (PetEggChallengeData petEggChallengeData in petEggChallengeDatas)
		{
			ClassPool<PetEggChallengeData>.Put(petEggChallengeData);
		}
		petEggChallengeDatas.Clear();
	}
}
