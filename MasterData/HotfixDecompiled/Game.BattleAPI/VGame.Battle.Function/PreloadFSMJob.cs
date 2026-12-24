namespace VGame.Battle.Function
{
	public class PreloadFSMJob : DeserializeJobBase
	{
		public string fsmPath;

		public int fsmID;

		public int Count;

		public bool Scheduled;

		public List<UniFSM> Graphs = new List<UniFSM>();

		[PoolManualRelease("由 BattleGraphPreload.Clear 归还 s_deserializeJobPool")]
		private static ObjectPool<PreloadFSMJob> s_deserializeJobPool = new ObjectPool<PreloadFSMJob>(null, (PreloadFSMJob item) =>
		{
			item.ProfilerTag = null;
			item.fsmPath = null;
			item.fsmID = ExprUtility.Multiply((-1691519837), (0));
			item.Count = 0;
			item.Scheduled = (byte)(0) != 0;
			item.Graphs.Clear();
		});

		public static PreloadFSMJob GetFromPool()
		{
			return ((ObjectPool<PreloadFSMJob>)(s_deserializeJobPool)).Get();
		}

		public static void Release(PreloadFSMJob job)
		{
			((ObjectPool<PreloadFSMJob>)(s_deserializeJobPool)).Release((PreloadFSMJob)(job));
		}

		protected override void OnDeserialize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					UniFSM item = SerializeHelper.Deserialize<UniFSM>((string)(fsmPath), (((byte)(1))) != 0);
					Graphs.Add(item);
					num2 += 1;
					break;
				}
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					if (num2 >= Count)
					{
						return;
					}
					num = 2;
					continue;
				}
				num = 1;
			}
		}
	}
}
