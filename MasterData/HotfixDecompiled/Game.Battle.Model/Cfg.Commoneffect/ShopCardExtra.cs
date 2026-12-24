namespace Cfg.Commoneffect
{
	public sealed class ShopCardExtra : IMessage<ShopCardExtra>, IMessage, IEquatable<ShopCardExtra>, IDeepCloneable<ShopCardExtra>, IBufferMessage
	{
		private static readonly MessageParser<ShopCardExtra> _parser = new MessageParser<ShopCardExtra>(() => new ShopCardExtra());

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private int groupId_;

		public const int CountFieldNumber = 2;

		private int count_;

		[DebuggerNonUserCode]
		public static MessageParser<ShopCardExtra> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2145438344), (2145438343))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ShopCardExtra.Descriptor;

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
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ShopCardExtra()
		{
		}

		[DebuggerNonUserCode]
		public ShopCardExtra(ShopCardExtra other)
			: this()
		{
			groupId_ = other.groupId_;
			count_ = other.count_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ShopCardExtra Clone()
		{
			return new ShopCardExtra(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ShopCardExtra)(this)).Equals((Cfg.Commoneffect.ShopCardExtra)(other as ShopCardExtra));
		}

		[DebuggerNonUserCode]
		public bool Equals(ShopCardExtra other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Commoneffect.ShopCardExtra)(this)).Count != ((Cfg.Commoneffect.ShopCardExtra)(other)).Count) ? 2 : 1);
					break;
				case 0:
					num = ((other == this) ? 6 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId == ((Cfg.Commoneffect.ShopCardExtra)(other)).GroupId) ? 4 : 7);
					break;
				case 6:
					return (byte)(1) != 0;
				case 1:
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
					if (((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009f;
				case 5:
					num2 ^= ((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId.GetHashCode();
					goto IL_009f;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ShopCardExtra)(this)).Count.GetHashCode()));
					goto IL_00c5;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						if (((Cfg.Commoneffect.ShopCardExtra)(this)).Count != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00c5;
					}
					IL_00c5:
					num = 3;
					continue;
					IL_009f:
					num = 0;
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
						goto __obf_state_1073_default;
			__obf_state_1073_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1073_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId));
				goto IL_009b;
			__obf_state_1073_0:
				if (((Cfg.Commoneffect.ShopCardExtra)(this)).Count != 0)
				{
					goto __obf_state_1073_1;
				}
				goto IL_0031;
			__obf_state_1073_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1073_5;
				}
				return;
			__obf_state_1073_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ShopCardExtra)(this)).Count));
				goto IL_0031;
			__obf_state_1073_default:
				{
					if (((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId != 0)
					{
						goto __obf_state_1073_4;
					}
					goto IL_009b;
				}
			IL_009b:
				goto __obf_state_1073_0;
			IL_0031:
				goto __obf_state_1073_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId));
					goto IL_0041;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ShopCardExtra)(this)).Count))));
					goto IL_008b;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Commoneffect.ShopCardExtra)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_008b;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0041;
					}
					IL_0041:
					num = 0;
					continue;
					IL_008b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ShopCardExtra other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1074_default;
			__obf_state_1074_1:
				((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId = (((Cfg.Commoneffect.ShopCardExtra)(other)).GroupId);
				goto IL_0065;
			__obf_state_1074_0:
				((Cfg.Commoneffect.ShopCardExtra)(this)).Count = (((Cfg.Commoneffect.ShopCardExtra)(other)).Count);
				goto IL_009b;
			__obf_state_1074_default:
				if (((Cfg.Commoneffect.ShopCardExtra)(other)).GroupId != 0)
				{
					goto __obf_state_1074_1;
				}
				goto IL_0065;
			__obf_state_1074_3:
				if (((Cfg.Commoneffect.ShopCardExtra)(other)).Count != 0)
				{
					goto __obf_state_1074_0;
				}
				goto IL_009b;
			__obf_state_1074_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0065:
				goto __obf_state_1074_3;
			IL_009b:
				goto __obf_state_1074_2;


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
					case 2:
						((Cfg.Commoneffect.ShopCardExtra)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 1:
						((Cfg.Commoneffect.ShopCardExtra)(this)).GroupId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 4 : 2);
						continue;
					case 4:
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
