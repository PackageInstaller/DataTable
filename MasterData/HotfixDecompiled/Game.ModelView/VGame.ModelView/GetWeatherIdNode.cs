namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("获取天气ID", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("通过当前剧情数据 Provider 获取 TbWeather 表 ID；无数据时返回 0。", "")]
	[Color("001F54", "eed9a7")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class GetWeatherIdNode : TriggerNode, IMemoryPackable<GetWeatherIdNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GetWeatherIdNodeFormatter : MemoryPackFormatter<GetWeatherIdNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetWeatherIdNode value)
			{
				GetWeatherIdNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetWeatherIdNode value)
			{
				GetWeatherIdNode.Deserialize(ref reader, ref value);
			}
		}

		public ValueOutput<int> iWeatherID;

		static GetWeatherIdNode()
		{
			GetWeatherIdNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_929_default;
			__obf_state_929_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GetWeatherIdNode[]>())
				{
					goto __obf_state_929_4;
				}
				goto IL_0069;
			__obf_state_929_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_929_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_929_0;
				}
				return;
			__obf_state_929_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetWeatherIdNode>())
				{
					goto __obf_state_929_3;
				}
				goto IL_0071;
			__obf_state_929_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetWeatherIdNode>)(new GetWeatherIdNodeFormatter()));
				goto IL_0071;
			__obf_state_929_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetWeatherIdNode[]>)(new ArrayFormatter<GetWeatherIdNode>()));
					goto IL_0069;
				}
			IL_0071:
				goto __obf_state_929_1;
			IL_0069:
				goto __obf_state_929_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetWeatherIdNode? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetWeatherIdNode? value)
		{
			int num = 34;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 53:
					value = new GetWeatherIdNode();
					num = ((!MemoryPackSerializer.release) ? 36 : 18);
					break;
				case 13:
					value._tag = text2;
					goto IL_06e7;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_0332;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_03b5;
				case 14:
					if (value == null)
					{
						goto IL_0109;
					}
					goto IL_03e9;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 47;
						break;
					}
					goto IL_0332;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0109;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0332;
				case 52:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_06ff;
				case 46:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 35:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GetWeatherIdNode)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 48;
					}
					else
					{
						num = 26;
					}
					break;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0332;
				case 32:
					value.nodeIndex = num2;
					return;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0332;
				case 5:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0648;
				case 9:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0277;
				case 12:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_023c;
				case 24:
					value._tag = text2;
					goto IL_0648;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_0277;
				case 30:
					value._ID = iD;
					goto IL_05e7;
				case 48:
					b2 = (byte)num3;
					num = ((b != b2) ? 50 : 2);
					break;
				case 31:
					value._name = text;
					goto IL_0753;
				case 54:
					value._ID = iD;
					goto IL_06db;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_0332;
				case 23:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0753;
				case 50:
					num = ((b > b2) ? 44 : 40);
					break;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0332;
				case 2:
					num = ((value != null) ? 15 : 49);
					break;
				case 25:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 11:
					value._UID = uID;
					goto IL_03b5;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0332;
				case 27:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_037b;
				case 38:
					value._UID = uID;
					goto IL_070b;
				case 7:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0747;
				case 4:
					value._name = text;
					goto IL_0747;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_0332;
				case 21:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_06e7;
				case 28:
					value.nodeIndex = num2;
					return;
				case 6:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_05e7;
				case 40:
					num = ((value != null) ? 39 : 12);
					break;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_0332;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0332;
				case 15:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03e9;
				case 45:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_06f3;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0332;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0332;
				case 17:
					value._grouptag = grouptag;
					goto IL_037b;
				case 26:
					value = null;
					return;
				case 39:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_023c;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_06f3;
				case 19:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_06db;
				case 36:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_070b;
				case 8:
					value._grouptag = grouptag;
					goto IL_06ff;
				case 37:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 55;
							break;
						}
						goto IL_0332;
					}
					IL_0332:
					num = 14;
					break;
					IL_0277:
					num = 35;
					break;
					IL_06f3:
					num = 46;
					break;
					IL_0648:
					num = 6;
					break;
					IL_0747:
					num = 27;
					break;
					IL_070b:
					num = 23;
					break;
					IL_03e9:
					num = 25;
					break;
					IL_037b:
					num = 5;
					break;
					IL_06e7:
					num = 19;
					break;
					IL_0109:
					num = 53;
					break;
					IL_03b5:
					num = 7;
					break;
					IL_06db:
					num = 9;
					break;
					IL_0753:
					num = 52;
					break;
					IL_05e7:
					num = 45;
					break;
					IL_023c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 41 : 43);
						break;
					}
					goto IL_0332;
					IL_06ff:
					num = 21;
					break;
				}
			}
		}
	}
}
