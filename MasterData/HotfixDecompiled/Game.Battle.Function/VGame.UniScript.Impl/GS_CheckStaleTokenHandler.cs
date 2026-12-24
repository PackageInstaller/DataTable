namespace VGame.UniScript.Impl
{
	public class GS_CheckStaleTokenHandler : AFlowNodeHandler<GS_CheckStaleToken>
	{
		public override void RegisterPorts(GS_CheckStaleToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(self)).AddValueOutput((string)("Atk"), (ValueHandler<bool>)((ValueHandler<bool>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0021;
					IL_0021:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
						return GS_CheckStaleTokenHandler.GetAtkHasWeak((GS_CheckStaleToken)(self));
					}
					TraceRt.E0((169649489));
					goto IL_0021;
				})), (string)(""));
				((FlowNode)(self)).AddValueOutput((string)("Def"), (ValueHandler<bool>)((ValueHandler<bool>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0020;
					IL_0020:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						return GS_CheckStaleTokenHandler.GetDefHasWeak((GS_CheckStaleToken)(self));
					}
					TraceRt.E0((108135486));
					goto IL_0020;
				})), (string)(""));
				((FlowNode)(self)).AddValueOutput((string)("Both"), (ValueHandler<bool>)((ValueHandler<bool>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_0008;
					}
					goto IL_005f;
					IL_005f:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					while (true)
					{
						switch (num2)
						{
						case 2:
							return GS_CheckStaleTokenHandler.GetDefHasWeak((GS_CheckStaleToken)(self));
						case 0:
							num2 = ((!GS_CheckStaleTokenHandler.GetAtkHasWeak((GS_CheckStaleToken)(self))) ? 1 : 2);
							continue;
						case 1:
							return (byte)(0) != 0;
						}
						break;
					}
					TraceRt.E0((250217948));
					goto IL_005f;
				})), (string)(""));
				((FlowNode)(self)).AddValueOutput((string)("Any"), (ValueHandler<bool>)((ValueHandler<bool>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0045;
					IL_0045:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					while (true)
					{
						switch (num2)
						{
						case 1:
							num2 = ((!GS_CheckStaleTokenHandler.GetAtkHasWeak((GS_CheckStaleToken)(self))) ? 2 : 3);
							continue;
						case 2:
							return GS_CheckStaleTokenHandler.GetDefHasWeak((GS_CheckStaleToken)(self));
						case 3:
							return (byte)(1) != 0;
						}
						break;
					}
					TraceRt.E0((94794787));
					goto IL_0045;
				})), (string)(""));
				((FlowNode)(self)).AddValueOutput((string)("僵持出手方"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_003a;
					IL_003a:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
						return GS_CheckStaleTokenHandler.GetStaleAttacker((GS_CheckStaleToken)(self));
					}
					TraceRt.E0((473065024));
					goto IL_003a;
				})), (string)(""));
				((FlowNode)(self)).AddValueOutput((string)("僵持受击方"), (ValueHandler<Unit>)((ValueHandler<Unit>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0018;
					IL_0018:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						return GS_CheckStaleTokenHandler.GetStaleDefender((GS_CheckStaleToken)(self));
					}
					TraceRt.E0((14964063));
					goto IL_0018;
				})), (string)(""));
				return;
			}
			TraceRt.E0((446443534));
			goto IL_0032;
		}

		private static bool GetAtkHasWeak(GS_CheckStaleToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_006e;
			IL_006e:
			num = 1;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			BuffViewComponent buffViewComponent = default;
			Unit unit = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo().AttackerTeamID)))).GetCurMainMember();
					goto IL_0176;
				case 3:
					return ((BuffViewComponent)(buffViewComponent)).GetTokenNum((ETokenType)(7), (ETokenPartType)(0)) > 0;
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo() == null)
					{
						obj = null;
						goto IL_0176;
					}
					num = 4;
					continue;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					unit = (Unit)obj2;
					num = ((unit != null) ? 0 : 5);
					continue;
				case 0:
					buffViewComponent = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					num = ((buffViewComponent == null) ? 7 : 3);
					continue;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_0176:
					obj2 = obj;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1147578315), (714761263))));
			goto IL_006e;
		}

		private static bool GetDefHasWeak(GS_CheckStaleToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0143;
			IL_0143:
			num = 0;
			goto IL_000b;
			IL_000b:
			BuffViewComponent buffViewComponent = default;
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					buffViewComponent = ((Entity)(unit)).GetComponent<BuffViewComponent>();
					num = ((buffViewComponent != null) ? 7 : 3);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 6:
					obj = ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo().AttackerTeamID)))).GetCurMainMember();
					goto IL_0164;
				case 5:
					unit = (Unit)obj2;
					num = ((unit != null) ? 4 : 2);
					continue;
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo() == null)
					{
						obj = null;
						goto IL_0164;
					}
					num = 6;
					continue;
				case 7:
					return ((BuffViewComponent)(buffViewComponent)).GetTokenNum((ETokenType)(7), (ETokenPartType)(ExprUtility.Multiply((-1691519837), (0)))) > 0;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0164:
					obj2 = obj;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((490066398));
			goto IL_0143;
		}

		private static Unit GetStaleAttacker(GS_CheckStaleToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0116;
			IL_0116:
			num = 3;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			bool flag2 = default;
			BattleScriptComponent battleScriptComponent = default;
			Unit result = default;
			Unit result2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					flag = GS_CheckStaleTokenHandler.GetAtkHasWeak((GS_CheckStaleToken)(self));
					flag2 = GS_CheckStaleTokenHandler.GetDefHasWeak((GS_CheckStaleToken)(self));
					battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(self)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo() != null)
					{
						num = 4;
						continue;
					}
					return null;
				case 2:
					num3 = 0;
					goto IL_015a;
				case 0:
					num3 = (((flag ? 1 : 0) == 0) ? 1 : 0);
					goto IL_015a;
				case 4:
					result = ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetTeam((((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo().AttackerTeamID)))).GetCurMainMember();
					result2 = ((TeamEntity)(((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo().AttackerTeamID)))).GetCurMainMember();
					num = (flag2 ? 0 : 2);
					continue;
				case 5:
					{
						if (num2 == 0)
						{
							return result;
						}
						return result2;
					}
					IL_015a:
					num2 = num3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((190915839));
			goto IL_0116;
		}

		private static Unit GetStaleDefender(GS_CheckStaleToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = GS_CheckStaleTokenHandler.GetStaleAttacker((GS_CheckStaleToken)(self));
					if (unit != null)
					{
						goto IL_0057;
					}
					return null;
				case 2:
					return ((Entity)(unit)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0) as Unit;
				}
				break;
				IL_0057:
				num = 2;
			}
			TraceRt.E0((512214307));
			goto IL_001c;
		}
	}
}
