namespace VGame.UniScript.Impl
{
	public class GS_ListenTokenHandler : AFlowNodeHandler<GS_ListenToken>
	{
		public override void RegisterPorts(GS_ListenToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			GS_ListenToken gS_ListenToken = default;
			while (true)
			{
				GS_ListenToken gS_ListenToken2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_ListenToken2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ListenToken = gS_ListenToken2;
						num = 3;
						continue;
					}
					goto IL_0088;
				case 3:
					gS_ListenToken2 = gS_ListenToken;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (212561132));
					goto IL_0088;
				case 2:
					{
						gS_ListenToken.output = flowOutput;
						return;
					}
					IL_0088:
					flowOutput = flowOutput2;
					gS_ListenToken = gS_ListenToken2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((212865986));
			goto IL_0076;
		}

		public override void OnPostGraphStarted(GS_ListenToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0096;
			IL_0096:
			num = 1;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnTokenCommon)), (((byte)(0))) != 0);
					return;
				case 1:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 4;
					}
					else
					{
						buffGraph = obj3;
						num = 0;
					}
					continue;
				}
				case 4:
					obj2 = null;
					goto IL_00de;
				case 0:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_00de;
				case 3:
					{
						entity = (Entity)obj;
						if (entity != null)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_00de:
					obj = obj2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((199896485));
			goto IL_0096;
		}

		public override void OnGraphStoped(GS_ListenToken self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005e;
			IL_005e:
			num = 1;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			object obj2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					entity = (Entity)obj2;
					if (entity != null)
					{
						num = 5;
						continue;
					}
					return;
				case 1:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 3;
					}
					else
					{
						buffGraph = obj3;
						num = 2;
					}
					continue;
				}
				case 3:
					obj = null;
					goto IL_00d9;
				case 5:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_TokenCommon>)(new Action<Evt_TokenCommon>(self.OnTokenCommon)));
					return;
				case 2:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_00d9;
					}
					IL_00d9:
					obj2 = obj;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-930302138), (-936605221))));
			goto IL_005e;
		}
	}
}
