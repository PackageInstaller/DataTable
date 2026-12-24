namespace VGame.UniScript.Impl
{
	public static class NodeLog
	{
		public static void LogInfo<T1, T2, T3>(this Node node, BattleLogTag tag, T1 t1, T2 t2, T3 t3)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((418981052));
			}
			((Node)(node)).LogInfo((BattleLogTag)((int)tag), (string)(ZString.Concat(t1, " ", t2, " ", t3)));
		}

		public static void LogInfo<T1, T2>(this Node node, BattleLogTag tag, T1 t1, T2 t2)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((229035135));
			}
			((Node)(node)).LogInfo((BattleLogTag)((int)tag), (string)(ZString.Concat(t1, " ", t2)));
		}

		public static void LogInfo(this Node node, BattleLogTag tag, string text)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Graph graph = ((Node)(node)).graph;
				Log.LogBattleInfo((BattleLogTag)((int)tag), (string)(text), (string)("\nAgent="), (string)(((Entity)(((Node)(node)).GraphAgent<Entity>())).GetDebugString()), (string)(" | Graph="), (string)(((Graph)(graph)).GetDebugString()), (string)(" | Node="), (string)(((Node)(node)).name));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((-1372091755), (-1919393798))));
			goto IL_0049;
		}
	}
}
