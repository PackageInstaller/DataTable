namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	public class SceneEntryComponent : Entity, IAwake, ILoad
	{
		public Dictionary<int, SceneEntryInfo> allEntries;

		public static SceneEntryComponent Instance
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				SceneEntryComponent sceneEntryComponent = default;
				while (true)
				{
					SceneEntryComponent sceneEntryComponent2;
					switch (num)
					{
					default:
						sceneEntryComponent2 = value;
						if (TraceRt.On)
						{
							sceneEntryComponent = sceneEntryComponent2;
							num = 2;
							break;
						}
						goto IL_0057;
					case 2:
						sceneEntryComponent2 = sceneEntryComponent;
						TraceRt.WO((sceneEntryComponent2), (ExprUtility.Multiply((-105408357), (-1110717533))));
						goto IL_0057;
					case 0:
						{
							field = sceneEntryComponent;
							return;
						}
						IL_0057:
						sceneEntryComponent = sceneEntryComponent2;
						num = 0;
						break;
					}
				}
			}
		}
	}
}
