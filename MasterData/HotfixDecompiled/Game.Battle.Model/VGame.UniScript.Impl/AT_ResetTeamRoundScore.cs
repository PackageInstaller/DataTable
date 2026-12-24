namespace VGame.UniScript.Impl
{
	[Name("重置回合对抗数值", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_ResetTeamRoundScore : SimpleTask, IMemoryPackable<AT_ResetTeamRoundScore>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ResetTeamRoundScoreFormatter : MemoryPackFormatter<AT_ResetTeamRoundScore>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ResetTeamRoundScore value)
			{
				AT_ResetTeamRoundScore.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ResetTeamRoundScore value)
			{
				AT_ResetTeamRoundScore.Deserialize(ref reader, ref value);
			}
		}

		static AT_ResetTeamRoundScore()
		{
			AT_ResetTeamRoundScore.RegisterFormatter();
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
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ResetTeamRoundScore[]>())
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ResetTeamRoundScore>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ResetTeamRoundScore>)(new AT_ResetTeamRoundScoreFormatter()));
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ResetTeamRoundScore[]>)(new ArrayFormatter<AT_ResetTeamRoundScore>()));
					return;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ResetTeamRoundScore? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ResetTeamRoundScore? value)
		{
			int num = 8;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			AT_ResetTeamRoundScore aT_ResetTeamRoundScore = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e5;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 0);
					}
					else
					{
						num = 11;
					}
					break;
				case 15:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0176;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_0095;
				case 23:
					num2 = 1;
					goto IL_0306;
				case 0:
					num2 = 1;
					goto IL_0306;
				case 3:
					isUserDisabled = (byte)(0) != 0;
					goto IL_01a8;
				case 11:
					value = null;
					goto IL_02e5;
				case 9:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e5;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_02e5;
				case 1:
					if ((1) <= b2)
					{
						num = 7;
						break;
					}
					goto IL_02e5;
				case 12:
					num = ((value != null) ? 15 : 4);
					break;
				case 18:
					return;
				case 17:
					b = (byte)num3;
					num = ((b2 == b) ? 12 : 21);
					break;
				case 21:
					num = ((b2 > b) ? 6 : 22);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02a2;
				case 16:
					if ((1) <= b2)
					{
						num = 19;
						break;
					}
					goto IL_02e5;
				case 24:
					value = new AT_ResetTeamRoundScore();
					num = (MemoryPackSerializer.release ? 16 : 1);
					break;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_0095;
				case 22:
					num = ((value == null) ? 3 : 20);
					break;
				case 10:
				{
					AT_ResetTeamRoundScore? obj = value;
					if (obj == null)
					{
						aT_ResetTeamRoundScore = obj;
						num = 18;
					}
					else
					{
						aT_ResetTeamRoundScore = obj;
						num = 5;
					}
					break;
				}
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ResetTeamRoundScore)), ((b)), ((b2)));
					goto IL_02e5;
				case 2:
					if (value != null)
					{
						goto IL_0176;
					}
					goto IL_02a2;
				case 20:
					isUserDisabled = value._isUserDisabled;
					goto IL_01a8;
				case 5:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ResetTeamRoundScore)).OnAfterDeserialize();
						return;
					}
					IL_01a8:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 13);
						break;
					}
					goto IL_0095;
					IL_02e5:
					num = 10;
					break;
					IL_02a2:
					num = 24;
					break;
					IL_0306:
					num3 = num2;
					num = 17;
					break;
					IL_0095:
					num = 2;
					break;
					IL_0176:
					num = 9;
					break;
				}
			}
		}
	}
}
