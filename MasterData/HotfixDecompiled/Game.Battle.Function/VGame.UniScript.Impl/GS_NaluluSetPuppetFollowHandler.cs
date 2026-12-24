namespace VGame.UniScript.Impl
{
	public class GS_NaluluSetPuppetFollowHandler : AFlowNodeHandler<GS_NaluluSetPuppetFollow>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_NaluluSetPuppetFollowHandler <>4__this;

			public GS_NaluluSetPuppetFollow self;

			internal void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((GS_NaluluSetPuppetFollowHandler)(<>4__this)).Exec((flow), (GS_NaluluSetPuppetFollow)(self));
					return;
				}
				TraceRt.E0((108606862));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_NaluluSetPuppetFollow self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0097;
			IL_0097:
			num = 5;
			goto IL_000b;
			IL_000b:
			GS_NaluluSetPuppetFollow gS_NaluluSetPuppetFollow3 = default;
			ValueInput<EPuppetFollowMode> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput = default;
			GS_NaluluSetPuppetFollow gS_NaluluSetPuppetFollow = default;
			while (true)
			{
				GS_NaluluSetPuppetFollow gS_NaluluSetPuppetFollow4;
				FlowOutput flowOutput2;
				GS_NaluluSetPuppetFollow gS_NaluluSetPuppetFollow2;
				ValueInput<EPuppetFollowMode> valueInput;
				switch (num)
				{
				case 0:
					gS_NaluluSetPuppetFollow3.followMode = valueInput2;
					gS_NaluluSetPuppetFollow4 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_NaluluSetPuppetFollow = gS_NaluluSetPuppetFollow4;
						num = 4;
						continue;
					}
					goto IL_013d;
				case 4:
					gS_NaluluSetPuppetFollow4 = gS_NaluluSetPuppetFollow;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Xor((-1715573449), (-1876046493))));
					goto IL_013d;
				case 2:
					gS_NaluluSetPuppetFollow2 = gS_NaluluSetPuppetFollow3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (0x360D1EF1 ^ 660339087));
					goto IL_0121;
				case 5:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					gS_NaluluSetPuppetFollow2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<EPuppetFollowMode>((string)("跟随"), (string)("跟随"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_NaluluSetPuppetFollow3 = gS_NaluluSetPuppetFollow2;
						num = 2;
						continue;
					}
					goto IL_0121;
				case 3:
					{
						gS_NaluluSetPuppetFollow.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_013d:
					flowOutput = flowOutput2;
					gS_NaluluSetPuppetFollow = gS_NaluluSetPuppetFollow4;
					num = 3;
					continue;
					IL_0121:
					valueInput2 = valueInput;
					gS_NaluluSetPuppetFollow3 = gS_NaluluSetPuppetFollow2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((309302502));
			goto IL_0097;
		}

		private void Exec(Flow flow, GS_NaluluSetPuppetFollow self)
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
					unit = ((Node)(self)).GraphAgent<Unit>();
					if (unit != null)
					{
						goto IL_0024;
					}
					return;
				case 2:
					((PuppetOwnerComponent)(((Entity)(unit)).GetComponent<PuppetOwnerComponent>())).SetPuppetFollowState((string)("Def"), (EPuppetFollowMode)((int)((ValueInput<EPuppetFollowMode>)(self.followMode)).value));
					((FlowOutput)(self.output)).Call((flow));
					return;
				}
				break;
				IL_0024:
				num = 2;
			}
			TraceRt.E0((499146654));
			goto IL_001c;
		}
	}
}
