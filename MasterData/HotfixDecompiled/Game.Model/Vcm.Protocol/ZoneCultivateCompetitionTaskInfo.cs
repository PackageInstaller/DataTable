namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCompetitionTaskInfo : IMessage<ZoneCultivateCompetitionTaskInfo>, IMessage, IEquatable<ZoneCultivateCompetitionTaskInfo>, IDeepCloneable<ZoneCultivateCompetitionTaskInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCompetitionTaskInfo> _parser = new MessageParser<ZoneCultivateCompetitionTaskInfo>(() => new ZoneCultivateCompetitionTaskInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int CompleteFieldNumber = 2;

		private int complete_;

		public const int DescriptionFieldNumber = 3;

		private string description_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCompetitionTaskInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCompetitionTaskInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Complete
		{
			get
			{
				return complete_;
			}
			set
			{
				complete_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Description
		{
			get
			{
				return description_;
			}
			set
			{
				description_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompetitionTaskInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompetitionTaskInfo(ZoneCultivateCompetitionTaskInfo other)
			: this()
		{
			id_ = other.id_;
			complete_ = other.complete_;
			description_ = other.description_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCompetitionTaskInfo Clone()
		{
			return new ZoneCultivateCompetitionTaskInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCompetitionTaskInfo)(this)).Equals((ZoneCultivateCompetitionTaskInfo)(other as ZoneCultivateCompetitionTaskInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCompetitionTaskInfo other)
		{
			int num = ((other != null) ? 9 : 6);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((ZoneCultivateCompetitionTaskInfo)(this)).Id != ((ZoneCultivateCompetitionTaskInfo)(other)).Id) ? 2 : 8);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other != this) ? 4 : 5);
					break;
				case 1:
					num = ((!(((ZoneCultivateCompetitionTaskInfo)(this)).Description != ((ZoneCultivateCompetitionTaskInfo)(other)).Description)) ? 7 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((((ZoneCultivateCompetitionTaskInfo)(this)).Complete != ((ZoneCultivateCompetitionTaskInfo)(other)).Complete) ? 3 : 1);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCompetitionTaskInfo)(this)).Complete.GetHashCode()));
					goto IL_0145;
				case 6:
					if (((ZoneCultivateCompetitionTaskInfo)(this)).Complete != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0145;
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateCompetitionTaskInfo)(this)).Id.GetHashCode()));
					goto IL_0090;
				case 0:
					num2 ^= ((ZoneCultivateCompetitionTaskInfo)(this)).Description.GetHashCode();
					goto IL_0067;
				case 4:
					if (((ZoneCultivateCompetitionTaskInfo)(this)).Description.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0067;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateCompetitionTaskInfo)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0090;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0145:
					num = 4;
					continue;
					IL_0067:
					num = 1;
					continue;
					IL_0090:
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
						goto __obf_state_616_default;
			__obf_state_616_5:
				if (((ZoneCultivateCompetitionTaskInfo)(this)).Complete != 0)
				{
					goto __obf_state_616_7;
				}
				goto IL_0160;
			__obf_state_616_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCompetitionTaskInfo)(this)).Complete));
				goto IL_0160;
			__obf_state_616_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCompetitionTaskInfo)(this)).Id));
				goto IL_0056;
			__obf_state_616_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_616_default:
				if (((ZoneCultivateCompetitionTaskInfo)(this)).Id != 0)
				{
					goto __obf_state_616_6;
				}
				goto IL_0056;
			__obf_state_616_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneCultivateCompetitionTaskInfo)(this)).Description));
				goto IL_0155;
			__obf_state_616_1:
				if (_unknownFields != null)
				{
					goto __obf_state_616_3;
				}
				return;
			__obf_state_616_2:
				{
					if (((ZoneCultivateCompetitionTaskInfo)(this)).Description.Length != 0)
					{
						goto __obf_state_616_0;
					}
					goto IL_0155;
				}
			IL_0155:
				goto __obf_state_616_1;
			IL_0160:
				goto __obf_state_616_2;
			IL_0056:
				goto __obf_state_616_5;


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
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCompetitionTaskInfo)(this)).Complete));
					goto IL_0049;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCompetitionTaskInfo)(this)).Id));
					goto IL_0031;
				case 5:
					if (((ZoneCultivateCompetitionTaskInfo)(this)).Complete != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0049;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((ZoneCultivateCompetitionTaskInfo)(this)).Description));
					goto IL_016b;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (((ZoneCultivateCompetitionTaskInfo)(this)).Description.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_016b;
				default:
					{
						num2 = 0;
						if (((ZoneCultivateCompetitionTaskInfo)(this)).Id != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0031;
					}
					IL_0031:
					num = 5;
					continue;
					IL_016b:
					num = 4;
					continue;
					IL_0049:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCompetitionTaskInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_617_default;
			__obf_state_617_1:
				if (((ZoneCultivateCompetitionTaskInfo)(other)).Complete != 0)
				{
					goto __obf_state_617_0;
				}
				goto IL_002f;
			__obf_state_617_default:
				if (((ZoneCultivateCompetitionTaskInfo)(other)).Id != 0)
				{
					goto __obf_state_617_6;
				}
				goto IL_0068;
			__obf_state_617_2:
				((ZoneCultivateCompetitionTaskInfo)(this)).Description = (string)(((ZoneCultivateCompetitionTaskInfo)(other)).Description);
				goto IL_00ab;
			__obf_state_617_6:
				((ZoneCultivateCompetitionTaskInfo)(this)).Id = (((ZoneCultivateCompetitionTaskInfo)(other)).Id);
				goto IL_0068;
			__obf_state_617_4:
				if (((ZoneCultivateCompetitionTaskInfo)(other)).Description.Length != 0)
				{
					goto __obf_state_617_2;
				}
				goto IL_00ab;
			__obf_state_617_0:
				((ZoneCultivateCompetitionTaskInfo)(this)).Complete = (((ZoneCultivateCompetitionTaskInfo)(other)).Complete);
				goto IL_002f;
			__obf_state_617_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ab:
				goto __obf_state_617_3;
			IL_002f:
				goto __obf_state_617_4;
			IL_0068:
				goto __obf_state_617_1;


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
					case 4:
						num = ((num2 != (uint)(26)) ? 3 : 5);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					default:
						num = ((num2 != (uint)8) ? 7 : 2);
						continue;
					case 2:
						((ZoneCultivateCompetitionTaskInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)16) ? 4 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivateCompetitionTaskInfo)(this)).Description = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						((ZoneCultivateCompetitionTaskInfo)(this)).Complete = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
