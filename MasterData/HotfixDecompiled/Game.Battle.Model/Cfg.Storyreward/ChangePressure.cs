namespace Cfg.Storyreward
{
	public sealed class ChangePressure : IMessage<ChangePressure>, IMessage, IEquatable<ChangePressure>, IDeepCloneable<ChangePressure>, IBufferMessage
	{
		private static readonly MessageParser<ChangePressure> _parser = new MessageParser<ChangePressure>(() => new ChangePressure());

		private UnknownFieldSet _unknownFields;

		public const int ChangeValueFieldNumber = 1;

		private int changeValue_;

		public const int ShowOrderFieldNumber = 2;

		private int showOrder_;

		public const int IpIdFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		[DebuggerNonUserCode]
		public static MessageParser<ChangePressure> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryrewardReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyreward.ChangePressure.Descriptor;

		[DebuggerNonUserCode]
		public int ChangeValue
		{
			get
			{
				return changeValue_;
			}
			set
			{
				changeValue_ = value;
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
		public ChangePressure()
		{
		}

		[DebuggerNonUserCode]
		public ChangePressure(ChangePressure other)
			: this()
		{
			changeValue_ = other.changeValue_;
			showOrder_ = other.showOrder_;
			ipId_ = other.ipId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ChangePressure Clone()
		{
			return new ChangePressure(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyreward.ChangePressure)(this)).Equals((Cfg.Storyreward.ChangePressure)(other as ChangePressure));
		}

		[DebuggerNonUserCode]
		public bool Equals(ChangePressure other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.Storyreward.ChangePressure)(this)).ShowOrder == ((Cfg.Storyreward.ChangePressure)(other)).ShowOrder) ? 6 : 7);
					break;
				case 2:
					return (byte)(1) != 0;
				case 8:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Storyreward.ChangePressure)(this)).IpId != ((Cfg.Storyreward.ChangePressure)(other)).IpId) ? 9 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 4 : 2);
					break;
				case 4:
					num = ((((Cfg.Storyreward.ChangePressure)(this)).ChangeValue == ((Cfg.Storyreward.ChangePressure)(other)).ChangeValue) ? 5 : 8);
					break;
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
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					if (((Cfg.Storyreward.ChangePressure)(this)).ShowOrder != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0055;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Storyreward.ChangePressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_0074;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyreward.ChangePressure)(this)).IpId.GetHashCode()));
					goto IL_0074;
				default:
					num2 = 1;
					if (((Cfg.Storyreward.ChangePressure)(this)).ChangeValue != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0137;
				case 1:
					num2 ^= ((Cfg.Storyreward.ChangePressure)(this)).ChangeValue.GetHashCode();
					goto IL_0137;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Storyreward.ChangePressure)(this)).ShowOrder.GetHashCode()));
						goto IL_0055;
					}
					IL_0137:
					num = 2;
					continue;
					IL_0074:
					num = 4;
					continue;
					IL_0055:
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
						goto __obf_state_409_default;
			__obf_state_409_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.ChangePressure)(this)).ShowOrder));
				goto IL_0059;
			__obf_state_409_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_409_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyreward.ChangePressure)(this)).ChangeValue));
				goto IL_015b;
			__obf_state_409_6:
				if (((Cfg.Storyreward.ChangePressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_409_2;
				}
				goto IL_0145;
			__obf_state_409_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Storyreward.ChangePressure)(this)).IpId));
				goto IL_0145;
			__obf_state_409_4:
				if (_unknownFields != null)
				{
					goto __obf_state_409_7;
				}
				return;
			__obf_state_409_default:
				if (((Cfg.Storyreward.ChangePressure)(this)).ChangeValue != 0)
				{
					goto __obf_state_409_1;
				}
				goto IL_015b;
			__obf_state_409_0:
				{
					if (((Cfg.Storyreward.ChangePressure)(this)).ShowOrder != 0)
					{
						goto __obf_state_409_3;
					}
					goto IL_0059;
				}
			IL_015b:
				goto __obf_state_409_0;
			IL_0059:
				goto __obf_state_409_6;
			IL_0145:
				goto __obf_state_409_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.ChangePressure)(this)).ShowOrder))))));
					goto IL_0190;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyreward.ChangePressure)(this)).ChangeValue))))));
					goto IL_0156;
				case 2:
					if (((Cfg.Storyreward.ChangePressure)(this)).ShowOrder != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0190;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Storyreward.ChangePressure)(this)).IpId))));
					goto IL_013c;
				case 5:
					if (((Cfg.Storyreward.ChangePressure)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_013c;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Storyreward.ChangePressure)(this)).ChangeValue != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0156;
					}
					IL_0190:
					num = 5;
					continue;
					IL_013c:
					num = 3;
					continue;
					IL_0156:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ChangePressure other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_410_default;
			__obf_state_410_6:
				((Cfg.Storyreward.ChangePressure)(this)).ChangeValue = (((Cfg.Storyreward.ChangePressure)(other)).ChangeValue);
				goto IL_0034;
			__obf_state_410_1:
				((Cfg.Storyreward.ChangePressure)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Storyreward.ChangePressure)(other)).IpId);
				goto IL_0054;
			__obf_state_410_default:
				if (((Cfg.Storyreward.ChangePressure)(other)).ChangeValue != 0)
				{
					goto __obf_state_410_6;
				}
				goto IL_0034;
			__obf_state_410_4:
				if (((Cfg.Storyreward.ChangePressure)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_410_1;
				}
				goto IL_0054;
			__obf_state_410_0:
				if (((Cfg.Storyreward.ChangePressure)(other)).ShowOrder != 0)
				{
					goto __obf_state_410_2;
				}
				goto IL_0084;
			__obf_state_410_2:
				((Cfg.Storyreward.ChangePressure)(this)).ShowOrder = (((Cfg.Storyreward.ChangePressure)(other)).ShowOrder);
				goto IL_0084;
			__obf_state_410_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_410_5;
			IL_0084:
				goto __obf_state_410_4;
			IL_0034:
				goto __obf_state_410_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)16) ? 7 : 5);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)(24)) ? 4 : 6);
						continue;
					case 7:
						((Cfg.Storyreward.ChangePressure)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						((Cfg.Storyreward.ChangePressure)(this)).ChangeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Storyreward.ChangePressure)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
