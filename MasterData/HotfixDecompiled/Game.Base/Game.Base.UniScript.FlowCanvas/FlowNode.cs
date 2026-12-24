namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class FlowNode : Node, IfsSerializationCallbackReceiver
	{
		[AttributeUsage(AttributeTargets.Class)]
		public class ContextDefinedInputsAttribute : Attribute
		{
			public readonly Type[] types;

			public ContextDefinedInputsAttribute(params Type[] types)
			{
				this.types = types;
			}
		}

		[AttributeUsage(AttributeTargets.Class)]
		public class ContextDefinedOutputsAttribute : Attribute
		{
			public readonly Type[] types;

			public ContextDefinedOutputsAttribute(params Type[] types)
			{
				this.types = types;
			}
		}

		[AttributeUsage(AttributeTargets.Class)]
		public class HasRefreshButtonAttribute : Attribute
		{
		}

		[AttributeUsage(AttributeTargets.Field)]
		public class GatherPortsCallbackAttribute : CallbackAttribute
		{
			public GatherPortsCallbackAttribute()
				: base("GatherPorts")
			{
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Port, int> <>9__58_0;

			public static Func<Port, int> <>9__59_0;

			internal int <GetFirstInputOfType>b__58_0(Port p)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return 1;
					case 2:
						return 0;
					}
					num = ((!(p is FlowInput)) ? 0 : 2);
				}
			}

			internal int <GetFirstOutputOfType>b__59_0(Port p)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ExprUtility.Xor((-2097817526), (-2097817525));
					case 1:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = ((p is FlowInput) ? 1 : 0);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass51_0
		{
			public FlowNode <>4__this;

			public string ID;

			internal bool <GetInputPort>b__0(Port p)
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
					return ((FlowNode)(<>4__this)).CheckReverseIDEquality((Port)(p), (string)(ID));
				}
				TraceRt.E0((78780509));
				goto IL_0018;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass52_0
		{
			public FlowNode <>4__this;

			public string ID;

			internal bool <GetOutputPort>b__0(Port p)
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
					return ((FlowNode)(<>4__this)).CheckReverseIDEquality((Port)(p), (string)(ID));
				}
				TraceRt.E0((49975120));
				goto IL_0029;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass58_0
		{
			public Type type;

			internal bool <GetFirstInputOfType>b__1(Port p)
			{
				return ((Type)(((Port)(p)).type)).RTIsAssignableFrom((Type)(type));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass59_0
		{
			public Type type;

			internal bool <GetFirstOutputOfType>b__1(Port p)
			{
				return ((Type)(type)).RTIsAssignableFrom((Type)(((Port)(p)).type));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass65_0
		{
			public KeyValuePair<string, object> pair;

			public FlowNode <>4__this;

			internal bool <DeserializeInputPortValues>b__0(Port p)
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
					return ((FlowNode)(<>4__this)).CheckReverseIDEquality((Port)(p), (string)(pair.Key));
				}
				TraceRt.E0((ExprUtility.Add((-546245143), (846922989))));
				goto IL_0029;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnAfterGraphPrepare>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnBeforeGraphPrepare>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareNode>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public FlowNode <>4__this;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FlowNode flowNode = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(FlowNode.<PrepareNode>d__45*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						default:
							eTTask = ((ETTask<bool>)(((Graph)(((FlowNode)(flowNode)).flowGraph)).PrepareNode((flow), (FlowNode)(flowNode)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b6;
						case 2:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00b6:
							num2 = 2;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[fsSerializeAs("ipvs")]
		[MemoryPackOrder(-80)]
		[fsHideInInspector]
		public Dictionary<string, object> _inputPortValues;

		[NonSerialized]
		public Dictionary<string, Port> inputPorts;

		[NonSerialized]
		public Dictionary<string, Port> outputPorts;

		public sealed override int maxInConnections => -1;

		public sealed override int maxOutConnections => -1;

		public sealed override bool allowAsPrime => (byte)(0) != 0;

		public sealed override bool canSelfConnect => (byte)(0) != 0;

		public sealed override Type outConnectionType => typeof(BinderConnection);

		public sealed override Alignment2x2 commentsAlignment => (Alignment2x2)(4);

		public override Alignment2x2 iconAlignment => (Alignment2x2)(1);

		public FlowGraph flowGraph => (FlowGraph)((Node)(this)).graph;

		protected string SPACE => " ";

		public virtual bool blockOnPrepare => (byte)(0) != 0;

		public virtual bool prepared
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				FlowNode flowNode = default;
				int num2 = default;
				while (true)
				{
					FlowNode flowNode2;
					int num3;
					switch (num)
					{
					case 0:
						flowNode2 = flowNode;
						num3 = TraceRt.WI((num2), (27925768));
						goto IL_004a;
					default:
						flowNode2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							flowNode = flowNode2;
							num = 0;
							break;
						}
						goto IL_004a;
					case 2:
						{
							flowNode.<prepared>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						flowNode = flowNode2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool isPreparing => ((FlowNode)(this)).flowGraph.isPreparing;

		public virtual bool ignoreSelfInstancePortAssignment => (byte)(0) != 0;

		void IfsSerializationCallbackReceiver.OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_006b;
			IL_006b:
			num = 1;
			goto IL_0009;
			IL_0009:
			ValueInput current = default;
			object obj = default;
			object obj3 = default;
			Dictionary<string, object> dictionary2 = default;
			FlowNode flowNode2 = default;
			FlowNode flowNode5 = default;
			object obj8 = default;
			FlowNode flowNode4 = default;
			object obj7 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Node)(this)).UID.ToString();
					((FlowNode)(this)).NodeBeforeSerialize();
					if (inputPorts != null)
					{
						goto IL_001e;
					}
					return;
				case 0:
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
					bool flag = (byte)(0) != 0;
					using (IEnumerator<ValueInput> enumerator = ((IEnumerable)(inputPorts.Values)).OfType<ValueInput>().GetEnumerator())
					{
						while (true)
						{
							IL_00de:
							num = 2;
							while (true)
							{
								Dictionary<string, object> dictionary3;
								object obj4;
								object obj2;
								switch (num)
								{
								case 3:
									if (!((ValueInput)(current)).isDefaultValue)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									flag = (byte)(1) != 0;
									dictionary3 = dictionary;
									obj4 = ((Port)(current)).ID;
									obj2 = ((ValueInput)(current)).serializedValue;
									if (TraceRt.On)
									{
										obj = obj2;
										obj3 = obj4;
										dictionary2 = dictionary3;
										num = 4;
										continue;
									}
									goto IL_0199;
								case 4:
									dictionary3 = dictionary2;
									obj4 = obj3;
									obj2 = obj;
									TraceRt.WS((416464939));
									goto IL_0199;
								case 1:
									dictionary2[(string)obj3] = obj;
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									goto end_IL_00b8;
								default:
									{
										current = enumerator.Current;
										if (!((Port)(current)).isConnected)
										{
											num = 3;
											continue;
										}
										break;
									}
									IL_0199:
									obj = obj2;
									obj3 = obj4;
									dictionary2 = dictionary3;
									num = 1;
									continue;
								}
								goto IL_00de;
								continue;
								end_IL_00b8:
								break;
							}
							break;
						}
					}
					num = 4;
					while (true)
					{
						FlowNode flowNode;
						object obj5;
						FlowNode flowNode3;
						object obj6;
						switch (num)
						{
						default:
							if (!flag)
							{
								flowNode2 = this;
								num = 0;
							}
							else
							{
								flowNode2 = this;
								num = 1;
							}
							continue;
						case 1:
							flowNode = flowNode2;
							obj5 = dictionary;
							goto IL_0240;
						case 3:
							flowNode5._inputPortValues = (Dictionary<string, object>)obj8;
							return;
						case 2:
							flowNode3 = flowNode5;
							obj6 = obj8;
							TraceRt.WO((obj6), (514109072));
							break;
						case 5:
							flowNode3 = flowNode4;
							obj6 = obj7;
							if (TraceRt.On)
							{
								obj8 = obj6;
								flowNode5 = flowNode3;
								num = 2;
								continue;
							}
							break;
						case 0:
							{
								flowNode = flowNode2;
								obj5 = null;
								goto IL_0240;
							}
							IL_0240:
							obj7 = obj5;
							flowNode4 = flowNode;
							num = 5;
							continue;
						}
						obj8 = obj6;
						flowNode5 = flowNode3;
						num = 3;
					}
				}
				}
				break;
				IL_001e:
				num = 0;
			}
			TraceRt.E0((321677767));
			goto IL_006b;
		}

		void IfsSerializationCallbackReceiver.OnAfterDeserialize()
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
				((FlowNode)(this)).NodeOnAfterDeserialize();
				return;
			}
			TraceRt.E0((ExprUtility.Xor((1921103464), (1825206151))));
			goto IL_0018;
		}

		protected virtual void NodeBeforeSerialize()
		{
		}

		protected virtual void NodeOnAfterDeserialize()
		{
		}

		public override void OnValidate(Graph flowGraph)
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
				((FlowNode)(this)).GatherPorts();
				return;
			}
			TraceRt.E0((224002001));
			goto IL_0031;
		}

		public sealed override void OnParentConnected(int i)
		{
		}

		public sealed override void OnChildConnected(int i)
		{
		}

		public sealed override void OnParentDisconnected(int i)
		{
		}

		public sealed override void OnChildDisconnected(int i)
		{
		}

		[AsyncStateMachine(typeof(<OnBeforeGraphPrepare>d__44))]
		public unsafe virtual ETTask OnBeforeGraphPrepare()
		{
			<OnBeforeGraphPrepare>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FlowNode.<OnBeforeGraphPrepare>d__44*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PrepareNode>d__45))]
		public unsafe ETTask<bool> PrepareNode(Flow flow)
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
			{
				<PrepareNode>d__45 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.<>4__this = this;
				obj.flow = flow;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(FlowNode.<PrepareNode>d__45*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((51464152));
			goto IL_0020;
		}

		[AsyncStateMachine(typeof(<OnAfterGraphPrepare>d__46))]
		public unsafe virtual ETTask OnAfterGraphPrepare()
		{
			<OnAfterGraphPrepare>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FlowNode.<OnAfterGraphPrepare>d__46*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void OnPortConnected(Port port, Port otherPort)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E0((327167022));
			}
		}

		public virtual void OnPortDisconnected(Port port, Port otherPort)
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
				((FlowNode)(this)).TryRemovePortIfMissingAndClean((Port)(port));
				return;
			}
			TraceRt.E0((271157330));
			goto IL_0020;
		}

		public void BindPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_003f;
			IL_003f:
			num = 4;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			BinderConnection binderConnection = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 3;
					continue;
				case 4:
					num2 = 0;
					goto IL_00cf;
				case 1:
					((BinderConnection)(binderConnection)).Bind();
					goto case 6;
				case 2:
				{
					BinderConnection obj = ((Node)(this)).outConnections[num2] as BinderConnection;
					if (obj == null)
					{
						binderConnection = obj;
						num = 6;
					}
					else
					{
						binderConnection = obj;
						num = 1;
					}
					continue;
				}
				case 3:
					num2 += 1;
					goto IL_00cf;
				case 0:
					{
						if (num2 < ((Node)(this)).outConnections.Count)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00cf:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((500319944));
			goto IL_003f;
		}

		public void UnBindPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004b;
			IL_004b:
			num = 5;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			BinderConnection binderConnection = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = 2;
					continue;
				case 5:
					num2 = 0;
					goto IL_0043;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0043;
				case 3:
					if (num2 < ((Node)(this)).outConnections.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					((BinderConnection)(binderConnection)).UnBind();
					goto case 4;
				case 0:
					{
						BinderConnection obj = ((Node)(this)).outConnections[num2] as BinderConnection;
						if (obj == null)
						{
							binderConnection = obj;
							num = 4;
						}
						else
						{
							binderConnection = obj;
							num = 6;
						}
						continue;
					}
					IL_0043:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((516065093));
			goto IL_004b;
		}

		public unsafe Port GetInputPort(string ID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00a1;
			IL_00a1:
			num = 5;
			goto IL_000b;
			IL_000b:
			Dictionary<string, Port> dictionary = default;
			FlowNode flowNode = default;
			FlowNode flowNode3 = default;
			Dictionary<string, Port> dictionary3 = default;
			<>c__DisplayClass51_0 obj = default;
			Port value = default;
			AFlowNodeHandler aFlowNodeHandler = default;
			while (true)
			{
				FlowNode flowNode2;
				Dictionary<string, Port> dictionary2;
				FlowNode flowNode4;
				Dictionary<string, Port> dictionary4;
				switch (num)
				{
				case 2:
					flowNode2 = this;
					dictionary2 = new Dictionary<string, Port>(StringComparer.Ordinal);
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						flowNode = flowNode2;
						num = 4;
						continue;
					}
					goto IL_01e7;
				case 4:
					flowNode2 = flowNode;
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (124960370));
					goto IL_01e7;
				case 9:
					if (inputPorts != null)
					{
						num = 10;
						continue;
					}
					goto IL_0214;
				case 3:
					flowNode4 = flowNode3;
					dictionary4 = dictionary3;
					TraceRt.WO((dictionary4), (201652010));
					goto IL_0205;
				case 8:
					flowNode.inputPorts = dictionary;
					flowNode4 = this;
					dictionary4 = new Dictionary<string, Port>(StringComparer.Ordinal);
					if (TraceRt.On)
					{
						dictionary3 = dictionary4;
						flowNode3 = flowNode4;
						num = 3;
						continue;
					}
					goto IL_0205;
				case 10:
					if (!inputPorts.TryGetValue(obj.ID, out value))
					{
						num = 0;
						continue;
					}
					goto IL_0214;
				case 0:
					value = ((IEnumerable<Port>)(inputPorts.Values)).FirstOrDefault((Func<Port, bool>)(new Func<Port, bool>(obj.<GetInputPort>b__0)));
					goto IL_0214;
				case 6:
					flowNode3.outputPorts = dictionary3;
					((FlowNode)(this)).RegisterPorts();
					if (((Node)(this)).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler))))
					{
						num = 1;
						continue;
					}
					goto IL_0042;
				case 1:
					((AFlowNodeHandler)(aFlowNodeHandler)).RegisterPorts((FlowNode)(this));
					goto IL_0042;
				case 5:
					{
						obj = new <>c__DisplayClass51_0();
						obj.<>4__this = this;
						obj.ID = ID;
						value = null;
						if (inputPorts == null)
						{
							num = 2;
							continue;
						}
						goto IL_0042;
					}
					IL_01e7:
					dictionary = dictionary2;
					flowNode = flowNode2;
					num = 8;
					continue;
					IL_0214:
					return value;
					IL_0042:
					num = 9;
					continue;
					IL_0205:
					dictionary3 = dictionary4;
					flowNode3 = flowNode4;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((445399910));
			goto IL_00a1;
		}

		public unsafe Port GetOutputPort(string ID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00a1;
			IL_00a1:
			num = 9;
			goto IL_000b;
			IL_000b:
			FlowNode flowNode3 = default;
			Dictionary<string, Port> dictionary3 = default;
			Dictionary<string, Port> dictionary = default;
			FlowNode flowNode = default;
			<>c__DisplayClass52_0 obj = default;
			Port value = default;
			AFlowNodeHandler aFlowNodeHandler = default;
			while (true)
			{
				FlowNode flowNode4;
				Dictionary<string, Port> dictionary4;
				FlowNode flowNode2;
				Dictionary<string, Port> dictionary2;
				switch (num)
				{
				case 1:
					flowNode3.inputPorts = dictionary3;
					flowNode4 = this;
					dictionary4 = new Dictionary<string, Port>(StringComparer.Ordinal);
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						flowNode = flowNode4;
						num = 3;
						continue;
					}
					goto IL_0202;
				case 9:
					obj = new <>c__DisplayClass52_0();
					obj.<>4__this = this;
					obj.ID = ID;
					value = null;
					if (outputPorts == null)
					{
						num = 5;
						continue;
					}
					goto IL_0065;
				case 2:
					((AFlowNodeHandler)(aFlowNodeHandler)).RegisterPorts((FlowNode)(this));
					goto IL_0065;
				case 4:
					if (!outputPorts.TryGetValue(obj.ID, out value))
					{
						num = 7;
						continue;
					}
					goto IL_0211;
				case 3:
					flowNode4 = flowNode;
					dictionary4 = dictionary;
					TraceRt.WO((dictionary4), (479730989));
					goto IL_0202;
				case 0:
					if (outputPorts != null)
					{
						num = 4;
						continue;
					}
					goto IL_0211;
				case 10:
					flowNode2 = flowNode3;
					dictionary2 = dictionary3;
					TraceRt.WO((dictionary2), (492325593));
					goto IL_01e4;
				case 7:
					value = ((IEnumerable<Port>)(outputPorts.Values)).FirstOrDefault((Func<Port, bool>)(new Func<Port, bool>(obj.<GetOutputPort>b__0)));
					goto IL_0211;
				case 5:
					flowNode2 = this;
					dictionary2 = new Dictionary<string, Port>(StringComparer.Ordinal);
					if (TraceRt.On)
					{
						dictionary3 = dictionary2;
						flowNode3 = flowNode2;
						num = 10;
						continue;
					}
					goto IL_01e4;
				case 6:
					{
						flowNode.outputPorts = dictionary;
						((FlowNode)(this)).RegisterPorts();
						if (((Node)(this)).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler))))
						{
							num = 2;
							continue;
						}
						goto IL_0065;
					}
					IL_0202:
					dictionary = dictionary4;
					flowNode = flowNode4;
					num = 6;
					continue;
					IL_01e4:
					dictionary3 = dictionary2;
					flowNode3 = flowNode2;
					num = 1;
					continue;
					IL_0065:
					num = 0;
					continue;
					IL_0211:
					return value;
				}
				break;
			}
			TraceRt.E0((268643517));
			goto IL_00a1;
		}

		public IEnumerable<Port> GetAllPorts()
		{
			return ((IEnumerable<Port>)(inputPorts.Values)).Concat((IEnumerable<Port>)(outputPorts.Values));
		}

		public IEnumerable<FlowOutput> GetOutputFlowPorts()
		{
			return ((IEnumerable)(outputPorts.Values)).OfType<FlowOutput>();
		}

		public IEnumerable<ValueOutput> GetOutputValuePorts()
		{
			return ((IEnumerable)(outputPorts.Values)).OfType<ValueOutput>();
		}

		public IEnumerable<FlowInput> GetInputFlowPorts()
		{
			return ((IEnumerable)(inputPorts.Values)).OfType<FlowInput>();
		}

		public IEnumerable<ValueInput> GetInputValuePorts()
		{
			return ((IEnumerable)(inputPorts.Values)).OfType<ValueInput>();
		}

		public Port GetFirstInputOfType(Type type)
		{
			int num = 1;
			<>c__DisplayClass58_0 obj = default;
			Func<Port, int> func = default;
			Dictionary<string, Port>.ValueCollection valueCollection = default;
			while (true)
			{
				Dictionary<string, Port>.ValueCollection valueCollection2;
				Func<Port, int> func2;
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass58_0();
					obj.type = type;
					valueCollection2 = inputPorts.Values;
					func2 = <>c.<>9__58_0;
					if (func2 == null)
					{
						func = func2;
						valueCollection = valueCollection2;
						num = 0;
						break;
					}
					goto IL_0069;
				case 0:
					valueCollection2 = valueCollection;
					func2 = (<>c.<>9__58_0 = (Port p) =>
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								num2 = ((!(p is FlowInput)) ? 0 : 2);
								break;
							case 0:
								return 1;
							case 2:
								return 0;
							}
						}
					});
					goto IL_0069;
				case 2:
					{
						return ((IEnumerable<Port>)(((IEnumerable<Port>)(valueCollection)).OrderBy((Func<Port, int>)(func)))).FirstOrDefault((Func<Port, bool>)(new Func<Port, bool>(obj.<GetFirstInputOfType>b__1)));
					}
					IL_0069:
					func = func2;
					valueCollection = valueCollection2;
					num = 2;
					break;
				}
			}
		}

		public Port GetFirstOutputOfType(Type type)
		{
			Dictionary<string, Port>.ValueCollection valueCollection = default;
			<>c__DisplayClass59_0 obj = default;
			Func<Port, int> func = default;
			while (true)
			{
				Dictionary<string, Port>.ValueCollection valueCollection2;
				Func<Port, int> func2;
				switch (num)
				{
				case 2:
					valueCollection2 = valueCollection;
					func2 = (<>c.<>9__59_0 = (Port p) =>
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								return ExprUtility.Xor((-2097817526), (-2097817525));
							default:
								num2 = ((p is FlowInput) ? 1 : 0);
								break;
							case 1:
								return ExprUtility.Multiply((-1691519837), (0));
							}
						}
					});
					goto IL_0069;
				default:
					obj = new <>c__DisplayClass59_0();
					obj.type = type;
					valueCollection2 = outputPorts.Values;
					func2 = <>c.<>9__59_0;
					if (func2 == null)
					{
						func = func2;
						valueCollection = valueCollection2;
						num = 2;
						break;
					}
					goto IL_0069;
				case 1:
					{
						return ((IEnumerable<Port>)(((IEnumerable<Port>)(valueCollection)).OrderBy((Func<Port, int>)(func)))).FirstOrDefault((Func<Port, bool>)(new Func<Port, bool>(obj.<GetFirstOutputOfType>b__1)));
					}
					IL_0069:
					func = func2;
					valueCollection = valueCollection2;
					num = 1;
					break;
				}
			}
		}

		public unsafe void GatherPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 2;
			goto IL_0008;
			IL_0008:
			FlowNode flowNode3 = default;
			Dictionary<string, Port> dictionary3 = default;
			Dictionary<string, Port> dictionary = default;
			FlowNode flowNode = default;
			AFlowNodeHandler aFlowNodeHandler = default;
			while (true)
			{
				FlowNode flowNode4;
				Dictionary<string, Port> dictionary4;
				FlowNode flowNode2;
				Dictionary<string, Port> dictionary2;
				switch (num)
				{
				case 4:
					flowNode3.inputPorts = dictionary3;
					flowNode4 = this;
					dictionary4 = new Dictionary<string, Port>(StringComparer.Ordinal);
					if (TraceRt.On)
					{
						dictionary = dictionary4;
						flowNode = flowNode4;
						num = 0;
						continue;
					}
					goto IL_00ea;
				case 0:
					flowNode4 = flowNode;
					dictionary4 = dictionary;
					TraceRt.WO((dictionary4), (ExprUtility.Add((-1982151593), (1998295069))));
					goto IL_00ea;
				case 2:
					flowNode2 = this;
					dictionary2 = new Dictionary<string, Port>(StringComparer.Ordinal);
					if (TraceRt.On)
					{
						dictionary3 = dictionary2;
						flowNode3 = flowNode2;
						num = 1;
						continue;
					}
					goto IL_00ce;
				case 1:
					flowNode2 = flowNode3;
					dictionary2 = dictionary3;
					TraceRt.WO((dictionary2), (508878114));
					goto IL_00ce;
				case 3:
					{
						flowNode.outputPorts = dictionary;
						try
						{
							num = 2;
														goto __obf_state_71_0;
							__obf_state_71_1:
								((AFlowNodeHandler)(aFlowNodeHandler)).RegisterPorts((FlowNode)(this));
								goto IL_011c;
							__obf_state_71_default:
								((FlowNode)(this)).RegisterPorts();
								if (((Node)(this)).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler))))
								{
									goto __obf_state_71_1;
								}
								goto IL_011c;
							__obf_state_71_0:
								{
									((FlowNode)(this)).ValidateConnections();
									return;
								}
							IL_011c:
								goto __obf_state_71_0;


						}
						finally
						{
							switch (0)
							{
							default:
								((FlowNode)(this)).DeserializeInputPortValues();
								break;
							}
						}
					}
					IL_00ea:
					dictionary = dictionary4;
					flowNode = flowNode4;
					num = 3;
					continue;
					IL_00ce:
					dictionary3 = dictionary2;
					flowNode3 = flowNode2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((31841848));
			goto IL_0051;
		}

		public void ClearPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			FlowNode flowNode3 = default;
			object obj3 = default;
			object obj = default;
			FlowNode flowNode = default;
			while (true)
			{
				FlowNode flowNode4;
				object obj4;
				FlowNode flowNode2;
				object obj2;
				switch (num)
				{
				case 0:
					flowNode3.inputPorts = (Dictionary<string, Port>)obj3;
					flowNode4 = this;
					obj4 = null;
					if (TraceRt.On)
					{
						obj = obj4;
						flowNode = flowNode4;
						num = 5;
						continue;
					}
					goto IL_00dc;
				case 2:
					flowNode2 = flowNode3;
					obj2 = obj3;
					TraceRt.WO((obj2), (53129936));
					goto IL_00c1;
				case 5:
					flowNode4 = flowNode;
					obj4 = obj;
					TraceRt.WO((obj4), (376066838));
					goto IL_00dc;
				case 1:
					flowNode2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						flowNode3 = flowNode2;
						num = 2;
						continue;
					}
					goto IL_00c1;
				case 3:
					{
						flowNode.outputPorts = (Dictionary<string, Port>)obj;
						return;
					}
					IL_00dc:
					obj = obj4;
					flowNode = flowNode4;
					num = 3;
					continue;
					IL_00c1:
					obj3 = obj2;
					flowNode3 = flowNode2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((285265306));
			goto IL_0040;
		}

		protected virtual void RegisterPorts()
		{
		}

		public unsafe override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 2;
			goto IL_0008;
			IL_0008:
			AFlowNodeHandler aFlowNodeHandler = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Node)(this)).TryGetHandler(out *(AFlowNodeHandler*)((UIntPtr)(&aFlowNodeHandler))))
					{
						num = 1;
						continue;
					}
					goto IL_0030;
				case 1:
					((AFlowNodeHandler)(aFlowNodeHandler)).OnGraphStoped((Node)(this));
					goto IL_0030;
				case 3:
					{
						((FlowNode)(this)).prepared = (((byte)(0))) != 0;
						((Node)(this)).OnGraphStoped();
						return;
					}
					IL_0030:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((969978572 ^ 0x279E2E7F));
			goto IL_0038;
		}

		private void ValidateConnections()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00c5;
			IL_00c5:
			num = 3;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			int num2 = default;
			BinderConnection binderConnection = default;
			BinderConnection binderConnection2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					int num5 = num3;
					num3 = num5 - ExprUtility.Xor((-2097817526), (-2097817525));
					if (num5 <= 0)
					{
						return;
					}
					num = 6;
					continue;
				}
				case 3:
					num2 = ((Node)(this)).outConnections.Count;
					goto IL_0158;
				case 1:
					((BinderConnection)(binderConnection)).GatherAndValidateSourcePort();
					goto IL_0158;
				case 6:
					binderConnection2 = ((Node)(this)).inConnections[num3] as BinderConnection;
					if (binderConnection2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_0092;
				case 8:
				{
					int num4 = num2;
					num2 = num4 - (1);
					num = ((num4 <= 0) ? 4 : 5);
					continue;
				}
				case 4:
					num3 = ((Node)(this)).inConnections.Count;
					goto IL_0092;
				case 2:
					((BinderConnection)(binderConnection2)).GatherAndValidateTargetPort();
					goto IL_0092;
				case 5:
					{
						binderConnection = ((Node)(this)).outConnections[num2] as BinderConnection;
						if (binderConnection != null)
						{
							num = 1;
							continue;
						}
						goto IL_0158;
					}
					IL_0158:
					num = 8;
					continue;
					IL_0092:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((439645346));
			goto IL_00c5;
		}

		private void DeserializeInputPortValues()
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
			object obj5 = default;
			Port value = default;
			<>c__DisplayClass65_0 obj3 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_inputPortValues != null)
					{
						goto IL_003b;
					}
					return;
				case 1:
				{
					Dictionary<string, object>.Enumerator enumerator = _inputPortValues.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								object obj4;
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								case 0:
									obj5 = ((ValueInput)(value as ValueInput)).serializedValue;
									num = ((obj5 == null) ? 10 : 11);
									continue;
								case 10:
									obj4 = obj3.pair.Value;
									goto IL_0280;
								case 7:
								{
									object obj = obj2;
									((ValueInput)(value as ValueInput)).serializedValue = (obj);
									break;
								}
								case 6:
									if (!((Port)(value)).type.IsEnum)
									{
										num = 9;
										continue;
									}
									goto IL_00f2;
								case 9:
									if (obj3.pair.Value != null)
									{
										num = 8;
										continue;
									}
									break;
								case 8:
									if (!((Type)(((Port)(value)).type)).RTIsAssignableFrom((Type)(obj3.pair.Value.GetType())))
									{
										break;
									}
									goto IL_00f2;
								default:
									obj3 = new <>c__DisplayClass65_0();
									obj3.<>4__this = this;
									obj3.pair = enumerator.Current;
									value = null;
									if (!inputPorts.TryGetValue(obj3.pair.Key, out value))
									{
										num = 4;
										continue;
									}
									goto IL_0202;
								case 2:
									if (!((Port)(value)).type.IsPrimitive)
									{
										num = 6;
										continue;
									}
									goto IL_00f2;
								case 11:
									obj4 = ReflectUtil.ChangeType((obj3.pair.Value), (Type)(obj5.GetType()));
									goto IL_0280;
								case 4:
									value = ((IEnumerable<Port>)(inputPorts.Values)).FirstOrDefault((Func<Port, bool>)(new Func<Port, bool>(obj3.<DeserializeInputPortValues>b__0)));
									goto IL_0202;
								case 5:
									{
										if (value is ValueInput)
										{
											num = 2;
											continue;
										}
										break;
									}
									IL_0280:
									obj2 = obj4;
									num = 7;
									continue;
									IL_0202:
									num = 5;
									continue;
									IL_00f2:
									num = 0;
									continue;
								}
								break;
							}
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
				}
				}
				break;
				IL_003b:
				num = 1;
			}
			TraceRt.E0((296245817));
			goto IL_001e;
		}

		[Conditional("UNITY_EDITOR")]
		private void RefreshEditorPorts()
		{
		}

		public FlowInput AddFlowInput(string name, string ID, FlowHandler pointer)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((FlowNode)(this)).AddFlowInput((string)(name), (FlowHandler)(pointer), (string)(ID));
			}
			TraceRt.E0((249715429));
			goto IL_0040;
		}

		public unsafe FlowInput AddFlowInput(string name, FlowHandler pointer, string ID = "")
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0051;
			IL_0051:
			num = 1;
			goto IL_0008;
			IL_0008:
			Port port = default;
			FlowInput flowInput = default;
			object obj = default;
			Dictionary<string, Port> dictionary = default;
			while (true)
			{
				Dictionary<string, Port> dictionary2;
				object obj2;
				FlowInput flowInput2;
				switch (num)
				{
				case 1:
					((FlowNode)(this)).QualifyPortNameAndID(ref *(string*)((UIntPtr)(&name)), ref *(string*)((UIntPtr)(&ID)), (IDictionary)(inputPorts));
					dictionary2 = inputPorts;
					obj2 = ID;
					flowInput2 = (FlowInput)(port = new FlowInput(this, name, ID, pointer));
					if (TraceRt.On)
					{
						flowInput = flowInput2;
						obj = obj2;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_00ab;
				case 2:
					dictionary2 = dictionary;
					obj2 = obj;
					flowInput2 = flowInput;
					TraceRt.WS((142591660));
					goto IL_00ab;
				case 3:
					{
						dictionary[(string)obj] = flowInput;
						return (FlowInput)port;
					}
					IL_00ab:
					flowInput = flowInput2;
					obj = obj2;
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((519457745));
			goto IL_0051;
		}

		public unsafe FlowOutput AddFlowOutput(string name, string ID = "")
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			Dictionary<string, Port> dictionary = default;
			object obj = default;
			FlowOutput flowOutput = default;
			Port port = default;
			while (true)
			{
				Dictionary<string, Port> dictionary2;
				object obj2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					dictionary2 = dictionary;
					obj2 = obj;
					flowOutput2 = flowOutput;
					TraceRt.WS((209085807));
					goto IL_00a4;
				case 1:
					((FlowNode)(this)).QualifyPortNameAndID(ref *(string*)((UIntPtr)(&name)), ref *(string*)((UIntPtr)(&ID)), (IDictionary)(outputPorts));
					dictionary2 = outputPorts;
					obj2 = ID;
					flowOutput2 = (FlowOutput)(port = new FlowOutput(this, name, ID));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						obj = obj2;
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_00a4;
				case 3:
					{
						dictionary[(string)obj] = flowOutput;
						return (FlowOutput)port;
					}
					IL_00a4:
					flowOutput = flowOutput2;
					obj = obj2;
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((503247607));
			goto IL_0020;
		}

		public unsafe ValueInput<T> AddValueInput<T>(string name, string ID = "")
		{
			if (TraceRt.On)
			{
				TraceRt.E0((458226532));
			}
			((FlowNode)(this)).QualifyPortNameAndID(ref *(string*)((UIntPtr)(&name)), ref *(string*)((UIntPtr)(&ID)), (IDictionary)(inputPorts));
			Dictionary<string, Port> dictionary = inputPorts;
			string key = ID;
			Port port;
			Port value = (port = new ValueInput<T>(this, name, ID));
			if (TraceRt.On)
			{
				TraceRt.WS((488340819));
			}
			dictionary[key] = value;
			return (ValueInput<T>)port;
		}

		public ValueOutput<T> AddValueOutput<T>(string name, string ID, ValueHandler<T> getter)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((294145614));
			}
			return AddValueOutput(name, getter, ID);
		}

		public unsafe ValueOutput<T> AddValueOutput<T>(string name, ValueHandler<T> getter, string ID = "")
		{
			if (TraceRt.On)
			{
				TraceRt.E0((422304258));
			}
			((FlowNode)(this)).QualifyPortNameAndID(ref *(string*)((UIntPtr)(&name)), ref *(string*)((UIntPtr)(&ID)), (IDictionary)(outputPorts));
			Dictionary<string, Port> dictionary = outputPorts;
			string key = ID;
			Port port;
			Port value = (port = new ValueOutput<T>(this, name, ID, getter));
			if (TraceRt.On)
			{
				TraceRt.WS((203749016));
			}
			dictionary[key] = value;
			return (ValueOutput<T>)port;
		}

		public ValueInput AddValueInput(string name, string ID, Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((FlowNode)(this)).AddValueInput((string)(name), (Type)(type), (string)(ID));
			}
			TraceRt.E0((ExprUtility.Add((1371627859), (-841007171))));
			goto IL_0041;
		}

		public unsafe ValueInput AddValueInput(string name, Type type, string ID = "")
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			Port port = default;
			ValueInput valueInput = default;
			object obj = default;
			Dictionary<string, Port> dictionary = default;
			while (true)
			{
				Dictionary<string, Port> dictionary2;
				object obj2;
				ValueInput valueInput2;
				switch (num)
				{
				case 1:
					((FlowNode)(this)).QualifyPortNameAndID(ref *(string*)((UIntPtr)(&name)), ref *(string*)((UIntPtr)(&ID)), (IDictionary)(inputPorts));
					dictionary2 = inputPorts;
					obj2 = ID;
					valueInput2 = (ValueInput)(port = ValueInput.CreateInstance((Type)(type), (FlowNode)(this), (string)(name), (string)(ID)));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						obj = obj2;
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_00bc;
				case 0:
					dictionary2 = dictionary;
					obj2 = obj;
					valueInput2 = valueInput;
					TraceRt.WS((0x2FACB43D ^ 993258199));
					goto IL_00bc;
				case 3:
					{
						dictionary[(string)obj] = valueInput;
						return (ValueInput)port;
					}
					IL_00bc:
					valueInput = valueInput2;
					obj = obj2;
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((2044362511), (1912044163))));
			goto IL_0029;
		}

		public ValueInput AddValueInput(FieldInfo field)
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
			{
				ValueInput valueInput = ((FlowNode)(this)).AddValueInput((string)(field.Name), (Type)(field.FieldType), (string)(""));
				((ValueInput)(valueInput)).field = (FieldInfo)(field);
				return valueInput;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((2116496415), (653161163))));
			goto IL_0020;
		}

		public ValueOutput AddValueOutput(string name, string ID, Type type, ValueHandlerObject getter)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((FlowNode)(this)).AddValueOutput((string)(name), (Type)(type), (ValueHandlerObject)(getter), (string)(ID));
			}
			TraceRt.E0((54439606));
			goto IL_0040;
		}

		public unsafe ValueOutput AddValueOutput(string name, Type type, ValueHandlerObject getter, string ID = "")
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0046;
			IL_0046:
			num = 3;
			goto IL_000b;
			IL_000b:
			Dictionary<string, Port> dictionary = default;
			object obj = default;
			ValueOutput valueOutput = default;
			Port port = default;
			while (true)
			{
				Dictionary<string, Port> dictionary2;
				object obj2;
				ValueOutput valueOutput2;
				switch (num)
				{
				case 1:
					dictionary2 = dictionary;
					obj2 = obj;
					valueOutput2 = valueOutput;
					TraceRt.WS((156358730));
					goto IL_00b0;
				case 3:
					((FlowNode)(this)).QualifyPortNameAndID(ref *(string*)((UIntPtr)(&name)), ref *(string*)((UIntPtr)(&ID)), (IDictionary)(outputPorts));
					dictionary2 = outputPorts;
					obj2 = ID;
					valueOutput2 = (ValueOutput)(port = ValueOutput.CreateInstance((Type)(type), (FlowNode)(this), (string)(name), (string)(ID), (ValueHandlerObject)(getter)));
					if (TraceRt.On)
					{
						valueOutput = valueOutput2;
						obj = obj2;
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_00b0;
				case 2:
					{
						dictionary[(string)obj] = valueOutput;
						return (ValueOutput)port;
					}
					IL_00b0:
					valueOutput = valueOutput2;
					obj = obj2;
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((134603630));
			goto IL_0046;
		}

		public FlowNode()
		{
		}

		private void QualifyPortNameAndID(ref string name, ref string ID, IDictionary dict)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007a;
			IL_007a:
			num = 5;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!dict.Contains(ID))
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					ID = ((FlowNode)(this)).SPACE;
					goto IL_005e;
				case 5:
					if (string.IsNullOrEmpty(ID))
					{
						num = 4;
						continue;
					}
					goto IL_00d0;
				case 1:
					ID += ((FlowNode)(this)).SPACE;
					goto IL_005e;
				case 0:
					if (string.IsNullOrEmpty(ID))
					{
						num = 6;
						continue;
					}
					return;
				case 4:
					{
						ID = name;
						goto IL_00d0;
					}
					IL_005e:
					num = 2;
					continue;
					IL_00d0:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((256882857));
			goto IL_007a;
		}

		private bool CheckReverseIDEquality(Port port, string requestedID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0095;
			IL_0095:
			num = 6;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 6:
					num = ((((Port)(port)).ID.Trim() == requestedID.Trim()) ? 2 : 5);
					continue;
				case 1:
					num = ((((string)(((Port)(port)).name)).SplitCamelCase().Trim() == requestedID.Trim()) ? 4 : 0);
					continue;
				case 5:
					num = ((!(((Port)(port)).name.Trim() == requestedID.Trim())) ? 1 : 7);
					continue;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((716592175), (918819531))));
			goto IL_0095;
		}

		public void TryAddReflectionBasedRegistrationForObject(object instance)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_01ef;
			IL_01ef:
			num = 7;
			goto IL_000c;
			IL_000c:
			FieldInfo[] array2 = default;
			int num2 = default;
			MethodInfo methodInfo = default;
			MethodInfo[] array = default;
			PropertyInfo propertyInfo = default;
			PropertyInfo[] array3 = default;
			FieldInfo fieldInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					array2 = ((Type)(instance.GetType())).RTGetFields();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0256;
				case 6:
					methodInfo = array[num2];
					if (methodInfo.IsPublic)
					{
						num = 1;
						continue;
					}
					goto IL_01bb;
				case 13:
					((FlowNode)(this)).TryAddPropertyValueOutput((PropertyInfo)(propertyInfo), (instance));
					goto IL_0262;
				case 14:
					num = ((num2 >= array.Length) ? 11 : 6);
					continue;
				case 9:
					if (num2 >= array2.Length)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					((FlowNode)(this)).TryAddMethodFlowInput((MethodInfo)(methodInfo), (instance));
					goto IL_01bb;
				case 15:
					num = ((num2 >= array3.Length) ? 3 : 2);
					continue;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0058;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0256;
				case 11:
					array3 = ((Type)(instance.GetType())).RTGetProperties();
					num2 = 0;
					goto IL_0058;
				case 12:
					num2 += 1;
					goto IL_009e;
				case 2:
					propertyInfo = array3[num2];
					if (propertyInfo.GetGetMethod().IsPublic)
					{
						num = 13;
						continue;
					}
					goto IL_0262;
				case 0:
					fieldInfo = array2[num2];
					if (fieldInfo.IsPublic)
					{
						num = 10;
						continue;
					}
					goto IL_00e4;
				case 10:
					((FlowNode)(this)).TryAddFieldDelegateFlowOutput((FieldInfo)(fieldInfo), (instance));
					((FlowNode)(this)).TryAddFieldDelegateValueInput((FieldInfo)(fieldInfo), (instance));
					goto IL_00e4;
				case 7:
					{
						array = ((Type)(instance.GetType())).RTGetMethods();
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_009e;
					}
					IL_00e4:
					num = 8;
					continue;
					IL_009e:
					num = 14;
					continue;
					IL_0058:
					num = 15;
					continue;
					IL_0262:
					num = 5;
					continue;
					IL_0256:
					num = 9;
					continue;
					IL_01bb:
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E0((355544946));
			goto IL_01ef;
		}

		public FlowInput TryAddMethodFlowInput(MethodInfo method, object instance)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00d3;
			IL_00d3:
			num = 6;
			goto IL_000c;
			IL_000c:
			ParameterInfo[] parameters = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 2:
					if (parameters[0].ParameterType == typeof(Flow))
					{
						num = 3;
						continue;
					}
					goto IL_0163;
				case 3:
				{
					NameAttribute nameAttribute = ((MemberInfo)(method)).RTGetAttribute<NameAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (nameAttribute != null)
					{
						text = nameAttribute.name;
						goto IL_0155;
					}
					num = 1;
					continue;
				}
				case 0:
					if (parameters.Length == (1))
					{
						num = 2;
						continue;
					}
					goto IL_0163;
				case 4:
				{
					string text2 = (string)obj;
					FlowHandler flowHandler = ((MethodInfo)(method)).RTCreateDelegate<FlowHandler>((instance));
					return ((FlowNode)(this)).AddFlowInput((string)(text2), (FlowHandler)(flowHandler), (string)(""));
				}
				case 6:
					parameters = method.GetParameters();
					if (method.ReturnType == typeof(void))
					{
						num = 0;
						continue;
					}
					goto IL_0163;
				case 1:
					{
						text = method.Name;
						goto IL_0155;
					}
					IL_0163:
					return null;
					IL_0155:
					obj = text;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((208388544));
			goto IL_00d3;
		}

		public FlowOutput TryAddFieldDelegateFlowOutput(FieldInfo field, object instance)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 1;
			goto IL_0008;
			IL_0008:
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 2:
					text2 = field.Name;
					goto IL_00da;
				case 3:
				{
					NameAttribute nameAttribute = ((MemberInfo)(field)).RTGetAttribute<NameAttribute>((((byte)(1))) != 0);
					if (nameAttribute == null)
					{
						num = 2;
						continue;
					}
					text2 = nameAttribute.name;
					goto IL_00da;
				}
				case 1:
					if (field.FieldType == typeof(FlowHandler))
					{
						num = 3;
						continue;
					}
					return null;
				case 4:
					{
						string text = (string)obj;
						FlowOutput flowOutput = ((FlowNode)(this)).AddFlowOutput((string)(text), (string)(""));
						field.SetValue(instance, new FlowHandler(flowOutput.Call));
						return flowOutput;
					}
					IL_00da:
					obj = text2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((104162411));
			goto IL_006e;
		}

		public ValueInput TryAddFieldDelegateValueInput(FieldInfo field, object instance)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_020e;
			IL_020e:
			num = 8;
			goto IL_000c;
			IL_000c:
			Dictionary<string, Port> dictionary2 = default;
			object obj3 = default;
			ValueInput valueInput3 = default;
			ValueInput valueInput = default;
			MethodInfo methodInfo = default;
			ParameterInfo[] parameters = default;
			object obj = default;
			while (true)
			{
				Dictionary<string, Port> dictionary;
				object obj2;
				ValueInput valueInput2;
				string text;
				switch (num)
				{
				case 3:
					dictionary = dictionary2;
					obj2 = obj3;
					valueInput2 = valueInput3;
					TraceRt.WS((84772586));
					goto IL_0279;
				case 6:
					dictionary2[(string)obj3] = valueInput3;
					return valueInput;
				case 4:
					methodInfo = ((Type)(field.FieldType)).RTGetMethod((string)("Invoke"));
					parameters = methodInfo.GetParameters();
					if (methodInfo.ReturnType != typeof(void))
					{
						num = 5;
						continue;
					}
					goto IL_028b;
				case 5:
					if (parameters.Length == 0)
					{
						num = 1;
						continue;
					}
					goto IL_028b;
				case 1:
				{
					NameAttribute nameAttribute = ((MemberInfo)(field)).RTGetAttribute<NameAttribute>((((byte)(1))) != 0);
					if (nameAttribute == null)
					{
						num = 0;
						continue;
					}
					text = nameAttribute.name;
					goto IL_0259;
				}
				case 7:
				{
					string text2 = (string)obj;
					Type returnType = methodInfo.ReturnType;
					Type typeFromHandle = typeof(ValueInput<>);
					Type[] array = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = returnType;
					Type type = ((Type)(typeFromHandle)).RTMakeGenericType((array));
					object[] array2 = new object[3];
					array2[0] = instance;
					array2[1] = text2;
					array2[2] = text2;
					valueInput = (ValueInput)Activator.CreateInstance(type, array2);
					Type typeFromHandle2 = typeof(ValueHandler<>);
					Type[] array3 = new Type[1];
					array3[ExprUtility.Multiply((-1691519837), (0))] = returnType;
					Type type2 = ((Type)(typeFromHandle2)).RTMakeGenericType((array3));
					Delegate value = ((MethodInfo)(((Type)(valueInput.GetType())).RTGetMethod((string)("get_value")))).RTCreateDelegate((Type)(type2), (valueInput));
					field.SetValue(instance, value);
					dictionary = inputPorts;
					obj2 = text2;
					valueInput2 = valueInput;
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						obj3 = obj2;
						dictionary2 = dictionary;
						num = 3;
						continue;
					}
					goto IL_0279;
				}
				case 0:
					text = field.Name;
					goto IL_0259;
				case 8:
					{
						if (((Type)(typeof(Delegate))).RTIsAssignableFrom((Type)(field.FieldType)))
						{
							num = 4;
							continue;
						}
						goto IL_028b;
					}
					IL_0279:
					valueInput3 = valueInput2;
					obj3 = obj2;
					dictionary2 = dictionary;
					num = 6;
					continue;
					IL_028b:
					return null;
					IL_0259:
					obj = text;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((424387987));
			goto IL_020e;
		}

		public ValueOutput TryAddPropertyValueOutput(PropertyInfo prop, object instance)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0156;
			IL_0156:
			num = 5;
			goto IL_000c;
			IL_000c:
			Dictionary<string, Port> dictionary = default;
			object obj = default;
			ValueOutput valueOutput = default;
			object obj2 = default;
			Port port = default;
			while (true)
			{
				Dictionary<string, Port> dictionary2;
				object obj4;
				ValueOutput valueOutput3;
				string text;
				switch (num)
				{
				case 0:
					dictionary2 = dictionary;
					obj4 = obj;
					valueOutput3 = valueOutput;
					TraceRt.WS((348401297));
					goto IL_0207;
				case 2:
				{
					string text2 = (string)obj2;
					Type typeFromHandle = typeof(ValueHandler<>);
					Type[] array = new Type[1];
					array[0] = prop.PropertyType;
					Type type = ((Type)(typeFromHandle)).RTMakeGenericType((array));
					Delegate obj3 = ((MethodInfo)(((PropertyInfo)(prop)).RTGetGetMethod())).RTCreateDelegate((Type)(type), (instance));
					Type typeFromHandle2 = typeof(ValueOutput<>);
					Type[] array2 = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
					array2[0] = prop.PropertyType;
					Type type2 = ((Type)(typeFromHandle2)).RTMakeGenericType((array2));
					object[] array3 = new object[4];
					array3[0] = this;
					array3[ExprUtility.Xor((-2097817526), (-2097817525))] = text2;
					array3[2] = text2;
					array3[3] = obj3;
					ValueOutput valueOutput2 = (ValueOutput)Activator.CreateInstance(type2, array3);
					dictionary2 = outputPorts;
					obj4 = text2;
					valueOutput3 = (ValueOutput)(port = valueOutput2);
					if (TraceRt.On)
					{
						valueOutput = valueOutput3;
						obj = obj4;
						dictionary = dictionary2;
						num = 0;
						continue;
					}
					goto IL_0207;
				}
				case 6:
					text = prop.Name;
					goto IL_01e7;
				case 1:
				{
					NameAttribute nameAttribute = ((MemberInfo)(prop)).RTGetAttribute<NameAttribute>((((byte)(1))) != 0);
					if (nameAttribute == null)
					{
						num = 6;
						continue;
					}
					text = nameAttribute.name;
					goto IL_01e7;
				}
				case 5:
					if (prop.CanRead)
					{
						num = 1;
						continue;
					}
					return null;
				case 3:
					{
						dictionary[(string)obj] = valueOutput;
						return (ValueOutput)port;
					}
					IL_01e7:
					obj2 = text;
					num = 2;
					continue;
					IL_0207:
					valueOutput = valueOutput3;
					obj = obj4;
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((306082572));
			goto IL_0156;
		}

		private void TryRemovePortIfMissingAndClean(Port port)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00ee;
			IL_00ee:
			num = 10;
			goto IL_000b;
			IL_000b:
			Dictionary<string, Port> dictionary3 = default;
			object obj3 = default;
			object obj = default;
			Dictionary<string, Port> dictionary = default;
			while (true)
			{
				Dictionary<string, Port> dictionary2;
				object obj2;
				Dictionary<string, Port> dictionary4;
				object obj4;
				switch (num)
				{
				case 12:
					dictionary3.Remove((string)obj3);
					goto IL_0135;
				case 3:
					if (((Port)(port)).bindStatus == (Port.BindStatus)(1))
					{
						num = 5;
						continue;
					}
					goto IL_0135;
				case 4:
					if (((Port)(port)).IsOutputPort())
					{
						num = 11;
						continue;
					}
					goto IL_0135;
				case 10:
					if (((Port)(port)).connections == 0)
					{
						num = 3;
						continue;
					}
					return;
				case 11:
					dictionary2 = outputPorts;
					obj2 = ((Port)(port)).ID;
					if (TraceRt.On)
					{
						obj3 = obj2;
						dictionary3 = dictionary2;
						num = 6;
						continue;
					}
					goto IL_01f9;
				case 1:
					dictionary4 = inputPorts;
					obj4 = ((Port)(port)).ID;
					if (TraceRt.On)
					{
						obj = obj4;
						dictionary = dictionary4;
						num = 8;
						continue;
					}
					goto IL_01de;
				case 8:
					dictionary4 = dictionary;
					obj4 = obj;
					TraceRt.WS((105038515));
					goto IL_01de;
				case 0:
					if (((Port)(port)).bindStatus == (Port.BindStatus)2)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					dictionary2 = dictionary3;
					obj2 = obj3;
					TraceRt.WS((501989762));
					goto IL_01f9;
				case 2:
					dictionary.Remove((string)obj);
					goto IL_012a;
				case 7:
					((Port)(port)).FlagValid();
					return;
				case 5:
					{
						if (((Port)(port)).IsInputPort())
						{
							num = 1;
							continue;
						}
						goto IL_012a;
					}
					IL_0135:
					num = 0;
					continue;
					IL_012a:
					num = 4;
					continue;
					IL_01de:
					obj = obj4;
					dictionary = dictionary4;
					num = 2;
					continue;
					IL_01f9:
					obj3 = obj2;
					dictionary3 = dictionary2;
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E0((136336477));
			goto IL_00ee;
		}

		public virtual Type GetNodeWildDefinitionType()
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
				return ((Type)(GetType())).GetFirstGenericParameterConstraintType();
			}
			TraceRt.E0((442677206));
			goto IL_002f;
		}

		public unsafe static Type TryGetNewGenericTypeForWild(Type wildType, Type currentType, Type targetType, Type content, Type context)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_010c;
			IL_010c:
			num = 3;
			goto IL_000c;
			IL_000c:
			Type type3 = default;
			Type type4 = default;
			Type type2 = default;
			Type[] array = default;
			Type type8 = default;
			Type type5 = default;
			int num3 = default;
			int num7 = default;
			Type type7 = default;
			Type type6 = default;
			int num6 = default;
			while (true)
			{
				int num4;
				int num2;
				Type type;
				switch (num)
				{
				case 6:
					if (((Type)(context)).TryMakeGeneric((Type)(type3), out *(Type*)((UIntPtr)(&type4))))
					{
						type3 = type4;
					}
					return type3;
				case 11:
					if (type2 == wildType)
					{
						num = 9;
						continue;
					}
					goto IL_02c2;
				case 15:
					if (array.Length == (1))
					{
						num = 11;
						continue;
					}
					goto IL_02c2;
				case 9:
					type8 = ((Type)(targetType)).GetEnumerableElementType();
					type5 = ((Type)(currentType)).GetEnumerableElementType();
					num = ((type8 != null) ? 12 : 8);
					continue;
				case 12:
					num4 = ((type5 != null) ? 1 : 0);
					goto IL_027a;
				case 18:
					num2 = num3;
					type = type5;
					goto IL_02a4;
				case 10:
				{
					int num8 = num7;
					currentType = type7;
					type6 = ((num8 == 0) ? targetType : type8);
					num = 17;
					continue;
				}
				case 3:
					if (!(wildType == null))
					{
						num = 14;
						continue;
					}
					goto IL_0278;
				case 14:
					if (content.IsGenericType)
					{
						num = 0;
						continue;
					}
					goto IL_0278;
				case 1:
					if (type2.IsGenericType)
					{
						num = 7;
						continue;
					}
					goto IL_0225;
				case 13:
					type3 = null;
					if (((Type)(content)).TryMakeGeneric((Type)(targetType), out *(Type*)((UIntPtr)(&type3))))
					{
						num = 6;
						continue;
					}
					goto IL_02c2;
				case 17:
					targetType = type6;
					if (currentType == wildType)
					{
						num = 4;
						continue;
					}
					goto IL_02c2;
				case 16:
				{
					int num5 = num6;
					if (num5 == 0)
					{
						num3 = num5;
						num = 5;
					}
					else
					{
						num3 = num5;
						num = 18;
					}
					continue;
				}
				case 4:
					if (targetType != currentType)
					{
						num = 13;
						continue;
					}
					goto IL_02c2;
				case 8:
					num4 = 0;
					goto IL_027a;
				case 0:
					array = ((Type)(content)).RTGetGenericArguments();
					type2 = ((IEnumerable<Type>)(array)).FirstOrDefault();
					if (type2 != wildType)
					{
						num = 1;
						continue;
					}
					goto IL_0225;
				case 7:
					return FlowNode.TryGetNewGenericTypeForWild((Type)(wildType), (Type)(currentType), (Type)(targetType), (Type)(type2), (Type)(content));
				case 5:
					{
						num2 = num3;
						type = currentType;
						goto IL_02a4;
					}
					IL_02c2:
					return null;
					IL_02a4:
					type7 = type;
					num7 = num2;
					num = 10;
					continue;
					IL_027a:
					num6 = num4;
					num = 16;
					continue;
					IL_0225:
					num = 15;
					continue;
					IL_0278:
					return null;
				}
				break;
			}
			TraceRt.E0((286205273));
			goto IL_010c;
		}

		public unsafe static MethodInfo TryGetNewGenericMethodForWild(Type wildType, Type currentType, Type targetType, MethodInfo content)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0193;
			IL_0193:
			num = 14;
			goto IL_000c;
			IL_000c:
			int num5 = default;
			Type type = default;
			Type type3 = default;
			Type type5 = default;
			MethodInfo result = default;
			int num7 = default;
			Type type6 = default;
			Type type4 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				Type type2;
				int num2;
				switch (num)
				{
				case 13:
					num4 = num5;
					type2 = type;
					goto IL_021f;
				case 12:
				{
					Type[] array = ((MethodInfo)(content)).RTGetGenericArguments();
					type3 = ((IEnumerable<Type>)(array)).FirstOrDefault();
					if (array.Length == (1))
					{
						num = 4;
						continue;
					}
					goto IL_023d;
				}
				case 4:
					if (type3 == wildType)
					{
						num = 10;
						continue;
					}
					goto IL_023d;
				case 10:
					type5 = ((Type)(targetType)).GetEnumerableElementType();
					type = ((Type)(currentType)).GetEnumerableElementType();
					num = ((!(type5 != null)) ? 7 : 2);
					continue;
				case 9:
					if (((MethodInfo)(content)).TryMakeGeneric((Type)(targetType), out *(MethodInfo*)((UIntPtr)(&result))))
					{
						return result;
					}
					goto IL_023d;
				case 1:
				{
					int num8 = num7;
					currentType = type6;
					type4 = ((num8 != 0) ? type5 : targetType);
					num = 11;
					continue;
				}
				case 6:
					if (targetType != currentType)
					{
						num = 9;
						continue;
					}
					goto IL_023d;
				case 11:
					targetType = type4;
					if (currentType == wildType)
					{
						num = 6;
						continue;
					}
					goto IL_023d;
				case 14:
					if (!(wildType == null))
					{
						num = 0;
						continue;
					}
					goto IL_00c1;
				case 5:
					num4 = num5;
					type2 = currentType;
					goto IL_021f;
				case 8:
				{
					int num6 = num3;
					if (num6 == 0)
					{
						num5 = num6;
						num = 5;
					}
					else
					{
						num5 = num6;
						num = 13;
					}
					continue;
				}
				case 0:
					if (content.IsGenericMethod)
					{
						num = 12;
						continue;
					}
					goto IL_00c1;
				case 2:
					num2 = ((type != null) ? 1 : 0);
					goto IL_01f5;
				case 7:
					{
						num2 = 0;
						goto IL_01f5;
					}
					IL_01f5:
					num3 = num2;
					num = 8;
					continue;
					IL_023d:
					return null;
					IL_00c1:
					return null;
					IL_021f:
					type6 = type2;
					num7 = num4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1557865732), (1250034223))));
			goto IL_0193;
		}
	}
}
