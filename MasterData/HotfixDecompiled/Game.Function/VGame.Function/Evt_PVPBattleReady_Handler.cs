namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class Evt_PVPBattleReady_Handler : AEvent<Evt_PVPBattleReady>
	{
		protected override void Run(Scene scene, Evt_PVPBattleReady args)
		{
			int num = 4;
			Scene scene2 = default;
			FSPComponent fSPComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Info((string)("RoundBegin"));
					return;
				default:
					Log.Info((string)("Evt_PVPBattleReady_Handler"));
					scene2 = ((Scene)(scene)).CurrentScene();
					num = ((!BattleAPI.HasLockstep((Scene)(scene2))) ? 1 : 2);
					break;
				case 1:
					Log.Error((string)("[PVP] Evt_PVPBattleReady: LockStepComponent 缺失，忽略本次战斗就绪"));
					return;
				case 2:
					fSPComponent = ((Entity)(scene2)).GetComponent<FSPComponent>();
					if (BattleAPI.IsLockstepRunning((Scene)(scene2)))
					{
						if (fSPComponent != null)
						{
							num = 0;
							break;
						}
						goto IL_003e;
					}
					return;
				case 0:
					{
						((FSPComponent)(fSPComponent)).RoundBegin();
						goto IL_003e;
					}
					IL_003e:
					num = 3;
					break;
				}
			}
		}
	}
}
