namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpMatchNotify : IMessage<ZoneFightPvpMatchNotify>, IMessage, IEquatable<ZoneFightPvpMatchNotify>, IDeepCloneable<ZoneFightPvpMatchNotify>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpMatchNotify> _parser = new MessageParser<ZoneFightPvpMatchNotify>(() => new ZoneFightPvpMatchNotify());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpMatchNotify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpMatchNotify.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpMatchNotify()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpMatchNotify(ZoneFightPvpMatchNotify other)
		{
			int num = 1;
			ZoneFightPvpMatchNotify zoneFightPvpMatchNotify3 = default;
			ZoneFightPvpMatchNotify zoneFightPvpMatchNotify = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvpMatchNotify zoneFightPvpMatchNotify2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneFightPvpMatchNotify2 = zoneFightPvpMatchNotify3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneFightPvpMatchNotify2 = zoneFightPvpMatchNotify3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						zoneFightPvpMatchNotify.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFightPvpMatchNotify = zoneFightPvpMatchNotify2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFightPvpMatchNotify3 = this;
					num = 3;
				}
				else
				{
					zoneFightPvpMatchNotify3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpMatchNotify Clone()
		{
			return new ZoneFightPvpMatchNotify(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpMatchNotify)(this)).Equals((ZoneFightPvpMatchNotify)(other as ZoneFightPvpMatchNotify));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpMatchNotify other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (object.Equals(((ZoneFightPvpMatchNotify)(this)).RetInfo, ((ZoneFightPvpMatchNotify)(other)).RetInfo) ? 3 : 5);
					break;
				case 1:
					num = ((other != this) ? 4 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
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
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0040;
				case 0:
					num2 ^= ((ZoneFightPvpMatchNotify)(this)).RetInfo.GetHashCode();
					goto IL_0040;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0040:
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
						goto __obf_state_1062_default;
			__obf_state_1062_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1062_0;
				}
				goto IL_0040;
			__obf_state_1062_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1062_2;
				}
				return;
			__obf_state_1062_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvpMatchNotify)(this)).RetInfo));
				goto IL_0040;
			__obf_state_1062_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0040:
				goto __obf_state_1062_1;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_004d;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvpMatchNotify)(this)).RetInfo))));
						goto IL_004d;
					}
					IL_004d:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpMatchNotify other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1063_default;
			__obf_state_1063_3:
				((RetInfo)(((ZoneFightPvpMatchNotify)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPvpMatchNotify)(other)).RetInfo));
				goto IL_0095;
			__obf_state_1063_4:
				((ZoneFightPvpMatchNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0089;
			__obf_state_1063_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1063_0;
				}
				goto IL_0095;
			__obf_state_1063_0:
				if (retInfo_ == null)
				{
					goto __obf_state_1063_4;
				}
				goto IL_0089;
			__obf_state_1063_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0095:
				goto __obf_state_1063_2;
			IL_0089:
				goto __obf_state_1063_3;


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
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 0:
						((ZoneFightPvpMatchNotify)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0095;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvpMatchNotify)(this)).RetInfo));
						break;
					case 3:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0095;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 2);
						continue;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0095:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
