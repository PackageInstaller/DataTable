namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("剧本是否已开过", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideScriptStartedCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideScriptStartedCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideScriptStartedCondNodeFormatter : MemoryPackFormatter<GuideScriptStartedCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScriptStartedCondNode value)
			{
				GuideScriptStartedCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideScriptStartedCondNode value)
			{
				GuideScriptStartedCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("剧本ID", 0)]
		[fsSerializeAs("ScriptId")]
		[MemoryPackOrder(1)]
		public int ScriptId;

		static GuideScriptStartedCondNode()
		{
			GuideScriptStartedCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1231_default;
			__obf_state_1231_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScriptStartedCondNode[]>)(new ArrayFormatter<GuideScriptStartedCondNode>()));
				goto IL_0048;
			__obf_state_1231_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1231_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideScriptStartedCondNode>)(new GuideScriptStartedCondNodeFormatter()));
				goto IL_0079;
			__obf_state_1231_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideScriptStartedCondNode[]>())
				{
					goto __obf_state_1231_1;
				}
				goto IL_0048;
			__obf_state_1231_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideScriptStartedCondNode>())
				{
					goto __obf_state_1231_5;
				}
				goto IL_0079;
			__obf_state_1231_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1231_0;
					}
					return;
				}
			IL_0048:
				goto __obf_state_1231_4;
			IL_0079:
				goto __obf_state_1231_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideScriptStartedCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideScriptStartedCondNode? value)
		{
			int num = 46;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int scriptId = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 20:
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
					goto IL_026a;
				case 37:
					value.ScriptId = scriptId;
					goto IL_050a;
				case 18:
					b2 = (byte)num3;
					num = ((b == b2) ? 6 : 35);
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_06cc;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_06cc;
				case 14:
					value._name = text;
					goto IL_0935;
				case 42:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_03f7;
				case 6:
					num = ((value != null) ? 20 : 38);
					break;
				case 35:
					num = ((b <= b2) ? 19 : 43);
					break;
				case 22:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					scriptId = value.ScriptId;
					num2 = value.nodeIndex;
					goto IL_0403;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 29;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 18;
					break;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_06cc;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_06cc;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_06cc;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_06cc;
				case 44:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_02e4;
				case 51:
					value.nodeIndex = num2;
					return;
				case 24:
					value._tag = text2;
					goto IL_05be;
				case 32:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_09b9;
				case 10:
					value._grouptag = grouptag;
					goto IL_080a;
				case 54:
					value.nodeIndex = num2;
					return;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_05e2;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_06cc;
				case 0:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0473;
				case 60:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 52:
					value = new GuideScriptStartedCondNode();
					num = (MemoryPackSerializer.release ? 15 : 58);
					break;
				case 48:
					value._name = text;
					goto IL_03f7;
				case 11:
					value.ScriptId = scriptId;
					goto IL_02e4;
				case 56:
					value._UID = uID;
					goto IL_02f0;
				case 58:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0443;
				case 47:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					goto IL_050a;
				case 19:
					num = ((value != null) ? 22 : 40);
					break;
				case 28:
					value._ID = iD;
					goto IL_042a;
				case 53:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_05be;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&scriptId)), out *(int*)((UIntPtr)(&num2)));
					goto IL_09a1;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_0473;
				case 31:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0935;
				case 21:
					value._ID = iD;
					goto IL_09b9;
				case 12:
					value._tag = text2;
					goto IL_0320;
				case 29:
					value = null;
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					if (b != 7)
					{
						num = 8;
						break;
					}
					goto IL_06cc;
				case 41:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_078b;
				case 15:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_02f0;
				case 26:
					value._UID = uID;
					goto IL_0443;
				case 45:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_080a;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_06cc;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_06cc;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_06cc;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_06cc;
				case 39:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 9:
					if (value != null)
					{
						goto IL_026a;
					}
					goto IL_09a1;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_06cc;
				case 4:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_05e2;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideScriptStartedCondNode)), ((b2)), ((b)));
					return;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_06cc;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&scriptId)));
					if (b != 7)
					{
						num = 23;
						break;
					}
					goto IL_06cc;
				case 57:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_042a;
				case 61:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.ScriptId = scriptId;
					value.nodeIndex = num2;
					return;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0320;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_06cc;
				case 40:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					scriptId = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0403;
				case 13:
					{
						value._grouptag = grouptag;
						goto IL_078b;
					}
					IL_05be:
					num = 32;
					break;
					IL_050a:
					num = 60;
					break;
					IL_02e4:
					num = 39;
					break;
					IL_06cc:
					num = 9;
					break;
					IL_078b:
					num = 53;
					break;
					IL_0320:
					num = 57;
					break;
					IL_09a1:
					num = 52;
					break;
					IL_042a:
					num = 4;
					break;
					IL_026a:
					num = 61;
					break;
					IL_0935:
					num = 45;
					break;
					IL_03f7:
					num = 41;
					break;
					IL_0443:
					num = 31;
					break;
					IL_02f0:
					num = 42;
					break;
					IL_0403:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 59 : 2);
						break;
					}
					goto IL_06cc;
					IL_0473:
					num = 44;
					break;
					IL_05e2:
					num = 47;
					break;
					IL_080a:
					num = 1;
					break;
					IL_09b9:
					num = 0;
					break;
				}
			}
		}
	}
}
