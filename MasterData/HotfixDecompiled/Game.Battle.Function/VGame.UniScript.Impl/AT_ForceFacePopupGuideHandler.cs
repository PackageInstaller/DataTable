namespace VGame.UniScript.Impl
{
	public class AT_ForceFacePopupGuideHandler : ASimpleTaskHandler<AT_ForceFacePopupGuide>
	{
		public override bool AllowOnWorker => (byte)(0) != 0;

		protected override void OnExecute(AT_ForceFacePopupGuide task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0075;
			IL_0075:
			num = 2;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					entity = ((Task)(task)).Agent<Entity>();
					if (entity == null)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					scene = ((Entity)(entity)).CurrentScene();
					if (scene == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((BattleGuideComponent)(((Entity)(scene)).GetOrAddComponent<BattleGuideComponent>())).TriggerGuideDirect((EBattleGuideType)(1), (task.guideID));
					return;
				}
				break;
			}
			TraceRt.E0((487128323));
			goto IL_0075;
		}
	}
}
