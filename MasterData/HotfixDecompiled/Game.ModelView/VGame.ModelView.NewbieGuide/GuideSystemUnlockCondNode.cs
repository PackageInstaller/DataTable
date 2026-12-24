namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("功能解锁判断", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideSystemUnlockCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideSystemUnlockCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideSystemUnlockCondNodeFormatter : MemoryPackFormatter<GuideSystemUnlockCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideSystemUnlockCondNode value)
			{
				GuideSystemUnlockCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideSystemUnlockCondNode value)
			{
				GuideSystemUnlockCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("功能类型", 0)]
		[fsSerializeAs("SystemType")]
		[MemoryPackOrder(1)]
		public ESystemType SystemType;

		static GuideSystemUnlockCondNode()
		{
			GuideSystemUnlockCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1234_default;
			__obf_state_1234_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1234_4;
				}
				goto IL_00f1;
			__obf_state_1234_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideSystemUnlockCondNode>)(new GuideSystemUnlockCondNodeFormatter()));
				goto IL_00ca;
			__obf_state_1234_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideSystemUnlockCondNode[]>)(new ArrayFormatter<GuideSystemUnlockCondNode>()));
				goto IL_00b1;
			__obf_state_1234_0:
				if (!MemoryPackFormatterProvider.IsRegistered<ESystemType>())
				{
					goto __obf_state_1234_7;
				}
				return;
			__obf_state_1234_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideSystemUnlockCondNode>())
				{
					goto __obf_state_1234_2;
				}
				goto IL_00ca;
			__obf_state_1234_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00f1;
			__obf_state_1234_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideSystemUnlockCondNode[]>())
				{
					goto __obf_state_1234_3;
				}
				goto IL_00b1;
			__obf_state_1234_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ESystemType>)(new UnmanagedFormatter<ESystemType>()));
					return;
				}
			IL_00ca:
				goto __obf_state_1234_1;
			IL_00f1:
				goto __obf_state_1234_0;
			IL_00b1:
				goto __obf_state_1234_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideSystemUnlockCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.SystemType, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideSystemUnlockCondNode? value)
		{
			int num = 14;
			int num2 = default;
			byte b = default;
			string uID = default;
			string grouptag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			ESystemType systemType = default;
			string text2 = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((value != null) ? 15 : 27);
					break;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_04c3;
				case 32:
					value._UID = uID;
					goto IL_031b;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_04c3;
				case 6:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					systemType = value.SystemType;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ESystemType>(out *(ESystemType*)((UIntPtr)(&systemType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0883;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 52;
						break;
					}
					goto IL_04c3;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_04c3;
				case 60:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0351;
				case 59:
					value = new GuideSystemUnlockCondNode();
					num = (MemoryPackSerializer.release ? 9 : 7);
					break;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_04c3;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_04c3;
				case 23:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_035d;
				case 20:
					b2 = (byte)num3;
					num = ((b != b2) ? 30 : 3);
					break;
				case 10:
					if (value == null)
					{
						goto IL_086b;
					}
					goto IL_0883;
				case 45:
					value._ID = iD;
					goto IL_082d;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_054e;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_04c3;
				case 57:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0a26;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideSystemUnlockCondNode)), ((b2)), ((b)));
					return;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_04c3;
				case 9:
					if ((1) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0931;
				case 24:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_09cd;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 41;
						break;
					}
					goto IL_07cb;
				case 13:
					value._name = text2;
					goto IL_06dc;
				case 29:
					value = null;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_04c3;
				case 5:
					value._ID = iD;
					goto IL_0351;
				case 2:
					value.nodeIndex = num2;
					return;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_04c3;
				case 51:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 36:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.SystemType = systemType;
					value.nodeIndex = num2;
					return;
				case 44:
					value._inputPortValues = inputPortValues;
					goto IL_035d;
				case 42:
					value._grouptag = grouptag;
					goto IL_09cd;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ESystemType>(out *(ESystemType*)((UIntPtr)(&systemType)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_04c3;
				case 39:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_082d;
				case 27:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					systemType = (ESystemType)(0);
					num2 = 0;
					goto IL_048c;
				case 12:
					value.SystemType = systemType;
					goto IL_0763;
				case 22:
					if (8 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_04c3;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_04c3;
				case 41:
					value._tag = text;
					goto IL_07cb;
				case 3:
					num = ((value == null) ? 61 : 6);
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_04c3;
				case 58:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_04c3;
				case 26:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0672;
				case 30:
					num = ((b <= b2) ? 0 : 37);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ESystemType>(out *(ESystemType*)((UIntPtr)(&systemType)));
					if (b != 7)
					{
						num = 50;
						break;
					}
					goto IL_04c3;
				case 15:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					systemType = value.SystemType;
					num2 = value.nodeIndex;
					goto IL_048c;
				case 8:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0763;
				case 7:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_031b;
				case 48:
					value._name = text2;
					goto IL_0a26;
				case 28:
					value.SystemType = systemType;
					goto IL_0672;
				case 11:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0405;
				case 61:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ESystemType, int>(out *(ESystemType*)((UIntPtr)(&systemType)), out *(int*)((UIntPtr)(&num2)));
					goto IL_086b;
				case 35:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_039d;
				case 1:
					value._tag = text;
					goto IL_039d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 29;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 20;
					break;
				case 43:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_06dc;
				case 40:
					value._UID = uID;
					goto IL_0931;
				case 53:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_054e;
				case 31:
					value._grouptag = grouptag;
					goto IL_0405;
				case 34:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_031b:
					num = 57;
					break;
					IL_0931:
					num = 43;
					break;
					IL_0351:
					num = 23;
					break;
					IL_039d:
					num = 60;
					break;
					IL_0a26:
					num = 24;
					break;
					IL_0405:
					num = 21;
					break;
					IL_054e:
					num = 26;
					break;
					IL_082d:
					num = 53;
					break;
					IL_0672:
					num = 51;
					break;
					IL_086b:
					num = 59;
					break;
					IL_04c3:
					num = 10;
					break;
					IL_0763:
					num = 22;
					break;
					IL_048c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 58 : 16);
						break;
					}
					goto IL_04c3;
					IL_035d:
					num = 8;
					break;
					IL_0883:
					num = 36;
					break;
					IL_06dc:
					num = 11;
					break;
					IL_07cb:
					num = 39;
					break;
					IL_09cd:
					num = 35;
					break;
				}
			}
		}
	}
}
