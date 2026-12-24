namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class SetGoShowStateEvent : AEvent<Evt_SetGoShowState>
	{
		private const int ShowTraceLimit = 200;

		private static int s_showTraceCount;

		protected override void Run(Scene scene, Evt_SetGoShowState argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					SetGoShowStateEvent.LogShowTrace((argv), (string)("skip, logic already same state"));
					return;
				case 0:
					unit = argv.unit;
					num = ((!((Unit)(unit)).IsLogicActive(((argv.bShow ? ((byte)1) : ((byte)0))) != 0)) ? 1 : 2);
					continue;
				case 1:
					((Unit)(unit)).SetLogicActive(((argv.bShow ? ((byte)1) : ((byte)0))) != 0);
					SetGoShowStateEvent.LogShowTrace((argv), (string)("emit view show state"));
					((Unit)(unit)).EmitViewShowState(((argv.IgnoreTS ? ((byte)1) : ((byte)0))) != 0, ((argv.bIgnoreEff ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((434680323));
			goto IL_0080;
		}

		private static void LogShowTrace(Evt_SetGoShowState argv, string what)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0093;
			IL_0093:
			num = 8;
			goto IL_0008;
			IL_0008:
			object obj8 = default;
			object obj7 = default;
			int num15 = default;
			int num14 = default;
			object obj10 = default;
			object obj12 = default;
			int num17 = default;
			Unit unit3 = default;
			int num6 = default;
			int num7 = default;
			Unit unit2 = default;
			object obj4 = default;
			object obj6 = default;
			int num11 = default;
			int num13 = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				object obj13;
				object obj14;
				int num19;
				int num20;
				int num21;
				object obj9;
				object obj11;
				int num16;
				int num18;
				int num8;
				int num9;
				switch (num)
				{
				case 5:
					obj13 = obj8;
					obj14 = obj7;
					num19 = num15;
					num20 = num14;
					num21 = 0;
					goto IL_01d9;
				case 2:
					obj9 = obj10;
					obj11 = obj12;
					num16 = num17;
					num18 = ((Unit)(unit3)).LogicId;
					goto IL_019c;
				case 7:
					num8 = num6;
					num9 = TraceRt.WI((num7), (121706048));
					goto IL_016b;
				case 3:
					obj9 = obj10;
					obj11 = obj12;
					num16 = num17;
					num18 = 0;
					goto IL_019c;
				case 0:
				{
					bool bShow = argv.bShow;
					Unit unit4 = argv.unit;
					if (unit4 == null)
					{
						unit3 = unit4;
						num17 = (bShow ? 1 : 0);
						obj12 = what;
						obj10 = "[ShowGuard] logic {0} show={1} id={2} cfg={3} ignoreEff={4}";
						num = 3;
					}
					else
					{
						unit3 = unit4;
						num17 = (bShow ? 1 : 0);
						obj12 = what;
						obj10 = "[ShowGuard] logic {0} show={1} id={2} cfg={3} ignoreEff={4}";
						num = 2;
					}
					continue;
				}
				case 9:
					obj13 = obj8;
					obj14 = obj7;
					num19 = num15;
					num20 = num14;
					num21 = ((Unit)(unit2)).ConfigId;
					goto IL_01d9;
				case 8:
					num8 = s_showTraceCount + (1);
					num9 = num8;
					if (TraceRt.On)
					{
						num7 = num9;
						num6 = num8;
						num = 7;
						continue;
					}
					goto IL_016b;
				case 1:
				{
					object obj3 = obj4;
					object obj5 = obj6;
					int num10 = num11;
					int num12 = num13;
					Unit unit = argv.unit;
					if (unit == null)
					{
						unit2 = unit;
						num14 = num12;
						num15 = num10;
						obj7 = obj5;
						obj8 = obj3;
						num = 5;
					}
					else
					{
						unit2 = unit;
						num14 = num12;
						num15 = num10;
						obj7 = obj5;
						obj8 = obj3;
						num = 9;
					}
					continue;
				}
				case 4:
				{
					int num5 = num6;
					s_showTraceCount = num7;
					if (num5 > 200)
					{
						return;
					}
					num = 0;
					continue;
				}
				case 10:
					{
						Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (((byte)num2)) != 0, (num3), (num4), ((argv.bIgnoreEff ? ((byte)1) : ((byte)0))) != 0)));
						return;
					}
					IL_016b:
					num7 = num9;
					num6 = num8;
					num = 4;
					continue;
					IL_019c:
					num13 = num18;
					num11 = num16;
					obj6 = obj11;
					obj4 = obj9;
					num = 1;
					continue;
					IL_01d9:
					num4 = num21;
					num3 = num20;
					num2 = num19;
					obj2 = obj14;
					obj = obj13;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((404693791));
			goto IL_0093;
		}
	}
}
