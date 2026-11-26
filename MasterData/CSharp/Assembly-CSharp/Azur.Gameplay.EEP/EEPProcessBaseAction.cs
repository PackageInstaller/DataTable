namespace Azur.Gameplay.EEP;

public abstract class EEPProcessBaseAction : IEEPProcess
{
	private StartEEPProcessData m_Data;

	protected T GetData<T>() where T : StartEEPProcessData
	{
		return m_Data as T;
	}

	public void Start(StartEEPProcessData data)
	{
		m_Data = data;
		OnStart();
	}

	protected abstract bool OnStart();

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	protected abstract bool OnUpdate(float deltaTime);

	public void Stop()
	{
		OnStop();
	}

	protected abstract bool OnStop();
}
