namespace VGame.Battle.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[OutsideBattleWorld]
	public class CrossDomainComponent : Entity, IAwake
	{
	}
}
