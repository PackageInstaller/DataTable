namespace VGame.UniScript.Impl
{
	public class GS_CountAPConsumedHandler : AFlowNodeHandler<GS_CountAPConsumed>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_CountAPConsumed self;

			public GS_CountAPConsumedHandler <>4__this;

			internal FP <RegisterPorts>b__0()
			{
				return self.tempAp;
			}

			internal void <RegisterPorts>b__1(Flow f)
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
				switch (num)
				{
				case 1:
					((GS_CountAPConsumedHandler)(<>4__this)).OnReStart((GS_CountAPConsumed)(self));
					return;
				}
				TraceRt.E0((368355065));
				goto IL_0029;
			}

			internal void <RegisterPorts>b__2(Flow f)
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
					((GS_CountAPConsumedHandler)(<>4__this)).OnStop((GS_CountAPConsumed)(self));
					return;
				}
				TraceRt.E0((236986591));
				goto IL_0031;
			}
		}

		public override void RegisterPorts(GS_CountAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00c0;
			IL_00c0:
			num = 4;
			goto IL_000b;
			IL_000b:
			GS_CountAPConsumed gS_CountAPConsumed = default;
			FlowOutput flowOutput = default;
			GS_CountAPConsumed gS_CountAPConsumed4 = default;
			ValueInput<bool> valueInput3 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<bool> valueInput = default;
			GS_CountAPConsumed gS_CountAPConsumed2 = default;
			while (true)
			{
				GS_CountAPConsumed gS_CountAPConsumed6;
				FlowOutput flowOutput2;
				GS_CountAPConsumed gS_CountAPConsumed3;
				ValueInput<bool> valueInput2;
				GS_CountAPConsumed gS_CountAPConsumed5;
				ValueInput<bool> valueInput4;
				switch (num)
				{
				case 3:
					gS_CountAPConsumed6 = gS_CountAPConsumed;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (1214090223 ^ 0x59892D83));
					goto IL_01b4;
				case 1:
					gS_CountAPConsumed3 = gS_CountAPConsumed4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (328848397));
					goto IL_0196;
				case 2:
					gS_CountAPConsumed4.listenEnemy = valueInput3;
					gS_CountAPConsumed6 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_CountAPConsumed = gS_CountAPConsumed6;
						num = 3;
						continue;
					}
					goto IL_01b4;
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					obj.<>4__this = this;
					gS_CountAPConsumed5 = obj.self;
					valueInput4 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("后排可触发"), (string)("后排可触发"));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_CountAPConsumed2 = gS_CountAPConsumed5;
						num = 0;
						continue;
					}
					goto IL_017a;
				case 0:
					gS_CountAPConsumed5 = gS_CountAPConsumed2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (ExprUtility.Multiply((-1215500027), (-1788321302))));
					goto IL_017a;
				case 7:
					gS_CountAPConsumed2.backTrigger = valueInput;
					gS_CountAPConsumed3 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("监听对方消耗"), (string)("监听对方消耗"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_CountAPConsumed4 = gS_CountAPConsumed3;
						num = 1;
						continue;
					}
					goto IL_0196;
				case 6:
					{
						gS_CountAPConsumed.exec = flowOutput;
						((FlowNode)(obj.self)).AddValueOutput((string)("Ap消耗值"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("ReStart"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Stop"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_0196:
					valueInput3 = valueInput2;
					gS_CountAPConsumed4 = gS_CountAPConsumed3;
					num = 2;
					continue;
					IL_017a:
					valueInput = valueInput4;
					gS_CountAPConsumed2 = gS_CountAPConsumed5;
					num = 7;
					continue;
					IL_01b4:
					flowOutput = flowOutput2;
					gS_CountAPConsumed = gS_CountAPConsumed6;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((156037922));
			goto IL_00c0;
		}

		private void OnReStart(GS_CountAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			num = 0;
			goto IL_0008;
			IL_0008:
			GS_CountAPConsumed gS_CountAPConsumed = default;
			FP fP = default;
			while (true)
			{
				GS_CountAPConsumed gS_CountAPConsumed2;
				FP fP2;
				switch (num)
				{
				case 2:
					gS_CountAPConsumed2 = gS_CountAPConsumed;
					fP2 = __TraceHelpers.W_FP((fP), (186942687));
					goto IL_007d;
				case 0:
					gS_CountAPConsumed2 = self;
					fP2 = FP.Zero;
					if (TraceRt.On)
					{
						fP = fP2;
						gS_CountAPConsumed = gS_CountAPConsumed2;
						num = 2;
						continue;
					}
					goto IL_007d;
				case 1:
					{
						gS_CountAPConsumed.tempAp = fP;
						GS_CountAPConsumedHandler.RegisterSelfEvent((GS_CountAPConsumed)(self));
						GS_CountAPConsumedHandler.RegisterEnemyEvent((GS_CountAPConsumed)(self));
						return;
					}
					IL_007d:
					fP = fP2;
					gS_CountAPConsumed = gS_CountAPConsumed2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((166905667));
			goto IL_0052;
		}

		private void OnStop(GS_CountAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005a;
			IL_005a:
			num = 2;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			GS_CountAPConsumed gS_CountAPConsumed = default;
			while (true)
			{
				GS_CountAPConsumed gS_CountAPConsumed2;
				FP fP2;
				switch (num)
				{
				case 2:
					gS_CountAPConsumed2 = self;
					fP2 = FP.Zero;
					if (TraceRt.On)
					{
						fP = fP2;
						gS_CountAPConsumed = gS_CountAPConsumed2;
						num = 1;
						continue;
					}
					goto IL_0083;
				case 1:
					gS_CountAPConsumed2 = gS_CountAPConsumed;
					fP2 = __TraceHelpers.W_FP((fP), (280013743));
					goto IL_0083;
				case 3:
					{
						gS_CountAPConsumed.tempAp = fP;
						GS_CountAPConsumedHandler.UnRegisterSelfEvent((GS_CountAPConsumed)(self));
						GS_CountAPConsumedHandler.UnRegisterEnemyEvent((GS_CountAPConsumed)(self));
						return;
					}
					IL_0083:
					fP = fP2;
					gS_CountAPConsumed = gS_CountAPConsumed2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((476867936));
			goto IL_005a;
		}

		public override void OnPostGraphStarted(GS_CountAPConsumed self)
		{
		}

		public override void OnGraphStoped(GS_CountAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				GS_CountAPConsumedHandler.UnRegisterSelfEvent((GS_CountAPConsumed)(self));
				GS_CountAPConsumedHandler.UnRegisterEnemyEvent((GS_CountAPConsumed)(self));
				return;
			}
			TraceRt.E0((132597781));
			goto IL_002f;
		}

		private static void RegisterSelfEvent(GS_CountAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0050;
			IL_0050:
			num = 1;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					VGame.Battle.Model.BuffGraph obj5 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj5 == null)
					{
						buffGraph = obj5;
						num = 4;
					}
					else
					{
						buffGraph = obj5;
						num = 6;
					}
					continue;
				}
				case 4:
					obj2 = null;
					goto IL_00a8;
				case 3:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 0;
					}
					else
					{
						obj = obj3;
						num = 5;
					}
					continue;
				}
				case 6:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_00a8;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(obj)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_00a8:
					obj4 = obj2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((422011872));
			goto IL_0050;
		}

		private static void UnRegisterSelfEvent(GS_CountAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_004f;
			IL_004f:
			num = 6;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
				{
					VGame.Battle.Model.BuffGraph obj5 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj5 == null)
					{
						buffGraph = obj5;
						num = 4;
					}
					else
					{
						buffGraph = obj5;
						num = 2;
					}
					continue;
				}
				case 2:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_00a5;
				case 0:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 1;
					}
					else
					{
						obj = obj3;
						num = 3;
					}
					continue;
				}
				case 4:
					obj2 = null;
					goto IL_00a5;
				case 1:
					return;
				case 3:
					{
						((EventDispatcherComponent)(((Entity)(obj)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfEvent)));
						return;
					}
					IL_00a5:
					obj4 = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((307488019));
			goto IL_004f;
		}

		private static void RegisterEnemyEvent(GS_CountAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0043;
			IL_0043:
			num = 4;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					return;
				case 1:
					obj2 = null;
					goto IL_00a5;
				case 4:
				{
					VGame.Battle.Model.BuffGraph obj5 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj5 == null)
					{
						buffGraph = obj5;
						num = 1;
					}
					else
					{
						buffGraph = obj5;
						num = 0;
					}
					continue;
				}
				case 2:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 6;
					}
					else
					{
						obj = obj3;
						num = 5;
					}
					continue;
				}
				case 0:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_00a5;
				case 5:
					{
						((EventDispatcherComponent)(((Entity)(obj)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyEvent)), (((byte)(0))) != 0);
						return;
					}
					IL_00a5:
					obj4 = obj2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((257738412));
			goto IL_0043;
		}

		private static void UnRegisterEnemyEvent(GS_CountAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0088;
			IL_0088:
			num = 6;
			goto IL_0008;
			IL_0008:
			object obj3 = default;
			object obj = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 4:
				{
					object obj5 = obj3;
					if (obj5 == null)
					{
						obj = obj5;
						num = 2;
					}
					else
					{
						obj = obj5;
						num = 0;
					}
					continue;
				}
				case 3:
					obj4 = buffGraph.buff.ownerSkill;
					goto IL_00ae;
				case 1:
					obj4 = null;
					goto IL_00ae;
				case 6:
				{
					VGame.Battle.Model.BuffGraph obj2 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj2 == null)
					{
						buffGraph = obj2;
						num = 1;
					}
					else
					{
						buffGraph = obj2;
						num = 3;
					}
					continue;
				}
				case 2:
					return;
				case 0:
					{
						((EventDispatcherComponent)(((Entity)(obj)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyEvent)));
						return;
					}
					IL_00ae:
					obj3 = obj4;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((1943439874 ^ 0x74C154FB));
			goto IL_0088;
		}
	}
}
