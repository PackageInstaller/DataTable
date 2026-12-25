using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public sealed class FoodInfo
{
	private ConfigDataFoodInfo m_conf;

	public int KnackCount { get; set; }

	public int Id { get; set; }

	public bool IsPreviousUnlockedDelicious { get; set; }

	public List<HomeCookingSeasoningType> CorrectSelectSeasonings { get; }

	public ConfigDataFoodInfo Conf
	{
		get
		{
			if (m_conf == null)
			{
				m_conf = ConfigDataLoader.Instance.GetConfigDataFoodInfo(Id);
				Debug.Assert(m_conf != null, "conf is null, Id = " + Id);
			}
			return m_conf;
		}
	}

	public FoodInfo()
	{
		CorrectSelectSeasonings = new List<HomeCookingSeasoningType>();
		CorrectSelectSeasonings.AddRange(Enumerable.Repeat(HomeCookingSeasoningType.HomeCookingSeasoningType_NONE, Enum.GetValues(typeof(HomeCookingSeasoningType)).Length));
	}

	public bool IsFoodSeasoningsAllCorrectSelect()
	{
		return Conf.NeedSeasoningSequqnce.SequenceEqual(CorrectSelectSeasonings);
	}

	public bool TryUpdateCorrectSelectSeasonings(IList<HomeCookingSeasoningType> p1)
	{
		if (IsFoodSeasoningsAllCorrectSelect())
		{
			return false;
		}
		RepeatedField<HomeCookingSeasoningType> needSeasoningSequqnce = Conf.NeedSeasoningSequqnce;
		bool result = false;
		for (int i = 0; i < Enumerable.Count(p1); i++)
		{
			if (p1.get_Item(i) == needSeasoningSequqnce.get_Item(i))
			{
				CorrectSelectSeasonings.set_Item(i, p1.get_Item(i));
				result = true;
			}
		}
		return result;
	}
}
