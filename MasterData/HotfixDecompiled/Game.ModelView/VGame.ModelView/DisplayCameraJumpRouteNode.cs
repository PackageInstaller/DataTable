namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Display镜头跳转路由", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("b40000", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayCameraJumpRouteNode : TriggerNode, IMemoryPackable<DisplayCameraJumpRouteNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayCameraJumpRouteNodeFormatter : MemoryPackFormatter<DisplayCameraJumpRouteNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayCameraJumpRouteNode value)
			{
				DisplayCameraJumpRouteNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayCameraJumpRouteNode value)
			{
				DisplayCameraJumpRouteNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("出口数量", 0)]
		[fsSerializeAs("outputCount")]
		[MemoryPackOrder(0)]
		public int outputCount = 3;

		[NonSerialized]
		public FlowOutput[] slotOutputs;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static DisplayCameraJumpRouteNode()
		{
			DisplayCameraJumpRouteNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_951_default;
			__obf_state_951_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_951_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_951_5;
				}
				return;
			__obf_state_951_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayCameraJumpRouteNode>())
				{
					goto __obf_state_951_4;
				}
				goto IL_006b;
			__obf_state_951_3:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayCameraJumpRouteNode[]>())
				{
					goto __obf_state_951_2;
				}
				goto IL_0063;
			__obf_state_951_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayCameraJumpRouteNode>)(new DisplayCameraJumpRouteNodeFormatter()));
				goto IL_006b;
			__obf_state_951_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayCameraJumpRouteNode[]>)(new ArrayFormatter<DisplayCameraJumpRouteNode>()));
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_951_0;
			IL_006b:
				goto __obf_state_951_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayCameraJumpRouteNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.outputCount, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayCameraJumpRouteNode? value)
		{
			int num = 55;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_06ca;
				case 39:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_062e;
				case 10:
					value = new DisplayCameraJumpRouteNode();
					num = (MemoryPackSerializer.release ? 15 : 11);
					break;
				case 48:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_053d;
				case 24:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.outputCount = num2;
					value.nodeIndex = num3;
					return;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_04df;
				case 18:
					value._UID = uID;
					goto IL_022a;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 57;
						break;
					}
					goto IL_04df;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.outputCount;
					num3 = value.nodeIndex;
					goto IL_04c7;
				case 9:
					value._grouptag = grouptag;
					goto IL_062e;
				case 14:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0473;
				case 52:
					b2 = (byte)num4;
					num = ((b != b2) ? 0 : 13);
					break;
				case 45:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0801;
				case 54:
					value._ID = iD;
					goto IL_08f9;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.outputCount;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0467;
				case 0:
					num = ((b > b2) ? 59 : 41);
					break;
				case 4:
					if (value != null)
					{
						goto IL_0467;
					}
					goto IL_084c;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 36;
						break;
					}
					num4 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 52;
					break;
				case 12:
					value._ID = iD;
					goto IL_06ca;
				case 59:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayCameraJumpRouteNode)), ((b2)), ((b)));
					return;
				case 22:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_063a;
				case 21:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_09c2;
				case 53:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0357;
				case 3:
					value._UID = uID;
					goto IL_02f5;
				case 7:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_08f9;
				case 27:
					value._name = text;
					goto IL_0357;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 60;
						break;
					}
					goto IL_04df;
				case 46:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 13:
					num = ((value == null) ? 44 : 37);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 17;
						break;
					}
					goto IL_04df;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_04df;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_04df;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 61;
						break;
					}
					goto IL_04df;
				case 36:
					value = null;
					return;
				case 30:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_065f;
				case 57:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_04df;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 8;
						break;
					}
					goto IL_04df;
				case 51:
					value._tag = text2;
					goto IL_0801;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_084c;
				case 28:
					value.nodeIndex = num3;
					return;
				case 15:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_022a;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 20;
						break;
					}
					goto IL_04df;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_065f;
				case 49:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0871;
				case 47:
					if (8 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 35:
					value._grouptag = grouptag;
					goto IL_09c2;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_04df;
				case 2:
					value._name = text;
					goto IL_0473;
				case 50:
					if (7 <= b)
					{
						num = 6;
						break;
					}
					goto IL_01d3;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_04df;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_04df;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_04df;
				case 61:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_04df;
				case 23:
					value.nodeIndex = num3;
					return;
				case 41:
					num = ((value != null) ? 40 : 32);
					break;
				case 6:
					value.outputCount = num2;
					goto IL_01d3;
				case 60:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 56;
						break;
					}
					goto IL_04df;
				case 33:
					value._tag = text2;
					goto IL_063a;
				case 11:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_02f5;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_053d;
				case 25:
					value.outputCount = num2;
					goto IL_0871;
				case 32:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = ExprUtility.Multiply((-1691519837), (0));
						inputPortValues = null;
						num2 = 0;
						num3 = 0;
						goto IL_04c7;
					}
					IL_022a:
					num = 53;
					break;
					IL_084c:
					num = 10;
					break;
					IL_01d3:
					num = 46;
					break;
					IL_0467:
					num = 24;
					break;
					IL_0871:
					num = 47;
					break;
					IL_08f9:
					num = 30;
					break;
					IL_04df:
					num = 4;
					break;
					IL_0801:
					num = 7;
					break;
					IL_065f:
					num = 49;
					break;
					IL_06ca:
					num = 48;
					break;
					IL_0473:
					num = 39;
					break;
					IL_02f5:
					num = 14;
					break;
					IL_04c7:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 29 : 43);
						break;
					}
					goto IL_04df;
					IL_0357:
					num = 21;
					break;
					IL_053d:
					num = 50;
					break;
					IL_09c2:
					num = 45;
					break;
					IL_063a:
					num = 1;
					break;
					IL_062e:
					num = 22;
					break;
				}
			}
		}
	}
}
