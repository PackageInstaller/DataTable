using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class MultiTeamMatchCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.MultiDungeonEnter;
	}

	protected override void OnInit(List<int> cond)
	{
	}

	protected override bool OnCheckCond()
	{
		if (IsHome())
		{
			return false;
		}
		if (IsDungeon())
		{
			return false;
		}
		if (IsKiboDuel())
		{
			return false;
		}
		return true;
	}

	protected override void OnClear()
	{
	}

	protected override string OnShowMsg()
	{
		if (IsHome() || IsDungeon() || IsKiboDuel())
		{
			return TDErrorCodeTable.GetErrorCodeName(21310);
		}
		return GetStr("notice_cannot_goscene2");
	}

	private string GetStr(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return string.Empty;
		}
		TDWords data = TDWordsTable.GetData(key);
		if (data == null)
		{
			return string.Empty;
		}
		return data.words.value;
	}

	private bool IsHome()
	{
		return GetWorldType() == EWorldType.Home;
	}

	private bool IsDungeon()
	{
		return GetWorldType() == EWorldType.Dungeon;
	}

	private bool IsKiboDuel()
	{
		return KiboDuelAPI.IsInKiBoDuel();
	}

	private EWorldType GetWorldType()
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (data != null)
		{
			return (EWorldType)data.type;
		}
		return EWorldType.Invalid;
	}
}
