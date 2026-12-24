namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置字幕（新）", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowScreenSubtitles : SimpleTask, IMemoryPackable<AT_ShowScreenSubtitles>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ShowScreenSubtitlesFormatter : MemoryPackFormatter<AT_ShowScreenSubtitles>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowScreenSubtitles value)
			{
				AT_ShowScreenSubtitles.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowScreenSubtitles value)
			{
				AT_ShowScreenSubtitles.Deserialize(ref reader, ref value);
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

		[fsSerializeAs("delay")]
		[MemoryPackOrder(6)]
		[ArgIndex(12)]
		public FP delay;

		[fsSerializeAs("p")]
		[MemoryPackOrder(2)]
		[ArgIndex(2)]
		public SubtitlesPosition pos;

		[fsSerializeAs("br")]
		[MemoryPackOrder(3)]
		[ArgIndex(6)]
		public bool bReplace;

		[fsSerializeAs("bQueue")]
		[MemoryPackOrder(7)]
		[ArgIndex(13)]
		public bool bQueue;

		[fsSerializeAs("rt")]
		[MemoryPackOrder(4)]
		[ArgIndex(7)]
		public int rTextID;

		[fsSerializeAs("tk")]
		[MemoryPackOrder(5)]
		[ArgIndex(8)]
		public string bKeyName;

		static AT_ShowScreenSubtitles()
		{
			AT_ShowScreenSubtitles.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_756_default;
			__obf_state_756_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowScreenSubtitles[]>())
				{
					goto __obf_state_756_4;
				}
				goto IL_00a6;
			__obf_state_756_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowScreenSubtitles>())
				{
					goto __obf_state_756_3;
				}
				goto IL_008a;
			__obf_state_756_5:
				if (!MemoryPackFormatterProvider.IsRegistered<SubtitlesPosition>())
				{
					goto __obf_state_756_1;
				}
				return;
			__obf_state_756_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowScreenSubtitles>)(new AT_ShowScreenSubtitlesFormatter()));
				goto IL_008a;
			__obf_state_756_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowScreenSubtitles[]>)(new ArrayFormatter<AT_ShowScreenSubtitles>()));
				goto IL_00a6;
			__obf_state_756_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SubtitlesPosition>)(new UnmanagedFormatter<SubtitlesPosition>()));
					return;
				}
			IL_00a6:
				goto __obf_state_756_5;
			IL_008a:
				goto __obf_state_756_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowScreenSubtitles? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.TextID, in value.duration, in value.pos, in value.bReplace, in value.rTextID);
			writer.WriteString(value.bKeyName);
			writer.WriteUnmanaged(in value.delay, in value.bQueue);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowScreenSubtitles? value)
		{
			int num = 70;
			FP fP = default;
			SubtitlesPosition subtitlesPosition = default;
			FP fP2 = default;
			bool flag = default;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			int textID = default;
			bool flag2 = default;
			int num3 = default;
			byte b2 = default;
			AT_ShowScreenSubtitles aT_ShowScreenSubtitles = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					value.duration = fP;
					goto IL_065e;
				case 11:
					value.pos = subtitlesPosition;
					goto IL_0389;
				case 62:
					value.delay = fP2;
					goto IL_09cd;
				case 31:
					value = null;
					goto IL_05d6;
				case 50:
					value.bReplace = flag;
					goto IL_0804;
				case 10:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					goto IL_08dc;
				case 33:
					num = ((value == null) ? 22 : 28);
					break;
				case 64:
					value.duration = fP;
					goto IL_08e8;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SubtitlesPosition>(out *(SubtitlesPosition*)((UIntPtr)(&subtitlesPosition)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 25;
						break;
					}
					goto IL_0228;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 8)
					{
						num = 49;
						break;
					}
					goto IL_0228;
				case 47:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0b5f;
				case 65:
					value.rTextID = num2;
					goto IL_0918;
				case 69:
					value.delay = fP2;
					goto IL_0b8e;
				case 63:
					if (9 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05d6;
				case 6:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0389;
				case 68:
					isUserDisabled = (byte)(0) != 0;
					textID = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					subtitlesPosition = (SubtitlesPosition)(0);
					flag = (byte)(0) != 0;
					num2 = 0;
					text = null;
					fP2 = default;
					flag2 = (byte)(0) != 0;
					goto IL_0240;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 51;
					}
					else
					{
						num = 31;
					}
					break;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SubtitlesPosition>(out *(SubtitlesPosition*)((UIntPtr)(&subtitlesPosition)));
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0228;
				case 56:
					value.bKeyName = text;
					goto IL_0b5f;
				case 20:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0804;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, FP, SubtitlesPosition, bool, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&textID)), out *(FP*)((UIntPtr)(&fP)), out *(SubtitlesPosition*)((UIntPtr)(&subtitlesPosition)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP, bool>(out *(FP*)((UIntPtr)(&fP2)), out *(bool*)((UIntPtr)(&flag2)));
					goto IL_0856;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 3)
					{
						num = 59;
						break;
					}
					goto IL_0228;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0228;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0228;
				case 9:
					num = ((b <= b2) ? 27 : 8);
					break;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 1;
						break;
					}
					goto IL_0228;
				case 34:
					isUserDisabled = value._isUserDisabled;
					textID = value.TextID;
					fP = value.duration;
					subtitlesPosition = value.pos;
					flag = value.bReplace;
					num2 = value.rTextID;
					text = value.bKeyName;
					fP2 = value.delay;
					flag2 = value.bQueue;
					goto IL_0240;
				case 40:
					value.TextID = textID;
					goto IL_0258;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_049b;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					_ = 9;
					goto IL_0228;
				case 39:
					if (8 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0b8e;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0228;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 57;
						break;
					}
					goto IL_0228;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0228;
				case 42:
					value = new AT_ShowScreenSubtitles();
					num = ((!MemoryPackSerializer.release) ? 29 : 38);
					break;
				case 38:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_049b;
				case 67:
					value._isUserDisabled = isUserDisabled;
					value.TextID = textID;
					value.duration = fP;
					value.pos = subtitlesPosition;
					value.bReplace = flag;
					value.rTextID = num2;
					value.bKeyName = text;
					value.delay = fP2;
					value.bQueue = flag2;
					goto IL_05d6;
				case 24:
					value.rTextID = num2;
					goto IL_0900;
				case 29:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_09e5;
				case 61:
					if (6 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0918;
				case 18:
					value.pos = subtitlesPosition;
					goto IL_02ca;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowScreenSubtitles)), ((b2)), ((b)));
					goto IL_05d6;
				case 66:
					return;
				case 53:
					if (8 <= b)
					{
						num = 62;
						break;
					}
					goto IL_09cd;
				case 4:
					if (3 <= b)
					{
						num = 64;
						break;
					}
					goto IL_08e8;
				case 48:
					if (value != null)
					{
						goto IL_0483;
					}
					goto IL_0856;
				case 41:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_065e;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 8)
					{
						num = 55;
						break;
					}
					goto IL_0228;
				case 17:
					value.bQueue = flag2;
					goto IL_05d6;
				case 60:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0900;
				case 43:
				{
					AT_ShowScreenSubtitles? obj = value;
					if (obj == null)
					{
						aT_ShowScreenSubtitles = obj;
						num = 66;
					}
					else
					{
						aT_ShowScreenSubtitles = obj;
						num = 54;
					}
					break;
				}
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0228;
				case 51:
					b2 = (byte)num3;
					num = ((b != b2) ? 9 : 33);
					break;
				case 37:
					value.bQueue = flag2;
					goto IL_05d6;
				case 58:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0b76;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 9)
					{
					}
					goto IL_0228;
				case 32:
					value._isUserDisabled = isUserDisabled;
					goto IL_09e5;
				case 30:
					value.TextID = textID;
					goto IL_037d;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_0228;
				case 15:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_02ca;
				case 27:
					num = ((value != null) ? 34 : 68);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0228;
				case 0:
					value.bKeyName = text;
					goto IL_08dc;
				case 44:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_037d;
				case 57:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 16;
						break;
					}
					goto IL_0228;
				case 13:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0258;
				case 28:
					isUserDisabled = value._isUserDisabled;
					textID = value.TextID;
					fP = value.duration;
					subtitlesPosition = value.pos;
					flag = value.bReplace;
					num2 = value.rTextID;
					text = value.bKeyName;
					fP2 = value.delay;
					flag2 = value.bQueue;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<SubtitlesPosition>(out *(SubtitlesPosition*)((UIntPtr)(&subtitlesPosition)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					goto IL_0483;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0228;
				case 14:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					goto IL_05d6;
				case 52:
					value.bReplace = flag;
					goto IL_0b76;
				case 54:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowScreenSubtitles)).OnAfterDeserialize();
						return;
					}
					IL_0228:
					num = 48;
					break;
					IL_0856:
					num = 42;
					break;
					IL_08e8:
					num = 15;
					break;
					IL_037d:
					num = 41;
					break;
					IL_0b76:
					num = 60;
					break;
					IL_0389:
					num = 58;
					break;
					IL_065e:
					num = 6;
					break;
					IL_0240:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 21);
						break;
					}
					goto IL_0228;
					IL_08dc:
					num = 53;
					break;
					IL_0483:
					num = 67;
					break;
					IL_0804:
					num = 61;
					break;
					IL_02ca:
					num = 20;
					break;
					IL_09e5:
					num = 13;
					break;
					IL_0900:
					num = 47;
					break;
					IL_05d6:
					num = 43;
					break;
					IL_0b8e:
					num = 63;
					break;
					IL_0918:
					num = 10;
					break;
					IL_049b:
					num = 44;
					break;
					IL_0258:
					num = 4;
					break;
					IL_0b5f:
					num = 39;
					break;
					IL_09cd:
					num = 14;
					break;
				}
			}
		}
	}
}
