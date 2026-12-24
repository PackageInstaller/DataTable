namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("我推最少关注主播", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideMyidolFollowStreamerNode : GuideBoolCondNodeBase, IMemoryPackable<GuideMyidolFollowStreamerNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideMyidolFollowStreamerNodeFormatter : MemoryPackFormatter<GuideMyidolFollowStreamerNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideMyidolFollowStreamerNode value)
			{
				GuideMyidolFollowStreamerNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideMyidolFollowStreamerNode value)
			{
				GuideMyidolFollowStreamerNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("关注主播数量", 0)]
		[fsSerializeAs("FollowStreamerCount")]
		[MemoryPackOrder(1)]
		public int FollowStreamerCount;

		static GuideMyidolFollowStreamerNode()
		{
			GuideMyidolFollowStreamerNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1226_default;
			__obf_state_1226_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1226_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideMyidolFollowStreamerNode[]>)(new ArrayFormatter<GuideMyidolFollowStreamerNode>()));
				goto IL_006e;
			__obf_state_1226_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1226_4;
				}
				return;
			__obf_state_1226_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideMyidolFollowStreamerNode[]>())
				{
					goto __obf_state_1226_5;
				}
				goto IL_006e;
			__obf_state_1226_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideMyidolFollowStreamerNode>())
				{
					goto __obf_state_1226_0;
				}
				goto IL_003f;
			__obf_state_1226_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideMyidolFollowStreamerNode>)(new GuideMyidolFollowStreamerNodeFormatter()));
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_1226_3;
			IL_006e:
				goto __obf_state_1226_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideMyidolFollowStreamerNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.FollowStreamerCount, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideMyidolFollowStreamerNode? value)
		{
			int num = 2;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int iD = default;
			byte b2 = default;
			int followStreamerCount = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_07c6;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_07c6;
				case 34:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0834;
				case 44:
					value._name = text2;
					goto IL_05ac;
				case 43:
					value._inputPortValues = inputPortValues;
					goto IL_0190;
				case 5:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_065f;
				case 46:
					value._grouptag = grouptag;
					goto IL_019c;
				case 7:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_07c6;
				case 60:
					value.nodeIndex = num2;
					return;
				case 24:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_024b;
				case 36:
					value.nodeIndex = num2;
					return;
				case 38:
					value._ID = iD;
					goto IL_02a0;
				case 40:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 1:
					value._grouptag = grouptag;
					goto IL_02ac;
				case 26:
					value = new GuideMyidolFollowStreamerNode();
					num = ((!MemoryPackSerializer.release) ? 53 : 24);
					break;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideMyidolFollowStreamerNode)), ((b2)), ((b)));
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_07c6;
				case 30:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					followStreamerCount = 0;
					num2 = 0;
					goto IL_0677;
				case 56:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&followStreamerCount)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0a2e;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_07c6;
				case 31:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_02ac;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_07c6;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 35;
						break;
					}
					goto IL_07c6;
				case 49:
					value._UID = uID;
					goto IL_024b;
				case 39:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.FollowStreamerCount = followStreamerCount;
					value.nodeIndex = num2;
					return;
				case 33:
					if (6 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0190;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&followStreamerCount)));
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_07c6;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_07c6;
				case 52:
					value._name = text2;
					goto IL_065f;
				case 19:
					if (4 <= b)
					{
						num = 59;
						break;
					}
					goto IL_08c6;
				case 55:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0231;
				case 18:
					value.FollowStreamerCount = followStreamerCount;
					goto IL_0212;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 15;
					}
					else
					{
						num = 32;
					}
					break;
				case 48:
					value.FollowStreamerCount = followStreamerCount;
					goto IL_0143;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&followStreamerCount)));
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_07c6;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 54 : 3);
					break;
				case 37:
					if (value != null)
					{
						goto IL_08f9;
					}
					goto IL_0a2e;
				case 25:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_02a0;
				case 4:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0212;
				case 57:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_019c;
				case 45:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					followStreamerCount = value.FollowStreamerCount;
					num2 = value.nodeIndex;
					goto IL_0677;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_07c6;
				case 59:
					value._tag = text;
					goto IL_08c6;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_07c6;
				case 61:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0767;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_07c6;
				case 22:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_05ac;
				case 16:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 21:
					value._ID = iD;
					goto IL_0231;
				case 6:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0143;
				case 54:
					num = ((b > b2) ? 13 : 10);
					break;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_07c6;
				case 3:
					num = ((value != null) ? 29 : 56);
					break;
				case 58:
					value._UID = uID;
					goto IL_0555;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_07c6;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_07c6;
				case 32:
					value = null;
					return;
				case 10:
					num = ((value != null) ? 45 : 30);
					break;
				case 29:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					followStreamerCount = value.FollowStreamerCount;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&followStreamerCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_08f9;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_0834;
				case 41:
					value._tag = text;
					goto IL_0767;
				case 53:
					{
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 58;
							break;
						}
						goto IL_0555;
					}
					IL_07c6:
					num = 37;
					break;
					IL_0555:
					num = 22;
					break;
					IL_0a2e:
					num = 26;
					break;
					IL_0677:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 42 : 17);
						break;
					}
					goto IL_07c6;
					IL_065f:
					num = 57;
					break;
					IL_0190:
					num = 4;
					break;
					IL_0767:
					num = 55;
					break;
					IL_05ac:
					num = 31;
					break;
					IL_08f9:
					num = 39;
					break;
					IL_02ac:
					num = 19;
					break;
					IL_0143:
					num = 16;
					break;
					IL_02a0:
					num = 33;
					break;
					IL_0834:
					num = 6;
					break;
					IL_0212:
					num = 40;
					break;
					IL_024b:
					num = 5;
					break;
					IL_0231:
					num = 34;
					break;
					IL_08c6:
					num = 25;
					break;
					IL_019c:
					num = 61;
					break;
				}
			}
		}
	}
}
