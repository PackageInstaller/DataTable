namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Sequencer", 10)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Composites")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes its children in order and returns Success if all children return Success. As soon as a child returns Failure, the Sequencer will stop and return Failure as well.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Sequencer", false, "")]
	[Color("bf7fff", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class Sequencer : BTComposite, IMemoryPackable<Sequencer>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SequencerFormatter : MemoryPackFormatter<Sequencer>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Sequencer value)
			{
				Sequencer.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Sequencer value)
			{
				Sequencer.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Sequencer?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("dynamic")]
		[MemoryPackOrder(0)]
		public bool dynamic;

		private int lastRunningNodeIndex;

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0149;
			IL_0149:
			num = 8;
			goto IL_000c;
			IL_000c:
			int num6 = default;
			int num4 = default;
			Status status = default;
			Sequencer sequencer = default;
			int num5 = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				Sequencer sequencer2;
				int num8;
				int num2;
				switch (num)
				{
				case 1:
					num6 = num4 + (1);
					goto IL_0078;
				case 15:
					if (dynamic)
					{
						num = 18;
						continue;
					}
					goto IL_01e1;
				case 17:
					((Node)(this)).status = (Status)((int)((Connection)(((Node)(this)).outConnections[num4])).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					status = ((Node)(this)).status;
					num = ((status == Status.Failure) ? 5 : 16);
					continue;
				case 2:
					sequencer2 = sequencer;
					num8 = TraceRt.WI((num5), (103099497));
					goto IL_03be;
				case 6:
					num7 = num4 + (1);
					goto IL_01b8;
				case 8:
					num = (dynamic ? 13 : 3);
					continue;
				case 9:
					((Connection)(((Node)(this)).outConnections[num7])).Reset((((byte)(1))) != 0);
					num7 = ExprUtility.Add((num7), (1));
					goto IL_01b8;
				case 14:
					if (num7 > lastRunningNodeIndex)
					{
						goto IL_0394;
					}
					num = 9;
					continue;
				case 16:
					num = ((status != (Status)2) ? 20 : 15);
					continue;
				case 21:
					num = ((num4 >= ((Node)(this)).outConnections.Count) ? 12 : 17);
					continue;
				case 20:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0125;
				case 0:
					sequencer2 = this;
					num8 = num4;
					if (TraceRt.On)
					{
						num5 = num8;
						sequencer = sequencer2;
						num = 2;
						continue;
					}
					goto IL_03be;
				case 22:
					if (num6 > lastRunningNodeIndex)
					{
						goto IL_01e1;
					}
					num = 19;
					continue;
				case 18:
					if (num4 < lastRunningNodeIndex)
					{
						num = 1;
						continue;
					}
					goto IL_01e1;
				case 4:
					if (num4 < lastRunningNodeIndex)
					{
						num = 6;
						continue;
					}
					goto IL_0394;
				case 5:
					if (dynamic)
					{
						num = 4;
						continue;
					}
					goto IL_0394;
				case 19:
					((Connection)(((Node)(this)).outConnections[num6])).Reset((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num6 = ExprUtility.Add((num6), (1));
					goto IL_0078;
				case 10:
					sequencer.lastRunningNodeIndex = num5;
					return (Status)2;
				case 23:
					num4 = num3;
					goto IL_0125;
				case 11:
					return (Status)(0);
				case 13:
					num2 = 0;
					goto IL_03a0;
				case 3:
					num2 = lastRunningNodeIndex;
					goto IL_03a0;
				case 12:
					{
						return (Status)(1);
					}
					IL_03a0:
					num3 = num2;
					num = 23;
					continue;
					IL_0078:
					num = 22;
					continue;
					IL_01b8:
					num = 14;
					continue;
					IL_0125:
					num = 21;
					continue;
					IL_03be:
					num5 = num8;
					sequencer = sequencer2;
					num = 10;
					continue;
					IL_01e1:
					num = 0;
					continue;
					IL_0394:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((229871964), (439522815))));
			goto IL_0149;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0063;
			IL_0063:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			Sequencer sequencer = default;
			while (true)
			{
				Sequencer sequencer2;
				int num3;
				switch (num)
				{
				case 2:
					sequencer2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						sequencer = sequencer2;
						num = 3;
						continue;
					}
					goto IL_007d;
				case 3:
					sequencer2 = sequencer;
					num3 = TraceRt.WI((num2), (513440643));
					goto IL_007d;
				case 0:
					{
						sequencer.lastRunningNodeIndex = num2;
						return;
					}
					IL_007d:
					num2 = num3;
					sequencer = sequencer2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((26905980));
			goto IL_0063;
		}

		public override void OnChildDisconnected(int index)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00c5;
			IL_00c5:
			num = 3;
			goto IL_000b;
			IL_000b:
			Sequencer sequencer2 = default;
			int num3 = default;
			while (true)
			{
				Sequencer sequencer;
				int num2;
				switch (num)
				{
				case 1:
					if (index == lastRunningNodeIndex)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					if (index != 0)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					sequencer2.lastRunningNodeIndex = num3;
					return;
				case 2:
					sequencer = this;
					num2 = ExprUtility.Subtract((lastRunningNodeIndex), (1));
					if (TraceRt.On)
					{
						num3 = num2;
						sequencer2 = sequencer;
						num = 4;
						continue;
					}
					goto IL_00dd;
				case 4:
					{
						sequencer = sequencer2;
						num2 = TraceRt.WI((num3), (ExprUtility.Xor((-265840481), (-27413789))));
						goto IL_00dd;
					}
					IL_00dd:
					num3 = num2;
					sequencer2 = sequencer;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((431885203), (index));
			goto IL_00c5;
		}

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Node)(this)).OnReset();
				return;
			}
			TraceRt.E0((250144342));
			goto IL_0038;
		}

		static Sequencer()
		{
			Sequencer.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_52_default;
			__obf_state_52_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Sequencer>)(new SequencerFormatter()));
				goto IL_0074;
			__obf_state_52_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Sequencer>())
				{
					goto __obf_state_52_3;
				}
				goto IL_0074;
			__obf_state_52_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Sequencer[]>())
				{
					goto __obf_state_52_2;
				}
				return;
			__obf_state_52_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Sequencer[]>)(new ArrayFormatter<Sequencer>()));
					return;
				}
			IL_0074:
				goto __obf_state_52_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Sequencer? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.dynamic);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Sequencer? value)
		{
			int num = 30;
			byte b = default;
			int iD = default;
			string uID = default;
			string text2 = default;
			bool flag = default;
			string text = default;
			string grouptag = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0778;
				case 6:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_00e7;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_06a6;
				case 12:
					value._UID = uID;
					goto IL_0778;
				case 25:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_06a6;
				case 24:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_06a6;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					flag = value.dynamic;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_05ee;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 6;
					goto IL_06a6;
				case 32:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_06a6;
				case 22:
					value._ID = iD;
					goto IL_076c;
				case 20:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.dynamic = flag;
					return;
				case 1:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0463;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_06a6;
				case 3:
					value = new Sequencer();
					num = (MemoryPackSerializer.release ? 39 : 7);
					break;
				case 2:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_03b9;
				case 36:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 27:
					value._grouptag = grouptag;
					goto IL_02d1;
				case 38:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool>(out *(int*)((UIntPtr)(&iD)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_07a7;
				case 42:
					value._UID = uID;
					goto IL_0282;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_06a6;
				case 14:
					value._ID = iD;
					goto IL_03b9;
				case 11:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_07e4;
				case 31:
					num = ((value == null) ? 38 : 48);
					break;
				case 44:
					num = ((value != null) ? 34 : 4);
					break;
				case 8:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02d1;
				case 4:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					flag = (byte)(0) != 0;
					goto IL_03d5;
				case 7:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0282;
				case 13:
					num = ((b <= b2) ? 44 : 33);
					break;
				case 35:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_07f0;
				case 26:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_076c;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 19;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 10;
					break;
				case 49:
					value.dynamic = flag;
					return;
				case 40:
					value._name = text;
					goto IL_069a;
				case 29:
					value._tag = text2;
					goto IL_00e7;
				case 28:
					value._tag = text2;
					goto IL_07f0;
				case 34:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					flag = value.dynamic;
					goto IL_03d5;
				case 23:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 46;
						break;
					}
					goto IL_06a6;
				case 21:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_069a;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Sequencer)), ((b2)), ((b)));
					return;
				case 18:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_06a6;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_06a6;
				case 10:
					b2 = (byte)num2;
					num = ((b == b2) ? 31 : 13);
					break;
				case 16:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 47:
					value.dynamic = flag;
					return;
				case 43:
					if (value != null)
					{
						goto IL_05ee;
					}
					goto IL_07a7;
				case 45:
					value._grouptag = grouptag;
					goto IL_0463;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
					}
					goto IL_06a6;
				case 17:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_06a6;
				case 19:
					value = null;
					return;
				case 41:
					{
						value._name = text;
						goto IL_07e4;
					}
					IL_0282:
					num = 11;
					break;
					IL_07a7:
					num = 3;
					break;
					IL_02d1:
					num = 35;
					break;
					IL_069a:
					num = 8;
					break;
					IL_00e7:
					num = 2;
					break;
					IL_03b9:
					num = 36;
					break;
					IL_07f0:
					num = 26;
					break;
					IL_06a6:
					num = 43;
					break;
					IL_0463:
					num = 6;
					break;
					IL_03d5:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 25);
						break;
					}
					goto IL_06a6;
					IL_076c:
					num = 16;
					break;
					IL_05ee:
					num = 20;
					break;
					IL_07e4:
					num = 1;
					break;
					IL_0778:
					num = 21;
					break;
				}
			}
		}
	}
}
