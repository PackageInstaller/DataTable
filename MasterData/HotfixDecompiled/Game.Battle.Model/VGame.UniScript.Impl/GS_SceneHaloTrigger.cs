namespace VGame.UniScript.Impl
{
	[Name("光环触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/场景特性")]
	[Game.Base.UniScript.CanvasCore.Design.Description("场景光环特性触发时使用：给Owner所在队伍派发光环类型的回合得分事件（通知UI/统计），不修改数值。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SceneHaloTrigger : AGlobalScriptBase, IMemoryPackable<GS_SceneHaloTrigger>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SceneHaloTriggerFormatter : MemoryPackFormatter<GS_SceneHaloTrigger>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneHaloTrigger value)
			{
				GS_SceneHaloTrigger.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SceneHaloTrigger value)
			{
				GS_SceneHaloTrigger.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> owner;

		[NonSerialized]
		public FlowOutput output;

		static GS_SceneHaloTrigger()
		{
			GS_SceneHaloTrigger.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2144_default;
			__obf_state_2144_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneHaloTrigger[]>())
				{
					goto __obf_state_2144_5;
				}
				goto IL_0026;
			__obf_state_2144_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneHaloTrigger>())
				{
					goto __obf_state_2144_0;
				}
				goto IL_009a;
			__obf_state_2144_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneHaloTrigger[]>)(new ArrayFormatter<GS_SceneHaloTrigger>()));
				goto IL_0026;
			__obf_state_2144_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2144_2;
				}
				return;
			__obf_state_2144_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneHaloTrigger>)(new GS_SceneHaloTriggerFormatter()));
				goto IL_009a;
			__obf_state_2144_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0026:
				goto __obf_state_2144_3;
			IL_009a:
				goto __obf_state_2144_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneHaloTrigger? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SceneHaloTrigger? value)
		{
			int num = 50;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 52:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0307;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 18;
						break;
					}
					goto IL_0307;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_0307;
				case 40:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0180;
				case 16:
					value = new GS_SceneHaloTrigger();
					num = (MemoryPackSerializer.release ? 2 : 21);
					break;
				case 29:
					b2 = (byte)num3;
					num = ((b == b2) ? 9 : 33);
					break;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_058d;
				case 46:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_02fb;
				case 42:
					value._grouptag = grouptag;
					goto IL_07db;
				case 3:
					value._UID = uID;
					goto IL_058d;
				case 2:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0147;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_0307;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0603;
				case 51:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_07db;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_0307;
				case 1:
					value._name = text2;
					goto IL_028d;
				case 28:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 4:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0603;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_0307;
				case 7:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0200;
				case 17:
					value._name = text2;
					goto IL_010f;
				case 48:
					if (value != null)
					{
						goto IL_02ca;
					}
					goto IL_072a;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_072a;
				case 38:
					num = ((value != null) ? 40 : 41);
					break;
				case 53:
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
					goto IL_02ca;
				case 19:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0473;
				case 9:
					num = ((value == null) ? 23 : 53);
					break;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SceneHaloTrigger)), ((b2)), ((b)));
					return;
				case 49:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_010f;
				case 20:
					value = null;
					return;
				case 5:
					value._tag = text;
					goto IL_02fb;
				case 43:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0710;
				case 35:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0299;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0307;
				case 27:
					value._grouptag = grouptag;
					goto IL_0218;
				case 32:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0218;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 54;
						break;
					}
					goto IL_0307;
				case 14:
					value._UID = uID;
					goto IL_0147;
				case 33:
					num = ((b > b2) ? 26 : 38);
					break;
				case 12:
					value.nodeIndex = num2;
					return;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_0473;
				case 25:
					value.nodeIndex = num2;
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0307;
				case 15:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0307;
				case 41:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0180;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 52;
						break;
					}
					goto IL_0307;
				case 55:
					value._ID = iD;
					goto IL_0200;
				case 54:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0307;
				case 11:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_028d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 29;
					}
					else
					{
						num = 20;
					}
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0307;
				case 44:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 8:
					value._tag = text;
					goto IL_0710;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_0307;
				case 45:
					{
						value._ID = iD;
						goto IL_0299;
					}
					IL_028d:
					num = 32;
					break;
					IL_0603:
					num = 28;
					break;
					IL_0307:
					num = 48;
					break;
					IL_0218:
					num = 46;
					break;
					IL_0147:
					num = 11;
					break;
					IL_0299:
					num = 19;
					break;
					IL_0710:
					num = 7;
					break;
					IL_07db:
					num = 43;
					break;
					IL_0473:
					num = 15;
					break;
					IL_02fb:
					num = 35;
					break;
					IL_02ca:
					num = 44;
					break;
					IL_072a:
					num = 16;
					break;
					IL_010f:
					num = 51;
					break;
					IL_0180:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 39);
						break;
					}
					goto IL_0307;
					IL_0200:
					num = 4;
					break;
					IL_058d:
					num = 49;
					break;
				}
			}
		}
	}
}
