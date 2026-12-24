namespace VGame.UniScript.Impl
{
	[Name("出手时", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听己方出手事件：listenFriend关时只在Owner本人出手才触发，开启时队友出手也触发；backTrigger控制后排是否计入。触发时通过Owner输出当前出手者。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_OnAttack : AGlobalScriptBase, IMemoryPackable<GS_OnAttack>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_OnAttackFormatter : MemoryPackFormatter<GS_OnAttack>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnAttack value)
			{
				GS_OnAttack.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_OnAttack value)
			{
				GS_OnAttack.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> backTrigger;

		[NonSerialized]
		public ValueInput<bool> listenFriend;

		[NonSerialized]
		public FlowOutput exec;

		static GS_OnAttack()
		{
			GS_OnAttack.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2127_default;
			__obf_state_2127_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2127_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnAttack[]>)(new ArrayFormatter<GS_OnAttack>()));
				goto IL_0095;
			__obf_state_2127_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnAttack[]>())
				{
					goto __obf_state_2127_3;
				}
				goto IL_0095;
			__obf_state_2127_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnAttack>())
				{
					goto __obf_state_2127_4;
				}
				goto IL_00ae;
			__obf_state_2127_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnAttack>)(new GS_OnAttackFormatter()));
				goto IL_00ae;
			__obf_state_2127_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2127_2;
					}
					return;
				}
			IL_0095:
				goto __obf_state_2127_1;
			IL_00ae:
				goto __obf_state_2127_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnAttack? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_OnAttack? value)
		{
			int num = 46;
			byte b2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_OnAttack)), ((b2)), ((b)));
					return;
				case 34:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_049b;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_03e9;
				case 33:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 53:
					value._tag = text;
					goto IL_08de;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_06b6;
				case 11:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_08de;
				case 9:
					value = new GS_OnAttack();
					num = (MemoryPackSerializer.release ? 0 : 24);
					break;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0196;
				case 28:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0142;
				case 41:
					value._UID = uID;
					goto IL_08f6;
				case 40:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_049b;
				case 43:
					value._name = text2;
					goto IL_04f8;
				case 22:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_091c;
				case 17:
					value._grouptag = grouptag;
					goto IL_01d6;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_03e9;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_03e9;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_03e9;
				case 44:
					value._name = text2;
					goto IL_01b0;
				case 23:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01d6;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_03e9;
				case 14:
					value._grouptag = grouptag;
					goto IL_089d;
				case 20:
					value = null;
					return;
				case 48:
					value._ID = iD;
					goto IL_06da;
				case 16:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_01b0;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_03e9;
				case 12:
					value.nodeIndex = num2;
					return;
				case 31:
					num = ((value != null) ? 28 : 13);
					break;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_03e9;
				case 7:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_04f8;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_03e9;
				case 18:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0637;
				case 37:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_06b6;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_03e9;
				case 0:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_06c2;
				case 8:
					value._tag = text;
					goto IL_04d0;
				case 15:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04d0;
				case 29:
					value._UID = uID;
					goto IL_06c2;
				case 38:
					value._ID = iD;
					goto IL_091c;
				case 49:
					num = ((value == null) ? 34 : 40);
					break;
				case 50:
					if (value != null)
					{
						goto IL_0142;
					}
					goto IL_0196;
				case 26:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 21;
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_03e9;
				case 21:
					b2 = (byte)num3;
					num = ((b == b2) ? 31 : 45);
					break;
				case 24:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_08f6;
				case 42:
					value.nodeIndex = num2;
					return;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_03e9;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_03e9;
				case 4:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 51:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_06da;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_03e9;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_03e9;
				case 45:
					num = ((b <= b2) ? 49 : 36);
					break;
				case 27:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_089d;
				case 1:
					{
						value._inputPortValues = inputPortValues;
						goto IL_0637;
					}
					IL_01b0:
					num = 27;
					break;
					IL_08de:
					num = 22;
					break;
					IL_01d6:
					num = 11;
					break;
					IL_04f8:
					num = 23;
					break;
					IL_091c:
					num = 18;
					break;
					IL_08f6:
					num = 16;
					break;
					IL_04d0:
					num = 51;
					break;
					IL_0142:
					num = 4;
					break;
					IL_06c2:
					num = 7;
					break;
					IL_0196:
					num = 9;
					break;
					IL_0637:
					num = 33;
					break;
					IL_03e9:
					num = 50;
					break;
					IL_049b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 30 : 19);
						break;
					}
					goto IL_03e9;
					IL_06b6:
					num = 26;
					break;
					IL_06da:
					num = 37;
					break;
					IL_089d:
					num = 15;
					break;
				}
			}
		}
	}
}
