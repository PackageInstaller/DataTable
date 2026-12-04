using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class FormationData : IReusableClass
{
	private Dictionary<int, FormationHeroData> m_heros;

	public int formId { get; private set; } = -1;

	public string formName { get; private set; }

	public int captainHeroCid { get; private set; }

	public Dictionary<int, FormationHeroData> heroes
	{
		get
		{
			if (m_heros == null)
			{
				m_heros = new Dictionary<int, FormationHeroData>();
			}
			return m_heros;
		}
		set
		{
			m_heros = value;
		}
	}

	public int fightPower
	{
		get
		{
			int num = 0;
			foreach (FormationHeroData value in heroes.Values)
			{
				if (value.heroData != null)
				{
					num += value.heroData.fightPower;
				}
			}
			return num;
		}
	}

	public int heroCountInForm { get; private set; }

	public uint MaxStore => 10u;

	public FormationData SetFormId(int formId)
	{
		this.formId = formId;
		return this;
	}

	public void Sync(FormationPOD pod)
	{
		formId = pod.formId;
		formName = pod.formName;
		captainHeroCid = pod.captainHeroCid;
		heroCountInForm = 0;
		for (int i = 0; i < FormationConst.MaxMemberCount; i++)
		{
			int num = Singleton<FormationModule>.Instance.FormIndex2Pos(i);
			if (pod.heroes.TryGetValue(num, out var value))
			{
				PutPODIntoHeroList(num, value);
				if (value.id != 0L)
				{
					heroCountInForm++;
				}
			}
			else
			{
				PutPODIntoHeroList(num, null);
			}
		}
	}

	private void PutPODIntoHeroList(int pos, FormationHeroPOD pod)
	{
		if (heroes.TryGetValue(pos, out var value))
		{
			value.Sync(pod);
			return;
		}
		value = new FormationHeroData();
		value.Init(this, pos).Sync(pod);
		heroes.Add(pos, value);
	}

	public FormationHeroData GetFormationHeroData(int pos)
	{
		if (!heroes.TryGetValue(pos, out var value))
		{
			return null;
		}
		return value;
	}

	public FormationHeroData GetFormationHeroDataByHeroCid(int cid)
	{
		foreach (FormationHeroData value in heroes.Values)
		{
			if (value.cid == cid)
			{
				return value;
			}
		}
		return null;
	}

	public int GetFormationHeroPosByHeroCid(int cid)
	{
		foreach (KeyValuePair<int, FormationHeroData> hero in heroes)
		{
			if (hero.Value.cid == cid)
			{
				return hero.Key;
			}
		}
		return -1;
	}

	public int GetRegularCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, FormationHeroData> hero in heroes)
		{
			if (hero.Value.heroData != null && hero.Key < FormationConst.BenchStartPos)
			{
				num++;
			}
		}
		return num;
	}

	public FormationPOD GenerateToPOD()
	{
		FormationPOD formationPOD = new FormationPOD();
		formationPOD.formId = formId;
		formationPOD.formName = formName;
		formationPOD.captainHeroCid = captainHeroCid;
		foreach (KeyValuePair<int, FormationHeroData> hero in heroes)
		{
			formationPOD.heroes.Add(hero.Key, hero.Value.GenerateToPOD());
		}
		return formationPOD;
	}

	public void Clear()
	{
		formId = -1;
		formName = null;
		captainHeroCid = 0;
		m_heros = null;
		heroCountInForm = 0;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public static FormationData NewFromPool()
	{
		return ClassPool.Get<FormationData>();
	}
}
