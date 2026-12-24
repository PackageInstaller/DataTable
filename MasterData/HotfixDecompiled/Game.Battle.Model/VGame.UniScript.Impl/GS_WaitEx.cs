namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Wait")]
	[Game.Base.UniScript.CanvasCore.Design.Description("等待Time秒后触发Finish；In进入时立即走Start；Break强制提前触发一次Finish，Cancel仅取消定时不触发Finish。与GS_Wait的区别是时间是FP秒(小数)而非整数毫秒。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_WaitEx : AScriptBase, IMemoryPackable<GS_WaitEx>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_WaitExFormatter : MemoryPackFormatter<GS_WaitEx>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_WaitEx value)
			{
				GS_WaitEx.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_WaitEx value)
			{
				GS_WaitEx.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<FP> waitTime;

		public FlowOutput finishPort;

		public long timerID;

		[NonSerialized]
		[MemoryPackIgnore]
		public ETCancellationToken WaitCancellation;

		public bool bFinish;

		static GS_WaitEx()
		{
			GS_WaitEx.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_WaitEx>)(new GS_WaitExFormatter()));
					break;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_WaitEx[]>)(new ArrayFormatter<GS_WaitEx>()));
					goto IL_002e;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_WaitEx>())
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<GS_WaitEx[]>())
						{
							num = 5;
							continue;
						}
						goto IL_002e;
					}
					IL_002e:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_WaitEx? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_WaitEx? value)
		{
			int num = 19;
			int iD = default;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					value._ID = iD;
					goto IL_0214;
				case 9:
					value = new GS_WaitEx();
					num = (MemoryPackSerializer.release ? 39 : 32);
					break;
				case 6:
					num = ((b > b2) ? 33 : 5);
					break;
				case 4:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_013b;
				case 21:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0382;
				case 52:
					value._inputPortValues = inputPortValues;
					goto IL_080c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 14;
					}
					else
					{
						num = 38;
					}
					break;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_06ce;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0119;
				case 18:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0586;
				case 25:
					value._name = text;
					goto IL_06c2;
				case 54:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_06ce;
				case 45:
					value._grouptag = grouptag;
					goto IL_0382;
				case 34:
					value.nodeIndex = num2;
					return;
				case 55:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_04a7;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_06ce;
				case 5:
					num = ((value == null) ? 4 : 8);
					break;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 35;
						break;
					}
					goto IL_06ce;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_06ce;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0417;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_06ce;
				case 53:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_06ce;
				case 23:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0214;
				case 26:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_015f;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_0101;
				case 24:
					value._tag = text2;
					goto IL_015f;
				case 14:
					b2 = (byte)num3;
					num = ((b == b2) ? 30 : 6);
					break;
				case 22:
					value._grouptag = grouptag;
					goto IL_04a7;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_06ce;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_06ce;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_06ce;
				case 32:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_05bd;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 46;
						break;
					}
					goto IL_06ce;
				case 38:
					value = null;
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_06ce;
				case 49:
					value._UID = uID;
					goto IL_0417;
				case 0:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0101;
				case 10:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_03ee;
				case 11:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 44:
					value._ID = iD;
					goto IL_03ee;
				case 36:
					if (value == null)
					{
						goto IL_0119;
					}
					goto IL_0153;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_06ce;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_WaitEx)), ((b2)), ((b)));
					return;
				case 37:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_03ca;
				case 12:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_06c2;
				case 42:
					value._tag = text2;
					goto IL_03ca;
				case 30:
					num = ((value == null) ? 40 : 2);
					break;
				case 29:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_080c;
				case 17:
					value.nodeIndex = num2;
					return;
				case 43:
					value._name = text;
					goto IL_0586;
				case 3:
					value._UID = uID;
					goto IL_05bd;
				case 8:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_013b;
				case 2:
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
					goto IL_0153;
				case 35:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 13;
							break;
						}
						goto IL_06ce;
					}
					IL_080c:
					num = 54;
					break;
					IL_04a7:
					num = 37;
					break;
					IL_03ca:
					num = 23;
					break;
					IL_0153:
					num = 53;
					break;
					IL_03ee:
					num = 29;
					break;
					IL_06c2:
					num = 21;
					break;
					IL_05bd:
					num = 12;
					break;
					IL_0382:
					num = 26;
					break;
					IL_0586:
					num = 55;
					break;
					IL_0119:
					num = 9;
					break;
					IL_0101:
					num = 11;
					break;
					IL_015f:
					num = 10;
					break;
					IL_013b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 41 : 51);
						break;
					}
					goto IL_06ce;
					IL_0417:
					num = 18;
					break;
					IL_06ce:
					num = 36;
					break;
					IL_0214:
					num = 0;
					break;
				}
			}
		}
	}
}
