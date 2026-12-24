namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Composites")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes one child based on the provided int or enum case and returns its status.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("IndexSwitcher", false, "")]
	[Color("b3ff7f", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class Switch : BTComposite, IMemoryPackable<Switch>, IMemoryPackFormatterRegister
	{
		public enum CaseSelectionMode
		{
			IndexBased,
			EnumBased
		}

		public enum OutOfRangeMode
		{
			ReturnFailure,
			LoopIndex
		}

		[Preserve]
		private sealed class SwitchFormatter : MemoryPackFormatter<Switch>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Switch value)
			{
				Switch.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Switch value)
			{
				Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("dynamic")]
		[MemoryPackOrder(0)]
		public bool dynamic;

		[fsSerializeAs("selectionMode")]
		[MemoryPackOrder(1)]
		public CaseSelectionMode selectionMode;

		[Game.Base.UniScript.CanvasCore.Design.ShowIf("selectionMode", 0)]
		[fsSerializeAs("intCase")]
		[MemoryPackOrder(2)]
		public BBParameter<int> intCase;

		[Game.Base.UniScript.CanvasCore.Design.ShowIf("selectionMode", 0)]
		[fsSerializeAs("outOfRangeMode")]
		[MemoryPackOrder(3)]
		public OutOfRangeMode outOfRangeMode = (OutOfRangeMode)(1);

		[Game.Base.UniScript.CanvasCore.Design.ShowIf("selectionMode", 1)]
		[BlackboardOnly]
		[fsSerializeAs("enumCase")]
		[MemoryPackOrder(4)]
		public BBObjectParameter enumCase = new BBObjectParameter(typeof(Enum));

		private Dictionary<int, int> enumCasePairing;

		private int current;

		private int runningIndex;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0183;
			IL_0183:
			num = 9;
			goto IL_000b;
			IL_000b:
			Dictionary<int, int> dictionary4 = default;
			int num6 = default;
			int num5 = default;
			Dictionary<int, int> dictionary = default;
			Switch obj = default;
			int num2 = default;
			object obj2 = default;
			Array values = default;
			while (true)
			{
				Dictionary<int, int> dictionary3;
				int num3;
				int num4;
				Switch obj3;
				Dictionary<int, int> dictionary2;
				switch (num)
				{
				case 0:
					dictionary3 = dictionary4;
					num3 = num6;
					num4 = num5;
					TraceRt.WS((251930335));
					goto IL_01bd;
				case 5:
					obj3 = this;
					dictionary2 = new Dictionary<int, int>();
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						obj = obj3;
						num = 7;
						continue;
					}
					goto IL_019d;
				case 1:
					dictionary4[num6] = num5;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0055;
				case 6:
					obj2 = ((BBObjectParameter)(enumCase)).value;
					if (obj2 != null)
					{
						num = 5;
						continue;
					}
					return;
				case 7:
					obj3 = obj;
					dictionary2 = dictionary;
					TraceRt.WO((dictionary2), (243900571));
					goto IL_019d;
				case 4:
					if (num2 < values.Length)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					dictionary3 = enumCasePairing;
					num3 = (int)values.GetValue(num2);
					num4 = num2;
					if (TraceRt.On)
					{
						num5 = num4;
						num6 = num3;
						dictionary4 = dictionary3;
						num = 0;
						continue;
					}
					goto IL_01bd;
				case 9:
					if (selectionMode == (CaseSelectionMode)(1))
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					{
						obj.enumCasePairing = dictionary;
						values = Enum.GetValues(obj2.GetType());
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0055;
					}
					IL_01bd:
					num5 = num4;
					num6 = num3;
					dictionary4 = dictionary3;
					num = 1;
					continue;
					IL_019d:
					dictionary = dictionary2;
					obj = obj3;
					num = 2;
					continue;
					IL_0055:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((416471995));
			goto IL_0183;
		}

		protected unsafe override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0229;
			IL_0229:
			num = 10;
			goto IL_000b;
			IL_000b:
			Switch obj6 = default;
			int num7 = default;
			int num9 = default;
			Switch obj8 = default;
			Switch obj4 = default;
			int num5 = default;
			Switch obj2 = default;
			int num3 = default;
			while (true)
			{
				Switch obj7;
				int num8;
				Switch obj3;
				int num4;
				Switch obj5;
				int num6;
				Switch obj;
				int num2;
				switch (num)
				{
				case 11:
					if (((Node)(this)).status != (Status)3)
					{
						num = 16;
						continue;
					}
					goto IL_029b;
				case 16:
					if (dynamic)
					{
						goto IL_029b;
					}
					goto IL_02c1;
				case 12:
					obj6.current = num7;
					goto IL_00f9;
				case 20:
					obj7 = this;
					num8 = ((BBParameter<int>)(intCase)).value;
					if (TraceRt.On)
					{
						num9 = num8;
						obj8 = obj7;
						num = 18;
						continue;
					}
					goto IL_03f2;
				case 9:
					obj3 = obj4;
					num4 = TraceRt.WI((num5), (519154740));
					goto IL_044a;
				case 2:
					obj8.current = num9;
					if (outOfRangeMode == (OutOfRangeMode)(1))
					{
						num = 21;
						continue;
					}
					goto IL_00f9;
				case 19:
					if (current >= ((Node)(this)).outConnections.Count)
					{
						goto IL_012e;
					}
					goto IL_02c1;
				case 18:
					obj7 = obj8;
					num8 = TraceRt.WI((num9), (368823074));
					goto IL_03f2;
				case 14:
					obj5 = this;
					num6 = enumCasePairing[(int)((BBObjectParameter)(enumCase)).value];
					if (TraceRt.On)
					{
						num7 = num6;
						obj6 = obj5;
						num = 22;
						continue;
					}
					goto IL_042c;
				case 8:
					obj = obj2;
					num2 = TraceRt.WI((num3), (0x16C9016B ^ 138701795));
					goto IL_040e;
				case 3:
					obj4.runningIndex = num5;
					goto IL_00ee;
				case 23:
					return (Status)ExprUtility.Multiply((-1691519837), (0));
				case 7:
					if (runningIndex != current)
					{
						num = 5;
						continue;
					}
					goto IL_032a;
				case 10:
					if (((Node)(this)).outConnections.Count == 0)
					{
						return (Status)5;
					}
					num = 11;
					continue;
				case 15:
					((Node)(this)).status = (Status)((int)((Connection)(((Node)(this)).outConnections[current])).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					if (((Node)(this)).status == (Status)2)
					{
						num = 1;
						continue;
					}
					goto IL_00ee;
				case 4:
					num = ((selectionMode == CaseSelectionMode.IndexBased) ? 20 : 14);
					continue;
				case 13:
					obj2.current = num3;
					goto IL_00f9;
				case 22:
					obj5 = obj6;
					num6 = TraceRt.WI((num7), (ExprUtility.Multiply((1777996455), (702925052))));
					goto IL_042c;
				case 1:
					obj3 = this;
					num4 = current;
					if (TraceRt.On)
					{
						num5 = num4;
						obj4 = obj3;
						num = 9;
						continue;
					}
					goto IL_044a;
				case 17:
					if (current >= 0)
					{
						num = 19;
						continue;
					}
					goto IL_012e;
				case 21:
				{
					obj = this;
					FP fP = TSMath.Abs(((FP)(current)));
					num2 = ExprUtility.Rem((((FP*)((nint)(&fP)))->AsInt()), (((Node)(this)).outConnections.Count));
					if (TraceRt.On)
					{
						num3 = num2;
						obj2 = obj;
						num = 8;
						continue;
					}
					goto IL_040e;
				}
				case 5:
					((Connection)(((Node)(this)).outConnections[runningIndex])).Reset((((byte)(1))) != 0);
					goto IL_032a;
				case 0:
					{
						return ((Node)(this)).status;
					}
					IL_044a:
					num5 = num4;
					obj4 = obj3;
					num = 3;
					continue;
					IL_029b:
					num = 4;
					continue;
					IL_03f2:
					num9 = num8;
					obj8 = obj7;
					num = 2;
					continue;
					IL_00f9:
					num = 7;
					continue;
					IL_032a:
					num = 17;
					continue;
					IL_00ee:
					num = 0;
					continue;
					IL_040e:
					num3 = num2;
					obj2 = obj;
					num = 13;
					continue;
					IL_02c1:
					num = 15;
					continue;
					IL_042c:
					num7 = num6;
					obj6 = obj5;
					num = 12;
					continue;
					IL_012e:
					num = 23;
					continue;
				}
				break;
			}
			TraceRt.E0((528964522));
			goto IL_0229;
		}

		static Switch()
		{
			Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch[]>())
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 6:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode>)(new UnmanagedFormatter<OutOfRangeMode>()));
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch[]>)(new ArrayFormatter<Switch>()));
					goto IL_0039;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode>())
					{
						num = 6;
						continue;
					}
					return;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode>())
					{
						num = 0;
						continue;
					}
					goto IL_005f;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch>)(new SwitchFormatter()));
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode>)(new UnmanagedFormatter<CaseSelectionMode>()));
					goto IL_005f;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch>())
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_005f:
					num = 4;
					continue;
					IL_0039:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Switch? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.dynamic, in value.selectionMode);
			writer.WritePackable(in value.intCase);
			writer.WriteUnmanaged(in value.outOfRangeMode);
			writer.WritePackable(in value.enumCase);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Switch? value)
		{
			int num = 67;
			byte b = default;
			int iD = default;
			bool flag = default;
			CaseSelectionMode caseSelectionMode = default;
			BBParameter<int> bBParameter = default;
			OutOfRangeMode outOfRangeMode = default;
			BBObjectParameter bBObjectParameter = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 11:
					if (6 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0363;
				case 70:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0566;
				case 45:
					value._name = text;
					goto IL_030b;
				case 29:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode>(out *(int*)((UIntPtr)(&iD)), out *(bool*)((UIntPtr)(&flag)), out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode*)((UIntPtr)(&caseSelectionMode)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode*)((UIntPtr)(&outOfRangeMode)));
					bBObjectParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBObjectParameter>();
					goto IL_0153;
				case 8:
					num = ((value == null) ? 72 : 13);
					break;
				case 50:
					value.dynamic = flag;
					goto IL_0cdb;
				case 46:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_09cd;
				case 34:
					value._tag = text2;
					goto IL_0572;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 3 : 38);
					}
					else
					{
						num = 6;
					}
					break;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 8)
					{
						num = 48;
						break;
					}
					goto IL_0b30;
				case 2:
					value._tag = text2;
					goto IL_0566;
				case 57:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_0b30;
				case 69:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_025b;
				case 22:
					value._ID = iD;
					goto IL_0845;
				case 58:
					value.outOfRangeMode = outOfRangeMode;
					goto IL_025b;
				case 65:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					_ = 10;
					goto IL_0b30;
				case 4:
					value.outOfRangeMode = outOfRangeMode;
					goto IL_064b;
				case 52:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.dynamic = flag;
					value.selectionMode = caseSelectionMode;
					value.intCase = bBParameter;
					value.outOfRangeMode = outOfRangeMode;
					value.enumCase = bBObjectParameter;
					return;
				case 32:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 33;
						break;
					}
					goto IL_0b30;
				case 54:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_0b30;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0b30;
				case 75:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Switch)), ((b2)), ((b)));
					return;
				case 3:
					num2 = 10;
					goto IL_0ce7;
				case 21:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_07eb;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_0b30;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode*)((UIntPtr)(&caseSelectionMode)));
					if (b != 7)
					{
						num = 64;
						break;
					}
					goto IL_0b30;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					if (b != 10)
					{
					}
					goto IL_0b30;
				case 40:
					value.selectionMode = caseSelectionMode;
					goto IL_01a3;
				case 53:
					value._ID = iD;
					goto IL_0a40;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 62;
						break;
					}
					goto IL_0b30;
				case 37:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_0b30;
				case 62:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode*)((UIntPtr)(&caseSelectionMode)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_0b30;
				case 72:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					caseSelectionMode = (CaseSelectionMode)ExprUtility.Multiply((-1691519837), (0));
					bBParameter = null;
					outOfRangeMode = (OutOfRangeMode)ExprUtility.Multiply((-1691519837), (0));
					bBObjectParameter = null;
					goto IL_05e3;
				case 74:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					flag = value.dynamic;
					caseSelectionMode = value.selectionMode;
					bBParameter = value.intCase;
					outOfRangeMode = value.outOfRangeMode;
					bBObjectParameter = value.enumCase;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.CaseSelectionMode*)((UIntPtr)(&caseSelectionMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode*)((UIntPtr)(&outOfRangeMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBObjectParameter?*)((UIntPtr)(&bBObjectParameter)));
					goto IL_0c6e;
				case 9:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0572;
				case 6:
					value = null;
					return;
				case 60:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0a40;
				case 68:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_01a3;
				case 23:
					b2 = (byte)num3;
					num = ((b != b2) ? 14 : 41);
					break;
				case 49:
					if (8 <= b)
					{
						num = 1;
						break;
					}
					goto IL_024f;
				case 24:
					if (8 <= b)
					{
						num = 47;
						break;
					}
					goto IL_03e5;
				case 39:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_030b;
				case 17:
					value.enumCase = bBObjectParameter;
					return;
				case 61:
					value.dynamic = flag;
					goto IL_0363;
				case 13:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					flag = value.dynamic;
					caseSelectionMode = value.selectionMode;
					bBParameter = value.intCase;
					outOfRangeMode = value.outOfRangeMode;
					bBObjectParameter = value.enumCase;
					goto IL_05e3;
				case 38:
					num2 = 10;
					goto IL_0ce7;
				case 25:
					value = new Switch();
					num = ((!MemoryPackSerializer.release) ? 21 : 36);
					break;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_0b30;
				case 51:
					value._name = text;
					goto IL_033f;
				case 1:
					value.intCase = bBParameter;
					goto IL_024f;
				case 36:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0ba2;
				case 44:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_033f;
				case 66:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 0;
						break;
					}
					return;
				case 26:
					value._UID = uID;
					goto IL_0ba2;
				case 55:
					if (9 <= b)
					{
						num = 4;
						break;
					}
					goto IL_064b;
				case 47:
					value.intCase = bBParameter;
					goto IL_03e5;
				case 0:
					value.enumCase = bBObjectParameter;
					return;
				case 14:
					num = ((b > b2) ? 75 : 8);
					break;
				case 63:
					value._grouptag = grouptag;
					goto IL_0917;
				case 41:
					num = ((value != null) ? 74 : 29);
					break;
				case 31:
					if (3 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0917;
				case 20:
					value._UID = uID;
					goto IL_07eb;
				case 10:
					value._grouptag = grouptag;
					goto IL_09cd;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode*)((UIntPtr)(&outOfRangeMode)));
					if (b != 9)
					{
						num = 65;
						break;
					}
					goto IL_0b30;
				case 59:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0cdb;
				case 18:
					if (value == null)
					{
						goto IL_0153;
					}
					goto IL_0c6e;
				case 64:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 8)
					{
						num = 71;
						break;
					}
					goto IL_0b30;
				case 30:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 57;
						break;
					}
					goto IL_0b30;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_0b30;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0b30;
				case 73:
					if (10 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 15:
					value.selectionMode = caseSelectionMode;
					goto IL_0277;
				case 5:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0277;
				case 28:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0845;
				case 35:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0b30;
				case 71:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Switch.OutOfRangeMode*)((UIntPtr)(&outOfRangeMode)));
						if (b != 9)
						{
							num = 43;
							break;
						}
						goto IL_0b30;
					}
					IL_0363:
					num = 5;
					break;
					IL_09cd:
					num = 70;
					break;
					IL_0277:
					num = 24;
					break;
					IL_07eb:
					num = 44;
					break;
					IL_0ce7:
					num3 = num2;
					num = 23;
					break;
					IL_0cdb:
					num = 68;
					break;
					IL_0917:
					num = 9;
					break;
					IL_064b:
					num = 66;
					break;
					IL_0ba2:
					num = 39;
					break;
					IL_033f:
					num = 31;
					break;
					IL_0845:
					num = 11;
					break;
					IL_0566:
					num = 60;
					break;
					IL_025b:
					num = 73;
					break;
					IL_03e5:
					num = 69;
					break;
					IL_024f:
					num = 55;
					break;
					IL_0b30:
					num = 18;
					break;
					IL_0c6e:
					num = 52;
					break;
					IL_05e3:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 54 : 30);
						break;
					}
					goto IL_0b30;
					IL_0153:
					num = 25;
					break;
					IL_030b:
					num = 46;
					break;
					IL_0572:
					num = 28;
					break;
					IL_0a40:
					num = 59;
					break;
					IL_01a3:
					num = 49;
					break;
				}
			}
		}
	}
}
