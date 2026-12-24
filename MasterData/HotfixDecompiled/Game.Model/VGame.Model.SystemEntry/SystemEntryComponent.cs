namespace VGame.Model.SystemEntry
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class SystemEntryComponent : Entity, IAwake, IReset
	{
		public Dictionary<int, SystemEntryData> SystemEntries;
	}
}
