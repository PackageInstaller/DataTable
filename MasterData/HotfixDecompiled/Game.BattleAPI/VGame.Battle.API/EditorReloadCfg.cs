namespace VGame.Battle.API
{
	[Event(SceneType.Current)]
	public class EditorReloadCfg : AEvent<EVT_EditorReloadCfg>
	{
		protected unsafe override void Run(Scene scene, EVT_EditorReloadCfg argv)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Entity)(scene)).GetComponent<BattleScriptComponent>() == null)
					{
						return;
					}
					break;
				case 0:
				{
					BattleExternalLogic battleExternalLogic = new BattleExternalLogic
					{
						Kind = (EBattleExternalLogicKind)(50)
					};
					BattleExternalLogicSystem.Post((Entity)(scene), in *(BattleExternalLogic*)((UIntPtr)(&battleExternalLogic)));
					return;
				}
				}
				num = 0;
			}
		}
	}
}
