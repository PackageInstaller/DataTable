namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Scoped)]
	public class CultivationSnapshotComponent : Entity, IAwake, IReset
	{
		public Dictionary<Type, ICultivationEffectSnapshot> EffectSnapshots;
	}
}
