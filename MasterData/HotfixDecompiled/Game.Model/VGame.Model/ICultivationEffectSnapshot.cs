namespace VGame.Model
{
	public interface ICultivationEffectSnapshot : IDisposable
	{
		ECultivationEffectInspectType InspectTypes { get; set; }

		CultivationSnapshotComponent Owner { get; set; }

		void Init();

		void Refresh(IEnumerable<CultivationEffectSource> sources);
	}
}
