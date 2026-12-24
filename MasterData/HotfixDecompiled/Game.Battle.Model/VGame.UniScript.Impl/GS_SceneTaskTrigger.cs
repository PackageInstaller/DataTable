namespace VGame.UniScript.Impl
{
	[Name("任务触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/场景特性")]
	[Game.Base.UniScript.CanvasCore.Design.Description("场景任务特性触发时使用：给Owner所在队伍的回合得分+1，并派发任务类型的回合得分事件。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SceneTaskTrigger : AGlobalScriptBase, IMemoryPackable<GS_SceneTaskTrigger>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SceneTaskTriggerFormatter : MemoryPackFormatter<GS_SceneTaskTrigger>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneTaskTrigger value)
			{
				GS_SceneTaskTrigger.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SceneTaskTrigger value)
			{
				GS_SceneTaskTrigger.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<IUniAgent> owner;

		[NonSerialized]
		public FlowOutput output;

		static GS_SceneTaskTrigger()
		{
			GS_SceneTaskTrigger.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2145_default;
			__obf_state_2145_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneTaskTrigger[]>())
				{
					goto __obf_state_2145_4;
				}
				goto IL_003c;
			__obf_state_2145_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SceneTaskTrigger>())
				{
					goto __obf_state_2145_3;
				}
				goto IL_0034;
			__obf_state_2145_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneTaskTrigger>)(new GS_SceneTaskTriggerFormatter()));
				goto IL_0034;
			__obf_state_2145_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2145_1;
				}
				return;
			__obf_state_2145_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SceneTaskTrigger[]>)(new ArrayFormatter<GS_SceneTaskTrigger>()));
				goto IL_003c;
			__obf_state_2145_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_003c:
				goto __obf_state_2145_5;
			IL_0034:
				goto __obf_state_2145_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SceneTaskTrigger? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SceneTaskTrigger? value)
		{
			int num = 50;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 31:
					value._name = text2;
					goto IL_042b;
				case 5:
					value._grouptag = grouptag;
					goto IL_0597;
				case 41:
					value._UID = uID;
					goto IL_03a9;
				case 39:
					b2 = (byte)num3;
					num = ((b == b2) ? 11 : 46);
					break;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0344;
				case 26:
					value = null;
					return;
				case 40:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0930;
				case 11:
					num = ((value == null) ? 30 : 15);
					break;
				case 35:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0413;
				case 45:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_03a9;
				case 44:
					value.nodeIndex = num2;
					return;
				case 29:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_042b;
				case 27:
					value._tag = text;
					goto IL_0806;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_0344;
				case 21:
					value._grouptag = grouptag;
					goto IL_01c9;
				case 7:
					value._ID = iD;
					goto IL_0454;
				case 28:
					value = new GS_SceneTaskTrigger();
					num = ((!MemoryPackSerializer.release) ? 45 : 37);
					break;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_0344;
				case 37:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_03cd;
				case 19:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0367;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0344;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_0344;
				case 33:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_01c9;
				case 54:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0344;
				case 22:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0597;
				case 17:
					num = ((value == null) ? 38 : 20);
					break;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0344;
				case 51:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0930;
				case 0:
					value._tag = text;
					goto IL_0367;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_0344;
				case 46:
					num = ((b > b2) ? 34 : 17);
					break;
				case 13:
					value._name = text2;
					goto IL_06f9;
				case 9:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_0344;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0344;
				case 18:
					if (value == null)
					{
						goto IL_041f;
					}
					goto IL_049c;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0344;
				case 23:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0454;
				case 20:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0222;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 26;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 39;
					break;
				case 47:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_06f9;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SceneTaskTrigger)), ((b2)), ((b)));
					return;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_0344;
				case 38:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0222;
				case 10:
					value._inputPortValues = inputPortValues;
					goto IL_04a8;
				case 15:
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
					goto IL_049c;
				case 49:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_04a8;
				case 43:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0806;
				case 1:
					value.nodeIndex = num2;
					return;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_041f;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0344;
				case 32:
					value._ID = iD;
					goto IL_0413;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 12;
						break;
					}
					goto IL_0344;
				case 25:
					{
						value._UID = uID;
						goto IL_03cd;
					}
					IL_0367:
					num = 35;
					break;
					IL_0930:
					num = 54;
					break;
					IL_03cd:
					num = 47;
					break;
					IL_04a8:
					num = 51;
					break;
					IL_0454:
					num = 49;
					break;
					IL_0597:
					num = 43;
					break;
					IL_0222:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 52 : 48);
						break;
					}
					goto IL_0344;
					IL_01c9:
					num = 19;
					break;
					IL_0344:
					num = 18;
					break;
					IL_049c:
					num = 9;
					break;
					IL_041f:
					num = 28;
					break;
					IL_0806:
					num = 23;
					break;
					IL_06f9:
					num = 33;
					break;
					IL_042b:
					num = 22;
					break;
					IL_0413:
					num = 40;
					break;
					IL_03a9:
					num = 29;
					break;
				}
			}
		}
	}
}
