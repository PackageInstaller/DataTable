namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Composites")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Works like a normal Selector, but when a child returns Success, that child will be moved to the end.\nAs a result, previously Failed children will always be checked first and recently Successful children last.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("FlipSelector", false, "")]
	[Color("b3ff7f", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class FlipSelector : BTComposite, IMemoryPackable<FlipSelector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FlipSelectorFormatter : MemoryPackFormatter<FlipSelector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlipSelector value)
			{
				FlipSelector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FlipSelector value)
			{
				FlipSelector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FlipSelector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private int current;

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_0189;
			IL_0189:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			FlipSelector flipSelector2 = default;
			int num4 = default;
			while (true)
			{
				FlipSelector flipSelector;
				int num2;
				switch (num)
				{
				case 1:
					num = ((((Node)(this)).status != (Status)(1)) ? 5 : 4);
					continue;
				case 5:
					num3 += 1;
					goto IL_0194;
				case 2:
					flipSelector = flipSelector2;
					num2 = TraceRt.WI((num4), (445492611));
					goto IL_01ac;
				case 4:
					((FlipSelector)(this)).SendToBack((num3));
					return (Status)(1);
				case 3:
					flipSelector2.current = num4;
					return (Status)2;
				case 7:
					num3 = current;
					goto IL_0194;
				case 6:
					num = ((num3 < ((Node)(this)).outConnections.Count) ? 0 : 10);
					continue;
				case 0:
					((Node)(this)).status = (Status)((int)((Connection)(((Node)(this)).outConnections[num3])).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					num = ((((Node)(this)).status != (Status)2) ? 1 : 8);
					continue;
				case 8:
					flipSelector = this;
					num2 = num3;
					if (TraceRt.On)
					{
						num4 = num2;
						flipSelector2 = flipSelector;
						num = 2;
						continue;
					}
					goto IL_01ac;
				case 10:
					{
						return (Status)(0);
					}
					IL_01ac:
					num4 = num2;
					flipSelector2 = flipSelector;
					num = 3;
					continue;
					IL_0194:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((482183320));
			goto IL_0189;
		}

		private void SendToBack(int i)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0081;
			IL_0081:
			num = 4;
			goto IL_0008;
			IL_0008:
			List<Connection> list4 = default;
			int num3 = default;
			Connection connection3 = default;
			Connection connection = default;
			List<Connection> list = default;
			while (true)
			{
				List<Connection> list3;
				int num2;
				List<Connection> list2;
				Connection connection2;
				switch (num)
				{
				case 5:
					list3 = list4;
					num2 = num3;
					TraceRt.WS((605715450 ^ 0x2CEB9DEB));
					goto IL_00e1;
				case 1:
					list4.RemoveAt(num3);
					list2 = ((Node)(this)).outConnections;
					connection2 = connection3;
					if (TraceRt.On)
					{
						connection = connection2;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_00fd;
				case 4:
					connection3 = ((Node)(this)).outConnections[i];
					list3 = ((Node)(this)).outConnections;
					num2 = i;
					if (TraceRt.On)
					{
						num3 = num2;
						list4 = list3;
						num = 5;
						continue;
					}
					goto IL_00e1;
				case 2:
					list2 = list;
					connection2 = connection;
					TraceRt.WS((338165310));
					goto IL_00fd;
				case 3:
					{
						list.Add(connection);
						return;
					}
					IL_00e1:
					num3 = num2;
					list4 = list3;
					num = 1;
					continue;
					IL_00fd:
					connection = connection2;
					list = list2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((294124084), (i));
			goto IL_0081;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			FlipSelector flipSelector = default;
			int num2 = default;
			while (true)
			{
				FlipSelector flipSelector2;
				int num3;
				switch (num)
				{
				case 0:
					flipSelector2 = flipSelector;
					num3 = TraceRt.WI((num2), (ExprUtility.Xor((-1419337019), (-1596241257))));
					goto IL_0098;
				case 3:
					flipSelector2 = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num3;
						flipSelector = flipSelector2;
						num = 0;
						continue;
					}
					goto IL_0098;
				case 1:
					{
						flipSelector.current = num2;
						return;
					}
					IL_0098:
					num2 = num3;
					flipSelector = flipSelector2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((458263017));
			goto IL_0020;
		}

		static FlipSelector()
		{
			FlipSelector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_49_default;
			__obf_state_49_2:
				if (!MemoryPackFormatterProvider.IsRegistered<FlipSelector[]>())
				{
					goto __obf_state_49_1;
				}
				return;
			__obf_state_49_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlipSelector>)(new FlipSelectorFormatter()));
				goto IL_0063;
			__obf_state_49_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FlipSelector>())
				{
					goto __obf_state_49_0;
				}
				goto IL_0063;
			__obf_state_49_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlipSelector[]>)(new ArrayFormatter<FlipSelector>()));
					return;
				}
			IL_0063:
				goto __obf_state_49_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlipSelector? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FlipSelector? value)
		{
			int num = 28;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((value != null) ? 42 : 20);
					break;
				case 0:
					value._name = text;
					goto IL_03bb;
				case 32:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_010a;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					_ = 5;
					goto IL_049b;
				case 30:
					value._name = text;
					goto IL_0379;
				case 36:
					if (value != null)
					{
						goto IL_02fc;
					}
					goto IL_056d;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FlipSelector)), ((b2)), ((b)));
					return;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_06a6;
				case 33:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_036d;
				case 41:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_065d;
				case 39:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					goto IL_00ff;
				case 31:
					b2 = (byte)num2;
					num = ((b != b2) ? 15 : 8);
					break;
				case 29:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 17;
						break;
					}
					goto IL_049b;
				case 14:
					value._tag = text2;
					goto IL_010a;
				case 38:
					value._UID = uID;
					goto IL_065d;
				case 26:
					value = null;
					return;
				case 11:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_049b;
				case 35:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ff;
				case 20:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_056d;
				case 9:
					value._tag = text2;
					goto IL_0549;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_049b;
				case 18:
					value._UID = uID;
					goto IL_06a6;
				case 1:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 10:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_00e7;
				case 5:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_049b;
				case 43:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03bb;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_049b;
				case 7:
					value = new FlipSelector();
					num = (MemoryPackSerializer.release ? 21 : 41);
					break;
				case 13:
					value._ID = iD;
					return;
				case 2:
					num = ((value != null) ? 23 : 35);
					break;
				case 6:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_049b;
				case 16:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					return;
				case 22:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_049b;
				case 27:
					value._grouptag = grouptag;
					goto IL_036d;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
					}
					goto IL_049b;
				case 25:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0549;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					goto IL_02fc;
				case 4:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_049b;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 26;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 31;
					break;
				case 24:
					value._ID = iD;
					return;
				case 12:
					value._grouptag = grouptag;
					goto IL_00e7;
				case 19:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0379;
				case 15:
					{
						num = ((b <= b2) ? 2 : 34);
						break;
					}
					IL_056d:
					num = 7;
					break;
					IL_0379:
					num = 10;
					break;
					IL_049b:
					num = 36;
					break;
					IL_00ff:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 6);
						break;
					}
					goto IL_049b;
					IL_010a:
					num = 39;
					break;
					IL_065d:
					num = 43;
					break;
					IL_036d:
					num = 25;
					break;
					IL_03bb:
					num = 33;
					break;
					IL_06a6:
					num = 19;
					break;
					IL_00e7:
					num = 32;
					break;
					IL_0549:
					num = 1;
					break;
					IL_02fc:
					num = 16;
					break;
				}
			}
		}
	}
}
