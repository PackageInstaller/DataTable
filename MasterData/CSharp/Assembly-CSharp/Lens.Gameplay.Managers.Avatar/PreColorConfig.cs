namespace Lens.Gameplay.Managers.Avatar;

public class PreColorConfig
{
	private static PreColorConfigSO m_config;

	public static PreColorConfigSO config
	{
		get
		{
			if (m_config == null)
			{
				m_config = null;
			}
			return m_config;
		}
	}
}
