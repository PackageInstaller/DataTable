namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("读养成场景id", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class CultivationSceneIdNode : TriggerNode, IMemoryPackable<CultivationSceneIdNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CultivationSceneIdNodeFormatter : MemoryPackFormatter<CultivationSceneIdNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationSceneIdNode value)
			{
				CultivationSceneIdNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CultivationSceneIdNode value)
			{
				CultivationSceneIdNode.Deserialize(ref reader, ref value);
			}
		}

		public ValueOutput<int> iSceneID;

		public ValueOutput<int> iSceneStateID;

		public ValueOutput<int> iWeatherID;

		static CultivationSceneIdNode()
		{
			CultivationSceneIdNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_914_default;
			__obf_state_914_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationSceneIdNode[]>())
				{
					goto __obf_state_914_2;
				}
				goto IL_0068;
			__obf_state_914_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationSceneIdNode>())
				{
					goto __obf_state_914_3;
				}
				goto IL_0092;
			__obf_state_914_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_914_4;
				}
				return;
			__obf_state_914_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_914_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationSceneIdNode>)(new CultivationSceneIdNodeFormatter()));
				goto IL_0092;
			__obf_state_914_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationSceneIdNode[]>)(new ArrayFormatter<CultivationSceneIdNode>()));
					goto IL_0068;
				}
			IL_0068:
				goto __obf_state_914_5;
			IL_0092:
				goto __obf_state_914_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationSceneIdNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CultivationSceneIdNode? value)
		{
			int num = 36;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_03d2;
				case 51:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0272;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0169;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0296;
				case 6:
					num = ((b > b2) ? 11 : 2);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_08b1;
				case 14:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_02ef;
				case 21:
					value._grouptag = grouptag;
					goto IL_0272;
				case 27:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0412;
				case 28:
					value = new CultivationSceneIdNode();
					num = (MemoryPackSerializer.release ? 18 : 23);
					break;
				case 9:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_03d2;
				case 35:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_05d0;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CultivationSceneIdNode)), ((b2)), ((b)));
					return;
				case 10:
					value._name = text;
					goto IL_07fa;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_08b1;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_08b1;
				case 29:
					value._tag = text2;
					goto IL_0455;
				case 5:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0873;
				case 45:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0455;
				case 17:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 42:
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
					goto IL_0726;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0412;
				case 52:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_06b8;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_08b1;
				case 13:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_07fa;
				case 33:
					b2 = (byte)num3;
					num = ((b != b2) ? 6 : 4);
					break;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_08b1;
				case 38:
					value._name = text;
					goto IL_0213;
				case 47:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0213;
				case 22:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_070e;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_08b1;
				case 4:
					num = ((value == null) ? 48 : 42);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 20;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 33;
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_08b1;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_08b1;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_08b1;
				case 23:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_04fa;
				case 20:
					value = null;
					return;
				case 53:
					value.nodeIndex = num2;
					return;
				case 44:
					value._tag = text2;
					goto IL_06b8;
				case 55:
					value._UID = uID;
					goto IL_04fa;
				case 49:
					value._ID = iD;
					goto IL_0873;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_08b1;
				case 50:
					value._grouptag = grouptag;
					goto IL_070e;
				case 40:
					value._ID = iD;
					goto IL_05d0;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_08b1;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 2:
					num = ((value == null) ? 9 : 3);
					break;
				case 43:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 26:
					value._UID = uID;
					goto IL_0169;
				case 32:
					value.nodeIndex = num2;
					return;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_08b1;
				case 46:
					if (value == null)
					{
						goto IL_0296;
					}
					goto IL_0726;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_08b1;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_02ef;
				case 12:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 34;
							break;
						}
						goto IL_08b1;
					}
					IL_0873:
					num = 27;
					break;
					IL_0455:
					num = 35;
					break;
					IL_0296:
					num = 28;
					break;
					IL_04fa:
					num = 13;
					break;
					IL_07fa:
					num = 51;
					break;
					IL_05d0:
					num = 14;
					break;
					IL_03d2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 15);
						break;
					}
					goto IL_08b1;
					IL_0169:
					num = 47;
					break;
					IL_070e:
					num = 52;
					break;
					IL_0412:
					num = 43;
					break;
					IL_0213:
					num = 22;
					break;
					IL_08b1:
					num = 46;
					break;
					IL_02ef:
					num = 17;
					break;
					IL_06b8:
					num = 5;
					break;
					IL_0726:
					num = 39;
					break;
					IL_0272:
					num = 45;
					break;
				}
			}
		}
	}
}
