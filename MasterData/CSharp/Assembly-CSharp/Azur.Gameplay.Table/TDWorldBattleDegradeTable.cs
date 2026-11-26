using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldBattleDegradeTable : TDBaseTable<TDWorldBattleDegradeTable, TDWorldBattleDegrade, int>
{
	private static readonly HashSet<int> s_missingRowWarned = new HashSet<int>();

	protected override string tableName => "world_battle_degrade";

	protected override string fingerprint => "5a92f79ee90ef1ce24a9aa352681974d";

	public static int GetDegradeParam(int slotId, int fallback)
	{
		if (TDBaseTable<TDWorldBattleDegradeTable, TDWorldBattleDegrade, int>.GetInstance().HasKey(slotId))
		{
			return TDBaseTable<TDWorldBattleDegradeTable, TDWorldBattleDegrade, int>.GetData(slotId).degradeParam;
		}
		s_missingRowWarned.Add(slotId);
		return fallback;
	}

	public static void Prewarm()
	{
		TDBaseTable<TDWorldBattleDegradeTable, TDWorldBattleDegrade, int>.GetInstance().HasKey(0);
	}

	protected override TDWorldBattleDegrade OnGenData(TDWorldBattleDegrade data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "degradeParam", 1 }
		};
	}
}
