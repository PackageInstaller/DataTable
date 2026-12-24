namespace VGame.Model
{
	[ComponentOf(typeof(Scene))]
	public class StoryVariableComponent : Entity, IAwake
	{
		public Dictionary<GlobalStoryFieldType, StoryVariable> StoryVariables { get; set; } = new Dictionary<GlobalStoryFieldType, StoryVariable>();
	}
}
