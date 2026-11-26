using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Managers.Trigger;

public class MultiDungeonTrigger : GuideTrigger
{
	private static readonly int ID = 3035;

	public override int TriggerID => ID;

	public override void RegEvent()
	{
	}

	public override void UnRegEvent()
	{
	}

	public override bool Check(object eventDara, string cfgData)
	{
		if (!TryParseInt(cfgData, out var v))
		{
			return false;
		}
		bool flag = GetWorldType() == EWorldType.MultiDungeon;
		if (flag)
		{
			flag = AzurWorld.MultipleDungeonMgr.GetTeamMemberCount() > 1;
		}
		bool flag2 = v == 1;
		return flag == flag2;
	}

	private static EWorldType GetWorldType()
	{
		if (AzurWorld.Instance == null)
		{
			return EWorldType.Invalid;
		}
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (!(data != null))
		{
			return EWorldType.Invalid;
		}
		return (EWorldType)data.type;
	}
}
