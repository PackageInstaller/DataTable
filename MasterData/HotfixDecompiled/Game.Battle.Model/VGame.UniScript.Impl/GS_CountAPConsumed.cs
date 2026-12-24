namespace VGame.UniScript.Impl
{
	[Name("统计AP消耗", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听己方(或勾选listenEnemy后包括对方)的AP使用事件，把这次消耗的AP值输出到Ap消耗值并走Exec；ReStart开始监听，Stop停止并清零。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_CountAPConsumed : AGlobalScriptBase, IMemoryPackable<GS_CountAPConsumed>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_CountAPConsumedFormatter : MemoryPackFormatter<GS_CountAPConsumed>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CountAPConsumed value)
			{
				GS_CountAPConsumed.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_CountAPConsumed value)
			{
				GS_CountAPConsumed.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<bool> backTrigger;

		[NonSerialized]
		public ValueInput<bool> listenEnemy;

		[NonSerialized]
		public FlowOutput exec;

		public FP tempAp;

		static GS_CountAPConsumed()
		{
			GS_CountAPConsumed.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2091_default;
			__obf_state_2091_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CountAPConsumed[]>())
				{
					goto __obf_state_2091_1;
				}
				goto IL_00a0;
			__obf_state_2091_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2091_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2091_5;
				}
				return;
			__obf_state_2091_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CountAPConsumed>)(new GS_CountAPConsumedFormatter()));
				goto IL_0029;
			__obf_state_2091_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CountAPConsumed[]>)(new ArrayFormatter<GS_CountAPConsumed>()));
				goto IL_00a0;
			__obf_state_2091_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_CountAPConsumed>())
					{
						goto __obf_state_2091_2;
					}
					goto IL_0029;
				}
			IL_0029:
				goto __obf_state_2091_4;
			IL_00a0:
				goto __obf_state_2091_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CountAPConsumed? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_CountAPConsumed? value)
		{
			int num = 19;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					value._UID = uID;
					goto IL_07bb;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0168;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_07bb;
				case 38:
					if (value == null)
					{
						goto IL_04b9;
					}
					goto IL_06a8;
				case 14:
					if (7 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 47:
					value._tag = text;
					goto IL_01f4;
				case 18:
					value._UID = uID;
					goto IL_0266;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0168;
				case 54:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_02f1;
				case 26:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03d9;
				case 42:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 55:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 3);
					break;
				case 48:
					value._tag = text;
					goto IL_015c;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_050c;
				case 1:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0490;
				case 3:
					num = ((b <= b2) ? 2 : 17);
					break;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0168;
				case 33:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_01f4;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_0168;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_0168;
				case 39:
					value._ID = iD;
					goto IL_02f1;
				case 41:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 46:
					value._name = text2;
					goto IL_042c;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_0168;
				case 20:
					value.nodeIndex = num2;
					return;
				case 5:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_03b7;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_03d9;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0168;
				case 34:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_04d2;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_0168;
				case 2:
					num = ((value == null) ? 16 : 15);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 6;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 55;
					break;
				case 35:
					value = new GS_CountAPConsumed();
					num = (MemoryPackSerializer.release ? 24 : 50);
					break;
				case 45:
					value._grouptag = grouptag;
					goto IL_04de;
				case 29:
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
					goto IL_06a8;
				case 23:
					value._ID = iD;
					goto IL_0490;
				case 9:
					value.nodeIndex = num2;
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_0168;
				case 21:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_015c;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0168;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_04b9;
				case 4:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_042c;
				case 32:
					value._name = text2;
					goto IL_03b7;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_0168;
				case 49:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_050c;
				case 40:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_04de;
				case 44:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0168;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_CountAPConsumed)), ((b2)), ((b)));
					return;
				case 30:
					value._grouptag = grouptag;
					goto IL_04d2;
				case 50:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0266;
				case 16:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0729;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 28;
						break;
					}
					goto IL_0168;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_0168;
				case 6:
					value = null;
					return;
				case 15:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0729;
				case 12:
					{
						num = ((value != null) ? 29 : 11);
						break;
					}
					IL_01f4:
					num = 54;
					break;
					IL_0729:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 22 : 8);
						break;
					}
					goto IL_0168;
					IL_0168:
					num = 38;
					break;
					IL_06a8:
					num = 41;
					break;
					IL_0490:
					num = 49;
					break;
					IL_050c:
					num = 42;
					break;
					IL_04de:
					num = 33;
					break;
					IL_015c:
					num = 1;
					break;
					IL_04b9:
					num = 35;
					break;
					IL_03d9:
					num = 14;
					break;
					IL_07bb:
					num = 5;
					break;
					IL_04d2:
					num = 21;
					break;
					IL_02f1:
					num = 26;
					break;
					IL_03b7:
					num = 34;
					break;
					IL_042c:
					num = 40;
					break;
					IL_0266:
					num = 4;
					break;
				}
			}
		}
	}
}
