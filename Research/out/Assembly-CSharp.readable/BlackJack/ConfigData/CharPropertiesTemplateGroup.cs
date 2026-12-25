using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class CharPropertiesTemplateGroup
{
	private static ConfigDataCharPropertiesTemplate Empty = new ConfigDataCharPropertiesTemplate();

	private readonly List<ConfigDataCharPropertiesTemplate> m_propertiesTemplates = new List<ConfigDataCharPropertiesTemplate>();

	public void Add(ConfigDataCharPropertiesTemplate p1)
	{
		m_propertiesTemplates.Add(p1);
		m_propertiesTemplates.Sort((ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate, ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate2) => configDataCharPropertiesTemplate.ID.CompareTo(configDataCharPropertiesTemplate2.ID));
	}

	public ConfigDataCharPropertiesTemplate GetTemplateByLevel(int p1)
	{
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = null;
		foreach (ConfigDataCharPropertiesTemplate propertiesTemplate in m_propertiesTemplates)
		{
			if (p1 >= propertiesTemplate.StartLevel)
			{
				configDataCharPropertiesTemplate = propertiesTemplate;
			}
		}
		if (configDataCharPropertiesTemplate != null)
		{
			return configDataCharPropertiesTemplate;
		}
		return Empty;
	}
}
