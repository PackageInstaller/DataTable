namespace VGame.UniScript.Impl
{
	[Name("按键模板检测", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckVKeyTemplate : ConditionTask, IMemoryPackable<CT_CheckVKeyTemplate>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckVKeyTemplateFormatter : MemoryPackFormatter<CT_CheckVKeyTemplate>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckVKeyTemplate value)
			{
				CT_CheckVKeyTemplate.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckVKeyTemplate value)
			{
				CT_CheckVKeyTemplate.Deserialize(ref reader, ref value);
			}
		}

		[Name("模板ID", 0)]
		[fsSerializeAs("tid")]
		[MemoryPackOrder(0)]
		public int templateID;

		protected override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_005c;
				IL_005c:
				num = 1;
				goto IL_0008;
				IL_0008:
				CVKeyTemplate cVKeyTemplate = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((templateID));
						num = ((cVKeyTemplate != null) ? 3 : 0);
						continue;
					case 0:
						return templateID.ToString();
					case 3:
						return ((CVKeyTemplate)(cVKeyTemplate)).Name;
					}
					break;
				}
				TraceRt.E0((490325995));
				goto IL_005c;
			}
		}

		static CT_CheckVKeyTemplate()
		{
			CT_CheckVKeyTemplate.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2053_default;
			__obf_state_2053_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckVKeyTemplate>())
				{
					goto __obf_state_2053_0;
				}
				goto IL_0026;
			__obf_state_2053_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckVKeyTemplate>)(new CT_CheckVKeyTemplateFormatter()));
				goto IL_0026;
			__obf_state_2053_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckVKeyTemplate[]>())
				{
					goto __obf_state_2053_2;
				}
				return;
			__obf_state_2053_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckVKeyTemplate[]>)(new ArrayFormatter<CT_CheckVKeyTemplate>()));
					return;
				}
			IL_0026:
				goto __obf_state_2053_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckVKeyTemplate? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.templateID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckVKeyTemplate? value)
		{
			int num = 15;
			bool isUserDisabled = default;
			byte b2 = default;
			bool invert = default;
			CT_CheckVKeyTemplate cT_CheckVKeyTemplate = default;
			byte b = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_019e;
				case 30:
					value.Invert = invert;
					goto IL_033e;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						break;
					}
					goto IL_019e;
				case 23:
				{
					CT_CheckVKeyTemplate? obj = value;
					if (obj == null)
					{
						cT_CheckVKeyTemplate = obj;
						num = 21;
					}
					else
					{
						cT_CheckVKeyTemplate = obj;
						num = 8;
					}
					break;
				}
				case 25:
					value = new CT_CheckVKeyTemplate();
					num = ((!MemoryPackSerializer.release) ? 32 : 28);
					break;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_0192;
				case 14:
					value.Invert = invert;
					goto IL_04f5;
				case 4:
					if (3 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0401;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckVKeyTemplate)), ((b)), ((b2)));
					goto IL_0401;
				case 9:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num3 = value.templateID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_04e9;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 24;
						break;
					}
					goto IL_019e;
				case 18:
					num = ((b2 <= b) ? 20 : 31);
					break;
				case 26:
					value = null;
					goto IL_0401;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 3;
					goto IL_019e;
				case 12:
					value.templateID = num3;
					goto IL_0401;
				case 33:
					value.templateID = num3;
					goto IL_0401;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 3;
						break;
					}
					goto IL_019e;
				case 5:
					num = ((value != null) ? 9 : 7);
					break;
				case 16:
					if (2 <= b2)
					{
						num = 30;
						break;
					}
					goto IL_033e;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 3)
					{
					}
					goto IL_019e;
				case 21:
					return;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_03c4;
				case 13:
					if (value == null)
					{
						goto IL_0356;
					}
					goto IL_04e9;
				case 0:
					if (2 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_04f5;
				case 1:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.templateID = num3;
					goto IL_0401;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out invert, out num3);
					goto IL_0356;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 29;
						break;
					}
					goto IL_0192;
				case 19:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num3 = value.templateID;
					goto IL_03dc;
				case 6:
					if (3 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_0401;
				case 20:
					num = ((value == null) ? 10 : 19);
					break;
				case 10:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = 0;
					goto IL_03dc;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 26;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 17;
					break;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 11;
						break;
					}
					goto IL_03c4;
				case 17:
					b = (byte)num2;
					num = ((b2 != b) ? 18 : 5);
					break;
				case 8:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckVKeyTemplate)).OnAfterDeserialize();
						return;
					}
					IL_033e:
					num = 4;
					break;
					IL_04e9:
					num = 1;
					break;
					IL_03dc:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 22);
						break;
					}
					goto IL_019e;
					IL_0401:
					num = 23;
					break;
					IL_04f5:
					num = 6;
					break;
					IL_0356:
					num = 25;
					break;
					IL_03c4:
					num = 0;
					break;
					IL_0192:
					num = 16;
					break;
					IL_019e:
					num = 13;
					break;
				}
			}
		}
	}
}
