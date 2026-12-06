public class BattleStoryState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		MapData mapData = MapCtrl.inst.mapData;
		bool flag = true;
		if (LocalPlayer.inst.model.CheckPlayerIsExist())
		{
			flag = bool.Parse(Cookie.GetPrivate("MapIsFirstBattle", "true"));
		}
		if (mapData.beforeBattleStoryId != "-1" && flag)
		{
			int storyType = 1;
			StoryManager.Inst.ShowStoryDialog(mapData.storyTableName, mapData.beforeBattleStoryId, mapData.storyLineID, storyType, mapData.mapName, mapData.id, () =>
			{
				End();
			});
		}
		else
		{
			End();
		}
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
	}
}
