namespace VGame.UniScript.Impl
{
	public class AT_EnterBattleHandler : ASimpleTaskHandler<AT_EnterBattle>
	{
		protected override void OnExecute(AT_EnterBattle task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_009a;
			IL_009a:
			num = 0;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("AT_EnterBattleHandler bs==null"));
					return;
				case 0:
					((ASimpleTaskHandler<AT_EnterBattle>)(this)).OnExecute((AT_EnterBattle)(task));
					battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent == null) ? 2 : 1);
					continue;
				case 1:
					Log.LogInfo((string)("init battle in AT_EnterBattleHandler"));
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(battleScriptComponent)).DomainScene()), (default));
					return;
				}
				break;
			}
			TraceRt.E0((137495959));
			goto IL_009a;
		}
	}
}
