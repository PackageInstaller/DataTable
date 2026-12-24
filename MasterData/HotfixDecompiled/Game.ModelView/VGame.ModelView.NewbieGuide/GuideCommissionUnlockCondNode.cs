namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("赛事委托解锁", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideCommissionUnlockCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideCommissionUnlockCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideCommissionUnlockCondNodeFormatter : MemoryPackFormatter<GuideCommissionUnlockCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCommissionUnlockCondNode value)
			{
				GuideCommissionUnlockCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCommissionUnlockCondNode value)
			{
				GuideCommissionUnlockCondNode.Deserialize(ref reader, ref value);
			}
		}

		static GuideCommissionUnlockCondNode()
		{
			GuideCommissionUnlockCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1214_default;
			__obf_state_1214_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCommissionUnlockCondNode[]>)(new ArrayFormatter<GuideCommissionUnlockCondNode>()));
				goto IL_0098;
			__obf_state_1214_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1214_2;
				}
				return;
			__obf_state_1214_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1214_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCommissionUnlockCondNode>)(new GuideCommissionUnlockCondNodeFormatter()));
				goto IL_008d;
			__obf_state_1214_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCommissionUnlockCondNode[]>())
				{
					goto __obf_state_1214_3;
				}
				goto IL_0098;
			__obf_state_1214_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuideCommissionUnlockCondNode>())
					{
						goto __obf_state_1214_1;
					}
					goto IL_008d;
				}
			IL_0098:
				goto __obf_state_1214_5;
			IL_008d:
				goto __obf_state_1214_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCommissionUnlockCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCommissionUnlockCondNode? value)
		{
			int num = 37;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_0697;
				case 40:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_02ef;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_0936;
				case 50:
					b2 = (byte)num3;
					num = ((b == b2) ? 55 : 13);
					break;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_0868;
				case 4:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0868;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 50;
					}
					else
					{
						num = 54;
					}
					break;
				case 8:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_046e;
				case 25:
					if (value != null)
					{
						goto IL_0126;
					}
					goto IL_089b;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_0697;
				case 23:
					value = new GuideCommissionUnlockCondNode();
					num = ((!MemoryPackSerializer.release) ? 49 : 46);
					break;
				case 54:
					value = null;
					return;
				case 49:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_067b;
				case 10:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0250;
				case 48:
					value.nodeIndex = num2;
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0697;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0697;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0697;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideCommissionUnlockCondNode)), ((b2)), ((b)));
					return;
				case 2:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_056b;
				case 16:
					value._ID = iD;
					goto IL_03ae;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0697;
				case 32:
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
					goto IL_0126;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_0697;
				case 5:
					value._grouptag = grouptag;
					goto IL_046e;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0697;
				case 12:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 34:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02b1;
				case 30:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0874;
				case 55:
					num = ((value == null) ? 39 : 32);
					break;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_056b;
				case 46:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0402;
				case 38:
					num = ((value == null) ? 20 : 2);
					break;
				case 41:
					value.nodeIndex = num2;
					return;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0697;
				case 7:
					value._name = text;
					goto IL_02ef;
				case 24:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0268;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_089b;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_0697;
				case 15:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0936;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0697;
				case 31:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 29:
					value._UID = uID;
					goto IL_0402;
				case 35:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_0697;
				case 11:
					value._name = text;
					goto IL_0874;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0697;
				case 19:
					value._tag = text2;
					goto IL_03f6;
				case 9:
					value._UID = uID;
					goto IL_067b;
				case 45:
					value._tag = text2;
					goto IL_02b1;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0697;
				case 33:
					value._ID = iD;
					goto IL_0250;
				case 27:
					value._grouptag = grouptag;
					goto IL_0268;
				case 13:
					num = ((b > b2) ? 53 : 38);
					break;
				case 47:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_03ae;
				case 1:
					{
						if (4 <= b)
						{
							num = 19;
							break;
						}
						goto IL_03f6;
					}
					IL_0936:
					num = 31;
					break;
					IL_03f6:
					num = 10;
					break;
					IL_0250:
					num = 4;
					break;
					IL_067b:
					num = 30;
					break;
					IL_0268:
					num = 34;
					break;
					IL_0697:
					num = 25;
					break;
					IL_0402:
					num = 40;
					break;
					IL_0868:
					num = 12;
					break;
					IL_0874:
					num = 8;
					break;
					IL_0126:
					num = 35;
					break;
					IL_02b1:
					num = 47;
					break;
					IL_089b:
					num = 23;
					break;
					IL_046e:
					num = 1;
					break;
					IL_03ae:
					num = 15;
					break;
					IL_056b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 51 : 52);
						break;
					}
					goto IL_0697;
					IL_02ef:
					num = 24;
					break;
				}
			}
		}
	}
}
