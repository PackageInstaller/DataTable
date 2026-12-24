namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("武器类型标记", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("配在攻击者每一段攻击的音频Track上，声明这段攻击用的武器类型，供受击方的受击音效clip取用。需要摆在这段攻击的命中之前；写一次会一直留到下次改写，所以每段攻击都要配。", "")]
	[Game.Base.UniScript.TL.Attachable(new System.Type[] { typeof(WwiseSoundTrack) })]
	[ViewScript]
	[ExecuteInEdit]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_WwiseWeaponType : Game.Base.UniScript.TL.ActionClip, IMemoryPackable<CLIP_WwiseWeaponType>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CLIP_WwiseWeaponTypeFormatter : MemoryPackFormatter<CLIP_WwiseWeaponType>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseWeaponType value)
			{
				CLIP_WwiseWeaponType.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseWeaponType value)
			{
				CLIP_WwiseWeaponType.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("weaponType")]
		[MemoryPackOrder(0)]
		public EVTypeWeaponType weaponType;

		[fsSerializeAs("_length")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		private FP _length = (FP)(1908845755);

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public void OnWeaponTypeChange()
		{
			((CLIP_WwiseWeaponType)(this)).refreshShowName();
		}

		private void refreshShowName()
		{
		}

		static CLIP_WwiseWeaponType()
		{
			CLIP_WwiseWeaponType.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_817_default;
			__obf_state_817_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EVTypeWeaponType>)(new UnmanagedFormatter<EVTypeWeaponType>()));
				return;
			__obf_state_817_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseWeaponType>())
				{
					goto __obf_state_817_3;
				}
				goto IL_009b;
			__obf_state_817_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseWeaponType>)(new CLIP_WwiseWeaponTypeFormatter()));
				goto IL_009b;
			__obf_state_817_1:
				if (!MemoryPackFormatterProvider.IsRegistered<EVTypeWeaponType>())
				{
					goto __obf_state_817_4;
				}
				return;
			__obf_state_817_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_WwiseWeaponType[]>)(new ArrayFormatter<CLIP_WwiseWeaponType>()));
				goto IL_003a;
			__obf_state_817_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_WwiseWeaponType[]>())
					{
						goto __obf_state_817_2;
					}
					goto IL_003a;
				}
			IL_003a:
				goto __obf_state_817_1;
			IL_009b:
				goto __obf_state_817_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_WwiseWeaponType? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid, in value.weaponType, in value._length);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_WwiseWeaponType? value)
		{
			int num = 14;
			int id = default;
			byte b = default;
			FP fP = default;
			int uid = default;
			bool enable = default;
			byte b2 = default;
			int num2 = default;
			EVTypeWeaponType eVTypeWeaponType = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((value != null) ? 12 : 5);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_0231;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0231;
				case 19:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_011e;
				case 33:
					value._uid = uid;
					goto IL_03ae;
				case 16:
					value._startTime = fP;
					goto IL_011e;
				case 32:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0584;
				case 42:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0600;
				case 30:
					value._enable = enable;
					goto IL_034d;
				case 11:
					num = ((value == null) ? 13 : 25);
					break;
				case 2:
					b2 = (byte)num2;
					num = ((b != b2) ? 23 : 11);
					break;
				case 12:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					eVTypeWeaponType = value.weaponType;
					fP2 = value._length;
					goto IL_00db;
				case 27:
					value._id = id;
					goto IL_0684;
				case 35:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.weaponType = eVTypeWeaponType;
					value._length = fP2;
					return;
				case 5:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					eVTypeWeaponType = (EVTypeWeaponType)(0);
					fP2 = default;
					goto IL_00db;
				case 21:
					value._startTime = fP;
					goto IL_046f;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int, EVTypeWeaponType, FP>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)), out *(EVTypeWeaponType*)((UIntPtr)(&eVTypeWeaponType)), out *(FP*)((UIntPtr)(&fP2)));
					goto IL_05f4;
				case 41:
					value = null;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EVTypeWeaponType>(out *(EVTypeWeaponType*)((UIntPtr)(&eVTypeWeaponType)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_0231;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					if (b != 6)
					{
					}
					goto IL_0231;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0684;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 2;
					}
					else
					{
						num = 41;
					}
					break;
				case 39:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_071a;
				case 48:
					if (value != null)
					{
						goto IL_01b9;
					}
					goto IL_05f4;
				case 25:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					eVTypeWeaponType = value.weaponType;
					fP2 = value._length;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EVTypeWeaponType>(out *(EVTypeWeaponType*)((UIntPtr)(&eVTypeWeaponType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					goto IL_01b9;
				case 29:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_047b;
				case 15:
					value._length = fP2;
					return;
				case 37:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP2)));
					_ = 6;
					goto IL_0231;
				case 8:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_03ae;
				case 40:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_020c;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0231;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0231;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0231;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0231;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EVTypeWeaponType>(out *(EVTypeWeaponType*)((UIntPtr)(&eVTypeWeaponType)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_0231;
				case 34:
					value._length = fP2;
					return;
				case 28:
					value.weaponType = eVTypeWeaponType;
					goto IL_0600;
				case 0:
					value._uid = uid;
					goto IL_020c;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_WwiseWeaponType)), ((b2)), ((b)));
					return;
				case 36:
					value = new CLIP_WwiseWeaponType();
					num = (MemoryPackSerializer.release ? 24 : 26);
					break;
				case 22:
					value._id = id;
					goto IL_047b;
				case 46:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_034d;
				case 17:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_046f;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 44;
						break;
					}
					goto IL_0231;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0231;
				case 9:
					value._enable = enable;
					goto IL_071a;
				case 18:
					value.weaponType = eVTypeWeaponType;
					goto IL_0584;
				case 23:
					{
						num = ((b <= b2) ? 6 : 10);
						break;
					}
					IL_05f4:
					num = 36;
					break;
					IL_046f:
					num = 46;
					break;
					IL_0684:
					num = 17;
					break;
					IL_00db:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 31);
						break;
					}
					goto IL_0231;
					IL_03ae:
					num = 42;
					break;
					IL_020c:
					num = 32;
					break;
					IL_011e:
					num = 39;
					break;
					IL_047b:
					num = 19;
					break;
					IL_01b9:
					num = 35;
					break;
					IL_071a:
					num = 40;
					break;
					IL_034d:
					num = 8;
					break;
					IL_0600:
					num = 29;
					break;
					IL_0231:
					num = 48;
					break;
					IL_0584:
					num = 37;
					break;
				}
			}
		}
	}
}
