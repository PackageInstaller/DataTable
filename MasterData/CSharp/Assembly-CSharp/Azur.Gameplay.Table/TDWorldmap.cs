using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldmap
{
	private Vector3 m_PositionCache;

	private bool m_IsReadAreaId;

	private int m_AreaId;

	public int rowOffset;

	public int ins_key;

	public bool referObject => initStatus == 1;

	public bool KeepOnComplete => keepOnComplete == 1;

	public bool AlwaysShow
	{
		get
		{
			if (allBlockShow != 2)
			{
				return allBlockShow == 3;
			}
			return true;
		}
	}

	public bool InitialComplete => initialCompleteState == 1;

	public IReadOnlyList<int> GetCommonTagList => commonTag;

	public IReadOnlyList<int> GetInteractList => interactOptions;

	public Vector3 Position
	{
		get
		{
			if (m_PositionCache == Vector3.zero)
			{
				m_PositionCache = position.ToVec3();
			}
			return m_PositionCache;
		}
	}

	public Quaternion Rotation => Quaternion.Euler(rotation.ToVec3());

	public Vector3 Scale
	{
		get
		{
			if (WorldHelper.SingleEquals(scale, 0f))
			{
				return Vector3.one;
			}
			return new Vector3(scale, scale, scale);
		}
	}

	public IReadOnlyList<IReadOnlyList<int>> AppearCondList => Singleton<TableMgr>.Instance.GetListListInt(appearCondVStr);

	public IReadOnlyList<IReadOnlyList<int>> DisappearCondList => Singleton<TableMgr>.Instance.GetListListInt(disappearCondVStr);

	public int AreaId
	{
		get
		{
			if (!m_IsReadAreaId)
			{
				m_AreaId = TDWorldAreaTable.CalculateBelongArea(cityId, Position);
				m_IsReadAreaId = true;
			}
			return m_AreaId;
		}
	}

	public int id => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 0);

	public int cityId => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 1);

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 2));

	public List<float> rotation => Singleton<TableMgr>.Instance.GetListFloat(TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 3));

	public float scale => TDWorldmapTable.GetInstance(ins_key).GetFloat(rowOffset, 4);

	public int spawnerId => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 5);

	public int expandId => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 6);

	public Dictionary<string, string> expandParams => Singleton<TableMgr>.Instance.GetStrStrDict(TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 7));

	public int aiTree => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 8);

	public int blueprint => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 9);

	public int fsm => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 10);

	public List<int> statusReward => Singleton<TableMgr>.Instance.GetListInt(TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 11));

	public string appearCond => TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 12).value;

	public VString appearCondVStr => TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 12);

	public string disappearCond => TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 13).value;

	public VString disappearCondVStr => TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 13);

	public List<int> commonTag => Singleton<TableMgr>.Instance.GetListInt(TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 14));

	public int allBlockShow => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 15);

	public int keepOnComplete => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 16);

	public List<int> interactOptions => Singleton<TableMgr>.Instance.GetListInt(TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 17));

	public string interactOverrideParams => TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 18).value;

	public VString interactOverrideParamsVStr => TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 18);

	public int filterMark => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 19);

	public int randomEvtId => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 20);

	public int initStatus => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 21);

	public int initialCompleteState => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 22);

	public List<int> worldAreaIds => Singleton<TableMgr>.Instance.GetListInt(TDWorldmapTable.GetInstance(ins_key).GetVString(rowOffset, 23));

	public int isstory => TDWorldmapTable.GetInstance(ins_key).GetInt(rowOffset, 24);

	public string GetExpandParam(string key)
	{
		if (!expandParams.TryGetValue(key, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	public int GetOverrideFSM()
	{
		if (!int.TryParse(GetExpandParam("fsm"), out var result))
		{
			return 0;
		}
		return result;
	}

	public static bool operator ==(TDWorldmap left, TDWorldmap right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldmap left, TDWorldmap right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldmap? left, TDWorldmap? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDWorldmap? left, TDWorldmap? right)
	{
		return !(left == right);
	}
}
