namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("联赛注册", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class LeagueRigisterNode : TriggerNode, IMemoryPackable<LeagueRigisterNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class LeagueRigisterNodeFormatter : MemoryPackFormatter<LeagueRigisterNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LeagueRigisterNode value)
			{
				LeagueRigisterNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LeagueRigisterNode value)
			{
				LeagueRigisterNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public Flow cachedFlow;

		public override bool blockOnPrepare => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		static LeagueRigisterNode()
		{
			LeagueRigisterNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_968_default;
			__obf_state_968_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_968_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_968_4;
				}
				return;
			__obf_state_968_2:
				if (!MemoryPackFormatterProvider.IsRegistered<LeagueRigisterNode[]>())
				{
					goto __obf_state_968_5;
				}
				goto IL_007f;
			__obf_state_968_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LeagueRigisterNode[]>)(new ArrayFormatter<LeagueRigisterNode>()));
				goto IL_007f;
			__obf_state_968_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<LeagueRigisterNode>)(new LeagueRigisterNodeFormatter()));
				goto IL_0077;
			__obf_state_968_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<LeagueRigisterNode>())
					{
						goto __obf_state_968_0;
					}
					goto IL_0077;
				}
			IL_0077:
				goto __obf_state_968_2;
			IL_007f:
				goto __obf_state_968_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LeagueRigisterNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LeagueRigisterNode? value)
		{
			int num = 14;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			string text = default;
			string text2 = default;
			int iD = default;
			string uID = default;
			string grouptag = default;
			while (true)
			{
				switch (num)
				{
				case 46:
					num = ((b <= b2) ? 1 : 12);
					break;
				case 36:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 38:
					value._tag = text2;
					goto IL_0829;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_05a7;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_05a7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 2;
					}
					else
					{
						num = 11;
					}
					break;
				case 16:
					value._name = text;
					goto IL_0562;
				case 1:
					num = ((value == null) ? 31 : 29);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_05a7;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_05a7;
				case 41:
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
					goto IL_01f3;
				case 4:
					value._grouptag = grouptag;
					goto IL_01c3;
				case 0:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 15:
					if (value != null)
					{
						goto IL_01f3;
					}
					goto IL_050e;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_050e;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_0556;
				case 45:
					value._grouptag = grouptag;
					goto IL_0152;
				case 5:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0562;
				case 3:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 26:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01c3;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_05a7;
				case 55:
					value._UID = uID;
					goto IL_032d;
				case 6:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0609;
				case 21:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0556;
				case 2:
					b2 = (byte)num3;
					num = ((b != b2) ? 46 : 25);
					break;
				case 24:
					value._ID = iD;
					goto IL_0609;
				case 39:
					if ((1) <= b)
					{
						num = 48;
						break;
					}
					goto IL_015e;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_05a7;
				case 10:
					value._tag = text2;
					goto IL_081d;
				case 49:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0701;
				case 11:
					value = null;
					return;
				case 48:
					value._UID = uID;
					goto IL_015e;
				case 40:
					value._name = text;
					goto IL_0701;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_05a7;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 53;
						break;
					}
					goto IL_05a7;
				case 19:
					value.nodeIndex = num2;
					return;
				case 8:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0528;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_05a7;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_05a7;
				case 52:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_081d;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_05a7;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_0528;
				case 9:
					value.nodeIndex = num2;
					return;
				case 47:
					if ((1) <= b)
					{
						num = 55;
						break;
					}
					goto IL_032d;
				case 32:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_06a9;
				case 25:
					num = ((value == null) ? 54 : 41);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_05a7;
				case 27:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0152;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(LeagueRigisterNode)), ((b2)), ((b)));
					return;
				case 13:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0829;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_05a7;
				case 35:
					value._ID = iD;
					goto IL_06a9;
				case 31:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0782;
				case 30:
					value = new LeagueRigisterNode();
					num = ((!MemoryPackSerializer.release) ? 39 : 47);
					break;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_05a7;
				case 29:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.nodeIndex;
						goto IL_0782;
					}
					IL_0782:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 23);
						break;
					}
					goto IL_05a7;
					IL_0829:
					num = 32;
					break;
					IL_0152:
					num = 13;
					break;
					IL_0556:
					num = 3;
					break;
					IL_050e:
					num = 30;
					break;
					IL_06a9:
					num = 8;
					break;
					IL_01c3:
					num = 52;
					break;
					IL_01f3:
					num = 0;
					break;
					IL_0528:
					num = 36;
					break;
					IL_05a7:
					num = 15;
					break;
					IL_0701:
					num = 26;
					break;
					IL_081d:
					num = 6;
					break;
					IL_015e:
					num = 49;
					break;
					IL_0562:
					num = 27;
					break;
					IL_0609:
					num = 21;
					break;
					IL_032d:
					num = 5;
					break;
				}
			}
		}
	}
}
