namespace VGame.Model
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class RedPointComponent : Entity, IAwake, IReset
	{
		public const string Module = "RedPoint";

		public Dictionary<int, RedPointData> RedPointDict;

		public Dictionary<int, List<System.Action>> ChangeCallbackDict;
	}
}
