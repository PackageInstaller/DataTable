using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulDialogue
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetInstance().GetInt(rowOffset, 1);

	public string condition => TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetInstance().GetVString(rowOffset, 2);

	public LangString character => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_dialogue", TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString dialogueText => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_dialogue", TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetInstance().GetVString(rowOffset, 4));

	public string voice => TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString voiceVStr => TDBaseTable<TDGameEventsCulDialogueTable, TDGameEventsCulDialogue, int>.GetInstance().GetVString(rowOffset, 5);

	public static bool operator ==(TDGameEventsCulDialogue left, TDGameEventsCulDialogue right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulDialogue left, TDGameEventsCulDialogue right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulDialogue? left, TDGameEventsCulDialogue? right)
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

	public static bool operator !=(TDGameEventsCulDialogue? left, TDGameEventsCulDialogue? right)
	{
		return !(left == right);
	}
}
