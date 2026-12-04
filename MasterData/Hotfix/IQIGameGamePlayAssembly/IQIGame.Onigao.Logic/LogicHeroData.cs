using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class LogicHeroData
{
	public long id { get; }

	public CfgHero cfg { get; }

	public int cid => cfg.Id;

	public int skinCid { get; private set; }

	public int awakenLevel { get; private set; }

	public int level { get; private set; }

	public int exp { get; private set; }

	public int star { get; private set; }

	public int fateTrajectory { get; private set; }

	public Dictionary<int, long> equips { get; private set; }

	public Dictionary<int, int> skills { get; private set; }

	public Dictionary<int, int> extraSkills { get; private set; }

	public Dictionary<int, int> allSkills { get; } = new Dictionary<int, int>();

	public int[] attrs { get; private set; } = new int[TableCenter.attribute.DataList.Count + 1];

	public long petId { get; private set; }

	public List<int> accessory { get; private set; } = new List<int>();

	public LogicHeroData(HeroPOD heroPOD)
	{
		id = heroPOD.id;
		cfg = TableCenter.hero.Get(heroPOD.cid);
		SyncData(heroPOD);
	}

	public void SyncData(HeroPOD heroPOD)
	{
		if (id != heroPOD.id)
		{
			throw new ArgumentException();
		}
		skinCid = heroPOD.skinCid;
		awakenLevel = heroPOD.awakenLevel;
		level = heroPOD.level;
		exp = heroPOD.exp;
		star = heroPOD.star;
		fateTrajectory = heroPOD.fateTrajectory;
		equips = heroPOD.equips;
		skills = heroPOD.skills;
		extraSkills = heroPOD.extraSkills ?? new Dictionary<int, int>();
		allSkills.Clear();
		try
		{
			allSkills.AddRange(skills);
			allSkills.AddRange(extraSkills);
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
		for (int i = 0; i < heroPOD.attrs.Length; i++)
		{
			if (i != 1 && i != 7)
			{
				attrs[i] = heroPOD.attrs[i];
			}
		}
		int num = heroPOD.attrs[18];
		if (num != 0)
		{
			attrs[2] = (int)(((float)num / 10000f + 1f) * (float)heroPOD.attrs[2]);
		}
		int num2 = heroPOD.attrs[19];
		if (num2 != 0)
		{
			attrs[3] = (int)(((float)num2 / 10000f + 1f) * (float)heroPOD.attrs[3]);
		}
		int num3 = heroPOD.attrs[20];
		if (num3 != 0)
		{
			attrs[4] = (int)(((float)num3 / 10000f + 1f) * (float)heroPOD.attrs[4]);
		}
		int num4 = heroPOD.attrs[21];
		if (num4 != 0)
		{
			attrs[5] = (int)(((float)num4 / 10000f + 1f) * (float)heroPOD.attrs[5]);
		}
		petId = heroPOD.petId;
		accessory.Clear();
		accessory.AddRange(heroPOD.accessory);
	}
}
