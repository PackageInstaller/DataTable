namespace Vcm.Protocol
{
	public sealed class ZoneCultivateExpandLogicReq : IMessage<ZoneCultivateExpandLogicReq>, IMessage, IEquatable<ZoneCultivateExpandLogicReq>, IDeepCloneable<ZoneCultivateExpandLogicReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateExpandLogicReq> _parser = new MessageParser<ZoneCultivateExpandLogicReq>(() => new ZoneCultivateExpandLogicReq());

		private UnknownFieldSet _unknownFields;

		public const int LogicIdFieldNumber = 1;

		private int logicId_;

		public const int InstanceIdFieldNumber = 3;

		private int instanceId_;

		public const int AutoCompleteSkipTwoStoryFieldNumber = 2;

		private bool autoCompleteSkipTwoStory_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateExpandLogicReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[107];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateExpandLogicReq.Descriptor;

		[DebuggerNonUserCode]
		public int LogicId
		{
			get
			{
				return logicId_;
			}
			set
			{
				logicId_ = value;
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
		public bool AutoCompleteSkipTwoStory
		{
			get
			{
				return autoCompleteSkipTwoStory_;
			}
			set
			{
				autoCompleteSkipTwoStory_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExpandLogicReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExpandLogicReq(ZoneCultivateExpandLogicReq other)
			: this()
		{
			logicId_ = other.logicId_;
			instanceId_ = other.instanceId_;
			autoCompleteSkipTwoStory_ = other.autoCompleteSkipTwoStory_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateExpandLogicReq Clone()
		{
			return new ZoneCultivateExpandLogicReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateExpandLogicReq)(this)).Equals((ZoneCultivateExpandLogicReq)(other as ZoneCultivateExpandLogicReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateExpandLogicReq other)
		{
			int num = ((other == null) ? 7 : 8);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((ZoneCultivateExpandLogicReq)(this)).InstanceId != ((ZoneCultivateExpandLogicReq)(other)).InstanceId) ? 4 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneCultivateExpandLogicReq)(this)).AutoCompleteSkipTwoStory != ((ZoneCultivateExpandLogicReq)(other)).AutoCompleteSkipTwoStory) ? 9 : 3);
					break;
				case 8:
					num = ((other != this) ? 6 : 1);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					num = ((((ZoneCultivateExpandLogicReq)(this)).LogicId == ((ZoneCultivateExpandLogicReq)(other)).LogicId) ? 5 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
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
				case 3:
					num2 ^= ((ZoneCultivateExpandLogicReq)(this)).AutoCompleteSkipTwoStory.GetHashCode();
					goto IL_0120;
				case 5:
					if (((ZoneCultivateExpandLogicReq)(this)).AutoCompleteSkipTwoStory)
					{
						num = 3;
						continue;
					}
					goto IL_0120;
				case 7:
					num2 ^= ((ZoneCultivateExpandLogicReq)(this)).InstanceId.GetHashCode();
					goto IL_0054;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((ZoneCultivateExpandLogicReq)(this)).LogicId.GetHashCode();
					goto IL_005c;
				default:
					num2 = 1;
					if (((ZoneCultivateExpandLogicReq)(this)).LogicId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005c;
				case 2:
					{
						if (((ZoneCultivateExpandLogicReq)(this)).InstanceId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0054;
					}
					IL_0120:
					num = 4;
					continue;
					IL_005c:
					num = 2;
					continue;
					IL_0054:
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
						goto __obf_state_768_default;
			__obf_state_768_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_768_5:
				if (((ZoneCultivateExpandLogicReq)(this)).InstanceId != 0)
				{
					goto __obf_state_768_3;
				}
				goto IL_013f;
			__obf_state_768_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateExpandLogicReq)(this)).LogicId));
				goto IL_0134;
			__obf_state_768_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateExpandLogicReq)(this)).InstanceId));
				goto IL_013f;
			__obf_state_768_4:
				if (_unknownFields != null)
				{
					goto __obf_state_768_6;
				}
				return;
			__obf_state_768_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateExpandLogicReq)(this)).AutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0);
				goto IL_008c;
			__obf_state_768_2:
				if (((ZoneCultivateExpandLogicReq)(this)).AutoCompleteSkipTwoStory)
				{
					goto __obf_state_768_7;
				}
				goto IL_008c;
			__obf_state_768_default:
				{
					if (((ZoneCultivateExpandLogicReq)(this)).LogicId != 0)
					{
						goto __obf_state_768_1;
					}
					goto IL_0134;
				}
			IL_008c:
				goto __obf_state_768_5;
			IL_013f:
				goto __obf_state_768_4;
			IL_0134:
				goto __obf_state_768_2;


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
				case 4:
					if (((ZoneCultivateExpandLogicReq)(this)).InstanceId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0031;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateExpandLogicReq)(this)).LogicId))))));
					goto IL_0153;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00f9;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateExpandLogicReq)(this)).InstanceId));
					goto IL_0031;
				case 6:
					if (((ZoneCultivateExpandLogicReq)(this)).AutoCompleteSkipTwoStory)
					{
						num = 1;
						continue;
					}
					goto IL_00f9;
				default:
					num2 = 0;
					if (((ZoneCultivateExpandLogicReq)(this)).LogicId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0153;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0031:
					num = 6;
					continue;
					IL_00f9:
					num = 5;
					continue;
					IL_0153:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateExpandLogicReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_769_default;
			__obf_state_769_4:
				if (((ZoneCultivateExpandLogicReq)(other)).AutoCompleteSkipTwoStory)
				{
					goto __obf_state_769_5;
				}
				goto IL_00e3;
			__obf_state_769_3:
				if (((ZoneCultivateExpandLogicReq)(other)).InstanceId != 0)
				{
					goto __obf_state_769_2;
				}
				goto IL_002f;
			__obf_state_769_6:
				((ZoneCultivateExpandLogicReq)(this)).LogicId = (((ZoneCultivateExpandLogicReq)(other)).LogicId);
				goto IL_00d8;
			__obf_state_769_2:
				((ZoneCultivateExpandLogicReq)(this)).InstanceId = (((ZoneCultivateExpandLogicReq)(other)).InstanceId);
				goto IL_002f;
			__obf_state_769_default:
				if (((ZoneCultivateExpandLogicReq)(other)).LogicId != 0)
				{
					goto __obf_state_769_6;
				}
				goto IL_00d8;
			__obf_state_769_5:
				((ZoneCultivateExpandLogicReq)(this)).AutoCompleteSkipTwoStory = ((((ZoneCultivateExpandLogicReq)(other)).AutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00e3;
			__obf_state_769_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d8:
				goto __obf_state_769_3;
			IL_00e3:
				goto __obf_state_769_1;
			IL_002f:
				goto __obf_state_769_4;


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
					default:
						num = ((num2 == (uint)8) ? 1 : 7);
						continue;
					case 2:
						((ZoneCultivateExpandLogicReq)(this)).InstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ZoneCultivateExpandLogicReq)(this)).AutoCompleteSkipTwoStory = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 7:
						num = ((num2 == (uint)16) ? 6 : 4);
						continue;
					case 4:
						num = ((num2 != (uint)(24)) ? 3 : 2);
						continue;
					case 1:
						((ZoneCultivateExpandLogicReq)(this)).LogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
