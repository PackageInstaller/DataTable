namespace VGame.UniScript.Impl
{
	[Name("Switch Pose方向", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Pose方向", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchPoseDirection : FlowControlNode, IMemoryPackable<SwitchPoseDirection>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchPoseDirectionFormatter : MemoryPackFormatter<SwitchPoseDirection>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchPoseDirection value)
			{
				SwitchPoseDirection.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchPoseDirection value)
			{
				SwitchPoseDirection.Deserialize(ref reader, ref value);
			}
		}

		public List<FlowOutput> outputs = new List<FlowOutput>();

		static SwitchPoseDirection()
		{
			SwitchPoseDirection.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2201_default;
			__obf_state_2201_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchPoseDirection>)(new SwitchPoseDirectionFormatter()));
				goto IL_0026;
			__obf_state_2201_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchPoseDirection[]>)(new ArrayFormatter<SwitchPoseDirection>()));
				goto IL_00ae;
			__obf_state_2201_4:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchPoseDirection[]>())
				{
					goto __obf_state_2201_3;
				}
				goto IL_00ae;
			__obf_state_2201_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2201_0;
				}
				return;
			__obf_state_2201_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2201_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SwitchPoseDirection>())
					{
						goto __obf_state_2201_1;
					}
					goto IL_0026;
				}
			IL_00ae:
				goto __obf_state_2201_2;
			IL_0026:
				goto __obf_state_2201_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchPoseDirection? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchPoseDirection? value)
		{
			int num = 19;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_02f1;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_04b1;
				case 44:
					value._tag = text2;
					goto IL_04b1;
				case 24:
					b2 = (byte)num3;
					num = ((b == b2) ? 27 : 55);
					break;
				case 47:
					value._name = text;
					goto IL_0352;
				case 43:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0749;
				case 16:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0214;
				case 18:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_033a;
				case 10:
					value = null;
					return;
				case 34:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_041e;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_04ca;
				case 22:
					value._ID = iD;
					goto IL_02f1;
				case 1:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 3:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_05fb;
				case 49:
					value._tag = text2;
					goto IL_07cd;
				case 27:
					num = ((value != null) ? 34 : 41);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_05ef;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_05ef;
				case 26:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_059f;
				case 46:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchPoseDirection)), ((b2)), ((b)));
					return;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_05ef;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_05ef;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0749;
				case 35:
					value._grouptag = grouptag;
					goto IL_08f2;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 24;
					}
					else
					{
						num = 10;
					}
					break;
				case 15:
					value.nodeIndex = num2;
					return;
				case 0:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_05ef;
				case 25:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0185;
				case 45:
					value._ID = iD;
					goto IL_059f;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_07cd;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_05ef;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_05ef;
				case 8:
					num = ((value == null) ? 43 : 28);
					break;
				case 21:
					value._UID = uID;
					goto IL_0214;
				case 48:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0506;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_05ef;
				case 55:
					num = ((b > b2) ? 46 : 8);
					break;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_05ef;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_05ef;
				case 14:
					value._UID = uID;
					goto IL_08da;
				case 11:
					value.nodeIndex = num2;
					return;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_05ef;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_05ef;
				case 52:
					value._grouptag = grouptag;
					goto IL_033a;
				case 50:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_04ca;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_05ef;
				case 39:
					if (value != null)
					{
						goto IL_041e;
					}
					goto IL_0506;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_05ef;
				case 20:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_05fb;
				case 6:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0352;
				case 36:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_08f2;
				case 13:
					value._name = text;
					goto IL_0185;
				case 31:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_08da;
				case 51:
					{
						value = new SwitchPoseDirection();
						num = (MemoryPackSerializer.release ? 16 : 31);
						break;
					}
					IL_02f1:
					num = 50;
					break;
					IL_05ef:
					num = 39;
					break;
					IL_07cd:
					num = 26;
					break;
					IL_08da:
					num = 6;
					break;
					IL_0352:
					num = 18;
					break;
					IL_05fb:
					num = 48;
					break;
					IL_0506:
					num = 51;
					break;
					IL_04ca:
					num = 1;
					break;
					IL_041e:
					num = 20;
					break;
					IL_0185:
					num = 36;
					break;
					IL_04b1:
					num = 12;
					break;
					IL_033a:
					num = 4;
					break;
					IL_0214:
					num = 25;
					break;
					IL_08f2:
					num = 53;
					break;
					IL_0749:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 0 : 17);
						break;
					}
					goto IL_05ef;
					IL_059f:
					num = 3;
					break;
				}
			}
		}
	}
}
