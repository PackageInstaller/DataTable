namespace Vcm.Protocol
{
	public sealed class CellBoxBoardTaskData : IMessage<CellBoxBoardTaskData>, IMessage, IEquatable<CellBoxBoardTaskData>, IDeepCloneable<CellBoxBoardTaskData>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CellBoxBoardTaskData> _parser = new MessageParser<CellBoxBoardTaskData>(() => new CellBoxBoardTaskData());

		private UnknownFieldSet _unknownFields;

		public const int BoardIdFieldNumber = 1;

		private int boardId_;

		public const int InstanceIdFieldNumber = 2;

		private int instanceId_;

		public const int StarnumFieldNumber = 3;

		private int starnum_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxBoardTaskData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[91];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CellBoxBoardTaskData.Descriptor;

		[DebuggerNonUserCode]
		public int BoardId
		{
			get
			{
				return boardId_;
			}
			set
			{
				boardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InstanceId
		{
			get
			{
				return instanceId_;
			}
			set
			{
				instanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Starnum
		{
			get
			{
				return starnum_;
			}
			set
			{
				starnum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxBoardTaskData()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxBoardTaskData(CellBoxBoardTaskData other)
			: this()
		{
			boardId_ = other.boardId_;
			instanceId_ = other.instanceId_;
			starnum_ = other.starnum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxBoardTaskData Clone()
		{
			return new CellBoxBoardTaskData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CellBoxBoardTaskData)(this)).Equals((CellBoxBoardTaskData)(other as CellBoxBoardTaskData));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxBoardTaskData other)
		{
			int num = ((other != null) ? 8 : 9);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((CellBoxBoardTaskData)(this)).BoardId == ((CellBoxBoardTaskData)(other)).BoardId) ? 3 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((((CellBoxBoardTaskData)(this)).InstanceId == ((CellBoxBoardTaskData)(other)).InstanceId) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((other != this) ? 4 : 6);
					break;
				case 0:
					num = ((((CellBoxBoardTaskData)(this)).Starnum != ((CellBoxBoardTaskData)(other)).Starnum) ? 5 : 2);
					break;
				case 2:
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
				case 5:
					num2 = ExprUtility.Xor((num2), (((CellBoxBoardTaskData)(this)).BoardId.GetHashCode()));
					goto IL_00ff;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CellBoxBoardTaskData)(this)).InstanceId.GetHashCode()));
					goto IL_009a;
				case 7:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 6:
					if (((CellBoxBoardTaskData)(this)).InstanceId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009a;
				case 3:
					if (((CellBoxBoardTaskData)(this)).Starnum != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00de;
				default:
					num2 = 1;
					if (((CellBoxBoardTaskData)(this)).BoardId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00ff;
				case 0:
					{
						num2 ^= ((CellBoxBoardTaskData)(this)).Starnum.GetHashCode();
						goto IL_00de;
					}
					IL_009a:
					num = 3;
					continue;
					IL_00de:
					num = 7;
					continue;
					IL_00ff:
					num = 6;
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
						goto __obf_state_742_default;
			__obf_state_742_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardTaskData)(this)).InstanceId));
				goto IL_0095;
			__obf_state_742_default:
				if (((CellBoxBoardTaskData)(this)).BoardId != 0)
				{
					goto __obf_state_742_0;
				}
				goto IL_011b;
			__obf_state_742_4:
				if (((CellBoxBoardTaskData)(this)).Starnum != 0)
				{
					goto __obf_state_742_5;
				}
				goto IL_007f;
			__obf_state_742_3:
				if (((CellBoxBoardTaskData)(this)).InstanceId != 0)
				{
					goto __obf_state_742_2;
				}
				goto IL_0095;
			__obf_state_742_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_742_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardTaskData)(this)).BoardId));
				goto IL_011b;
			__obf_state_742_7:
				if (_unknownFields != null)
				{
					goto __obf_state_742_1;
				}
				return;
			__obf_state_742_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CellBoxBoardTaskData)(this)).Starnum));
					goto IL_007f;
				}
			IL_0095:
				goto __obf_state_742_4;
			IL_011b:
				goto __obf_state_742_3;
			IL_007f:
				goto __obf_state_742_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((CellBoxBoardTaskData)(this)).Starnum != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0036;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CellBoxBoardTaskData)(this)).BoardId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0065;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardTaskData)(this)).InstanceId))));
					goto IL_00bf;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardTaskData)(this)).Starnum))));
					goto IL_0036;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CellBoxBoardTaskData)(this)).BoardId));
					goto IL_0065;
				case 7:
					if (((CellBoxBoardTaskData)(this)).InstanceId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00bf;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0036:
					num = 2;
					continue;
					IL_00bf:
					num = 0;
					continue;
					IL_0065:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxBoardTaskData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_743_default;
			__obf_state_743_4:
				if (((CellBoxBoardTaskData)(other)).Starnum != 0)
				{
					goto __obf_state_743_1;
				}
				goto IL_00ac;
			__obf_state_743_3:
				if (((CellBoxBoardTaskData)(other)).InstanceId != 0)
				{
					goto __obf_state_743_2;
				}
				goto IL_00cf;
			__obf_state_743_default:
				if (((CellBoxBoardTaskData)(other)).BoardId != 0)
				{
					goto __obf_state_743_5;
				}
				goto IL_0065;
			__obf_state_743_2:
				((CellBoxBoardTaskData)(this)).InstanceId = (((CellBoxBoardTaskData)(other)).InstanceId);
				goto IL_00cf;
			__obf_state_743_1:
				((CellBoxBoardTaskData)(this)).Starnum = (((CellBoxBoardTaskData)(other)).Starnum);
				goto IL_00ac;
			__obf_state_743_5:
				((CellBoxBoardTaskData)(this)).BoardId = (((CellBoxBoardTaskData)(other)).BoardId);
				goto IL_0065;
			__obf_state_743_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0065:
				goto __obf_state_743_3;
			IL_00ac:
				goto __obf_state_743_0;
			IL_00cf:
				goto __obf_state_743_4;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 5:
						((CellBoxBoardTaskData)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 6);
						continue;
					case 7:
						((CellBoxBoardTaskData)(this)).Starnum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((CellBoxBoardTaskData)(this)).BoardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)16) ? 0 : 5);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						num = ((num2 == (uint)(24)) ? 7 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
