using System.Collections.Generic;
using Newtonsoft.Json;

namespace Azur.Core.Generic;

public static class NJsonHelper
{
	private static List<JsonConverter> m_Converters = new List<JsonConverter>
	{
		new Vector2Converter(),
		new Vector3Converter(),
		new Vector4Converter(),
		new QuaternionConverter()
	};

	private static JsonSerializerSettings m_DefaultSettings = new JsonSerializerSettings
	{
		Converters = m_Converters
	};

	private static bool m_HasInit = false;

	public static void Init()
	{
		if (!m_HasInit)
		{
			m_HasInit = true;
			JsonConvert.DefaultSettings = () => m_DefaultSettings;
		}
	}
}
