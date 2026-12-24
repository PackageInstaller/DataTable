namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置过场对话文本（旧）", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowScreenMaskText : SimpleTask, IMemoryPackable<AT_ShowScreenMaskText>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ShowScreenMaskTextFormatter : MemoryPackFormatter<AT_ShowScreenMaskText>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowScreenMaskText value)
			{
				AT_ShowScreenMaskText.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowScreenMaskText value)
			{
				VGame.UniScript.Impl.AT_ShowScreenMaskText.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("id")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public int TextID;

		[fsSerializeAs("d")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public FP duration;

		[fsSerializeAs("br")]
		[MemoryPackOrder(2)]
		[ArgIndex(5)]
		public bool bReplace;

		[fsSerializeAs("rt")]
		[MemoryPackOrder(3)]
		[ArgIndex(6)]
		public int rTextID;

		[fsSerializeAs("tk")]
		[MemoryPackOrder(4)]
		[ArgIndex(7)]
		public string bKeyName;

		static AT_ShowScreenMaskText()
		{
			VGame.UniScript.Impl.AT_ShowScreenMaskText.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_755_default;
			__obf_state_755_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.UniScript.Impl.AT_ShowScreenMaskText>())
				{
					goto __obf_state_755_2;
				}
				goto IL_001e;
			__obf_state_755_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.UniScript.Impl.AT_ShowScreenMaskText>)(new AT_ShowScreenMaskTextFormatter()));
				goto IL_001e;
			__obf_state_755_1:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.UniScript.Impl.AT_ShowScreenMaskText[]>())
				{
					goto __obf_state_755_3;
				}
				return;
			__obf_state_755_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.UniScript.Impl.AT_ShowScreenMaskText[]>)(new ArrayFormatter<AT_ShowScreenMaskText>()));
					return;
				}
			IL_001e:
				goto __obf_state_755_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowScreenMaskText? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.TextID, in value.duration, in value.bReplace, in value.rTextID);
			writer.WriteString(value.bKeyName);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowScreenMaskText? value)
		{
			int num = 24;
			bool flag = default;
			byte b = default;
			int textID = default;
			bool isUserDisabled = default;
			FP fP = default;
			int num2 = default;
			string text = default;
			AT_ShowScreenMaskText aT_ShowScreenMaskText = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 4)
					{
						num = 17;
						break;
					}
					goto IL_061b;
				case 8:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_078e;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_061b;
				case 28:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_031d;
				case 35:
					isUserDisabled = value._isUserDisabled;
					textID = value.TextID;
					fP = value.duration;
					flag = value.bReplace;
					num2 = value.rTextID;
					text = value.bKeyName;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_02b2;
				case 12:
				{
					AT_ShowScreenMaskText? obj = value;
					if (obj == null)
					{
						aT_ShowScreenMaskText = obj;
						num = 37;
					}
					else
					{
						aT_ShowScreenMaskText = obj;
						num = 51;
					}
					break;
				}
				case 6:
					value.duration = fP;
					goto IL_0867;
				case 1:
					value.duration = fP;
					goto IL_047a;
				case 39:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_05e9;
				case 27:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0867;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowScreenMaskText)), ((b2)), ((b)));
					goto IL_0456;
				case 26:
					value.bReplace = flag;
					goto IL_05e9;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_061b;
				case 45:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0162;
				case 22:
					value.bKeyName = text;
					goto IL_0456;
				case 42:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f7;
				case 37:
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_061b;
				case 0:
					num = ((value == null) ? 14 : 2);
					break;
				case 20:
					value.TextID = textID;
					goto IL_036a;
				case 43:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_036a;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
					}
					goto IL_061b;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_061b;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_061b;
				case 18:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_047a;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 50;
						break;
					}
					goto IL_061b;
				case 31:
					value._isUserDisabled = isUserDisabled;
					goto IL_05dd;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 44;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 6 : 6);
					num = 34;
					break;
				case 14:
					isUserDisabled = (byte)(0) != 0;
					textID = 0;
					fP = default;
					flag = (byte)(0) != 0;
					num2 = 0;
					text = null;
					goto IL_01af;
				case 25:
					value.rTextID = num2;
					goto IL_078e;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_061b;
				case 11:
					value.TextID = textID;
					goto IL_031d;
				case 38:
					value = new AT_ShowScreenMaskText();
					num = ((!MemoryPackSerializer.release) ? 10 : 3);
					break;
				case 36:
					num = ((value == null) ? 13 : 35);
					break;
				case 44:
					value = null;
					goto IL_0456;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_061b;
				case 34:
					b2 = (byte)num3;
					num = ((b != b2) ? 19 : 36);
					break;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 42;
						break;
					}
					goto IL_03f7;
				case 29:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0197;
				case 49:
					value.bReplace = flag;
					goto IL_0162;
				case 19:
					num = ((b <= b2) ? 0 : 9);
					break;
				case 4:
					value._isUserDisabled = isUserDisabled;
					value.TextID = textID;
					value.duration = fP;
					value.bReplace = flag;
					value.rTextID = num2;
					value.bKeyName = text;
					goto IL_0456;
				case 52:
					value.bKeyName = text;
					goto IL_0456;
				case 30:
					if (value == null)
					{
						goto IL_01a3;
					}
					goto IL_02b2;
				case 33:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0456;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, FP, bool, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&textID)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_01a3;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 23;
						break;
					}
					goto IL_061b;
				case 40:
					if (6 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0456;
				case 2:
					isUserDisabled = value._isUserDisabled;
					textID = value.TextID;
					fP = value.duration;
					flag = value.bReplace;
					num2 = value.rTextID;
					text = value.bKeyName;
					goto IL_01af;
				case 32:
					value.rTextID = num2;
					goto IL_0197;
				case 10:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_05dd;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 6;
					goto IL_061b;
				case 51:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowScreenMaskText)).OnAfterDeserialize();
						return;
					}
					IL_036a:
					num = 27;
					break;
					IL_02b2:
					num = 4;
					break;
					IL_01a3:
					num = 38;
					break;
					IL_0197:
					num = 33;
					break;
					IL_03f7:
					num = 28;
					break;
					IL_078e:
					num = 40;
					break;
					IL_0162:
					num = 29;
					break;
					IL_031d:
					num = 18;
					break;
					IL_01af:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 48);
						break;
					}
					goto IL_061b;
					IL_0456:
					num = 12;
					break;
					IL_047a:
					num = 39;
					break;
					IL_05e9:
					num = 8;
					break;
					IL_05dd:
					num = 43;
					break;
					IL_0867:
					num = 45;
					break;
					IL_061b:
					num = 30;
					break;
				}
			}
		}
	}
}
