namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测傀儡是否显示", 0)]
	public class CT_CheckPuppetShowState : CConditionTask, IMemoryPackable<CT_CheckPuppetShowState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckPuppetShowStateFormatter : MemoryPackFormatter<CT_CheckPuppetShowState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckPuppetShowState value)
			{
				CT_CheckPuppetShowState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckPuppetShowState value)
			{
				cfg.script.CT_CheckPuppetShowState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("k")]
		[LubanName("key")]
		[MemoryPackOrder(0)]
		public string Key;

		[fsSerializeAs("s")]
		[LubanName("bShow")]
		[MemoryPackOrder(1)]
		public bool BShow;

		public const int __ID__ = -297443165;

		[MemoryPackConstructor]
		public CT_CheckPuppetShowState()
		{
		}

		public CT_CheckPuppetShowState(ByteBuf _buf)
			: base(_buf)
		{
			Key = ((ByteBuf)(_buf)).ReadString();
			BShow = ((ByteBuf)(_buf)).ReadBool();
		}

		public static CT_CheckPuppetShowState DeserializeCT_CheckPuppetShowState(ByteBuf _buf)
		{
			return new CT_CheckPuppetShowState(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1778199204), (1480756039));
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
			string[] array = new string[7];
			array[0] = "{ Invert:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",Key:";
			array[3] = Key;
			array[4] = ",BShow:";
			array[5] = BShow.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckPuppetShowState()
		{
			cfg.script.CT_CheckPuppetShowState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2017_default;
			__obf_state_2017_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckPuppetShowState[]>)(new ArrayFormatter<CT_CheckPuppetShowState>()));
				return;
			__obf_state_2017_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckPuppetShowState>)(new CT_CheckPuppetShowStateFormatter()));
				goto IL_0064;
			__obf_state_2017_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckPuppetShowState>())
				{
					goto __obf_state_2017_3;
				}
				goto IL_0064;
			__obf_state_2017_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckPuppetShowState[]>())
					{
						goto __obf_state_2017_2;
					}
					return;
				}
			IL_0064:
				goto __obf_state_2017_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckPuppetShowState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteString(value.Key);
			writer.WriteUnmanaged(in value.BShow);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckPuppetShowState? value)
		{
			int num = 1;
			bool invert = default;
			byte b2 = default;
			bool isUserDisabled = default;
			byte b = default;
			int num3 = default;
			bool bShow = default;
			string key = default;
			CT_CheckPuppetShowState cT_CheckPuppetShowState = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 42:
					return;
				case 36:
					value.Invert = invert;
					goto IL_00c0;
				case 14:
					value.Invert = invert;
					goto IL_0180;
				case 35:
					num = ((value == null) ? 28 : 41);
					break;
				case 11:
					if (3 <= b2)
					{
						num = 31;
						break;
					}
					goto IL_0219;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 17;
						break;
					}
					goto IL_034a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 2);
					}
					else
					{
						num = 4;
					}
					break;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_034a;
				case 8:
					b = (byte)num3;
					num = ((b2 != b) ? 21 : 27);
					break;
				case 0:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					key = value.Key;
					bShow = value.BShow;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bShow);
					goto IL_0200;
				case 22:
					value._isUserDisabled = isUserDisabled;
					goto IL_04bb;
				case 29:
					value.BShow = bShow;
					goto IL_03cf;
				case 13:
					if (2 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_0180;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_034a;
				case 4:
					value = null;
					goto IL_03cf;
				case 34:
					if (4 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_03cf;
				case 40:
					value.BShow = bShow;
					goto IL_03cf;
				case 17:
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 30;
						break;
					}
					goto IL_034a;
				case 37:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 29;
						break;
					}
					goto IL_03cf;
				case 5:
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 15;
						break;
					}
					goto IL_034a;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bShow);
					if (b2 != 4)
					{
					}
					goto IL_034a;
				case 20:
				{
					CT_CheckPuppetShowState? obj = value;
					if (obj == null)
					{
						cT_CheckPuppetShowState = obj;
						num = 42;
					}
					else
					{
						cT_CheckPuppetShowState = obj;
						num = 39;
					}
					break;
				}
				case 16:
					if (3 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0610;
				case 28:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					key = null;
					bShow = (byte)(0) != 0;
					goto IL_045c;
				case 7:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.Key = key;
					value.BShow = bShow;
					goto IL_03cf;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_04e3;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					key = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bShow);
					goto IL_0596;
				case 21:
					num = ((b2 > b) ? 18 : 35);
					break;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bShow);
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_034a;
				case 6:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 19;
						break;
					}
					goto IL_04e3;
				case 23:
					value.Key = key;
					goto IL_0610;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 5;
						break;
					}
					goto IL_034a;
				case 32:
					if (value != null)
					{
						goto IL_0200;
					}
					goto IL_0596;
				case 10:
					if (2 <= b2)
					{
						num = 36;
						break;
					}
					goto IL_00c0;
				case 33:
					if ((1) <= b2)
					{
						num = 22;
						break;
					}
					goto IL_04bb;
				case 27:
					num = ((value != null) ? 0 : 25);
					break;
				case 2:
					num2 = 4;
					goto IL_0690;
				case 3:
					value = new CT_CheckPuppetShowState();
					num = ((!MemoryPackSerializer.release) ? 33 : 6);
					break;
				case 41:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					key = value.Key;
					bShow = value.BShow;
					goto IL_045c;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckPuppetShowState)), ((b)), ((b2)));
					goto IL_03cf;
				case 24:
					num2 = 4;
					goto IL_0690;
				case 31:
					value.Key = key;
					goto IL_0219;
				case 39:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckPuppetShowState)).OnAfterDeserialize();
						return;
					}
					IL_0690:
					num3 = num2;
					num = 8;
					break;
					IL_03cf:
					num = 20;
					break;
					IL_04bb:
					num = 13;
					break;
					IL_0200:
					num = 7;
					break;
					IL_0596:
					num = 3;
					break;
					IL_04e3:
					num = 10;
					break;
					IL_045c:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 12);
						break;
					}
					goto IL_034a;
					IL_034a:
					num = 32;
					break;
					IL_0610:
					num = 37;
					break;
					IL_0180:
					num = 11;
					break;
					IL_0219:
					num = 34;
					break;
					IL_00c0:
					num = 16;
					break;
				}
			}
		}
	}
}
