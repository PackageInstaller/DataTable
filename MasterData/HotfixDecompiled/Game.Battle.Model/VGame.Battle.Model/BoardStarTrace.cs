namespace VGame.Battle.Model
{
	public sealed class BoardStarTrace
	{
		public readonly struct SourceScope : IDisposable
		{
			private readonly BoardStarTrace trace;

			private readonly (StarSourceKind Kind, int ID, Vector2_Int Position)? previousSource;

			internal SourceScope(BoardStarTrace trace, StarSourceKind kind, int sourceId, Vector2_Int position)
			{
				this.trace = trace;
				previousSource = trace.currentSource;
				trace.currentSource = (kind, sourceId, position);
			}

			public void Dispose()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 1;
				goto IL_0008;
				IL_0008:
				BoardStarTrace boardStarTrace = default;
				(StarSourceKind, int, Vector2_Int)? tuple = default;
				while (true)
				{
					BoardStarTrace boardStarTrace2;
					(StarSourceKind Kind, int ID, Vector2_Int Position)? tuple2;
					switch (num)
					{
					case 2:
						boardStarTrace2 = boardStarTrace;
						tuple2 = tuple;
						TraceRt.WS((129410667));
						goto IL_007d;
					case 1:
						boardStarTrace2 = trace;
						tuple2 = previousSource;
						if (TraceRt.On)
						{
							tuple = tuple2;
							boardStarTrace = boardStarTrace2;
							num = 2;
							continue;
						}
						goto IL_007d;
					case 3:
						{
							boardStarTrace.currentSource = tuple;
							return;
						}
						IL_007d:
						tuple = tuple2;
						boardStarTrace = boardStarTrace2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((532421244));
				goto IL_0020;
			}
		}

		public List<ChessStarTrace> Cards = new List<ChessStarTrace>();

		private readonly Dictionary<long, ChessStarTrace> cardsByEntityId = new Dictionary<long, ChessStarTrace>();

		private (StarSourceKind Kind, int ID, Vector2_Int Position)? currentSource;

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_008a;
			IL_008a:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<ChessStarTrace> list2 = default;
			Dictionary<long, ChessStarTrace> dictionary = default;
			while (true)
			{
				Dictionary<long, ChessStarTrace> dictionary2;
				List<ChessStarTrace> list;
				switch (num)
				{
				case 4:
					list2.Clear();
					dictionary2 = cardsByEntityId;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_00da;
				case 1:
					list = Cards;
					if (TraceRt.On)
					{
						list2 = list;
						num = 3;
						continue;
					}
					goto IL_00c2;
				case 3:
					list = list2;
					TraceRt.WS((147735172));
					goto IL_00c2;
				case 0:
					dictionary2 = dictionary;
					TraceRt.WS((ExprUtility.Multiply((-800022493), (672023936))));
					goto IL_00da;
				case 2:
					{
						dictionary.Clear();
						currentSource = null;
						return;
					}
					IL_00da:
					dictionary = dictionary2;
					num = 2;
					continue;
					IL_00c2:
					list2 = list;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((144745720));
			goto IL_008a;
		}

		public void RegisterCard(long entityId, int chessId, Vector2_Int position, int baseStar, int maxStar)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0233;
			IL_0233:
			num = 10;
			goto IL_0008;
			IL_0008:
			List<ChessStarTrace> list = default;
			ChessStarTrace chessStarTrace = default;
			ChessStarTrace chessStarTrace14 = default;
			ChessStarTrace chessStarTrace13 = default;
			int num5 = default;
			int num9 = default;
			ChessStarTrace chessStarTrace21 = default;
			ChessStarTrace chessStarTrace22 = default;
			ChessStarTrace chessStarTrace7 = default;
			ChessStarTrace chessStarTrace6 = default;
			Vector2_Int vector2_Int2 = default;
			int num3 = default;
			ChessStarTrace chessStarTrace11 = default;
			ChessStarTrace chessStarTrace10 = default;
			ChessStarTrace chessStarTrace25 = default;
			ChessStarTrace chessStarTrace24 = default;
			long num11 = default;
			Dictionary<long, ChessStarTrace> dictionary2 = default;
			int num2 = default;
			ChessStarTrace chessStarTrace4 = default;
			ChessStarTrace chessStarTrace3 = default;
			while (true)
			{
				List<ChessStarTrace> list2;
				ChessStarTrace chessStarTrace8;
				ChessStarTrace chessStarTrace19;
				ChessStarTrace chessStarTrace20;
				int num8;
				ChessStarTrace chessStarTrace16;
				ChessStarTrace chessStarTrace15;
				int num6;
				Dictionary<long, ChessStarTrace> dictionary;
				long num10;
				ChessStarTrace chessStarTrace23;
				ChessStarTrace chessStarTrace17;
				ChessStarTrace chessStarTrace18;
				int num7;
				ChessStarTrace chessStarTrace2;
				ChessStarTrace chessStarTrace5;
				Vector2_Int vector2_Int;
				ChessStarTrace chessStarTrace9;
				ChessStarTrace chessStarTrace12;
				int num4;
				switch (num)
				{
				case 14:
					list2 = list;
					chessStarTrace8 = chessStarTrace;
					TraceRt.WS((92762816));
					goto IL_0329;
				case 7:
					chessStarTrace19 = chessStarTrace14;
					chessStarTrace13.FinalStar = num5;
					chessStarTrace20 = chessStarTrace19;
					num8 = maxStar;
					if (TraceRt.On)
					{
						num9 = num8;
						chessStarTrace21 = chessStarTrace20;
						chessStarTrace22 = chessStarTrace19;
						num = 5;
						continue;
					}
					goto IL_02e7;
				case 6:
					chessStarTrace16 = chessStarTrace7;
					chessStarTrace6.Position = vector2_Int2;
					chessStarTrace15 = chessStarTrace16;
					num6 = baseStar;
					if (TraceRt.On)
					{
						num3 = num6;
						chessStarTrace11 = chessStarTrace15;
						chessStarTrace10 = chessStarTrace16;
						num = 9;
						continue;
					}
					goto IL_02a3;
				case 0:
				{
					ChessStarTrace chessStarTrace26 = chessStarTrace22;
					chessStarTrace21.MaxStar = num9;
					chessStarTrace25 = chessStarTrace26;
					dictionary = cardsByEntityId;
					num10 = entityId;
					chessStarTrace23 = chessStarTrace25;
					if (TraceRt.On)
					{
						chessStarTrace24 = chessStarTrace23;
						num11 = num10;
						dictionary2 = dictionary;
						num = 4;
						continue;
					}
					goto IL_0309;
				}
				case 3:
					dictionary2.Add(num11, chessStarTrace24);
					list2 = Cards;
					chessStarTrace8 = chessStarTrace25;
					if (TraceRt.On)
					{
						chessStarTrace = chessStarTrace8;
						list = list2;
						num = 14;
						continue;
					}
					goto IL_0329;
				case 5:
					chessStarTrace19 = chessStarTrace22;
					chessStarTrace20 = chessStarTrace21;
					num8 = TraceRt.WI((num9), (139761916));
					goto IL_02e7;
				case 4:
					dictionary = dictionary2;
					num10 = num11;
					chessStarTrace23 = chessStarTrace24;
					TraceRt.WS((193944966));
					goto IL_0309;
				case 10:
					chessStarTrace17 = new ChessStarTrace();
					chessStarTrace18 = chessStarTrace17;
					num7 = chessId;
					if (TraceRt.On)
					{
						num2 = num7;
						chessStarTrace4 = chessStarTrace18;
						chessStarTrace3 = chessStarTrace17;
						num = 1;
						continue;
					}
					goto IL_0261;
				case 8:
					chessStarTrace2 = chessStarTrace7;
					chessStarTrace5 = chessStarTrace6;
					vector2_Int = vector2_Int2;
					TraceRt.WS((495184611));
					goto IL_0281;
				case 15:
					chessStarTrace9 = chessStarTrace14;
					chessStarTrace12 = chessStarTrace13;
					num4 = TraceRt.WI((num5), (ExprUtility.Multiply((-979545879), (783115110))));
					goto IL_02c5;
				case 9:
					chessStarTrace16 = chessStarTrace10;
					chessStarTrace15 = chessStarTrace11;
					num6 = TraceRt.WI((num3), (222269093));
					goto IL_02a3;
				case 1:
					chessStarTrace17 = chessStarTrace3;
					chessStarTrace18 = chessStarTrace4;
					num7 = TraceRt.WI((num2), (ExprUtility.Xor((792195428), (635233775))));
					goto IL_0261;
				case 11:
					chessStarTrace9 = chessStarTrace10;
					chessStarTrace11.BaseStar = num3;
					chessStarTrace12 = chessStarTrace9;
					num4 = baseStar;
					if (TraceRt.On)
					{
						num5 = num4;
						chessStarTrace13 = chessStarTrace12;
						chessStarTrace14 = chessStarTrace9;
						num = 15;
						continue;
					}
					goto IL_02c5;
				case 13:
					chessStarTrace2 = chessStarTrace3;
					chessStarTrace4.ChessID = num2;
					chessStarTrace5 = chessStarTrace2;
					vector2_Int = position;
					if (TraceRt.On)
					{
						vector2_Int2 = vector2_Int;
						chessStarTrace6 = chessStarTrace5;
						chessStarTrace7 = chessStarTrace2;
						num = 8;
						continue;
					}
					goto IL_0281;
				case 12:
					{
						list.Add(chessStarTrace);
						return;
					}
					IL_02a3:
					num3 = num6;
					chessStarTrace11 = chessStarTrace15;
					chessStarTrace10 = chessStarTrace16;
					num = 11;
					continue;
					IL_02c5:
					num5 = num4;
					chessStarTrace13 = chessStarTrace12;
					chessStarTrace14 = chessStarTrace9;
					num = 7;
					continue;
					IL_0281:
					vector2_Int2 = vector2_Int;
					chessStarTrace6 = chessStarTrace5;
					chessStarTrace7 = chessStarTrace2;
					num = 6;
					continue;
					IL_0261:
					num2 = num7;
					chessStarTrace4 = chessStarTrace18;
					chessStarTrace3 = chessStarTrace17;
					num = 13;
					continue;
					IL_0329:
					chessStarTrace = chessStarTrace8;
					list = list2;
					num = 12;
					continue;
					IL_02e7:
					num9 = num8;
					chessStarTrace21 = chessStarTrace20;
					chessStarTrace22 = chessStarTrace19;
					num = 0;
					continue;
					IL_0309:
					chessStarTrace24 = chessStarTrace23;
					num11 = num10;
					dictionary2 = dictionary;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E4((418507347), ((int)ExprUtility.Xor((entityId), (entityId >> 32))), (chessId), (baseStar), (maxStar));
			goto IL_0233;
		}

		public void SetFinalStar(long entityId, int finalStar)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			ChessStarTrace chessStarTrace = default;
			int num2 = default;
			while (true)
			{
				ChessStarTrace chessStarTrace2;
				int num3;
				switch (num)
				{
				case 2:
					chessStarTrace2 = chessStarTrace;
					num3 = TraceRt.WI((num2), (289073481));
					goto IL_0092;
				case 1:
					chessStarTrace2 = cardsByEntityId[entityId];
					num3 = finalStar;
					if (TraceRt.On)
					{
						num2 = num3;
						chessStarTrace = chessStarTrace2;
						num = 2;
						continue;
					}
					goto IL_0092;
				case 3:
					{
						chessStarTrace.FinalStar = num2;
						return;
					}
					IL_0092:
					num2 = num3;
					chessStarTrace = chessStarTrace2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E2((429145416), ((int)(entityId ^ (entityId >> 32))), (finalStar));
			goto IL_0029;
		}

		public SourceScope BeginSource(StarSourceKind kind, int sourceId, Vector2_Int position = default(Vector2_Int))
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return new SourceScope(this, kind, sourceId, position);
			}
			TraceRt.E1((311810227), (sourceId));
			goto IL_0033;
		}

		public void RecordDelta(long entityId, int delta)
		{
			int num;
			if (TraceRt.On)
			{
				num = 18;
				goto IL_000c;
			}
			goto IL_0103;
			IL_0103:
			num = 3;
			goto IL_000c;
			IL_000c:
			StarSourceContribution starSourceContribution8 = default;
			int num5 = default;
			StarSourceContribution starSourceContribution7 = default;
			List<StarSourceContribution> list7 = default;
			int num8 = default;
			List<StarSourceContribution> list5 = default;
			StarSourceContribution starSourceContribution10 = default;
			StarSourceContribution starSourceContribution12 = default;
			Vector2_Int vector2_Int2 = default;
			int num3 = default;
			StarSourceContribution starSourceContribution5 = default;
			StarSourceContribution starSourceContribution3 = default;
			List<StarSourceContribution> list3 = default;
			List<StarSourceContribution> sources = default;
			(StarSourceKind, int, Vector2_Int) value = default;
			int num9 = default;
			StarSourceContribution starSourceContribution15 = default;
			StarSourceContribution starSourceContribution14 = default;
			List<StarSourceContribution> list9 = default;
			List<StarSourceContribution> list = default;
			StarSourceContribution starSourceContribution = default;
			int num7 = default;
			List<StarSourceContribution> list10 = default;
			StarSourceContribution starSourceContribution18 = default;
			StarSourceContribution starSourceContribution17 = default;
			int num11 = default;
			while (true)
			{
				List<StarSourceContribution> list6;
				int num6;
				StarSourceContribution starSourceContribution6;
				int num4;
				List<StarSourceContribution> list2;
				StarSourceContribution starSourceContribution2;
				StarSourceContribution starSourceContribution4;
				int num2;
				List<StarSourceContribution> list4;
				StarSourceContribution starSourceContribution9;
				StarSourceContribution starSourceContribution11;
				Vector2_Int vector2_Int;
				List<StarSourceContribution> list12;
				StarSourceContribution starSourceContribution20;
				StarSourceContribution starSourceContribution21;
				int num12;
				List<StarSourceContribution> list11;
				StarSourceContribution starSourceContribution19;
				List<StarSourceContribution> list8;
				StarSourceContribution starSourceContribution13;
				StarSourceContribution starSourceContribution16;
				int num10;
				switch (num)
				{
				case 10:
					starSourceContribution8.Delta = num5;
					if (starSourceContribution7.Delta != 0)
					{
						return;
					}
					num = 14;
					continue;
				case 16:
					if (!currentSource.HasValue)
					{
						return;
					}
					num = 19;
					continue;
				case 2:
					list6 = list7;
					num6 = num8;
					TraceRt.WS((ExprUtility.Xor((1743382288), (2080761383))));
					goto IL_03f4;
				case 12:
					starSourceContribution6 = starSourceContribution8;
					num4 = TraceRt.WI((num5), (489897238));
					goto IL_03d4;
				case 3:
					if (delta == 0)
					{
						return;
					}
					num = 16;
					continue;
				case 4:
					list2 = list5;
					starSourceContribution2 = starSourceContribution10;
					starSourceContribution12.SourcePosition = vector2_Int2;
					starSourceContribution4 = starSourceContribution2;
					num2 = delta;
					if (TraceRt.On)
					{
						num3 = num2;
						starSourceContribution5 = starSourceContribution4;
						starSourceContribution3 = starSourceContribution2;
						list3 = list2;
						num = 6;
						continue;
					}
					goto IL_0490;
				case 20:
					list4 = list5;
					starSourceContribution9 = starSourceContribution10;
					starSourceContribution11 = starSourceContribution12;
					vector2_Int = vector2_Int2;
					TraceRt.WS((55480882));
					goto IL_0468;
				case 11:
					list12 = sources;
					starSourceContribution20 = new StarSourceContribution();
					starSourceContribution21 = starSourceContribution20;
					num12 = (int)value.Item1;
					if (TraceRt.On)
					{
						num9 = num12;
						starSourceContribution15 = starSourceContribution21;
						starSourceContribution14 = starSourceContribution20;
						list9 = list12;
						num = 17;
						continue;
					}
					goto IL_0418;
				case 17:
					list12 = list9;
					starSourceContribution20 = starSourceContribution14;
					starSourceContribution21 = starSourceContribution15;
					num12 = TraceRt.WI((num9), (ExprUtility.Add((-618769323), (937287917))));
					goto IL_0418;
				case 0:
					list11 = list;
					starSourceContribution19 = starSourceContribution;
					TraceRt.WS((176733336));
					goto IL_04b4;
				case 23:
					if ((starSourceContribution7.SourcePosition) == (value.Item3))
					{
						num = 5;
						continue;
					}
					goto IL_0379;
				case 22:
					list7.RemoveAt(num8);
					return;
				case 19:
					value = currentSource.Value;
					sources = cardsByEntityId[entityId].Sources;
					num7 = 0;
					goto IL_027f;
				case 21:
					list11 = list3;
					starSourceContribution19 = starSourceContribution3;
					starSourceContribution5.Delta = num3;
					if (TraceRt.On)
					{
						starSourceContribution = starSourceContribution19;
						list = list11;
						num = 0;
						continue;
					}
					goto IL_04b4;
				case 24:
					list4 = list10;
					starSourceContribution9 = starSourceContribution18;
					starSourceContribution17.SourceID = num11;
					starSourceContribution11 = starSourceContribution9;
					vector2_Int = value.Item3;
					if (TraceRt.On)
					{
						vector2_Int2 = vector2_Int;
						starSourceContribution12 = starSourceContribution11;
						starSourceContribution10 = starSourceContribution9;
						list5 = list4;
						num = 20;
						continue;
					}
					goto IL_0468;
				case 15:
					if (starSourceContribution7.SourceID == value.Item2)
					{
						num = 23;
						continue;
					}
					goto IL_0379;
				case 7:
					num7 += 1;
					goto IL_027f;
				case 13:
					starSourceContribution7 = sources[num7];
					if (starSourceContribution7.Kind == value.Item1)
					{
						num = 15;
						continue;
					}
					goto IL_0379;
				case 8:
					num = ((num7 < sources.Count) ? 13 : 11);
					continue;
				case 9:
					list8 = list10;
					starSourceContribution13 = starSourceContribution18;
					starSourceContribution16 = starSourceContribution17;
					num10 = TraceRt.WI((num11), (534023304));
					goto IL_0440;
				case 25:
					list8 = list9;
					starSourceContribution13 = starSourceContribution14;
					starSourceContribution15.Kind = (StarSourceKind)num9;
					starSourceContribution16 = starSourceContribution13;
					num10 = value.Item2;
					if (TraceRt.On)
					{
						num11 = num10;
						starSourceContribution17 = starSourceContribution16;
						starSourceContribution18 = starSourceContribution13;
						list10 = list8;
						num = 9;
						continue;
					}
					goto IL_0440;
				case 14:
					list6 = sources;
					num6 = num7;
					if (TraceRt.On)
					{
						num8 = num6;
						list7 = list6;
						num = 2;
						continue;
					}
					goto IL_03f4;
				case 5:
					starSourceContribution6 = starSourceContribution7;
					num4 = starSourceContribution6.Delta + delta;
					if (TraceRt.On)
					{
						num5 = num4;
						starSourceContribution8 = starSourceContribution6;
						num = 12;
						continue;
					}
					goto IL_03d4;
				case 6:
					list2 = list3;
					starSourceContribution2 = starSourceContribution3;
					starSourceContribution4 = starSourceContribution5;
					num2 = TraceRt.WI((num3), (85357196));
					goto IL_0490;
				case 1:
					{
						list.Add(starSourceContribution);
						return;
					}
					IL_0468:
					vector2_Int2 = vector2_Int;
					starSourceContribution12 = starSourceContribution11;
					starSourceContribution10 = starSourceContribution9;
					list5 = list4;
					num = 4;
					continue;
					IL_0440:
					num11 = num10;
					starSourceContribution17 = starSourceContribution16;
					starSourceContribution18 = starSourceContribution13;
					list10 = list8;
					num = 24;
					continue;
					IL_0490:
					num3 = num2;
					starSourceContribution5 = starSourceContribution4;
					starSourceContribution3 = starSourceContribution2;
					list3 = list2;
					num = 21;
					continue;
					IL_03d4:
					num5 = num4;
					starSourceContribution8 = starSourceContribution6;
					num = 10;
					continue;
					IL_027f:
					num = 8;
					continue;
					IL_0379:
					num = 7;
					continue;
					IL_04b4:
					starSourceContribution = starSourceContribution19;
					list = list11;
					num = 1;
					continue;
					IL_03f4:
					num8 = num6;
					list7 = list6;
					num = 22;
					continue;
					IL_0418:
					num9 = num12;
					starSourceContribution15 = starSourceContribution21;
					starSourceContribution14 = starSourceContribution20;
					list9 = list12;
					num = 25;
					continue;
				}
				break;
			}
			TraceRt.E2((52732795), ((int)ExprUtility.Xor((entityId), (entityId >> 32))), (delta));
			goto IL_0103;
		}
	}
}
