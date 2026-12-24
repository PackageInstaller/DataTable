namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Togglers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("When In is called, calls On or Off depending on the current toggle state. Whenever Toggle input is called the state changes.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Toggle : FlowControlNode, IMemoryPackable<Toggle>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ToggleFormatter : MemoryPackFormatter<Toggle>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Toggle value)
			{
				Toggle.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Toggle value)
			{
				Toggle.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Toggle?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[Name("Start Open", 0)]
		[fsSerializeAs("open")]
		[MemoryPackOrder(0)]
		public bool open = (byte)(1) != 0;

		[NonSerialized]
		private bool _runtimeOpen;

		public override string name
		{
			get
			{
				int num = 2;
				object obj5 = default;
				object obj7 = default;
				object obj = default;
				object obj2 = default;
				object obj3 = default;
				while (true)
				{
					object obj4;
					object obj6;
					string text;
					switch (num)
					{
					case 3:
						obj4 = obj5;
						obj6 = obj7;
						text = "[ON]";
						goto IL_006b;
					case 1:
						obj4 = obj5;
						obj6 = obj7;
						text = "[OFF]";
						goto IL_006b;
					case 0:
						{
							return ZString.Concat((string)(obj), (string)(obj2), (string)(obj3));
						}
						IL_006b:
						obj3 = text;
						obj2 = obj6;
						obj = obj4;
						num = 0;
						continue;
					}
					string text2 = ((Node)(this)).name;
					if (!((Toggle)(this)).LiveOpen)
					{
						obj7 = " ";
						obj5 = text2;
						num = 1;
					}
					else
					{
						obj7 = " ";
						obj5 = text2;
						num = 3;
					}
				}
			}
		}

		private bool LiveOpen
		{
			get
			{
								goto __obf_state_113_default;
				__obf_state_113_3:
					if (((Graph)(((Node)(this)).graph)).isRunning)
					{
						goto __obf_state_113_2;
					}
					goto IL_0026;
				__obf_state_113_default:
					if (((Node)(this)).graph != null)
					{
						goto __obf_state_113_3;
					}
					goto IL_0026;
				__obf_state_113_0:
					return open;
				__obf_state_113_2:
					{
						return _runtimeOpen;
					}
				IL_0026:
					goto __obf_state_113_0;


			}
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
			int num2 = default;
			Toggle toggle = default;
			while (true)
			{
				Toggle toggle2;
				int num3;
				switch (num)
				{
				case 0:
					toggle2 = this;
					num3 = (open ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						toggle = toggle2;
						num = 3;
						continue;
					}
					goto IL_0099;
				case 3:
					toggle2 = toggle;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((298982944), (120991943))));
					goto IL_0099;
				case 2:
					{
						toggle._runtimeOpen = (byte)num2 != 0;
						return;
					}
					IL_0099:
					num2 = num3;
					toggle = toggle2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1342385255), (-1060918083))));
			goto IL_0020;
		}

		protected unsafe override void RegisterPorts()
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
			{
				FlowOutput fOn = ((FlowNode)(this)).AddFlowOutput((string)("On"), (string)(""));
				FlowOutput fOff = ((FlowNode)(this)).AddFlowOutput((string)("Off"), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_00ce;
					IL_00ce:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					FlowOutput flowOutput = default;
					IFlowReviewAgent flowReviewAgent = default;
					FlowOutput flowOutput3 = default;
					while (true)
					{
						FlowOutput flowOutput2;
						switch (num2)
						{
						case 3:
							flowOutput = FlowReviewBranchSelector.Resolve((IFlowReviewAgent)(flowReviewAgent), (FlowOutput)(flowOutput), (FlowOutput)(fOn), (FlowOutput)(fOff));
							goto IL_00b0;
						case 2:
							flowOutput = flowOutput3;
							if (FlowReviewBranchSelector.TryGet((IUniAgent)(((Node)(this)).graphAgent), out *(IFlowReviewAgent*)((UIntPtr)(&flowReviewAgent))))
							{
								num2 = 3;
								continue;
							}
							goto IL_00b0;
						case 0:
							if (!_runtimeOpen)
							{
								num2 = 4;
								continue;
							}
							flowOutput2 = fOn;
							goto IL_00d9;
						case 4:
							flowOutput2 = fOff;
							goto IL_00d9;
						case 5:
							{
								((Flow*)((nint)(&f)))->Call((FlowOutput)(flowOutput));
								return;
							}
							IL_00b0:
							num2 = 5;
							continue;
							IL_00d9:
							flowOutput3 = flowOutput2;
							num2 = 2;
							continue;
						}
						break;
					}
					TraceRt.E0((261124260));
					goto IL_00ce;
				})), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("Open"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0020;
					IL_0020:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					int num3 = default;
					Toggle toggle = default;
					while (true)
					{
						Toggle toggle2;
						int num4;
						switch (num2)
						{
						case 1:
							toggle2 = this;
							num4 = 1;
							if (TraceRt.On)
							{
								num3 = num4;
								toggle = toggle2;
								num2 = 2;
								continue;
							}
							goto IL_0088;
						case 2:
							toggle2 = toggle;
							num4 = TraceRt.WI((num3), (176560855));
							goto IL_0088;
						case 3:
							{
								toggle._runtimeOpen = (byte)num3 != 0;
								return;
							}
							IL_0088:
							num3 = num4;
							toggle = toggle2;
							num2 = 3;
							continue;
						}
						break;
					}
					TraceRt.E0((49567800));
					goto IL_0020;
				})), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("Close"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_007f;
					IL_007f:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					Toggle toggle = default;
					int num3 = default;
					while (true)
					{
						Toggle toggle2;
						int num4;
						switch (num2)
						{
						case 3:
							toggle2 = toggle;
							num4 = TraceRt.WI((num3), (238095396));
							goto IL_0094;
						case 0:
							toggle2 = this;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							if (TraceRt.On)
							{
								num3 = num4;
								toggle = toggle2;
								num2 = 3;
								continue;
							}
							goto IL_0094;
						case 1:
							{
								toggle._runtimeOpen = (byte)num3 != 0;
								return;
							}
							IL_0094:
							num3 = num4;
							toggle = toggle2;
							num2 = 1;
							continue;
						}
						break;
					}
					TraceRt.E0((291334606));
					goto IL_007f;
				})), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("Toggle"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 2;
						goto IL_0008;
					}
					goto IL_0020;
					IL_0020:
					num2 = 3;
					goto IL_0008;
					IL_0008:
					int num3 = default;
					Toggle toggle = default;
					while (true)
					{
						Toggle toggle2;
						int num4;
						switch (num2)
						{
						case 3:
							toggle2 = this;
							num4 = (((_runtimeOpen ? 1 : 0) == 0) ? 1 : 0);
							if (TraceRt.On)
							{
								num3 = num4;
								toggle = toggle2;
								num2 = 0;
								continue;
							}
							goto IL_009e;
						case 0:
							toggle2 = toggle;
							num4 = TraceRt.WI((num3), (160929817));
							goto IL_009e;
						case 1:
							{
								toggle._runtimeOpen = (byte)num3 != 0;
								return;
							}
							IL_009e:
							num3 = num4;
							toggle = toggle2;
							num2 = 1;
							continue;
						}
						break;
					}
					TraceRt.E0((405528392));
					goto IL_0020;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((377123377));
			goto IL_0020;
		}

		static Toggle()
		{
			Toggle.RegisterFormatter();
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
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Toggle[]>)(new ArrayFormatter<Toggle>()));
					goto IL_0042;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<Toggle[]>())
					{
						num = 3;
						continue;
					}
					goto IL_0042;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<Toggle>())
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<Toggle>)(new ToggleFormatter()));
						break;
					}
					IL_0042:
					num = 5;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Toggle? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.open, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Toggle? value)
		{
			int num = 1;
			byte b = default;
			int iD = default;
			bool flag = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0677;
				case 17:
					value = null;
					return;
				case 50:
					num = ((value == null) ? 39 : 43);
					break;
				case 32:
					value = new Toggle();
					num = ((!MemoryPackSerializer.release) ? 48 : 44);
					break;
				case 49:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_0379;
				case 2:
					value.open = flag;
					goto IL_0683;
				case 54:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0254;
				case 34:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_0379;
				case 52:
					value._grouptag = grouptag;
					goto IL_051d;
				case 40:
					value._inputPortValues = inputPortValues;
					goto IL_06a5;
				case 4:
					value.open = flag;
					goto IL_05e6;
				case 22:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_0379;
				case 6:
					value._ID = iD;
					goto IL_014d;
				case 35:
					value._inputPortValues = inputPortValues;
					goto IL_065d;
				case 48:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0910;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 12;
						break;
					}
					goto IL_0379;
				case 37:
					value._UID = uID;
					goto IL_0910;
				case 26:
					value._ID = iD;
					goto IL_08f8;
				case 5:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					goto IL_05e6;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Toggle)), ((b2)), ((b)));
					return;
				case 9:
					value.nodeIndex = num3;
					return;
				case 10:
					if (value == null)
					{
						goto IL_0176;
					}
					goto IL_0977;
				case 41:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0379;
				case 58:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0683;
				case 31:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_051d;
				case 60:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0379;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 17;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 8 : 8);
					num = 36;
					break;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_0379;
				case 55:
					num = ((b <= b2) ? 16 : 24);
					break;
				case 57:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.open;
					num3 = value.nodeIndex;
					goto IL_0489;
				case 59:
					value._name = text2;
					goto IL_029c;
				case 61:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_043e;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_0379;
				case 3:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_02fc;
				case 53:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_029c;
				case 27:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)(0) != 0;
					num3 = 0;
					goto IL_0489;
				case 15:
					value._tag = text;
					goto IL_0945;
				case 38:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_014d;
				case 39:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num3)));
					goto IL_0176;
				case 28:
					value._tag = text;
					goto IL_02fc;
				case 19:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0945;
				case 30:
					value.nodeIndex = num3;
					return;
				case 21:
					value._grouptag = grouptag;
					goto IL_0254;
				case 20:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0379;
				case 18:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_08f8;
				case 16:
					num = ((value != null) ? 57 : 27);
					break;
				case 8:
					value._UID = uID;
					goto IL_0677;
				case 25:
					value._name = text2;
					goto IL_043e;
				case 7:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_06a5;
				case 14:
					if (8 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_0379;
				case 43:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.open;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0977;
				case 47:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_065d;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0379;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 51;
						break;
					}
					goto IL_0379;
				case 51:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_0379;
				case 13:
					if (8 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_0379;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0379;
				case 56:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.open = flag;
					value.nodeIndex = num3;
					return;
				case 36:
					b2 = (byte)num2;
					num = ((b == b2) ? 50 : 55);
					break;
				case 45:
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 29;
							break;
						}
						goto IL_0379;
					}
					IL_0977:
					num = 56;
					break;
					IL_0176:
					num = 32;
					break;
					IL_08f8:
					num = 7;
					break;
					IL_0379:
					num = 10;
					break;
					IL_0910:
					num = 61;
					break;
					IL_065d:
					num = 58;
					break;
					IL_0945:
					num = 38;
					break;
					IL_014d:
					num = 47;
					break;
					IL_02fc:
					num = 18;
					break;
					IL_0677:
					num = 53;
					break;
					IL_043e:
					num = 31;
					break;
					IL_029c:
					num = 54;
					break;
					IL_0489:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 20 : 60);
						break;
					}
					goto IL_0379;
					IL_05e6:
					num = 14;
					break;
					IL_06a5:
					num = 5;
					break;
					IL_051d:
					num = 19;
					break;
					IL_0254:
					num = 3;
					break;
					IL_0683:
					num = 13;
					break;
				}
			}
		}
	}
}
