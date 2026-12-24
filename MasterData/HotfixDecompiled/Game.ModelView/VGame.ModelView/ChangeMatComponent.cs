namespace VGame.ModelView
{
	public class ChangeMatComponent : Entity, IAwake
	{
		public Dictionary<int, HashSet<int>> CharacterCountDic { get; set; } = new Dictionary<int, HashSet<int>>();
	}
}
