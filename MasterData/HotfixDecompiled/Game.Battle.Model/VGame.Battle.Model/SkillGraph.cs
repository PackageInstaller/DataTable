namespace VGame.Battle.Model
{
	[GraphType(EGraphType.Skill)]
	[MemoryPackable(GenerateType.Object)]
	public class SkillGraph : FlowGraph, IMemoryPackable<SkillGraph>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SkillGraphFormatter : MemoryPackFormatter<SkillGraph>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SkillGraph value)
			{
				SkillGraph.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SkillGraph value)
			{
				SkillGraph.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public SkillComponent Parent;

		public CCommonSkill SkillConfig;

		public ETTask<bool> tcs;

		public override string Name
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_00a5;
				IL_00a5:
				num = 2;
				goto IL_0008;
				IL_0008:
				object result = default;
				CCommonSkill cCommonSkill = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 4:
						text = "";
						goto IL_00bc;
					case 3:
						return (string)result;
					case 5:
						text = ((CCommonSkill)(cCommonSkill)).Name;
						if (text == null)
						{
							result = text;
							num = 4;
							continue;
						}
						goto IL_00bc;
					case 2:
						cCommonSkill = ((TbCommonSkill)(((Tables)(CfgManager.tables)).TbCommonSkill)).GetOrDefault((((Graph)(this)).graphId));
						num = ((cCommonSkill != null) ? 5 : 0);
						continue;
					case 0:
						{
							return name;
						}
						IL_00bc:
						result = text;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((287649350));
				goto IL_00a5;
			}
		}

		public override bool UseBinary => (byte)(1) != 0;

		public static SkillGraph CreateDefault()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return JSONSerializer.Deserialize<SkillGraph>((string)("{\"graphSource\":{}}"));
			}
			TraceRt.E0((276019419));
			goto IL_0031;
		}

		static SkillGraph()
		{
			SkillGraph.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2447_default;
			__obf_state_2447_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SkillGraph[]>)(new ArrayFormatter<SkillGraph>()));
				return;
			__obf_state_2447_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SkillGraph>)(new SkillGraphFormatter()));
				goto IL_0048;
			__obf_state_2447_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SkillGraph[]>())
				{
					goto __obf_state_2447_0;
				}
				return;
			__obf_state_2447_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<SkillGraph>())
					{
						goto __obf_state_2447_2;
					}
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_2447_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SkillGraph? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			SkillGraph? obj = value;
			if (obj != null)
			{
				((Graph)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.name);
			writer.WritePackable(in value._graphSource);
			writer.WriteUnmanaged(in value._graphId, in value._graphCurIndex, in value._nodeCurIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SkillGraph? value)
		{
			int num = 30;
			int nodeCurIndex = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			GraphSource graphSource = default;
			int graphCurIndex = default;
			string text = default;
			SkillGraph skillGraph = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					_ = 5;
					goto IL_0164;
				case 23:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02c7;
				case 39:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_01c2;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					if (b != 5)
					{
					}
					goto IL_0164;
				case 14:
					value._graphId = num2;
					goto IL_01c2;
				case 31:
					return;
				case 44:
					value = null;
					goto IL_02c7;
				case 9:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_02c7;
				case 20:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_042e;
				case 33:
					b2 = (byte)num3;
					num = ((b != b2) ? 29 : 40);
					break;
				case 8:
					num = ((value != null) ? 19 : 32);
					break;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0164;
				case 5:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_02c7;
				case 0:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_02c7;
				case 37:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out num2, out graphCurIndex, out nodeCurIndex);
					goto IL_040a;
				case 32:
					text = null;
					graphSource = null;
					num2 = 0;
					graphCurIndex = 0;
					nodeCurIndex = ExprUtility.Multiply((-1691519837), (0));
					goto IL_053a;
				case 29:
					num = ((b <= b2) ? 8 : 24);
					break;
				case 7:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 42;
						break;
					}
					goto IL_05a6;
				case 36:
					value.name = text;
					goto IL_05be;
				case 34:
					value = new SkillGraph();
					num = ((!MemoryPackSerializer.release) ? 3 : 12);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 26;
						break;
					}
					goto IL_0164;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 44;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 5 : 5);
					num = 33;
					break;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SkillGraph)), ((b2)), ((b)));
					goto IL_02c7;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_05be;
				case 45:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_02c7;
				case 13:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_034d;
				case 6:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					goto IL_0422;
				case 4:
					value._graphSource = graphSource;
					goto IL_042e;
				case 12:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_04d2;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_0164;
				case 17:
					value._graphSource = graphSource;
					goto IL_044a;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0164;
				case 38:
					value._graphCurIndex = graphCurIndex;
					goto IL_0365;
				case 15:
					if (value == null)
					{
						goto IL_040a;
					}
					goto IL_0422;
				case 42:
					value._graphCurIndex = graphCurIndex;
					goto IL_05a6;
				case 41:
					value.name = text;
					goto IL_04d2;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_0164;
				case 19:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_053a;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_0164;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_0164;
				case 18:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_044a;
				case 2:
				{
					SkillGraph? obj = value;
					if (obj == null)
					{
						skillGraph = obj;
						num = 31;
					}
					else
					{
						skillGraph = obj;
						num = 11;
					}
					break;
				}
				case 40:
					num = ((value != null) ? 6 : 37);
					break;
				case 16:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0365;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0164;
				case 27:
					value._graphId = num2;
					goto IL_034d;
				case 11:
					{
						((Graph)(skillGraph)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_05a6:
					num = 23;
					break;
					IL_02c7:
					num = 2;
					break;
					IL_042e:
					num = 39;
					break;
					IL_053a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 22);
						break;
					}
					goto IL_0164;
					IL_0365:
					num = 5;
					break;
					IL_044a:
					num = 13;
					break;
					IL_040a:
					num = 34;
					break;
					IL_04d2:
					num = 18;
					break;
					IL_0422:
					num = 0;
					break;
					IL_034d:
					num = 16;
					break;
					IL_01c2:
					num = 7;
					break;
					IL_0164:
					num = 15;
					break;
					IL_05be:
					num = 20;
					break;
				}
			}
		}
	}
}
