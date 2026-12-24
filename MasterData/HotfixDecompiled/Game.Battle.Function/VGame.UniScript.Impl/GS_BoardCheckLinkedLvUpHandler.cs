namespace VGame.UniScript.Impl
{
	public class GS_BoardCheckLinkedLvUpHandler : AFlowNodeHandler<GS_BoardCheckLinkedLvUp>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_BoardCheckLinkedLvUpHandler <>4__this;

			public GS_BoardCheckLinkedLvUp self;

			internal bool <RegisterPorts>b__0()
			{
				return <>4__this._lvUp;
			}

			internal int <RegisterPorts>b__1()
			{
				return <>4__this._upCnt;
			}

			internal void <RegisterPorts>b__2(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((GS_BoardCheckLinkedLvUpHandler)(<>4__this)).Exec((flow), (GS_BoardCheckLinkedLvUp)(self));
					return;
				}
				TraceRt.E0((406942387));
				goto IL_0031;
			}
		}

		private bool _lvUp;

		private int _upCnt;

		public override void RegisterPorts(GS_BoardCheckLinkedLvUp self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_013b;
			IL_013b:
			num = 6;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput2 = default;
			GS_BoardCheckLinkedLvUp gS_BoardCheckLinkedLvUp5 = default;
			GS_BoardCheckLinkedLvUp gS_BoardCheckLinkedLvUp = default;
			ValueOutput<int> valueOutput = default;
			GS_BoardCheckLinkedLvUp gS_BoardCheckLinkedLvUp3 = default;
			ValueOutput<bool> valueOutput3 = default;
			while (true)
			{
				GS_BoardCheckLinkedLvUp gS_BoardCheckLinkedLvUp4;
				FlowOutput flowOutput;
				GS_BoardCheckLinkedLvUp gS_BoardCheckLinkedLvUp6;
				ValueOutput<int> valueOutput4;
				GS_BoardCheckLinkedLvUp gS_BoardCheckLinkedLvUp2;
				ValueOutput<bool> valueOutput2;
				switch (num)
				{
				case 6:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_BoardCheckLinkedLvUp4 = obj.self;
					flowOutput = ((FlowNode)(obj.self)).AddFlowOutput((string)("Done"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						gS_BoardCheckLinkedLvUp5 = gS_BoardCheckLinkedLvUp4;
						num = 3;
						continue;
					}
					goto IL_017d;
				case 7:
					gS_BoardCheckLinkedLvUp6 = gS_BoardCheckLinkedLvUp;
					valueOutput4 = valueOutput;
					TraceRt.WO((valueOutput4), (400246393));
					goto IL_01b7;
				case 0:
					gS_BoardCheckLinkedLvUp3.lvUp = valueOutput3;
					gS_BoardCheckLinkedLvUp6 = obj.self;
					valueOutput4 = ((FlowNode)(obj.self)).AddValueOutput((string)("UpCnt"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput = valueOutput4;
						gS_BoardCheckLinkedLvUp = gS_BoardCheckLinkedLvUp6;
						num = 7;
						continue;
					}
					goto IL_01b7;
				case 1:
					gS_BoardCheckLinkedLvUp5.done = flowOutput2;
					gS_BoardCheckLinkedLvUp2 = obj.self;
					valueOutput2 = ((FlowNode)(obj.self)).AddValueOutput((string)("LvUp"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput3 = valueOutput2;
						gS_BoardCheckLinkedLvUp3 = gS_BoardCheckLinkedLvUp2;
						num = 4;
						continue;
					}
					goto IL_0199;
				case 3:
					gS_BoardCheckLinkedLvUp4 = gS_BoardCheckLinkedLvUp5;
					flowOutput = flowOutput2;
					TraceRt.WO((flowOutput), (436360060));
					goto IL_017d;
				case 4:
					gS_BoardCheckLinkedLvUp2 = gS_BoardCheckLinkedLvUp3;
					valueOutput2 = valueOutput3;
					TraceRt.WO((valueOutput2), (105371801));
					goto IL_0199;
				case 5:
					{
						gS_BoardCheckLinkedLvUp.upCnt = valueOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_0199:
					valueOutput3 = valueOutput2;
					gS_BoardCheckLinkedLvUp3 = gS_BoardCheckLinkedLvUp2;
					num = 0;
					continue;
					IL_017d:
					flowOutput2 = flowOutput;
					gS_BoardCheckLinkedLvUp5 = gS_BoardCheckLinkedLvUp4;
					num = 1;
					continue;
					IL_01b7:
					valueOutput = valueOutput4;
					gS_BoardCheckLinkedLvUp = gS_BoardCheckLinkedLvUp6;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((249988304));
			goto IL_013b;
		}

		private void Exec(Flow flow, GS_BoardCheckLinkedLvUp self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00a5;
			IL_00a5:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num9 = default;
			GS_BoardCheckLinkedLvUpHandler gS_BoardCheckLinkedLvUpHandler6 = default;
			int num11 = default;
			GS_BoardCheckLinkedLvUpHandler gS_BoardCheckLinkedLvUpHandler8 = default;
			DetailChess detailChess = default;
			GS_BoardCheckLinkedLvUpHandler gS_BoardCheckLinkedLvUpHandler4 = default;
			int num5 = default;
			int num3 = default;
			GS_BoardCheckLinkedLvUpHandler gS_BoardCheckLinkedLvUpHandler2 = default;
			DetailChess detailChess3 = default;
			List<EChessTag> list2 = default;
			List<EChessTag> list4 = default;
			int num7 = default;
			DetailChess current = default;
			while (true)
			{
				GS_BoardCheckLinkedLvUpHandler gS_BoardCheckLinkedLvUpHandler5;
				int num8;
				GS_BoardCheckLinkedLvUpHandler gS_BoardCheckLinkedLvUpHandler7;
				int num10;
				switch (num)
				{
				case 7:
					gS_BoardCheckLinkedLvUpHandler5 = this;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num9 = num8;
						gS_BoardCheckLinkedLvUpHandler6 = gS_BoardCheckLinkedLvUpHandler5;
						num = 4;
						continue;
					}
					goto IL_0154;
				case 0:
					Log.Error((string)("GS_BoardCheckLinkedLvUp: Owner is not DetailChess!"));
					((FlowOutput)(self.done)).Call((flow));
					return;
				case 4:
					gS_BoardCheckLinkedLvUpHandler5 = gS_BoardCheckLinkedLvUpHandler6;
					num8 = TraceRt.WI((num9), (42593267));
					goto IL_0154;
				case 2:
					gS_BoardCheckLinkedLvUpHandler6._lvUp = (byte)num9 != 0;
					gS_BoardCheckLinkedLvUpHandler7 = this;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num11 = num10;
						gS_BoardCheckLinkedLvUpHandler8 = gS_BoardCheckLinkedLvUpHandler7;
						num = 5;
						continue;
					}
					goto IL_0172;
				case 3:
					gS_BoardCheckLinkedLvUpHandler8._upCnt = num11;
					detailChess = ((Node)(self)).GraphAgent<DetailChess>();
					num = ((detailChess == null) ? 0 : 1);
					continue;
				case 5:
					gS_BoardCheckLinkedLvUpHandler7 = gS_BoardCheckLinkedLvUpHandler8;
					num10 = TraceRt.WI((num11), (42822784));
					goto IL_0172;
				case 1:
					{
						((Entity)(detailChess)).GetParent<DetailBoard>();
						List<DetailChess>.Enumerator enumerator = new List<DetailChess>().GetEnumerator();
						try
						{
							while (true)
							{
								IL_02f9:
								num = 9;
								while (true)
								{
									GS_BoardCheckLinkedLvUpHandler gS_BoardCheckLinkedLvUpHandler;
									int num2;
									DetailChess detailChess2;
									List<EChessTag> list;
									List<EChessTag> list3;
									int num6;
									GS_BoardCheckLinkedLvUpHandler gS_BoardCheckLinkedLvUpHandler3;
									int num4;
									switch (num)
									{
									case 8:
										gS_BoardCheckLinkedLvUpHandler4._lvUp = (byte)num5 != 0;
										gS_BoardCheckLinkedLvUpHandler = this;
										num2 = _upCnt + (1);
										if (TraceRt.On)
										{
											num3 = num2;
											gS_BoardCheckLinkedLvUpHandler2 = gS_BoardCheckLinkedLvUpHandler;
											num = 5;
											continue;
										}
										goto IL_0357;
									case 3:
									{
										DetailChess detailChess4 = detailChess3;
										List<EChessTag> list5 = list2;
										list4.Add((EChessTag)num7);
										if (((DetailChess)(detailChess4)).HasAllTag((List<EChessTag>)(list5)))
										{
											num = 1;
											continue;
										}
										break;
									}
									case 9:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01a3;
										}
										num = 6;
										continue;
									case 7:
										detailChess2 = current;
										list = new List<EChessTag>();
										list3 = list;
										num6 = 1;
										if (TraceRt.On)
										{
											num7 = num6;
											list4 = list3;
											list2 = list;
											detailChess3 = detailChess2;
											num = 0;
											continue;
										}
										goto IL_0317;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 7;
											continue;
										}
										break;
									case 2:
										gS_BoardCheckLinkedLvUpHandler3 = gS_BoardCheckLinkedLvUpHandler4;
										num4 = TraceRt.WI((num5), (1779757));
										goto IL_0339;
									case 4:
										gS_BoardCheckLinkedLvUpHandler2._upCnt = num3;
										break;
									case 0:
										detailChess2 = detailChess3;
										list = list2;
										list3 = list4;
										num6 = num7;
										TraceRt.WS((526985755));
										goto IL_0317;
									case 1:
										gS_BoardCheckLinkedLvUpHandler3 = this;
										num4 = 1;
										if (TraceRt.On)
										{
											num5 = num4;
											gS_BoardCheckLinkedLvUpHandler4 = gS_BoardCheckLinkedLvUpHandler3;
											num = 2;
											continue;
										}
										goto IL_0339;
									case 5:
										{
											gS_BoardCheckLinkedLvUpHandler = gS_BoardCheckLinkedLvUpHandler2;
											num2 = TraceRt.WI((num3), (41048251));
											goto IL_0357;
										}
										IL_0339:
										num5 = num4;
										gS_BoardCheckLinkedLvUpHandler4 = gS_BoardCheckLinkedLvUpHandler3;
										num = 8;
										continue;
										IL_0357:
										num3 = num2;
										gS_BoardCheckLinkedLvUpHandler2 = gS_BoardCheckLinkedLvUpHandler;
										num = 4;
										continue;
										IL_0317:
										num7 = num6;
										list4 = list3;
										list2 = list;
										detailChess3 = detailChess2;
										num = 3;
										continue;
									}
									goto IL_02f9;
									continue;
									end_IL_01a3:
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
					IL_0154:
					num9 = num8;
					gS_BoardCheckLinkedLvUpHandler6 = gS_BoardCheckLinkedLvUpHandler5;
					num = 2;
					continue;
					IL_0172:
					num11 = num10;
					gS_BoardCheckLinkedLvUpHandler8 = gS_BoardCheckLinkedLvUpHandler7;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((20394795), (25367325))));
			goto IL_00a5;
		}
	}
}
