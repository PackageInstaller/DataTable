using System.Collections.Concurrent;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using NativeTrees;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public abstract class AOIItemCreateCondBase
{
	private AABB2D m_Bounds;

	public int canCreateRange;

	public int canCreateHeight = -1;

	public int curCreateCount;

	public EAOIDisableType disableFlag;

	protected ConcurrentDictionary<int, AOIItemBase> m_EntityCreatedDict = new ConcurrentDictionary<int, AOIItemBase>();

	private HashSet<EAOIDisableReason> m_DisableReasonSet = new HashSet<EAOIDisableReason>();

	private double m_Time;

	private int m_IgnoreCount;

	public AOIItemCreateCondBase Init()
	{
		OnInit();
		return this;
	}

	public virtual void ChangeCreateRange(int range)
	{
		canCreateRange = range;
	}

	public virtual int GetCreateRange(AOIItemBase itemBase)
	{
		return canCreateRange;
	}

	public virtual void ChangeCreateHeight(int height)
	{
		canCreateHeight = height;
	}

	public virtual int GetCreateHeight()
	{
		return canCreateHeight;
	}

	public virtual void SetDisable(bool disable, EAOIDisableType disableType, EAOIDisableReason reason)
	{
		if (disable)
		{
			disableFlag |= disableType;
			m_DisableReasonSet.Add(reason);
		}
		else if (m_DisableReasonSet.Remove(reason))
		{
			disableFlag &= ~disableType;
		}
	}

	public void ClearDisable()
	{
		disableFlag = EAOIDisableType.None;
		m_DisableReasonSet.Clear();
	}

	public virtual int GetCurCreateCount()
	{
		return curCreateCount;
	}

	public virtual int GetCurCreateCount(EAOILogicType logicType)
	{
		int num = 0;
		foreach (KeyValuePair<int, AOIItemBase> item in m_EntityCreatedDict)
		{
			if (item.Value.GetLogicType() == logicType)
			{
				num++;
			}
		}
		return num;
	}

	public virtual bool IsBelongs(AOIItemBase itemBase)
	{
		return false;
	}

	public virtual bool CanCreate(AOIItemBase itemBase, AABB2D checkBounds, out EAOIOutOfRangeReason reason)
	{
		reason = EAOIOutOfRangeReason.Quality;
		if ((disableFlag & EAOIDisableType.DisableAll) != 0)
		{
			return false;
		}
		if (itemBase.IsIgnore() || itemBase.IsInBattle())
		{
			return true;
		}
		if (m_DisableReasonSet.Contains(EAOIDisableReason.Battle) && WorldAOIMgr.IsBattleBlockKeepItem(itemBase))
		{
			return true;
		}
		if (disableFlag > EAOIDisableType.None)
		{
			return false;
		}
		AABB2D bounds = itemBase.GetBounds();
		if (!AOIHelper.Calc2DVisible(checkBounds, bounds))
		{
			reason = EAOIOutOfRangeReason.Distance;
			return false;
		}
		if (itemBase.IgnoreHeight())
		{
			return true;
		}
		float heightDelta = itemBase.GetHeightDelta();
		int heightDist = itemBase.GetHeightDist();
		int num = ((heightDist > 0) ? heightDist : canCreateHeight);
		if (num > 0 && Mathf.Abs(heightDelta) > (float)num)
		{
			reason = EAOIOutOfRangeReason.Distance;
			return false;
		}
		return true;
	}

	public virtual int GetIgnoreCount()
	{
		if (TimeUtility.Now > m_Time)
		{
			m_Time = TimeUtility.Now + 2.0;
			m_IgnoreCount = 0;
			foreach (KeyValuePair<int, AOIItemBase> item in m_EntityCreatedDict)
			{
				if (item.Value.IsIgnore())
				{
					m_IgnoreCount++;
				}
			}
		}
		return m_IgnoreCount;
	}

	public void DumpId()
	{
		foreach (KeyValuePair<int, AOIItemBase> item in m_EntityCreatedDict)
		{
			MJLog.LogError("DumpId [{0}] [{1}]", this, item.Key);
		}
	}

	public List<(int sid, int entityId)> GetCreatedItemInfos()
	{
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<int, AOIItemBase> item in m_EntityCreatedDict)
		{
			list.Add((item.Key, item.Value.GetEntityID()));
		}
		return list;
	}

	public virtual void ChangeCount(bool add, AOIItemBase itemBase)
	{
		int sID = itemBase.GetSID();
		if ((!add) ? m_EntityCreatedDict.Remove(sID, out var _) : m_EntityCreatedDict.TryAdd(sID, itemBase))
		{
			int num = (add ? 1 : (-1));
			curCreateCount += num;
		}
	}

	public virtual void OnEntityCreate(AOIItemBase itemBase, EntityHandle entityHandle)
	{
	}

	public void Reset()
	{
		OnReset();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnReset()
	{
		m_EntityCreatedDict.Clear();
		m_DisableReasonSet.Clear();
	}
}
