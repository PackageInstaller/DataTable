using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class TransferToDungeonAction : WorldInteractActionBase
{
	private int m_DungeonId;

	private int m_GroupId;

	private int m_Difficulty;

	private List<int> m_DungeonConditionIds = new List<int> { 70001 };

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_DungeonId = 0;
		string[] array = Data.overrideParam.Split(',');
		int.TryParse(array[0], out m_DungeonId);
		if (m_DungeonId != 0)
		{
			if (array.Length > 1)
			{
				TDWords data = TDWordsTable.GetData(array[1]);
				Data.SetLangString(data.words);
			}
			TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(m_DungeonId);
			m_GroupId = data2.doorId;
			m_Difficulty = data2.dungeonGroupOrder;
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason != WorldInteractActionInvoker.InteractReason.BtnClick || m_DungeonId == 0)
		{
			return;
		}
		int condId = AzurWorld.ConditionMgr.CreateCond(m_DungeonConditionIds, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				string data = cond.ShowMsg();
				AzurWorld.FlymsgManager.ShowNormalMsg(data);
			}
		}
		else
		{
			AzurWorld.DungeonMgr.CreateDungeon(m_GroupId, m_Difficulty);
		}
	}
}
