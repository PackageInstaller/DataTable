namespace VGame.UniScript.Impl
{
	public class AT_ShowAgainstProgressHandler : ASimpleTaskHandler<AT_ShowAgainstProgress>
	{
		public override bool AllowOnWorker => (byte)(0) != 0;

		protected override void OnExecute(AT_ShowAgainstProgress task)
		{
			int num = 1;
			object obj3 = default;
			Graph graph = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				int num3;
				switch (num)
				{
				case 0:
					obj2 = obj3;
					num3 = -1;
					goto IL_0067;
				case 2:
					obj2 = obj3;
					num3 = ((Graph)(graph)).graphId;
					goto IL_0067;
				case 3:
					{
						Log.Warning((string)(ZString.Format((string)(obj), (num2))));
						return;
					}
					IL_0067:
					num2 = num3;
					obj = obj2;
					num = 3;
					continue;
				}
				Graph graph2 = ((Task)(task)).rootGraph;
				if (graph2 == null)
				{
					graph = graph2;
					obj3 = "[AT_ShowAgainstProgress] 节点已废弃，不再打开 BattleAgainstPanel，请从配置中移除。graphId: {0}";
					num = 0;
				}
				else
				{
					graph = graph2;
					obj3 = "[AT_ShowAgainstProgress] 节点已废弃，不再打开 BattleAgainstPanel，请从配置中移除。graphId: {0}";
					num = 2;
				}
			}
		}
	}
}
