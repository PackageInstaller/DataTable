namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Parallel", 8)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Composites")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes all children simultaneously and return Success or Failure depending on the selected Policy.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Parallel", false, "")]
	[Color("ff64cb", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class Parallel : BTComposite, IMemoryPackable<Parallel>, IMemoryPackFormatterRegister
	{
		public enum ParallelPolicy
		{
			FirstFailure,
			FirstSuccess,
			FirstSuccessOrFailure
		}

		[Preserve]
		private sealed class ParallelFormatter : MemoryPackFormatter<Parallel>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Parallel value)
			{
				Parallel.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Parallel value)
			{
				Parallel.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Parallel?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("policy")]
		[MemoryPackOrder(0)]
		public ParallelPolicy policy;

		[fsSerializeAs("dynamic")]
		[MemoryPackOrder(1)]
		public bool dynamic;

		private bool[] finishedConnections;

		private int finishedConnectionsCount;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 1;
			goto IL_0008;
			IL_0008:
			bool[] array2 = default;
			Parallel parallel4 = default;
			int num2 = default;
			Parallel parallel = default;
			while (true)
			{
				Parallel parallel3;
				bool[] array;
				Parallel parallel2;
				int num3;
				switch (num)
				{
				case 1:
					parallel3 = this;
					array = new bool[((Node)(this)).outConnections.Count];
					if (TraceRt.On)
					{
						array2 = array;
						parallel4 = parallel3;
						num = 3;
						continue;
					}
					goto IL_00d2;
				case 0:
					parallel4.finishedConnections = array2;
					parallel2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						parallel = parallel2;
						num = 2;
						continue;
					}
					goto IL_00ed;
				case 3:
					parallel3 = parallel4;
					array = array2;
					TraceRt.WO((array), (0x272A4A2E ^ 767043435));
					goto IL_00d2;
				case 2:
					parallel2 = parallel;
					num3 = TraceRt.WI((num2), (137352063));
					goto IL_00ed;
				case 4:
					{
						parallel.finishedConnectionsCount = num2;
						return;
					}
					IL_00d2:
					array2 = array;
					parallel4 = parallel3;
					num = 0;
					continue;
					IL_00ed:
					num2 = num3;
					parallel = parallel2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((289571168));
			goto IL_0086;
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 26;
				goto IL_000c;
			}
			goto IL_0133;
			IL_0133:
			num = 0;
			goto IL_000c;
			IL_000c:
			Status status = default;
			Connection connection = default;
			bool flag = default;
			int num2 = default;
			Parallel parallel = default;
			int num3 = default;
			ParallelPolicy parallelPolicy = default;
			while (true)
			{
				Parallel parallel2;
				int num4;
				switch (num)
				{
				case 2:
					if (policy == (ParallelPolicy)2)
					{
						goto IL_01ed;
					}
					goto IL_0437;
				case 12:
					if (finishedConnectionsCount == ((Node)(this)).outConnections.Count)
					{
						num = 8;
						continue;
					}
					goto IL_04cd;
				case 23:
					return (Status)(1);
				case 17:
					if (policy != (ParallelPolicy)(1))
					{
						num = 24;
						continue;
					}
					goto IL_03ba;
				case 14:
					num = ((status != (Status)3) ? 20 : 12);
					continue;
				case 25:
					if (ExprUtility.And(((((((Connection)(connection)).status == (Status)2) ? 1 : 0) == 0) ? 1 : 0), (flag ? 1 : 0)) != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02f6;
				case 9:
					num2 += 1;
					goto IL_0127;
				case 6:
					parallel2 = parallel;
					num4 = TraceRt.WI((num3), (269690135));
					goto IL_04bd;
				case 20:
					((Parallel)(this)).ResetRunning();
					((Node)(this)).status = (Status)((int)status);
					return status;
				case 0:
					status = (Status)3;
					num2 = 0;
					goto IL_0127;
				case 7:
					status = (Status)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0437;
				case 21:
					if (policy != ParallelPolicy.FirstFailure)
					{
						num = 2;
						continue;
					}
					goto IL_01ed;
				case 24:
					if (policy != (ParallelPolicy)2)
					{
						goto IL_00d0;
					}
					goto IL_03ba;
				case 18:
					finishedConnections[num2] = (byte)(1) != 0;
					parallel2 = this;
					num4 = finishedConnectionsCount + ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num3 = num4;
						parallel = parallel2;
						num = 6;
						continue;
					}
					goto IL_04bd;
				case 22:
					if (((Node)(this)).status != (Status)2 && !flag)
					{
						num = 18;
						continue;
					}
					goto IL_023b;
				case 16:
					connection = ((Node)(this)).outConnections[num2];
					flag = finishedConnections[num2];
					if (!(((dynamic ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) & flag))
					{
						num = 25;
						continue;
					}
					goto IL_023b;
				case 11:
					num = ((num2 < ((Node)(this)).outConnections.Count) ? 16 : 14);
					continue;
				case 10:
					if (((Node)(this)).status == Status.Failure)
					{
						num = 21;
						continue;
					}
					goto IL_0437;
				case 8:
					((Parallel)(this)).ResetRunning();
					parallelPolicy = policy;
					num = ((parallelPolicy == ParallelPolicy.FirstFailure) ? 23 : 15);
					continue;
				case 13:
					((Node)(this)).status = (Status)((int)((Connection)(connection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					if (status == (Status)3)
					{
						num = 10;
						continue;
					}
					goto IL_00d0;
				case 15:
					if (parallelPolicy == (ParallelPolicy)(1))
					{
						num = 4;
						continue;
					}
					goto IL_04cd;
				case 5:
					parallel.finishedConnectionsCount = num3;
					goto IL_023b;
				case 1:
					status = (Status)(1);
					goto IL_00d0;
				case 19:
					if (((Node)(this)).status == (Status)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						continue;
					}
					goto IL_00d0;
				case 4:
					return (Status)(0);
				case 3:
					{
						((Connection)(connection)).Reset((((byte)(1))) != 0);
						goto IL_02f6;
					}
					IL_0127:
					num = 11;
					continue;
					IL_0437:
					num = 19;
					continue;
					IL_02f6:
					num = 13;
					continue;
					IL_04cd:
					return (Status)2;
					IL_01ed:
					num = 7;
					continue;
					IL_03ba:
					num = 1;
					continue;
					IL_023b:
					num = 9;
					continue;
					IL_00d0:
					num = 22;
					continue;
					IL_04bd:
					num3 = num4;
					parallel = parallel2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((451112357));
			goto IL_0133;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00ec;
			IL_00ec:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			Parallel parallel = default;
			int num3 = default;
			while (true)
			{
				Parallel parallel2;
				int num4;
				switch (num)
				{
				case 5:
					parallel2 = this;
					num4 = 0;
					if (TraceRt.On)
					{
						num2 = num4;
						parallel = parallel2;
						num = 6;
						continue;
					}
					goto IL_010f;
				case 1:
					num = ((num3 < finishedConnections.Length) ? 4 : 5);
					continue;
				case 2:
					num3 = 0;
					goto IL_00f7;
				case 6:
					parallel2 = parallel;
					num4 = TraceRt.WI((num2), (ExprUtility.Multiply((-1759907953), (1466420))));
					goto IL_010f;
				case 4:
					finishedConnections[num3] = (byte)(0) != 0;
					num3 += 1;
					goto IL_00f7;
				case 0:
					{
						parallel.finishedConnectionsCount = num2;
						return;
					}
					IL_00f7:
					num = 1;
					continue;
					IL_010f:
					num2 = num4;
					parallel = parallel2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((236944242));
			goto IL_00ec;
		}

		private void ResetRunning()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0104;
			IL_0104:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Connection)(((Node)(this)).outConnections[num2])).status == (Status)2)
					{
						num = 2;
						continue;
					}
					goto IL_00ee;
				case 2:
					((Connection)(((Node)(this)).outConnections[num2])).Reset((((byte)(1))) != 0);
					goto IL_00ee;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f9;
				case 1:
					if (num2 < ((Node)(this)).outConnections.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					{
						num2 += 1;
						goto IL_00f9;
					}
					IL_00ee:
					num = 4;
					continue;
					IL_00f9:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-1120923819), (1120978669))));
			goto IL_0104;
		}

		static Parallel()
		{
			Parallel.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_50_default;
			__obf_state_50_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Parallel[]>())
				{
					goto __obf_state_50_1;
				}
				goto IL_0026;
			__obf_state_50_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Parallel.ParallelPolicy>())
				{
					goto __obf_state_50_0;
				}
				return;
			__obf_state_50_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Parallel>)(new ParallelFormatter()));
				goto IL_0044;
			__obf_state_50_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Parallel[]>)(new ArrayFormatter<Parallel>()));
				goto IL_0026;
			__obf_state_50_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Parallel.ParallelPolicy>)(new UnmanagedFormatter<ParallelPolicy>()));
				return;
			__obf_state_50_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Parallel>())
					{
						goto __obf_state_50_3;
					}
					goto IL_0044;
				}
			IL_0044:
				goto __obf_state_50_4;
			IL_0026:
				goto __obf_state_50_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Parallel? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.policy, in value.dynamic);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Parallel? value)
		{
			int num = 40;
			byte b = default;
			bool flag = default;
			int iD = default;
			ParallelPolicy parallelPolicy = default;
			byte b2 = default;
			string text2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_05c3;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 7;
					goto IL_0326;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0326;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Parallel.ParallelPolicy>(out *(Parallel.ParallelPolicy*)((UIntPtr)(&parallelPolicy)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0326;
				case 9:
					value._tag = text2;
					goto IL_0397;
				case 3:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_041c;
				case 25:
					num = ((b <= b2) ? 12 : 28);
					break;
				case 51:
					value = null;
					return;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
					}
					goto IL_0326;
				case 14:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						break;
					}
					goto IL_0326;
				case 20:
					value.policy = parallelPolicy;
					goto IL_05c3;
				case 48:
					value.dynamic = flag;
					return;
				case 16:
					value.policy = parallelPolicy;
					goto IL_078f;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					parallelPolicy = value.policy;
					flag = value.dynamic;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Parallel.ParallelPolicy>(out *(Parallel.ParallelPolicy*)((UIntPtr)(&parallelPolicy)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_06db;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0326;
				case 6:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_0326;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 51;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 7;
					break;
				case 27:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0397;
				case 36:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					parallelPolicy = value.policy;
					flag = value.dynamic;
					goto IL_0708;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Parallel)), ((b2)), ((b)));
					return;
				case 24:
					value.dynamic = flag;
					return;
				case 17:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_0326;
				case 30:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_078f;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Parallel.ParallelPolicy>(out *(Parallel.ParallelPolicy*)((UIntPtr)(&parallelPolicy)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0326;
				case 12:
					num = ((value == null) ? 23 : 11);
					break;
				case 5:
					num = ((value == null) ? 2 : 32);
					break;
				case 15:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0494;
				case 35:
					value._grouptag = grouptag;
					goto IL_015e;
				case 41:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_06ec;
				case 10:
					value._UID = uID;
					goto IL_0538;
				case 49:
					value._tag = text2;
					goto IL_030e;
				case 0:
					value._name = text;
					goto IL_06ec;
				case 2:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, Parallel.ParallelPolicy, bool>(out *(int*)((UIntPtr)(&iD)), out *(Parallel.ParallelPolicy*)((UIntPtr)(&parallelPolicy)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_04ff;
				case 47:
					if (value == null)
					{
						goto IL_04ff;
					}
					goto IL_06db;
				case 31:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.policy = parallelPolicy;
					value.dynamic = flag;
					return;
				case 50:
					value._grouptag = grouptag;
					goto IL_010f;
				case 19:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0326;
				case 53:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_010f;
				case 7:
					b2 = (byte)num2;
					num = ((b == b2) ? 5 : 25);
					break;
				case 54:
					value = new Parallel();
					num = ((!MemoryPackSerializer.release) ? 22 : 3);
					break;
				case 8:
					value._ID = iD;
					goto IL_0410;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0326;
				case 55:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_015e;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0326;
				case 13:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_030e;
				case 33:
					value._name = text;
					goto IL_0554;
				case 37:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0410;
				case 42:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 44:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0326;
				case 39:
					value._UID = uID;
					goto IL_041c;
				case 29:
					value._ID = iD;
					goto IL_0494;
				case 22:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0538;
				case 1:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0554;
				case 4:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_0326;
				case 23:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = 0;
						parallelPolicy = (ParallelPolicy)(0);
						flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						goto IL_0708;
					}
					IL_05c3:
					num = 36;
					break;
					IL_0554:
					num = 53;
					break;
					IL_0326:
					num = 47;
					break;
					IL_0410:
					num = 30;
					break;
					IL_0397:
					num = 37;
					break;
					IL_041c:
					num = 1;
					break;
					IL_010f:
					num = 27;
					break;
					IL_04ff:
					num = 54;
					break;
					IL_030e:
					num = 15;
					break;
					IL_0538:
					num = 41;
					break;
					IL_06ec:
					num = 55;
					break;
					IL_015e:
					num = 13;
					break;
					IL_0494:
					num = 38;
					break;
					IL_06db:
					num = 31;
					break;
					IL_078f:
					num = 42;
					break;
					IL_0708:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 6 : 17);
						break;
					}
					goto IL_0326;
				}
			}
		}
	}
}
