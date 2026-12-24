namespace Cfg.Logiccondition
{
	public sealed class ConditionVtuberUnlockRP : IMessage<ConditionVtuberUnlockRP>, IMessage, IEquatable<ConditionVtuberUnlockRP>, IDeepCloneable<ConditionVtuberUnlockRP>, IBufferMessage
	{
		private static readonly MessageParser<ConditionVtuberUnlockRP> _parser = new MessageParser<ConditionVtuberUnlockRP>(() => new ConditionVtuberUnlockRP());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int MustUnlockRPFieldNumber = 2;

		private bool mustUnlockRP_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionVtuberUnlockRP> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[28];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionVtuberUnlockRP.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool MustUnlockRP
		{
			get
			{
				return mustUnlockRP_;
			}
			set
			{
				mustUnlockRP_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionVtuberUnlockRP()
		{
		}

		[DebuggerNonUserCode]
		public ConditionVtuberUnlockRP(ConditionVtuberUnlockRP other)
			: this()
		{
			ipID_ = other.ipID_;
			mustUnlockRP_ = other.mustUnlockRP_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionVtuberUnlockRP Clone()
		{
			return new ConditionVtuberUnlockRP(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).Equals((Cfg.Logiccondition.ConditionVtuberUnlockRP)(other as ConditionVtuberUnlockRP));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionVtuberUnlockRP other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP != ((Cfg.Logiccondition.ConditionVtuberUnlockRP)(other)).MustUnlockRP) ? 7 : 4);
					break;
				case 0:
					num = ((other == this) ? 6 : 1);
					break;
				case 1:
					num = ((((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID == ((Cfg.Logiccondition.ConditionVtuberUnlockRP)(other)).IpID) ? 5 : 3);
					break;
				case 6:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_00d4;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID.GetHashCode()));
					goto IL_00d4;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP.GetHashCode();
					goto IL_0083;
				case 1:
					{
						if (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP)
						{
							num = 2;
							continue;
						}
						goto IL_0083;
					}
					IL_0083:
					num = 3;
					continue;
					IL_00d4:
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				default:
					if (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID));
					break;
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP ? ((byte)1) : ((byte)0))) != 0);
					goto IL_009b;
				case 2:
					{
						if (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP)
						{
							num = 1;
							continue;
						}
						goto IL_009b;
					}
					IL_009b:
					num = 0;
					continue;
				}
				num = 2;
			}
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
				case 5:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0044;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP)
					{
						num = 5;
						continue;
					}
					goto IL_0044;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID))));
					goto IL_0069;
				default:
					{
						num2 = 0;
						if (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 2;
							continue;
						}
						goto IL_0069;
					}
					IL_0044:
					num = 3;
					continue;
					IL_0069:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionVtuberUnlockRP other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_779_default;
			__obf_state_779_0:
				((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP = ((((Cfg.Logiccondition.ConditionVtuberUnlockRP)(other)).MustUnlockRP ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0029;
			__obf_state_779_default:
				if (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_779_1;
				}
				goto IL_0088;
			__obf_state_779_1:
				((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Logiccondition.ConditionVtuberUnlockRP)(other)).IpID);
				goto IL_0088;
			__obf_state_779_4:
				if (((Cfg.Logiccondition.ConditionVtuberUnlockRP)(other)).MustUnlockRP)
				{
					goto __obf_state_779_0;
				}
				goto IL_0029;
			__obf_state_779_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_779_2;
			IL_0088:
				goto __obf_state_779_4;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 4:
						((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					case 1:
						((Cfg.Logiccondition.ConditionVtuberUnlockRP)(this)).MustUnlockRP = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						num = ((num2 == (uint)16) ? 1 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
