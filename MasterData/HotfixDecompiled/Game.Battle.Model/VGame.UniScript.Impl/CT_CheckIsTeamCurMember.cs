namespace VGame.UniScript.Impl
{
	[Name("判断是否为队伍当前角色", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ CheckIsTeamCurMember")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckIsTeamCurMember : ConditionTask, IMemoryPackable<CT_CheckIsTeamCurMember>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckIsTeamCurMemberFormatter : MemoryPackFormatter<CT_CheckIsTeamCurMember>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckIsTeamCurMember value)
			{
				CT_CheckIsTeamCurMember.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckIsTeamCurMember value)
			{
				CT_CheckIsTeamCurMember.Deserialize(ref reader, ref value);
			}
		}

		public TeamEntity team;

		protected override string info => "IsTeamCurMember";

		static CT_CheckIsTeamCurMember()
		{
			CT_CheckIsTeamCurMember.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2044_default;
			__obf_state_2044_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckIsTeamCurMember>)(new CT_CheckIsTeamCurMemberFormatter()));
				goto IL_0037;
			__obf_state_2044_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckIsTeamCurMember[]>)(new ArrayFormatter<CT_CheckIsTeamCurMember>()));
				return;
			__obf_state_2044_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckIsTeamCurMember>())
				{
					goto __obf_state_2044_0;
				}
				goto IL_0037;
			__obf_state_2044_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckIsTeamCurMember[]>())
					{
						goto __obf_state_2044_2;
					}
					return;
				}
			IL_0037:
				goto __obf_state_2044_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckIsTeamCurMember? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckIsTeamCurMember? value)
		{
			int num = 18;
			bool isUserDisabled = default;
			bool invert = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckIsTeamCurMember cT_CheckIsTeamCurMember = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					goto IL_0185;
				case 14:
					return;
				case 17:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					goto IL_009c;
				case 23:
					value = new CT_CheckIsTeamCurMember();
					num = (MemoryPackSerializer.release ? 22 : 21);
					break;
				case 26:
					value._isUserDisabled = isUserDisabled;
					goto IL_0402;
				case 16:
					num = ((value != null) ? 19 : 17);
					break;
				case 0:
					num = ((value != null) ? 10 : 15);
					break;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
					}
					goto IL_0212;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0212;
				case 21:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0402;
				case 22:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_03f6;
				case 19:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					goto IL_009c;
				case 28:
					b2 = (byte)num2;
					num = ((b == b2) ? 0 : 24);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_0212;
				case 9:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0185;
				case 12:
					value.Invert = invert;
					goto IL_0185;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					goto IL_0387;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckIsTeamCurMember)), ((b2)), ((b)));
					goto IL_0185;
				case 2:
					value.Invert = invert;
					goto IL_0185;
				case 13:
				{
					CT_CheckIsTeamCurMember? obj = value;
					if (obj == null)
					{
						cT_CheckIsTeamCurMember = obj;
						num = 14;
					}
					else
					{
						cT_CheckIsTeamCurMember = obj;
						num = 3;
					}
					break;
				}
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					_ = 2;
					goto IL_0212;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 6;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 28;
					break;
				case 25:
					if (value != null)
					{
						goto IL_02af;
					}
					goto IL_0387;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_03f6;
				case 6:
					value = null;
					goto IL_0185;
				case 24:
					num = ((b > b2) ? 8 : 16);
					break;
				case 7:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0185;
				case 10:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					goto IL_02af;
				case 3:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckIsTeamCurMember)).OnAfterDeserialize();
						return;
					}
					IL_0402:
					num = 7;
					break;
					IL_03f6:
					num = 9;
					break;
					IL_02af:
					num = 1;
					break;
					IL_0185:
					num = 13;
					break;
					IL_0387:
					num = 23;
					break;
					IL_009c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 27);
						break;
					}
					goto IL_0212;
					IL_0212:
					num = 25;
					break;
				}
			}
		}
	}
}
