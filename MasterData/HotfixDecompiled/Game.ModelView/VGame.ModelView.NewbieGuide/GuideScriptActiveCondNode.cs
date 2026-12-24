namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("剧本进行中", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideScriptActiveCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideScriptActiveCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideScriptActiveCondNodeFormatter : MemoryPackFormatter<GuideScriptActiveCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScriptActiveCondNode value)
			{
				GuideScriptActiveCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideScriptActiveCondNode value)
			{
				GuideScriptActiveCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("目标剧本ID(0=任意)", 0)]
		[fsSerializeAs("TargetScriptId")]
		[MemoryPackOrder(1)]
		public int TargetScriptId;

		static GuideScriptActiveCondNode()
		{
			GuideScriptActiveCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1230_default;
			__obf_state_1230_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1230_2;
				}
				return;
			__obf_state_1230_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScriptActiveCondNode>)(new GuideScriptActiveCondNodeFormatter()));
				goto IL_0058;
			__obf_state_1230_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideScriptActiveCondNode>())
				{
					goto __obf_state_1230_3;
				}
				goto IL_0058;
			__obf_state_1230_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScriptActiveCondNode[]>)(new ArrayFormatter<GuideScriptActiveCondNode>()));
				goto IL_006e;
			__obf_state_1230_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideScriptActiveCondNode[]>())
				{
					goto __obf_state_1230_1;
				}
				goto IL_006e;
			__obf_state_1230_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0058:
				goto __obf_state_1230_5;
			IL_006e:
				goto __obf_state_1230_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScriptActiveCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.TargetScriptId, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideScriptActiveCondNode? value)
		{
			int num = 40;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int targetScriptId = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					value._tag = text2;
					goto IL_0678;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_0a18;
				case 36:
					b2 = (byte)num3;
					num = ((b != b2) ? 20 : 58);
					break;
				case 59:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 45:
					value.nodeIndex = num2;
					return;
				case 56:
					value.TargetScriptId = targetScriptId;
					goto IL_093e;
				case 60:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0a18;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 46;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 36;
					break;
				case 1:
					value._ID = iD;
					goto IL_0372;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					targetScriptId = value.TargetScriptId;
					num2 = value.nodeIndex;
					goto IL_0956;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0a18;
				case 52:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_06a2;
				case 7:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0a30;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_06a2;
				case 20:
					num = ((b > b2) ? 51 : 6);
					break;
				case 16:
					value._grouptag = grouptag;
					goto IL_02e7;
				case 34:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_090a;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_0a18;
				case 26:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.TargetScriptId = targetScriptId;
					value.nodeIndex = num2;
					return;
				case 35:
					value = new GuideScriptActiveCondNode();
					num = ((!MemoryPackSerializer.release) ? 11 : 41);
					break;
				case 43:
					value._name = text;
					goto IL_05c9;
				case 32:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					targetScriptId = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0956;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_0a18;
				case 13:
					value._tag = text2;
					goto IL_0a30;
				case 41:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_099f;
				case 9:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					targetScriptId = value.TargetScriptId;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetScriptId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_08f2;
				case 57:
					value.TargetScriptId = targetScriptId;
					goto IL_08bb;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_0a18;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideScriptActiveCondNode)), ((b2)), ((b)));
					return;
				case 18:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_093e;
				case 61:
					value._grouptag = grouptag;
					goto IL_0309;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_0a18;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetScriptId)));
					if (b != 7)
					{
						num = 15;
						break;
					}
					goto IL_0a18;
				case 46:
					value = null;
					return;
				case 22:
					value._ID = iD;
					goto IL_090a;
				case 50:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0372;
				case 25:
					value._name = text;
					goto IL_0293;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_0a18;
				case 44:
					if (value != null)
					{
						goto IL_08f2;
					}
					goto IL_09ab;
				case 28:
					value.nodeIndex = num2;
					return;
				case 37:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 3:
					if (4 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0678;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&targetScriptId)), out *(int*)((UIntPtr)(&num2)));
					goto IL_09ab;
				case 55:
					value._UID = uID;
					goto IL_0820;
				case 12:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_05c9;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_0a18;
				case 17:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_02e7;
				case 33:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_0a18;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_0a18;
				case 10:
					if (7 <= b)
					{
						num = 57;
						break;
					}
					goto IL_08bb;
				case 14:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_06ae;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0a18;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_0820;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetScriptId)));
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_0a18;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_06ae;
				case 27:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0309;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 60;
						break;
					}
					goto IL_0a18;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_0a18;
				case 8:
					value._UID = uID;
					goto IL_099f;
				case 6:
					num = ((value != null) ? 24 : 32);
					break;
				case 58:
					num = ((value != null) ? 9 : 38);
					break;
				case 49:
					{
						if (2 <= b)
						{
							num = 25;
							break;
						}
						goto IL_0293;
					}
					IL_0678:
					num = 50;
					break;
					IL_090a:
					num = 52;
					break;
					IL_02e7:
					num = 7;
					break;
					IL_0a18:
					num = 44;
					break;
					IL_06ae:
					num = 10;
					break;
					IL_0a30:
					num = 34;
					break;
					IL_0820:
					num = 49;
					break;
					IL_06a2:
					num = 18;
					break;
					IL_09ab:
					num = 35;
					break;
					IL_0293:
					num = 27;
					break;
					IL_0956:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 5 : 19);
						break;
					}
					goto IL_0a18;
					IL_0309:
					num = 3;
					break;
					IL_093e:
					num = 37;
					break;
					IL_08bb:
					num = 59;
					break;
					IL_08f2:
					num = 26;
					break;
					IL_099f:
					num = 12;
					break;
					IL_05c9:
					num = 17;
					break;
					IL_0372:
					num = 14;
					break;
				}
			}
		}
	}
}
