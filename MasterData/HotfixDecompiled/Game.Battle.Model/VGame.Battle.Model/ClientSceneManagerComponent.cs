namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	[OutsideBattleWorld]
	public class ClientSceneManagerComponent : Entity, IAwake, IDestroy
	{
		[StaticField]
		public static ClientSceneManagerComponent Instance;
	}
}
