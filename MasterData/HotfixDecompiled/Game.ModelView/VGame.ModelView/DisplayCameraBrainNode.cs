namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Display主相机", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("b40000", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayCameraBrainNode : TriggerNode, IMemoryPackable<DisplayCameraBrainNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayCameraBrainNodeFormatter : MemoryPackFormatter<DisplayCameraBrainNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayCameraBrainNode value)
			{
				DisplayCameraBrainNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayCameraBrainNode value)
			{
				DisplayCameraBrainNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("虚拟相机过渡方式", 0)]
		[fsSerializeAs("blendStyle")]
		[MemoryPackOrder(0)]
		public CinemachineBlendDefinition.Style blendStyle;

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public bool blendOverridden;

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public CinemachineBlendDefinition.Style originalBlendStyle;

		[NonSerialized]
		[fsIgnore]
		[MemoryPackIgnore]
		public CinemachineBrain overriddenBrain;

		static DisplayCameraBrainNode()
		{
			DisplayCameraBrainNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_950_default;
			__obf_state_950_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CinemachineBlendDefinition.Style>)(new UnmanagedFormatter<CinemachineBlendDefinition.Style>()));
				return;
			__obf_state_950_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayCameraBrainNode[]>)(new ArrayFormatter<DisplayCameraBrainNode>()));
				goto IL_0063;
			__obf_state_950_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00d8;
			__obf_state_950_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CinemachineBlendDefinition.Style>())
				{
					goto __obf_state_950_3;
				}
				return;
			__obf_state_950_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayCameraBrainNode>)(new DisplayCameraBrainNodeFormatter()));
				goto IL_005b;
			__obf_state_950_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayCameraBrainNode>())
				{
					goto __obf_state_950_2;
				}
				goto IL_005b;
			__obf_state_950_6:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayCameraBrainNode[]>())
				{
					goto __obf_state_950_7;
				}
				goto IL_0063;
			__obf_state_950_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_950_4;
					}
					goto IL_00d8;
				}
			IL_00d8:
				goto __obf_state_950_1;
			IL_0063:
				goto __obf_state_950_5;
			IL_005b:
				goto __obf_state_950_6;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayCameraBrainNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.blendStyle, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayCameraBrainNode? value)
		{
			int num = 56;
			byte b = default;
			int iD = default;
			int num2 = default;
			CinemachineBlendDefinition.Style style = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_04e5;
				case 22:
					value._ID = iD;
					goto IL_03c3;
				case 28:
					if (value == null)
					{
						goto IL_0350;
					}
					goto IL_08b5;
				case 9:
					value.nodeIndex = num2;
					return;
				case 29:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0887;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_066a;
				case 19:
					value._UID = uID;
					goto IL_04e5;
				case 31:
					value.blendStyle = style;
					goto IL_0620;
				case 39:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 45:
					b2 = (byte)num3;
					num = ((b != b2) ? 0 : 6);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_066a;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 14;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 45;
					break;
				case 57:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_08e7;
				case 27:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_03c3;
				case 46:
					value._UID = uID;
					goto IL_0368;
				case 20:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					goto IL_04c0;
				case 58:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0547;
				case 40:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					style = (CinemachineBlendDefinition.Style)(0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0448;
				case 3:
					num = ((value == null) ? 40 : 24);
					break;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_066a;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_0887;
				case 44:
					value.nodeIndex = num2;
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					if (b != 7)
					{
						num = 13;
						break;
					}
					goto IL_066a;
				case 23:
					value._grouptag = grouptag;
					goto IL_09d4;
				case 17:
					value = new DisplayCameraBrainNode();
					num = (MemoryPackSerializer.release ? 33 : 47);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_066a;
				case 30:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0117;
				case 43:
					value._ID = iD;
					goto IL_039d;
				case 6:
					num = ((value != null) ? 49 : 51);
					break;
				case 54:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0525;
				case 18:
					if (8 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 38:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01ec;
				case 15:
					value._grouptag = grouptag;
					goto IL_0525;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_066a;
				case 41:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.blendStyle = style;
					value.nodeIndex = num2;
					return;
				case 0:
					num = ((b > b2) ? 52 : 3);
					break;
				case 47:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0368;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_066a;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_066a;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_066a;
				case 2:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_039d;
				case 52:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayCameraBrainNode)), ((b2)), ((b)));
					return;
				case 34:
					value._tag = text2;
					goto IL_01ec;
				case 61:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_066a;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_066a;
				case 49:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					style = value.blendStyle;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_08b5;
				case 48:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0620;
				case 1:
					value._name = text;
					goto IL_06ae;
				case 24:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					style = value.blendStyle;
					num2 = value.nodeIndex;
					goto IL_0448;
				case 35:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_06ae;
				case 32:
					value._name = text;
					goto IL_08e7;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_066a;
				case 5:
					value.blendStyle = style;
					goto IL_04c0;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style, int>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0350;
				case 42:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_09d4;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_066a;
				case 50:
					value._tag = text2;
					goto IL_0117;
				case 59:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_066a;
				case 14:
					value = null;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_066a;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_0547;
				case 4:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<CinemachineBlendDefinition.Style>(out *(CinemachineBlendDefinition.Style*)((UIntPtr)(&style)));
						if (b != 7)
						{
							num = 16;
							break;
						}
						goto IL_066a;
					}
					IL_0448:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 59);
						break;
					}
					goto IL_066a;
					IL_0620:
					num = 39;
					break;
					IL_06ae:
					num = 54;
					break;
					IL_0547:
					num = 20;
					break;
					IL_04c0:
					num = 18;
					break;
					IL_0368:
					num = 57;
					break;
					IL_066a:
					num = 28;
					break;
					IL_08e7:
					num = 42;
					break;
					IL_01ec:
					num = 27;
					break;
					IL_04e5:
					num = 35;
					break;
					IL_0525:
					num = 38;
					break;
					IL_0887:
					num = 48;
					break;
					IL_039d:
					num = 29;
					break;
					IL_08b5:
					num = 41;
					break;
					IL_0117:
					num = 2;
					break;
					IL_09d4:
					num = 30;
					break;
					IL_0350:
					num = 17;
					break;
					IL_03c3:
					num = 58;
					break;
				}
			}
		}
	}
}
