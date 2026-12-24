namespace VGame.UniScript.Impl
{
	[Name("落地", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_Grounded : ConditionTask, IMemoryPackable<CT_Grounded>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_GroundedFormatter : MemoryPackFormatter<CT_Grounded>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_Grounded value)
			{
				CT_Grounded.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_Grounded value)
			{
				CT_Grounded.Deserialize(ref reader, ref value);
			}
		}

		static CT_Grounded()
		{
			CT_Grounded.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<CT_Grounded[]>())
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_Grounded>)(new CT_GroundedFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<CT_Grounded>())
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_Grounded[]>)(new ArrayFormatter<CT_Grounded>()));
					return;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_Grounded? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_Grounded? value)
		{
			int num = 7;
			bool isUserDisabled = default;
			bool invert = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			CT_Grounded cT_Grounded = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_01db;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 20;
						break;
					}
					goto IL_0149;
				case 6:
					num = ((value != null) ? 5 : 13);
					break;
				case 21:
					num = ((value != null) ? 10 : 0);
					break;
				case 2:
					if ((1) <= b2)
					{
						num = 28;
						break;
					}
					goto IL_03b4;
				case 22:
					value = null;
					goto IL_01db;
				case 25:
					return;
				case 17:
					value.Invert = invert;
					goto IL_01db;
				case 24:
					if ((1) <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0250;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_0149;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 22;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 15;
					break;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0250;
				case 11:
					if (2 <= b2)
					{
						num = 19;
						break;
					}
					goto IL_01db;
				case 18:
					if (2 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_01db;
				case 15:
					b = (byte)num2;
					num = ((b2 != b) ? 9 : 6);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_03f0;
				case 9:
					num = ((b2 <= b) ? 21 : 4);
					break;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_0218;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_03b4;
				case 19:
					value.Invert = invert;
					goto IL_01db;
				case 12:
				{
					CT_Grounded? obj = value;
					if (obj == null)
					{
						cT_Grounded = obj;
						num = 25;
					}
					else
					{
						cT_Grounded = obj;
						num = 26;
					}
					break;
				}
				case 27:
					value = new CT_Grounded();
					num = (MemoryPackSerializer.release ? 24 : 2);
					break;
				case 1:
					if (value != null)
					{
						goto IL_0200;
					}
					goto IL_03f0;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 14;
						break;
					}
					goto IL_0149;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
					}
					goto IL_0149;
				case 5:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_0200;
				case 10:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_0218;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_Grounded)), ((b)), ((b2)));
					goto IL_01db;
				case 26:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_Grounded)).OnAfterDeserialize();
						return;
					}
					IL_0200:
					num = 3;
					break;
					IL_03b4:
					num = 11;
					break;
					IL_01db:
					num = 12;
					break;
					IL_0218:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 16);
						break;
					}
					goto IL_0149;
					IL_0149:
					num = 1;
					break;
					IL_0250:
					num = 18;
					break;
					IL_03f0:
					num = 27;
					break;
				}
			}
		}
	}
}
