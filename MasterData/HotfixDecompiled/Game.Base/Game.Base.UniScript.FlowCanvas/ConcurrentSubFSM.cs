namespace Game.Base.UniScript.FlowCanvas
{
	[Name("Parallel Sub FSM", -1)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Execute a Sub FSM in parallel and for as long as this FSM is running.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("SubGraphs")]
	[Color("ff64cb", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class ConcurrentSubFSM : FSMNodeNested<FSM>, IUpdatable, IGraphElement, IMemoryPackable<ConcurrentSubFSM>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ConcurrentSubFSMFormatter : MemoryPackFormatter<ConcurrentSubFSM>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConcurrentSubFSM value)
			{
				ConcurrentSubFSM.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ConcurrentSubFSM value)
			{
				ConcurrentSubFSM.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ConcurrentSubFSM?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_subFSM")]
		[ExposeField]
		[Name("Parallel FSM", 0)]
		[MemoryPackOrder(0)]
		protected BBParameter<FSM> _subFSM;

		public override string name => ((Node)(this)).name.ToUpper();

		public override int maxInConnections => 0;

		public override int maxOutConnections => ExprUtility.Multiply((-1691519837), (0));

		public override bool allowAsPrime => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override FSM subGraph
		{
			get
			{
				return ((BBParameter<FSM>)(_subFSM)).value;
			}
			set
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
					((BBParameter<FSM>)(_subFSM)).value = (FSM)(value);
					return;
				}
				TraceRt.E0((478338607));
				goto IL_0020;
			}
		}

		public override BBParameter subGraphParameter => _subFSM;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004f;
			IL_004f:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((FSMNodeNested<FSM>)(this)).subGraph != null)
					{
						goto IL_0036;
					}
					return;
				case 1:
					((Node)(this)).status = (Status)(2);
					((IGraphAssignable)(this)).TryStartSubGraph((IUniAgent)(((Node)(this)).graphAgent), (Action<bool>)((Action<bool>)((bool result) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 1;
							goto IL_0008;
						}
						goto IL_0079;
						IL_0079:
						num2 = 4;
						goto IL_0008;
						IL_0008:
						ConcurrentSubFSM concurrentSubFSM3 = default;
						ConcurrentSubFSM concurrentSubFSM = default;
						int num3 = default;
						while (true)
						{
							ConcurrentSubFSM concurrentSubFSM2;
							int num4;
							switch (num2)
							{
							case 3:
								concurrentSubFSM2 = concurrentSubFSM3;
								num4 = 0;
								goto IL_0099;
							case 4:
								if (!result)
								{
									concurrentSubFSM3 = this;
									num2 = 3;
								}
								else
								{
									concurrentSubFSM3 = this;
									num2 = 2;
								}
								continue;
							case 2:
								concurrentSubFSM2 = concurrentSubFSM3;
								num4 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0099;
							case 0:
								{
									((Node)(concurrentSubFSM)).status = (Status)(num3);
									return;
								}
								IL_0099:
								num3 = num4;
								concurrentSubFSM = concurrentSubFSM2;
								num2 = 0;
								continue;
							}
							break;
						}
						TraceRt.E1((247128333), (result ? 1 : 0));
						goto IL_0079;
					})));
					return;
				}
				break;
				IL_0036:
				num = 1;
			}
			TraceRt.E0((57300208));
			goto IL_004f;
		}

		void IUpdatable.Update()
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
				((IGraphAssignable)(this)).TryUpdateSubGraph();
				return;
			}
			TraceRt.E0((0x62EABD9C ^ 2011101311));
			goto IL_0020;
		}

		static ConcurrentSubFSM()
		{
			ConcurrentSubFSM.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<List<BBMappingParameter>>())
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<ConcurrentSubFSM[]>())
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConcurrentSubFSM[]>)(new ArrayFormatter<ConcurrentSubFSM>()));
					break;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BBMappingParameter>>)(new ListFormatter<BBMappingParameter>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<ConcurrentSubFSM>())
					{
						num = 1;
						continue;
					}
					goto IL_0037;
				case 1:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConcurrentSubFSM>)(new ConcurrentSubFSMFormatter()));
						goto IL_0037;
					}
					IL_0037:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConcurrentSubFSM? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.tag);
			ListFormatter.SerializePackable(ref writer, value._variablesMap);
			writer.WritePackable(in value._subFSM);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ConcurrentSubFSM? value)
		{
			int num = 32;
			byte b = default;
			int num3 = default;
			int iD = default;
			BBParameter<FSM> subFSM = default;
			int num2 = default;
			byte b2 = default;
			List<BBMappingParameter> list = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 21;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 14;
					break;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_036c;
				case 61:
					value._subFSM = subFSM;
					return;
				case 22:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_042d;
				case 35:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0279;
				case 41:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0679;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FSM>?*)((UIntPtr)(&subFSM)));
					_ = 8;
					goto IL_036c;
				case 0:
					value.tag = num2;
					goto IL_0734;
				case 23:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_03b6;
				case 42:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_06b6;
				case 3:
					value.tag = num2;
					goto IL_0223;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_036c;
				case 14:
					b2 = (byte)num3;
					num = ((b != b2) ? 37 : 52);
					break;
				case 60:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0627;
				case 50:
					value._grouptag = grouptag;
					goto IL_074c;
				case 9:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_05f3;
				case 57:
					value._name = text2;
					goto IL_08f8;
				case 2:
					value._UID = uID;
					goto IL_0279;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ConcurrentSubFSM)), ((b2)), ((b)));
					return;
				case 1:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num2)));
					list = ListFormatter.DeserializePackable<BBMappingParameter>(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)));
					subFSM = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<FSM>>();
					goto IL_05db;
				case 54:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_036c;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_036c;
				case 37:
					num = ((b > b2) ? 12 : 56);
					break;
				case 51:
					value = new ConcurrentSubFSM();
					num = (MemoryPackSerializer.release ? 35 : 42);
					break;
				case 11:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					list = null;
					subFSM = null;
					goto IL_022f;
				case 56:
					num = ((value == null) ? 11 : 43);
					break;
				case 49:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 31;
						break;
					}
					goto IL_036c;
				case 48:
					if (7 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0740;
				case 25:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0223;
				case 19:
					value._name = text2;
					goto IL_0137;
				case 46:
					value._tag = text;
					goto IL_05f3;
				case 21:
					value = null;
					return;
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_036c;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 49;
						break;
					}
					goto IL_036c;
				case 40:
					value._grouptag = grouptag;
					goto IL_03b6;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_036c;
				case 20:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0137;
				case 39:
					value._ID = iD;
					goto IL_042d;
				case 29:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_08f8;
				case 47:
					value._variablesMap = list;
					goto IL_0740;
				case 36:
					value._subFSM = subFSM;
					return;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FSM>?*)((UIntPtr)(&subFSM)));
					if (b != 8)
					{
					}
					goto IL_036c;
				case 26:
					value._tag = text;
					goto IL_02a4;
				case 59:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_074c;
				case 15:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_02a4;
				case 7:
					if (8 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 18:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 13;
						break;
					}
					goto IL_036c;
				case 10:
					value._variablesMap = list;
					goto IL_0627;
				case 28:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					num2 = value.tag;
					list = value._variablesMap;
					subFSM = value._subFSM;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<FSM>?*)((UIntPtr)(&subFSM)));
					goto IL_0385;
				case 44:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value.tag = num2;
					value._variablesMap = list;
					value._subFSM = subFSM;
					return;
				case 52:
					num = ((value == null) ? 1 : 28);
					break;
				case 5:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_036c;
				case 24:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 4:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_036c;
				case 38:
					value._ID = iD;
					goto IL_0679;
				case 34:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					goto IL_036c;
				case 17:
					if (value != null)
					{
						goto IL_0385;
					}
					goto IL_05db;
				case 58:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0734;
				case 43:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					num2 = value.tag;
					list = value._variablesMap;
					subFSM = value._subFSM;
					goto IL_022f;
				case 30:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_036c;
				case 45:
					value._UID = uID;
					goto IL_06b6;
				case 53:
					{
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 33;
							break;
						}
						goto IL_036c;
					}
					IL_05db:
					num = 51;
					break;
					IL_08f8:
					num = 59;
					break;
					IL_05f3:
					num = 41;
					break;
					IL_0385:
					num = 44;
					break;
					IL_074c:
					num = 15;
					break;
					IL_0627:
					num = 24;
					break;
					IL_02a4:
					num = 22;
					break;
					IL_0279:
					num = 20;
					break;
					IL_036c:
					num = 17;
					break;
					IL_0137:
					num = 23;
					break;
					IL_0223:
					num = 48;
					break;
					IL_0740:
					num = 7;
					break;
					IL_042d:
					num = 25;
					break;
					IL_06b6:
					num = 29;
					break;
					IL_022f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 53 : 34);
						break;
					}
					goto IL_036c;
					IL_03b6:
					num = 9;
					break;
					IL_0734:
					num = 60;
					break;
					IL_0679:
					num = 58;
					break;
				}
			}
		}
	}
}
