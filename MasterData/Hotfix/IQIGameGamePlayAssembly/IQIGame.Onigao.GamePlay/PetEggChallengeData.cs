using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PetEggChallengeData : IReusableClass
{
	public int petEggChallengeCid { get; private set; }

	public CfgPetEggChallenge cfgInfo => TableCenter.petEggChallenge.Get(petEggChallengeCid);

	public List<PetEggChallengeLevelData> petEggChallengeLevelDatas { get; private set; } = new List<PetEggChallengeLevelData>();

	public uint MaxStore => 5u;

	public PetEggChallengeData Update(int cid)
	{
		petEggChallengeCid = cid;
		Init();
		return this;
	}

	private void Init()
	{
		petEggChallengeLevelDatas.Clear();
		foreach (CfgPetEggChallengeLevel data in TableCenter.petEggChallengeLevel.DataList)
		{
			if (data.ChallengeType == petEggChallengeCid)
			{
				PetEggChallengeLevelData item = ClassPool<PetEggChallengeLevelData>.Get().Update(data.Id);
				petEggChallengeLevelDatas.Add(item);
			}
		}
		if (petEggChallengeLevelDatas.Count > 0)
		{
			petEggChallengeLevelDatas.Sort((PetEggChallengeLevelData a, PetEggChallengeLevelData b) => a.cfgInfo.Sorting.CompareTo(b.cfgInfo.Sorting));
		}
	}

	public void OnReset()
	{
		petEggChallengeCid = 0;
		foreach (PetEggChallengeLevelData petEggChallengeLevelData in petEggChallengeLevelDatas)
		{
			ClassPool<PetEggChallengeLevelData>.Put(petEggChallengeLevelData);
		}
		petEggChallengeLevelDatas.Clear();
	}
}
