namespace VGame.Model
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class FunctionUnlockComponent : Entity, IAwake, IReset
	{
		public Dictionary<int, FunctionUnlockRecord> Records;
	}
}
