using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.Table;

public struct TDWorldHud
{
	public int rowOffset;

	public Vector3 PosOffset => posOffset.ToVec3();

	public Quaternion RotOffset => Quaternion.Euler(rotOffset.ToVec3());

	public Vector3 Scale => scale.ToVec3();

	public int id => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetInt(rowOffset, 0);

	public int hudType => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetInt(rowOffset, 1);

	public string resource => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString resourceVStr => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 2);

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("world_hud", TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 3));

	public string imagePath => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString imagePathVStr => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 4);

	public string attachedBone => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString attachedBoneVStr => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 5);

	public List<float> posOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 6));

	public List<float> rotOffset => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 7));

	public List<float> scale => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 8));

	public int slots => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetInt(rowOffset, 9);

	public int priority => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetInt(rowOffset, 10);

	public int ignoreAlpha => TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetInt(rowOffset, 11);

	public List<string> stringParams => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetInstance().GetVString(rowOffset, 12));

	public float GetMinScale(float defaultVal)
	{
		return scale.SafeGetData(0, defaultVal);
	}

	public float GetMaxScale(float defaultVal)
	{
		return scale.SafeGetData(1, defaultVal);
	}

	public static bool operator ==(TDWorldHud left, TDWorldHud right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldHud left, TDWorldHud right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldHud? left, TDWorldHud? right)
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

	public static bool operator !=(TDWorldHud? left, TDWorldHud? right)
	{
		return !(left == right);
	}
}
