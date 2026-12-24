namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置动画animator参数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("VGame/动画", "")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class TS_SetAnimatorParam : ATargetScriptBase, IMemoryPackable<TS_SetAnimatorParam>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class TS_SetAnimatorParamFormatter : MemoryPackFormatter<TS_SetAnimatorParam>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetAnimatorParam value)
			{
				TS_SetAnimatorParam.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_SetAnimatorParam value)
			{
				TS_SetAnimatorParam.Deserialize(ref reader, ref value);
			}
		}

		static TS_SetAnimatorParam()
		{
			TS_SetAnimatorParam.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_712_default;
			__obf_state_712_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetAnimatorParam[]>())
				{
					goto __obf_state_712_1;
				}
				goto IL_0042;
			__obf_state_712_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_SetAnimatorParam>())
				{
					goto __obf_state_712_3;
				}
				goto IL_0095;
			__obf_state_712_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetAnimatorParam[]>)(new ArrayFormatter<TS_SetAnimatorParam>()));
				goto IL_0042;
			__obf_state_712_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_SetAnimatorParam>)(new TS_SetAnimatorParamFormatter()));
				goto IL_0095;
			__obf_state_712_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_712_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_712_0;
					}
					return;
				}
			IL_0042:
				goto __obf_state_712_5;
			IL_0095:
				goto __obf_state_712_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_SetAnimatorParam? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_SetAnimatorParam? value)
		{
			int num = 34;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int iD = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 21;
						break;
					}
					goto IL_065d;
				case 16:
					if (3 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_06df;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_06bd;
				case 30:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_078e;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 53;
						break;
					}
					goto IL_065d;
				case 13:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 12;
						break;
					}
					goto IL_065d;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 0;
						break;
					}
					goto IL_065d;
				case 5:
					value._ID = iD;
					goto IL_0549;
				case 44:
					value._grouptag = grouptag;
					goto IL_0429;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 2;
						break;
					}
					goto IL_065d;
				case 46:
					b = (byte)num3;
					num = ((b2 != b) ? 32 : 47);
					break;
				case 4:
					value._UID = uID;
					goto IL_0900;
				case 38:
					if (4 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_0168;
				case 19:
					if ((1) <= b2)
					{
						num = 4;
						break;
					}
					goto IL_0900;
				case 43:
					if (value == null)
					{
						goto IL_0309;
					}
					goto IL_072c;
				case 37:
					if (5 <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0549;
				case 41:
					if (5 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_0897;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 36;
						break;
					}
					goto IL_065d;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 39;
						break;
					}
					goto IL_065d;
				case 10:
					if (2 <= b2)
					{
						num = 35;
						break;
					}
					goto IL_022b;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 45;
						break;
					}
					goto IL_065d;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != 7)
					{
					}
					goto IL_065d;
				case 14:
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
					goto IL_072c;
				case 9:
					value._UID = uID;
					goto IL_032d;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_0520;
				case 28:
					num = ((value != null) ? 55 : 30);
					break;
				case 25:
					if (6 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_06bd;
				case 35:
					value._name = text;
					goto IL_022b;
				case 31:
					if (6 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_0520;
				case 18:
					if (3 <= b2)
					{
						num = 44;
						break;
					}
					goto IL_0429;
				case 49:
					if (7 <= b2)
					{
						num = 48;
						break;
					}
					return;
				case 6:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 7;
						break;
					}
					goto IL_065d;
				case 40:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 46;
					}
					else
					{
						num = 40;
					}
					break;
				case 22:
					if (2 <= b2)
					{
						num = 52;
						break;
					}
					goto IL_0776;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 20;
						break;
					}
					goto IL_065d;
				case 42:
					value.nodeIndex = num2;
					return;
				case 33:
					value._grouptag = grouptag;
					goto IL_06df;
				case 11:
					value._ID = iD;
					goto IL_0897;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_065d;
				case 52:
					value._name = text;
					goto IL_0776;
				case 32:
					num = ((b2 > b) ? 24 : 28);
					break;
				case 27:
					if ((1) <= b2)
					{
						num = 9;
						break;
					}
					goto IL_032d;
				case 15:
					if (4 <= b2)
					{
						num = 54;
						break;
					}
					goto IL_0291;
				case 54:
					value._tag = text2;
					goto IL_0291;
				case 47:
					num = ((value != null) ? 14 : 26);
					break;
				case 3:
					if (7 <= b2)
					{
						num = 42;
						break;
					}
					return;
				case 55:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_078e;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 51;
						break;
					}
					goto IL_065d;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 13;
						break;
					}
					goto IL_065d;
				case 29:
					value = new TS_SetAnimatorParam();
					num = (MemoryPackSerializer.release ? 27 : 19);
					break;
				case 48:
					value.nodeIndex = num2;
					return;
				case 50:
					value._tag = text2;
					goto IL_0168;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_SetAnimatorParam)), ((b)), ((b2)));
					return;
				case 26:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						goto IL_0309;
					}
					IL_06bd:
					num = 49;
					break;
					IL_0897:
					num = 31;
					break;
					IL_072c:
					num = 6;
					break;
					IL_0291:
					num = 37;
					break;
					IL_0309:
					num = 29;
					break;
					IL_078e:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 1 : 23);
						break;
					}
					goto IL_065d;
					IL_0776:
					num = 18;
					break;
					IL_0168:
					num = 41;
					break;
					IL_065d:
					num = 43;
					break;
					IL_0900:
					num = 22;
					break;
					IL_06df:
					num = 15;
					break;
					IL_0429:
					num = 38;
					break;
					IL_0549:
					num = 25;
					break;
					IL_0520:
					num = 3;
					break;
					IL_032d:
					num = 10;
					break;
					IL_022b:
					num = 16;
					break;
				}
			}
		}
	}
}
