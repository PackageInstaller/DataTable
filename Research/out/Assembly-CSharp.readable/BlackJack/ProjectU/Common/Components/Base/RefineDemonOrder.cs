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

	public static RefineDemonOrder _0024Ktc(int p1, bool p2, RefineDemonGameInstance p3)
	{
		DebugUtility._0024VDb($"Create RefineDemonOrder orderConfigId:{p1} isBonusOrder:{p2}");
		RefineDemonOrder refineDemonOrder = new RefineDemonOrder();
		refineDemonOrder.m_orderConfigId = p1;
		refineDemonOrder.m_orderInfoConfig = ConfigDataLoader.Instance.GetConfigDataRefineDemonOrderInfo(p1);
		refineDemonOrder.m_isConditionalOrder = refineDemonOrder.m_orderInfoConfig.IsCondOrder;
		refineDemonOrder.m_isBonusOrder = p2;
		refineDemonOrder.m_leftTimeMillSeconds = refineDemonOrder.m_orderInfoConfig.ExistMilliSeconds;
		refineDemonOrder.m_refineDemonGameContext = p3.m_context;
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
			refineDemonOrder.m_requiredWeaponId = p3._0024Jtc(p3._0024jtc(RefineDemonMaterialType.RefineDemonMaterialType_Armor));
			refineDemonOrder.m_requiredDemonId = p3._0024Jtc(p3._0024jtc(RefineDemonMaterialType.RefineDemonMaterialType_Demon));
			refineDemonOrder.m_requiredGemIds = new List<int>();
			p3._0024ktc(p3._0024jtc(RefineDemonMaterialType.RefineDemonMaterialType_Color), refineDemonOrder.m_requiredGemIds, refineDemonOrder.m_orderInfoConfig.RandomRecipes);
		}
		return refineDemonOrder;
	}

	public void _0024ltc(int p1)
	{
		m_leftTimeMillSeconds = Math.Max(0, m_leftTimeMillSeconds - p1);
	}

	public float _0024Ltc()
	{
		return (float)m_leftTimeMillSeconds * 1f / (float)m_orderInfoConfig.ExistMilliSeconds;
	}

	public Rarity _0024mtc()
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

	public int _0024Mtc()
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

	public bool _0024ntc()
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
