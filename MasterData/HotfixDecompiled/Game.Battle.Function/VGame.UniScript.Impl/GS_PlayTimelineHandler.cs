namespace VGame.UniScript.Impl
{
	public class GS_PlayTimelineHandler : AsyncNodeHandler<GS_PlayTimeline>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public GS_PlayTimeline self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						List<IDirectable>.Enumerator enumerator = ((Timeline)(self.MTimeline)).directables.GetEnumerator();
						try
						{
							EventClip eventClip = default;
							Action<EventClip> action2 = default;
							EventClip eventClip3 = default;
							while (true)
							{
								IL_00e0:
								num2 = 3;
								while (true)
								{
									EventClip eventClip2;
									Action<EventClip> action;
									switch (num2)
									{
									case 2:
										eventClip2 = eventClip;
										action = self.OnTriggerHandler;
										if (TraceRt.On)
										{
											action2 = action;
											eventClip3 = eventClip2;
											num2 = 1;
											continue;
										}
										goto IL_0119;
									case 1:
										eventClip2 = eventClip3;
										action = action2;
										TraceRt.WO((action), (517350338));
										goto IL_0119;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0070;
										}
										num2 = 0;
										continue;
									case 4:
										eventClip3.OnTriggerEvent = action2;
										break;
									default:
										{
											eventClip = enumerator.Current as EventClip;
											if (eventClip != null)
											{
												num2 = 2;
												continue;
											}
											break;
										}
										IL_0119:
										action2 = action;
										eventClip3 = eventClip2;
										num2 = 4;
										continue;
									}
									goto IL_00e0;
									continue;
									end_IL_0070:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 1;
					}
					else
					{
						num2 = 7;
					}
					TimelineComponent timelineComponent2 = default;
					Graph graph2 = default;
					Timeline timeline = default;
					SkillComponent skillComponent = default;
					Unit unit = default;
					ETTask<bool> eTTask = default;
					TimelineComponent timelineComponent4 = default;
					Graph graph4 = default;
					Timeline timeline3 = default;
					object obj2 = default;
					while (true)
					{
						TimelineComponent timelineComponent3;
						Graph graph3;
						Timeline timeline2;
						object obj;
						switch (num2)
						{
						case 0:
							timelineComponent3 = timelineComponent2;
							graph3 = graph2;
							timeline2 = timeline;
							obj = self.effectJson;
							goto IL_04d1;
						case 4:
						{
							CSubSkill cSubSkill = ((CCommonSkill)(((SkillComponent)(skillComponent)).CurrentSkill.SkillConfig)).SubskillList[((SkillComponent)(skillComponent)).CurrentSubSkillIndex];
							((CSubSkill)(((SkillComponent)(skillComponent)).SubSkillConfigClone)).Copy((CSubSkill)(cSubSkill));
							((Unit)(unit)).SetDmgType((((CSubSkill)(cSubSkill)).DmgType), (((byte)(1))) != 0);
							goto IL_04a1;
						}
						case 12:
							timelineComponent3 = timelineComponent2;
							graph3 = graph2;
							timeline2 = timeline;
							obj = null;
							goto IL_04d1;
						case 6:
							((SkillComponent)(skillComponent)).AtkSourceSubSkillIndex = (self.SubSkillIndex);
							goto IL_01bf;
						case 2:
							num2 = ((((SkillComponent)(skillComponent)).CurrentSubSkillIndex >= ((CCommonSkill)(((SkillComponent)(skillComponent)).CurrentSkill.SkillConfig)).SubskillList.Count) ? 5 : 4);
							continue;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_PlayTimelineHandler.<Invoke>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 9:
							Log.Warning((string)(ZString.Format((string)("角色{0}播放时间轴技能, 子技能未找到: {1}({2}), 子技能索引: {3}"), (((Unit)(unit)).Id), (string)(((Graph)(((SkillComponent)(skillComponent)).CurrentSkill)).Name), (((Graph)(((SkillComponent)(skillComponent)).CurrentSkill)).graphId), (((SkillComponent)(skillComponent)).CurrentSubSkillIndex))));
							goto IL_04a1;
						case 10:
							eTTask = ((ETTask<bool>)(((TimelineComponent)(timelineComponent4)).PlayTimeline((Graph)(graph4), (Timeline)(timeline3), (string)(obj2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_03de;
						case 5:
							if (((CCommonSkill)(((SkillComponent)(skillComponent)).CurrentSkill.SkillConfig)).SubskillList.Count > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_04a1;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03de;
						default:
							unit = ((Node)(self)).GraphAgent<Unit>();
							skillComponent = ((Entity)(unit)).GetComponent<SkillComponent>();
							((SkillComponent)(skillComponent)).CurrentSubSkillIndex = (self.SubSkillIndex);
							if (((Unit)(unit)).Type == (EEntityType)(1))
							{
								num2 = 6;
								continue;
							}
							goto IL_01bf;
						case 3:
						{
							TimelineComponent timelineComponent = ((Entity)(unit)).GetComponent<TimelineComponent>();
							Graph graph = ((Node)(self)).graph;
							Timeline mTimeline = self.MTimeline;
							if (!self.enableEffectJsonOverride)
							{
								timeline = mTimeline;
								graph2 = graph;
								timelineComponent2 = timelineComponent;
								num2 = 12;
							}
							else
							{
								timeline = mTimeline;
								graph2 = graph;
								timelineComponent2 = timelineComponent;
								num2 = 0;
							}
							continue;
						}
						case 8:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_01bf:
							num2 = 2;
							continue;
							IL_04a1:
							num2 = 3;
							continue;
							IL_03de:
							num2 = 8;
							continue;
							IL_04d1:
							obj2 = obj;
							timeline3 = timeline2;
							graph4 = graph3;
							timelineComponent4 = timelineComponent3;
							num2 = 10;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public unsafe override void RegisterPorts(GS_PlayTimeline flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 2;
			goto IL_0009;
			IL_0009:
			EventClip eventClip = default;
			string text = default;
			TimelineGroup current = default;
			ActorGroup actorGroup = default;
			ValueInput<IActor> valueInput3 = default;
			ValueInput valueInput2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((AsyncNodeHandler<GS_PlayTimeline>)(this)).RegisterPorts((GS_PlayTimeline)(flowNode));
					if (flowNode.MTimeline != null)
					{
						goto IL_0039;
					}
					return;
				case 1:
				{
					List<IDirectable>.Enumerator enumerator = ((Timeline)(flowNode.MTimeline)).directables.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a7:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0092;
									}
									num = 0;
									continue;
								default:
									eventClip = enumerator.Current as EventClip;
									if (eventClip != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									((FlowNode)(flowNode)).AddFlowOutput((string)(((GS_PlayTimeline)(flowNode)).GetTriggerFlowOutputName((IActionClip)(eventClip), out *(string*)((UIntPtr)(&text)))), (string)(text));
									break;
								}
								goto IL_00a7;
								continue;
								end_IL_0092:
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
					default:
					{
						int num2 = 10000;
						List<TimelineGroup>.Enumerator enumerator2 = flowNode.MTimeline.groups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0250:
								num = 5;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator2.Current;
										if (((TimelineGroup)(current)).referenceMode == TimelineGroup.ActorReferenceMode.UseOriginal)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										actorGroup = current as ActorGroup;
										if (actorGroup != null)
										{
											num = 2;
											continue;
										}
										break;
									case 5:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0169;
										}
										num = 4;
										continue;
									case 3:
										num2 = actorGroup.Id;
										goto IL_01af;
									case 1:
										((FlowNode)(flowNode)).AddValueInput<IActor>((string)(ZString.Format((string)("actor:{0}"), (string)(((TimelineGroup)(actorGroup)).name))), (string)(ZString.Format((string)("{0}_actor"), (actorGroup.Id))));
										break;
									case 2:
										{
											if (actorGroup.Id < num2)
											{
												num = 3;
												continue;
											}
											goto IL_01af;
										}
										IL_01af:
										num = 1;
										continue;
									}
									goto IL_0250;
									continue;
									end_IL_0169:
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								((ValueInput<IActor>)(valueInput3)).SetDefaultAndSerializedValue((IActor)(null));
								return;
							case 3:
								valueInput2 = ((FlowNode)(flowNode)).GetInputPort((string)(ZString.Format((string)("{0}_actor"), (num2)))) as ValueInput;
								if (valueInput2 != null)
								{
									num = 4;
									break;
								}
								return;
							default:
								num = (UnityUtil.IsEditorPreview ? 3 : 2);
								break;
							case 2:
								valueInput3 = ((FlowNode)(flowNode)).GetInputPort((string)(ZString.Format((string)("{0}_actor"), (num2)))) as ValueInput<IActor>;
								if (valueInput3 != null)
								{
									num = 0;
									break;
								}
								return;
							case 4:
							{
								ValueInput valueInput = valueInput2;
								SerializableUnit serializableUnit = new SerializableUnit();
								((SerializableUnit)(serializableUnit)).Unit = (Unit)(((Node)(flowNode)).GraphAgent<Unit>());
								((ValueInput)(valueInput)).SetDefaultAndSerializedValue((serializableUnit));
								return;
							}
							}
						}
					}
					}
				}
				}
				break;
				IL_0039:
				num = 1;
			}
			TraceRt.E0((399480542));
			goto IL_001e;
		}

		protected override void OnCancel(GS_PlayTimeline flowNode, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00b8;
			IL_00b8:
			num = 7;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			int num3 = default;
			Timeline timeline2 = default;
			AttackComponent attackComponent = default;
			while (true)
			{
				Timeline timeline;
				int num2;
				switch (num)
				{
				case 3:
					unit = ((Node)(flowNode)).GraphAgent<Unit>();
					if (((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						continue;
					}
					goto case 2;
				case 2:
					num = 0;
					continue;
				case 5:
					timeline = flowNode.MTimeline;
					num2 = 1;
					if (TraceRt.On)
					{
						num3 = num2;
						timeline2 = timeline;
						num = 1;
						continue;
					}
					goto IL_0191;
				case 7:
					if (((Timeline)(flowNode.MTimeline)).isActive)
					{
						num = 5;
						continue;
					}
					goto IL_0043;
				case 8:
				{
					((ColliderComponent)(((Entity)(unit)).GetComponent<ColliderComponent>())).ClearAttack();
					AttackComponent attackComponent2 = ((Entity)(unit)).GetComponent<AttackComponent>();
					if (attackComponent2 == null)
					{
						attackComponent = attackComponent2;
						num = 2;
					}
					else
					{
						attackComponent = attackComponent2;
						num = 9;
					}
					continue;
				}
				case 4:
					timeline2.Fail = (byte)num3 != 0;
					((Timeline)(flowNode.MTimeline)).Stop((Timeline.StopMode)(1));
					goto IL_0043;
				case 1:
					timeline = timeline2;
					num2 = TraceRt.WI((num3), (118344716));
					goto IL_0191;
				case 9:
					((AttackComponent)(attackComponent)).Clear((flowNode.MTimeline.Id));
					goto case 2;
				case 0:
					{
						((AsyncNodeHandler<GS_PlayTimeline>)(this)).OnCancel((GS_PlayTimeline)(flowNode), (f));
						return;
					}
					IL_0191:
					num3 = num2;
					timeline2 = timeline;
					num = 4;
					continue;
					IL_0043:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((298711102));
			goto IL_00b8;
		}

		[AsyncStateMachine(typeof(<Invoke>d__2))]
		protected unsafe override ETTask<bool> Invoke(GS_PlayTimeline self, Flow f, AsyncNode.Flag cancel)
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
			{
				<Invoke>d__2 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.self = self;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_PlayTimelineHandler.<Invoke>d__2*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((171439983));
			goto IL_0029;
		}

		protected override void OnEnd(GS_PlayTimeline flowNode, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0084;
			IL_0084:
			num = 4;
			goto IL_000b;
			IL_000b:
			AttackComponent attackComponent2 = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 0;
					continue;
				case 1:
					((AttackComponent)(attackComponent2)).Clear((flowNode.MTimeline.Id));
					goto case 5;
				case 3:
				{
					((ColliderComponent)(((Entity)(unit)).GetComponent<ColliderComponent>())).ClearAttack();
					AttackComponent attackComponent = ((Entity)(unit)).GetComponent<AttackComponent>();
					if (attackComponent == null)
					{
						attackComponent2 = attackComponent;
						num = 5;
					}
					else
					{
						attackComponent2 = attackComponent;
						num = 1;
					}
					continue;
				}
				case 4:
					unit = ((Node)(flowNode)).GraphAgent<Unit>();
					if (((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						continue;
					}
					goto case 5;
				case 0:
					((AsyncNodeHandler<GS_PlayTimeline>)(this)).OnEnd((GS_PlayTimeline)(flowNode), (f));
					return;
				}
				break;
			}
			TraceRt.E0((353640293));
			goto IL_0084;
		}

		public override void OnGraphStoped(GS_PlayTimeline flowNode)
		{
			((AsyncNodeHandler<GS_PlayTimeline>)(this)).OnCancel((GS_PlayTimeline)(flowNode), (default));
			((AFlowNodeHandler<GS_PlayTimeline>)(this)).OnGraphStoped((GS_PlayTimeline)(flowNode));
		}
	}
}
