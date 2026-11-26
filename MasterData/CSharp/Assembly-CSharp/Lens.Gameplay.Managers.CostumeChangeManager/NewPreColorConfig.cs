namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class NewPreColorConfig
{
	private static NewMatParamConfigSO m_config;

	public static NewMatParamConfigSO config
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
