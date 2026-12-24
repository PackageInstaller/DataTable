namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[MemoryPackable(GenerateType.Object)]
	public class BehaviourTree : Graph, IMemoryPackable<BehaviourTree>, IMemoryPackFormatterRegister
	{
		[Serializable]
		[MemoryPackable(GenerateType.Object)]
		public class DerivedSerializationData : IMemoryPackable<DerivedSerializationData>, IMemoryPackFormatterRegister
		{
			[Preserve]
			private sealed class DerivedSerializationDataFormatter : MemoryPackFormatter<DerivedSerializationData>
			{
				[Preserve]
				public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DerivedSerializationData value)
				{
					DerivedSerializationData.Serialize(ref writer, ref value);
				}

				[Preserve]
				public unsafe override void Deserialize(ref MemoryPackReader reader, ref DerivedSerializationData value)
				{
					BehaviourTree.DerivedSerializationData.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BehaviourTree.DerivedSerializationData?*)((UIntPtr)Unsafe.AsPointer(ref value)));
				}
			}

			[fsSerializeAs("repeat")]
			[MemoryPackOrder(0)]
			public bool repeat;

			[fsSerializeAs("updateInterval")]
			[MemoryPackOrder(1)]
			public FP updateInterval;

			static DerivedSerializationData()
			{
				BehaviourTree.DerivedSerializationData.RegisterFormatter();
			}

			[Preserve]
			public static void RegisterFormatter()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (!MemoryPackFormatterProvider.IsRegistered<BehaviourTree.DerivedSerializationData[]>())
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<BehaviourTree.DerivedSerializationData[]>)(new ArrayFormatter<DerivedSerializationData>()));
						return;
					default:
						if (!MemoryPackFormatterProvider.IsRegistered<BehaviourTree.DerivedSerializationData>())
						{
							num = 3;
							continue;
						}
						break;
					case 3:
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<BehaviourTree.DerivedSerializationData>)(new DerivedSerializationDataFormatter()));
						break;
					}
					num = 0;
				}
			}

			[Preserve]
			public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DerivedSerializationData? value) where TBufferWriter : class, IBufferWriter<byte>
			{
				if (value == null)
				{
					writer.WriteNullObjectHeader();
					return;
				}
				byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
				writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.repeat, in value.updateInterval);
			}

			[Preserve]
			public unsafe static void Deserialize(ref MemoryPackReader reader, ref DerivedSerializationData? value)
			{
				int num = 12;
				byte b = default;
				byte b2 = default;
				bool flag = default;
				FP fP = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 11:
						num = ((b <= b2) ? 23 : 20);
						break;
					case 24:
						value.repeat = flag;
						value.updateInterval = fP;
						return;
					case 1:
						value = new DerivedSerializationData();
						num = (MemoryPackSerializer.release ? 21 : 10);
						break;
					case 19:
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
						_ = 2;
						goto IL_02a9;
					case 21:
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 14;
							break;
						}
						goto IL_02b5;
					case 17:
						if (2 <= b)
						{
							num = 5;
							break;
						}
						return;
					case 15:
						if (value != null)
						{
							goto IL_0126;
						}
						goto IL_0345;
					case 10:
						if ((1) <= b)
						{
							num = 3;
							break;
						}
						goto IL_0396;
					case 6:
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, FP>(out *(bool*)((UIntPtr)(&flag)), out *(FP*)((UIntPtr)(&fP)));
						goto IL_0345;
					case 4:
						b2 = (byte)num2;
						num = ((b == b2) ? 13 : 11);
						break;
					case 8:
						if (2 <= b)
						{
							num = 2;
							break;
						}
						return;
					case 13:
						num = ((value != null) ? 25 : 6);
						break;
					case 20:
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DerivedSerializationData)), ((b2)), ((b)));
						return;
					default:
						if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num2 = (MemoryPackSerializer.release ? 2 : 2);
							num = 4;
						}
						else
						{
							num = 7;
						}
						break;
					case 5:
						value.updateInterval = fP;
						return;
					case 22:
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
						if (b != 2)
						{
						}
						goto IL_02a9;
					case 9:
						flag = value.repeat;
						fP = value.updateInterval;
						goto IL_00f0;
					case 23:
						num = ((value == null) ? 16 : 9);
						break;
					case 7:
						value = null;
						return;
					case 3:
						value.repeat = flag;
						goto IL_0396;
					case 18:
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						if (b != (1))
						{
							num = 19;
							break;
						}
						goto IL_02a9;
					case 25:
						flag = value.repeat;
						fP = value.updateInterval;
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
						goto IL_0126;
					case 14:
						value.repeat = flag;
						goto IL_02b5;
					case 0:
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 22;
							break;
						}
						goto IL_02a9;
					case 16:
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						fP = default;
						goto IL_00f0;
					case 2:
						{
							value.updateInterval = fP;
							return;
						}
						IL_02a9:
						num = 15;
						break;
						IL_00f0:
						if (b != 0)
						{
							num = ((!MemoryPackSerializer.release) ? 0 : 18);
							break;
						}
						goto IL_02a9;
						IL_0396:
						num = 8;
						break;
						IL_0126:
						num = 24;
						break;
						IL_0345:
						num = 1;
						break;
						IL_02b5:
						num = 17;
						break;
					}
				}
			}
		}

		[Preserve]
		private sealed class BehaviourTreeFormatter : MemoryPackFormatter<BehaviourTree>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BehaviourTree value)
			{
				BehaviourTree.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BehaviourTree value)
			{
				BehaviourTree.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BehaviourTree?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[NonSerialized]
		public bool repeat = (byte)(1) != 0;

		[NonSerialized]
		public FP updateInterval = (FP)(0);

		[CompilerGenerated]
		private static Action<BehaviourTree, Status> m_onRootStatusChanged;

		private FP intervalCounter;

		private Status _rootStatus = (Status)3;

		public Status rootStatus
		{
			get
			{
				return _rootStatus;
			}
			private set
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_0008;
				}
				goto IL_0095;
				IL_0095:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num3 = default;
				BehaviourTree behaviourTree2 = default;
				while (true)
				{
					BehaviourTree behaviourTree;
					int num2;
					switch (num)
					{
					case 4:
						behaviourTree = this;
						num2 = (int)value;
						if (TraceRt.On)
						{
							num3 = num2;
							behaviourTree2 = behaviourTree;
							num = 1;
							continue;
						}
						goto IL_00cf;
					case 3:
						BehaviourTree.m_onRootStatusChanged(this, value);
						return;
					case 2:
						behaviourTree2._rootStatus = (Status)num3;
						if (BehaviourTree.m_onRootStatusChanged != null)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						behaviourTree = behaviourTree2;
						num2 = TraceRt.WI((num3), (0x2C0EB255 ^ 676403479));
						goto IL_00cf;
					case 0:
						{
							if (_rootStatus != value)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_00cf:
						num3 = num2;
						behaviourTree2 = behaviourTree;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((430065398));
				goto IL_0095;
			}
		}

		public override Type baseNodeType => typeof(BTNode);

		public override bool requiresAgent => (byte)(0) != 0;

		public override bool requiresPrimeNode => (byte)(1) != 0;

		public override bool isTree => (byte)(1) != 0;

		public override bool allowBlackboardOverrides => (byte)(1) != 0;

		public sealed override bool canAcceptVariableDrops => (byte)(0) != 0;

		public override PlanarDirection flowDirection => (PlanarDirection)(1);

		public static event Action<BehaviourTree, Status> onRootStatusChanged
		{
			[CompilerGenerated]
			add
			{
				Action<BehaviourTree, Status> action = BehaviourTree.m_onRootStatusChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action<BehaviourTree, Status> action2 = action;
					Action<BehaviourTree, Status> value2 = (Action<BehaviourTree, Status>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref BehaviourTree.m_onRootStatusChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<BehaviourTree, Status> action = BehaviourTree.m_onRootStatusChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action<BehaviourTree, Status> action2 = action;
					Action<BehaviourTree, Status> value2 = (Action<BehaviourTree, Status>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref BehaviourTree.m_onRootStatusChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public override object OnDerivedDataSerialization()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0060;
			IL_0060:
			num = 3;
			goto IL_000b;
			IL_000b:
			DerivedSerializationData derivedSerializationData4 = default;
			DerivedSerializationData derivedSerializationData5 = default;
			int num2 = default;
			DerivedSerializationData derivedSerializationData = default;
			DerivedSerializationData derivedSerializationData2 = default;
			FP fP = default;
			while (true)
			{
				DerivedSerializationData derivedSerializationData7;
				DerivedSerializationData derivedSerializationData8;
				int num3;
				DerivedSerializationData derivedSerializationData3;
				DerivedSerializationData derivedSerializationData6;
				FP fP2;
				switch (num)
				{
				case 2:
					derivedSerializationData7 = derivedSerializationData4;
					derivedSerializationData8 = derivedSerializationData5;
					num3 = TraceRt.WI((num2), (321576212));
					goto IL_00ce;
				case 3:
					derivedSerializationData7 = new DerivedSerializationData();
					derivedSerializationData8 = derivedSerializationData7;
					num3 = (repeat ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						derivedSerializationData5 = derivedSerializationData8;
						derivedSerializationData4 = derivedSerializationData7;
						num = 2;
						continue;
					}
					goto IL_00ce;
				case 4:
					derivedSerializationData3 = derivedSerializationData;
					derivedSerializationData6 = derivedSerializationData2;
					fP2 = __TraceHelpers.W_FP((fP), (446017866));
					goto IL_00ed;
				case 0:
					derivedSerializationData3 = derivedSerializationData4;
					derivedSerializationData5.repeat = (byte)num2 != 0;
					derivedSerializationData6 = derivedSerializationData3;
					fP2 = updateInterval;
					if (TraceRt.On)
					{
						fP = fP2;
						derivedSerializationData2 = derivedSerializationData6;
						derivedSerializationData = derivedSerializationData3;
						num = 4;
						continue;
					}
					goto IL_00ed;
				case 5:
					{
						DerivedSerializationData result = derivedSerializationData;
						derivedSerializationData2.updateInterval = fP;
						return result;
					}
					IL_00ed:
					fP = fP2;
					derivedSerializationData2 = derivedSerializationData6;
					derivedSerializationData = derivedSerializationData3;
					num = 5;
					continue;
					IL_00ce:
					num2 = num3;
					derivedSerializationData5 = derivedSerializationData8;
					derivedSerializationData4 = derivedSerializationData7;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1600220568), (1194760935))));
			goto IL_0060;
		}

		public override void OnDerivedDataDeserialization(object data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00a2;
			IL_00a2:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			BehaviourTree behaviourTree4 = default;
			FP fP2 = default;
			BehaviourTree behaviourTree2 = default;
			while (true)
			{
				BehaviourTree behaviourTree3;
				int num2;
				BehaviourTree behaviourTree;
				FP fP;
				switch (num)
				{
				case 0:
					if (data is DerivedSerializationData)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					behaviourTree3 = this;
					num2 = (((DerivedSerializationData)data).repeat ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						behaviourTree4 = behaviourTree3;
						num = 1;
						continue;
					}
					goto IL_00ea;
				case 4:
					behaviourTree4.repeat = (byte)num3 != 0;
					behaviourTree = this;
					fP = ((DerivedSerializationData)data).updateInterval;
					if (TraceRt.On)
					{
						fP2 = fP;
						behaviourTree2 = behaviourTree;
						num = 5;
						continue;
					}
					goto IL_0105;
				case 6:
					behaviourTree2.updateInterval = fP2;
					return;
				case 1:
					behaviourTree3 = behaviourTree4;
					num2 = TraceRt.WI((num3), (139635869));
					goto IL_00ea;
				case 5:
					{
						behaviourTree = behaviourTree2;
						fP = __TraceHelpers.W_FP((fP2), (85527614));
						goto IL_0105;
					}
					IL_00ea:
					num3 = num2;
					behaviourTree4 = behaviourTree3;
					num = 4;
					continue;
					IL_0105:
					fP2 = fP;
					behaviourTree2 = behaviourTree;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((44048241));
			goto IL_00a2;
		}

		protected override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0062:
			num = 2;
			goto IL_0008;
			IL_0008:
			FP fP = default;
			BehaviourTree behaviourTree = default;
			while (true)
			{
				BehaviourTree behaviourTree2;
				FP fP2;
				switch (num)
				{
				case 2:
					behaviourTree2 = this;
					fP2 = updateInterval;
					if (TraceRt.On)
					{
						fP = fP2;
						behaviourTree = behaviourTree2;
						num = 0;
						continue;
					}
					goto IL_0090;
				case 0:
					behaviourTree2 = behaviourTree;
					fP2 = __TraceHelpers.W_FP((fP), (441978177));
					goto IL_0090;
				case 1:
					{
						behaviourTree.intervalCounter = fP;
						((BehaviourTree)(this)).rootStatus = (Status)((int)((Node)(((Graph)(this)).primeNode)).status);
						return;
					}
					IL_0090:
					fP = fP2;
					behaviourTree = behaviourTree2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-331357781), (-486476189))));
			goto IL_0062;
		}

		protected override void OnGraphUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 10;
			goto IL_0008;
			IL_0008:
			BehaviourTree behaviourTree2 = default;
			FP fP2 = default;
			BehaviourTree behaviourTree3 = default;
			FP fP3 = default;
			while (true)
			{
				BehaviourTree behaviourTree4;
				FP fP4;
				BehaviourTree behaviourTree;
				FP fP;
				switch (num)
				{
				case 7:
					((Graph)(this)).Stop((((((BehaviourTree)(this)).rootStatus == (Status)(1)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0191;
				case 8:
					behaviourTree2.intervalCounter = fP2;
					return;
				case 3:
					if ((updateInterval) > ((FP)(0)))
					{
						num = 9;
						continue;
					}
					return;
				case 6:
					behaviourTree4 = behaviourTree3;
					fP4 = __TraceHelpers.W_FP((fP3), (409644433));
					goto IL_01f3;
				case 2:
					if (!repeat)
					{
						num = 7;
						continue;
					}
					goto IL_0191;
				case 10:
					if ((intervalCounter) >= (updateInterval))
					{
						num = 0;
						continue;
					}
					goto IL_0191;
				case 0:
					behaviourTree4 = this;
					fP4 = (FP)(ExprUtility.Multiply((-1691519837), (0)));
					if (TraceRt.On)
					{
						fP3 = fP4;
						behaviourTree3 = behaviourTree4;
						num = 6;
						continue;
					}
					goto IL_01f3;
				case 1:
					behaviourTree3.intervalCounter = fP3;
					if (((BehaviourTree)(this)).Tick((IUniAgent)(((Graph)(this)).agent), (IBlackboard)(((Graph)(this)).blackboard)) != (Status)2)
					{
						num = 2;
						continue;
					}
					goto IL_0191;
				case 5:
					behaviourTree = behaviourTree2;
					fP = __TraceHelpers.W_FP((fP2), (23197218));
					goto IL_020e;
				case 9:
					{
						behaviourTree = this;
						fP = (intervalCounter) + (((Graph)(this)).deltaTime);
						if (TraceRt.On)
						{
							fP2 = fP;
							behaviourTree2 = behaviourTree;
							num = 5;
							continue;
						}
						goto IL_020e;
					}
					IL_01f3:
					fP3 = fP4;
					behaviourTree3 = behaviourTree4;
					num = 1;
					continue;
					IL_020e:
					fP2 = fP;
					behaviourTree2 = behaviourTree;
					num = 8;
					continue;
					IL_0191:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((379460936));
			goto IL_003c;
		}

		private Status Tick(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0092;
			IL_0092:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((BehaviourTree)(this)).rootStatus != (Status)2)
					{
						num = 0;
						continue;
					}
					goto IL_002b;
				case 0:
					((Node)(((Graph)(this)).primeNode)).Reset((((byte)(1))) != 0);
					goto IL_002b;
				case 1:
					{
						Status result;
						((BehaviourTree)(this)).rootStatus = (Status)((int)(result = ((Node)(((Graph)(this)).primeNode)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard))));
						return result;
					}
					IL_002b:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((0x782A408B ^ 1832475939));
			goto IL_0092;
		}

		static BehaviourTree()
		{
			BehaviourTree.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<BehaviourTree[]>())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BehaviourTree[]>)(new ArrayFormatter<BehaviourTree>()));
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BehaviourTree>)(new BehaviourTreeFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<BehaviourTree>())
					{
						num = 1;
						continue;
					}
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BehaviourTree? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BehaviourTree? obj = value;
			if (obj != null)
			{
				((Graph)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.name);
			writer.WritePackable(in value._graphSource);
			writer.WriteUnmanaged(in value._graphId, in value._graphCurIndex, in value._nodeCurIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BehaviourTree? value)
		{
			int num = 8;
			byte b = default;
			int num3 = default;
			int nodeCurIndex = default;
			int graphCurIndex = default;
			int num2 = default;
			GraphSource graphSource = default;
			BehaviourTree behaviourTree = default;
			byte b2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 16;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 5 : 5);
					num = 4;
					break;
				case 20:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_011c;
				case 45:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_06ba;
				case 12:
					value._graphCurIndex = graphCurIndex;
					goto IL_0602;
				case 36:
					value.name = text;
					goto IL_060e;
				case 37:
					value._graphId = num2;
					goto IL_053a;
				case 38:
					return;
				case 41:
					value.name = text;
					goto IL_011c;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					_ = 5;
					goto IL_05d1;
				case 25:
					num = ((value != null) ? 26 : 32);
					break;
				case 35:
					value._graphSource = graphSource;
					goto IL_01a9;
				case 6:
					text = null;
					graphSource = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					graphCurIndex = 0;
					nodeCurIndex = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0546;
				case 9:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0602;
				case 39:
				{
					BehaviourTree? obj = value;
					if (obj == null)
					{
						behaviourTree = obj;
						num = 38;
					}
					else
					{
						behaviourTree = obj;
						num = 21;
					}
					break;
				}
				case 27:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_060e;
				case 23:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_06ba;
				case 18:
					value = new BehaviourTree();
					num = (MemoryPackSerializer.release ? 27 : 20);
					break;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_05d1;
				case 16:
					value = null;
					goto IL_06ba;
				case 0:
					value._graphCurIndex = graphCurIndex;
					goto IL_0295;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BehaviourTree)), ((b2)), ((b)));
					goto IL_06ba;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 42;
						break;
					}
					goto IL_05d1;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_05d1;
				case 22:
					num = ((value == null) ? 6 : 44);
					break;
				case 26:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_03fa;
				case 2:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0104;
				case 3:
					value._graphId = num2;
					goto IL_0641;
				case 11:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_05d1;
				case 33:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_06ba;
				case 15:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_053a;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 46 : 25);
					break;
				case 1:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_01a9;
				case 34:
					if (value == null)
					{
						goto IL_01ec;
					}
					goto IL_03fa;
				case 17:
					value._graphSource = graphSource;
					goto IL_0104;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_05d1;
				case 46:
					num = ((b <= b2) ? 22 : 5);
					break;
				case 7:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0641;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_05d1;
				case 40:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_06ba;
				case 10:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_05d1;
				case 32:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphCurIndex)), out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_01ec;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_05d1;
				case 44:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_0546;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					if (b != 5)
					{
					}
					goto IL_05d1;
				case 19:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_06ba;
				case 31:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0295;
				case 21:
					{
						((Graph)(behaviourTree)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_053a:
					num = 31;
					break;
					IL_060e:
					num = 1;
					break;
					IL_0602:
					num = 40;
					break;
					IL_01ec:
					num = 18;
					break;
					IL_0546:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 10);
						break;
					}
					goto IL_05d1;
					IL_06ba:
					num = 39;
					break;
					IL_0641:
					num = 9;
					break;
					IL_01a9:
					num = 15;
					break;
					IL_0104:
					num = 7;
					break;
					IL_03fa:
					num = 33;
					break;
					IL_011c:
					num = 2;
					break;
					IL_0295:
					num = 23;
					break;
					IL_05d1:
					num = 34;
					break;
				}
			}
		}
	}
}
