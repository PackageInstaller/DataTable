namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Selector", 9)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Composites")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes its childrfen in order and returns Failure if all children return Failure. As soon as a child returns Success, the Selector will stop and return Success as well.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Selector", false, "")]
	[Color("b3ff7f", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class Selector : BTComposite, IMemoryPackable<Selector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SelectorFormatter : MemoryPackFormatter<Selector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Selector value)
			{
				Selector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Selector value)
			{
				Selector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Selector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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
				num = 20;
				goto IL_000c;
			}
			goto IL_0372;
			IL_0372:
			num = 1;
			goto IL_000c;
			IL_000c:
			int num5 = default;
			int num4 = default;
			int num2 = default;
			int num7 = default;
			Selector selector = default;
			int num6 = default;
			Status status = default;
			while (true)
			{
				int num3;
				Selector selector2;
				int num8;
				switch (num)
				{
				case 21:
					if (num5 > lastRunningNodeIndex)
					{
						goto IL_00c0;
					}
					num = 19;
					continue;
				case 9:
					num3 = lastRunningNodeIndex;
					goto IL_037e;
				case 7:
					num4 = num2;
					goto IL_018b;
				case 22:
					selector2 = this;
					num8 = num4;
					if (TraceRt.On)
					{
						num7 = num8;
						selector = selector2;
						num = 17;
						continue;
					}
					goto IL_039c;
				case 23:
					if (num4 < lastRunningNodeIndex)
					{
						num = 4;
						continue;
					}
					goto IL_00c0;
				case 18:
					selector.lastRunningNodeIndex = num7;
					return (Status)2;
				case 8:
					num4 += 1;
					goto IL_018b;
				case 12:
					num = ((num4 < ((Node)(this)).outConnections.Count) ? 14 : 2);
					continue;
				case 5:
					if (num6 > lastRunningNodeIndex)
					{
						goto IL_00ac;
					}
					num = 10;
					continue;
				case 4:
					num5 = num4 + (1);
					goto IL_023a;
				case 13:
					num6 = num4 + (1);
					goto IL_01ee;
				case 14:
					((Node)(this)).status = (Status)((int)((Connection)(((Node)(this)).outConnections[num4])).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					status = ((Node)(this)).status;
					num = ((status != (Status)(1)) ? 16 : 0);
					continue;
				case 17:
					selector2 = selector;
					num8 = TraceRt.WI((num7), (70357028));
					goto IL_039c;
				case 11:
					if (dynamic)
					{
						num = 3;
						continue;
					}
					goto IL_00ac;
				case 15:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_037e;
				case 3:
					if (num4 < lastRunningNodeIndex)
					{
						num = 13;
						continue;
					}
					goto IL_00ac;
				case 16:
					num = ((status == (Status)2) ? 11 : 8);
					continue;
				case 0:
					if (dynamic)
					{
						num = 23;
						continue;
					}
					goto IL_00c0;
				case 10:
					((Connection)(((Node)(this)).outConnections[num6])).Reset((((byte)(1))) != 0);
					num6 += 1;
					goto IL_01ee;
				case 6:
					return (Status)(1);
				case 19:
					((Connection)(((Node)(this)).outConnections[num5])).Reset((((byte)(1))) != 0);
					num5 += 1;
					goto IL_023a;
				case 1:
					num = ((!dynamic) ? 9 : 15);
					continue;
				case 2:
					{
						return (Status)(0);
					}
					IL_037e:
					num2 = num3;
					num = 7;
					continue;
					IL_00c0:
					num = 6;
					continue;
					IL_039c:
					num7 = num8;
					selector = selector2;
					num = 18;
					continue;
					IL_01ee:
					num = 5;
					continue;
					IL_023a:
					num = 21;
					continue;
					IL_00ac:
					num = 22;
					continue;
					IL_018b:
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E0((225251439));
			goto IL_0372;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			Selector selector = default;
			while (true)
			{
				Selector selector2;
				int num3;
				switch (num)
				{
				case 2:
					selector2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						selector = selector2;
						num = 3;
						continue;
					}
					goto IL_0083;
				case 3:
					selector2 = selector;
					num3 = TraceRt.WI((num2), (354562604));
					goto IL_0083;
				case 0:
					{
						selector.lastRunningNodeIndex = num2;
						return;
					}
					IL_0083:
					num2 = num3;
					selector = selector2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((27525572));
			goto IL_0020;
		}

		public override void OnChildDisconnected(int index)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_005a;
			IL_005a:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			Selector selector = default;
			while (true)
			{
				Selector selector2;
				int num3;
				switch (num)
				{
				case 1:
					selector2 = this;
					num3 = lastRunningNodeIndex - (1);
					if (TraceRt.On)
					{
						num2 = num3;
						selector = selector2;
						num = 4;
						continue;
					}
					goto IL_00c2;
				case 0:
					if (index == lastRunningNodeIndex)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					selector2 = selector;
					num3 = TraceRt.WI((num2), (430583575));
					goto IL_00c2;
				case 3:
					if (index != 0)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					{
						selector.lastRunningNodeIndex = num2;
						return;
					}
					IL_00c2:
					num2 = num3;
					selector = selector2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((146373915), (index));
			goto IL_005a;
		}

		public override void OnGraphStarted()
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
				((Node)(this)).OnReset();
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-1486101615), (-1336184177))));
			goto IL_0041;
		}

		static Selector()
		{
			Selector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_51_default;
			__obf_state_51_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Selector>)(new SelectorFormatter()));
				goto IL_005b;
			__obf_state_51_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Selector[]>())
				{
					goto __obf_state_51_1;
				}
				return;
			__obf_state_51_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Selector>())
				{
					goto __obf_state_51_3;
				}
				goto IL_005b;
			__obf_state_51_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Selector[]>)(new ArrayFormatter<Selector>()));
					return;
				}
			IL_005b:
				goto __obf_state_51_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Selector? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Selector? value)
		{
			int num = 39;
			byte b = default;
			int iD = default;
			bool flag = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					if (value != null)
					{
						goto IL_0729;
					}
					goto IL_0781;
				case 45:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_06e9;
				case 36:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0210;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_06e9;
				case 3:
					value._name = text2;
					goto IL_03de;
				case 31:
					value._name = text2;
					goto IL_0210;
				case 48:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					flag = value.dynamic;
					goto IL_0621;
				case 32:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_064b;
				case 44:
					value._ID = iD;
					goto IL_0414;
				case 25:
					value._grouptag = grouptag;
					goto IL_064b;
				case 8:
					value._ID = iD;
					goto IL_0394;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
					}
					goto IL_06e9;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_06e9;
				case 13:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_06e9;
				case 30:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					flag = (byte)(0) != 0;
					goto IL_0621;
				case 11:
					value._tag = text;
					goto IL_0657;
				case 37:
					num = ((b <= b2) ? 14 : 19);
					break;
				case 35:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0394;
				case 6:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0615;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 6;
					goto IL_06e9;
				case 1:
					value.dynamic = flag;
					return;
				case 22:
					value._grouptag = grouptag;
					goto IL_0275;
				case 34:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0414;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_06e9;
				case 0:
					value = new Selector();
					num = ((!MemoryPackSerializer.release) ? 17 : 6);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 9;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 20;
					break;
				case 27:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0657;
				case 23:
					value._UID = uID;
					goto IL_0615;
				case 20:
					b2 = (byte)num2;
					num = ((b != b2) ? 37 : 5);
					break;
				case 26:
					value._tag = text;
					goto IL_070b;
				case 38:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_070b;
				case 33:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0275;
				case 46:
					value.dynamic = flag;
					return;
				case 5:
					num = ((value != null) ? 41 : 4);
					break;
				case 49:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_06e9;
				case 41:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					flag = value.dynamic;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0729;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Selector)), ((b2)), ((b)));
					return;
				case 9:
					value = null;
					return;
				case 15:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_06e9;
				case 7:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 10:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_06e9;
				case 4:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool>(out *(int*)((UIntPtr)(&iD)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_0781;
				case 42:
					value._UID = uID;
					goto IL_07d0;
				case 14:
					num = ((value == null) ? 30 : 48);
					break;
				case 12:
					if (6 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 17:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_07d0;
				case 24:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03de;
				case 21:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value.dynamic = flag;
					return;
				case 2:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_06e9;
				case 16:
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 29;
							break;
						}
						goto IL_06e9;
					}
					IL_03de:
					num = 32;
					break;
					IL_0657:
					num = 35;
					break;
					IL_07d0:
					num = 24;
					break;
					IL_0729:
					num = 21;
					break;
					IL_0394:
					num = 12;
					break;
					IL_070b:
					num = 34;
					break;
					IL_0414:
					num = 7;
					break;
					IL_0210:
					num = 33;
					break;
					IL_0621:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 45);
						break;
					}
					goto IL_06e9;
					IL_064b:
					num = 27;
					break;
					IL_0781:
					num = 0;
					break;
					IL_06e9:
					num = 40;
					break;
					IL_0275:
					num = 38;
					break;
					IL_0615:
					num = 36;
					break;
				}
			}
		}
	}
}
