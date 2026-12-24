namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class OnRoundStart_View : AEvent<Evt_OnRoundStart>
	{
		protected override void Run(Scene scene, Evt_OnRoundStart argv)
		{
			int num = 0;
			BattleScriptViewComponent battleScriptViewComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					BattleScriptComponentViewSystem.PlayRoundBgm((Scene)(scene), (argv.RoundNum));
					BattleViewWorldComponentSystem.ApplyRoundStartVisibility((Scene)(scene));
					num = ((argv.RoundNum != (1)) ? 1 : 4);
					break;
				case 3:
					((BattleScriptViewComponent)(battleScriptViewComponent)).SetBattleHudDesiredState((EHudShowState)(1));
					BattleScriptComponentViewSystem.SetBattleHudLocked((Scene)(scene), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				default:
					if (!BattleAPI.IsInSimulate((Scene)(scene)))
					{
						num = 2;
						break;
					}
					return;
				case 4:
					BattleScriptComponentViewSystem.EnsurePreBattleSceneHidden((Scene)(scene));
					BattleScriptComponentViewSystem.SetBattleHudLocked((Scene)(scene), (((byte)(0))) != 0, (((byte)(0))) != 0);
					return;
				case 1:
					battleScriptViewComponent = ((Entity)(scene)).GetComponent<BattleScriptViewComponent>();
					if (battleScriptViewComponent != null)
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}
	}
}
