namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class StationTemplateInfo
	{
		public GameObject stationTemplate;

		public int ID;

		public StationTemplateType type;

		public Dictionary<NamingConventionTypes, Transform> groupTransCacheDic = new Dictionary<NamingConventionTypes, Transform>();
	}
}
