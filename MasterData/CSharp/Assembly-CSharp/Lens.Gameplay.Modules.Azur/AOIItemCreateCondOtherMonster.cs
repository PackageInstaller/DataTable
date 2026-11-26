using System.Collections.Concurrent;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using NativeTrees;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondOtherMonster : AOIItemCreateCondBase
{
	private ConcurrentDictionary<ulong, List<int>> m_EnemyGroupDict = new ConcurrentDictionary<ulong, List<int>>();

	private int m_SpecialRange = 30;

	private int m_SpecialCount = 1;

	protected override void OnInit()
	{
		base.OnInit();
	}

	public void ChangeSpecialRange(int range)
	{
		m_SpecialRange = range;
	}

	public int GetSpecialRange()
	{
		return m_SpecialRange;
	}

	public void ChangeSpecialCount(int count)
	{
		m_SpecialCount = count;
	}

	public override bool IsBelongs(AOIItemBase itemBase)
	{
		if (!(itemBase is AOIItemEnemy))
		{
			return false;
		}
		return true;
	}

	public override bool CanCreate(AOIItemBase itemBase, AABB2D checkBounds, out EAOIOutOfRangeReason reason)
	{
		AOIItemEnemy itemEnemy = itemBase as AOIItemEnemy;
		if (NoNeedCondCheck())
		{
			return base.CanCreate(itemBase, checkBounds, out reason);
		}
		if (AzurWorld.AOI.RangeGetter.GetQualityData().ignoreCondCheck || CheckDefaultCond(itemEnemy))
		{
			return base.CanCreate(itemBase, checkBounds, out reason);
		}
		reason = EAOIOutOfRangeReason.Distance;
		return false;
	}

	private bool NoNeedCondCheck()
	{
		RuntimePlatform platform = Application.platform;
		QualityAgent<AOIQualityAgent> aOI = AzurQualityIDs.AOI;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsEditor || platform == RuntimePlatform.XboxOne || platform == RuntimePlatform.PS5 || platform == RuntimePlatform.PS4 || platform == RuntimePlatform.OSXPlayer || platform == RuntimePlatform.OSXEditor)
		{
			if (EntityManager.ControllingEntity?.GetEntity<AliveEntity>()?.state?.IsFlying() == true)
			{
				return false;
			}
			if (aOI.Quality >= EAzurQuality.High)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckDefaultCond(AOIItemEnemy itemEnemy)
	{
		AOIEnemyCheckData checkData = itemEnemy.GetCheckData();
		if (itemEnemy.GetDist2D() <= (float)m_SpecialRange || itemEnemy.IsIgnore())
		{
			return true;
		}
		ulong enemyGroupUUID = checkData.enemyGroupUUID;
		int aoiId = checkData.aoiId;
		if (m_EnemyGroupDict.TryGetValue(enemyGroupUUID, out var value))
		{
			int count = value.Count;
			if (m_SpecialCount < 0 || count < m_SpecialCount)
			{
				return true;
			}
			if (value.Contains(aoiId) && count == m_SpecialCount)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public override void ChangeCount(bool add, AOIItemBase itemBase)
	{
		base.ChangeCount(add, itemBase);
		if (!(itemBase is AOIItemEnemy aOIItemEnemy))
		{
			return;
		}
		AOIEnemyCheckData checkData = aOIItemEnemy.GetCheckData();
		ulong enemyGroupUUID = checkData.enemyGroupUUID;
		int aoiId = checkData.aoiId;
		List<int> value2;
		if (add)
		{
			if (!m_EnemyGroupDict.TryGetValue(enemyGroupUUID, out var value))
			{
				value = new List<int>();
				m_EnemyGroupDict.set_Item(enemyGroupUUID, value);
			}
			if (!value.Contains(aoiId) && value.Count < m_SpecialCount)
			{
				value.Add(aoiId);
			}
		}
		else if (m_EnemyGroupDict.TryGetValue(enemyGroupUUID, out value2) && value2.Remove(aoiId) && value2.Count == 0)
		{
			m_EnemyGroupDict.Remove(enemyGroupUUID, out var _);
		}
	}
}
