namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Time")]
	[Name("WaitTime", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Wait for a certain amount of time before continueing", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Wait : AsyncNode, IMemoryPackable<Wait>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitFormatter : MemoryPackFormatter<Wait>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Wait value)
			{
				Wait.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Wait value)
			{
				Game.Base.UniScript.FlowCanvas.Nodes.Wait.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.FlowCanvas.Nodes.Wait?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public ValueInput<FP> time;

		public FP timeLeft
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				FP fP = default;
				Wait wait = default;
				while (true)
				{
					Wait wait2;
					FP fP2;
					switch (num)
					{
					default:
						wait2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							wait = wait2;
							num = 0;
							break;
						}
						goto IL_0059;
					case 0:
						wait2 = wait;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Multiply((212042531), (634222720))));
						goto IL_0059;
					case 1:
						{
							wait.<timeLeft>k__BackingField = fP;
							return;
						}
						IL_0059:
						fP = fP2;
						wait = wait2;
						num = 1;
						break;
					}
				}
			}
		}

		public FP normalized
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				Wait wait = default;
				FP fP = default;
				while (true)
				{
					Wait wait2;
					FP fP2;
					switch (num)
					{
					case 1:
						wait2 = wait;
						fP2 = __TraceHelpers.W_FP((fP), (479457039));
						goto IL_0050;
					default:
						wait2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							wait = wait2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						{
							wait.<normalized>k__BackingField = fP;
							return;
						}
						IL_0050:
						fP = fP2;
						wait = wait2;
						num = 0;
						break;
					}
				}
			}
		}

		static Wait()
		{
			Game.Base.UniScript.FlowCanvas.Nodes.Wait.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_171_default;
			__obf_state_171_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.FlowCanvas.Nodes.Wait>())
				{
					goto __obf_state_171_5;
				}
				goto IL_005d;
			__obf_state_171_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_171_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.FlowCanvas.Nodes.Wait>)(new WaitFormatter()));
				goto IL_005d;
			__obf_state_171_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_171_0;
				}
				return;
			__obf_state_171_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.FlowCanvas.Nodes.Wait[]>)(new ArrayFormatter<Wait>()));
				goto IL_0045;
			__obf_state_171_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.FlowCanvas.Nodes.Wait[]>())
					{
						goto __obf_state_171_2;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_171_3;
			IL_005d:
				goto __obf_state_171_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Wait? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Wait? value)
		{
			int num = 15;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			int iD = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					value._inputPortValues = inputPortValues;
					goto IL_0754;
				case 23:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0464;
				case 10:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 54:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_03bb;
				case 17:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_0362;
				case 3:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0125;
				case 26:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_07b9;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 7;
					}
					else
					{
						num = 50;
					}
					break;
				case 0:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0201;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_03bb;
				case 1:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_047c;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Wait)), ((b2)), ((b)));
					return;
				case 12:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_03bb;
				case 36:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_03bb;
				case 49:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_03bb;
				case 31:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_05da;
				case 28:
					value._UID = uID;
					goto IL_07b9;
				case 44:
					value._tag = text2;
					goto IL_027e;
				case 51:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_05da;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_03bb;
				case 8:
					value._name = text;
					goto IL_01e7;
				case 25:
					value.nodeIndex = num2;
					return;
				case 24:
					num = ((b <= b2) ? 55 : 13);
					break;
				case 6:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0719;
				case 7:
					b2 = (byte)num3;
					num = ((b == b2) ? 21 : 24);
					break;
				case 18:
					if (value == null)
					{
						goto IL_0131;
					}
					goto IL_06e9;
				case 33:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_06e9;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0922;
				case 46:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_03bb;
				case 30:
					value._grouptag = grouptag;
					goto IL_0201;
				case 4:
					value._grouptag = grouptag;
					goto IL_0719;
				case 32:
					value._name = text;
					goto IL_0192;
				case 45:
					value = new Wait();
					num = ((!MemoryPackSerializer.release) ? 26 : 34);
					break;
				case 37:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0754;
				case 41:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0131;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_03bb;
				case 35:
					value._ID = iD;
					goto IL_0125;
				case 21:
					num = ((value == null) ? 41 : 33);
					break;
				case 42:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_01e7;
				case 47:
					value._ID = iD;
					goto IL_0464;
				case 39:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0192;
				case 11:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_03bb;
				case 48:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_027e;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_03bb;
				case 19:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 49;
						break;
					}
					goto IL_03bb;
				case 14:
					value._tag = text2;
					goto IL_047c;
				case 22:
					value.nodeIndex = num2;
					return;
				case 29:
					value._UID = uID;
					goto IL_0922;
				case 50:
					value = null;
					return;
				case 16:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_03bb;
				case 40:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_03bb;
				case 55:
					num = ((value != null) ? 31 : 51);
					break;
				case 52:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0362;
				case 38:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 20:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						_ = 7;
						goto IL_03bb;
					}
					IL_05da:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 16);
						break;
					}
					goto IL_03bb;
					IL_0754:
					num = 38;
					break;
					IL_07b9:
					num = 42;
					break;
					IL_0464:
					num = 52;
					break;
					IL_0125:
					num = 37;
					break;
					IL_047c:
					num = 3;
					break;
					IL_0362:
					num = 10;
					break;
					IL_0192:
					num = 6;
					break;
					IL_0201:
					num = 1;
					break;
					IL_0922:
					num = 39;
					break;
					IL_06e9:
					num = 17;
					break;
					IL_0131:
					num = 45;
					break;
					IL_03bb:
					num = 18;
					break;
					IL_0719:
					num = 48;
					break;
					IL_01e7:
					num = 0;
					break;
					IL_027e:
					num = 23;
					break;
				}
			}
		}
	}
}
