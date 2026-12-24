namespace VGame.Battle.Model
{
	public class PrefetchPSkillGraphJob : DeserializeJobBase
	{
		public int graphId;

		public BuffGraph Graph;

		protected override void OnDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_00e8;
			IL_00e8:
			num = 3;
			goto IL_0008;
			IL_0008:
			PrefetchPSkillGraphJob prefetchPSkillGraphJob2 = default;
			BuffGraph buffGraph2 = default;
			while (true)
			{
				PrefetchPSkillGraphJob prefetchPSkillGraphJob;
				BuffGraph buffGraph;
				switch (num)
				{
				case 2:
					prefetchPSkillGraphJob2.Graph = buffGraph2;
					if (Graph == null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					prefetchPSkillGraphJob = prefetchPSkillGraphJob2;
					buffGraph = buffGraph2;
					TraceRt.WO((buffGraph), (ExprUtility.Add((1710786004), (-1359044217))));
					goto IL_0100;
				case 1:
					Log.LogWarning((string)(ZString.Concat((string)("PrefetchPSkillGraph failed graphId="), (graphId))));
					return;
				case 3:
					{
						prefetchPSkillGraphJob = this;
						buffGraph = SerializeHelper.Deserialize<VGame.Battle.Model.BuffGraph>((string)(PathUtil.GetBuffGraphPath((graphId))), (((byte)(1))) != 0);
						if (TraceRt.On)
						{
							buffGraph2 = buffGraph;
							prefetchPSkillGraphJob2 = prefetchPSkillGraphJob;
							num = 0;
							continue;
						}
						goto IL_0100;
					}
					IL_0100:
					buffGraph2 = buffGraph;
					prefetchPSkillGraphJob2 = prefetchPSkillGraphJob;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((431980301));
			goto IL_00e8;
		}
	}
}
