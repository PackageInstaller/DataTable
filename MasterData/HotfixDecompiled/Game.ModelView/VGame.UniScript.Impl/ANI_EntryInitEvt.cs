namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("B类动画初始化", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class ANI_EntryInitEvt : FlowNode, IMemoryPackable<ANI_EntryInitEvt>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ANI_EntryInitEvtFormatter : MemoryPackFormatter<ANI_EntryInitEvt>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ANI_EntryInitEvt value)
			{
				ANI_EntryInitEvt.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ANI_EntryInitEvt value)
			{
				ANI_EntryInitEvt.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output;

		protected override void RegisterPorts()
		{
			TraceRt.ViewEnter((637947230 ^ 0x2567FA8B));
			FlowOutput flowOutput = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			output = flowOutput;
		}

		static ANI_EntryInitEvt()
		{
			ANI_EntryInitEvt.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_703_default;
			__obf_state_703_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_703_0:
				if (!MemoryPackFormatterProvider.IsRegistered<ANI_EntryInitEvt[]>())
				{
					goto __obf_state_703_1;
				}
				goto IL_0098;
			__obf_state_703_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ANI_EntryInitEvt[]>)(new ArrayFormatter<ANI_EntryInitEvt>()));
				goto IL_0098;
			__obf_state_703_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ANI_EntryInitEvt>())
				{
					goto __obf_state_703_3;
				}
				goto IL_0026;
			__obf_state_703_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ANI_EntryInitEvt>)(new ANI_EntryInitEvtFormatter()));
				goto IL_0026;
			__obf_state_703_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_703_4;
					}
					return;
				}
			IL_0098:
				goto __obf_state_703_2;
			IL_0026:
				goto __obf_state_703_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ANI_EntryInitEvt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ANI_EntryInitEvt? value)
		{
			int num = 26;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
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
					value._name = text;
					goto IL_061c;
				case 20:
					value = null;
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0685;
				case 42:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_05ad;
				case 23:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0337;
				case 0:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_0685;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
					}
					goto IL_0685;
				case 3:
					value = new ANI_EntryInitEvt();
					num = (MemoryPackSerializer.release ? 44 : 8);
					break;
				case 13:
					value._inputPortValues = inputPortValues;
					return;
				case 8:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_07d2;
				case 22:
					if (value == null)
					{
						goto IL_0226;
					}
					goto IL_02d5;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_0685;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0685;
				case 9:
					b2 = (byte)num2;
					num = ((b != b2) ? 19 : 6);
					break;
				case 38:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0321;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_0685;
				case 29:
					value._grouptag = grouptag;
					goto IL_0337;
				case 49:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_03de;
				case 25:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0685;
				case 32:
					num = ((value == null) ? 14 : 40);
					break;
				case 46:
					value._tag = text2;
					goto IL_0321;
				case 48:
					value._ID = iD;
					goto IL_05ad;
				case 39:
					value._name = text;
					goto IL_07c6;
				case 21:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_07c6;
				case 14:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					goto IL_03af;
				case 17:
					value._ID = iD;
					goto IL_03de;
				case 6:
					num = ((value != null) ? 7 : 11);
					break;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_0226;
				case 5:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_061c;
				case 35:
					value._UID = uID;
					goto IL_07d2;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					_ = 6;
					goto IL_0685;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0685;
				case 27:
					value._grouptag = grouptag;
					goto IL_0125;
				case 44:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_07ba;
				case 10:
					value._tag = text2;
					goto IL_0273;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0685;
				case 15:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						break;
					}
					goto IL_0685;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_03af;
				case 37:
					value._UID = uID;
					goto IL_07ba;
				case 19:
					num = ((b > b2) ? 24 : 32);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 20;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 9;
					break;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ANI_EntryInitEvt)), ((b2)), ((b)));
					return;
				case 7:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					goto IL_02d5;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 34;
						break;
					}
					goto IL_0685;
				case 12:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0125;
				case 45:
					value._inputPortValues = inputPortValues;
					return;
				case 33:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0273;
				case 16:
					{
						if (6 <= b)
						{
							num = 13;
							break;
						}
						return;
					}
					IL_0685:
					num = 22;
					break;
					IL_0321:
					num = 42;
					break;
					IL_0337:
					num = 38;
					break;
					IL_0273:
					num = 49;
					break;
					IL_07ba:
					num = 5;
					break;
					IL_0125:
					num = 33;
					break;
					IL_02d5:
					num = 25;
					break;
					IL_0226:
					num = 3;
					break;
					IL_03af:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 30);
						break;
					}
					goto IL_0685;
					IL_07d2:
					num = 21;
					break;
					IL_05ad:
					num = 0;
					break;
					IL_07c6:
					num = 12;
					break;
					IL_061c:
					num = 23;
					break;
					IL_03de:
					num = 16;
					break;
				}
			}
		}
	}
}
