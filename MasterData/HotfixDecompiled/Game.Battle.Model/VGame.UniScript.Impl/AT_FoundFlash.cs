namespace VGame.UniScript.Impl
{
	[Name("寻找闪现", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_FoundFlash : SimpleTask, IMemoryPackable<AT_FoundFlash>, IMemoryPackFormatterRegister
	{
		public enum EFlashTarget
		{
			Self,
			Enemy
		}

		public enum ESearchTarget
		{
			Enemy,
			Self
		}

		[Preserve]
		private sealed class AT_FoundFlashFormatter : MemoryPackFormatter<AT_FoundFlash>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FoundFlash value)
			{
				AT_FoundFlash.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_FoundFlash value)
			{
				AT_FoundFlash.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ftt")]
		[MemoryPackOrder(0)]
		public EFlashTarget flashTargetType;

		[fsSerializeAs("itr")]
		[MemoryPackOrder(1)]
		public bool ignoreTargetRotation;

		[fsSerializeAs("op")]
		[MemoryPackOrder(2)]
		public TSVector offsetPos;

		[fsSerializeAs("oe")]
		[MemoryPackOrder(3)]
		public TSVector offsetEuler;

		static AT_FoundFlash()
		{
			AT_FoundFlash.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2275_default;
			__obf_state_2275_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlash.EFlashTarget>)(new UnmanagedFormatter<EFlashTarget>()));
				return;
			__obf_state_2275_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlash.EFlashTarget>())
				{
					goto __obf_state_2275_0;
				}
				return;
			__obf_state_2275_5:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlash[]>())
				{
					goto __obf_state_2275_1;
				}
				goto IL_0026;
			__obf_state_2275_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_FoundFlash>())
				{
					goto __obf_state_2275_4;
				}
				goto IL_002e;
			__obf_state_2275_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlash[]>)(new ArrayFormatter<AT_FoundFlash>()));
				goto IL_0026;
			__obf_state_2275_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_FoundFlash>)(new AT_FoundFlashFormatter()));
					goto IL_002e;
				}
			IL_002e:
				goto __obf_state_2275_5;
			IL_0026:
				goto __obf_state_2275_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FoundFlash? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.flashTargetType, in value.ignoreTargetRotation, in value.offsetPos, in value.offsetEuler);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_FoundFlash? value)
		{
			int num = 36;
			bool isUserDisabled = default;
			EFlashTarget eFlashTarget = default;
			bool flag = default;
			TSVector tSVector2 = default;
			TSVector tSVector = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			AT_FoundFlash aT_FoundFlash = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					value._isUserDisabled = isUserDisabled;
					value.flashTargetType = eFlashTarget;
					value.ignoreTargetRotation = flag;
					value.offsetPos = tSVector2;
					value.offsetEuler = tSVector;
					goto IL_0148;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlash.EFlashTarget>(out eFlashTarget);
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_059f;
				case 38:
					value._isUserDisabled = isUserDisabled;
					goto IL_016a;
				case 34:
					num = ((b > b2) ? 20 : 30);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_059f;
				case 33:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0148;
				case 32:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0654;
				case 39:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_01d5;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_059f;
				case 31:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_016a;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlash.EFlashTarget>(out eFlashTarget);
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_059f;
				case 35:
					value.ignoreTargetRotation = flag;
					goto IL_0654;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_FoundFlash)), ((b2)), ((b)));
					goto IL_0148;
				case 45:
					num = ((value != null) ? 40 : 24);
					break;
				case 43:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0148;
				case 42:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_03d2;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d5;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_059f;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 5)
					{
					}
					goto IL_059f;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_059f;
				case 2:
					if (value == null)
					{
						goto IL_03a6;
					}
					goto IL_06d8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 1;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 19;
					break;
				case 27:
					return;
				case 4:
				{
					AT_FoundFlash? obj = value;
					if (obj == null)
					{
						aT_FoundFlash = obj;
						num = 27;
					}
					else
					{
						aT_FoundFlash = obj;
						num = 37;
					}
					break;
				}
				case 11:
					value.flashTargetType = eFlashTarget;
					goto IL_03d2;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					_ = 5;
					goto IL_059f;
				case 40:
					isUserDisabled = value._isUserDisabled;
					eFlashTarget = value.flashTargetType;
					flag = value.ignoreTargetRotation;
					tSVector2 = value.offsetPos;
					tSVector = value.offsetEuler;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<AT_FoundFlash.EFlashTarget>(out eFlashTarget);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					goto IL_06d8;
				case 41:
					value.offsetPos = tSVector2;
					goto IL_0113;
				case 19:
					b2 = (byte)num2;
					num = ((b == b2) ? 45 : 34);
					break;
				case 23:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0648;
				case 15:
					isUserDisabled = value._isUserDisabled;
					eFlashTarget = value.flashTargetType;
					flag = value.ignoreTargetRotation;
					tSVector2 = value.offsetPos;
					tSVector = value.offsetEuler;
					goto IL_0342;
				case 3:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0721;
				case 26:
					value.offsetEuler = tSVector;
					goto IL_0148;
				case 5:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0113;
				case 22:
					isUserDisabled = (byte)(0) != 0;
					eFlashTarget = (EFlashTarget)(0);
					flag = (byte)(0) != 0;
					tSVector2 = default;
					tSVector = default;
					goto IL_0342;
				case 46:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0423;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector2);
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_059f;
				case 44:
					value = new AT_FoundFlash();
					num = ((!MemoryPackSerializer.release) ? 39 : 31);
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, AT_FoundFlash.EFlashTarget, bool, TSVector, TSVector>(out isUserDisabled, out eFlashTarget, out flag, out tSVector2, out tSVector);
					goto IL_03a6;
				case 1:
					value = null;
					goto IL_0148;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_059f;
				case 18:
					value.offsetPos = tSVector2;
					goto IL_0648;
				case 30:
					num = ((value != null) ? 15 : 22);
					break;
				case 10:
					value.offsetEuler = tSVector;
					goto IL_0148;
				case 28:
					value.flashTargetType = eFlashTarget;
					goto IL_0423;
				case 0:
					value.ignoreTargetRotation = flag;
					goto IL_0721;
				case 37:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_FoundFlash)).OnAfterDeserialize();
						return;
					}
					IL_0654:
					num = 23;
					break;
					IL_03d2:
					num = 3;
					break;
					IL_0423:
					num = 32;
					break;
					IL_0721:
					num = 5;
					break;
					IL_0342:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 14);
						break;
					}
					goto IL_059f;
					IL_0148:
					num = 4;
					break;
					IL_0648:
					num = 43;
					break;
					IL_0113:
					num = 33;
					break;
					IL_059f:
					num = 2;
					break;
					IL_01d5:
					num = 42;
					break;
					IL_06d8:
					num = 12;
					break;
					IL_03a6:
					num = 44;
					break;
					IL_016a:
					num = 46;
					break;
				}
			}
		}
	}
}
