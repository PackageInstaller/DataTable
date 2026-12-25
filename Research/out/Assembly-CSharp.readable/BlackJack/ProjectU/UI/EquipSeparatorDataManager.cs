using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorDataManager : Singleton<EquipSeparatorDataManager>
{
	private Dictionary<int, StaticActor> m_actorCache;

	private EquipSeparatorType m_equipSeparatorType;

	protected override void Init()
	{
		base.Init();
		m_equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
		m_actorCache = new Dictionary<int, StaticActor>();
	}

	public void EnterEquipSeparator(EquipSeparatorType p1)
	{
		EquipSeparatorType equipSeparatorType = m_equipSeparatorType;
		m_equipSeparatorType = p1;
		if (equipSeparatorType != p1)
		{
			ClearDataCache(p1);
		}
	}

	public void ClearDataCache(EquipSeparatorType p1)
	{
		m_equipSeparatorType = p1;
		m_actorCache.Clear();
	}

	public StaticActor GetActor(int p1, bool p2 = false)
	{
		StaticActor value = null;
		if (p2 || !m_actorCache.TryGetValue(p1, out value))
		{
			value = UpdateActor(p1);
		}
		return value;
	}

	public Dictionary<int, StaticActor> GetAllActors()
	{
		return m_actorCache;
	}

	public IEnumerable<IStaticActor> GetAllActorList()
	{
		foreach (KeyValuePair<int, StaticActor> item in m_actorCache)
		{
			yield return item.Value;
		}
	}

	public StaticActor UpdateActor(int p1)
	{
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return null;
		}
		if (p1 == 0)
		{
			return null;
		}
		if (!(GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, p1) is StaticActor staticActor))
		{
			return null;
		}
		m_actorCache.set_Item(p1, staticActor);
		return staticActor;
	}

	public void ReloadAllActor(bool p1 = true)
	{
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return;
		}
		IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024NWd(m_equipSeparatorType);
		bool flag = enumerable.Count() != m_actorCache.Count;
		if (!(p1 | flag))
		{
			return;
		}
		m_actorCache.Clear();
		foreach (IStaticActor item in enumerable)
		{
			if (GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, item._0024IJC()) is StaticActor staticActor)
			{
				m_actorCache.Add(staticActor._0024IJC(), staticActor);
			}
		}
	}

	public EquipSeparatorType GetEquipSeparatorType()
	{
		return m_equipSeparatorType;
	}
}
