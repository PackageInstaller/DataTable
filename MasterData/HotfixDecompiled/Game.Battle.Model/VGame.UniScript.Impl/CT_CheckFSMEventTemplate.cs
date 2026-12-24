namespace VGame.UniScript.Impl
{
	[Name("状态机事件模板检测", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_CheckFSMEventTemplate : ConditionTask, IMemoryPackable<CT_CheckFSMEventTemplate>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckFSMEventTemplateFormatter : MemoryPackFormatter<CT_CheckFSMEventTemplate>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFSMEventTemplate value)
			{
				CT_CheckFSMEventTemplate.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckFSMEventTemplate value)
			{
				CT_CheckFSMEventTemplate.Deserialize(ref reader, ref value);
			}
		}

		[Name("模板ID", 0)]
		[fsSerializeAs("tid")]
		[MemoryPackOrder(0)]
		public int templateID;

		[NonSerialized]
		public EInputKey hitFSMEvent = (EInputKey)(20000);

		protected override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0034;
				IL_0034:
				num = 2;
				goto IL_0008;
				IL_0008:
				CVKeyTemplate cVKeyTemplate = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return templateID.ToString();
					case 2:
						cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((templateID));
						num = ((cVKeyTemplate == null) ? 3 : 0);
						continue;
					case 0:
						return "事件:" + ((CVKeyTemplate)(cVKeyTemplate)).Name;
					}
					break;
				}
				TraceRt.E0((286038016));
				goto IL_0034;
			}
		}

		static CT_CheckFSMEventTemplate()
		{
			CT_CheckFSMEventTemplate.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2042_default;
			__obf_state_2042_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckFSMEventTemplate[]>())
				{
					goto __obf_state_2042_3;
				}
				return;
			__obf_state_2042_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckFSMEventTemplate>)(new CT_CheckFSMEventTemplateFormatter()));
				goto IL_002c;
			__obf_state_2042_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckFSMEventTemplate>())
				{
					goto __obf_state_2042_2;
				}
				goto IL_002c;
			__obf_state_2042_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckFSMEventTemplate[]>)(new ArrayFormatter<CT_CheckFSMEventTemplate>()));
					return;
				}
			IL_002c:
				goto __obf_state_2042_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckFSMEventTemplate? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckFSMEventTemplate? value)
		{
			int num = 0;
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			int num3 = default;
			byte b2 = default;
			int num2 = default;
			CT_CheckFSMEventTemplate cT_CheckFSMEventTemplate = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_036f;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, int>(out isUserDisabled, out invert, out num3);
					goto IL_0484;
				case 19:
					value = new CT_CheckFSMEventTemplate();
					num = ((!MemoryPackSerializer.release) ? 16 : 33);
					break;
				case 12:
					value.templateID = num3;
					goto IL_0100;
				case 18:
					b2 = (byte)num2;
					num = ((b == b2) ? 3 : 29);
					break;
				case 2:
					value = null;
					goto IL_0100;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckFSMEventTemplate)), ((b2)), ((b)));
					goto IL_0100;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_031f;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 2;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 18;
					break;
				case 20:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.templateID = num3;
					goto IL_0100;
				case 15:
					if (value == null)
					{
						goto IL_0484;
					}
					goto IL_049a;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 3)
					{
					}
					goto IL_031f;
				case 29:
					num = ((b > b2) ? 1 : 9);
					break;
				case 23:
				{
					CT_CheckFSMEventTemplate? obj = value;
					if (obj == null)
					{
						cT_CheckFSMEventTemplate = obj;
						num = 10;
					}
					else
					{
						cT_CheckFSMEventTemplate = obj;
						num = 21;
					}
					break;
				}
				case 3:
					num = ((value == null) ? 24 : 14);
					break;
				case 8:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0100;
				case 22:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0454;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 3;
					goto IL_031f;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_031f;
				case 14:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num3 = value.templateID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_049a;
				case 17:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					num3 = 0;
					goto IL_023f;
				case 34:
					value.Invert = invert;
					goto IL_02fb;
				case 31:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0100;
				case 9:
					num = ((value == null) ? 17 : 6);
					break;
				case 4:
					value.templateID = num3;
					goto IL_0100;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_031f;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_031f;
				case 6:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					num3 = value.templateID;
					goto IL_023f;
				case 10:
					return;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_036f;
				case 11:
					value.Invert = invert;
					goto IL_0454;
				case 16:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_014b;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_014b;
				case 13:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_02fb;
				case 21:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckFSMEventTemplate)).OnAfterDeserialize();
						return;
					}
					IL_014b:
					num = 22;
					break;
					IL_049a:
					num = 20;
					break;
					IL_02fb:
					num = 31;
					break;
					IL_023f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 27);
						break;
					}
					goto IL_031f;
					IL_0484:
					num = 19;
					break;
					IL_0100:
					num = 23;
					break;
					IL_0454:
					num = 8;
					break;
					IL_036f:
					num = 13;
					break;
					IL_031f:
					num = 15;
					break;
				}
			}
		}
	}
}
