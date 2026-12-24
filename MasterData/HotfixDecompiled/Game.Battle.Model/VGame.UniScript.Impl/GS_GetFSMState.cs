namespace VGame.UniScript.Impl
{
	[Name("获取FSM状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Target当前FSM的状态名和根状态Tag。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetFSMState : AGlobalScriptBase, IMemoryPackable<GS_GetFSMState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetFSMStateFormatter : MemoryPackFormatter<GS_GetFSMState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetFSMState value)
			{
				GS_GetFSMState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetFSMState value)
			{
				GS_GetFSMState.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Unit> Target;

		static GS_GetFSMState()
		{
			GS_GetFSMState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2104_default;
			__obf_state_2104_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetFSMState>)(new GS_GetFSMStateFormatter()));
				goto IL_003f;
			__obf_state_2104_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2104_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetFSMState[]>())
				{
					goto __obf_state_2104_3;
				}
				goto IL_009b;
			__obf_state_2104_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetFSMState[]>)(new ArrayFormatter<GS_GetFSMState>()));
				goto IL_009b;
			__obf_state_2104_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetFSMState>())
				{
					goto __obf_state_2104_2;
				}
				goto IL_003f;
			__obf_state_2104_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2104_4;
					}
					return;
				}
			IL_003f:
				goto __obf_state_2104_1;
			IL_009b:
				goto __obf_state_2104_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetFSMState? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetFSMState? value)
		{
			int num = 28;
			int num2 = default;
			byte b = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 20;
					}
					else
					{
						num = 22;
					}
					break;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_056a;
				case 48:
					value._ID = iD;
					goto IL_0529;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_0138;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_064b;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_064b;
				case 37:
					value._UID = uID;
					goto IL_07b8;
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_062a;
				case 20:
					b2 = (byte)num3;
					num = ((b == b2) ? 25 : 51);
					break;
				case 33:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0807;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_064b;
				case 34:
					value._tag = text2;
					goto IL_0541;
				case 15:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0343;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 11;
						break;
					}
					goto IL_064b;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_064b;
				case 52:
					if (value != null)
					{
						goto IL_0535;
					}
					goto IL_056a;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						break;
					}
					goto IL_064b;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_064b;
				case 1:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0230;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetFSMState)), ((b2)), ((b)));
					return;
				case 32:
					value.nodeIndex = num2;
					return;
				case 39:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0713;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0230;
				case 42:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_064b;
				case 6:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_064b;
				case 2:
					value._ID = iD;
					goto IL_0217;
				case 14:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0217;
				case 23:
					value._grouptag = grouptag;
					goto IL_088b;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_062a;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_064b;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_064b;
				case 30:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0138;
				case 36:
					value._name = text;
					goto IL_0713;
				case 17:
					value._UID = uID;
					goto IL_0604;
				case 50:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_088b;
				case 27:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_087f;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_064b;
				case 51:
					num = ((b <= b2) ? 10 : 44);
					break;
				case 53:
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
					goto IL_0535;
				case 10:
					num = ((value != null) ? 35 : 7);
					break;
				case 38:
					value._grouptag = grouptag;
					goto IL_0343;
				case 9:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 22:
					value = null;
					return;
				case 8:
					value._tag = text2;
					goto IL_0807;
				case 46:
					value = new GS_GetFSMState();
					num = (MemoryPackSerializer.release ? 54 : 40);
					break;
				case 5:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0541;
				case 13:
					value._name = text;
					goto IL_087f;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_07b8;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_064b;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_064b;
				case 25:
					num = ((value != null) ? 53 : 43);
					break;
				case 40:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0604;
				case 16:
					{
						if (5 <= b)
						{
							num = 48;
							break;
						}
						goto IL_0529;
					}
					IL_0535:
					num = 6;
					break;
					IL_064b:
					num = 52;
					break;
					IL_0343:
					num = 33;
					break;
					IL_0541:
					num = 16;
					break;
					IL_0138:
					num = 39;
					break;
					IL_0807:
					num = 14;
					break;
					IL_087f:
					num = 15;
					break;
					IL_0604:
					num = 27;
					break;
					IL_0529:
					num = 1;
					break;
					IL_088b:
					num = 5;
					break;
					IL_062a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 47 : 55);
						break;
					}
					goto IL_064b;
					IL_0217:
					num = 30;
					break;
					IL_056a:
					num = 46;
					break;
					IL_0713:
					num = 50;
					break;
					IL_0230:
					num = 9;
					break;
					IL_07b8:
					num = 4;
					break;
				}
			}
		}
	}
}
