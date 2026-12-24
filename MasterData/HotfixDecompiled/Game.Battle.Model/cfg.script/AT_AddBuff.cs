namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("添加Buff", 0)]
	public class AT_AddBuff : CActionTask, IMemoryPackable<AT_AddBuff>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_AddBuffFormatter : MemoryPackFormatter<AT_AddBuff>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddBuff value)
			{
				AT_AddBuff.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AddBuff value)
			{
				cfg.script.AT_AddBuff.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("buffId")]
		[LubanName("buffId")]
		[MemoryPackOrder(0)]
		public int BuffId;

		[fsSerializeAs("isTeam")]
		[LubanName("isTeam")]
		[MemoryPackOrder(1)]
		public bool IsTeam;

		public const int __ID__ = 246602091;

		[MemoryPackConstructor]
		public AT_AddBuff()
		{
		}

		public AT_AddBuff(ByteBuf _buf)
			: base(_buf)
		{
			BuffId = ((ByteBuf)(_buf)).ReadInt();
			IsTeam = ((ByteBuf)(_buf)).ReadBool();
		}

		public static AT_AddBuff DeserializeAT_AddBuff(ByteBuf _buf)
		{
			return new AT_AddBuff(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-1315866300), (-1088184273));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CActionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CActionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ BuffId:";
			array[1] = BuffId.ToString();
			array[2] = ",IsTeam:";
			array[3] = IsTeam.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_AddBuff()
		{
			cfg.script.AT_AddBuff.RegisterFormatter();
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
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AddBuff[]>())
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AddBuff>)(new AT_AddBuffFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AddBuff>())
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AddBuff[]>)(new ArrayFormatter<AT_AddBuff>()));
					return;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddBuff? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.BuffId, in value.IsTeam);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AddBuff? value)
		{
			int num = 32;
			bool isTeam = default;
			AT_AddBuff aT_AddBuff = default;
			byte b2 = default;
			byte b = default;
			int buffId = default;
			bool isUserDisabled = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 28:
					if (value == null)
					{
						goto IL_01a2;
					}
					goto IL_026b;
				case 27:
					value.IsTeam = isTeam;
					goto IL_023a;
				case 26:
				{
					AT_AddBuff? obj = value;
					if (obj == null)
					{
						aT_AddBuff = obj;
						num = 0;
					}
					else
					{
						aT_AddBuff = obj;
						num = 17;
					}
					break;
				}
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AddBuff)), ((b2)), ((b)));
					goto IL_023a;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					_ = 3;
					goto IL_016b;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					if (b != 3)
					{
					}
					goto IL_016b;
				case 3:
					value.BuffId = buffId;
					goto IL_0369;
				case 19:
					value = new AT_AddBuff();
					num = (MemoryPackSerializer.release ? 33 : 21);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_016b;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_01e1;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out buffId);
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_016b;
				case 9:
					num = ((value != null) ? 10 : 23);
					break;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0326;
				case 24:
					num = ((b <= b2) ? 9 : 2);
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out buffId);
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_016b;
				case 25:
					value._isUserDisabled = isUserDisabled;
					value.BuffId = buffId;
					value.IsTeam = isTeam;
					goto IL_023a;
				case 33:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_01e1;
				case 21:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0326;
				case 4:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0485;
				case 30:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_023a;
				case 10:
					isUserDisabled = value._isUserDisabled;
					buffId = value.BuffId;
					isTeam = value.IsTeam;
					goto IL_0223;
				case 15:
					isUserDisabled = value._isUserDisabled;
					buffId = value.BuffId;
					isTeam = value.IsTeam;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out buffId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeam);
					goto IL_026b;
				case 1:
					value.BuffId = buffId;
					goto IL_0485;
				case 29:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_023a;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 13;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 31;
					break;
				case 31:
					b2 = (byte)num2;
					num = ((b != b2) ? 24 : 6);
					break;
				case 7:
					value.IsTeam = isTeam;
					goto IL_023a;
				case 13:
					value = null;
					goto IL_023a;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_016b;
				case 6:
					num = ((value == null) ? 5 : 15);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool>(out isUserDisabled, out buffId, out isTeam);
					goto IL_01a2;
				case 34:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0369;
				case 23:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					buffId = 0;
					isTeam = (byte)(0) != 0;
					goto IL_0223;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AddBuff)).OnAfterDeserialize();
						return;
					}
					IL_016b:
					num = 28;
					break;
					IL_0326:
					num = 4;
					break;
					IL_026b:
					num = 25;
					break;
					IL_01e1:
					num = 34;
					break;
					IL_01a2:
					num = 19;
					break;
					IL_0223:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 22);
						break;
					}
					goto IL_016b;
					IL_023a:
					num = 26;
					break;
					IL_0485:
					num = 30;
					break;
					IL_0369:
					num = 29;
					break;
				}
			}
		}
	}
}
