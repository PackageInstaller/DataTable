namespace BlackJack.ProjectU.Utility;

public class LocalUserRuntimeDataManager : Singleton<LocalUserRuntimeDataManager>
{
	private LocalUserRuntimeData m_data;

	public LocalUserRuntimeData Data => m_data;

	protected override void Init()
	{
		base.Init();
		m_data = new LocalUserRuntimeData();
	}

	public void Clear()
	{
		m_data = new LocalUserRuntimeData();
	}
}
