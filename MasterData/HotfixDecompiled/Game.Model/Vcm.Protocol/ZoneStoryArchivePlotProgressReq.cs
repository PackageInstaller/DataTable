namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchivePlotProgressReq : IMessage<ZoneStoryArchivePlotProgressReq>, IMessage, IEquatable<ZoneStoryArchivePlotProgressReq>, IDeepCloneable<ZoneStoryArchivePlotProgressReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchivePlotProgressReq> _parser = new MessageParser<ZoneStoryArchivePlotProgressReq>(() => new ZoneStoryArchivePlotProgressReq());

		private UnknownFieldSet _unknownFields;

		public const int ModuleFieldNumber = 1;

		private int module_;

		public const int Para1FieldNumber = 2;

		private int para1_;

		public const int Para2FieldNumber = 3;

		private int para2_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchivePlotProgressReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchivePlotProgressReq.Descriptor;

		[DebuggerNonUserCode]
		public int Module
		{
			get
			{
				return module_;
			}
			set
			{
				module_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Para1
		{
			get
			{
				return para1_;
			}
			set
			{
				para1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Para2
		{
			get
			{
				return para2_;
			}
			set
			{
				para2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchivePlotProgressReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchivePlotProgressReq(ZoneStoryArchivePlotProgressReq other)
			: this()
		{
			module_ = other.module_;
			para1_ = other.para1_;
			para2_ = other.para2_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchivePlotProgressReq Clone()
		{
			return new ZoneStoryArchivePlotProgressReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchivePlotProgressReq)(this)).Equals((ZoneStoryArchivePlotProgressReq)(other as ZoneStoryArchivePlotProgressReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchivePlotProgressReq other)
		{
			int num = ((other == null) ? 9 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneStoryArchivePlotProgressReq)(this)).Module == ((ZoneStoryArchivePlotProgressReq)(other)).Module) ? 2 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 7 : 3);
					break;
				case 4:
					num = ((((ZoneStoryArchivePlotProgressReq)(this)).Para2 != ((ZoneStoryArchivePlotProgressReq)(other)).Para2) ? 0 : 1);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneStoryArchivePlotProgressReq)(this)).Para1 != ((ZoneStoryArchivePlotProgressReq)(other)).Para1) ? 8 : 4);
					break;
				case 7:
					return (byte)(1) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneStoryArchivePlotProgressReq)(this)).Module != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002e;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneStoryArchivePlotProgressReq)(this)).Module.GetHashCode();
					goto IL_002e;
				case 4:
					if (((ZoneStoryArchivePlotProgressReq)(this)).Para2 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_008c;
				case 1:
					num2 ^= ((ZoneStoryArchivePlotProgressReq)(this)).Para1.GetHashCode();
					goto IL_00a4;
				case 5:
					if (((ZoneStoryArchivePlotProgressReq)(this)).Para1 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a4;
				case 7:
					{
						num2 ^= ((ZoneStoryArchivePlotProgressReq)(this)).Para2.GetHashCode();
						goto IL_008c;
					}
					IL_00a4:
					num = 4;
					continue;
					IL_008c:
					num = 6;
					continue;
					IL_002e:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_1120_default;
			__obf_state_1120_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchivePlotProgressReq)(this)).Para1));
				goto IL_00bc;
			__obf_state_1120_2:
				if (((ZoneStoryArchivePlotProgressReq)(this)).Para1 != 0)
				{
					goto __obf_state_1120_1;
				}
				goto IL_00bc;
			__obf_state_1120_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1120_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchivePlotProgressReq)(this)).Module));
				goto IL_0089;
			__obf_state_1120_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1120_6;
				}
				return;
			__obf_state_1120_default:
				if (((ZoneStoryArchivePlotProgressReq)(this)).Module != 0)
				{
					goto __obf_state_1120_4;
				}
				goto IL_0089;
			__obf_state_1120_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneStoryArchivePlotProgressReq)(this)).Para2));
				goto IL_00dc;
			__obf_state_1120_3:
				{
					if (((ZoneStoryArchivePlotProgressReq)(this)).Para2 != 0)
					{
						goto __obf_state_1120_7;
					}
					goto IL_00dc;
				}
			IL_00dc:
				goto __obf_state_1120_0;
			IL_00bc:
				goto __obf_state_1120_3;
			IL_0089:
				goto __obf_state_1120_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((ZoneStoryArchivePlotProgressReq)(this)).Para2 != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0041;
				case 5:
					if (((ZoneStoryArchivePlotProgressReq)(this)).Para1 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchivePlotProgressReq)(this)).Para2));
					goto IL_0041;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((ZoneStoryArchivePlotProgressReq)(this)).Module != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0098;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchivePlotProgressReq)(this)).Para1))));
					goto IL_0039;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneStoryArchivePlotProgressReq)(this)).Module));
					goto IL_0098;
				case 6:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0039:
					num = 3;
					continue;
					IL_0098:
					num = 5;
					continue;
					IL_0041:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchivePlotProgressReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1121_default;
			__obf_state_1121_1:
				if (((ZoneStoryArchivePlotProgressReq)(other)).Para1 != 0)
				{
					goto __obf_state_1121_5;
				}
				goto IL_0078;
			__obf_state_1121_6:
				((ZoneStoryArchivePlotProgressReq)(this)).Para2 = (((ZoneStoryArchivePlotProgressReq)(other)).Para2);
				goto IL_0080;
			__obf_state_1121_2:
				if (((ZoneStoryArchivePlotProgressReq)(other)).Para2 != 0)
				{
					goto __obf_state_1121_6;
				}
				goto IL_0080;
			__obf_state_1121_5:
				((ZoneStoryArchivePlotProgressReq)(this)).Para1 = (((ZoneStoryArchivePlotProgressReq)(other)).Para1);
				goto IL_0078;
			__obf_state_1121_default:
				if (((ZoneStoryArchivePlotProgressReq)(other)).Module != 0)
				{
					goto __obf_state_1121_4;
				}
				goto IL_0049;
			__obf_state_1121_4:
				((ZoneStoryArchivePlotProgressReq)(this)).Module = (((ZoneStoryArchivePlotProgressReq)(other)).Module);
				goto IL_0049;
			__obf_state_1121_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_1121_1;
			IL_0078:
				goto __obf_state_1121_2;
			IL_0080:
				goto __obf_state_1121_0;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 6:
						((ZoneStoryArchivePlotProgressReq)(this)).Para2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)(24)) ? 7 : 6);
						continue;
					case 4:
						((ZoneStoryArchivePlotProgressReq)(this)).Para1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 1 : 4);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 2:
						((ZoneStoryArchivePlotProgressReq)(this)).Module = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
