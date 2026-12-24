namespace Vcm.Protocol
{
	public sealed class ZoneLadderSetGloryMemoryResp : IMessage<ZoneLadderSetGloryMemoryResp>, IMessage, IEquatable<ZoneLadderSetGloryMemoryResp>, IDeepCloneable<ZoneLadderSetGloryMemoryResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneLadderSetGloryMemoryResp> _parser = new MessageParser<ZoneLadderSetGloryMemoryResp>(() => new ZoneLadderSetGloryMemoryResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneLadderSetGloryMemoryResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleLadderReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneLadderSetGloryMemoryResp.Descriptor;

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
		public ZoneLadderSetGloryMemoryResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneLadderSetGloryMemoryResp(ZoneLadderSetGloryMemoryResp other)
		{
			int num = 1;
			ZoneLadderSetGloryMemoryResp zoneLadderSetGloryMemoryResp3 = default;
			ZoneLadderSetGloryMemoryResp zoneLadderSetGloryMemoryResp = default;
			object obj = default;
			while (true)
			{
				ZoneLadderSetGloryMemoryResp zoneLadderSetGloryMemoryResp2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneLadderSetGloryMemoryResp2 = zoneLadderSetGloryMemoryResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneLadderSetGloryMemoryResp2 = zoneLadderSetGloryMemoryResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneLadderSetGloryMemoryResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneLadderSetGloryMemoryResp = zoneLadderSetGloryMemoryResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneLadderSetGloryMemoryResp3 = this;
					num = 0;
				}
				else
				{
					zoneLadderSetGloryMemoryResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneLadderSetGloryMemoryResp Clone()
		{
			return new ZoneLadderSetGloryMemoryResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneLadderSetGloryMemoryResp)(this)).Equals((ZoneLadderSetGloryMemoryResp)(other as ZoneLadderSetGloryMemoryResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneLadderSetGloryMemoryResp other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = (object.Equals(((ZoneLadderSetGloryMemoryResp)(this)).RetInfo, ((ZoneLadderSetGloryMemoryResp)(other)).RetInfo) ? 4 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_003d;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((ZoneLadderSetGloryMemoryResp)(this)).RetInfo.GetHashCode();
						goto IL_003d;
					}
					IL_003d:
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
						goto __obf_state_952_default;
			__obf_state_952_default:
				if (retInfo_ != null)
				{
					goto __obf_state_952_0;
				}
				goto IL_0043;
			__obf_state_952_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_952_1:
				if (_unknownFields != null)
				{
					goto __obf_state_952_2;
				}
				return;
			__obf_state_952_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLadderSetGloryMemoryResp)(this)).RetInfo));
					goto IL_0043;
				}
			IL_0043:
				goto __obf_state_952_1;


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
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLadderSetGloryMemoryResp)(this)).RetInfo))))));
					goto IL_005e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_005e;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_005e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneLadderSetGloryMemoryResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_953_default;
			__obf_state_953_3:
				if (retInfo_ == null)
				{
					goto __obf_state_953_1;
				}
				goto IL_002c;
			__obf_state_953_1:
				((ZoneLadderSetGloryMemoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_002c;
			__obf_state_953_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_953_3;
				}
				goto IL_0034;
			__obf_state_953_0:
				((RetInfo)(((ZoneLadderSetGloryMemoryResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneLadderSetGloryMemoryResp)(other)).RetInfo));
				goto IL_0034;
			__obf_state_953_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_953_0;
			IL_0034:
				goto __obf_state_953_4;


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
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLadderSetGloryMemoryResp)(this)).RetInfo));
						break;
					case 3:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_002b;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((ZoneLadderSetGloryMemoryResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_002b;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 0);
						continue;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 2;
								continue;
							}
							return;
						}
						IL_002b:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
