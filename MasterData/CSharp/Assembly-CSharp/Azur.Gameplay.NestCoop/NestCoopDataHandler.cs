using Azur.Gameplay.Table;

namespace Azur.Gameplay.NestCoop;

public class NestCoopDataHandler
{
	private NestCoopManager m_Manager;

	private NestCoopConfigDataProcessor m_ConfigProcessor;

	public NestCoopDataHandler(int enemyID, int difficulty, NestCoopManager manager = null)
	{
		m_Manager = manager;
		m_ConfigProcessor = new NestCoopConfigDataProcessor(enemyID, difficulty);
	}

	public void SetManager(NestCoopManager manager)
	{
		m_Manager = manager;
	}

	public NestCoopManager GetServerData()
	{
		return m_Manager;
	}

	public TDNestcoopLevel GetConfigData()
	{
		if (m_ConfigProcessor == null)
		{
			return default;
		}
		return m_ConfigProcessor.LevelConfig;
	}

	public void Clear()
	{
		m_Manager = null;
		m_ConfigProcessor = null;
	}
}
