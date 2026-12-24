namespace VGame.UniScript.Impl
{
	[Name("修改数值", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ModifyNumeric : SimpleTask, IMemoryPackable<AT_ModifyNumeric>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ModifyNumericFormatter : MemoryPackFormatter<AT_ModifyNumeric>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ModifyNumeric value)
			{
				AT_ModifyNumeric.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ModifyNumeric value)
			{
				AT_ModifyNumeric.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("nid")]
		[MemoryPackOrder(0)]
		public cfg.numeric.ENumericId numericId;

		[fsSerializeAs("np")]
		[MemoryPackOrder(1)]
		public cfg.numeric.ENumericPart numericPart = (cfg.numeric.ENumericPart)(1);

		[fsSerializeAs("v")]
		[MemoryPackOrder(2)]
		public FP value;

		[fsSerializeAs("m")]
		[MemoryPackOrder(3)]
		public bool minus;

		[fsSerializeAs("ist")]
		[MemoryPackOrder(4)]
		public bool isTeam;

		[fsSerializeAs("ise")]
		[MemoryPackOrder(5)]
		public bool isEnemy;

		protected override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0024;
				IL_0024:
				num = 3;
				goto IL_0008;
				IL_0008:
				object obj3 = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					object obj4;
					string text2;
					switch (num)
					{
					case 4:
						obj4 = obj3;
						text2 = "-=";
						goto IL_00bb;
					case 2:
						obj4 = obj3;
						text2 = "+=";
						goto IL_00bb;
					case 3:
					{
						string text = ZString.Format((string)("{0}.{1}"), (string)(numericId.ToString()), (string)(numericPart.ToString()));
						if (!minus)
						{
							obj3 = text;
							num = 2;
						}
						else
						{
							obj3 = text;
							num = 4;
						}
						continue;
					}
					case 1:
						{
							return ZString.Concat((string)(obj), (string)(obj2), (value));
						}
						IL_00bb:
						obj2 = text2;
						obj = obj4;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((345920079));
				goto IL_0024;
			}
		}

		static AT_ModifyNumeric()
		{
			AT_ModifyNumeric.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2283_default;
			__obf_state_2283_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericId>)(new UnmanagedFormatter<cfg.numeric.ENumericId>()));
				goto IL_0041;
			__obf_state_2283_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericId>())
				{
					goto __obf_state_2283_6;
				}
				goto IL_0041;
			__obf_state_2283_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ModifyNumeric[]>)(new ArrayFormatter<AT_ModifyNumeric>()));
				goto IL_00b0;
			__obf_state_2283_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ModifyNumeric>)(new AT_ModifyNumericFormatter()));
				goto IL_0039;
			__obf_state_2283_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ModifyNumeric[]>())
				{
					goto __obf_state_2283_2;
				}
				goto IL_00b0;
			__obf_state_2283_0:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.numeric.ENumericPart>())
				{
					goto __obf_state_2283_3;
				}
				return;
			__obf_state_2283_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.numeric.ENumericPart>)(new UnmanagedFormatter<cfg.numeric.ENumericPart>()));
				return;
			__obf_state_2283_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ModifyNumeric>())
					{
						goto __obf_state_2283_5;
					}
					goto IL_0039;
				}
			IL_0041:
				goto __obf_state_2283_0;
			IL_0039:
				goto __obf_state_2283_1;
			IL_00b0:
				goto __obf_state_2283_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ModifyNumeric? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.numericId, in value.numericPart, in value.value, in value.minus, in value.isTeam, in value.isEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ModifyNumeric? value)
		{
			int num = 48;
			cfg.numeric.ENumericId eNumericId = default;
			bool isUserDisabled = default;
			cfg.numeric.ENumericPart eNumericPart = default;
			FP fP = default;
			bool flag2 = default;
			bool flag = default;
			bool flag3 = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			AT_ModifyNumeric aT_ModifyNumeric = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					return;
				case 24:
					value.numericId = eNumericId;
					goto IL_0531;
				case 26:
					value._isUserDisabled = isUserDisabled;
					value.numericId = eNumericId;
					value.numericPart = eNumericPart;
					value.value = fP;
					value.minus = flag2;
					value.isTeam = flag;
					value.isEnemy = flag3;
					goto IL_0267;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 15;
						break;
					}
					goto IL_05e8;
				case 18:
					num = ((value == null) ? 17 : 27);
					break;
				case 30:
					value._isUserDisabled = isUserDisabled;
					goto IL_08d6;
				case 33:
					value.isTeam = flag;
					goto IL_053d;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_05e8;
				case 35:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0394;
				case 19:
					value = new AT_ModifyNumeric();
					num = ((!MemoryPackSerializer.release) ? 38 : 55);
					break;
				case 11:
					num = ((b > b2) ? 47 : 18);
					break;
				case 29:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_053d;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_010b;
				case 23:
					value.isEnemy = flag3;
					goto IL_0267;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.numeric.ENumericId, cfg.numeric.ENumericPart, FP, bool, bool, bool>(out isUserDisabled, out eNumericId, out eNumericPart, out fP, out flag2, out flag, out flag3);
					goto IL_0835;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_05e8;
				case 31:
					value.numericId = eNumericId;
					goto IL_0632;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_05e8;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 41;
					}
					else
					{
						num = 6;
					}
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_05e8;
				case 16:
					value.isTeam = flag;
					goto IL_0559;
				case 32:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_069b;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					_ = 7;
					goto IL_05e8;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_05e8;
				case 56:
					value.value = fP;
					goto IL_084d;
				case 57:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0267;
				case 0:
					value.numericPart = eNumericPart;
					goto IL_0587;
				case 41:
					b2 = (byte)num2;
					num = ((b == b2) ? 13 : 11);
					break;
				case 58:
					isUserDisabled = value._isUserDisabled;
					eNumericId = value.numericId;
					eNumericPart = value.numericPart;
					fP = value.value;
					flag2 = value.minus;
					flag = value.isTeam;
					flag3 = value.isEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericPart>(out eNumericPart);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					goto IL_0388;
				case 13:
					num = ((value != null) ? 58 : 54);
					break;
				case 1:
					value.value = fP;
					goto IL_069b;
				case 51:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0632;
				case 38:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_08d6;
				case 44:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0559;
				case 55:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_010b;
				case 40:
					value.isEnemy = flag3;
					goto IL_0267;
				case 9:
					value.numericPart = eNumericPart;
					goto IL_05a0;
				case 2:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0531;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericPart>(out eNumericPart);
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_05e8;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ModifyNumeric)), ((b2)), ((b)));
					goto IL_0267;
				case 42:
					if (value != null)
					{
						goto IL_0388;
					}
					goto IL_0835;
				case 34:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_07fb;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_05e8;
				case 20:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_084d;
				case 7:
				{
					AT_ModifyNumeric? obj = value;
					if (obj == null)
					{
						aT_ModifyNumeric = obj;
						num = 43;
					}
					else
					{
						aT_ModifyNumeric = obj;
						num = 5;
					}
					break;
				}
				case 27:
					isUserDisabled = value._isUserDisabled;
					eNumericId = value.numericId;
					eNumericPart = value.numericPart;
					fP = value.value;
					flag2 = value.minus;
					flag = value.isTeam;
					flag3 = value.isEnemy;
					goto IL_02be;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 7)
					{
					}
					goto IL_05e8;
				case 53:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0587;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_05e8;
				case 12:
					value.minus = flag2;
					goto IL_0394;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericPart>(out eNumericPart);
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_05e8;
				case 37:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0267;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.numeric.ENumericId>(out eNumericId);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_05e8;
				case 6:
					value = null;
					goto IL_0267;
				case 17:
					isUserDisabled = (byte)(0) != 0;
					eNumericId = (cfg.numeric.ENumericId)(0);
					eNumericPart = (cfg.numeric.ENumericPart)(0);
					fP = default;
					flag2 = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_02be;
				case 45:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_05a0;
				case 52:
					value.minus = flag2;
					goto IL_07fb;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_05e8;
				case 5:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ModifyNumeric)).OnAfterDeserialize();
						return;
					}
					IL_05e8:
					num = 42;
					break;
					IL_0394:
					num = 44;
					break;
					IL_053d:
					num = 37;
					break;
					IL_02be:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 10 : 14);
						break;
					}
					goto IL_05e8;
					IL_0632:
					num = 45;
					break;
					IL_08d6:
					num = 51;
					break;
					IL_07fb:
					num = 29;
					break;
					IL_0835:
					num = 19;
					break;
					IL_05a0:
					num = 20;
					break;
					IL_010b:
					num = 2;
					break;
					IL_0267:
					num = 7;
					break;
					IL_0388:
					num = 26;
					break;
					IL_0587:
					num = 32;
					break;
					IL_084d:
					num = 34;
					break;
					IL_0531:
					num = 53;
					break;
					IL_069b:
					num = 35;
					break;
					IL_0559:
					num = 57;
					break;
				}
			}
		}
	}
}
