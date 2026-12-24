namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(DetailChess))]
	public class GS_BoardGetLinkedInfoHandler : AFlowNodeHandler<GS_BoardGetLinkedInfo>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_BoardGetLinkedInfoHandler <>4__this;

			public GS_BoardGetLinkedInfo self;

			internal List<int> <RegisterPorts>b__0()
			{
				return <>4__this._relChr;
			}

			internal List<int> <RegisterPorts>b__1()
			{
				return <>4__this._relSkill;
			}

			internal void <RegisterPorts>b__2(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((GS_BoardGetLinkedInfoHandler)(<>4__this)).Exec((flow), (GS_BoardGetLinkedInfo)(self));
					return;
				}
				TraceRt.E0((435477199));
				goto IL_0037;
			}
		}

		private List<int> _relChr = new List<int>();

		private List<int> _relSkill = new List<int>();

		public override void RegisterPorts(GS_BoardGetLinkedInfo self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00cc;
			IL_00cc:
			num = 7;
			goto IL_000b;
			IL_000b:
			GS_BoardGetLinkedInfo gS_BoardGetLinkedInfo4 = default;
			ValueOutput<List<int>> valueOutput3 = default;
			GS_BoardGetLinkedInfo gS_BoardGetLinkedInfo = default;
			ValueOutput<List<int>> valueOutput = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput = default;
			GS_BoardGetLinkedInfo gS_BoardGetLinkedInfo2 = default;
			while (true)
			{
				GS_BoardGetLinkedInfo gS_BoardGetLinkedInfo3;
				ValueOutput<List<int>> valueOutput2;
				GS_BoardGetLinkedInfo gS_BoardGetLinkedInfo5;
				ValueOutput<List<int>> valueOutput4;
				GS_BoardGetLinkedInfo gS_BoardGetLinkedInfo6;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_BoardGetLinkedInfo3 = gS_BoardGetLinkedInfo4;
					valueOutput2 = valueOutput3;
					TraceRt.WO((valueOutput2), (520456084));
					goto IL_019f;
				case 2:
					gS_BoardGetLinkedInfo5 = gS_BoardGetLinkedInfo;
					valueOutput4 = valueOutput;
					TraceRt.WO((valueOutput4), (300357651));
					goto IL_01bd;
				case 7:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_BoardGetLinkedInfo6 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Done"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_BoardGetLinkedInfo2 = gS_BoardGetLinkedInfo6;
						num = 5;
						continue;
					}
					goto IL_0183;
				case 5:
					gS_BoardGetLinkedInfo6 = gS_BoardGetLinkedInfo2;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (83100605));
					goto IL_0183;
				case 6:
					gS_BoardGetLinkedInfo4.chr = valueOutput3;
					gS_BoardGetLinkedInfo5 = obj.self;
					valueOutput4 = ((FlowNode)(obj.self)).AddValueOutput((string)("Skill"), (ValueHandler<List<int>>)(new ValueHandler<List<int>>(obj.<RegisterPorts>b__1)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput = valueOutput4;
						gS_BoardGetLinkedInfo = gS_BoardGetLinkedInfo5;
						num = 2;
						continue;
					}
					goto IL_01bd;
				case 1:
					gS_BoardGetLinkedInfo2.done = flowOutput;
					gS_BoardGetLinkedInfo3 = obj.self;
					valueOutput2 = ((FlowNode)(obj.self)).AddValueOutput((string)("Chr"), (ValueHandler<List<int>>)(new ValueHandler<List<int>>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput3 = valueOutput2;
						gS_BoardGetLinkedInfo4 = gS_BoardGetLinkedInfo3;
						num = 0;
						continue;
					}
					goto IL_019f;
				case 3:
					{
						gS_BoardGetLinkedInfo.skill = valueOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_01bd:
					valueOutput = valueOutput4;
					gS_BoardGetLinkedInfo = gS_BoardGetLinkedInfo5;
					num = 3;
					continue;
					IL_019f:
					valueOutput3 = valueOutput2;
					gS_BoardGetLinkedInfo4 = gS_BoardGetLinkedInfo3;
					num = 6;
					continue;
					IL_0183:
					flowOutput = flowOutput2;
					gS_BoardGetLinkedInfo2 = gS_BoardGetLinkedInfo6;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((465640022));
			goto IL_00cc;
		}

		private void Exec(Flow flow, GS_BoardGetLinkedInfo self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_00da;
			IL_00da:
			num = 6;
			goto IL_000c;
			IL_000c:
			List<int> list8 = default;
			DetailChess detailChess = default;
			List<int> list6 = default;
			List<int> list = default;
			int num3 = default;
			List<int> list3 = default;
			int num5 = default;
			int num2 = default;
			DetailChess current = default;
			while (true)
			{
				List<int> list5;
				List<int> list7;
				switch (num)
				{
				case 5:
					list8.Clear();
					detailChess = ((Node)(self)).GraphAgent<DetailChess>();
					num = ((detailChess != null) ? 0 : 3);
					continue;
				case 7:
					list5 = list6;
					TraceRt.WS((858734212 ^ 0x31AEF32F));
					goto IL_012a;
				case 2:
					list7 = list8;
					TraceRt.WS((94882729));
					goto IL_0146;
				case 3:
					Log.Error((string)("GS_BoardGetLinkedInfo: Owner is not DetailChess!"));
					((FlowOutput)(self.done)).Call((flow));
					return;
				case 4:
					list6.Clear();
					list7 = _relSkill;
					if (TraceRt.On)
					{
						list8 = list7;
						num = 2;
						continue;
					}
					goto IL_0146;
				case 6:
					list5 = _relChr;
					if (TraceRt.On)
					{
						list6 = list5;
						num = 7;
						continue;
					}
					goto IL_012a;
				case 0:
					{
						((Entity)(detailChess)).GetParent<DetailBoard>();
						List<DetailChess>.Enumerator enumerator = new List<DetailChess>().GetEnumerator();
						try
						{
							while (true)
							{
								IL_025d:
								num = 7;
								while (true)
								{
									List<int> list2;
									int num4;
									List<int> list4;
									int num6;
									switch (num)
									{
									case 3:
										list.Add(num3);
										break;
									case 7:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0174;
										}
										num = 4;
										continue;
									case 0:
										list2 = list3;
										num4 = num5;
										TraceRt.WS((435640202));
										goto IL_02c2;
									case 2:
										list2 = _relSkill;
										num4 = num2;
										if (TraceRt.On)
										{
											num5 = num4;
											list3 = list2;
											num = 0;
											continue;
										}
										goto IL_02c2;
									case 5:
										list3.Add(num5);
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 6;
											continue;
										}
										break;
									case 8:
										list4 = list;
										num6 = num3;
										TraceRt.WS((432362965));
										goto IL_02a2;
									case 1:
										list4 = _relChr;
										num6 = num2;
										if (TraceRt.On)
										{
											num3 = num6;
											list = list4;
											num = 8;
											continue;
										}
										goto IL_02a2;
									case 6:
										{
											num2 = ((DetailChess)(current)).ChessID;
											num = ((((DetailChess)(current)).type == (ECellType)(1)) ? 1 : 2);
											continue;
										}
										IL_02c2:
										num5 = num4;
										list3 = list2;
										num = 5;
										continue;
										IL_02a2:
										num3 = num6;
										list = list4;
										num = 3;
										continue;
									}
									goto IL_025d;
									continue;
									end_IL_0174:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						((FlowOutput)(self.done)).Call((flow));
						return;
					}
					IL_012a:
					list6 = list5;
					num = 4;
					continue;
					IL_0146:
					list8 = list7;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((472372564));
			goto IL_00da;
		}
	}
}
