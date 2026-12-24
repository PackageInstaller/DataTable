namespace VGame.UniScript.Impl
{
	[Name("指定援护", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("为所选角色增加固定援护概率加成，并优先使用指定援护ID，不受原候选列表限制。仍需满足角色与模板条件；每个角色只保留一份设置，后一次替换前一次；多个角色均可用时随机选择。援护触发、Reset或停图时清除设置并停止监听。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SetChangeDef : AGlobalScriptBase, IMemoryPackable<GS_SetChangeDef>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SetChangeDefFormatter : MemoryPackFormatter<GS_SetChangeDef>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetChangeDef value)
			{
				GS_SetChangeDef.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SetChangeDef value)
			{
				GS_SetChangeDef.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Target")]
		[MemoryPackOrder(0)]
		public ETokenTransferRole target;

		[fsSerializeAs("ChangeID")]
		[MemoryPackOrder(1)]
		public int changeId;

		[NonSerialized]
		public FlowOutput output;

		[NonSerialized]
		public EntityRef<Unit> armedTarget;

		[NonSerialized]
		public ModifierHandle modifier;

		[NonSerialized]
		public bool armed;

		[NonSerialized]
		public Action<Evt_PointEvent> battlePointListener;

		[NonSerialized]
		public Action<Evt_ChangeDefOverrideCleared> overrideClearedListener;

		static GS_SetChangeDef()
		{
			GS_SetChangeDef.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2151_default;
			__obf_state_2151_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetChangeDef[]>)(new ArrayFormatter<GS_SetChangeDef>()));
				goto IL_00b4;
			__obf_state_2151_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2151_2;
				}
				goto IL_00ec;
			__obf_state_2151_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetChangeDef[]>())
				{
					goto __obf_state_2151_1;
				}
				goto IL_00b4;
			__obf_state_2151_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SetChangeDef>())
				{
					goto __obf_state_2151_7;
				}
				goto IL_0098;
			__obf_state_2151_0:
				if (!MemoryPackFormatterProvider.IsRegistered<ETokenTransferRole>())
				{
					goto __obf_state_2151_3;
				}
				return;
			__obf_state_2151_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SetChangeDef>)(new GS_SetChangeDefFormatter()));
				goto IL_0098;
			__obf_state_2151_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00ec;
			__obf_state_2151_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETokenTransferRole>)(new UnmanagedFormatter<ETokenTransferRole>()));
					return;
				}
			IL_00b4:
				goto __obf_state_2151_6;
			IL_00ec:
				goto __obf_state_2151_0;
			IL_0098:
				goto __obf_state_2151_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SetChangeDef? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.target, in value.changeId, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SetChangeDef? value)
		{
			int num = 33;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			int num2 = default;
			ETokenTransferRole eTokenTransferRole = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_070c;
				case 24:
					if (9 <= b)
					{
						num = 47;
						break;
					}
					return;
				case 45:
					value._name = text2;
					goto IL_0991;
				case 6:
					b2 = (byte)num4;
					num = ((b == b2) ? 55 : 65);
					break;
				case 3:
					value = null;
					return;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0281;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
						num = 36;
						break;
					}
					goto IL_0281;
				case 13:
					value._grouptag = grouptag;
					goto IL_09c7;
				case 32:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0777;
				case 39:
					if (9 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 63;
						break;
					}
					goto IL_0281;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_0281;
				case 1:
					value.target = eTokenTransferRole;
					goto IL_036a;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETokenTransferRole, int, int>(out eTokenTransferRole, out num2, out num3);
					goto IL_065b;
				case 7:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_08b1;
				case 21:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_07a9;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0281;
				case 58:
					value._UID = uID;
					goto IL_032b;
				case 67:
					value.changeId = num2;
					goto IL_0820;
				case 16:
					value._UID = uID;
					goto IL_0777;
				case 62:
					value = new GS_SetChangeDef();
					num = ((!MemoryPackSerializer.release) ? 32 : 57);
					break;
				case 37:
					value._tag = text;
					goto IL_0a46;
				case 20:
					num = ((value == null) ? 17 : 44);
					break;
				case 35:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eTokenTransferRole = value.target;
					num2 = value.changeId;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETokenTransferRole>(out eTokenTransferRole);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_05fb;
				case 30:
					if (value != null)
					{
						goto IL_05fb;
					}
					goto IL_065b;
				case 18:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_04cb;
				case 65:
					num = ((b <= b2) ? 20 : 64);
					break;
				case 28:
					if (5 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0337;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_0281;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 9)
					{
					}
					goto IL_0281;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_0281;
				case 66:
					value._ID = iD;
					goto IL_0337;
				case 5:
					value.target = eTokenTransferRole;
					goto IL_09d3;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 9;
					goto IL_0281;
				case 48:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_036a;
				case 40:
					value._ID = iD;
					goto IL_07a9;
				case 57:
					if ((1) <= b)
					{
						num = 58;
						break;
					}
					goto IL_032b;
				case 23:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.target = eTokenTransferRole;
					value.changeId = num2;
					value.nodeIndex = num3;
					return;
				case 27:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0a46;
				case 42:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_09c7;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_0382;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_04cb;
				case 50:
					value.nodeIndex = num3;
					return;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_0281;
				case 47:
					value.nodeIndex = num3;
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_0281;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0281;
				case 2:
					value._grouptag = grouptag;
					goto IL_09aa;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0281;
				case 43:
					if (8 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0820;
				case 56:
					value._name = text2;
					goto IL_08b1;
				case 64:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SetChangeDef)), ((b2)), ((b)));
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 3;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 9 : 9);
					num = 6;
					break;
				case 10:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0991;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
						num = 41;
						break;
					}
					goto IL_0281;
				case 44:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eTokenTransferRole = value.target;
					num2 = value.changeId;
					num3 = value.nodeIndex;
					goto IL_04c0;
				case 63:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_0281;
				case 15:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					goto IL_09d3;
				case 38:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0382;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETokenTransferRole>(out eTokenTransferRole);
					if (b != 7)
					{
						num = 25;
						break;
					}
					goto IL_0281;
				case 55:
					num = ((value != null) ? 35 : 19);
					break;
				case 26:
					if (8 <= b)
					{
						num = 53;
						break;
					}
					goto IL_09fb;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETokenTransferRole>(out eTokenTransferRole);
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_0281;
				case 53:
					value.changeId = num2;
					goto IL_09fb;
				case 17:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					eTokenTransferRole = (ETokenTransferRole)(0);
					num2 = 0;
					num3 = 0;
					goto IL_04c0;
				case 29:
					value._tag = text;
					goto IL_070c;
				case 0:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_09aa;
				case 34:
					{
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 3)
						{
							num = 11;
							break;
						}
						goto IL_0281;
					}
					IL_09c7:
					num = 27;
					break;
					IL_09fb:
					num = 24;
					break;
					IL_0a46:
					num = 28;
					break;
					IL_0991:
					num = 0;
					break;
					IL_04c0:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 59 : 46);
						break;
					}
					goto IL_0281;
					IL_0820:
					num = 39;
					break;
					IL_032b:
					num = 7;
					break;
					IL_0281:
					num = 30;
					break;
					IL_07a9:
					num = 18;
					break;
					IL_08b1:
					num = 42;
					break;
					IL_09aa:
					num = 12;
					break;
					IL_065b:
					num = 62;
					break;
					IL_036a:
					num = 43;
					break;
					IL_0382:
					num = 15;
					break;
					IL_070c:
					num = 21;
					break;
					IL_09d3:
					num = 26;
					break;
					IL_0337:
					num = 38;
					break;
					IL_0777:
					num = 10;
					break;
					IL_04cb:
					num = 48;
					break;
					IL_05fb:
					num = 23;
					break;
				}
			}
		}
	}
}
