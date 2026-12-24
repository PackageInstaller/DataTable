namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("战斗场景变色", 0)]
	[ViewScript]
	[ReplayAfterCatchUp]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetBattleSceneHelper : SimpleTask, IMemoryPackable<AT_SetBattleSceneHelper>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SetBattleSceneHelperFormatter : MemoryPackFormatter<AT_SetBattleSceneHelper>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetBattleSceneHelper value)
			{
				AT_SetBattleSceneHelper.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetBattleSceneHelper value)
			{
				AT_SetBattleSceneHelper.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("br")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public bool bRevert;

		[fsSerializeAs("d")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public float Duration;

		[fsSerializeAs("ct")]
		[MemoryPackOrder(2)]
		[ArgIndex(2)]
		public Color GlobalTint = new Color(1908845755, 1908845755, 1908845755, 1913848805);

		[fsSerializeAs("buc")]
		[MemoryPackOrder(3)]
		[ArgIndex(3)]
		public bool bUseContrast;

		[fsSerializeAs("c")]
		[MemoryPackOrder(4)]
		[ArgIndex(4)]
		[Range(0f, 5f)]
		public float Contrast = 1908845755;

		[fsSerializeAs("l")]
		[MemoryPackOrder(5)]
		[ArgIndex(5)]
		[Range(0f, 2f)]
		public float LightIntensity = 1908845755;

		[fsSerializeAs("s")]
		[MemoryPackOrder(6)]
		[ArgIndex(6)]
		[Range(0f, 1f)]
		public float Saturation = 1908845755;

		static AT_SetBattleSceneHelper()
		{
			AT_SetBattleSceneHelper.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_745_default;
			__obf_state_745_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetBattleSceneHelper[]>())
				{
					goto __obf_state_745_3;
				}
				return;
			__obf_state_745_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetBattleSceneHelper>())
				{
					goto __obf_state_745_1;
				}
				goto IL_005b;
			__obf_state_745_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetBattleSceneHelper[]>)(new ArrayFormatter<AT_SetBattleSceneHelper>()));
				return;
			__obf_state_745_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetBattleSceneHelper>)(new AT_SetBattleSceneHelperFormatter()));
					goto IL_005b;
				}
			IL_005b:
				goto __obf_state_745_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetBattleSceneHelper? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bRevert, in value.Duration, in value.GlobalTint, in value.bUseContrast, in value.Contrast, in value.LightIntensity, in value.Saturation);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetBattleSceneHelper? value)
		{
			int num = 58;
			AT_SetBattleSceneHelper aT_SetBattleSceneHelper = default;
			float contrast = default;
			float lightIntensity = default;
			bool flag = default;
			bool flag2 = default;
			byte b = default;
			float duration = default;
			float saturation = default;
			byte b2 = default;
			Color globalTint = default;
			int num2 = default;
			bool isUserDisabled = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					return;
				case 52:
				{
					AT_SetBattleSceneHelper? obj = value;
					if (obj == null)
					{
						aT_SetBattleSceneHelper = obj;
						num = 44;
					}
					else
					{
						aT_SetBattleSceneHelper = obj;
						num = 50;
					}
					break;
				}
				case 8:
					num = ((value == null) ? 18 : 7);
					break;
				case 21:
					value.Contrast = contrast;
					goto IL_0661;
				case 57:
					value.LightIntensity = lightIntensity;
					goto IL_03cb;
				case 53:
					value.bRevert = flag;
					goto IL_05c8;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 5)
					{
						num = 62;
						break;
					}
					goto IL_0140;
				case 13:
					value.Duration = duration;
					goto IL_0594;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&saturation)));
					if (b != 8)
					{
					}
					goto IL_0140;
				case 26:
					if ((1) <= b)
					{
						num = 48;
						break;
					}
					goto IL_07b8;
				case 23:
					num = ((b <= b2) ? 8 : 47);
					break;
				case 63:
					value.Contrast = contrast;
					goto IL_04a1;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&globalTint)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 59;
						break;
					}
					goto IL_0140;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 25 : 23);
					break;
				case 5:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0594;
				case 29:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0760;
				case 46:
					value.bUseContrast = flag2;
					goto IL_0760;
				case 48:
					value._isUserDisabled = isUserDisabled;
					goto IL_07b8;
				case 7:
					isUserDisabled = value._isUserDisabled;
					flag = value.bRevert;
					duration = value.Duration;
					globalTint = value.GlobalTint;
					flag2 = value.bUseContrast;
					contrast = value.Contrast;
					lightIntensity = value.LightIntensity;
					saturation = value.Saturation;
					goto IL_051f;
				case 12:
					value.Saturation = saturation;
					goto IL_05ac;
				case 4:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_05c8;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&contrast)));
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_0140;
				case 41:
					value._isUserDisabled = isUserDisabled;
					goto IL_01cb;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetBattleSceneHelper)), ((b2)), ((b)));
					goto IL_05ac;
				case 42:
					value.Duration = duration;
					goto IL_042d;
				case 49:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_01cb;
				case 14:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07a0;
				case 1:
					value.LightIntensity = lightIntensity;
					goto IL_07a0;
				case 0:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0661;
				case 6:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_042d;
				case 18:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					duration = 1913848805;
					globalTint = default;
					flag2 = (byte)(0) != 0;
					contrast = 1913848805;
					lightIntensity = 1913848805;
					saturation = 1913848805;
					goto IL_051f;
				case 34:
					value.GlobalTint = globalTint;
					goto IL_089a;
				case 33:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_089a;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_0140;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0140;
				case 36:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0953;
				case 43:
					value._isUserDisabled = isUserDisabled;
					value.bRevert = flag;
					value.Duration = duration;
					value.GlobalTint = globalTint;
					value.bUseContrast = flag2;
					value.Contrast = contrast;
					value.LightIntensity = lightIntensity;
					value.Saturation = saturation;
					goto IL_05ac;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_0140;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0140;
				case 45:
					value = new AT_SetBattleSceneHelper();
					num = (MemoryPackSerializer.release ? 49 : 26);
					break;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_0140;
				case 61:
					value.Saturation = saturation;
					goto IL_05ac;
				case 15:
					if (4 <= b)
					{
						num = 56;
						break;
					}
					goto IL_01d7;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 60;
						break;
					}
					goto IL_0140;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&globalTint)));
					if (b != 4)
					{
						num = 40;
						break;
					}
					goto IL_0140;
				case 17:
					if (8 <= b)
					{
						num = 61;
						break;
					}
					goto IL_05ac;
				case 27:
					if (6 <= b)
					{
						num = 63;
						break;
					}
					goto IL_04a1;
				case 30:
					if (7 <= b)
					{
						num = 57;
						break;
					}
					goto IL_03cb;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0140;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 8 : 8);
						num = 2;
					}
					else
					{
						num = 20;
					}
					break;
				case 20:
					value = null;
					goto IL_05ac;
				case 16:
					if (8 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05ac;
				case 25:
					num = ((value != null) ? 28 : 9);
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&lightIntensity)));
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_0140;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&lightIntensity)));
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_0140;
				case 56:
					value.GlobalTint = globalTint;
					goto IL_01d7;
				case 24:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_015a;
				case 11:
					if (value != null)
					{
						goto IL_0421;
					}
					goto IL_08a6;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&contrast)));
					if (b != 6)
					{
						num = 10;
						break;
					}
					goto IL_0140;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, float, Color, bool, float, float, float>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)), out *(float*)((UIntPtr)(&duration)), out *(Color*)((UIntPtr)(&globalTint)), out *(bool*)((UIntPtr)(&flag2)), out *(float*)((UIntPtr)(&contrast)), out *(float*)((UIntPtr)(&lightIntensity)), out *(float*)((UIntPtr)(&saturation)));
					goto IL_08a6;
				case 31:
					value.bRevert = flag;
					goto IL_015a;
				case 51:
					value.bUseContrast = flag2;
					goto IL_0953;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&saturation)));
					_ = 8;
					goto IL_0140;
				case 28:
					isUserDisabled = value._isUserDisabled;
					flag = value.bRevert;
					duration = value.Duration;
					globalTint = value.GlobalTint;
					flag2 = value.bUseContrast;
					contrast = value.Contrast;
					lightIntensity = value.LightIntensity;
					saturation = value.Saturation;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&duration)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Color>(out *(Color*)((UIntPtr)(&globalTint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&contrast)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&lightIntensity)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&saturation)));
					goto IL_0421;
				case 50:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetBattleSceneHelper)).OnAfterDeserialize();
						return;
					}
					IL_01cb:
					num = 24;
					break;
					IL_0421:
					num = 43;
					break;
					IL_08a6:
					num = 45;
					break;
					IL_015a:
					num = 5;
					break;
					IL_05ac:
					num = 52;
					break;
					IL_051f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 64 : 38);
						break;
					}
					goto IL_0140;
					IL_0594:
					num = 33;
					break;
					IL_0140:
					num = 11;
					break;
					IL_0760:
					num = 27;
					break;
					IL_01d7:
					num = 36;
					break;
					IL_05c8:
					num = 6;
					break;
					IL_03cb:
					num = 16;
					break;
					IL_0953:
					num = 0;
					break;
					IL_04a1:
					num = 14;
					break;
					IL_089a:
					num = 29;
					break;
					IL_0661:
					num = 30;
					break;
					IL_07a0:
					num = 17;
					break;
					IL_07b8:
					num = 4;
					break;
					IL_042d:
					num = 15;
					break;
				}
			}
		}
	}
}
