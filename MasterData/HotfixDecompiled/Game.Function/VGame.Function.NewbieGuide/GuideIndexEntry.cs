namespace VGame.Function.NewbieGuide
{
	public sealed class GuideIndexEntry
	{
		public int GuideId;

		public Dictionary<EGuideTriggerType, GuideTriggerBase> TriggerMap = new Dictionary<EGuideTriggerType, GuideTriggerBase>();

		public int Priority;

		public int MutexGroup;

		public int BitSet;

		public string Desc;

		public GuideTriggerBase GetTrigger(EGuideTriggerType type)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (TriggerMap.TryGetValue(type, out var value))
					{
						return value;
					}
					return null;
				}
				}
				if (TriggerMap != null)
				{
					num = 0;
					continue;
				}
				return null;
			}
		}
	}
}
