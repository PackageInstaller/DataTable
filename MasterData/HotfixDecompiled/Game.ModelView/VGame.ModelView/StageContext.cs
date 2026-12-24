namespace VGame.ModelView
{
	public sealed class StageContext
	{
		private readonly Dictionary<string, StageActorConfig> _actors = new Dictionary<string, StageActorConfig>();

		public IPCharacterEnum AudioIP;

		public Dictionary<string, string> ReloadStateRedirects;

		public void SetActor(string key, StageActorConfig config)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(key) || config == null)
					{
						return;
					}
					break;
				case 1:
					_actors[key] = config;
					return;
				}
				num = 1;
			}
		}

		public bool TryGetActor(string key, out StageActorConfig config)
		{
			return _actors.TryGetValue(key, out config);
		}
	}
}
