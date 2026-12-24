namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[MemoryPackable(GenerateType.Object)]
	[DoNotList]
	[Game.Base.UniScript.CanvasCore.Design.Description("Please resolve the MissingNode issue by either replacing the node, importing the missing node type, or refactoring the type in GraphRefactor.", "")]
	public sealed class MissingNode : Node, IMissingRecoverable, IMemoryPackable<MissingNode>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MissingNodeFormatter : MemoryPackFormatter<MissingNode>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingNode value)
			{
				MissingNode.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MissingNode value)
			{
				MissingNode.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MissingNode?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_missingType")]
		[MemoryPackOrder(0)]
		private long _missingType;

		[fsSerializeAs("_missingTypeName")]
		[MemoryPackOrder(1)]
		private string _missingTypeName;

		[fsSerializeAs("_recoveryState")]
		[MemoryPackOrder(2)]
		private string _recoveryState;

		long IMissingRecoverable.missingType
		{
			get
			{
				return _missingType;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0056;
				IL_0056:
				num = 0;
				goto IL_0008;
				IL_0008:
				long num2 = default;
				MissingNode missingNode = default;
				while (true)
				{
					MissingNode missingNode2;
					long num3;
					switch (num)
					{
					case 0:
						missingNode2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							missingNode = missingNode2;
							num = 2;
							continue;
						}
						goto IL_0083;
					case 2:
						missingNode2 = missingNode;
						num3 = TraceRt.WL((num2), (440029369));
						goto IL_0083;
					case 1:
						{
							missingNode._missingType = num2;
							return;
						}
						IL_0083:
						num2 = num3;
						missingNode = missingNode2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((91680420), ((int)(value ^ (value >> 32))));
				goto IL_0056;
			}
		}

		string IMissingRecoverable.missingTypeName
		{
			get
			{
				return _missingTypeName;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0034;
				IL_0034:
				num = 3;
				goto IL_0008;
				IL_0008:
				object obj = default;
				MissingNode missingNode = default;
				while (true)
				{
					MissingNode missingNode2;
					object obj2;
					switch (num)
					{
					case 3:
						missingNode2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingNode = missingNode2;
							num = 0;
							continue;
						}
						goto IL_007a;
					case 0:
						missingNode2 = missingNode;
						obj2 = obj;
						TraceRt.WO((obj2), (525322802));
						goto IL_007a;
					case 1:
						{
							missingNode._missingTypeName = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						missingNode = missingNode2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((437636095));
				goto IL_0034;
			}
		}

		string IMissingRecoverable.recoveryState
		{
			get
			{
				return _recoveryState;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0060;
				IL_0060:
				num = 0;
				goto IL_0008;
				IL_0008:
				MissingNode missingNode = default;
				object obj = default;
				while (true)
				{
					MissingNode missingNode2;
					object obj2;
					switch (num)
					{
					case 1:
						missingNode2 = missingNode;
						obj2 = obj;
						TraceRt.WO((obj2), (369089234));
						goto IL_007a;
					case 0:
						missingNode2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							missingNode = missingNode2;
							num = 1;
							continue;
						}
						goto IL_007a;
					case 2:
						{
							missingNode._recoveryState = (string)obj;
							return;
						}
						IL_007a:
						obj = obj2;
						missingNode = missingNode2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((352843254));
				goto IL_0060;
			}
		}

		public override string name => ((string)("Missing Node")).FormatError();

		public override Type outConnectionType => null;

		public override int maxInConnections => ExprUtility.Multiply((-1691519837), (0));

		public override int maxOutConnections => 0;

		public override bool allowAsPrime => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override bool canSelfConnect => (byte)(0) != 0;

		public override Alignment2x2 commentsAlignment => (Alignment2x2)2;

		public override Alignment2x2 iconAlignment => (Alignment2x2)ExprUtility.Multiply((-1691519837), (0));

		static MissingNode()
		{
			MissingNode.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_249_default;
			__obf_state_249_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingNode>())
				{
					goto __obf_state_249_0;
				}
				goto IL_0034;
			__obf_state_249_2:
				if (!MemoryPackFormatterProvider.IsRegistered<MissingNode[]>())
				{
					goto __obf_state_249_1;
				}
				return;
			__obf_state_249_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingNode>)(new MissingNodeFormatter()));
				goto IL_0034;
			__obf_state_249_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MissingNode[]>)(new ArrayFormatter<MissingNode>()));
					return;
				}
			IL_0034:
				goto __obf_state_249_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MissingNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._ID, in value._missingType);
			writer.WriteString(value._missingTypeName);
			writer.WriteString(value._recoveryState);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MissingNode? value)
		{
			int num = 56;
			byte b = default;
			int iD = default;
			long missingType = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string missingTypeName = default;
			string recoveryState = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0117;
				case 27:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_030e;
				case 40:
					if (value == null)
					{
						goto IL_0445;
					}
					goto IL_0790;
				case 15:
					value = new MissingNode();
					num = ((!MemoryPackSerializer.release) ? 25 : 4);
					break;
				case 23:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0864;
				case 19:
					value._ID = iD;
					goto IL_0238;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_0117;
				case 2:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._missingType = missingType;
					value._missingTypeName = missingTypeName;
					value._recoveryState = recoveryState;
					return;
				case 37:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_03ed;
				case 0:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0285;
				case 51:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					missingType = ExprUtility.Multiply((-1691519837), (0));
					missingTypeName = null;
					recoveryState = null;
					goto IL_06ef;
				case 18:
					value._missingType = missingType;
					goto IL_082f;
				case 26:
					value = null;
					return;
				case 48:
					num = ((value != null) ? 59 : 51);
					break;
				case 21:
					value._recoveryState = recoveryState;
					return;
				case 58:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0117;
				case 52:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MissingNode)), ((b2)), ((b)));
					return;
				case 50:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 61:
					value._grouptag = grouptag;
					goto IL_05c9;
				case 54:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_0117;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0117;
				case 49:
					value._missingTypeName = missingTypeName;
					goto IL_06be;
				case 57:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 44;
						break;
					}
					goto IL_0117;
				case 38:
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 7;
						break;
					}
					goto IL_0117;
				case 10:
					value._UID = uID;
					goto IL_06fa;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_08dd;
				case 25:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_06fa;
				case 41:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0790;
				case 47:
					value._ID = iD;
					goto IL_0285;
				case 32:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_087c;
				case 22:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, long>(out *(int*)((UIntPtr)(&iD)), out *(long*)((UIntPtr)(&missingType)));
					missingTypeName = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0445;
				case 1:
					value._name = text;
					goto IL_03ed;
				case 13:
					value._tag = text2;
					goto IL_030e;
				case 29:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 34;
						break;
					}
					goto IL_0117;
				case 20:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0706;
				case 46:
					b2 = (byte)num2;
					num = ((b != b2) ? 33 : 28);
					break;
				case 7:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 8;
					goto IL_0117;
				case 24:
					if (8 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 16:
					if (2 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0640;
				case 39:
					value._grouptag = grouptag;
					goto IL_087c;
				case 8:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0817;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 6)
					{
						num = 57;
						break;
					}
					goto IL_0117;
				case 55:
					value._missingType = missingType;
					goto IL_0817;
				case 36:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_0117;
				case 28:
					num = ((value != null) ? 41 : 22);
					break;
				case 5:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0238;
				case 33:
					num = ((b <= b2) ? 48 : 52);
					break;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&missingType)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_0117;
				case 30:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 54;
						break;
					}
					goto IL_0117;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 8 : 8);
						num = 46;
					}
					else
					{
						num = 26;
					}
					break;
				case 34:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 30;
						break;
					}
					goto IL_0117;
				case 9:
					value._tag = text2;
					goto IL_0864;
				case 12:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_0117;
				case 59:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					missingType = value._missingType;
					missingTypeName = value._missingTypeName;
					recoveryState = value._recoveryState;
					goto IL_06ef;
				case 45:
					value._recoveryState = recoveryState;
					return;
				case 43:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_05c9;
				case 3:
					value._UID = uID;
					goto IL_08dd;
				case 6:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_082f;
				case 31:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_06be;
				case 60:
					value._name = text;
					goto IL_0640;
				case 44:
					recoveryState = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 8)
					{
					}
					goto IL_0117;
				case 53:
					{
						value._missingTypeName = missingTypeName;
						goto IL_0706;
					}
					IL_0238:
					num = 8;
					break;
					IL_05c9:
					num = 23;
					break;
					IL_0117:
					num = 40;
					break;
					IL_0864:
					num = 5;
					break;
					IL_082f:
					num = 20;
					break;
					IL_06ef:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 12 : 58);
						break;
					}
					goto IL_0117;
					IL_030e:
					num = 0;
					break;
					IL_0817:
					num = 31;
					break;
					IL_0640:
					num = 32;
					break;
					IL_0790:
					num = 2;
					break;
					IL_0285:
					num = 6;
					break;
					IL_0706:
					num = 50;
					break;
					IL_0445:
					num = 15;
					break;
					IL_087c:
					num = 27;
					break;
					IL_03ed:
					num = 43;
					break;
					IL_08dd:
					num = 37;
					break;
					IL_06fa:
					num = 16;
					break;
					IL_06be:
					num = 24;
					break;
				}
			}
		}
	}
}
