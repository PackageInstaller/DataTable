namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("养成交互事件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CultivationDisplayEventNode : TriggerNode, IMemoryPackable<CultivationDisplayEventNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CultivationDisplayEventNodeFormatter : MemoryPackFormatter<CultivationDisplayEventNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayEventNode value)
			{
				CultivationDisplayEventNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayEventNode value)
			{
				CultivationDisplayEventNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public Flow cachedFlow;

		[NonSerialized]
		public FlowOutput globalInteractOutput;

		private EventDispatcherComponent _eventDispatcherComponent;

		public EventDispatcherComponent eventDispatcherComponent
		{
			get
			{
								goto __obf_state_908_default;
				__obf_state_908_default:
					if (_eventDispatcherComponent == null)
					{
						goto __obf_state_908_1;
					}
					goto IL_0041;
				__obf_state_908_1:
					_eventDispatcherComponent = ((Entity)(((Node)(this)).ClientScene())).GetComponent<EventDispatcherComponent>();
					goto IL_0041;
				__obf_state_908_2:
					{
						return _eventDispatcherComponent;
					}
				IL_0041:
					goto __obf_state_908_2;


			}
		}

		public override bool blockOnPrepare => (byte)(1) != 0;

		static CultivationDisplayEventNode()
		{
			CultivationDisplayEventNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_909_default;
			__obf_state_909_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_909_5;
				}
				return;
			__obf_state_909_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_909_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayEventNode[]>)(new ArrayFormatter<CultivationDisplayEventNode>()));
				goto IL_0071;
			__obf_state_909_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayEventNode[]>())
				{
					goto __obf_state_909_0;
				}
				goto IL_0071;
			__obf_state_909_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayEventNode>())
				{
					goto __obf_state_909_2;
				}
				goto IL_003f;
			__obf_state_909_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayEventNode>)(new CultivationDisplayEventNodeFormatter()));
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_909_3;
			IL_0071:
				goto __obf_state_909_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayEventNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayEventNode? value)
		{
			int num = 32;
			int iD = default;
			byte b = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					value._ID = iD;
					goto IL_0378;
				case 45:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 26:
					value._name = text;
					goto IL_04ae;
				case 46:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0656;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_05b4;
				case 50:
					num = ((value != null) ? 3 : 8);
					break;
				case 30:
					value._grouptag = grouptag;
					goto IL_06e3;
				case 6:
					value._tag = text2;
					goto IL_03fb;
				case 20:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0378;
				case 40:
					value._ID = iD;
					goto IL_026f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 11;
					}
					else
					{
						num = 22;
					}
					break;
				case 4:
					value._UID = uID;
					goto IL_0346;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_05b4;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_00ff;
				case 48:
					value._name = text;
					goto IL_0442;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_05b4;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 7 : 18);
					break;
				case 49:
					value._inputPortValues = inputPortValues;
					goto IL_086f;
				case 21:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 0:
					value = new CultivationDisplayEventNode();
					num = ((!MemoryPackSerializer.release) ? 19 : 14);
					break;
				case 18:
					num = ((value == null) ? 44 : 35);
					break;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_05b4;
				case 36:
					value.nodeIndex = num2;
					return;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_05b4;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0533;
				case 41:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_06e3;
				case 47:
					value._UID = uID;
					goto IL_0533;
				case 2:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0191;
				case 29:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 55:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_026f;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_053f;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_05b4;
				case 9:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_05b4;
				case 53:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_086f;
				case 15:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0442;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_05b4;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_05b4;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_05b4;
				case 22:
					value = null;
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_05b4;
				case 7:
					num = ((b <= b2) ? 50 : 43);
					break;
				case 33:
					value._grouptag = grouptag;
					goto IL_0656;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0346;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02d8;
				case 12:
					value.nodeIndex = num2;
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 54;
						break;
					}
					goto IL_05b4;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CultivationDisplayEventNode)), ((b2)), ((b)));
					return;
				case 28:
					if (value == null)
					{
						goto IL_00ff;
					}
					goto IL_02d8;
				case 51:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_053f;
				case 38:
					value._tag = text2;
					goto IL_0191;
				case 17:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_03fb;
				case 31:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_04ae;
				case 8:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0845;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_05b4;
				case 3:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0845;
				case 54:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						if (b != 6)
						{
							num = 16;
							break;
						}
						goto IL_05b4;
					}
					IL_086f:
					num = 29;
					break;
					IL_0845:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 25);
						break;
					}
					goto IL_05b4;
					IL_04ae:
					num = 46;
					break;
					IL_0442:
					num = 41;
					break;
					IL_02d8:
					num = 21;
					break;
					IL_00ff:
					num = 0;
					break;
					IL_0346:
					num = 15;
					break;
					IL_0378:
					num = 51;
					break;
					IL_05b4:
					num = 28;
					break;
					IL_053f:
					num = 45;
					break;
					IL_0656:
					num = 2;
					break;
					IL_0191:
					num = 55;
					break;
					IL_026f:
					num = 53;
					break;
					IL_0533:
					num = 31;
					break;
					IL_03fb:
					num = 20;
					break;
					IL_06e3:
					num = 17;
					break;
				}
			}
		}
	}
}
