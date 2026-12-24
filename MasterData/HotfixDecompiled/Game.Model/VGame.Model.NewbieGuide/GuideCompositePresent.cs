namespace VGame.Model.NewbieGuide
{
	[MemoryPackable(GenerateType.Object)]
	public class GuideCompositePresent : IMemoryPackable<GuideCompositePresent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GuideCompositePresentFormatter : MemoryPackFormatter<GuideCompositePresent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCompositePresent value)
			{
				GuideCompositePresent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCompositePresent value)
			{
				GuideCompositePresent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("TargetType")]
		[MemoryPackOrder(22)]
		public EGuidePresentTargetType TargetType;

		[fsSerializeAs("Anchor")]
		[MemoryPackOrder(1)]
		public EGuideAnchorType Anchor;

		[fsSerializeAs("Offset")]
		[MemoryPackOrder(2)]
		public GuideVector2 Offset;

		[fsSerializeAs("PictureType")]
		[MemoryPackOrder(3)]
		public EGuidePictureType PictureType;

		[fsSerializeAs("Rotation")]
		[MemoryPackOrder(4)]
		public int Rotation;

		[fsSerializeAs("EndTargetType")]
		[MemoryPackOrder(23)]
		public EGuidePresentTargetType EndTargetType;

		[fsSerializeAs("EndAnchor")]
		[MemoryPackOrder(6)]
		public EGuideAnchorType EndAnchor;

		[fsSerializeAs("EndOffset")]
		[MemoryPackOrder(7)]
		public GuideVector2 EndOffset;

		[fsSerializeAs("MoveDurationMs")]
		[MemoryPackOrder(8)]
		public int MoveDurationMs;

		[fsSerializeAs("MoveLoop")]
		[MemoryPackOrder(9)]
		public int MoveLoop;

		[fsSerializeAs("MoveStayMs")]
		[MemoryPackOrder(17)]
		public int MoveStayMs;

		[fsSerializeAs("ContentTextID")]
		[MemoryPackOrder(11)]
		public int ContentTextID;

		[fsSerializeAs("BubbleOffset")]
		[MemoryPackOrder(12)]
		public GuideVector2 BubbleOffset;

		[fsSerializeAs("BubbleAnchor")]
		[MemoryPackOrder(16)]
		public EGuideAnchorType BubbleAnchor;

		[fsSerializeAs("TargetMissingAsFailure")]
		[MemoryPackOrder(13)]
		public bool TargetMissingAsFailure;

		[fsSerializeAs("TargetHoleIndex")]
		[MemoryPackOrder(20)]
		public int TargetHoleIndex;

		[fsSerializeAs("EndTargetHoleIndex")]
		[MemoryPackOrder(21)]
		public int EndTargetHoleIndex;

		static GuideCompositePresent()
		{
			GuideCompositePresent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1241_default;
			__obf_state_1241_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGuidePictureType>)(new UnmanagedFormatter<EGuidePictureType>()));
				goto IL_00be;
			__obf_state_1241_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCompositePresent>())
				{
					goto __obf_state_1241_1;
				}
				goto IL_0036;
			__obf_state_1241_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCompositePresent[]>)(new ArrayFormatter<GuideCompositePresent>()));
				goto IL_0065;
			__obf_state_1241_0:
				if (!MemoryPackFormatterProvider.IsRegistered<EGuideAnchorType>())
				{
					goto __obf_state_1241_9;
				}
				goto IL_0104;
			__obf_state_1241_4:
				if (!MemoryPackFormatterProvider.IsRegistered<EGuidePictureType>())
				{
					goto __obf_state_1241_2;
				}
				goto IL_00be;
			__obf_state_1241_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGuidePresentTargetType>)(new UnmanagedFormatter<EGuidePresentTargetType>()));
				return;
			__obf_state_1241_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EGuidePresentTargetType>())
				{
					goto __obf_state_1241_8;
				}
				return;
			__obf_state_1241_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCompositePresent[]>())
				{
					goto __obf_state_1241_7;
				}
				goto IL_0065;
			__obf_state_1241_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCompositePresent>)(new GuideCompositePresentFormatter()));
				goto IL_0036;
			__obf_state_1241_9:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGuideAnchorType>)(new UnmanagedFormatter<EGuideAnchorType>()));
					goto IL_0104;
				}
			IL_00be:
				goto __obf_state_1241_3;
			IL_0036:
				goto __obf_state_1241_5;
			IL_0104:
				goto __obf_state_1241_4;
			IL_0065:
				goto __obf_state_1241_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCompositePresent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 17 : 17);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.Anchor);
			writer.WritePackable(in value.Offset);
			writer.WriteUnmanaged(in value.PictureType, in value.Rotation, in value.EndAnchor);
			writer.WritePackable(in value.EndOffset);
			writer.WriteUnmanaged(in value.MoveDurationMs, in value.MoveLoop, in value.ContentTextID);
			writer.WritePackable(in value.BubbleOffset);
			writer.WriteUnmanaged(in value.TargetMissingAsFailure, in value.BubbleAnchor, in value.MoveStayMs, in value.TargetHoleIndex, in value.EndTargetHoleIndex, in value.TargetType, in value.EndTargetType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCompositePresent? value)
		{
			int num = 29;
			int moveLoop = default;
			EGuidePresentTargetType targetType = default;
			int moveDurationMs = default;
			byte b = default;
			EGuidePictureType pictureType = default;
			int moveStayMs = default;
			byte b2 = default;
			int num2 = default;
			GuideVector2 offset = default;
			EGuideAnchorType endAnchor = default;
			int contentTextID = default;
			int rotation = default;
			EGuideAnchorType anchor = default;
			EGuideAnchorType bubbleAnchor = default;
			int endTargetHoleIndex = default;
			GuideVector2 endOffset = default;
			GuideVector2 bubbleOffset = default;
			bool targetMissingAsFailure = default;
			int targetHoleIndex = default;
			EGuidePresentTargetType endTargetType = default;
			while (true)
			{
				switch (num)
				{
				case 69:
					value.MoveLoop = moveLoop;
					goto IL_0e14;
				case 1:
					value.TargetType = targetType;
					goto IL_0536;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveDurationMs)));
					if (b != 7)
					{
						num = 90;
						break;
					}
					goto IL_1110;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePictureType>(out *(EGuidePictureType*)((UIntPtr)(&pictureType)));
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_1110;
				case 52:
					value.MoveStayMs = moveStayMs;
					goto IL_096e;
				case 64:
					if (7 <= b)
					{
						num = 97;
						break;
					}
					goto IL_01f9;
				case 43:
					b2 = (byte)num2;
					num = ((b == b2) ? 61 : 41);
					break;
				case 14:
					if (7 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0566;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&offset)));
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_1110;
				case 97:
					value.MoveDurationMs = moveDurationMs;
					goto IL_01f9;
				case 108:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&endAnchor)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_1110;
				case 56:
					value.ContentTextID = contentTextID;
					goto IL_1485;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveStayMs)));
					if (b != 13)
					{
						num = 83;
						break;
					}
					goto IL_1110;
				case 114:
					value.Rotation = rotation;
					goto IL_1456;
				case 47:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0bd2;
				case 32:
					if (14 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0626;
				case 3:
					value.Anchor = anchor;
					goto IL_0bd2;
				case 30:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 87;
						break;
					}
					goto IL_0a21;
				case 9:
					value.EndAnchor = endAnchor;
					goto IL_0211;
				case 70:
					value.BubbleAnchor = bubbleAnchor;
					goto IL_055a;
				case 107:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_07b2;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&rotation)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 108;
						break;
					}
					goto IL_1110;
				case 25:
					if (4 <= b)
					{
						num = 114;
						break;
					}
					goto IL_1456;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&endTargetHoleIndex)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 104;
						break;
					}
					goto IL_1110;
				case 74:
					if (11 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0281;
				case 72:
					value.EndOffset = endOffset;
					goto IL_07f1;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&bubbleOffset)));
					if (b != 10)
					{
						num = 115;
						break;
					}
					goto IL_1110;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&targetMissingAsFailure)));
					if (b != 11)
					{
						num = 15;
						break;
					}
					goto IL_1110;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetHoleIndex)));
					if (b != 14)
					{
						num = 20;
						break;
					}
					goto IL_1110;
				case 27:
					num = ((value != null) ? 98 : 13);
					break;
				case 21:
					if (3 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0a15;
				case 23:
					value.EndTargetHoleIndex = endTargetHoleIndex;
					goto IL_0c3e;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&anchor)));
					offset = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GuideVector2>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePictureType, int, EGuideAnchorType>(out *(EGuidePictureType*)((UIntPtr)(&pictureType)), out *(int*)((UIntPtr)(&rotation)), out *(EGuideAnchorType*)((UIntPtr)(&endAnchor)));
					endOffset = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GuideVector2>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&moveDurationMs)), out *(int*)((UIntPtr)(&moveLoop)), out *(int*)((UIntPtr)(&contentTextID)));
					bubbleOffset = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GuideVector2>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, EGuideAnchorType, int, int, int, EGuidePresentTargetType, EGuidePresentTargetType>(out *(bool*)((UIntPtr)(&targetMissingAsFailure)), out *(EGuideAnchorType*)((UIntPtr)(&bubbleAnchor)), out *(int*)((UIntPtr)(&moveStayMs)), out *(int*)((UIntPtr)(&targetHoleIndex)), out *(int*)((UIntPtr)(&endTargetHoleIndex)), out *(EGuidePresentTargetType*)((UIntPtr)(&targetType)), out *(EGuidePresentTargetType*)((UIntPtr)(&endTargetType)));
					goto IL_03f8;
				case 46:
					value.TargetMissingAsFailure = targetMissingAsFailure;
					goto IL_0281;
				case 101:
					value.Anchor = anchor;
					goto IL_04f2;
				case 78:
					value.EndOffset = endOffset;
					goto IL_01ed;
				case 110:
					value.TargetType = targetType;
					goto IL_102a;
				case 66:
					if (5 <= b)
					{
						num = 71;
						break;
					}
					goto IL_052a;
				case 13:
					anchor = (EGuideAnchorType)(0);
					offset = null;
					pictureType = (EGuidePictureType)(0);
					rotation = ExprUtility.Multiply((-1691519837), (0));
					endAnchor = (EGuideAnchorType)(0);
					endOffset = null;
					moveDurationMs = 0;
					moveLoop = 0;
					contentTextID = 0;
					bubbleOffset = null;
					targetMissingAsFailure = (byte)(0) != 0;
					bubbleAnchor = (EGuideAnchorType)(0);
					moveStayMs = 0;
					targetHoleIndex = 0;
					endTargetHoleIndex = 0;
					targetType = (EGuidePresentTargetType)ExprUtility.Multiply((-1691519837), (0));
					endTargetType = (EGuidePresentTargetType)ExprUtility.Multiply((-1691519837), (0));
					goto IL_03aa;
				case 10:
					value.BubbleOffset = bubbleOffset;
					goto IL_1094;
				case 111:
					if (16 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0536;
				case 85:
					if (9 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0237;
				case 94:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GuideCompositePresent)), ((b2)), ((b)));
					return;
				case 53:
					if (13 <= b)
					{
						num = 52;
						break;
					}
					goto IL_096e;
				case 16:
					if (8 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0e14;
				case 75:
					if (14 <= b)
					{
						num = 6;
						break;
					}
					goto IL_05d2;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveDurationMs)));
					if (b != 7)
					{
						num = 33;
						break;
					}
					goto IL_1110;
				case 95:
					value.Offset = offset;
					goto IL_0a94;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePictureType>(out *(EGuidePictureType*)((UIntPtr)(&pictureType)));
					if (b != 3)
					{
						num = 60;
						break;
					}
					goto IL_1110;
				case 105:
					value = new GuideCompositePresent();
					num = (MemoryPackSerializer.release ? 47 : 79);
					break;
				case 34:
					value.ContentTextID = contentTextID;
					goto IL_0237;
				case 0:
					value.BubbleOffset = bubbleOffset;
					goto IL_0321;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&offset)));
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_1110;
				case 88:
					value.EndTargetType = endTargetType;
					return;
				case 26:
					value.MoveStayMs = moveStayMs;
					goto IL_1405;
				case 37:
					if (9 <= b)
					{
						num = 56;
						break;
					}
					goto IL_1485;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePresentTargetType>(out *(EGuidePresentTargetType*)((UIntPtr)(&endTargetType)));
					if (b != 17)
					{
					}
					goto IL_1110;
				case 57:
					if (11 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0b55;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveStayMs)));
					if (b != 13)
					{
						num = 77;
						break;
					}
					goto IL_1110;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetHoleIndex)));
					if (b != 14)
					{
						num = 89;
						break;
					}
					goto IL_1110;
				case 100:
					value.Offset = offset;
					goto IL_0ee8;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&endOffset)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_1110;
				case 71:
					value.EndAnchor = endAnchor;
					goto IL_052a;
				case 41:
					num = ((b <= b2) ? 27 : 94);
					break;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&endOffset)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_1110;
				case 61:
					num = ((value != null) ? 35 : 44);
					break;
				case 7:
					value = null;
					return;
				case 2:
					if (17 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 35:
					anchor = value.Anchor;
					offset = value.Offset;
					pictureType = value.PictureType;
					rotation = value.Rotation;
					endAnchor = value.EndAnchor;
					endOffset = value.EndOffset;
					moveDurationMs = value.MoveDurationMs;
					moveLoop = value.MoveLoop;
					contentTextID = value.ContentTextID;
					bubbleOffset = value.BubbleOffset;
					targetMissingAsFailure = value.TargetMissingAsFailure;
					bubbleAnchor = value.BubbleAnchor;
					moveStayMs = value.MoveStayMs;
					targetHoleIndex = value.TargetHoleIndex;
					endTargetHoleIndex = value.EndTargetHoleIndex;
					targetType = value.TargetType;
					endTargetType = value.EndTargetType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&anchor)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&offset)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePictureType>(out *(EGuidePictureType*)((UIntPtr)(&pictureType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&rotation)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&endAnchor)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&endOffset)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveDurationMs)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveLoop)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&contentTextID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&bubbleOffset)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&targetMissingAsFailure)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&bubbleAnchor)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveStayMs)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&targetHoleIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&endTargetHoleIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePresentTargetType>(out *(EGuidePresentTargetType*)((UIntPtr)(&targetType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePresentTargetType>(out *(EGuidePresentTargetType*)((UIntPtr)(&endTargetType)));
					goto IL_0c5a;
				case 67:
					value.Rotation = rotation;
					goto IL_07fd;
				case 39:
					if (16 <= b)
					{
						num = 110;
						break;
					}
					goto IL_102a;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePresentTargetType>(out *(EGuidePresentTargetType*)((UIntPtr)(&endTargetType)));
					_ = 17;
					goto IL_1110;
				case 80:
					if (6 <= b)
					{
						num = 72;
						break;
					}
					goto IL_07f1;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveLoop)));
					if (b != 8)
					{
						num = 40;
						break;
					}
					goto IL_1110;
				case 54:
					if (2 <= b)
					{
						num = 95;
						break;
					}
					goto IL_0a94;
				case 87:
					value.EndTargetHoleIndex = endTargetHoleIndex;
					goto IL_0a21;
				case 84:
					value.PictureType = pictureType;
					goto IL_0a15;
				case 49:
					value.EndTargetType = endTargetType;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 17 : 17);
						num = 43;
					}
					else
					{
						num = 7;
					}
					break;
				case 104:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePresentTargetType>(out *(EGuidePresentTargetType*)((UIntPtr)(&targetType)));
					if (b != 16)
					{
						num = 19;
						break;
					}
					goto IL_1110;
				case 22:
					if (10 <= b)
					{
						num = 10;
						break;
					}
					goto IL_1094;
				case 96:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0211;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&endTargetHoleIndex)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 93;
						break;
					}
					goto IL_1110;
				case 86:
					if (13 <= b)
					{
						num = 26;
						break;
					}
					goto IL_1405;
				case 113:
					if (2 <= b)
					{
						num = 100;
						break;
					}
					goto IL_0ee8;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&bubbleAnchor)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 103;
						break;
					}
					goto IL_1110;
				case 63:
					if (4 <= b)
					{
						num = 67;
						break;
					}
					goto IL_07fd;
				case 12:
					if (10 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0321;
				case 79:
					if ((1) <= b)
					{
						num = 101;
						break;
					}
					goto IL_04f2;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&targetMissingAsFailure)));
					if (b != 11)
					{
						num = 36;
						break;
					}
					goto IL_1110;
				case 81:
					if (8 <= b)
					{
						num = 62;
						break;
					}
					goto IL_028d;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&rotation)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 38;
						break;
					}
					goto IL_1110;
				case 59:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0c3e;
				case 112:
					if (17 <= b)
					{
						num = 88;
						break;
					}
					return;
				case 42:
					value.TargetHoleIndex = targetHoleIndex;
					goto IL_0626;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&bubbleAnchor)));
					if (b != (12))
					{
						num = 82;
						break;
					}
					goto IL_1110;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuidePresentTargetType>(out *(EGuidePresentTargetType*)((UIntPtr)(&targetType)));
					if (b != 16)
					{
						num = 106;
						break;
					}
					goto IL_1110;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&anchor)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 76;
						break;
					}
					goto IL_1110;
				case 17:
					value.PictureType = pictureType;
					goto IL_07b2;
				case 62:
					value.MoveLoop = moveLoop;
					goto IL_028d;
				case 31:
					if ((12) <= b)
					{
						num = 28;
						break;
					}
					goto IL_10de;
				case 28:
					value.BubbleAnchor = bubbleAnchor;
					goto IL_10de;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&contentTextID)));
					if (b != 9)
					{
						num = 45;
						break;
					}
					goto IL_1110;
				case 73:
					value.MoveDurationMs = moveDurationMs;
					goto IL_0566;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&moveLoop)));
					if (b != 8)
					{
						num = 99;
						break;
					}
					goto IL_1110;
				case 65:
					if ((12) <= b)
					{
						num = 70;
						break;
					}
					goto IL_055a;
				case 98:
					anchor = value.Anchor;
					offset = value.Offset;
					pictureType = value.PictureType;
					rotation = value.Rotation;
					endAnchor = value.EndAnchor;
					endOffset = value.EndOffset;
					moveDurationMs = value.MoveDurationMs;
					moveLoop = value.MoveLoop;
					contentTextID = value.ContentTextID;
					bubbleOffset = value.BubbleOffset;
					targetMissingAsFailure = value.TargetMissingAsFailure;
					bubbleAnchor = value.BubbleAnchor;
					moveStayMs = value.MoveStayMs;
					targetHoleIndex = value.TargetHoleIndex;
					endTargetHoleIndex = value.EndTargetHoleIndex;
					targetType = value.TargetType;
					endTargetType = value.EndTargetType;
					goto IL_03aa;
				case 6:
					value.TargetHoleIndex = targetHoleIndex;
					goto IL_05d2;
				case 91:
					value.Anchor = anchor;
					value.Offset = offset;
					value.PictureType = pictureType;
					value.Rotation = rotation;
					value.EndAnchor = endAnchor;
					value.EndOffset = endOffset;
					value.MoveDurationMs = moveDurationMs;
					value.MoveLoop = moveLoop;
					value.ContentTextID = contentTextID;
					value.BubbleOffset = bubbleOffset;
					value.TargetMissingAsFailure = targetMissingAsFailure;
					value.BubbleAnchor = bubbleAnchor;
					value.MoveStayMs = moveStayMs;
					value.TargetHoleIndex = targetHoleIndex;
					value.EndTargetHoleIndex = endTargetHoleIndex;
					value.TargetType = targetType;
					value.EndTargetType = endTargetType;
					return;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&endAnchor)));
					if (b != 5)
					{
						num = 102;
						break;
					}
					goto IL_1110;
				case 8:
					value.TargetMissingAsFailure = targetMissingAsFailure;
					goto IL_0b55;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&contentTextID)));
					if (b != 9)
					{
						num = 51;
						break;
					}
					goto IL_1110;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideAnchorType>(out *(EGuideAnchorType*)((UIntPtr)(&anchor)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_1110;
				case 24:
					if (6 <= b)
					{
						num = 78;
						break;
					}
					goto IL_01ed;
				case 92:
					if (value == null)
					{
						goto IL_03f8;
					}
					goto IL_0c5a;
				case 51:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideVector2?*)((UIntPtr)(&bubbleOffset)));
						if (b != 10)
						{
							num = 109;
							break;
						}
						goto IL_1110;
					}
					IL_052a:
					num = 80;
					break;
					IL_102a:
					num = 112;
					break;
					IL_01ed:
					num = 64;
					break;
					IL_04f2:
					num = 54;
					break;
					IL_10de:
					num = 86;
					break;
					IL_03f8:
					num = 105;
					break;
					IL_0c3e:
					num = 39;
					break;
					IL_0a15:
					num = 63;
					break;
					IL_028d:
					num = 85;
					break;
					IL_0e14:
					num = 37;
					break;
					IL_0566:
					num = 16;
					break;
					IL_07f1:
					num = 14;
					break;
					IL_1110:
					num = 92;
					break;
					IL_0281:
					num = 65;
					break;
					IL_07fd:
					num = 96;
					break;
					IL_0c5a:
					num = 91;
					break;
					IL_0536:
					num = 2;
					break;
					IL_07b2:
					num = 25;
					break;
					IL_055a:
					num = 53;
					break;
					IL_0211:
					num = 24;
					break;
					IL_0ee8:
					num = 21;
					break;
					IL_01f9:
					num = 81;
					break;
					IL_0a21:
					num = 111;
					break;
					IL_0b55:
					num = 31;
					break;
					IL_1405:
					num = 75;
					break;
					IL_0321:
					num = 57;
					break;
					IL_0626:
					num = 59;
					break;
					IL_0a94:
					num = 107;
					break;
					IL_096e:
					num = 32;
					break;
					IL_0bd2:
					num = 113;
					break;
					IL_05d2:
					num = 30;
					break;
					IL_1456:
					num = 66;
					break;
					IL_0237:
					num = 22;
					break;
					IL_1094:
					num = 74;
					break;
					IL_03aa:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 48 : 68);
						break;
					}
					goto IL_1110;
					IL_1485:
					num = 12;
					break;
				}
			}
		}
	}
}
