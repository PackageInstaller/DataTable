namespace VGame.FunctionView
{
	public static class ProgressResolver
	{
		public static ProgressSegmentDef[] Resolve(SceneSwitchContext context)
		{
			int num = 2;
			ESceneType sceneType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return BattleProgress.Full();
				case 3:
					num = ((sceneType == (ESceneType)(4)) ? 1 : 0);
					continue;
				case 0:
					return SceneSwitchProgress.Default((-1484806456), (568517748), (1414372032), (1414372032), (2080623071));
				}
				sceneType = context.SceneType;
				if (sceneType != (ESceneType)2)
				{
					num = 3;
					continue;
				}
				return null;
			}
		}
	}
}
