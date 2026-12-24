namespace Vcm.Protocol
{
	public sealed class ZoneFightPveBacktrackResp : IMessage<ZoneFightPveBacktrackResp>, IMessage, IEquatable<ZoneFightPveBacktrackResp>, IDeepCloneable<ZoneFightPveBacktrackResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPveBacktrackResp> _parser = new MessageParser<ZoneFightPveBacktrackResp>(() => new ZoneFightPveBacktrackResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int RemainTimesFieldNumber = 2;

		private int remainTimes_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveBacktrackResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveBacktrackResp.Descriptor;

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
		public int RemainTimes
		{
			get
			{
				return remainTimes_;
			}
			set
			{
				remainTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveBacktrackResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveBacktrackResp(ZoneFightPveBacktrackResp other)
		{
			int num = 1;
			ZoneFightPveBacktrackResp zoneFightPveBacktrackResp3 = default;
			ZoneFightPveBacktrackResp zoneFightPveBacktrackResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveBacktrackResp zoneFightPveBacktrackResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneFightPveBacktrackResp2 = zoneFightPveBacktrackResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					zoneFightPveBacktrackResp2 = zoneFightPveBacktrackResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneFightPveBacktrackResp.retInfo_ = (RetInfo)obj;
						remainTimes_ = other.remainTimes_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneFightPveBacktrackResp = zoneFightPveBacktrackResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneFightPveBacktrackResp3 = this;
					num = 3;
				}
				else
				{
					zoneFightPveBacktrackResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveBacktrackResp Clone()
		{
			return new ZoneFightPveBacktrackResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveBacktrackResp)(this)).Equals((ZoneFightPveBacktrackResp)(other as ZoneFightPveBacktrackResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveBacktrackResp other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((ZoneFightPveBacktrackResp)(this)).RetInfo, ((ZoneFightPveBacktrackResp)(other)).RetInfo)) ? 6 : 0);
					break;
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 0:
					num = ((((ZoneFightPveBacktrackResp)(this)).RemainTimes != ((ZoneFightPveBacktrackResp)(other)).RemainTimes) ? 1 : 7);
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
				case 4:
					num2 ^= ((ZoneFightPveBacktrackResp)(this)).RemainTimes.GetHashCode();
					goto IL_0046;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveBacktrackResp)(this)).RetInfo.GetHashCode()));
					goto IL_00d5;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00d5;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						if (((ZoneFightPveBacktrackResp)(this)).RemainTimes != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0046;
					}
					IL_00d5:
					num = 2;
					continue;
					IL_0046:
					num = 3;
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
						goto __obf_state_1055_default;
			__obf_state_1055_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveBacktrackResp)(this)).RetInfo));
				goto IL_0029;
			__obf_state_1055_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1055_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveBacktrackResp)(this)).RemainTimes));
				goto IL_00aa;
			__obf_state_1055_1:
				if (((ZoneFightPveBacktrackResp)(this)).RemainTimes != 0)
				{
					goto __obf_state_1055_3;
				}
				goto IL_00aa;
			__obf_state_1055_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1055_2;
				}
				goto IL_0029;
			__obf_state_1055_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1055_4;
					}
					return;
				}
			IL_0029:
				goto __obf_state_1055_1;
			IL_00aa:
				goto __obf_state_1055_0;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveBacktrackResp)(this)).RetInfo));
					goto IL_00fc;
				case 0:
					if (((ZoneFightPveBacktrackResp)(this)).RemainTimes != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00bb;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveBacktrackResp)(this)).RemainTimes))));
					goto IL_00bb;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00fc;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00bb:
					num = 5;
					continue;
					IL_00fc:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveBacktrackResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1056_default;
			__obf_state_1056_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1056_2;
				}
				goto IL_005b;
			__obf_state_1056_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1056_3;
				}
				goto IL_00c4;
			__obf_state_1056_1:
				if (((ZoneFightPveBacktrackResp)(other)).RemainTimes != 0)
				{
					goto __obf_state_1056_4;
				}
				goto IL_0041;
			__obf_state_1056_4:
				((ZoneFightPveBacktrackResp)(this)).RemainTimes = (((ZoneFightPveBacktrackResp)(other)).RemainTimes);
				goto IL_0041;
			__obf_state_1056_6:
				((RetInfo)(((ZoneFightPveBacktrackResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPveBacktrackResp)(other)).RetInfo));
				goto IL_00c4;
			__obf_state_1056_2:
				((ZoneFightPveBacktrackResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_005b;
			__obf_state_1056_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_1056_0;
			IL_005b:
				goto __obf_state_1056_6;
			IL_00c4:
				goto __obf_state_1056_1;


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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 6 : 7);
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveBacktrackResp)(this)).RetInfo));
						break;
					case 3:
						((ZoneFightPveBacktrackResp)(this)).RemainTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ZoneFightPveBacktrackResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00b8;
					case 6:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_00b8;
					case 7:
						num = ((num2 != (uint)16) ? 5 : 3);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_00b8:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
