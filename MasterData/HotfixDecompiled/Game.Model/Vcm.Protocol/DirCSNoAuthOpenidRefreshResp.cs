namespace Vcm.Protocol
{
	public sealed class DirCSNoAuthOpenidRefreshResp : IMessage<DirCSNoAuthOpenidRefreshResp>, IMessage, IEquatable<DirCSNoAuthOpenidRefreshResp>, IDeepCloneable<DirCSNoAuthOpenidRefreshResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<DirCSNoAuthOpenidRefreshResp> _parser = new MessageParser<DirCSNoAuthOpenidRefreshResp>(() => new DirCSNoAuthOpenidRefreshResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<DirCSNoAuthOpenidRefreshResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(DirCmdReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DirCSNoAuthOpenidRefreshResp.Descriptor;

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
		public DirCSNoAuthOpenidRefreshResp()
		{
		}

		[DebuggerNonUserCode]
		public DirCSNoAuthOpenidRefreshResp(DirCSNoAuthOpenidRefreshResp other)
		{
			int num = 1;
			DirCSNoAuthOpenidRefreshResp dirCSNoAuthOpenidRefreshResp3 = default;
			DirCSNoAuthOpenidRefreshResp dirCSNoAuthOpenidRefreshResp = default;
			object obj = default;
			while (true)
			{
				DirCSNoAuthOpenidRefreshResp dirCSNoAuthOpenidRefreshResp2;
				object obj2;
				switch (num)
				{
				case 3:
					dirCSNoAuthOpenidRefreshResp2 = dirCSNoAuthOpenidRefreshResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					dirCSNoAuthOpenidRefreshResp2 = dirCSNoAuthOpenidRefreshResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					{
						dirCSNoAuthOpenidRefreshResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					dirCSNoAuthOpenidRefreshResp = dirCSNoAuthOpenidRefreshResp2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					dirCSNoAuthOpenidRefreshResp3 = this;
					num = 3;
				}
				else
				{
					dirCSNoAuthOpenidRefreshResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public DirCSNoAuthOpenidRefreshResp Clone()
		{
			return new DirCSNoAuthOpenidRefreshResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DirCSNoAuthOpenidRefreshResp)(this)).Equals((DirCSNoAuthOpenidRefreshResp)(other as DirCSNoAuthOpenidRefreshResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(DirCSNoAuthOpenidRefreshResp other)
		{
			int num = ((other != null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!object.Equals(((DirCSNoAuthOpenidRefreshResp)(this)).RetInfo, ((DirCSNoAuthOpenidRefreshResp)(other)).RetInfo)) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 2:
					num = ((other == this) ? 4 : 3);
					break;
				case 0:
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
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_006b;
				case 2:
					num2 ^= ((DirCSNoAuthOpenidRefreshResp)(this)).RetInfo.GetHashCode();
					goto IL_006b;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_006b:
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
						goto __obf_state_328_default;
			__obf_state_328_0:
				if (_unknownFields != null)
				{
					goto __obf_state_328_1;
				}
				return;
			__obf_state_328_default:
				if (retInfo_ != null)
				{
					goto __obf_state_328_2;
				}
				goto IL_002e;
			__obf_state_328_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DirCSNoAuthOpenidRefreshResp)(this)).RetInfo));
				goto IL_002e;
			__obf_state_328_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_002e:
				goto __obf_state_328_0;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0034;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((DirCSNoAuthOpenidRefreshResp)(this)).RetInfo))));
						goto IL_0034;
					}
					IL_0034:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DirCSNoAuthOpenidRefreshResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_329_default;
			__obf_state_329_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_329_0;
				}
				goto IL_0024;
			__obf_state_329_3:
				((RetInfo)(((DirCSNoAuthOpenidRefreshResp)(this)).RetInfo)).MergeFrom((RetInfo)(((DirCSNoAuthOpenidRefreshResp)(other)).RetInfo));
				goto IL_0024;
			__obf_state_329_0:
				if (retInfo_ == null)
				{
					goto __obf_state_329_1;
				}
				goto IL_004b;
			__obf_state_329_1:
				((DirCSNoAuthOpenidRefreshResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_004b;
			__obf_state_329_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_329_2;
			IL_004b:
				goto __obf_state_329_3;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((DirCSNoAuthOpenidRefreshResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_005b;
					case 3:
						if (retInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_005b;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DirCSNoAuthOpenidRefreshResp)(this)).RetInfo));
						break;
					case 4:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_005b:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
