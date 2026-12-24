namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("剧本是否已解锁", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideScriptUnlockedCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideScriptUnlockedCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideScriptUnlockedCondNodeFormatter : MemoryPackFormatter<GuideScriptUnlockedCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScriptUnlockedCondNode value)
			{
				GuideScriptUnlockedCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideScriptUnlockedCondNode value)
			{
				GuideScriptUnlockedCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("剧本ID", 0)]
		[fsSerializeAs("ScriptId")]
		[MemoryPackOrder(1)]
		public int ScriptId;

		static GuideScriptUnlockedCondNode()
		{
			GuideScriptUnlockedCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1232_default;
			__obf_state_1232_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScriptUnlockedCondNode>)(new GuideScriptUnlockedCondNodeFormatter()));
				goto IL_0081;
			__obf_state_1232_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideScriptUnlockedCondNode>())
				{
					goto __obf_state_1232_5;
				}
				goto IL_0081;
			__obf_state_1232_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1232_0;
				}
				return;
			__obf_state_1232_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideScriptUnlockedCondNode[]>())
				{
					goto __obf_state_1232_2;
				}
				goto IL_0037;
			__obf_state_1232_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScriptUnlockedCondNode[]>)(new ArrayFormatter<GuideScriptUnlockedCondNode>()));
				goto IL_0037;
			__obf_state_1232_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0081:
				goto __obf_state_1232_3;
			IL_0037:
				goto __obf_state_1232_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScriptUnlockedCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.ScriptId, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideScriptUnlockedCondNode? value)
		{
			int num = 38;
			int num2 = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int scriptId = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_064a;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_064a;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_03fe;
				case 60:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0972;
				case 29:
					value = null;
					return;
				case 22:
					value.ScriptId = scriptId;
					goto IL_08b5;
				case 24:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0422;
				case 59:
					value._name = text2;
					goto IL_01bb;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_064a;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 17;
						break;
					}
					goto IL_064a;
				case 3:
					num = ((value == null) ? 48 : 27);
					break;
				case 26:
					value._grouptag = grouptag;
					goto IL_07c7;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_064a;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_0197;
				case 31:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0416;
				case 14:
					value.nodeIndex = num2;
					return;
				case 35:
					if (8 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 32:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					goto IL_08b5;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_064a;
				case 49:
					value._ID = iD;
					goto IL_0416;
				case 0:
					value._tag = text;
					goto IL_0447;
				case 7:
					b2 = (byte)num3;
					num = ((b != b2) ? 51 : 3);
					break;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0447;
				case 2:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0197;
				case 33:
					value._UID = uID;
					goto IL_0303;
				case 4:
					if (value != null)
					{
						goto IL_0123;
					}
					goto IL_09f4;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_064a;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_064a;
				case 11:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0786;
				case 27:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scriptId = value.ScriptId;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0123;
				case 56:
					value = new GuideScriptUnlockedCondNode();
					num = ((!MemoryPackSerializer.release) ? 20 : 24);
					break;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&scriptId)), out *(int*)((UIntPtr)(&num2)));
					goto IL_09f4;
				case 19:
					value._ID = iD;
					goto IL_0786;
				case 12:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_03fe;
				case 50:
					value._name = text2;
					goto IL_0497;
				case 46:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_01bb;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_064a;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_064a;
				case 5:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.ScriptId = scriptId;
					value.nodeIndex = num2;
					return;
				case 16:
					value._UID = uID;
					goto IL_0422;
				case 41:
					num = ((value == null) ? 18 : 21);
					break;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0303;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_064a;
				case 57:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0497;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 58;
						break;
					}
					goto IL_064a;
				case 47:
					if (8 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideScriptUnlockedCondNode)), ((b2)), ((b)));
					return;
				case 18:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					scriptId = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					goto IL_0792;
				case 51:
					num = ((b > b2) ? 42 : 41);
					break;
				case 54:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_01db;
				case 21:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scriptId = value.ScriptId;
					num2 = value.nodeIndex;
					goto IL_0792;
				case 8:
					value._grouptag = grouptag;
					goto IL_01db;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					if (b != 7)
					{
						num = 55;
						break;
					}
					goto IL_064a;
				case 36:
					value._tag = text;
					goto IL_02f7;
				case 61:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_07c7;
				case 44:
					value.ScriptId = scriptId;
					goto IL_0972;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 29;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 7;
					break;
				case 34:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_02f7;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_064a;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_064a;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_064a;
				case 43:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_064a:
					num = 4;
					break;
					IL_0422:
					num = 46;
					break;
					IL_0447:
					num = 11;
					break;
					IL_02f7:
					num = 31;
					break;
					IL_08b5:
					num = 47;
					break;
					IL_01db:
					num = 34;
					break;
					IL_0792:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 28);
						break;
					}
					goto IL_064a;
					IL_0416:
					num = 12;
					break;
					IL_0197:
					num = 60;
					break;
					IL_0972:
					num = 35;
					break;
					IL_07c7:
					num = 53;
					break;
					IL_0497:
					num = 54;
					break;
					IL_03fe:
					num = 32;
					break;
					IL_0786:
					num = 2;
					break;
					IL_01bb:
					num = 61;
					break;
					IL_0123:
					num = 5;
					break;
					IL_09f4:
					num = 56;
					break;
					IL_0303:
					num = 57;
					break;
				}
			}
		}
	}
}
