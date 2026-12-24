namespace VGame.UniScript.Impl
{
	[Name("命中计数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("累计Owner技能造成命中(Hit)的次数，每回合最多计一次，累计达到triggerTime后触发Trigger输出并归零；backTrigger控制后排是否也计入。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_HitCount : AGlobalScriptBase, IMemoryPackable<GS_HitCount>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_HitCountFormatter : MemoryPackFormatter<GS_HitCount>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_HitCount value)
			{
				GS_HitCount.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_HitCount value)
			{
				GS_HitCount.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<ETriggerTarget> eventTarget;

		[NonSerialized]
		public ValueInput<int> triggerTime;

		[NonSerialized]
		public ValueInput<bool> backTrigger;

		[NonSerialized]
		public FlowOutput trigger;

		public int execCount;

		public int turnCnt;

		static GS_HitCount()
		{
			GS_HitCount.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_HitCount[]>)(new ArrayFormatter<GS_HitCount>()));
					goto IL_0069;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_HitCount>())
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_HitCount>)(new GS_HitCountFormatter()));
					break;
				case 0:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GS_HitCount[]>())
						{
							num = 4;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_HitCount? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_HitCount? value)
		{
			int num = 48;
			int num2 = default;
			byte b = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			Dictionary<string, object> inputPortValues = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((value != null) ? 25 : 5);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0909;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 52;
						break;
					}
					goto IL_0909;
				case 24:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 41:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0414;
				case 10:
					if (value != null)
					{
						goto IL_01da;
					}
					goto IL_06a8;
				case 50:
					value._ID = iD;
					goto IL_0179;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_0909;
				case 28:
					value._grouptag = grouptag;
					goto IL_01f1;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 42;
					}
					else
					{
						num = 46;
					}
					break;
				case 7:
					value.nodeIndex = num2;
					return;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0909;
				case 11:
					value._UID = uID;
					goto IL_0151;
				case 43:
					value._name = text;
					goto IL_05f2;
				case 31:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_05f2;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0151;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0909;
				case 25:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01da;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_0909;
				case 6:
					value._ID = iD;
					goto IL_05b2;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_07a9;
				case 13:
					value._UID = uID;
					goto IL_07a9;
				case 14:
					value._name = text;
					goto IL_0871;
				case 27:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0179;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_HitCount)), ((b2)), ((b)));
					return;
				case 40:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01f1;
				case 12:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_058b;
				case 49:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_02b8;
				case 19:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0408;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_058b;
				case 29:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0871;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_0909;
				case 35:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 34:
					value._tag = text2;
					goto IL_0195;
				case 47:
					value._tag = text2;
					goto IL_0247;
				case 22:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0247;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_0408;
				case 8:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 3:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0195;
				case 54:
					num = ((b <= b2) ? 2 : 9);
					break;
				case 23:
					value = new GS_HitCount();
					num = ((!MemoryPackSerializer.release) ? 39 : 51);
					break;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_06a8;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0909;
				case 4:
					value._grouptag = grouptag;
					goto IL_0414;
				case 42:
					b2 = (byte)num3;
					num = ((b != b2) ? 54 : 15);
					break;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_0909;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_0909;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_0909;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_0909;
				case 46:
					value = null;
					return;
				case 44:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_02b8;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_0909;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0909;
				case 2:
					num = ((value == null) ? 44 : 49);
					break;
				case 18:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05b2;
				case 0:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_05b2:
					num = 12;
					break;
					IL_0179:
					num = 19;
					break;
					IL_01da:
					num = 35;
					break;
					IL_06a8:
					num = 23;
					break;
					IL_05f2:
					num = 41;
					break;
					IL_0151:
					num = 29;
					break;
					IL_0247:
					num = 18;
					break;
					IL_0195:
					num = 27;
					break;
					IL_0414:
					num = 22;
					break;
					IL_0909:
					num = 10;
					break;
					IL_0408:
					num = 8;
					break;
					IL_02b8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 55);
						break;
					}
					goto IL_0909;
					IL_01f1:
					num = 3;
					break;
					IL_058b:
					num = 24;
					break;
					IL_0871:
					num = 40;
					break;
					IL_07a9:
					num = 31;
					break;
				}
			}
		}
	}
}
