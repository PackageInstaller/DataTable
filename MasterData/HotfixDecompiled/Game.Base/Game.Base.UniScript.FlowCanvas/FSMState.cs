namespace Game.Base.UniScript.FlowCanvas
{
	[Color("ff6d53", "eed9a7")]
	public abstract class FSMState : FSMNode, IState
	{
		private bool _hasInit;

		public override bool allowAsPrime => (byte)(1) != 0;

		public override bool canSelfConnect => (byte)(1) != 0;

		public override int maxInConnections => -1;

		public override int maxOutConnections => -1;

		public FSMConnection[] GetTransitions()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			FSMConnection[] array = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < ((Node)(this)).outConnections.Count)
					{
						num = 2;
						continue;
					}
					return array;
				case 0:
					array = new FSMConnection[((Node)(this)).outConnections.Count];
					num2 = 0;
					goto IL_00a7;
				case 2:
					{
						array[num2] = (FSMConnection)((Node)(this)).outConnections[num2];
						num2 += 1;
						goto IL_00a7;
					}
					IL_00a7:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((208592192), (288217543))));
			goto IL_0086;
		}

		public void Finish()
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
				((FSMState)(this)).Finish((Status)(1));
				return;
			}
			TraceRt.E0((0x3902416A ^ 696283979));
			goto IL_0029;
		}

		public void Finish(bool inSuccess)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 2;
			goto IL_0008;
			IL_0008:
			FSMState fSMState2 = default;
			FSMState fSMState = default;
			int num2 = default;
			while (true)
			{
				FSMState fSMState3;
				int num3;
				switch (num)
				{
				case 4:
					fSMState3 = fSMState2;
					num3 = 0;
					goto IL_008d;
				case 3:
					fSMState3 = fSMState2;
					num3 = 1;
					goto IL_008d;
				case 2:
					if (!inSuccess)
					{
						fSMState2 = this;
						num = 4;
					}
					else
					{
						fSMState2 = this;
						num = 3;
					}
					continue;
				case 1:
					{
						((FSMState)(fSMState)).Finish((Status)(num2));
						return;
					}
					IL_008d:
					num2 = num3;
					fSMState = fSMState3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((64098316), (inSuccess ? 1 : 0));
			goto IL_0024;
		}

		public void Finish(Status status)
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
				((Node)(this)).status = (Status)((int)status);
				return;
			}
			TraceRt.E0((476884256));
			goto IL_0029;
		}

		public override void OnGraphPaused()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0058;
			IL_0058:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Node)(this)).status == (Status)2)
					{
						goto IL_0050;
					}
					return;
				case 0:
					((FSMState)(this)).OnPause();
					return;
				}
				break;
				IL_0050:
				num = 0;
			}
			TraceRt.E0((19197429));
			goto IL_0058;
		}

		protected override bool CanConnectFromSource(Node sourceNode)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = (((Node)(this)).IsChildOf((Node)(sourceNode)) ? 1 : 0);
			}
		}

		protected override bool CanConnectToTarget(Node targetNode)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				}
				num = (((Node)(this)).IsParentOf((Node)(targetNode)) ? 2 : 0);
			}
		}

		protected sealed override Status OnExecute(IUniAgent agent, IBlackboard bb)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0181;
			IL_0181:
			num = 8;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num3 = default;
			FSMState fSMState = default;
			FSM fSM = default;
			while (true)
			{
				FSMState fSMState2;
				int num4;
				switch (num)
				{
				case 4:
					((FSMState)(this)).OnUpdate();
					goto IL_0176;
				case 8:
					if (!_hasInit)
					{
						num = 10;
						continue;
					}
					goto IL_0142;
				case 11:
					((FSMConnection)((FSMConnection)((Node)(this)).outConnections[num2])).EnableCondition((IUniAgent)(agent), (IBlackboard)(bb));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012a;
				case 9:
					num = ((num2 < ((Node)(this)).outConnections.Count) ? 11 : 2);
					continue;
				case 10:
					fSMState2 = this;
					num4 = 1;
					if (TraceRt.On)
					{
						num3 = num4;
						fSMState = fSMState2;
						num = 13;
						continue;
					}
					goto IL_024f;
				case 13:
					fSMState2 = fSMState;
					num4 = TraceRt.WI((num3), (334062791));
					goto IL_024f;
				case 14:
					((FSMState)(this)).OnEnter();
					goto IL_0176;
				case 12:
					((Node)(this)).status = (Status)(2);
					num2 = 0;
					goto IL_012a;
				case 7:
					fSMState._hasInit = (byte)num3 != 0;
					((FSMState)(this)).OnInit();
					goto IL_0142;
				case 3:
					((FSMState)(this)).CheckTransitions();
					if (((Node)(this)).status == (Status)2)
					{
						num = 4;
						continue;
					}
					goto IL_0176;
				case 6:
					((FSM)(fSM)).OnStateEnter();
					goto IL_021f;
				case 2:
					fSM = ((Node)(this)).graph as FSM;
					if (fSM != null)
					{
						num = 6;
						continue;
					}
					goto IL_021f;
				case 1:
					num = ((((Node)(this)).status == (Status)3) ? 12 : 3);
					continue;
				case 5:
					{
						return ((Node)(this)).status;
					}
					IL_012a:
					num = 9;
					continue;
					IL_021f:
					num = 14;
					continue;
					IL_0176:
					num = 5;
					continue;
					IL_024f:
					num3 = num4;
					fSMState = fSMState2;
					num = 7;
					continue;
					IL_0142:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((57130307));
			goto IL_0181;
		}

		public unsafe bool CheckTransitions()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_02dc;
			IL_02dc:
			num = 11;
			goto IL_000c;
			IL_000c:
			int num8 = default;
			ConditionTask conditionTask = default;
			FSMConnection fSMConnection = default;
			AConditionTaskHandler aConditionTaskHandler = default;
			int num3 = default;
			int num6 = default;
			int num7 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 11:
					num8 = 0;
					goto IL_0251;
				case 6:
					if (!((ConditionTask)(conditionTask)).Check((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard)))
					{
						goto IL_01f8;
					}
					goto IL_02a5;
				case 5:
					((FSM)(((FSMNode)(this)).FSM)).EnterState((FSMState)((FSMState)((Connection)(fSMConnection)).targetNode), (FSM.TransitionCallMode)((int)((FSMConnection)(fSMConnection)).transitionCallMode));
					if (conditionTask != null)
					{
						num = 2;
						continue;
					}
					goto IL_025d;
				case 7:
					fSMConnection = (FSMConnection)((Node)(this)).outConnections[num8];
					conditionTask = ((FSMConnection)(fSMConnection)).condition;
					if (((Connection)(fSMConnection)).isActive)
					{
						if (conditionTask != null)
						{
							num = 14;
							continue;
						}
						goto IL_01ec;
					}
					goto IL_021e;
				case 15:
					((AConditionTaskHandler)(aConditionTaskHandler)).OnCheckTrue((ConditionTask)(conditionTask));
					goto IL_025d;
				case 10:
					num8 += 1;
					goto IL_0251;
				case 16:
				{
					bool flag2 = ((FSMConnection)(fSMConnection)).transitionEvaluation == (FSMConnection.TransitionEvaluationMode)ExprUtility.Multiply((-1691519837), (0));
					if (((FSMConnection)(fSMConnection)).transitionEvaluation == (FSMConnection.TransitionEvaluationMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num3 = (flag2 ? 1 : 0);
						num = 13;
					}
					else
					{
						num3 = (flag2 ? 1 : 0);
						num = 1;
					}
					continue;
				}
				case 4:
					num = ((num8 >= ((Node)(this)).outConnections.Count) ? 9 : 7);
					continue;
				case 1:
					num2 = num3;
					num4 = 0;
					goto IL_0330;
				case 14:
					if (((ConditionTask)(conditionTask)).IsRuntimeEnabled)
					{
						goto IL_01ec;
					}
					goto IL_021e;
				case 12:
					return (byte)(1) != 0;
				case 3:
				{
					int num5 = num6;
					bool flag = (byte)num7 != 0;
					if (num5 != 0 || flag)
					{
						if (conditionTask != null)
						{
							num = 6;
							continue;
						}
						goto IL_01f8;
					}
					goto IL_021e;
				}
				case 2:
					((ConditionTask)(conditionTask)).OnCheckTrue();
					if (((Task)(conditionTask)).TryGetHandler(out *(AConditionTaskHandler*)((UIntPtr)(&aConditionTaskHandler))))
					{
						num = 15;
						continue;
					}
					goto IL_025d;
				case 8:
					if (((Node)(this)).status == (Status)2)
					{
						goto IL_021e;
					}
					goto IL_02a5;
				case 13:
					num2 = num3;
					num4 = ((((((Node)(this)).status == (Status)2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0330;
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_02a5:
					num = 5;
					continue;
					IL_01ec:
					num = 16;
					continue;
					IL_0330:
					num7 = num4;
					num6 = num2;
					num = 3;
					continue;
					IL_025d:
					num = 12;
					continue;
					IL_01f8:
					if (conditionTask == null)
					{
						num = 8;
						continue;
					}
					goto IL_021e;
					IL_0251:
					num = 4;
					continue;
					IL_021e:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((78073384));
			goto IL_02dc;
		}

		protected sealed override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 < ((Node)(this)).outConnections.Count) ? 1 : 2);
					continue;
				case 0:
					num2 = 0;
					goto IL_003d;
				case 1:
					((FSMConnection)((FSMConnection)((Node)(this)).outConnections[num2])).DisableCondition();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_003d;
				case 2:
					{
						((FSMState)(this)).OnExit();
						return;
					}
					IL_003d:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((376616064));
			goto IL_0024;
		}

		protected virtual void OnInit()
		{
		}

		protected virtual void OnEnter()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void OnExit()
		{
		}

		protected virtual void OnPause()
		{
		}
	}
}
