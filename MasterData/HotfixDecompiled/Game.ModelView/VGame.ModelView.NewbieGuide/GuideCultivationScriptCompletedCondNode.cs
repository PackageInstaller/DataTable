namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("指定养成剧本已完成", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideCultivationScriptCompletedCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideCultivationScriptCompletedCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideCultivationScriptCompletedCondNodeFormatter : MemoryPackFormatter<GuideCultivationScriptCompletedCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCultivationScriptCompletedCondNode value)
			{
				GuideCultivationScriptCompletedCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCultivationScriptCompletedCondNode value)
			{
				GuideCultivationScriptCompletedCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("养成剧本ID", 0)]
		[fsSerializeAs("ScriptId")]
		[MemoryPackOrder(1)]
		public int ScriptId;

		static GuideCultivationScriptCompletedCondNode()
		{
			GuideCultivationScriptCompletedCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1217_default;
			__obf_state_1217_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCultivationScriptCompletedCondNode>)(new GuideCultivationScriptCompletedCondNodeFormatter()));
				goto IL_006d;
			__obf_state_1217_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1217_4;
				}
				return;
			__obf_state_1217_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCultivationScriptCompletedCondNode[]>())
				{
					goto __obf_state_1217_5;
				}
				goto IL_002e;
			__obf_state_1217_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCultivationScriptCompletedCondNode[]>)(new ArrayFormatter<GuideCultivationScriptCompletedCondNode>()));
				goto IL_002e;
			__obf_state_1217_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1217_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuideCultivationScriptCompletedCondNode>())
					{
						goto __obf_state_1217_0;
					}
					goto IL_006d;
				}
			IL_006d:
				goto __obf_state_1217_1;
			IL_002e:
				goto __obf_state_1217_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCultivationScriptCompletedCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCultivationScriptCompletedCondNode? value)
		{
			int num = 12;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int scriptId = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_085c;
				case 14:
					value._grouptag = grouptag;
					goto IL_0403;
				case 5:
					value.nodeIndex = num2;
					return;
				case 20:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_0308;
				case 6:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_085c;
				case 44:
					value._UID = uID;
					goto IL_0564;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_085c;
				case 41:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.ScriptId = scriptId;
					value.nodeIndex = num2;
					return;
				case 46:
					num = ((value != null) ? 7 : 10);
					break;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_085c;
				case 8:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_09fb;
				case 58:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0564;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&scriptId)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0765;
				case 49:
					value.ScriptId = scriptId;
					goto IL_0558;
				case 38:
					value._name = text;
					goto IL_0291;
				case 23:
					value._tag = text2;
					goto IL_0806;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					scriptId = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0592;
				case 33:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0806;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 57;
						break;
					}
					goto IL_085c;
				case 32:
					value.nodeIndex = num2;
					return;
				case 7:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scriptId = value.ScriptId;
					num2 = value.nodeIndex;
					goto IL_0592;
				case 22:
					value._grouptag = grouptag;
					goto IL_07c4;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_085c;
				case 31:
					value._ID = iD;
					goto IL_09fb;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scriptId = value.ScriptId;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0466;
				case 34:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0875;
				case 3:
					value = new GuideCultivationScriptCompletedCondNode();
					num = ((!MemoryPackSerializer.release) ? 58 : 34);
					break;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_085c;
				case 1:
					if (8 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 26:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0403;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_085c;
				case 24:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 35);
					break;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_085c;
				case 43:
					if (value != null)
					{
						goto IL_0466;
					}
					goto IL_0765;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_085c;
				case 55:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0291;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					if (b != 7)
					{
						num = 39;
						break;
					}
					goto IL_085c;
				case 18:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_085c;
				case 35:
					num = ((b > b2) ? 37 : 46);
					break;
				case 13:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0952;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 24;
					}
					else
					{
						num = 17;
					}
					break;
				case 9:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_029d;
				case 53:
					value.ScriptId = scriptId;
					goto IL_0253;
				case 11:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0558;
				case 45:
					value._UID = uID;
					goto IL_0875;
				case 54:
					value._tag = text2;
					goto IL_0308;
				case 17:
					value = null;
					return;
				case 15:
					if (2 <= b)
					{
						num = 60;
						break;
					}
					goto IL_03ed;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_085c;
				case 0:
					num = ((value == null) ? 28 : 4);
					break;
				case 25:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0253;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_029d;
				case 60:
					value._name = text;
					goto IL_03ed;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_085c;
				case 19:
					value._inputPortValues = inputPortValues;
					goto IL_064a;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideCultivationScriptCompletedCondNode)), ((b2)), ((b)));
					return;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_085c;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_085c;
				case 61:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_07c4;
				case 59:
					value._ID = iD;
					goto IL_0952;
				case 27:
					if (8 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 16:
					{
						if (6 <= b)
						{
							num = 19;
							break;
						}
						goto IL_064a;
					}
					IL_07c4:
					num = 20;
					break;
					IL_064a:
					num = 11;
					break;
					IL_0564:
					num = 55;
					break;
					IL_03ed:
					num = 26;
					break;
					IL_0253:
					num = 27;
					break;
					IL_0592:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 6);
						break;
					}
					goto IL_085c;
					IL_029d:
					num = 25;
					break;
					IL_0806:
					num = 13;
					break;
					IL_085c:
					num = 43;
					break;
					IL_0952:
					num = 9;
					break;
					IL_0291:
					num = 61;
					break;
					IL_0558:
					num = 1;
					break;
					IL_0765:
					num = 3;
					break;
					IL_0308:
					num = 8;
					break;
					IL_09fb:
					num = 16;
					break;
					IL_0403:
					num = 33;
					break;
					IL_0875:
					num = 15;
					break;
					IL_0466:
					num = 41;
					break;
				}
			}
		}
	}
}
