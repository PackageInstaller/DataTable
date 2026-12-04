using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface ILogicTimeLineBase : IResetable
{
	float Length { get; }

	ILogicTimeLineBase CopyTimeline();

	void BindingContext(World world, FTimelineContext timelineContext, AbilityPhase parentAbilityPhase);

	void RefreshEndFrame();

	void RegisterOnCompleteEvent(OnLogicTimelineComplete onComplete);

	void UnRegisterOnCompleteEvent(OnLogicTimelineComplete onComplete);

	bool IsPlaying();

	void Stop(World ownerWorld);

	void SetRunnerContext(EventRunnerContext context);

	void PlayFromStart(World ownerWorld);
}
