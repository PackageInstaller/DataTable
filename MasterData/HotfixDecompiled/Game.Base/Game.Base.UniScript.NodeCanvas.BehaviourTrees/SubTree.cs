namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Sub Tree", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes a sub Behaviour Tree. The status of the root node in the SubTree will be returned.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("BT", false, "")]
	[DropReferenceType(typeof(BehaviourTree))]
	[MemoryPackable(GenerateType.Object)]
	public class SubTree : BTNodeNested<BehaviourTree>, IMemoryPackable<SubTree>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SubTreeFormatter : MemoryPackFormatter<SubTree>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SubTree value)
			{
				SubTree.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SubTree value)
			{
				SubTree.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SubTree?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[ExposeField]
		[fsSerializeAs("_subTree")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private BBParameter<BehaviourTree> _subTree;

		public override BehaviourTree subGraph
		{
			get
			{
				return ((BBParameter<BehaviourTree>)(_subTree)).value;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((BBParameter<BehaviourTree>)(_subTree)).value = (BehaviourTree)(value);
					return;
				}
				TraceRt.E0((61245441));
				goto IL_0040;
			}
		}

		public override BBParameter subGraphParameter => _subTree;

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00b7;
			IL_00b7:
			num = 6;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Graph)(((BTNodeNested<BehaviourTree>)(this)).subGraph)).primeNode == null)
					{
						goto IL_0153;
					}
					num = 8;
					continue;
				case 2:
					((IGraphAssignable)(this)).TryStartSubGraph((IUniAgent)(agent), (Action<bool>)(null));
					goto IL_0118;
				case 3:
					if (((BehaviourTree)(((BTNodeNested<BehaviourTree>)(this)).currentInstance)).rootStatus != (Status)2)
					{
						num = 0;
						continue;
					}
					goto IL_00cf;
				case 6:
					if (((BTNodeNested<BehaviourTree>)(this)).subGraph != null)
					{
						num = 5;
						continue;
					}
					goto IL_0153;
				case 0:
					((IGraphAssignable)(this)).TryReadAndUnbindMappedVariables();
					goto IL_00cf;
				case 1:
					((Graph)(((BTNodeNested<BehaviourTree>)(this)).currentInstance)).UpdateGraph((((Graph)(((Node)(this)).graph)).deltaTime));
					if (((BTNodeNested<BehaviourTree>)(this)).currentInstance.repeat)
					{
						num = 3;
						continue;
					}
					goto IL_00cf;
				case 8:
					if (((Node)(this)).status == (Status)3)
					{
						num = 2;
						continue;
					}
					goto IL_0118;
				case 4:
					{
						return ((BehaviourTree)(((BTNodeNested<BehaviourTree>)(this)).currentInstance)).rootStatus;
					}
					IL_0118:
					num = 1;
					continue;
					IL_0153:
					return (Status)5;
					IL_00cf:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((33181056));
			goto IL_00b7;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0045;
			IL_0045:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BTNodeNested<BehaviourTree>)(this)).currentInstance != null)
					{
						goto IL_003d;
					}
					return;
				case 0:
					((Graph)(((BTNodeNested<BehaviourTree>)(this)).currentInstance)).Stop((((byte)(1))) != 0);
					return;
				}
				break;
				IL_003d:
				num = 0;
			}
			TraceRt.E0((156317725));
			goto IL_0045;
		}

		static SubTree()
		{
			SubTree.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_68_default;
			__obf_state_68_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SubTree[]>())
				{
					goto __obf_state_68_1;
				}
				goto IL_0084;
			__obf_state_68_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SubTree[]>)(new ArrayFormatter<SubTree>()));
				goto IL_0084;
			__obf_state_68_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<BBMappingParameter>>())
				{
					goto __obf_state_68_5;
				}
				return;
			__obf_state_68_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SubTree>)(new SubTreeFormatter()));
				goto IL_009d;
			__obf_state_68_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SubTree>())
				{
					goto __obf_state_68_0;
				}
				goto IL_009d;
			__obf_state_68_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BBMappingParameter>>)(new ListFormatter<BBMappingParameter>()));
					return;
				}
			IL_009d:
				goto __obf_state_68_3;
			IL_0084:
				goto __obf_state_68_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SubTree? value) where TBufferWriter : class, IBufferWriter<byte>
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
			ListFormatter.SerializePackable(ref writer, value._variablesMap);
			writer.WritePackable(in value._subTree);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SubTree? value)
		{
			int num = 16;
			byte b = default;
			byte b2 = default;
			string uID = default;
			int iD = default;
			List<BBMappingParameter> list = default;
			BBParameter<BehaviourTree> subTree = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					value._UID = uID;
					goto IL_025a;
				case 32:
					num = ((b > b2) ? 10 : 21);
					break;
				case 50:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0100;
				case 53:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					list = value._variablesMap;
					subTree = value._subTree;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<BehaviourTree>?*)((UIntPtr)(&subTree)));
					goto IL_06ed;
				case 9:
					if (value != null)
					{
						goto IL_06ed;
					}
					goto IL_085c;
				case 3:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 41:
					value = null;
					return;
				case 25:
					value._subTree = subTree;
					return;
				case 54:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_055f;
				case 31:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0125;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<BehaviourTree>?*)((UIntPtr)(&subTree)));
					if (b != 7)
					{
					}
					goto IL_055f;
				case 6:
					if (5 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0590;
				case 36:
					b2 = (byte)num2;
					num = ((b != b2) ? 32 : 28);
					break;
				case 15:
					value._variablesMap = list;
					goto IL_013e;
				case 23:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_055f;
				case 52:
					value._UID = uID;
					goto IL_0760;
				case 18:
					value._tag = text2;
					goto IL_0125;
				case 38:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_013e;
				case 11:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_055f;
				case 34:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					list = null;
					subTree = null;
					goto IL_03c3;
				case 22:
					value._name = text;
					goto IL_0490;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_055f;
				case 28:
					num = ((value == null) ? 29 : 53);
					break;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_055f;
				case 35:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_035a;
				case 39:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_079e;
				case 19:
					value._variablesMap = list;
					goto IL_079e;
				case 27:
					value._tag = text2;
					goto IL_06a5;
				case 48:
					value._ID = iD;
					goto IL_0531;
				case 55:
					value._ID = iD;
					goto IL_0590;
				case 46:
					value._name = text;
					goto IL_035a;
				case 20:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0531;
				case 13:
					value = new SubTree();
					num = (MemoryPackSerializer.release ? 14 : 43);
					break;
				case 40:
					value._grouptag = grouptag;
					goto IL_0100;
				case 21:
					num = ((value != null) ? 26 : 34);
					break;
				case 30:
					value._subTree = subTree;
					return;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_055f;
				case 14:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0760;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SubTree)), ((b2)), ((b)));
					return;
				case 4:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_055f;
				case 29:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					list = ListFormatter.DeserializePackable<BBMappingParameter>(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)));
					subTree = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<BehaviourTree>>();
					goto IL_085c;
				case 42:
					value._grouptag = grouptag;
					goto IL_0266;
				case 51:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0266;
				case 2:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_055f;
				case 45:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0490;
				case 49:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06a5;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<BehaviourTree>?*)((UIntPtr)(&subTree)));
					_ = 7;
					goto IL_055f;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_055f;
				case 44:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_055f;
				case 12:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_055f;
				case 43:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_025a;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_055f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 36;
					}
					else
					{
						num = 41;
					}
					break;
				case 26:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					list = value._variablesMap;
					subTree = value._subTree;
					goto IL_03c3;
				case 47:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._variablesMap = list;
					value._subTree = subTree;
					return;
				case 33:
					{
						if (7 <= b)
						{
							num = 30;
							break;
						}
						return;
					}
					IL_03c3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 24);
						break;
					}
					goto IL_055f;
					IL_085c:
					num = 13;
					break;
					IL_0760:
					num = 45;
					break;
					IL_013e:
					num = 3;
					break;
					IL_0266:
					num = 49;
					break;
					IL_06ed:
					num = 47;
					break;
					IL_025a:
					num = 35;
					break;
					IL_0590:
					num = 39;
					break;
					IL_0531:
					num = 38;
					break;
					IL_06a5:
					num = 6;
					break;
					IL_0100:
					num = 31;
					break;
					IL_079e:
					num = 33;
					break;
					IL_0125:
					num = 20;
					break;
					IL_035a:
					num = 50;
					break;
					IL_055f:
					num = 9;
					break;
					IL_0490:
					num = 51;
					break;
				}
			}
		}
	}
}
