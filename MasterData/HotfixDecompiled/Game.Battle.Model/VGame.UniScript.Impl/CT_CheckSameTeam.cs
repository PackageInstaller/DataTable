namespace VGame.UniScript.Impl
{
	[Name("判断相同队伍", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckSameTeam : ConditionTask, IMemoryPackable<CT_CheckSameTeam>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckSameTeamFormatter : MemoryPackFormatter<CT_CheckSameTeam>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckSameTeam value)
			{
				CT_CheckSameTeam.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckSameTeam value)
			{
				CT_CheckSameTeam.Deserialize(ref reader, ref value);
			}
		}

		public Entity self;

		public Entity other;

		static CT_CheckSameTeam()
		{
			CT_CheckSameTeam.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2047_default;
			__obf_state_2047_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckSameTeam[]>())
				{
					goto __obf_state_2047_2;
				}
				return;
			__obf_state_2047_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckSameTeam[]>)(new ArrayFormatter<CT_CheckSameTeam>()));
				return;
			__obf_state_2047_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckSameTeam>)(new CT_CheckSameTeamFormatter()));
				goto IL_001e;
			__obf_state_2047_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckSameTeam>())
					{
						goto __obf_state_2047_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_2047_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckSameTeam? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckSameTeam? value)
		{
			int num = 28;
			byte b = default;
			bool invert = default;
			bool isUserDisabled = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckSameTeam cT_CheckSameTeam = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_018f;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_0200;
				case 9:
					num = ((value != null) ? 11 : 25);
					break;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0093;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0200;
				case 19:
					b2 = (byte)num2;
					num = ((b != b2) ? 7 : 4);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_0200;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_03c1;
				case 7:
					num = ((b > b2) ? 27 : 9);
					break;
				case 23:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_018f;
				case 17:
					return;
				case 15:
					value.Invert = invert;
					goto IL_018f;
				case 24:
				{
					CT_CheckSameTeam? obj = value;
					if (obj == null)
					{
						cT_CheckSameTeam = obj;
						num = 17;
					}
					else
					{
						cT_CheckSameTeam = obj;
						num = 13;
					}
					break;
				}
				case 14:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0093;
				case 25:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_0224;
				case 26:
					value = null;
					goto IL_018f;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_0200;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_03a9;
				case 8:
					if (value != null)
					{
						goto IL_0183;
					}
					goto IL_03c1;
				case 11:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0224;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 26;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 19;
					break;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckSameTeam)), ((b2)), ((b)));
					goto IL_018f;
				case 5:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_0183;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_018f;
				case 2:
					value.Invert = invert;
					goto IL_018f;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_03a9;
				case 3:
					value = new CT_CheckSameTeam();
					num = (MemoryPackSerializer.release ? 1 : 14);
					break;
				case 4:
					num = ((value == null) ? 12 : 5);
					break;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckSameTeam)).OnAfterDeserialize();
						return;
					}
					IL_0200:
					num = 8;
					break;
					IL_0093:
					num = 21;
					break;
					IL_03c1:
					num = 3;
					break;
					IL_0183:
					num = 6;
					break;
					IL_03a9:
					num = 23;
					break;
					IL_0224:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 0);
						break;
					}
					goto IL_0200;
					IL_018f:
					num = 24;
					break;
				}
			}
		}
	}
}
