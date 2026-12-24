namespace VGame.UniScript.Impl
{
	public class AT_ExitSpChapterHandler : ASimpleTaskHandler<AT_ExitSpChapter>
	{
		protected override void OnExecute(AT_ExitSpChapter task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_001f;
			IL_001f:
			num = 1;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						goto IL_005a;
					}
					return;
				case 2:
					((BattleScriptComponent)(battleScriptComponent)).ExitSpChapter();
					return;
				}
				break;
				IL_005a:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Xor((-1218628168), (-1506060505))));
			goto IL_001f;
		}
	}
}
