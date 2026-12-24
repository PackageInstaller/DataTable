namespace Cfg
{
	public sealed class StoryCmdNode : IMessage<StoryCmdNode>, IMessage, IEquatable<StoryCmdNode>, IDeepCloneable<StoryCmdNode>, IBufferMessage
	{
		private static readonly MessageParser<StoryCmdNode> _parser = new MessageParser<StoryCmdNode>(() => new StoryCmdNode());

		private UnknownFieldSet _unknownFields;

		public const int NodeIDFieldNumber = 1;

		private int nodeID_;

		public const int ExclusionGroupFieldNumber = 2;

		private int exclusionGroup_;

		public const int CmdFieldNumber = 3;

		private int cmd_;

		public const int ArgsFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_args_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> args_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<StoryCmdNode> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(StoryCmdReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryCmdNode.Descriptor;

		[DebuggerNonUserCode]
		public int NodeID
		{
			get
			{
				return nodeID_;
			}
			set
			{
				nodeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExclusionGroup
		{
			get
			{
				return exclusionGroup_;
			}
			set
			{
				exclusionGroup_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Cmd
		{
			get
			{
				return cmd_;
			}
			set
			{
				cmd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> Args => args_;

		[DebuggerNonUserCode]
		public StoryCmdNode()
		{
		}

		[DebuggerNonUserCode]
		public StoryCmdNode(StoryCmdNode other)
			: this()
		{
			nodeID_ = other.nodeID_;
			exclusionGroup_ = other.exclusionGroup_;
			cmd_ = other.cmd_;
			args_ = ((RepeatedField<int>)(other.args_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryCmdNode Clone()
		{
			return new StoryCmdNode(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryCmdNode)(this)).Equals((StoryCmdNode)(other as StoryCmdNode));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryCmdNode other)
		{
			int num = ((other != null) ? 0 : 8);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 1 : 4);
					break;
				case 3:
					num = (((RepeatedField<int>)(args_)).Equals((RepeatedField<int>)(other.args_)) ? 9 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 10:
					num = ((((StoryCmdNode)(this)).Cmd != ((StoryCmdNode)(other)).Cmd) ? 7 : 3);
					break;
				case 11:
					num = ((((StoryCmdNode)(this)).ExclusionGroup != ((StoryCmdNode)(other)).ExclusionGroup) ? 5 : 10);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((StoryCmdNode)(this)).NodeID != ((StoryCmdNode)(other)).NodeID) ? 6 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= args_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 3:
					num2 ^= ((StoryCmdNode)(this)).NodeID.GetHashCode();
					goto IL_0031;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((StoryCmdNode)(this)).ExclusionGroup.GetHashCode();
					goto IL_00c6;
				case 5:
					if (((StoryCmdNode)(this)).ExclusionGroup != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c6;
				case 1:
					if (((StoryCmdNode)(this)).Cmd != 0)
					{
						num = 7;
						continue;
					}
					goto IL_011b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((StoryCmdNode)(this)).NodeID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0031;
				case 7:
					{
						num2 ^= ((StoryCmdNode)(this)).Cmd.GetHashCode();
						goto IL_011b;
					}
					IL_0031:
					num = 5;
					continue;
					IL_011b:
					num = 0;
					continue;
					IL_00c6:
					num = 1;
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
						goto __obf_state_6_default;
			__obf_state_6_0:
				if (((StoryCmdNode)(this)).Cmd != 0)
				{
					goto __obf_state_6_7;
				}
				goto IL_014e;
			__obf_state_6_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryCmdNode)(this)).Cmd));
				goto IL_014e;
			__obf_state_6_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_6_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryCmdNode)(this)).ExclusionGroup));
				goto IL_008c;
			__obf_state_6_1:
				((RepeatedField<int>)(args_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_args_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_6_4;
				}
				return;
			__obf_state_6_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryCmdNode)(this)).NodeID));
				goto IL_0039;
			__obf_state_6_default:
				if (((StoryCmdNode)(this)).NodeID != 0)
				{
					goto __obf_state_6_3;
				}
				goto IL_0039;
			__obf_state_6_5:
				{
					if (((StoryCmdNode)(this)).ExclusionGroup != 0)
					{
						goto __obf_state_6_6;
					}
					goto IL_008c;
				}
			IL_0039:
				goto __obf_state_6_5;
			IL_014e:
				goto __obf_state_6_1;
			IL_008c:
				goto __obf_state_6_0;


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
				case 6:
					num2 += ((RepeatedField<int>)(args_)).CalculateSize((FieldCodec<int>)(_repeated_args_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((StoryCmdNode)(this)).NodeID));
					goto IL_00dd;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((StoryCmdNode)(this)).ExclusionGroup != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0197;
				case 1:
					if (((StoryCmdNode)(this)).Cmd != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f3;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((StoryCmdNode)(this)).ExclusionGroup))));
					goto IL_0197;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((StoryCmdNode)(this)).Cmd))))));
					goto IL_00f3;
				default:
					{
						num2 = 0;
						if (((StoryCmdNode)(this)).NodeID != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00dd;
					}
					IL_00dd:
					num = 5;
					continue;
					IL_00f3:
					num = 6;
					continue;
					IL_0197:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryCmdNode other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_7_default;
			__obf_state_7_0:
				if (((StoryCmdNode)(other)).Cmd != 0)
				{
					goto __obf_state_7_1;
				}
				goto IL_0071;
			__obf_state_7_5:
				((StoryCmdNode)(this)).NodeID = (((StoryCmdNode)(other)).NodeID);
				goto IL_00c5;
			__obf_state_7_1:
				((StoryCmdNode)(this)).Cmd = (((StoryCmdNode)(other)).Cmd);
				goto IL_0071;
			__obf_state_7_default:
				if (((StoryCmdNode)(other)).NodeID != 0)
				{
					goto __obf_state_7_5;
				}
				goto IL_00c5;
			__obf_state_7_2:
				if (((StoryCmdNode)(other)).ExclusionGroup != 0)
				{
					goto __obf_state_7_4;
				}
				goto IL_00ba;
			__obf_state_7_4:
				((StoryCmdNode)(this)).ExclusionGroup = (((StoryCmdNode)(other)).ExclusionGroup);
				goto IL_00ba;
			__obf_state_7_3:
				{
					((RepeatedField<int>)(args_)).Add((IEnumerable<int>)(other.args_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ba:
				goto __obf_state_7_0;
			IL_0071:
				goto __obf_state_7_3;
			IL_00c5:
				goto __obf_state_7_2;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 7:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 9:
						num = ((num2 == (uint)(24)) ? 4 : 6);
						continue;
					case 4:
						((StoryCmdNode)(this)).Cmd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_00d5;
						}
						num = 0;
						continue;
					case 8:
						if (num2 == (uint)34)
						{
							goto IL_0046;
						}
						goto IL_00d5;
					case 2:
						((RepeatedField<int>)(args_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_args_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					default:
						num = ((num2 > (uint)16) ? 9 : 7);
						continue;
					case 0:
						((StoryCmdNode)(this)).ExclusionGroup = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((StoryCmdNode)(this)).NodeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							if (num2 != (uint)32)
							{
								num = 8;
								continue;
							}
							goto IL_0046;
						}
						IL_00d5:
						num = 1;
						continue;
						IL_0046:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
