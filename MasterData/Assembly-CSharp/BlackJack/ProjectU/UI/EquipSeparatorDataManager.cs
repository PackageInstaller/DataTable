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

	public void EnterEquipSeparator(EquipSeparatorType _1)
	{
		EquipSeparatorType equipSeparatorType = m_equipSeparatorType;
		m_equipSeparatorType = _1;
		if (equipSeparatorType != _1)
		{
			ClearDataCache(_1);
		}
	}

	public void ClearDataCache(EquipSeparatorType _1)
	{
		m_equipSeparatorType = _1;
		m_actorCache.Clear();
	}

	public StaticActor GetActor(int _1, bool _1 = false)
	{
		StaticActor value = null;
		if (_1 || !m_actorCache.TryGetValue(_1, out value))
		{
			value = UpdateActor(_1);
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

	public StaticActor UpdateActor(int _1)
	{
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return null;
		}
		if (_1 == 0)
		{
			return null;
		}
		if (!(GameStaticVar.gamePlayer._0024QMD(m_equipSeparatorType, _1) is StaticActor staticActor))
		{
			return null;
		}
		m_actorCache.set_Item(_1, staticActor);
		return staticActor;
	}

	public void ReloadAllActor(bool _1 = true)
	{
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return;
		}
		IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024Hrd(m_equipSeparatorType);
		bool flag = enumerable.Count() != m_actorCache.Count;
		if (!(_1 | flag))
		{
			return;
		}
		m_actorCache.Clear();
		foreach (IStaticActor item in enumerable)
		{
			if (GameStaticVar.gamePlayer._0024QMD(m_equipSeparatorType, item._0024QeC()) is StaticActor staticActor)
			{
				m_actorCache.Add(staticActor._0024QeC(), staticActor);
			}
		}
	}

	public EquipSeparatorType GetEquipSeparatorType()
	{
		return m_equipSeparatorType;
	}
}
