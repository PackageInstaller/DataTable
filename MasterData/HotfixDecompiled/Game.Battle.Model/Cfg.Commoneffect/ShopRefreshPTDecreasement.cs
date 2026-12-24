namespace Cfg.Commoneffect
{
	public sealed class ShopRefreshPTDecreasement : IMessage<ShopRefreshPTDecreasement>, IMessage, IEquatable<ShopRefreshPTDecreasement>, IDeepCloneable<ShopRefreshPTDecreasement>, IBufferMessage
	{
		private static readonly MessageParser<ShopRefreshPTDecreasement> _parser = new MessageParser<ShopRefreshPTDecreasement>(() => new ShopRefreshPTDecreasement());

		private UnknownFieldSet _unknownFields;

		public const int RefreshTimesFieldNumber = 1;

		private int refreshTimes_;

		[DebuggerNonUserCode]
		public static MessageParser<ShopRefreshPTDecreasement> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[50];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ShopRefreshPTDecreasement.Descriptor;

		[DebuggerNonUserCode]
		public int RefreshTimes
		{
			get
			{
				return refreshTimes_;
			}
			set
			{
				refreshTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ShopRefreshPTDecreasement()
		{
		}

		[DebuggerNonUserCode]
		public ShopRefreshPTDecreasement(ShopRefreshPTDecreasement other)
			: this()
		{
			refreshTimes_ = other.refreshTimes_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ShopRefreshPTDecreasement Clone()
		{
			return new ShopRefreshPTDecreasement(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).Equals((Cfg.Commoneffect.ShopRefreshPTDecreasement)(other as ShopRefreshPTDecreasement));
		}

		[DebuggerNonUserCode]
		public bool Equals(ShopRefreshPTDecreasement other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes == ((Cfg.Commoneffect.ShopRefreshPTDecreasement)(other)).RefreshTimes) ? 1 : 3);
					break;
				case 4:
					num = ((other != this) ? 2 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes.GetHashCode();
					goto IL_007b;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007b;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_007b:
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
						goto __obf_state_1121_default;
			__obf_state_1121_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1121_1;
				}
				return;
			__obf_state_1121_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes));
				goto IL_0028;
			__obf_state_1121_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1121_default:
				{
					if (((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes != 0)
					{
						goto __obf_state_1121_3;
					}
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_1121_0;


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
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes))));
					goto IL_00ae;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00ae;
					}
					IL_00ae:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ShopRefreshPTDecreasement other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1122_default;
			__obf_state_1122_default:
				if (((Cfg.Commoneffect.ShopRefreshPTDecreasement)(other)).RefreshTimes != 0)
				{
					goto __obf_state_1122_0;
				}
				goto IL_0024;
			__obf_state_1122_0:
				((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes = (((Cfg.Commoneffect.ShopRefreshPTDecreasement)(other)).RefreshTimes);
				goto IL_0024;
			__obf_state_1122_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1122_1;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((Cfg.Commoneffect.ShopRefreshPTDecreasement)(this)).RefreshTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
