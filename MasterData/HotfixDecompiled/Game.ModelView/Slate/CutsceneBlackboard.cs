namespace Slate
{
	public class CutsceneBlackboard
	{
		public Dictionary<string, bool> boolParameters = new Dictionary<string, bool>();

		public bool GetBool(string key, bool defaultValue = false)
		{
			switch (0)
			{
			default:
			{
				if (!boolParameters.TryGetValue(key, out var value))
				{
					return defaultValue;
				}
				return value;
			}
			}
		}

		public void AddBoolParameter(string key, bool value)
		{
			boolParameters[key] = value;
		}
	}
}
