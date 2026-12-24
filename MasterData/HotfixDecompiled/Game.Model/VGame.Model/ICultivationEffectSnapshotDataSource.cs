namespace VGame.Model
{
	public interface ICultivationEffectSnapshotDataSource : IDisposable
	{
		IScheduleDetailData TargetSchedule { get; }

		CultivationCharacterData FocusedCharacter { get; set; }

		bool IsValid();
	}
}
