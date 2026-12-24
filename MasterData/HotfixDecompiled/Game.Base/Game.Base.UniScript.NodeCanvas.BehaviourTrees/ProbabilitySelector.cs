namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Composites")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Selects a child to execute based on its chance to be selected and returns Success if the child returns Success, otherwise picks another child.\nReturns Failure if all children return Failure, or a direct 'Failure Chance' is introduced.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("ProbabilitySelector", false, "")]
	[Color("b3ff7f", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class ProbabilitySelector : BTComposite, IMemoryPackable<ProbabilitySelector>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ProbabilitySelectorFormatter : MemoryPackFormatter<ProbabilitySelector>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ProbabilitySelector value)
			{
				ProbabilitySelector.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ProbabilitySelector value)
			{
				ProbabilitySelector.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ProbabilitySelector?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("childWeights")]
		[MemoryPackOrder(0)]
		public List<BBParameter<FP>> childWeights;

		[fsSerializeAs("failChance")]
		[MemoryPackOrder(1)]
		public BBParameter<FP> failChance;

		private bool[] indexFailed;

		private FP[] tmpWeights;

		private FP tmpFailWeight;

		private FP tmpTotal;

		private FP tmpDice;

		public override void OnChildConnected(int index)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0155;
			IL_0155:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<BBParameter<FP>> list = default;
			ProbabilitySelector probabilitySelector = default;
			List<BBParameter<FP>> list2 = default;
			int num2 = default;
			BBParameter<FP> bBParameter = default;
			while (true)
			{
				ProbabilitySelector probabilitySelector2;
				List<BBParameter<FP>> list3;
				List<BBParameter<FP>> list4;
				int num3;
				BBParameter<FP> bBParameter2;
				switch (num)
				{
				case 2:
					if (childWeights.Count < ((Node)(this)).outConnections.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					probabilitySelector2 = this;
					list3 = new List<BBParameter<FP>>();
					if (TraceRt.On)
					{
						list = list3;
						probabilitySelector = probabilitySelector2;
						num = 5;
						continue;
					}
					goto IL_0195;
				case 4:
					list4 = list2;
					num3 = num2;
					bBParameter2 = bBParameter;
					TraceRt.WS((ExprUtility.Add((620495567), (-448228995))));
					goto IL_01b2;
				case 3:
					list4 = childWeights;
					num3 = index;
					bBParameter2 = new BBParameter<FP>();
					((BBParameter<FP>)(bBParameter2)).value = ((FP)(1));
					((BBParameter)(bBParameter2)).bb = (IBlackboard)(((Node)(this)).graphBlackboard);
					if (TraceRt.On)
					{
						bBParameter = bBParameter2;
						num2 = num3;
						list2 = list4;
						num = 4;
						continue;
					}
					goto IL_01b2;
				case 5:
					probabilitySelector2 = probabilitySelector;
					list3 = list;
					TraceRt.WO((list3), (ExprUtility.Multiply((-452337125), (1800612259))));
					goto IL_0195;
				case 8:
					list2.Insert(num2, bBParameter);
					return;
				case 0:
					if (childWeights == null)
					{
						num = 7;
						continue;
					}
					goto IL_012b;
				case 6:
					{
						probabilitySelector.childWeights = list;
						goto IL_012b;
					}
					IL_012b:
					num = 2;
					continue;
					IL_0195:
					list = list3;
					probabilitySelector = probabilitySelector2;
					num = 6;
					continue;
					IL_01b2:
					bBParameter = bBParameter2;
					num2 = num3;
					list2 = list4;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((322812432), (index));
			goto IL_0155;
		}

		public override void OnChildDisconnected(int index)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			List<BBParameter<FP>> list = default;
			while (true)
			{
				List<BBParameter<FP>> list2;
				int num3;
				switch (num)
				{
				case 0:
					list2 = childWeights;
					num3 = index;
					if (TraceRt.On)
					{
						num2 = num3;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_0079;
				case 3:
					list2 = list;
					num3 = num2;
					TraceRt.WS((226275134));
					goto IL_0079;
				case 1:
					{
						list.RemoveAt(num2);
						return;
					}
					IL_0079:
					num2 = num3;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((284377330), (index));
			goto IL_003b;
		}

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((Node)(this)).OnReset();
				return;
			}
			TraceRt.E0((296080845));
			goto IL_0020;
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 22;
				goto IL_000c;
			}
			goto IL_015e;
			IL_015e:
			num = 3;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			int num2 = default;
			FP fP11 = default;
			ProbabilitySelector probabilitySelector9 = default;
			ProbabilitySelector probabilitySelector4 = default;
			FP fP5 = default;
			ProbabilitySelector probabilitySelector5 = default;
			FP fP7 = default;
			FP fP6 = default;
			FP fP2 = default;
			ProbabilitySelector probabilitySelector2 = default;
			ProbabilitySelector probabilitySelector7 = default;
			FP fP9 = default;
			FP fP3 = default;
			while (true)
			{
				ProbabilitySelector probabilitySelector8;
				FP fP10;
				ProbabilitySelector probabilitySelector3;
				FP fP4;
				ProbabilitySelector probabilitySelector10;
				FP fP12;
				ProbabilitySelector probabilitySelector;
				FP fP;
				ProbabilitySelector probabilitySelector6;
				FP fP8;
				switch (num)
				{
				case 6:
					num3 += 1;
					goto IL_02da;
				case 21:
					if (num2 >= childWeights.Count)
					{
						goto IL_0301;
					}
					num = 23;
					continue;
				case 20:
				{
					probabilitySelector8 = this;
					TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(this)).graph)).engine)).random;
					TraceRt.Rand((119906720));
					fP10 = ((TSRandom)(tSRandom)).value;
					if (TraceRt.On)
					{
						fP11 = fP10;
						probabilitySelector9 = probabilitySelector8;
						num = 18;
						continue;
					}
					goto IL_04ea;
				}
				case 10:
					return (Status)(0);
				case 13:
					num3 = 0;
					goto IL_02da;
				case 5:
					probabilitySelector3 = probabilitySelector4;
					fP4 = __TraceHelpers.W_FP((fP5), (477014505));
					goto IL_054a;
				case 24:
					num = ((num3 >= ((Node)(this)).outConnections.Count) ? 7 : 11);
					continue;
				case 25:
					return ((Node)(this)).status;
				case 18:
					probabilitySelector8 = probabilitySelector9;
					fP10 = __TraceHelpers.W_FP((fP11), (189574463));
					goto IL_04ea;
				case 19:
					probabilitySelector10 = probabilitySelector5;
					fP12 = __TraceHelpers.W_FP((fP7), (87976583));
					goto IL_050a;
				case 3:
					if (((Node)(this)).status == (Status)3)
					{
						num = 20;
						continue;
					}
					goto IL_0301;
				case 26:
					fP6 = (fP6) + ((tmpWeights[num3]) / (tmpTotal));
					if ((tmpDice) <= (fP6))
					{
						num = 0;
						continue;
					}
					goto IL_00b1;
				case 8:
					probabilitySelector9.tmpDice = fP11;
					probabilitySelector10 = this;
					fP12 = ((BBParameter<FP>)(failChance)).value;
					if (TraceRt.On)
					{
						fP7 = fP12;
						probabilitySelector5 = probabilitySelector10;
						num = 19;
						continue;
					}
					goto IL_050a;
				case 12:
					indexFailed[num3] = (byte)(1) != 0;
					probabilitySelector = this;
					fP = (tmpTotal) - (tmpWeights[num3]);
					if (TraceRt.On)
					{
						fP2 = fP;
						probabilitySelector2 = probabilitySelector;
						num = 16;
						continue;
					}
					goto IL_056a;
				case 15:
					probabilitySelector7.tmpTotal = fP9;
					num2 = 0;
					goto IL_04a1;
				case 27:
					probabilitySelector6 = probabilitySelector7;
					fP8 = __TraceHelpers.W_FP((fP9), (201619766));
					goto IL_052a;
				case 2:
					probabilitySelector2.tmpTotal = fP2;
					return (Status)2;
				case 14:
					probabilitySelector5.tmpFailWeight = fP7;
					probabilitySelector6 = this;
					fP8 = tmpFailWeight;
					if (TraceRt.On)
					{
						fP9 = fP8;
						probabilitySelector7 = probabilitySelector6;
						num = 27;
						continue;
					}
					goto IL_052a;
				case 4:
					probabilitySelector4.tmpTotal = fP5;
					tmpWeights[num2] = fP3;
					num2 += 1;
					goto IL_04a1;
				case 11:
					if (!indexFailed[num3])
					{
						num = 26;
						continue;
					}
					goto IL_00b1;
				case 1:
					if (((Node)(this)).status != (Status)2)
					{
						num = 17;
						continue;
					}
					goto IL_03b4;
				case 17:
					if (((Node)(this)).status == Status.Failure)
					{
						num = 12;
						continue;
					}
					goto IL_00b1;
				case 0:
					((Node)(this)).status = (Status)((int)((Connection)(((Node)(this)).outConnections[num3])).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					if (((Node)(this)).status != (Status)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						continue;
					}
					goto IL_03b4;
				case 9:
					fP6 = (tmpFailWeight) / (tmpTotal);
					num = ((tmpDice) < (fP6) ? 10 : 13);
					continue;
				case 23:
					fP3 = ((BBParameter<FP>)(childWeights[num2])).value;
					probabilitySelector3 = this;
					fP4 = (tmpTotal) + (fP3);
					if (TraceRt.On)
					{
						fP5 = fP4;
						probabilitySelector4 = probabilitySelector3;
						num = 5;
						continue;
					}
					goto IL_054a;
				case 16:
					probabilitySelector = probabilitySelector2;
					fP = __TraceHelpers.W_FP((fP2), (191333775));
					goto IL_056a;
				case 7:
					{
						return (Status)(0);
					}
					IL_0301:
					num = 9;
					continue;
					IL_02da:
					num = 24;
					continue;
					IL_03b4:
					num = 25;
					continue;
					IL_054a:
					fP5 = fP4;
					probabilitySelector4 = probabilitySelector3;
					num = 4;
					continue;
					IL_052a:
					fP9 = fP8;
					probabilitySelector7 = probabilitySelector6;
					num = 15;
					continue;
					IL_04a1:
					num = 21;
					continue;
					IL_056a:
					fP2 = fP;
					probabilitySelector2 = probabilitySelector;
					num = 2;
					continue;
					IL_04ea:
					fP11 = fP10;
					probabilitySelector9 = probabilitySelector8;
					num = 8;
					continue;
					IL_00b1:
					num = 6;
					continue;
					IL_050a:
					fP7 = fP12;
					probabilitySelector5 = probabilitySelector10;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((232227308));
			goto IL_015e;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0049;
			IL_0049:
			num = 5;
			goto IL_000b;
			IL_000b:
			ProbabilitySelector probabilitySelector = default;
			bool[] array = default;
			ProbabilitySelector probabilitySelector3 = default;
			FP[] array3 = default;
			while (true)
			{
				ProbabilitySelector probabilitySelector4;
				bool[] array4;
				ProbabilitySelector probabilitySelector2;
				FP[] array2;
				switch (num)
				{
				case 2:
					probabilitySelector4 = probabilitySelector;
					array4 = array;
					TraceRt.WO((array4), (365336461));
					goto IL_0104;
				case 1:
					probabilitySelector2 = probabilitySelector3;
					array2 = array3;
					TraceRt.WO((array2), (183185561));
					goto IL_00e9;
				case 3:
					probabilitySelector3.tmpWeights = array3;
					probabilitySelector4 = this;
					array4 = new bool[((Node)(this)).outConnections.Count];
					if (TraceRt.On)
					{
						array = array4;
						probabilitySelector = probabilitySelector4;
						num = 2;
						continue;
					}
					goto IL_0104;
				case 5:
					probabilitySelector2 = this;
					array2 = new FP[((Node)(this)).outConnections.Count];
					if (TraceRt.On)
					{
						array3 = array2;
						probabilitySelector3 = probabilitySelector2;
						num = 1;
						continue;
					}
					goto IL_00e9;
				case 0:
					{
						probabilitySelector.indexFailed = array;
						return;
					}
					IL_0104:
					array = array4;
					probabilitySelector = probabilitySelector4;
					num = 0;
					continue;
					IL_00e9:
					array3 = array2;
					probabilitySelector3 = probabilitySelector2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((306638285));
			goto IL_0049;
		}

		static ProbabilitySelector()
		{
			ProbabilitySelector.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BBParameter<FP>>>)(new ListFormatter<BBParameter<FP>>()));
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<List<BBParameter<FP>>>())
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<ProbabilitySelector>())
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<ProbabilitySelector[]>())
					{
						num = 5;
						continue;
					}
					goto IL_0063;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ProbabilitySelector[]>)(new ArrayFormatter<ProbabilitySelector>()));
					goto IL_0063;
				case 0:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<ProbabilitySelector>)(new ProbabilitySelectorFormatter()));
						break;
					}
					IL_0063:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ProbabilitySelector? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			ListFormatter.SerializePackable(ref writer, value.childWeights);
			writer.WritePackable(in value.failChance);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ProbabilitySelector? value)
		{
			int num = 27;
			byte b = default;
			int iD = default;
			List<BBParameter<FP>> list = default;
			BBParameter<FP> bBParameter = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0577;
				case 17:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					list = ListFormatter.DeserializePackable<BBParameter<FP>>(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FP>>();
					goto IL_06b4;
				case 24:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_055e;
				case 42:
					value._ID = iD;
					goto IL_0577;
				case 43:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_062a;
				case 0:
					value._name = text2;
					goto IL_010f;
				case 41:
					value._grouptag = grouptag;
					goto IL_0322;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_055e;
				case 37:
					value.childWeights = list;
					goto IL_078c;
				case 40:
					num = ((value != null) ? 9 : 17);
					break;
				case 20:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_055e;
				case 50:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBParameter<FP>?>?*)((UIntPtr)(&list)));
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_055e;
				case 36:
					value._grouptag = grouptag;
					goto IL_0250;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_055e;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ProbabilitySelector)), ((b2)), ((b)));
					return;
				case 21:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 38:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0720;
				case 29:
					num = ((b > b2) ? 25 : 13);
					break;
				case 9:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					list = value.childWeights;
					bBParameter = value.failChance;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBParameter<FP>?>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					goto IL_011b;
				case 54:
					value._tag = text;
					goto IL_0809;
				case 4:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0809;
				case 31:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_055e;
				case 19:
					value._UID = uID;
					goto IL_025c;
				case 15:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					list = null;
					bBParameter = null;
					goto IL_089e;
				case 48:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_010f;
				case 8:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_055e;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_055e;
				case 53:
					value._name = text2;
					goto IL_04ee;
				case 5:
					b2 = (byte)num2;
					num = ((b == b2) ? 40 : 29);
					break;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					_ = 7;
					goto IL_055e;
				case 7:
					value._ID = iD;
					goto IL_064d;
				case 6:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0250;
				case 52:
					value._tag = text;
					goto IL_0384;
				case 30:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_064d;
				case 12:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_078c;
				case 26:
					value.failChance = bBParameter;
					return;
				case 33:
					value.childWeights = list;
					goto IL_062a;
				case 1:
					value._UID = uID;
					goto IL_0720;
				case 10:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0322;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FP>?*)((UIntPtr)(&bBParameter)));
					if (b != 7)
					{
					}
					goto IL_055e;
				case 47:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBParameter<FP>?>?*)((UIntPtr)(&list)));
					if (b != 6)
					{
						num = 22;
						break;
					}
					goto IL_055e;
				case 14:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_055e;
				case 13:
					num = ((value == null) ? 15 : 3);
					break;
				case 28:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_025c;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_055e;
				case 11:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_04ee;
				case 55:
					if (value != null)
					{
						goto IL_011b;
					}
					goto IL_06b4;
				case 3:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					list = value.childWeights;
					bBParameter = value.failChance;
					goto IL_089e;
				case 18:
					value = null;
					return;
				case 32:
					value.failChance = bBParameter;
					return;
				case 51:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 44:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_055e;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 5;
					}
					else
					{
						num = 18;
					}
					break;
				case 34:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0384;
				case 45:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value.childWeights = list;
					value.failChance = bBParameter;
					return;
				case 46:
					{
						value = new ProbabilitySelector();
						num = ((!MemoryPackSerializer.release) ? 38 : 28);
						break;
					}
					IL_0809:
					num = 30;
					break;
					IL_011b:
					num = 45;
					break;
					IL_010f:
					num = 10;
					break;
					IL_0720:
					num = 48;
					break;
					IL_062a:
					num = 51;
					break;
					IL_0250:
					num = 4;
					break;
					IL_0384:
					num = 23;
					break;
					IL_0577:
					num = 43;
					break;
					IL_064d:
					num = 12;
					break;
					IL_055e:
					num = 55;
					break;
					IL_04ee:
					num = 6;
					break;
					IL_078c:
					num = 21;
					break;
					IL_089e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 20);
						break;
					}
					goto IL_055e;
					IL_06b4:
					num = 46;
					break;
					IL_025c:
					num = 11;
					break;
					IL_0322:
					num = 34;
					break;
				}
			}
		}
	}
}
