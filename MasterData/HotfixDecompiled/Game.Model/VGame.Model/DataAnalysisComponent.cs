namespace VGame.Model
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class DataAnalysisComponent : Entity, IAwake, IReset
	{
		public const string Module = "DataAnalysis";

		public readonly Dictionary<long, OssLogQueueData> SceneQueueMap = new Dictionary<long, OssLogQueueData>();

		public bool OssSessionAlive;

		public Dictionary<string, int> OpenPanelDic { get; set; }

		public Dictionary<string, Dictionary<string, int>> OriginToPanel { get; set; }

		public Dictionary<string, long> PanelTimeDic { get; set; }

		public long OpenPanelTime { get; set; }
	}
}
