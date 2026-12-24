namespace VGame.UniScript.Impl
{
	[Name("伤害分摊|分裂", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给Owner增加或移除分摊/分裂效果，由add开关切换增加/移除。未连接Owner时默认当前Buff持有者。受击：Owner被打时按自身/2号位/3号位权重分摊；攻击：Owner出手时按同样权重把伤害分裂到受击方队伍。在场不足3人时只用已有角色的权重归一。同时存在多个效果时取优先级高的。Buff图停止时自动移除本节点添加的效果。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddDamageShare : AGlobalScriptBase, IMemoryPackable<GS_AddDamageShare>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddDamageShareFormatter : MemoryPackFormatter<GS_AddDamageShare>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddDamageShare value)
			{
				GS_AddDamageShare.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddDamageShare value)
			{
				GS_AddDamageShare.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> owner;

		[NonSerialized]
		public ValueInput<FP> selfWeight;

		[NonSerialized]
		public ValueInput<FP> slot2Weight;

		[NonSerialized]
		public ValueInput<FP> slot3Weight;

		[NonSerialized]
		public ValueInput<EDamageShareMode> mode;

		[NonSerialized]
		public new ValueInput<int> priority;

		[NonSerialized]
		public ValueInput<FP> selfMulti;

		[NonSerialized]
		public FlowOutput output;

		public int lastShareId;

		public Unit lastTarget;

		[fsSerializeAs("add")]
		[MemoryPackOrder(0)]
		public bool add = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		static GS_AddDamageShare()
		{
			GS_AddDamageShare.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2065_default;
			__obf_state_2065_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddDamageShare>)(new GS_AddDamageShareFormatter()));
				goto IL_005e;
			__obf_state_2065_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddDamageShare[]>)(new ArrayFormatter<GS_AddDamageShare>()));
				goto IL_0026;
			__obf_state_2065_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2065_0;
				}
				return;
			__obf_state_2065_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddDamageShare>())
				{
					goto __obf_state_2065_4;
				}
				goto IL_005e;
			__obf_state_2065_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2065_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_AddDamageShare[]>())
					{
						goto __obf_state_2065_3;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_2065_2;
			IL_005e:
				goto __obf_state_2065_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddDamageShare? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.add, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddDamageShare? value)
		{
			int num = 8;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			bool flag = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value._tag = text2;
					goto IL_039c;
				case 0:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0a09;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_019e;
				case 23:
					num = ((b <= b2) ? 19 : 5);
					break;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_0412;
				case 20:
					value.nodeIndex = num2;
					return;
				case 61:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_019e;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 56;
						break;
					}
					goto IL_019e;
				case 48:
					num = ((value != null) ? 2 : 57);
					break;
				case 27:
					if (value == null)
					{
						goto IL_03c0;
					}
					goto IL_0845;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_019e;
				case 28:
					value._tag = text2;
					goto IL_01d9;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_019e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 34;
					}
					else
					{
						num = 22;
					}
					break;
				case 6:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0171;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_019e;
				case 39:
					if (8 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_039c;
				case 13:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_08ef;
				case 58:
					value = new GS_AddDamageShare();
					num = (MemoryPackSerializer.release ? 3 : 53);
					break;
				case 24:
					value._ID = iD;
					goto IL_07e1;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_019e;
				case 51:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.add = flag;
					value.nodeIndex = num2;
					return;
				case 10:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0773;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 61;
						break;
					}
					goto IL_019e;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_019e;
				case 59:
					value._UID = uID;
					goto IL_029a;
				case 25:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_07e1;
				case 60:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_04a1;
				case 40:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_019e;
				case 19:
					num = ((value == null) ? 49 : 31);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 7;
						break;
					}
					goto IL_019e;
				case 9:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0737;
				case 49:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_017d;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_019e;
				case 14:
					if (8 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 15:
					value.nodeIndex = num2;
					return;
				case 43:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_01d9;
				case 45:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0614;
				case 26:
					value.add = flag;
					goto IL_0171;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_05fa;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_019e;
				case 2:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.add;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0845;
				case 36:
					value._UID = uID;
					goto IL_05fa;
				case 52:
					value.add = flag;
					goto IL_0390;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_0737;
				case 18:
					value._grouptag = grouptag;
					goto IL_04a1;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_019e;
				case 55:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0412;
				case 50:
					value._grouptag = grouptag;
					goto IL_0614;
				case 37:
					value._name = text;
					goto IL_08ef;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddDamageShare)), ((b2)), ((b)));
					return;
				case 34:
					b2 = (byte)num3;
					num = ((b != b2) ? 23 : 48);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 42;
						break;
					}
					goto IL_019e;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_019e;
				case 35:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0390;
				case 31:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.add;
					num2 = value.nodeIndex;
					goto IL_017d;
				case 17:
					value._name = text;
					goto IL_0a09;
				case 57:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num2);
					goto IL_03c0;
				case 53:
					if ((1) <= b)
					{
						num = 59;
						break;
					}
					goto IL_029a;
				case 22:
					value = null;
					return;
				case 44:
					{
						value._ID = iD;
						goto IL_0773;
					}
					IL_08ef:
					num = 60;
					break;
					IL_019e:
					num = 27;
					break;
					IL_0390:
					num = 14;
					break;
					IL_05fa:
					num = 0;
					break;
					IL_0614:
					num = 43;
					break;
					IL_0171:
					num = 39;
					break;
					IL_017d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 30);
						break;
					}
					goto IL_019e;
					IL_039c:
					num = 25;
					break;
					IL_0412:
					num = 35;
					break;
					IL_0737:
					num = 6;
					break;
					IL_0a09:
					num = 45;
					break;
					IL_04a1:
					num = 12;
					break;
					IL_01d9:
					num = 10;
					break;
					IL_029a:
					num = 13;
					break;
					IL_0773:
					num = 9;
					break;
					IL_0845:
					num = 51;
					break;
					IL_07e1:
					num = 55;
					break;
					IL_03c0:
					num = 58;
					break;
				}
			}
		}
	}
}
