namespace Lens.Gameplay.Modules.BigWorld.DebugActions;

public class DisplayRecordEffectAction : BattleDebugAction
{
	private TempRecordEffectHandler m_RecordEffectHandler;

	public DisplayRecordEffectAction()
	{
		Group = "Preview";
		SaveKey = null;
		DisplayName = "记录特效信息";
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
	}

	private void SetActive(bool active)
	{
		if (active)
		{
			if (m_RecordEffectHandler == null)
			{
				m_RecordEffectHandler = new TempRecordEffectHandler();
			}
		}
		else
		{
			m_RecordEffectHandler?.ExportRecord();
		}
	}

	private void Update(float dt)
	{
		m_RecordEffectHandler?.Tick(dt);
	}
}
