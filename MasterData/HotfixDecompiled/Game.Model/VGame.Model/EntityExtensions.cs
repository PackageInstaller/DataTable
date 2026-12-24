namespace VGame.Model
{
	public static class EntityExtensions
	{
		public static PlayerComponent PlayerComp(this Entity entity)
		{
			return ((Entity)(((Entity)(entity)).RootScene)).GetComponent<PlayerComponent>();
		}

		public static NewbieGuideComponent NewbieGuideComp(this Entity entity)
		{
			return ((Entity)(((Entity)(entity)).RootScene)).GetComponent<NewbieGuideComponent>();
		}

		public static DungeonComponent DungeonComp(this Entity entity)
		{
			Scene scene = ((Entity)(entity)).ClientScene();
			TraceRt.ViewEnter((ExprUtility.Xor((516791266), (274684219))));
			DungeonComponent result = ((Entity)(scene)).GetOrAddComponent<DungeonComponent>();
			TraceRt.ViewExit();
			return result;
		}
	}
}
