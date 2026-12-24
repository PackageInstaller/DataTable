namespace Game.Base.UniScript.TL
{
	[Name("Action Track", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Action Tracks are generic purpose tracks. Once an Action Clip has been placed, the Action Track will lock to accept only clips of the same category.", "")]
	public abstract class ActionTrack : TimelineTrack
	{
		[fsSerializeAs("bet")]
		[MemoryPackOrder(-23)]
		public bool bEvtTrigger;

		[fsSerializeAs("oo")]
		[MemoryPackOrder(-25)]
		[MemoryPackInclude]
		public bool bOnlyCheckOwner;

		[fsSerializeAs("evt")]
		[MemoryPackOrder(-24)]
		public string evt;

		[fsSerializeAs("bct")]
		[MemoryPackOrder(-26)]
		public bool bConditionTrigger;

		[fsSerializeAs("co")]
		[MemoryPackOrder(-22)]
		public ConditionList _condition;

		private bool bRegisterEvt;

		private void OnCreateConditionList()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 8;
			goto IL_0008;
			IL_0008:
			ActionTrack actionTrack = default;
			ConditionList conditionList = default;
			ActionTrack actionTrack3 = default;
			Type type2 = default;
			ConditionList conditionList3 = default;
			int num3 = default;
			ActionTrack actionTrack4 = default;
			Type type3 = default;
			object obj3 = default;
			Timeline timeline = default;
			while (true)
			{
				ActionTrack actionTrack5;
				ConditionList conditionList4;
				ActionTrack actionTrack2;
				Type type;
				object obj;
				ConditionList conditionList2;
				int num2;
				switch (num)
				{
				case 3:
					actionTrack5 = actionTrack;
					conditionList4 = conditionList;
					TraceRt.WO((conditionList4), (290915517));
					goto IL_0188;
				case 1:
					actionTrack2 = actionTrack3;
					type = type2;
					obj = null;
					goto IL_0168;
				case 2:
					conditionList3.checkMode = (ConditionList.ConditionsCheckMode)num3;
					return;
				case 8:
					if (_condition == null)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					actionTrack5 = actionTrack4;
					conditionList4 = (ConditionList)Task.Create((Type)(type3), (ITaskSystem)(obj3));
					if (TraceRt.On)
					{
						conditionList = conditionList4;
						actionTrack = actionTrack5;
						num = 3;
						continue;
					}
					goto IL_0188;
				case 9:
					conditionList2 = conditionList3;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((-137490993), (1676299508))));
					goto IL_01a6;
				case 4:
				{
					Type typeFromHandle = typeof(ConditionList);
					Timeline obj2 = ((TimelineTrack)(this)).root as Timeline;
					if (obj2 == null)
					{
						timeline = obj2;
						type2 = typeFromHandle;
						actionTrack3 = this;
						num = 1;
					}
					else
					{
						timeline = obj2;
						type2 = typeFromHandle;
						actionTrack3 = this;
						num = 0;
					}
					continue;
				}
				case 0:
					actionTrack2 = actionTrack3;
					type = type2;
					obj = ((Timeline)(timeline)).graph;
					goto IL_0168;
				case 6:
					{
						actionTrack._condition = conditionList;
						conditionList2 = _condition;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							conditionList3 = conditionList2;
							num = 9;
							continue;
						}
						goto IL_01a6;
					}
					IL_0168:
					obj3 = obj;
					type3 = type;
					actionTrack4 = actionTrack2;
					num = 5;
					continue;
					IL_01a6:
					num3 = num2;
					conditionList3 = conditionList2;
					num = 2;
					continue;
					IL_0188:
					conditionList = conditionList4;
					actionTrack = actionTrack5;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((219712832));
			goto IL_0080;
		}

		protected override void OnEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_0421;
			IL_0421:
			num = 17;
			goto IL_000c;
			IL_000c:
			ActionTrack actionTrack2 = default;
			int num3 = default;
			Entity entity = default;
			ActorGroup actorGroup2 = default;
			ConditionList conditionList3 = default;
			IUniAgent uniAgent3 = default;
			Timeline timeline2 = default;
			ConditionList conditionList5 = default;
			IUniAgent uniAgent5 = default;
			Timeline timeline = default;
			ConditionList conditionList6 = default;
			IUniAgent uniAgent7 = default;
			object obj5 = default;
			ActorGroup actorGroup = default;
			ActionTrack actionTrack4 = default;
			int num5 = default;
			bool flag2 = default;
			ConditionList conditionList = default;
			IUniAgent uniAgent = default;
			object obj = default;
			while (true)
			{
				ConditionList conditionList2;
				IUniAgent uniAgent2;
				object obj2;
				ConditionList conditionList4;
				IUniAgent uniAgent4;
				object obj3;
				ActionTrack actionTrack;
				int num2;
				ActionTrack actionTrack3;
				int num4;
				switch (num)
				{
				case 13:
					actionTrack2.bRegisterEvt = (byte)num3 != 0;
					((TimelineTrack)(this)).isActive = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					entity = ((IActor)(((TimelineGroup)(actorGroup2)).actor)).Agent as Entity;
					if (entity != null)
					{
						num = 9;
						continue;
					}
					goto IL_0439;
				case 21:
					if (EventMap.GetEventType((string)(evt)) != null)
					{
						num = 10;
						continue;
					}
					goto IL_0439;
				case 9:
					if (!bOnlyCheckOwner)
					{
						num = 19;
						continue;
					}
					goto IL_0155;
				case 12:
					conditionList2 = conditionList3;
					uniAgent2 = uniAgent3;
					obj2 = ((Graph)(((Timeline)(timeline2)).graph)).blackboard;
					goto IL_04ed;
				case 2:
					actorGroup2 = ((TimelineTrack)(this)).parent as ActorGroup;
					if (actorGroup2 != null)
					{
						num = 21;
						continue;
					}
					goto IL_0439;
				case 20:
					conditionList4 = conditionList5;
					uniAgent4 = uniAgent5;
					obj3 = ((Graph)(((Timeline)(timeline)).graph)).blackboard;
					goto IL_0523;
				case 10:
					actionTrack = this;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						actionTrack2 = actionTrack;
						num = 16;
						continue;
					}
					goto IL_0545;
				case 16:
					actionTrack = actionTrack2;
					num2 = TraceRt.WI((num3), (68205237 ^ 0xD989917));
					goto IL_0545;
				case 7:
				{
					((ConditionTask)(conditionList6)).Enable((IUniAgent)(uniAgent7), (IBlackboard)(obj5));
					ConditionList condition2 = _condition;
					IUniAgent uniAgent8 = ((IActor)(((TimelineGroup)(actorGroup)).actor)).Agent;
					Timeline obj6 = ((TimelineTrack)(this)).root as Timeline;
					if (obj6 == null)
					{
						timeline = obj6;
						uniAgent5 = uniAgent8;
						conditionList5 = condition2;
						num = 8;
					}
					else
					{
						timeline = obj6;
						uniAgent5 = uniAgent8;
						conditionList5 = condition2;
						num = 20;
					}
					continue;
				}
				case 0:
					actorGroup = ((TimelineTrack)(this)).parent as ActorGroup;
					if (actorGroup != null)
					{
						num = 6;
						continue;
					}
					goto IL_013e;
				case 8:
					conditionList4 = conditionList5;
					uniAgent4 = uniAgent5;
					obj3 = null;
					goto IL_0523;
				case 23:
					actionTrack4.bRegisterEvt = (byte)num5 != 0;
					if (bConditionTrigger)
					{
						num = 4;
						continue;
					}
					goto IL_013e;
				case 18:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEventWithType((Type)(EventMap.GetEventType((string)(evt))), (Action)(new Action(OnFireEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0439;
				case 6:
				{
					ConditionList condition = _condition;
					IUniAgent uniAgent6 = ((IActor)(((TimelineGroup)(actorGroup)).actor)).Agent;
					Timeline obj4 = ((TimelineTrack)(this)).root as Timeline;
					if (obj4 == null)
					{
						timeline2 = obj4;
						uniAgent3 = uniAgent6;
						conditionList3 = condition;
						num = 1;
					}
					else
					{
						timeline2 = obj4;
						uniAgent3 = uniAgent6;
						conditionList3 = condition;
						num = 12;
					}
					continue;
				}
				case 24:
					if (bEvtTrigger)
					{
						num = 2;
						continue;
					}
					goto IL_0439;
				case 22:
					actionTrack3 = actionTrack4;
					num4 = TraceRt.WI((num5), (110787830));
					goto IL_04b9;
				case 17:
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					actionTrack3 = this;
					num4 = 0;
					if (TraceRt.On)
					{
						num5 = num4;
						actionTrack4 = actionTrack3;
						num = 22;
						continue;
					}
					goto IL_04b9;
				case 11:
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_013e;
				case 5:
					((TimelineTrack)(this)).isActive = (((byte)(0))) != 0;
					goto IL_013e;
				case 1:
					conditionList2 = conditionList3;
					uniAgent2 = uniAgent3;
					obj2 = null;
					goto IL_04ed;
				case 19:
					((EventDispatcherComponent)(((Entity)(((Entity)(entity)).Domain)).GetComponent<EventDispatcherComponent>())).RegisterEventWithType((Type)(EventMap.GetEventType((string)(evt))), (Action)(new Action(OnFireEvent)), (((byte)(0))) != 0);
					goto IL_0155;
				case 4:
					if (_condition.conditions.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					goto IL_013e;
				case 14:
				{
					bool flag = ((ConditionTask)(conditionList)).Check((IUniAgent)(uniAgent), (IBlackboard)(obj));
					((ConditionTask)(_condition)).Disable();
					num = ((!flag) ? 5 : 11);
					continue;
				}
				case 3:
					{
						((TimelineTrack)(this)).OnEnter();
						return;
					}
					IL_0545:
					num3 = num2;
					actionTrack2 = actionTrack;
					num = 13;
					continue;
					IL_04b9:
					num5 = num4;
					actionTrack4 = actionTrack3;
					num = 23;
					continue;
					IL_0523:
					obj = obj3;
					uniAgent = uniAgent4;
					conditionList = conditionList4;
					num = 14;
					continue;
					IL_0439:
					num = 3;
					continue;
					IL_04ed:
					obj5 = obj2;
					uniAgent7 = uniAgent2;
					conditionList6 = conditionList2;
					num = 7;
					continue;
					IL_013e:
					if (flag2)
					{
						num = 24;
						continue;
					}
					goto IL_0439;
					IL_0155:
					num = 18;
					continue;
				}
				break;
			}
			TraceRt.E0((271631527));
			goto IL_0421;
		}

		public void OnFireEvent()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((TimelineTrack)(this)).isActive = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((ActionTrack)(this)).UnRegisterEvt();
				return;
			}
			TraceRt.E0((75585237));
			goto IL_0020;
		}

		protected override void OnExit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((ActionTrack)(this)).UnRegisterEvt();
				((TimelineTrack)(this)).OnExit();
				return;
			}
			TraceRt.E0((138851021));
			goto IL_0018;
		}

		protected override void OnRootDestroyed()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ActionTrack)(this)).UnRegisterEvt();
				((TimelineTrack)(this)).OnRootDestroyed();
				return;
			}
			TraceRt.E0((529236046));
			goto IL_003a;
		}

		protected void UnRegisterEvt()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0171;
			IL_0171:
			num = 7;
			goto IL_0008;
			IL_0008:
			ActorGroup actorGroup = default;
			ActionTrack actionTrack2 = default;
			int num3 = default;
			Entity entity = default;
			while (true)
			{
				object obj;
				ActionTrack actionTrack;
				int num2;
				switch (num)
				{
				case 7:
					if (bRegisterEvt)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					obj = actorGroup;
					actionTrack = actionTrack2;
					num2 = TraceRt.WI((num3), (26188644));
					goto IL_018b;
				case 4:
					((EventDispatcherComponent)(((Entity)(((Entity)(entity)).Domain)).GetComponent<EventDispatcherComponent>())).UnRegisterEventWithType((Type)(EventMap.GetEventType((string)(evt))), (Action)(new Action(OnFireEvent)));
					goto IL_005a;
				case 5:
					if (!bOnlyCheckOwner)
					{
						num = 4;
						continue;
					}
					goto IL_005a;
				case 2:
				{
					ActorGroup actorGroup2 = actorGroup;
					actionTrack2.bRegisterEvt = (byte)num3 != 0;
					entity = ((IActor)(((TimelineGroup)(actorGroup2)).actor)).Agent as Entity;
					if (entity != null)
					{
						num = 5;
						continue;
					}
					return;
				}
				case 1:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEventWithType((Type)(EventMap.GetEventType((string)(evt))), (Action)(new Action(OnFireEvent)));
					return;
				case 0:
					{
						obj = ((TimelineTrack)(this)).parent as ActorGroup;
						actionTrack = this;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							actionTrack2 = actionTrack;
							actorGroup = (ActorGroup)obj;
							num = 6;
							continue;
						}
						goto IL_018b;
					}
					IL_018b:
					num3 = num2;
					actionTrack2 = actionTrack;
					actorGroup = (ActorGroup)obj;
					num = 2;
					continue;
					IL_005a:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((326923649));
			goto IL_0171;
		}

		protected void OnValueChange()
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((ExprUtility.Xor((-1981960281), (-1875210045))));
			}
		}
	}
}
