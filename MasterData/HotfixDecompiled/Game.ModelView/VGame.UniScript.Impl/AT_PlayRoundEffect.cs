namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("播放Round特效", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_PlayRoundEffect : SimpleTask, IMemoryPackable<AT_PlayRoundEffect>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_PlayRoundEffectFormatter : MemoryPackFormatter<AT_PlayRoundEffect>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayRoundEffect value)
			{
				AT_PlayRoundEffect.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_PlayRoundEffect value)
			{
				AT_PlayRoundEffect.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ignoreCharacter")]
		[MemoryPackOrder(0)]
		public bool ignoreCharacter;

		[fsSerializeAs("effectKey")]
		[MemoryPackOrder(1)]
		public string effectKey;

		[fsSerializeAs("effectFollowTime")]
		[MemoryPackOrder(2)]
		public float effectFollowTime = -300083321;

		[fsSerializeAs("randRot")]
		[MemoryPackOrder(3)]
		public Vector2 randRot = new Vector2(-601172789, -21897952);

		[fsSerializeAs("randScale")]
		[MemoryPackOrder(4)]
		public Vector2 randScale = new Vector2(1671585825, -1889653745);

		[fsSerializeAs("distOffset")]
		[MemoryPackOrder(5)]
		public float distOffset;

		[fsSerializeAs("finalOffset")]
		[MemoryPackOrder(6)]
		public Vector3 finalOffset = Vector3.zero;

		[fsSerializeAs("roundOverride")]
		[MemoryPackOrder(7)]
		public int roundOverride = -1;

		static AT_PlayRoundEffect()
		{
			AT_PlayRoundEffect.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_739_default;
			__obf_state_739_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayRoundEffect>())
				{
					goto __obf_state_739_0;
				}
				goto IL_004a;
			__obf_state_739_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_PlayRoundEffect[]>())
				{
					goto __obf_state_739_1;
				}
				return;
			__obf_state_739_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayRoundEffect>)(new AT_PlayRoundEffectFormatter()));
				goto IL_004a;
			__obf_state_739_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_PlayRoundEffect[]>)(new ArrayFormatter<AT_PlayRoundEffect>()));
					return;
				}
			IL_004a:
				goto __obf_state_739_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_PlayRoundEffect? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.ignoreCharacter);
			writer.WriteString(value.effectKey);
			writer.WriteUnmanaged(in value.effectFollowTime, in value.randRot, in value.randScale, in value.distOffset, in value.finalOffset, in value.roundOverride);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_PlayRoundEffect? value)
		{
			int num = 46;
			byte b = default;
			byte b2 = default;
			int num5 = default;
			bool isUserDisabled = default;
			bool flag = default;
			float num3 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			float num4 = default;
			Vector3 vector3 = default;
			int num2 = default;
			string text = default;
			AT_PlayRoundEffect aT_PlayRoundEffect = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					value = null;
					goto IL_090f;
				case 51:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0173;
				case 65:
					return;
				case 67:
					if (3 <= b)
					{
						num = 64;
						break;
					}
					goto IL_019b;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_09d1;
				case 7:
					b2 = (byte)num5;
					num = ((b == b2) ? 63 : 21);
					break;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_09d1;
				case 31:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					text = null;
					num3 = 1913848805;
					vector = default;
					vector2 = default;
					num4 = 1913848805;
					vector3 = default;
					num2 = 0;
					goto IL_071e;
				case 61:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_01a7;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != 8)
					{
						num = 30;
						break;
					}
					goto IL_09d1;
				case 12:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0986;
				case 3:
					value.effectFollowTime = num3;
					goto IL_0173;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					if (b != 8)
					{
						num = 27;
						break;
					}
					goto IL_09d1;
				case 45:
					if (value != null)
					{
						goto IL_0647;
					}
					goto IL_0903;
				case 66:
					value.finalOffset = vector3;
					goto IL_094c;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector)));
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_09d1;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float, Vector2, Vector2, float, Vector3, int>(out *(float*)((UIntPtr)(&num3)), out *(Vector2*)((UIntPtr)(&vector)), out *(Vector2*)((UIntPtr)(&vector2)), out *(float*)((UIntPtr)(&num4)), out *(Vector3*)((UIntPtr)(&vector3)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0903;
				case 63:
					num = ((value == null) ? 13 : 39);
					break;
				case 11:
					value.randScale = vector2;
					goto IL_0760;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_09d1;
				case 60:
					value = new AT_PlayRoundEffect();
					num = (MemoryPackSerializer.release ? 52 : 4);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 56;
						break;
					}
					goto IL_09d1;
				case 28:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_04ad;
				case 35:
					value.randScale = vector2;
					goto IL_0729;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0167;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_09d1;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
					}
					goto IL_09d1;
				case 21:
					num = ((b > b2) ? 24 : 62);
					break;
				case 34:
					if (5 <= b)
					{
						num = 58;
						break;
					}
					goto IL_05d4;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector2)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_09d1;
				case 8:
					if (8 <= b)
					{
						num = 66;
						break;
					}
					goto IL_094c;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector)));
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_09d1;
				case 29:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0760;
				case 70:
					value._isUserDisabled = isUserDisabled;
					goto IL_028f;
				case 41:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					goto IL_041b;
				case 59:
					if (9 <= b)
					{
						num = 50;
						break;
					}
					goto IL_090f;
				case 55:
					value.distOffset = num4;
					goto IL_041b;
				case 38:
					if (9 <= b)
					{
						num = 37;
						break;
					}
					goto IL_090f;
				case 40:
					value._isUserDisabled = isUserDisabled;
					value.ignoreCharacter = flag;
					value.effectKey = text;
					value.effectFollowTime = num3;
					value.randRot = vector;
					value.randScale = vector2;
					value.distOffset = num4;
					value.finalOffset = vector3;
					value.roundOverride = num2;
					goto IL_090f;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 44;
						break;
					}
					goto IL_09d1;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_09d1;
				case 58:
					value.randRot = vector;
					goto IL_05d4;
				case 52:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 70;
						break;
					}
					goto IL_028f;
				case 39:
					isUserDisabled = value._isUserDisabled;
					flag = value.ignoreCharacter;
					text = value.effectKey;
					num3 = value.effectFollowTime;
					vector = value.randRot;
					vector2 = value.randScale;
					num4 = value.distOffset;
					vector3 = value.finalOffset;
					num2 = value.roundOverride;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector3>(out *(Vector3*)((UIntPtr)(&vector3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0647;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_PlayRoundEffect)), ((b2)), ((b)));
					goto IL_090f;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2>(out *(Vector2*)((UIntPtr)(&vector2)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_09d1;
				case 0:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					goto IL_09a0;
				case 54:
					value.finalOffset = vector3;
					goto IL_09a0;
				case 20:
					value.effectFollowTime = num3;
					goto IL_01a7;
				case 69:
					value.ignoreCharacter = flag;
					goto IL_057b;
				case 64:
					value.effectKey = text;
					goto IL_019b;
				case 32:
					value.distOffset = num4;
					goto IL_02d1;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num3)));
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_09d1;
				case 37:
					value.roundOverride = num2;
					goto IL_090f;
				case 50:
					value.roundOverride = num2;
					goto IL_090f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num5 = (MemoryPackSerializer.release ? 9 : 9);
						num = 7;
					}
					else
					{
						num = 43;
					}
					break;
				case 10:
					value.ignoreCharacter = flag;
					goto IL_08df;
				case 18:
				{
					AT_PlayRoundEffect? obj = value;
					if (obj == null)
					{
						aT_PlayRoundEffect = obj;
						num = 65;
					}
					else
					{
						aT_PlayRoundEffect = obj;
						num = 23;
					}
					break;
				}
				case 53:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_02d1;
				case 4:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0167;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_09d1;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_09d1;
				case 14:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0729;
				case 26:
					if (2 <= b)
					{
						num = 69;
						break;
					}
					goto IL_057b;
				case 42:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_08df;
				case 62:
					num = ((value != null) ? 57 : 31);
					break;
				case 57:
					isUserDisabled = value._isUserDisabled;
					flag = value.ignoreCharacter;
					text = value.effectKey;
					num3 = value.effectFollowTime;
					vector = value.randRot;
					vector2 = value.randScale;
					num4 = value.distOffset;
					vector3 = value.finalOffset;
					num2 = value.roundOverride;
					goto IL_071e;
				case 15:
					value.randRot = vector;
					goto IL_04ad;
				case 19:
					value.effectKey = text;
					goto IL_0986;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 9;
					goto IL_09d1;
				case 23:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_PlayRoundEffect)).OnAfterDeserialize();
						return;
					}
					IL_04ad:
					num = 29;
					break;
					IL_071e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 36 : 68);
						break;
					}
					goto IL_09d1;
					IL_09d1:
					num = 45;
					break;
					IL_0760:
					num = 41;
					break;
					IL_08df:
					num = 12;
					break;
					IL_019b:
					num = 61;
					break;
					IL_02d1:
					num = 8;
					break;
					IL_057b:
					num = 67;
					break;
					IL_09a0:
					num = 59;
					break;
					IL_094c:
					num = 38;
					break;
					IL_0647:
					num = 40;
					break;
					IL_0903:
					num = 60;
					break;
					IL_041b:
					num = 0;
					break;
					IL_028f:
					num = 26;
					break;
					IL_090f:
					num = 18;
					break;
					IL_0986:
					num = 51;
					break;
					IL_05d4:
					num = 14;
					break;
					IL_0173:
					num = 34;
					break;
					IL_01a7:
					num = 28;
					break;
					IL_0167:
					num = 42;
					break;
					IL_0729:
					num = 53;
					break;
				}
			}
		}
	}
}
