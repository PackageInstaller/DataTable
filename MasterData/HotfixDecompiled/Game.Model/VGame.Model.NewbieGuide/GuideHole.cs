namespace VGame.Model.NewbieGuide
{
	[MemoryPackable(GenerateType.Object)]
	public class GuideHole : IMemoryPackable<GuideHole>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GuideHoleFormatter : MemoryPackFormatter<GuideHole>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideHole value)
			{
				GuideHole.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideHole value)
			{
				GuideHole.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("TargetPanelPath")]
		[MemoryPackOrder(12)]
		public string TargetPanelPath;

		[fsSerializeAs("TargetKeys")]
		[MemoryPackOrder(0)]
		public string TargetKeys;

		[fsSerializeAs("Shape")]
		[MemoryPackOrder(1)]
		public int Shape;

		[fsSerializeAs("CornerRadius")]
		[MemoryPackOrder(11)]
		public int CornerRadius = ExprUtility.Xor((-2121671537), (-2121671549));

		[fsSerializeAs("ExpandLeft")]
		[MemoryPackOrder(2)]
		public int ExpandLeft;

		[fsSerializeAs("ExpandRight")]
		[MemoryPackOrder(7)]
		public int ExpandRight;

		[fsSerializeAs("ExpandTop")]
		[MemoryPackOrder(8)]
		public int ExpandTop;

		[fsSerializeAs("ExpandBottom")]
		[MemoryPackOrder(9)]
		public int ExpandBottom;

		[fsSerializeAs("TargetMissingAsFailure")]
		[MemoryPackOrder(3)]
		public bool TargetMissingAsFailure;

		[fsSerializeAs("SpecialTargetType")]
		[MemoryPackOrder(4)]
		public EGuideSpecialTargetType SpecialTargetType;

		[fsSerializeAs("SpecialTargetParam")]
		[MemoryPackOrder(5)]
		public string SpecialTargetParam;

		[fsSerializeAs("FollowTarget")]
		[MemoryPackOrder(6)]
		public bool FollowTarget = (byte)(1) != 0;

		[fsSerializeAs("IncludeChildrenBounds")]
		[MemoryPackOrder(10)]
		public bool IncludeChildrenBounds;

		[fsSerializeAs("ShowEffect")]
		[MemoryPackOrder(13)]
		public bool ShowEffect = (byte)(1) != 0;

		static GuideHole()
		{
			GuideHole.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1240_default;
			__obf_state_1240_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideHole>)(new GuideHoleFormatter()));
				goto IL_005e;
			__obf_state_1240_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EGuideSpecialTargetType>())
				{
					goto __obf_state_1240_1;
				}
				return;
			__obf_state_1240_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGuideSpecialTargetType>)(new UnmanagedFormatter<EGuideSpecialTargetType>()));
				return;
			__obf_state_1240_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideHole[]>())
				{
					goto __obf_state_1240_2;
				}
				goto IL_00a6;
			__obf_state_1240_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideHole[]>)(new ArrayFormatter<GuideHole>()));
				goto IL_00a6;
			__obf_state_1240_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuideHole>())
					{
						goto __obf_state_1240_4;
					}
					goto IL_005e;
				}
			IL_005e:
				goto __obf_state_1240_5;
			IL_00a6:
				goto __obf_state_1240_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideHole? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((1343776737), (-1343776723)) : (14));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.TargetKeys);
			writer.WriteUnmanaged(in value.Shape, in value.ExpandLeft, in value.TargetMissingAsFailure, in value.SpecialTargetType);
			writer.WriteString(value.SpecialTargetParam);
			writer.WriteUnmanaged(in value.FollowTarget, in value.ExpandRight, in value.ExpandTop, in value.ExpandBottom, in value.IncludeChildrenBounds, in value.CornerRadius);
			writer.WriteString(value.TargetPanelPath);
			writer.WriteUnmanaged(in value.ShowEffect);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideHole? value)
		{
			int num = 31;
			byte b = default;
			int shape = default;
			int expandLeft = default;
			bool showEffect = default;
			bool targetMissingAsFailure = default;
			EGuideSpecialTargetType specialTargetType = default;
			bool followTarget = default;
			int expandRight = default;
			int expandTop = default;
			int expandBottom = default;
			bool includeChildrenBounds = default;
			int cornerRadius = default;
			string targetKeys = default;
			string specialTargetParam = default;
			string targetPanelPath = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 95:
					if (13 <= b)
					{
						num = 99;
						break;
					}
					goto IL_0eb1;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&shape)));
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_10f7;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandLeft)));
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_10f7;
				case 75:
					if ((12) <= b)
					{
						num = 98;
						break;
					}
					goto IL_050f;
				case 89:
					value.ShowEffect = showEffect;
					return;
				case 55:
					targetKeys = value.TargetKeys;
					shape = value.Shape;
					expandLeft = value.ExpandLeft;
					targetMissingAsFailure = value.TargetMissingAsFailure;
					specialTargetType = value.SpecialTargetType;
					specialTargetParam = value.SpecialTargetParam;
					followTarget = value.FollowTarget;
					expandRight = value.ExpandRight;
					expandTop = value.ExpandTop;
					expandBottom = value.ExpandBottom;
					includeChildrenBounds = value.IncludeChildrenBounds;
					cornerRadius = value.CornerRadius;
					targetPanelPath = value.TargetPanelPath;
					showEffect = value.ShowEffect;
					targetKeys = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&shape)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandLeft)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&targetMissingAsFailure)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideSpecialTargetType>(out *(EGuideSpecialTargetType*)((UIntPtr)(&specialTargetType)));
					specialTargetParam = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&followTarget)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandRight)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandTop)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandBottom)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&includeChildrenBounds)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cornerRadius)));
					targetPanelPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showEffect)));
					goto IL_0b09;
				case 38:
					if (9 <= b)
					{
						num = 6;
						break;
					}
					goto IL_111d;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandBottom)));
					if (b != 10)
					{
						num = 88;
						break;
					}
					goto IL_10f7;
				case 69:
					targetKeys = value.TargetKeys;
					shape = value.Shape;
					expandLeft = value.ExpandLeft;
					targetMissingAsFailure = value.TargetMissingAsFailure;
					specialTargetType = value.SpecialTargetType;
					specialTargetParam = value.SpecialTargetParam;
					followTarget = value.FollowTarget;
					expandRight = value.ExpandRight;
					expandTop = value.ExpandTop;
					expandBottom = value.ExpandBottom;
					includeChildrenBounds = value.IncludeChildrenBounds;
					cornerRadius = value.CornerRadius;
					targetPanelPath = value.TargetPanelPath;
					showEffect = value.ShowEffect;
					goto IL_0611;
				case 21:
					value.TargetMissingAsFailure = targetMissingAsFailure;
					goto IL_09e7;
				case 76:
					if (14 <= b)
					{
						num = 89;
						break;
					}
					return;
				case 54:
					targetPanelPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 5;
						break;
					}
					goto IL_10f7;
				case 94:
					num = ((b <= b2) ? 33 : 58);
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&targetMissingAsFailure)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 62;
						break;
					}
					goto IL_10f7;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandLeft)));
					if (b != 3)
					{
						num = 96;
						break;
					}
					goto IL_10f7;
				case 36:
					value.ExpandLeft = expandLeft;
					goto IL_081e;
				case 81:
					value.SpecialTargetType = specialTargetType;
					goto IL_09a4;
				case 44:
					if (10 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0222;
				case 17:
					if (value == null)
					{
						goto IL_0246;
					}
					goto IL_0b09;
				case 13:
					value.ExpandRight = expandRight;
					goto IL_0f65;
				case 2:
					value.TargetMissingAsFailure = targetMissingAsFailure;
					goto IL_08e1;
				case 72:
					if (7 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0df4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 46 : 82);
					}
					else
					{
						num = 16;
					}
					break;
				case 63:
					value.ExpandLeft = expandLeft;
					goto IL_01af;
				case 15:
					value.ShowEffect = showEffect;
					return;
				case 16:
					value = null;
					return;
				case 28:
					value.FollowTarget = followTarget;
					goto IL_06ca;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandRight)));
					if (b != 8)
					{
						num = 26;
						break;
					}
					goto IL_10f7;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showEffect)));
					_ = 14;
					goto IL_10f7;
				case 34:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0dc2;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cornerRadius)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 54;
						break;
					}
					goto IL_10f7;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&followTarget)));
					if (b != 7)
					{
						num = 97;
						break;
					}
					goto IL_10f7;
				case 12:
					value.ExpandTop = expandTop;
					goto IL_059f;
				case 67:
					if ((1) <= b)
					{
						num = 68;
						break;
					}
					goto IL_0206;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideSpecialTargetType>(out *(EGuideSpecialTargetType*)((UIntPtr)(&specialTargetType)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_10f7;
				case 70:
					value.SpecialTargetParam = specialTargetParam;
					goto IL_0e0b;
				case 85:
					if (11 <= b)
					{
						num = 90;
						break;
					}
					goto IL_01fa;
				case 82:
					num2 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_119d;
				case 27:
					value.ExpandRight = expandRight;
					goto IL_0dc2;
				case 35:
					value.SpecialTargetType = specialTargetType;
					goto IL_1036;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 84;
						break;
					}
					goto IL_02bc;
				case 7:
					value.TargetKeys = targetKeys;
					value.Shape = shape;
					value.ExpandLeft = expandLeft;
					value.TargetMissingAsFailure = targetMissingAsFailure;
					value.SpecialTargetType = specialTargetType;
					value.SpecialTargetParam = specialTargetParam;
					value.FollowTarget = followTarget;
					value.ExpandRight = expandRight;
					value.ExpandTop = expandTop;
					value.ExpandBottom = expandBottom;
					value.IncludeChildrenBounds = includeChildrenBounds;
					value.CornerRadius = cornerRadius;
					value.TargetPanelPath = targetPanelPath;
					value.ShowEffect = showEffect;
					return;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&targetMissingAsFailure)));
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_10f7;
				case 50:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0f9a;
				case 86:
					targetKeys = null;
					shape = 0;
					expandLeft = ExprUtility.Multiply((-1691519837), (0));
					targetMissingAsFailure = (byte)(0) != 0;
					specialTargetType = (EGuideSpecialTargetType)(0);
					specialTargetParam = null;
					followTarget = (byte)(0) != 0;
					expandRight = 0;
					expandTop = ExprUtility.Multiply((-1691519837), (0));
					expandBottom = ExprUtility.Multiply((-1691519837), (0));
					includeChildrenBounds = (byte)(0) != 0;
					cornerRadius = 0;
					targetPanelPath = null;
					showEffect = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0611;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&includeChildrenBounds)));
					if (b != 11)
					{
						num = 61;
						break;
					}
					goto IL_10f7;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandRight)));
					if (b != 8)
					{
						num = 22;
						break;
					}
					goto IL_10f7;
				case 64:
					if (10 <= b)
					{
						num = 42;
						break;
					}
					goto IL_05e3;
				case 3:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0644;
				case 19:
					value.TargetPanelPath = targetPanelPath;
					goto IL_087f;
				case 14:
					targetPanelPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 83;
						break;
					}
					goto IL_10f7;
				case 18:
					if (6 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0e0b;
				case 99:
					value.TargetPanelPath = targetPanelPath;
					goto IL_0eb1;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandBottom)));
					if (b != 10)
					{
						num = 23;
						break;
					}
					goto IL_10f7;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&shape)));
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_10f7;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showEffect)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
					}
					goto IL_10f7;
				case 90:
					value.IncludeChildrenBounds = includeChildrenBounds;
					goto IL_01fa;
				case 47:
					num = ((value != null) ? 55 : 24);
					break;
				case 58:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GuideHole)), ((b2)), ((b)));
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandTop)));
					if (b != 9)
					{
						num = 4;
						break;
					}
					goto IL_10f7;
				case 79:
					if (13 <= b)
					{
						num = 19;
						break;
					}
					goto IL_087f;
				case 56:
					targetKeys = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 71;
						break;
					}
					goto IL_10f7;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&includeChildrenBounds)));
					if (b != 11)
					{
						num = 40;
						break;
					}
					goto IL_10f7;
				case 29:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_06ca;
				case 30:
					value.Shape = shape;
					goto IL_0ff6;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&followTarget)));
					if (b != 7)
					{
						num = 77;
						break;
					}
					goto IL_10f7;
				case 25:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_08e1;
				case 52:
					if (3 <= b)
					{
						num = 63;
						break;
					}
					goto IL_01af;
				case 24:
					targetKeys = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, bool, EGuideSpecialTargetType>(out *(int*)((UIntPtr)(&shape)), out *(int*)((UIntPtr)(&expandLeft)), out *(bool*)((UIntPtr)(&targetMissingAsFailure)), out *(EGuideSpecialTargetType*)((UIntPtr)(&specialTargetType)));
					specialTargetParam = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, int, bool, int>(out *(bool*)((UIntPtr)(&followTarget)), out *(int*)((UIntPtr)(&expandRight)), out *(int*)((UIntPtr)(&expandTop)), out *(int*)((UIntPtr)(&expandBottom)), out *(bool*)((UIntPtr)(&includeChildrenBounds)), out *(int*)((UIntPtr)(&cornerRadius)));
					targetPanelPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&showEffect)));
					goto IL_0246;
				case 6:
					value.ExpandTop = expandTop;
					goto IL_111d;
				case 80:
					value.FollowTarget = followTarget;
					goto IL_0df4;
				case 91:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_065c;
				case 66:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0ff6;
				case 57:
					if (5 <= b)
					{
						num = 81;
						break;
					}
					goto IL_09a4;
				case 59:
					specialTargetParam = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 60;
						break;
					}
					goto IL_10f7;
				case 1:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 15;
						break;
					}
					return;
				case 32:
					value.Shape = shape;
					goto IL_065c;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cornerRadius)));
					if (b != (12))
					{
						num = 14;
						break;
					}
					goto IL_10f7;
				case 93:
					b2 = (byte)num3;
					num = ((b != b2) ? 94 : 47);
					break;
				case 20:
					value.CornerRadius = cornerRadius;
					goto IL_0f9a;
				case 87:
					if (11 <= b)
					{
						num = 48;
						break;
					}
					goto IL_082a;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideSpecialTargetType>(out *(EGuideSpecialTargetType*)((UIntPtr)(&specialTargetType)));
					if (b != 5)
					{
						num = 59;
						break;
					}
					goto IL_10f7;
				case 48:
					value.IncludeChildrenBounds = includeChildrenBounds;
					goto IL_082a;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&expandTop)));
					if (b != 9)
					{
						num = 41;
						break;
					}
					goto IL_10f7;
				case 39:
					value.SpecialTargetParam = specialTargetParam;
					goto IL_0644;
				case 42:
					value.ExpandBottom = expandBottom;
					goto IL_05e3;
				case 49:
					if (9 <= b)
					{
						num = 12;
						break;
					}
					goto IL_059f;
				case 0:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_081e;
				case 68:
					value.TargetKeys = targetKeys;
					goto IL_0206;
				case 8:
					value.ExpandBottom = expandBottom;
					goto IL_0222;
				case 73:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_1036;
				case 11:
					targetKeys = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 74;
						break;
					}
					goto IL_10f7;
				case 65:
					value = new GuideHole();
					num = ((!MemoryPackSerializer.release) ? 67 : 51);
					break;
				case 78:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_09e7;
				case 33:
					num = ((value == null) ? 86 : 69);
					break;
				case 98:
					value.CornerRadius = cornerRadius;
					goto IL_050f;
				case 92:
					if (8 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0f65;
				case 84:
					value.TargetKeys = targetKeys;
					goto IL_02bc;
				case 53:
					specialTargetParam = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_10f7;
				case 46:
					{
						num2 = 14;
						goto IL_119d;
					}
					IL_0611:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 56 : 11);
						break;
					}
					goto IL_10f7;
					IL_0dc2:
					num = 49;
					break;
					IL_050f:
					num = 95;
					break;
					IL_06ca:
					num = 92;
					break;
					IL_01af:
					num = 25;
					break;
					IL_082a:
					num = 50;
					break;
					IL_0df4:
					num = 34;
					break;
					IL_065c:
					num = 0;
					break;
					IL_08e1:
					num = 73;
					break;
					IL_0f65:
					num = 38;
					break;
					IL_0ff6:
					num = 52;
					break;
					IL_0246:
					num = 65;
					break;
					IL_0eb1:
					num = 1;
					break;
					IL_0222:
					num = 85;
					break;
					IL_09a4:
					num = 18;
					break;
					IL_081e:
					num = 78;
					break;
					IL_111d:
					num = 64;
					break;
					IL_087f:
					num = 76;
					break;
					IL_0644:
					num = 29;
					break;
					IL_05e3:
					num = 87;
					break;
					IL_0b09:
					num = 7;
					break;
					IL_0f9a:
					num = 79;
					break;
					IL_02bc:
					num = 66;
					break;
					IL_1036:
					num = 3;
					break;
					IL_119d:
					num3 = num2;
					num = 93;
					break;
					IL_01fa:
					num = 75;
					break;
					IL_0e0b:
					num = 72;
					break;
					IL_10f7:
					num = 17;
					break;
					IL_0206:
					num = 91;
					break;
					IL_059f:
					num = 44;
					break;
					IL_09e7:
					num = 57;
					break;
				}
			}
		}
	}
}
