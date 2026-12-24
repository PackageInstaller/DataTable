namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("缓存播放特效", 0)]
	public class AT_BattlePointVfx : CActionTask, IMemoryPackable<AT_BattlePointVfx>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_BattlePointVfxFormatter : MemoryPackFormatter<AT_BattlePointVfx>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattlePointVfx value)
			{
				AT_BattlePointVfx.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_BattlePointVfx value)
			{
				cfg.script.AT_BattlePointVfx.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("vfx")]
		[LubanName("vfxPath")]
		[MemoryPackOrder(0)]
		public string VfxPath;

		public const int __ID__ = -429905863;

		[MemoryPackConstructor]
		public AT_BattlePointVfx()
		{
		}

		public AT_BattlePointVfx(ByteBuf _buf)
			: base(_buf)
		{
			VfxPath = ((ByteBuf)(_buf)).ReadString();
		}

		public static AT_BattlePointVfx DeserializeAT_BattlePointVfx(ByteBuf _buf)
		{
			return new AT_BattlePointVfx(_buf);
		}

		public override int GetTypeId()
		{
			return -429905863;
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
			return "{ VfxPath:" + VfxPath + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_BattlePointVfx()
		{
			cfg.script.AT_BattlePointVfx.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1992_default;
			__obf_state_1992_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_BattlePointVfx[]>)(new ArrayFormatter<AT_BattlePointVfx>()));
				return;
			__obf_state_1992_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_BattlePointVfx[]>())
				{
					goto __obf_state_1992_3;
				}
				return;
			__obf_state_1992_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_BattlePointVfx>)(new AT_BattlePointVfxFormatter()));
				goto IL_0064;
			__obf_state_1992_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_BattlePointVfx>())
					{
						goto __obf_state_1992_1;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_1992_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_BattlePointVfx? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.VfxPath);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_BattlePointVfx? value)
		{
			int num = 9;
			bool isUserDisabled = default;
			byte b = default;
			int num2 = default;
			string vfxPath = default;
			byte b2 = default;
			AT_BattlePointVfx aT_BattlePointVfx = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_01e3;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					vfxPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0331;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 25;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 20;
					break;
				case 5:
					isUserDisabled = value._isUserDisabled;
					vfxPath = value.VfxPath;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					vfxPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_01f1;
				case 15:
					vfxPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
					}
					goto IL_01e3;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					vfxPath = null;
					goto IL_0163;
				case 27:
					value._isUserDisabled = isUserDisabled;
					goto IL_0361;
				case 25:
					value = null;
					goto IL_03a9;
				case 21:
					vfxPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 2;
					goto IL_01e3;
				case 19:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_039d;
				case 11:
					num = ((b > b2) ? 22 : 12);
					break;
				case 13:
					value._isUserDisabled = isUserDisabled;
					value.VfxPath = vfxPath;
					goto IL_03a9;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_01e3;
				case 4:
					num = ((value != null) ? 5 : 2);
					break;
				case 8:
					return;
				case 23:
					value.VfxPath = vfxPath;
					goto IL_03a9;
				case 28:
				{
					AT_BattlePointVfx? obj = value;
					if (obj == null)
					{
						aT_BattlePointVfx = obj;
						num = 8;
					}
					else
					{
						aT_BattlePointVfx = obj;
						num = 1;
					}
					break;
				}
				case 16:
					isUserDisabled = value._isUserDisabled;
					vfxPath = value.VfxPath;
					goto IL_0163;
				case 26:
					if (value != null)
					{
						goto IL_01f1;
					}
					goto IL_0331;
				case 3:
					value = new AT_BattlePointVfx();
					num = ((!MemoryPackSerializer.release) ? 19 : 18);
					break;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_BattlePointVfx)), ((b2)), ((b)));
					goto IL_03a9;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0361;
				case 20:
					b2 = (byte)num2;
					num = ((b != b2) ? 11 : 4);
					break;
				case 6:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_03a9;
				case 24:
					value.VfxPath = vfxPath;
					goto IL_03a9;
				case 12:
					num = ((value != null) ? 16 : 0);
					break;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_039d;
				case 10:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_03a9;
				case 1:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_BattlePointVfx)).OnAfterDeserialize();
						return;
					}
					IL_0331:
					num = 3;
					break;
					IL_039d:
					num = 6;
					break;
					IL_03a9:
					num = 28;
					break;
					IL_0361:
					num = 10;
					break;
					IL_0163:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 14);
						break;
					}
					goto IL_01e3;
					IL_01e3:
					num = 26;
					break;
					IL_01f1:
					num = 13;
					break;
				}
			}
		}
	}
}
