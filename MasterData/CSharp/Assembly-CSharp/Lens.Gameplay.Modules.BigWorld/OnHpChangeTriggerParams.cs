namespace Lens.Gameplay.Modules.BigWorld;

public class OnHpChangeTriggerParams : BaseTriggerParams
{
	public int attackEntity;

	public int executorEntity;

	public float value;

	public override void OnReset()
	{
		base.OnReset();
		attackEntity = 0;
		executorEntity = 0;
		value = 0f;
	}
}
