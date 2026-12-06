public interface ITrigger
{
	void PreExcuteTrigger(int index, TriggerParam param);

	void RevertTrigger(int index, TriggerParam param);

	void ExcuteTrigger(int index, TriggerParam param);
}
