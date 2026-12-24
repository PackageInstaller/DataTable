namespace FrameSync.Utils
{
	public static class AppPrefs
	{
		private static string m_path;

		private static JsonObject m_jobj;

		public static void Init(string path)
		{
			m_path = path;
			string text = FileUtils.ReadString(m_path);
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					m_jobj = Json.Deserialize(text) as JsonObject;
				}
				catch (Exception)
				{
				}
			}
			if (m_jobj == null)
			{
				m_jobj = new JsonObject();
			}
		}

		public static float GetFloat(string key, float defaultValue = 0f)
		{
			object obj = m_jobj.get_Item(GetKey(key));
			if (obj == null)
			{
				return defaultValue;
			}
			return (float)Convert.ToDouble(obj);
		}

		public static int GetInt(string key, int defaultValue = 0)
		{
			object obj = m_jobj.get_Item(GetKey(key));
			if (obj == null)
			{
				return defaultValue;
			}
			return Convert.ToInt32(obj);
		}

		public static string GetString(string key, string defaultValue = "")
		{
			object obj = m_jobj.get_Item(GetKey(key));
			if (obj == null)
			{
				return defaultValue;
			}
			return (string)obj;
		}

		public static bool HasKey(string key)
		{
			return m_jobj.ContainsKey(GetKey(key));
		}

		public static void SetFloat(string key, float value)
		{
			m_jobj.set_Item(GetKey(key), (object)value);
		}

		public static void SetInt(string key, int value)
		{
			m_jobj.set_Item(GetKey(key), (object)value);
		}

		public static void SetString(string key, string value)
		{
			m_jobj.set_Item(GetKey(key), (object)value);
		}

		public static void DeleteAll()
		{
			m_jobj.Clear();
		}

		public static void DeleteKey(string key)
		{
			if (m_jobj.ContainsKey(GetKey(key)))
			{
				m_jobj.Remove(GetKey(key));
			}
		}

		public static void Save()
		{
			string content = Json.Serialize(m_jobj);
			FileUtils.SaveFile(m_path, content);
		}

		private static string GetKey(string key)
		{
			return key;
		}
	}
}
