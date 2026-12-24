namespace VGame.FunctionView
{
	[SceneEntry(SceneType.Current, 4, ESystemDomainType.None)]
	public class ClientBattleSceneEntry : ISceneEntry
	{
		public ETTask Run(Scene scene, Evt_SceneEntry args)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ETTask.CompletedTask;
				default:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene2 = ((Entity)(scene)).ClientScene();
					TraceRt.ViewEnter((316346036));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (default));
					TraceRt.ViewExit();
					num = ((args.battleLoadMode != (EBattleLoadMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					break;
				}
				case 1:
				{
					PreBattleViewComponent preBattleViewComponent = ((Entity)(scene)).GetComponent<PreBattleViewComponent>();
					System.Action action = preBattleViewComponent.CreateStage;
					TraceRt.ViewEnter((235268494));
					ETTask result = BattleContentLoader.SetupBattleSkeletonAsync((Scene)(scene), (Action<Scene>)(null), (System.Action)(action));
					TraceRt.ViewExit();
					return result;
				}
				}
			}
		}
	}
}
