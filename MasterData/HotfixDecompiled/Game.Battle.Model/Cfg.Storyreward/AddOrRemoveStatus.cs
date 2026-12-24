namespace Cfg.Storyreward
{
	public sealed class AddOrRemoveStatus : IMessage<AddOrRemoveStatus>, IMessage, IEquatable<AddOrRemoveStatus>, IDeepCloneable<AddOrRemoveStatus>, IBufferMessage
	{
		private static readonly MessageParser<AddOrRemoveStatus> _parser = new MessageParser<AddOrRemoveStatus>(() => new AddOrRemoveStatus());

		private UnknownFieldSet _unknownFields;

		public const int StatusIDFieldNumber = 1;

		private int statusID_;

		public const int AddOrRemoveFieldNumber = 2;

		private bool addOrRemove_;

		public const int ShowOrderFieldNumber = 3;

		private int showOrder_;

		public const int IpIdFieldNumber = 4;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<AddOrRemoveStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryrewardReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyreward.AddOrRemoveStatus.Descriptor;

		[DebuggerNonUserCode]
		public int StatusID
		{
			get
			{
				return statusID_;
			}
			set
			{
				statusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool AddOrRemove
		{
			get
			{
				return addOrRemove_;
			}
			set
			{
				addOrRemove_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowOrder
		{
			get
			{
				return showOrder_;
			}
			set
			{
				showOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AddOrRemoveStatus()
		{
		}

		[DebuggerNonUserCode]
		public AddOrRemoveStatus(AddOrRemoveStatus other)
			: this()
		{
			statusID_ = other.statusID_;
			addOrRemove_ = other.addOrRemove_;
			showOrder_ = other.showOrder_;
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AddOrRemoveStatus Clone()
		{
			return new AddOrRemoveStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyreward.AddOrRemoveStatus)(this)).Equals((Cfg.Storyreward.AddOrRemoveStatus)(other as AddOrRemoveStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(AddOrRemoveStatus other)
		{
			int num = ((other == null) ? 10 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 4 : 8);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId != ((Cfg.Storyreward.AddOrRemoveStatus)(other)).IpId) ? 7 : 3);
					break;
				case 11:
					num = ((((Cfg.Storyreward.AddOrRemoveStatus)(this)).AddOrRemove == ((Cfg.Storyreward.AddOrRemoveStatus)(other)).AddOrRemove) ? 9 : 6);
					break;
				case 8:
					return (byte)(1) != 0;
				case 9:
					num = ((((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder == ((Cfg.Storyreward.AddOrRemoveStatus)(other)).ShowOrder) ? 1 : 0);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID == ((Cfg.Storyreward.AddOrRemoveStatus)(other)).StatusID) ? 11 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_011a;
				case 7:
					if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder != 0)
					{
						num = 4;
						continue;
					}
					goto IL_006b;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId.GetHashCode()));
					goto IL_010e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_010e;
				case 5:
					num2 ^= ((Cfg.Storyreward.AddOrRemoveStatus)(this)).AddOrRemove.GetHashCode();
					goto IL_0038;
				case 0:
					if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).AddOrRemove)
					{
						num = 5;
						continue;
					}
					goto IL_0038;
				case 4:
					num2 ^= ((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder.GetHashCode();
					goto IL_006b;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 ^= ((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID.GetHashCode();
						goto IL_011a;
					}
					IL_011a:
					num = 0;
					continue;
					IL_0038:
					num = 7;
					continue;
					IL_006b:
					num = 8;
					continue;
					IL_010e:
					num = 2;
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
						goto __obf_state_412_default;
			__obf_state_412_8:
				if (_unknownFields != null)
				{
					goto __obf_state_412_4;
				}
				return;
			__obf_state_412_9:
				if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).AddOrRemove)
				{
					goto __obf_state_412_0;
				}
				goto IL_0134;
			__obf_state_412_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Storyreward.AddOrRemoveStatus)(this)).AddOrRemove ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0134;
			__obf_state_412_default:
				if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID != 0)
				{
					goto __obf_state_412_3;
				}
				goto IL_00a0;
			__obf_state_412_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder));
				goto IL_0036;
			__obf_state_412_6:
				if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_412_1;
				}
				goto IL_00eb;
			__obf_state_412_7:
				if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder != 0)
				{
					goto __obf_state_412_5;
				}
				goto IL_0036;
			__obf_state_412_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID));
				goto IL_00a0;
			__obf_state_412_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId));
				goto IL_00eb;
			__obf_state_412_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00eb:
				goto __obf_state_412_8;
			IL_0036:
				goto __obf_state_412_6;
			IL_0134:
				goto __obf_state_412_7;
			IL_00a0:
				goto __obf_state_412_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0129;
				case 8:
					if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).AddOrRemove)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder))));
					goto IL_0074;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_014a;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					if (((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0074;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId));
					goto IL_014a;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID));
					goto IL_0129;
				case 0:
					{
						num2 += 2;
						goto IL_0046;
					}
					IL_0129:
					num = 8;
					continue;
					IL_0046:
					num = 9;
					continue;
					IL_014a:
					num = 2;
					continue;
					IL_0074:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AddOrRemoveStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_413_default;
			__obf_state_413_2:
				if (((Cfg.Storyreward.AddOrRemoveStatus)(other)).AddOrRemove)
				{
					goto __obf_state_413_4;
				}
				goto IL_00e0;
			__obf_state_413_7:
				((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder = (((Cfg.Storyreward.AddOrRemoveStatus)(other)).ShowOrder);
				goto IL_00d5;
			__obf_state_413_6:
				((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID = (((Cfg.Storyreward.AddOrRemoveStatus)(other)).StatusID);
				goto IL_008d;
			__obf_state_413_5:
				if (((Cfg.Storyreward.AddOrRemoveStatus)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_413_0;
				}
				goto IL_00eb;
			__obf_state_413_4:
				((Cfg.Storyreward.AddOrRemoveStatus)(this)).AddOrRemove = ((((Cfg.Storyreward.AddOrRemoveStatus)(other)).AddOrRemove ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00e0;
			__obf_state_413_default:
				if (((Cfg.Storyreward.AddOrRemoveStatus)(other)).StatusID != 0)
				{
					goto __obf_state_413_6;
				}
				goto IL_008d;
			__obf_state_413_0:
				((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Storyreward.AddOrRemoveStatus)(other)).IpId);
				goto IL_00eb;
			__obf_state_413_8:
				if (((Cfg.Storyreward.AddOrRemoveStatus)(other)).ShowOrder != 0)
				{
					goto __obf_state_413_7;
				}
				goto IL_00d5;
			__obf_state_413_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d5:
				goto __obf_state_413_5;
			IL_00e0:
				goto __obf_state_413_8;
			IL_00eb:
				goto __obf_state_413_1;
			IL_008d:
				goto __obf_state_413_2;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 6:
						num = ((num2 != (uint)(24)) ? 1 : 8);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 7:
						((Cfg.Storyreward.AddOrRemoveStatus)(this)).AddOrRemove = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 > (uint)16) ? 6 : 2);
						continue;
					case 8:
						((Cfg.Storyreward.AddOrRemoveStatus)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 == (uint)16)
						{
							num = 7;
							continue;
						}
						goto IL_0130;
					case 0:
						((Cfg.Storyreward.AddOrRemoveStatus)(this)).StatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 == (uint)32)
						{
							num = 9;
							continue;
						}
						goto IL_0130;
					case 9:
						((Cfg.Storyreward.AddOrRemoveStatus)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						{
							num = ((num2 != (uint)8) ? 10 : 0);
							continue;
						}
						IL_0130:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
