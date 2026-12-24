namespace VGame.Battle.Function
{
	public class PreloadSkillJob : DeserializeJobBase
	{
		public string skillPath;

		public int Count;

		public bool Scheduled;

		public List<SkillGraph> Graphs = new List<SkillGraph>();

		[PoolManualRelease("由 BattleGraphPreload.Clear 归还 s_deserializeJobPool")]
		private static ObjectPool<PreloadSkillJob> s_deserializeJobPool = new ObjectPool<PreloadSkillJob>(null, (PreloadSkillJob item) =>
		{
			item.ProfilerTag = null;
			item.skillPath = null;
			item.Count = 0;
			item.Scheduled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			item.Graphs.Clear();
		});

		public static PreloadSkillJob GetFromPool()
		{
			return ((ObjectPool<PreloadSkillJob>)(s_deserializeJobPool)).Get();
		}

		public static void Release(PreloadSkillJob job)
		{
			((ObjectPool<PreloadSkillJob>)(s_deserializeJobPool)).Release((PreloadSkillJob)(job));
		}

		protected override void OnDeserialize()
		{
			try
			{
				int num = 7;
				int num4 = default;
				int num5 = default;
				int num3 = default;
				SkillGraph skillGraph = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 6:
						num4 = num5;
						num3 = 0;
						goto IL_0030;
					default:
						num = ((Count >= (1)) ? 3 : 4);
						continue;
					case 0:
						Log.LogWarning((string)(ZString.Concat((string)("Deserialize failed skillID="), (string)(skillPath))));
						return;
					case 5:
						skillGraph = SerializeHelper.Deserialize<SkillGraph>((string)(skillPath), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						num = ((skillGraph != null) ? 2 : 0);
						continue;
					case 2:
						Graphs.Add(skillGraph);
						num3 += 1;
						goto IL_0030;
					case 1:
						if (num3 < num4)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						num2 = 1;
						break;
					case 3:
						{
							num2 = Count;
							break;
						}
						IL_0030:
						num = 1;
						continue;
					}
					num5 = num2;
					num = 6;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogWarning((string)(ZString.Concat((string)("Load failed : skillID="), (string)(skillPath), (string)(" exception="), (string)(ex2.ToString()))));
			}
			finally
			{
				int num = 0;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						action2();
						break;
					default:
					{
						System.Action action = onProgressUpdate;
						if (action == null)
						{
							action2 = action;
							num = 1;
						}
						else
						{
							action2 = action;
							num = 2;
						}
						continue;
					}
					case 1:
						break;
					}
					break;
				}
			}
		}
	}
}
