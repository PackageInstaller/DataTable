using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

[Serializable]
public class RefineDemonOrder
{
	public bool m_isConditionalOrder;

	public bool m_isBonusOrder;

	public uint m_instanceId;

	public int m_enterTimeMillSeconds;

	public int m_leftTimeMillSeconds;

	public int m_orderConfigId;

	public ConfigDataRefineDemonOrderInfo m_orderInfoConfig;

	public int m_requiredDemonId;

	public int m_requiredWeaponId;

	public List<int> m_requiredGemIds;

	public RefineDemonGameContext m_refineDemonGameContext;

	public static RefineDemonOrder _0024Yoc(int _1, bool _1, RefineDemonGameInstance _1)
	{
		DebugUtility._0024Odb($"Create RefineDemonOrder orderConfigId:{_1} isBonusOrder:{_1}");
		RefineDemonOrder refineDemonOrder = new RefineDemonOrder();
		refineDemonOrder.m_orderConfigId = _1;
		refineDemonOrder.m_orderInfoConfig = ConfigDataLoader.Instance.GetConfigDataRefineDemonOrderInfo(_1);
		refineDemonOrder.m_isConditionalOrder = refineDemonOrder.m_orderInfoConfig.IsCondOrder;
		refineDemonOrder.m_isBonusOrder = _1;
		refineDemonOrder.m_leftTimeMillSeconds = refineDemonOrder.m_orderInfoConfig.ExistMilliSeconds;
		refineDemonOrder.m_refineDemonGameContext = _1.m_context;
		if (refineDemonOrder.m_isConditionalOrder)
		{
			int count = refineDemonOrder.m_orderInfoConfig.FixRecipe.Count;
			refineDemonOrder.m_requiredDemonId = refineDemonOrder.m_orderInfoConfig.FixRecipe.get_Item(0);
			refineDemonOrder.m_requiredGemIds = new List<int>();
			for (int i = 1; i < count - 1; i++)
			{
				refineDemonOrder.m_requiredGemIds.Add(refineDemonOrder.m_orderInfoConfig.FixRecipe.get_Item(i));
			}
			refineDemonOrder.m_requiredWeaponId = refineDemonOrder.m_orderInfoConfig.FixRecipe.get_Item(count - 1);
		}
		else
		{
			refineDemonOrder.m_requiredWeaponId = _1._0024Xoc(_1._0024xoc(RefineDemonMaterialType.RefineDemonMaterialType_Armor));
			refineDemonOrder.m_requiredDemonId = _1._0024Xoc(_1._0024xoc(RefineDemonMaterialType.RefineDemonMaterialType_Demon));
			refineDemonOrder.m_requiredGemIds = new List<int>();
			_1._0024yoc(_1._0024xoc(RefineDemonMaterialType.RefineDemonMaterialType_Color), refineDemonOrder.m_requiredGemIds, refineDemonOrder.m_orderInfoConfig.RandomRecipes);
		}
		return refineDemonOrder;
	}

	public void _0024zoc(int _1)
	{
		m_leftTimeMillSeconds = Math.Max(0, m_leftTimeMillSeconds - _1);
	}

	public float _0024Zoc()
	{
		return (float)m_leftTimeMillSeconds * 1f / (float)m_orderInfoConfig.ExistMilliSeconds;
	}

	public Rarity _0024aOc()
	{
		Rarity rarity = Rarity.Rarity_SSR;
		foreach (LeftTime2ScoreRate leftTimeReward in m_orderInfoConfig.LeftTimeRewards)
		{
			if (m_leftTimeMillSeconds >= leftTimeReward.Time)
			{
				return rarity;
			}
			rarity--;
		}
		return rarity;
	}

	public int _0024AOc()
	{
		int num = 1;
		for (int i = 0; i < m_orderInfoConfig.LeftTimeRewards.Count; i++)
		{
			if (m_leftTimeMillSeconds >= m_orderInfoConfig.LeftTimeRewards.get_Item(i).Time)
			{
				return num;
			}
			num++;
		}
		return num;
	}

	public bool _0024bOc()
	{
		int count = m_orderInfoConfig.LeftTimeRewards.Count;
		if (count <= 1)
		{
			return true;
		}
		int time = m_orderInfoConfig.LeftTimeRewards.get_Item(count - 2).Time;
		if (m_leftTimeMillSeconds <= time)
		{
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		int num = m_requiredGemIds.get_Item(0);
		int num2 = ((m_requiredGemIds.Count >= 2) ? m_requiredGemIds.get_Item(1) : 0);
		int num3 = ((m_requiredGemIds.Count >= 3) ? m_requiredGemIds.get_Item(2) : 0);
		return $"orderConfigId:{m_orderInfoConfig.ID} demonId:{m_requiredDemonId} weaponId:{m_requiredWeaponId} gem1Id:{num} gem2Id:{num2} gem3Id:{num3} isConditionalOrder:{m_isConditionalOrder} m_isBonusOrder:{m_isBonusOrder}";
	}
}
