namespace VGame.FunctionView.NewbieGuide
{
	public class GuideDungeonRoundCondNodeHandler : AGuideBoolCondNodeHandler<GuideDungeonRoundCondNode>
	{
		protected unsafe override bool Evaluate(GuideDungeonRoundCondNode node)
		{
			int num = 4;
			int num6 = default;
			string text = default;
			bool flag = default;
			int num9 = default;
			int num5 = default;
			int num12 = default;
			object obj = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num8;
				int num10;
				int num7;
				string text2;
				switch (num)
				{
				case 5:
					Log.Info((string)(ZString.Format((string)("[新手引导] 副本回合数条件节点：当前回合数:{0} Rounds:[{1}] 命中:{2}"), (num6), (string)(text), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					break;
				case 6:
					num8 = num9;
					num10 = 0;
					goto IL_0143;
				case 3:
					num7 = num5;
					text2 = ZString.Join((string)(","), (List<int>)(node.Rounds));
					goto IL_016c;
				default:
				{
					Scene scene = SceneUtil.FirstCurrentScene();
					TraceRt.ViewEnter((408206560));
					bool flag2 = BattleAPI.TryGetCurRound((Scene)(scene), out *(int*)((UIntPtr)(&num6)));
					TraceRt.ViewExit();
					if (flag2)
					{
						num9 = (flag2 ? 1 : 0);
						num = 2;
					}
					else
					{
						num9 = (flag2 ? 1 : 0);
						num = 6;
					}
					continue;
				}
				case 8:
					num7 = num5;
					text2 = string.Empty;
					goto IL_016c;
				case 0:
				{
					int num11 = num12;
					text = (string)obj;
					num = ((num11 != 0) ? 5 : 1);
					continue;
				}
				case 2:
					num8 = num9;
					num10 = (GuideDungeonRoundCondNodeHandler.IsCurRoundInList((num6), (IList<int>)(node.Rounds)) ? 1 : 0);
					goto IL_0143;
				case 1:
					Log.Info((string)(ZString.Format((string)("[新手引导] 副本回合数条件节点：无战斗快照 Rounds:[{0}] 命中:{1}"), (string)(text), ((flag ? ((byte)1) : ((byte)0))) != 0)));
					break;
				case 7:
					{
						int num2 = num3;
						flag = (byte)num4 != 0;
						if (node.Rounds == null)
						{
							num5 = num2;
							num = 8;
						}
						else
						{
							num5 = num2;
							num = 3;
						}
						continue;
					}
					IL_016c:
					obj = text2;
					num12 = num7;
					num = 0;
					continue;
					IL_0143:
					num4 = num10;
					num3 = num8;
					num = 7;
					continue;
				}
				break;
			}
			return flag;
		}

		private static bool IsCurRoundInList(int curRound, IList<int> rounds)
		{
			int num;
			if (rounds != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004f;
			IL_004f:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return rounds.Contains(curRound);
				case 1:
					return (byte)(0) != 0;
				}
				if (rounds.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					break;
				}
				num = 0;
			}
			goto IL_004f;
		}
	}
}
