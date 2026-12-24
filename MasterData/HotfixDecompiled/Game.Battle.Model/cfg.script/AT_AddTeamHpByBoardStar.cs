namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("按芯盒总星增加队伍同接", 0)]
	public class AT_AddTeamHpByBoardStar : CActionTask, IMemoryPackable<AT_AddTeamHpByBoardStar>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_AddTeamHpByBoardStarFormatter : MemoryPackFormatter<AT_AddTeamHpByBoardStar>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddTeamHpByBoardStar value)
			{
				AT_AddTeamHpByBoardStar.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_AddTeamHpByBoardStar value)
			{
				cfg.script.AT_AddTeamHpByBoardStar.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[LubanName("teamHpPerStar")]
		[MemoryPackOrder(0)]
		public int TeamHpPerStar;

		[fsSerializeAs("iv")]
		[LubanName("starInterval")]
		[MemoryPackOrder(1)]
		public int StarInterval;

		[fsSerializeAs("ss")]
		[LubanName("startStar")]
		[MemoryPackOrder(2)]
		public int StartStar;

		public const int __ID__ = -1397253084;

		[MemoryPackConstructor]
		public AT_AddTeamHpByBoardStar()
		{
		}

		public AT_AddTeamHpByBoardStar(ByteBuf _buf)
			: base(_buf)
		{
			TeamHpPerStar = ((ByteBuf)(_buf)).ReadInt();
			StarInterval = ((ByteBuf)(_buf)).ReadInt();
			StartStar = ((ByteBuf)(_buf)).ReadInt();
		}

		public static AT_AddTeamHpByBoardStar DeserializeAT_AddTeamHpByBoardStar(ByteBuf _buf)
		{
			return new AT_AddTeamHpByBoardStar(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1895723367), (-599134909));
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
			string[] array = new string[7];
			array[0] = "{ TeamHpPerStar:";
			array[1] = TeamHpPerStar.ToString();
			array[2] = ",StarInterval:";
			array[3] = StarInterval.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",StartStar:";
			array[5] = StartStar.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_AddTeamHpByBoardStar()
		{
			cfg.script.AT_AddTeamHpByBoardStar.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1990_default;
			__obf_state_1990_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AddTeamHpByBoardStar>)(new AT_AddTeamHpByBoardStarFormatter()));
				goto IL_0045;
			__obf_state_1990_3:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AddTeamHpByBoardStar[]>())
				{
					goto __obf_state_1990_2;
				}
				return;
			__obf_state_1990_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_AddTeamHpByBoardStar[]>)(new ArrayFormatter<AT_AddTeamHpByBoardStar>()));
				return;
			__obf_state_1990_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_AddTeamHpByBoardStar>())
					{
						goto __obf_state_1990_0;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_1990_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_AddTeamHpByBoardStar? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.TeamHpPerStar, in value.StarInterval, in value.StartStar);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_AddTeamHpByBoardStar? value)
		{
			int num = 30;
			int teamHpPerStar = default;
			byte b = default;
			bool isUserDisabled = default;
			int starInterval = default;
			int startStar = default;
			byte b2 = default;
			int num3 = default;
			AT_AddTeamHpByBoardStar aT_AddTeamHpByBoardStar = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamHpPerStar);
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_0673;
				case 9:
					num2 = 4;
					goto IL_067f;
				case 24:
					isUserDisabled = value._isUserDisabled;
					teamHpPerStar = value.TeamHpPerStar;
					starInterval = value.StarInterval;
					startStar = value.StartStar;
					goto IL_0196;
				case 34:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_04a3;
				case 36:
					value = null;
					goto IL_00e8;
				case 25:
					return;
				case 12:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_05a2;
				case 7:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0386;
				case 3:
					isUserDisabled = value._isUserDisabled;
					teamHpPerStar = value.TeamHpPerStar;
					starInterval = value.StarInterval;
					startStar = value.StartStar;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamHpPerStar);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starInterval);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startStar);
					goto IL_0544;
				case 19:
					value = new AT_AddTeamHpByBoardStar();
					num = (MemoryPackSerializer.release ? 6 : 34);
					break;
				case 38:
					value._isUserDisabled = isUserDisabled;
					value.TeamHpPerStar = teamHpPerStar;
					value.StarInterval = starInterval;
					value.StartStar = startStar;
					goto IL_00e8;
				case 11:
					num = ((b <= b2) ? 27 : 21);
					break;
				case 39:
					value.TeamHpPerStar = teamHpPerStar;
					goto IL_0386;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0673;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int, int>(out isUserDisabled, out teamHpPerStar, out starInterval, out startStar);
					goto IL_00dc;
				case 28:
					value.StartStar = startStar;
					goto IL_00e8;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 33 : 9);
					}
					else
					{
						num = 36;
					}
					break;
				case 33:
					num2 = 4;
					goto IL_067f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startStar);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0673;
				case 20:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_04f1;
				case 8:
					b2 = (byte)num3;
					num = ((b != b2) ? 11 : 15);
					break;
				case 37:
					value._isUserDisabled = isUserDisabled;
					goto IL_04a3;
				case 40:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					teamHpPerStar = 0;
					starInterval = 0;
					startStar = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0196;
				case 17:
					value.StartStar = startStar;
					goto IL_00e8;
				case 4:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_00e8;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out teamHpPerStar);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0673;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starInterval);
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0673;
				case 26:
					value.StarInterval = starInterval;
					goto IL_05a2;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_AddTeamHpByBoardStar)), ((b2)), ((b)));
					goto IL_00e8;
				case 14:
					if (value == null)
					{
						goto IL_00dc;
					}
					goto IL_0544;
				case 22:
					value.StarInterval = starInterval;
					goto IL_04f1;
				case 0:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_03a1;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out starInterval);
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_0673;
				case 2:
				{
					AT_AddTeamHpByBoardStar? obj = value;
					if (obj == null)
					{
						aT_AddTeamHpByBoardStar = obj;
						num = 25;
					}
					else
					{
						aT_AddTeamHpByBoardStar = obj;
						num = 1;
					}
					break;
				}
				case 6:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_00f4;
				case 15:
					num = ((value != null) ? 3 : 32);
					break;
				case 13:
					if (4 <= b)
					{
						num = 17;
						break;
					}
					goto IL_00e8;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out startStar);
					_ = 4;
					goto IL_0673;
				case 27:
					num = ((value != null) ? 24 : 40);
					break;
				case 35:
					value._isUserDisabled = isUserDisabled;
					goto IL_00f4;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 42;
						break;
					}
					goto IL_0673;
				case 16:
					value.TeamHpPerStar = teamHpPerStar;
					goto IL_03a1;
				case 1:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_AddTeamHpByBoardStar)).OnAfterDeserialize();
						return;
					}
					IL_04a3:
					num = 0;
					break;
					IL_00f4:
					num = 7;
					break;
					IL_0196:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 29);
						break;
					}
					goto IL_0673;
					IL_067f:
					num3 = num2;
					num = 8;
					break;
					IL_03a1:
					num = 20;
					break;
					IL_0544:
					num = 38;
					break;
					IL_0386:
					num = 12;
					break;
					IL_0673:
					num = 14;
					break;
					IL_04f1:
					num = 13;
					break;
					IL_05a2:
					num = 4;
					break;
					IL_00e8:
					num = 2;
					break;
					IL_00dc:
					num = 19;
					break;
				}
			}
		}
	}
}
