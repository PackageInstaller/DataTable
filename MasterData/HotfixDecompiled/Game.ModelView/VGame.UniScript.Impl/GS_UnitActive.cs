namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Unit显示(隐藏)", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class GS_UnitActive : AGlobalScriptBase, IMemoryPackable<GS_UnitActive>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GS_UnitActiveFormatter : MemoryPackFormatter<GS_UnitActive>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_UnitActive value)
			{
				GS_UnitActive.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_UnitActive value)
			{
				GS_UnitActive.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Entity> target;

		public ValueInput<bool> active;

		[NonSerialized]
		public FlowOutput output;

		static GS_UnitActive()
		{
			GS_UnitActive.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_710_default;
			__obf_state_710_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_UnitActive>())
				{
					goto __obf_state_710_5;
				}
				goto IL_005d;
			__obf_state_710_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_UnitActive>)(new GS_UnitActiveFormatter()));
				goto IL_005d;
			__obf_state_710_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_710_0;
				}
				return;
			__obf_state_710_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_710_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_UnitActive[]>)(new ArrayFormatter<GS_UnitActive>()));
				goto IL_0055;
			__obf_state_710_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_UnitActive[]>())
					{
						goto __obf_state_710_2;
					}
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_710_4;
			IL_005d:
				goto __obf_state_710_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_UnitActive? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_UnitActive? value)
		{
			int num = 54;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_0811;
				case 47:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0126;
				case 19:
					if (value != null)
					{
						goto IL_0288;
					}
					goto IL_0536;
				case 39:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0872;
				case 0:
					value = null;
					return;
				case 31:
					value._UID = uID;
					goto IL_0897;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0132;
				case 34:
					value._tag = text;
					goto IL_07b9;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0132;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_0132;
				case 1:
					value = new GS_UnitActive();
					num = ((!MemoryPackSerializer.release) ? 9 : 15);
					break;
				case 15:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0628;
				case 53:
					value._ID = iD;
					goto IL_06b8;
				case 50:
					value._grouptag = grouptag;
					goto IL_0332;
				case 32:
					num = ((b > b2) ? 36 : 44);
					break;
				case 3:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 46:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_0132;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_0132;
				case 2:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0162;
				case 55:
					value.nodeIndex = num3;
					return;
				case 9:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0897;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0132;
				case 40:
					value._name = text2;
					goto IL_0126;
				case 5:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0811;
				case 29:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0332;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0132;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0536;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_033e;
				case 44:
					num = ((value != null) ? 2 : 11);
					break;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_07b9;
				case 16:
					value._UID = uID;
					goto IL_0628;
				case 20:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_051e;
				case 7:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0288;
				case 11:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_0162;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0132;
				case 37:
					value._name = text2;
					goto IL_01ee;
				case 45:
					b2 = (byte)num2;
					num = ((b != b2) ? 32 : 18);
					break;
				case 43:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_01ee;
				case 42:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_06b8;
				case 10:
					value._grouptag = grouptag;
					goto IL_0866;
				case 52:
					value.nodeIndex = num3;
					return;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0132;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_0132;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 23;
						break;
					}
					goto IL_0132;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
					}
					goto IL_0132;
				case 18:
					num = ((value != null) ? 7 : 33);
					break;
				case 27:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 0;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 45;
					break;
				case 28:
					value._ID = iD;
					goto IL_051e;
				case 13:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0866;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0132;
				case 36:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_UnitActive)), ((b2)), ((b)));
					return;
				case 6:
					value._tag = text;
					goto IL_0872;
				case 30:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_033e;
				case 26:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 41;
							break;
						}
						goto IL_0132;
					}
					IL_0897:
					num = 47;
					break;
					IL_0872:
					num = 20;
					break;
					IL_0332:
					num = 39;
					break;
					IL_06b8:
					num = 5;
					break;
					IL_0866:
					num = 35;
					break;
					IL_0628:
					num = 43;
					break;
					IL_01ee:
					num = 29;
					break;
					IL_0288:
					num = 46;
					break;
					IL_0536:
					num = 1;
					break;
					IL_051e:
					num = 30;
					break;
					IL_033e:
					num = 3;
					break;
					IL_0811:
					num = 27;
					break;
					IL_07b9:
					num = 42;
					break;
					IL_0126:
					num = 13;
					break;
					IL_0162:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 26);
						break;
					}
					goto IL_0132;
					IL_0132:
					num = 19;
					break;
				}
			}
		}
	}
}
