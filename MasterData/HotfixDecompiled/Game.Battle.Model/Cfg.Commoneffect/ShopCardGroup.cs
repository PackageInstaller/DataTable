namespace Cfg.Commoneffect
{
	public sealed class ShopCardGroup : IMessage<ShopCardGroup>, IMessage, IEquatable<ShopCardGroup>, IDeepCloneable<ShopCardGroup>, IBufferMessage
	{
		private static readonly MessageParser<ShopCardGroup> _parser = new MessageParser<ShopCardGroup>(() => new ShopCardGroup());

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private int groupId_;

		[DebuggerNonUserCode]
		public static MessageParser<ShopCardGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ShopCardGroup.Descriptor;

		[DebuggerNonUserCode]
		public int GroupId
		{
			get
			{
				return groupId_;
			}
			set
			{
				groupId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ShopCardGroup()
		{
		}

		[DebuggerNonUserCode]
		public ShopCardGroup(ShopCardGroup other)
			: this()
		{
			groupId_ = other.groupId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ShopCardGroup Clone()
		{
			return new ShopCardGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ShopCardGroup)(this)).Equals((Cfg.Commoneffect.ShopCardGroup)(other as ShopCardGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(ShopCardGroup other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 3 : 5);
					break;
				case 3:
					num = ((((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId == ((Cfg.Commoneffect.ShopCardGroup)(other)).GroupId) ? 0 : 2);
					break;
				case 0:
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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0075;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					{
						num2 ^= ((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId.GetHashCode();
						goto IL_0075;
					}
					IL_0075:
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
						goto __obf_state_1071_default;
			__obf_state_1071_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1071_3;
				}
				return;
			__obf_state_1071_default:
				if (((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId != 0)
				{
					goto __obf_state_1071_2;
				}
				goto IL_0067;
			__obf_state_1071_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId));
				goto IL_0067;
			__obf_state_1071_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0067:
				goto __obf_state_1071_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId))));
					goto IL_003c;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_003c;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_003c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ShopCardGroup other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1072_default;
			__obf_state_1072_default:
				if (((Cfg.Commoneffect.ShopCardGroup)(other)).GroupId != 0)
				{
					goto __obf_state_1072_2;
				}
				goto IL_0059;
			__obf_state_1072_2:
				((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId = (((Cfg.Commoneffect.ShopCardGroup)(other)).GroupId);
				goto IL_0059;
			__obf_state_1072_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1072_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((Cfg.Commoneffect.ShopCardGroup)(this)).GroupId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
