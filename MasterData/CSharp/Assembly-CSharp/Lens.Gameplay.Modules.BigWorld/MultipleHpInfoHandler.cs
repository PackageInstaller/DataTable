using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public class MultipleHpInfoHandler
{
	private readonly List<AttrInfo> m_multipleHpInfos = new List<AttrInfo>();

	public void ClearMultipleHpInfo()
	{
		m_multipleHpInfos.Clear();
	}

	public void SetMultipleHpInfo(AttrInfo attrInfo, List<int> hpIndex)
	{
		if (hpIndex != null)
		{
			m_multipleHpInfos.Clear();
			int num = (int)attrInfo.baseValue;
			int num2 = (int)attrInfo.extraValue;
			int num3 = 0;
			for (int i = 0; i < hpIndex.Count; i++)
			{
				num3 += hpIndex.get_Item(i);
			}
			for (int j = 0; j < hpIndex.Count - 1; j++)
			{
				float num4 = (float)hpIndex.get_Item(j) / (float)num3;
				int num5 = (int)(attrInfo.baseValue * num4);
				int num6 = (int)(attrInfo.extraValue * num4);
				num -= num5;
				num2 -= num6;
				AttrInfo item = new AttrInfo
				{
					id = attrInfo.id,
					baseValue = num5,
					percent = attrInfo.percent,
					extraValue = num6
				};
				m_multipleHpInfos.Add(item);
			}
			AttrInfo item2 = new AttrInfo
			{
				id = attrInfo.id,
				baseValue = num,
				percent = attrInfo.percent,
				extraValue = num2
			};
			m_multipleHpInfos.Add(item2);
		}
	}

	public AttrInfo GetMultipleHpByHpIndex(int hpIndex)
	{
		if (m_multipleHpInfos.Count > hpIndex)
		{
			return m_multipleHpInfos.get_Item(hpIndex);
		}
		return AttrInfo.NullInfo;
	}

	public float GetRemainingPhaseTotalHp(int hpIndex)
	{
		float num = 0f;
		for (int i = hpIndex + 1; i < m_multipleHpInfos.Count; i++)
		{
			num += m_multipleHpInfos.get_Item(i).baseValue;
		}
		return num;
	}

	public float GetOtherPhaseTotalHp(int hpIndex)
	{
		float num = 0f;
		for (int i = 0; i < m_multipleHpInfos.Count; i++)
		{
			if (i != hpIndex)
			{
				num += m_multipleHpInfos.get_Item(i).baseValue;
			}
		}
		return num;
	}

	public void OnHpIndexChange(AliveProperty aliveProperty, int hpIndex, int entityId, ObjBattlePhaseInfo battlePhaseInfo = null)
	{
		aliveProperty.SetHpIndex(hpIndex);
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (battlePhaseInfo != null && (battlePhaseInfo.ShouldSerializeBaseHp() || battlePhaseInfo.ShouldSerializeMaxHp()))
		{
			ApplyServerPhaseHp(aliveProperty, battlePhaseInfo);
		}
		else if (Macro.IsBattleSimulator)
		{
			MonsterData data = entity.GetData<MonsterData>();
			if (data != null && data.config.IsMultipleHp())
			{
				Dictionary<int, AttrInfo> dictionary = AzurCollectionPool<Dictionary<int, AttrInfo>, KeyValuePair<int, AttrInfo>>.Get();
				dictionary.set_Item(5, GetMultipleHpByHpIndex(hpIndex));
				aliveProperty.SetBaseAttribute(dictionary);
				aliveProperty.SetHp(aliveProperty.GetBattlePropertyData(5).baseValue, fromServer: true);
				dictionary.Clear();
				AzurCollectionPool<Dictionary<int, AttrInfo>, KeyValuePair<int, AttrInfo>>.Release(dictionary);
			}
		}
		CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
		e.intArg = aliveProperty.hpIndex;
		e.entityId = entityId;
		ExternalManager.DispatchEvent(EExternalEventType.BossHpIndexChange, e);
		ClassManager.Free(e);
	}

	private void ApplyServerPhaseHp(AliveProperty aliveProperty, ObjBattlePhaseInfo battlePhaseInfo)
	{
		aliveProperty.ClearDamageIndexes();
		Dictionary<int, AttrInfo> dictionary = AzurCollectionPool<Dictionary<int, AttrInfo>, KeyValuePair<int, AttrInfo>>.Get();
		dictionary.set_Item(5, new AttrInfo
		{
			id = 5,
			baseValue = (battlePhaseInfo.ShouldSerializeBaseHp() ? battlePhaseInfo.baseHp : battlePhaseInfo.maxHp),
			extraValue = (battlePhaseInfo.ShouldSerializeExtraHp() ? battlePhaseInfo.extraHp : 0u)
		});
		aliveProperty.SetBaseAttribute(dictionary);
		aliveProperty.SetHp(dictionary.get_Item(5).baseValue, fromServer: true);
		dictionary.Clear();
		AzurCollectionPool<Dictionary<int, AttrInfo>, KeyValuePair<int, AttrInfo>>.Release(dictionary);
	}
}
