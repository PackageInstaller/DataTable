namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("可领赛事委托", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideCommissionClaimableCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideCommissionClaimableCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideCommissionClaimableCondNodeFormatter : MemoryPackFormatter<GuideCommissionClaimableCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCommissionClaimableCondNode value)
			{
				GuideCommissionClaimableCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCommissionClaimableCondNode value)
			{
				GuideCommissionClaimableCondNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("要求存在可领委托", 0)]
		[fsSerializeAs("RequireClaimable")]
		[MemoryPackOrder(1)]
		public bool RequireClaimable;

		static GuideCommissionClaimableCondNode()
		{
			GuideCommissionClaimableCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1213_default;
			__obf_state_1213_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCommissionClaimableCondNode[]>)(new ArrayFormatter<GuideCommissionClaimableCondNode>()));
				goto IL_00b1;
			__obf_state_1213_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCommissionClaimableCondNode>())
				{
					goto __obf_state_1213_4;
				}
				goto IL_0037;
			__obf_state_1213_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1213_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1213_0;
				}
				return;
			__obf_state_1213_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCommissionClaimableCondNode[]>())
				{
					goto __obf_state_1213_3;
				}
				goto IL_00b1;
			__obf_state_1213_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCommissionClaimableCondNode>)(new GuideCommissionClaimableCondNodeFormatter()));
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_1213_5;
			IL_00b1:
				goto __obf_state_1213_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCommissionClaimableCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.RequireClaimable, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCommissionClaimableCondNode? value)
		{
			int num = 51;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			bool requireClaimable = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_04b4;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0896;
				case 13:
					value = null;
					return;
				case 25:
					value._ID = iD;
					goto IL_088a;
				case 36:
					value._name = text;
					goto IL_0190;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_04b4;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_04b4;
				case 57:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0146;
				case 22:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_096b;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_04b4;
				case 45:
					b2 = (byte)num3;
					num = ((b == b2) ? 33 : 61);
					break;
				case 2:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					requireClaimable = value.RequireClaimable;
					num2 = value.nodeIndex;
					goto IL_06d9;
				case 39:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_04fe;
				case 14:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_07f4;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_0184;
				case 21:
					value._tag = text2;
					goto IL_096b;
				case 56:
					num = ((value != null) ? 2 : 20);
					break;
				case 34:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_07e8;
				case 60:
					value.nodeIndex = num2;
					return;
				case 26:
					value._name = text;
					goto IL_04fe;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_04b4;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					requireClaimable = (byte)(0) != 0;
					num2 = 0;
					goto IL_06d9;
				case 6:
					if (8 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_05d4;
				case 12:
					value = new GuideCommissionClaimableCondNode();
					num = ((!MemoryPackSerializer.release) ? 24 : 28);
					break;
				case 19:
					value._ID = iD;
					goto IL_0352;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&requireClaimable)));
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_04b4;
				case 58:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_088a;
				case 27:
					if (value == null)
					{
						goto IL_0784;
					}
					goto IL_07c0;
				case 5:
					value._UID = uID;
					goto IL_0896;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_04b4;
				case 53:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0352;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_04b4;
				case 61:
					num = ((b > b2) ? 17 : 56);
					break;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.RequireClaimable = requireClaimable;
					value.nodeIndex = num2;
					return;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_04b4;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_04b4;
				case 1:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_044d;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&requireClaimable)));
					if (b != 7)
					{
						num = 48;
						break;
					}
					goto IL_04b4;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideCommissionClaimableCondNode)), ((b2)), ((b)));
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_04b4;
				case 43:
					value.RequireClaimable = requireClaimable;
					goto IL_07e8;
				case 59:
					value.RequireClaimable = requireClaimable;
					goto IL_07f4;
				case 55:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0190;
				case 35:
					value._UID = uID;
					goto IL_05d4;
				case 16:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_013a;
				case 33:
					num = ((value == null) ? 15 : 37);
					break;
				case 52:
					value._tag = text2;
					goto IL_013a;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_04b4;
				case 9:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_044d;
				case 10:
					value.nodeIndex = num2;
					return;
				case 3:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0778;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_04b4;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 13;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 45;
					break;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&requireClaimable)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0784;
				case 41:
					value._grouptag = grouptag;
					goto IL_0778;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_04b4;
				case 0:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0184;
				case 23:
					value._grouptag = grouptag;
					goto IL_0146;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_04b4;
				case 37:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						requireClaimable = value.RequireClaimable;
						num2 = value.nodeIndex;
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&requireClaimable)));
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						goto IL_07c0;
					}
					IL_04b4:
					num = 27;
					break;
					IL_0146:
					num = 16;
					break;
					IL_07e8:
					num = 6;
					break;
					IL_0778:
					num = 22;
					break;
					IL_0184:
					num = 34;
					break;
					IL_0896:
					num = 55;
					break;
					IL_07f4:
					num = 9;
					break;
					IL_013a:
					num = 58;
					break;
					IL_04fe:
					num = 3;
					break;
					IL_044d:
					num = 14;
					break;
					IL_06d9:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 38 : 7);
						break;
					}
					goto IL_04b4;
					IL_0190:
					num = 57;
					break;
					IL_07c0:
					num = 44;
					break;
					IL_0784:
					num = 12;
					break;
					IL_088a:
					num = 0;
					break;
					IL_0352:
					num = 1;
					break;
					IL_05d4:
					num = 39;
					break;
					IL_096b:
					num = 53;
					break;
				}
			}
		}
	}
}
