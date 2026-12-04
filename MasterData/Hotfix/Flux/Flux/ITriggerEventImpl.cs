namespace Flux;

public interface ITriggerEventImpl
{
	void Init(CubeRange cubeRange, SkillOwner skillOwner, FTriggerInfo inTriggerInfo);

	void OnUpdateEvent(int frame, float timeSinceTrigger);

	void OnFinish();
}
