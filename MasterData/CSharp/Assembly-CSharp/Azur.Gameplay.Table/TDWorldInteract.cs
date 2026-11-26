using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldInteract
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("world_interact", TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 2));

	public float interactRange => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetFloat(rowOffset, 3);

	public float interactLeaveRange => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetFloat(rowOffset, 4);

	public List<List<int>> interactAngle => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 5));

	public List<List<int>> interactHeroAngle => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 6));

	public List<List<int>> interactCond => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 7));

	public int interactAction => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetInt(rowOffset, 8);

	public string interactSE => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString interactSEVStr => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 9);

	public List<int> relatedHuds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 10));

	public int leaveInteract => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetInt(rowOffset, 11);

	public string abilityPath => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString abilityPathVStr => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 12);

	public int battleInteract => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetInt(rowOffset, 13);

	public int interactEffectType => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetInt(rowOffset, 14);

	public int priority => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetInt(rowOffset, 15);

	public bool stroke => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetBool(rowOffset, 16);

	public int interactCD => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetInt(rowOffset, 17);

	public string animName => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 18).value;

	public VString animNameVStr => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 18);

	public string showcondition => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString showconditionVStr => TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetInstance().GetVString(rowOffset, 19);

	public static bool operator ==(TDWorldInteract left, TDWorldInteract right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldInteract left, TDWorldInteract right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldInteract? left, TDWorldInteract? right)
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

	public static bool operator !=(TDWorldInteract? left, TDWorldInteract? right)
	{
		return !(left == right);
	}
}
