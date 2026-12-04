using System.Collections.Generic;
using CfgTable;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class HeroModuleData
{
	public Dictionary<int, HeroData> dicCidHero { get; private set; }

	public HeroData mainCharacterHero
	{
		get
		{
			if (!FindHeroDataByCid(100101, out var heroData))
			{
				return null;
			}
			return heroData;
		}
	}

	public HeroModuleData()
	{
		dicCidHero = new Dictionary<int, HeroData>();
	}

	public void Clear()
	{
		foreach (HeroData value in dicCidHero.Values)
		{
			value.Put2Pool();
		}
		dicCidHero.Clear();
	}

	public bool FindHeroDataByCid(int cid, out HeroData heroData)
	{
		return dicCidHero.TryGetValue(cid, out heroData);
	}

	public void AddHero(HeroPOD pod)
	{
		HeroData heroData = HeroData.ConvertFromPOD(pod);
		dicCidHero.set_Item(heroData.cid, heroData);
	}

	public void AddHero(CfgHero cfg)
	{
		HeroData heroData = HeroData.ConvertFromCfg(cfg);
		heroData.skinCid = cfg.DefaultSkin;
		dicCidHero.set_Item(heroData.cid, heroData);
	}

	public bool HeroExisted(int cid)
	{
		return dicCidHero.ContainsKey(cid);
	}

	public HeroData GetEquipWearer(long equipId)
	{
		if (equipId == 0L)
		{
			return null;
		}
		foreach (HeroData value in dicCidHero.Values)
		{
			foreach (KeyValuePair<int, long> equip in value.equips)
			{
				if (equip.Value == equipId)
				{
					return value;
				}
			}
		}
		return null;
	}

	public HeroData GetPetWearer(long petId)
	{
		if (petId == 0L)
		{
			return null;
		}
		foreach (HeroData value in dicCidHero.Values)
		{
			if (value.petId == petId)
			{
				return value;
			}
		}
		return null;
	}
}
