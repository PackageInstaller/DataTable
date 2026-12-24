namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("副本条件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideDungeonCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideDungeonCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideDungeonCondNodeFormatter : MemoryPackFormatter<GuideDungeonCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideDungeonCondNode value)
			{
				GuideDungeonCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideDungeonCondNode value)
			{
				GuideDungeonCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("副本ID列表(任一命中)", 0)]
		[fsSerializeAs("DungeonIds")]
		[MemoryPackOrder(1)]
		public List<int> DungeonIds = new List<int>();

		[Game.Base.UniScript.CanvasCore.Design.Name("副本类型(未知=不限)", 0)]
		[fsSerializeAs("DungeonType")]
		[MemoryPackOrder(2)]
		public EDungeonType DungeonType;

		static GuideDungeonCondNode()
		{
			GuideDungeonCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1219_default;
			__obf_state_1219_6:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideDungeonCondNode[]>())
				{
					goto __obf_state_1219_2;
				}
				goto IL_00a9;
			__obf_state_1219_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideDungeonCondNode>())
				{
					goto __obf_state_1219_8;
				}
				goto IL_00b4;
			__obf_state_1219_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideDungeonCondNode[]>)(new ArrayFormatter<GuideDungeonCondNode>()));
				goto IL_00a9;
			__obf_state_1219_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EDungeonType>())
				{
					goto __obf_state_1219_1;
				}
				return;
			__obf_state_1219_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_0129;
			__obf_state_1219_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00d0;
			__obf_state_1219_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1219_5;
				}
				goto IL_00d0;
			__obf_state_1219_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_1219_0;
				}
				goto IL_0129;
			__obf_state_1219_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EDungeonType>)(new UnmanagedFormatter<EDungeonType>()));
				return;
			__obf_state_1219_8:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideDungeonCondNode>)(new GuideDungeonCondNodeFormatter()));
					goto IL_00b4;
				}
			IL_00a9:
				goto __obf_state_1219_7;
			IL_00b4:
				goto __obf_state_1219_6;
			IL_00d0:
				goto __obf_state_1219_4;
			IL_0129:
				goto __obf_state_1219_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideDungeonCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.DungeonIds);
			writer.WriteUnmanaged(in value.DungeonType, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideDungeonCondNode? value)
		{
			int num = 34;
			int iD = default;
			List<int> dungeonIds = default;
			byte b = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			EDungeonType dungeonType = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					value._ID = iD;
					goto IL_02ff;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&dungeonIds)));
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_01af;
				case 36:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_064e;
				case 7:
					num = ((value == null) ? 46 : 67);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 57;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 9 : 9);
					num = 8;
					break;
				case 26:
					value._name = text2;
					goto IL_09fa;
				case 46:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					dungeonIds = null;
					dungeonType = (EDungeonType)(0);
					num2 = 0;
					goto IL_01c7;
				case 24:
					if (4 <= b)
					{
						num = 63;
						break;
					}
					goto IL_017b;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_01af;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_0546;
				case 64:
					value.DungeonType = dungeonType;
					goto IL_034b;
				case 35:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_08e8;
				case 54:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0708;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_01af;
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 49 : 9);
					break;
				case 56:
					value._grouptag = grouptag;
					goto IL_0197;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_01af;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_01af;
				case 6:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0131;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_01af;
				case 20:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_01af;
				case 23:
					value._grouptag = grouptag;
					goto IL_064e;
				case 45:
					if (3 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0197;
				case 22:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 51:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_0443;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 58;
						break;
					}
					goto IL_01af;
				case 61:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 59;
						break;
					}
					goto IL_01af;
				case 65:
					value = new GuideDungeonCondNode();
					num = (MemoryPackSerializer.release ? 3 : 51);
					break;
				case 0:
					value._name = text2;
					goto IL_04df;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDungeonType>(out *(EDungeonType*)((UIntPtr)(&dungeonType)));
					if (b != 8)
					{
						num = 40;
						break;
					}
					goto IL_01af;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_01af;
				case 66:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 60;
						break;
					}
					goto IL_08dc;
				case 10:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.DungeonIds = dungeonIds;
					value.DungeonType = dungeonType;
					value.nodeIndex = num2;
					return;
				case 60:
					value._tag = text;
					goto IL_08dc;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDungeonType>(out *(EDungeonType*)((UIntPtr)(&dungeonType)));
					if (b != 8)
					{
						num = 44;
						break;
					}
					goto IL_01af;
				case 5:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0552;
				case 16:
					value.DungeonIds = dungeonIds;
					goto IL_0708;
				case 62:
					if (value == null)
					{
						goto IL_0642;
					}
					goto IL_06f0;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_01af;
				case 12:
					value.nodeIndex = num2;
					return;
				case 43:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_09fa;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_01af;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					dungeonIds = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDungeonType, int>(out *(EDungeonType*)((UIntPtr)(&dungeonType)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0642;
				case 47:
					value.nodeIndex = num2;
					return;
				case 17:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_02ff;
				case 25:
					value.DungeonIds = dungeonIds;
					goto IL_0131;
				case 53:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					dungeonIds = value.DungeonIds;
					dungeonType = value.DungeonType;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&dungeonIds)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDungeonType>(out *(EDungeonType*)((UIntPtr)(&dungeonType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_06f0;
				case 3:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_03fb;
				case 21:
					value.DungeonType = dungeonType;
					goto IL_0552;
				case 59:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_01af;
				case 41:
					value._ID = iD;
					goto IL_08e8;
				case 37:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_034b;
				case 57:
					value = null;
					return;
				case 39:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_04df;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&dungeonIds)));
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_01af;
				case 19:
					value._UID = uID;
					goto IL_0443;
				case 63:
					value._tag = text;
					goto IL_017b;
				case 42:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0546;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_0468;
				case 67:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					dungeonIds = value.DungeonIds;
					dungeonType = value.DungeonType;
					num2 = value.nodeIndex;
					goto IL_01c7;
				case 9:
					num = ((b > b2) ? 32 : 7);
					break;
				case 28:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0468;
				case 4:
					value._UID = uID;
					goto IL_03fb;
				case 49:
					num = ((value == null) ? 2 : 53);
					break;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 61;
						break;
					}
					goto IL_01af;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideDungeonCondNode)), ((b2)), ((b)));
					return;
				case 29:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						if (b != 6)
						{
							num = 31;
							break;
						}
						goto IL_01af;
					}
					IL_0131:
					num = 37;
					break;
					IL_02ff:
					num = 42;
					break;
					IL_0468:
					num = 54;
					break;
					IL_0197:
					num = 24;
					break;
					IL_09fa:
					num = 36;
					break;
					IL_03fb:
					num = 39;
					break;
					IL_01af:
					num = 62;
					break;
					IL_0708:
					num = 5;
					break;
					IL_06f0:
					num = 10;
					break;
					IL_0642:
					num = 65;
					break;
					IL_0552:
					num = 20;
					break;
					IL_08e8:
					num = 28;
					break;
					IL_08dc:
					num = 35;
					break;
					IL_034b:
					num = 22;
					break;
					IL_04df:
					num = 45;
					break;
					IL_0546:
					num = 6;
					break;
					IL_064e:
					num = 66;
					break;
					IL_0443:
					num = 43;
					break;
					IL_017b:
					num = 17;
					break;
					IL_01c7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 48 : 11);
						break;
					}
					goto IL_01af;
				}
			}
		}
	}
}
