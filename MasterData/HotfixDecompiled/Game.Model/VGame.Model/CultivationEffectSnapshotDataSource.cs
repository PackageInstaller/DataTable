namespace VGame.Model
{
	public class CultivationEffectSnapshotDataSource : ICultivationEffectSnapshotDataSource, IDisposable
	{
		public IScheduleDetailData TargetSchedule { get; set; }

		public INightScheduleDetailData TargetNightSchedule { get; set; }

		public CultivationCharacterData FocusedCharacter { get; set; }

		public virtual bool IsValid()
		{
			return ((CultivationEffectSnapshotDataSource)(this)).TargetSchedule != null;
		}

		public virtual void Dispose()
		{
			((CultivationEffectSnapshotDataSource)(this)).TargetSchedule = (IScheduleDetailData)(null);
			((CultivationEffectSnapshotDataSource)(this)).FocusedCharacter = (CultivationCharacterData)(null);
		}
	}
}
