namespace VGame.FunctionView
{
	internal static class BattleEntryStateHelper
	{
		public static BattleEntryData PrepareCommonBattleState(Scene scene, int sceneId)
		{
			((InputComponent)(((Entity)(scene)).GetComponent<InputComponent>())).RegisterInput();
			TraceRt.ViewEnter((241020411));
			DungeonComponent dungeonComponent = ((Entity)(scene)).GetOrAddComponent<DungeonComponent>();
			TraceRt.ViewExit();
			DungeonComponent dungeonComponent2 = dungeonComponent;
			BattleEntryData battleEntryData = new BattleEntryData();
			BattleSetupData battleSetupData = ((BattleEntryData)(battleEntryData)).Setup;
			TraceRt.ViewEnter((ExprUtility.Xor((-873463488), (-1048235449))));
			((BattleSetupData)(battleSetupData)).SceneId = (sceneId);
			TraceRt.ViewExit();
			BattleSetupData battleSetupData2 = ((BattleEntryData)(battleEntryData)).Setup;
			EDungeonType eDungeonType = ((DungeonComponent)(dungeonComponent2)).GetDungeonType();
			TraceRt.ViewEnter((142779373));
			((BattleSetupData)(battleSetupData2)).DungeonType = ((int)eDungeonType);
			TraceRt.ViewExit();
			BattleSetupData battleSetupData3 = ((BattleEntryData)(battleEntryData)).Setup;
			int num = ((DungeonComponent)(dungeonComponent2)).GetFans((((byte)(1))) != 0);
			TraceRt.ViewEnter((299419566));
			((BattleSetupData)(battleSetupData3)).MyFans = (num);
			TraceRt.ViewExit();
			BattleSetupData battleSetupData4 = ((BattleEntryData)(battleEntryData)).Setup;
			int num2 = ((DungeonComponent)(dungeonComponent2)).GetFans((((byte)(0))) != 0);
			TraceRt.ViewEnter((267994948));
			((BattleSetupData)(battleSetupData4)).EnemyFans = (num2);
			TraceRt.ViewExit();
			return battleEntryData;
		}
	}
}
