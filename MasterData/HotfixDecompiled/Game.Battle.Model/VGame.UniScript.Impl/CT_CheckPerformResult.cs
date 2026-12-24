namespace VGame.UniScript.Impl
{
	[Name("检测表演结果", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckPerformResult : ConditionTask, IMemoryPackable<CT_CheckPerformResult>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckPerformResultFormatter : MemoryPackFormatter<CT_CheckPerformResult>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckPerformResult value)
			{
				CT_CheckPerformResult.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckPerformResult value)
			{
				CT_CheckPerformResult.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[MemoryPackOrder(0)]
		public bool bSucc = (byte)(1) != 0;

		static CT_CheckPerformResult()
		{
			CT_CheckPerformResult.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2045_default;
			__obf_state_2045_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckPerformResult[]>())
				{
					goto __obf_state_2045_3;
				}
				return;
			__obf_state_2045_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckPerformResult[]>)(new ArrayFormatter<CT_CheckPerformResult>()));
				return;
			__obf_state_2045_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckPerformResult>())
				{
					goto __obf_state_2045_2;
				}
				goto IL_0026;
			__obf_state_2045_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckPerformResult>)(new CT_CheckPerformResultFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_2045_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckPerformResult? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.bSucc);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckPerformResult? value)
		{
			int num = 15;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			bool isUserDisabled = default;
			bool flag = default;
			bool invert = default;
			CT_CheckPerformResult cT_CheckPerformResult = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					b2 = (byte)num2;
					num = ((b == b2) ? 29 : 1);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						break;
					}
					goto IL_0295;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 3;
					goto IL_0295;
				case 30:
					value._isUserDisabled = isUserDisabled;
					goto IL_0147;
				case 21:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_010f;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0295;
				case 1:
					num = ((b > b2) ? 31 : 3);
					break;
				case 12:
					value = null;
					goto IL_010f;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_048f;
				case 3:
					num = ((value == null) ? 32 : 10);
					break;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckPerformResult)), ((b2)), ((b)));
					goto IL_010f;
				case 28:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_0147;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_048f;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0295;
				case 5:
					value.Invert = invert;
					goto IL_0131;
				case 4:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_010f;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
					}
					goto IL_0295;
				case 32:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_0440;
				case 11:
					value.Invert = invert;
					goto IL_0329;
				case 22:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0131;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.bSucc = flag;
					goto IL_010f;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out isUserDisabled, out invert, out flag);
					goto IL_02a1;
				case 18:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.bSucc;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_049b;
				case 25:
					value = new CT_CheckPerformResult();
					num = ((!MemoryPackSerializer.release) ? 14 : 28);
					break;
				case 26:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0329;
				case 33:
					return;
				case 10:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.bSucc;
					goto IL_0440;
				case 6:
					value.bSucc = flag;
					goto IL_010f;
				case 0:
					if (value == null)
					{
						goto IL_02a1;
					}
					goto IL_049b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 12;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 13;
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0295;
				case 9:
				{
					CT_CheckPerformResult? obj = value;
					if (obj == null)
					{
						cT_CheckPerformResult = obj;
						num = 33;
					}
					else
					{
						cT_CheckPerformResult = obj;
						num = 8;
					}
					break;
				}
				case 29:
					num = ((value != null) ? 18 : 23);
					break;
				case 24:
					value.bSucc = flag;
					goto IL_010f;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckPerformResult)).OnAfterDeserialize();
						return;
					}
					IL_0295:
					num = 0;
					break;
					IL_010f:
					num = 9;
					break;
					IL_0147:
					num = 22;
					break;
					IL_048f:
					num = 26;
					break;
					IL_049b:
					num = 19;
					break;
					IL_02a1:
					num = 25;
					break;
					IL_0329:
					num = 21;
					break;
					IL_0440:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 20);
						break;
					}
					goto IL_0295;
					IL_0131:
					num = 4;
					break;
				}
			}
		}
	}
}
