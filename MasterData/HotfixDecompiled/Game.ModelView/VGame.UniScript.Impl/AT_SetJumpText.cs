namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置跳字", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_SetJumpText : SimpleTask, IMemoryPackable<AT_SetJumpText>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SetJumpTextFormatter : MemoryPackFormatter<AT_SetJumpText>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetJumpText value)
			{
				AT_SetJumpText.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetJumpText value)
			{
				AT_SetJumpText.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("jtt")]
		[MemoryPackOrder(0)]
		public JumpTextDurationType JumpTextDurationType;

		[fsSerializeAs("jtd")]
		[MemoryPackOrder(1)]
		public FP jumpTextDuration = (FP)(1908845755);

		[fsSerializeAs("jts")]
		[MemoryPackOrder(2)]
		public FP jumpTextScale = (FP)(1);

		[fsSerializeAs("followTargetDuration")]
		[MemoryPackOrder(3)]
		public FP FollowTargetDuration = (FP)(0);

		static AT_SetJumpText()
		{
			AT_SetJumpText.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_748_default;
			__obf_state_748_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetJumpText>)(new AT_SetJumpTextFormatter()));
				goto IL_009d;
			__obf_state_748_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetJumpText[]>)(new ArrayFormatter<AT_SetJumpText>()));
				goto IL_003f;
			__obf_state_748_4:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetJumpText[]>())
				{
					goto __obf_state_748_5;
				}
				goto IL_003f;
			__obf_state_748_3:
				if (!MemoryPackFormatterProvider.IsRegistered<JumpTextDurationType>())
				{
					goto __obf_state_748_0;
				}
				return;
			__obf_state_748_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetJumpText>())
				{
					goto __obf_state_748_2;
				}
				goto IL_009d;
			__obf_state_748_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<JumpTextDurationType>)(new UnmanagedFormatter<JumpTextDurationType>()));
					return;
				}
			IL_003f:
				goto __obf_state_748_3;
			IL_009d:
				goto __obf_state_748_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetJumpText? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.JumpTextDurationType, in value.jumpTextDuration, in value.jumpTextScale, in value.FollowTargetDuration);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetJumpText? value)
		{
			int num = 19;
			FP fP = default;
			byte b = default;
			bool isUserDisabled = default;
			JumpTextDurationType jumpTextDurationType = default;
			FP fP2 = default;
			FP followTargetDuration = default;
			byte b2 = default;
			int num2 = default;
			AT_SetJumpText aT_SetJumpText = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					value.jumpTextDuration = fP;
					goto IL_06aa;
				case 37:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0145;
				case 30:
					value._isUserDisabled = isUserDisabled;
					value.JumpTextDurationType = jumpTextDurationType;
					value.jumpTextDuration = fP;
					value.jumpTextScale = fP2;
					value.FollowTargetDuration = followTargetDuration;
					goto IL_0145;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetJumpText)), ((b2)), ((b)));
					goto IL_0145;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_02cf;
				case 18:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0357;
				case 10:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0524;
				case 44:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_02b1;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_047d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 24;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 5 : 5);
					num = 34;
					break;
				case 38:
					isUserDisabled = (byte)(0) != 0;
					jumpTextDurationType = (JumpTextDurationType)ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					fP2 = default;
					followTargetDuration = default;
					goto IL_01a7;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_047d;
				case 23:
					value.JumpTextDurationType = jumpTextDurationType;
					goto IL_0357;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<JumpTextDurationType>(out *(JumpTextDurationType*)((UIntPtr)(&jumpTextDurationType)));
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_047d;
				case 8:
					value.FollowTargetDuration = followTargetDuration;
					goto IL_0145;
				case 33:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_070a;
				case 2:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_06aa;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_054a;
				case 34:
					b2 = (byte)num2;
					num = ((b == b2) ? 32 : 39);
					break;
				case 27:
				{
					AT_SetJumpText? obj = value;
					if (obj == null)
					{
						aT_SetJumpText = obj;
						num = 42;
					}
					else
					{
						aT_SetJumpText = obj;
						num = 22;
					}
					break;
				}
				case 32:
					num = ((value != null) ? 26 : 15);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_047d;
				case 39:
					num = ((b <= b2) ? 14 : 3);
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<JumpTextDurationType>(out *(JumpTextDurationType*)((UIntPtr)(&jumpTextDurationType)));
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_047d;
				case 31:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_02cf;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_047d;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, JumpTextDurationType, FP, FP, FP>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(JumpTextDurationType*)((UIntPtr)(&jumpTextDurationType)), out *(FP*)((UIntPtr)(&fP)), out *(FP*)((UIntPtr)(&fP2)), out *(FP*)((UIntPtr)(&followTargetDuration)));
					goto IL_0489;
				case 11:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06c2;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_047d;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&followTargetDuration)));
					if (b != 5)
					{
					}
					goto IL_047d;
				case 1:
					value.jumpTextScale = fP2;
					goto IL_070a;
				case 46:
					if (5 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0145;
				case 6:
					value = new AT_SetJumpText();
					num = (MemoryPackSerializer.release ? 21 : 31);
					break;
				case 9:
					value.jumpTextScale = fP2;
					goto IL_02b1;
				case 21:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_054a;
				case 13:
					if (value != null)
					{
						goto IL_0370;
					}
					goto IL_0489;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&followTargetDuration)));
					_ = 5;
					goto IL_047d;
				case 4:
					isUserDisabled = value._isUserDisabled;
					jumpTextDurationType = value.JumpTextDurationType;
					fP = value.jumpTextDuration;
					fP2 = value.jumpTextScale;
					followTargetDuration = value.FollowTargetDuration;
					goto IL_01a7;
				case 14:
					num = ((value == null) ? 38 : 4);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_047d;
				case 26:
					isUserDisabled = value._isUserDisabled;
					jumpTextDurationType = value.JumpTextDurationType;
					fP = value.jumpTextDuration;
					fP2 = value.jumpTextScale;
					followTargetDuration = value.FollowTargetDuration;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<JumpTextDurationType>(out *(JumpTextDurationType*)((UIntPtr)(&jumpTextDurationType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&followTargetDuration)));
					goto IL_0370;
				case 24:
					value = null;
					goto IL_0145;
				case 42:
					return;
				case 17:
					value.jumpTextDuration = fP;
					goto IL_0524;
				case 7:
					value.JumpTextDurationType = jumpTextDurationType;
					goto IL_06c2;
				case 45:
					value.FollowTargetDuration = followTargetDuration;
					goto IL_0145;
				case 22:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetJumpText)).OnAfterDeserialize();
						return;
					}
					IL_0370:
					num = 30;
					break;
					IL_0145:
					num = 27;
					break;
					IL_01a7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 16);
						break;
					}
					goto IL_047d;
					IL_0524:
					num = 33;
					break;
					IL_06c2:
					num = 10;
					break;
					IL_0489:
					num = 6;
					break;
					IL_0357:
					num = 2;
					break;
					IL_02cf:
					num = 11;
					break;
					IL_047d:
					num = 13;
					break;
					IL_054a:
					num = 18;
					break;
					IL_06aa:
					num = 44;
					break;
					IL_02b1:
					num = 46;
					break;
					IL_070a:
					num = 37;
					break;
				}
			}
		}
	}
}
