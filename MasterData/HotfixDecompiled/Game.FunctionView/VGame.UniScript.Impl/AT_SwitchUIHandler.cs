namespace VGame.UniScript.Impl
{
	public class AT_SwitchUIHandler : ASimpleTaskHandler<AT_SwitchUI>
	{
		protected override void OnExecute(AT_SwitchUI task)
		{
			int num = 0;
			Scene scene2 = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_006d;
				case 2:
					obj2 = ((Entity)(scene2)).ClientScene();
					goto IL_006d;
				case 1:
					scene = (Scene)obj;
					if (scene != null)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					{
						BattleScriptComponentViewSystem.SwitchBattleHud((Scene)(scene), ((task.bOpen ? ((byte)1) : ((byte)0))) != 0, ((task.noPlayAnimation ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_006d:
					obj = obj2;
					num = 1;
					continue;
				}
				Scene scene3 = BattleViewActor.Scene;
				if (scene3 == null)
				{
					scene2 = scene3;
					num = 3;
				}
				else
				{
					scene2 = scene3;
					num = 2;
				}
			}
		}
	}
}
