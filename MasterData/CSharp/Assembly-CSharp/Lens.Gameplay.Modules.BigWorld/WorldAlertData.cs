namespace Lens.Gameplay.Modules.BigWorld;

public struct WorldAlertData
{
	public float alertValue;

	public float alertWeakEdge;

	public float alertStrongEdge;

	public float alertMaxValue;

	public EAlertType alertType;

	public float forbidAddLeftTime;

	public float forbidDelLeftTime;

	public bool isNpcAlert;

	public EAlertHudShowMode hudShowMode;

	public int alertSourceId;

	public void Clear()
	{
		alertType = EAlertType.None;
		alertValue = 0f;
		forbidAddLeftTime = 0f;
		forbidDelLeftTime = 0f;
		hudShowMode = EAlertHudShowMode.WorldHud;
		alertSourceId = 0;
	}
}
