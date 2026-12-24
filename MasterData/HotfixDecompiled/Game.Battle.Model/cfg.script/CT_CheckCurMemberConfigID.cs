namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("判断当前角色", 0)]
	public class CT_CheckCurMemberConfigID : CConditionTask, IMemoryPackable<CT_CheckCurMemberConfigID>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckCurMemberConfigIDFormatter : MemoryPackFormatter<CT_CheckCurMemberConfigID>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCurMemberConfigID value)
			{
				CT_CheckCurMemberConfigID.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckCurMemberConfigID value)
			{
				cfg.script.CT_CheckCurMemberConfigID.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[LubanName("configID")]
		[MemoryPackOrder(0)]
		public int ConfigID;

		public const int __ID__ = 891649818;

		[MemoryPackConstructor]
		public CT_CheckCurMemberConfigID()
		{
		}

		public CT_CheckCurMemberConfigID(ByteBuf _buf)
			: base(_buf)
		{
			ConfigID = ((ByteBuf)(_buf)).ReadInt();
		}

		public static CT_CheckCurMemberConfigID DeserializeCT_CheckCurMemberConfigID(ByteBuf _buf)
		{
			return new CT_CheckCurMemberConfigID(_buf);
		}

		public override int GetTypeId()
		{
			return 891649818;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Invert:";
			array[1] = Invert.ToString();
			array[2] = ",ConfigID:";
			array[3] = ConfigID.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckCurMemberConfigID()
		{
			cfg.script.CT_CheckCurMemberConfigID.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCurMemberConfigID[]>())
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCurMemberConfigID[]>)(new ArrayFormatter<CT_CheckCurMemberConfigID>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckCurMemberConfigID>())
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckCurMemberConfigID>)(new CT_CheckCurMemberConfigIDFormatter()));
					break;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckCurMemberConfigID? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.ConfigID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckCurMemberConfigID? value)
		{
			int num = 3;
			int configID = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool invert = default;
			CT_CheckCurMemberConfigID cT_CheckCurMemberConfigID = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out configID);
					if (b != 3)
					{
					}
					goto IL_00d8;
				case 32:
					b2 = (byte)num2;
					num = ((b != b2) ? 20 : 8);
					break;
				case 12:
					return;
				case 30:
					num = ((value == null) ? 14 : 18);
					break;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_0322;
				case 10:
					value.Invert = invert;
					goto IL_033a;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_00d8;
				case 4:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					configID = value.ConfigID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out configID);
					goto IL_03c6;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out invert, out configID);
					goto IL_04d7;
				case 11:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.ConfigID = configID;
					goto IL_024f;
				case 34:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_036f;
				case 23:
				{
					CT_CheckCurMemberConfigID? obj = value;
					if (obj == null)
					{
						cT_CheckCurMemberConfigID = obj;
						num = 12;
					}
					else
					{
						cT_CheckCurMemberConfigID = obj;
						num = 13;
					}
					break;
				}
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out configID);
					_ = 3;
					goto IL_00d8;
				case 2:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_024f;
				case 20:
					num = ((b > b2) ? 1 : 30);
					break;
				case 33:
					value.Invert = invert;
					goto IL_0236;
				case 16:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_024f;
				case 31:
					value.ConfigID = configID;
					goto IL_024f;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_00d8;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 29;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 32;
					break;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_036f;
				case 14:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					configID = 0;
					goto IL_03b5;
				case 25:
					if (value != null)
					{
						goto IL_03c6;
					}
					goto IL_04d7;
				case 29:
					value = null;
					goto IL_024f;
				case 21:
					value = new CT_CheckCurMemberConfigID();
					num = ((!MemoryPackSerializer.release) ? 34 : 28);
					break;
				case 8:
					num = ((value == null) ? 24 : 4);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_00d8;
				case 9:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_033a;
				case 27:
					value.ConfigID = configID;
					goto IL_024f;
				case 28:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0322;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckCurMemberConfigID)), ((b2)), ((b)));
					goto IL_024f;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_00d8;
				case 6:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0236;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					configID = value.ConfigID;
					goto IL_03b5;
				case 13:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckCurMemberConfigID)).OnAfterDeserialize();
						return;
					}
					IL_0322:
					num = 6;
					break;
					IL_00d8:
					num = 25;
					break;
					IL_03b5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 7);
						break;
					}
					goto IL_00d8;
					IL_036f:
					num = 9;
					break;
					IL_024f:
					num = 23;
					break;
					IL_04d7:
					num = 21;
					break;
					IL_03c6:
					num = 11;
					break;
					IL_0236:
					num = 16;
					break;
					IL_033a:
					num = 2;
					break;
				}
			}
		}
	}
}
