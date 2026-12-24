namespace Vcm.Protocol
{
	public sealed class ZoneMyidolWearMedalResp : IMessage<ZoneMyidolWearMedalResp>, IMessage, IEquatable<ZoneMyidolWearMedalResp>, IDeepCloneable<ZoneMyidolWearMedalResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneMyidolWearMedalResp> _parser = new MessageParser<ZoneMyidolWearMedalResp>(() => new ZoneMyidolWearMedalResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneMyidolWearMedalResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleMyidolReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneMyidolWearMedalResp.Descriptor;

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
		public ZoneMyidolWearMedalResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneMyidolWearMedalResp(ZoneMyidolWearMedalResp other)
		{
			int num = 1;
			ZoneMyidolWearMedalResp zoneMyidolWearMedalResp3 = default;
			ZoneMyidolWearMedalResp zoneMyidolWearMedalResp = default;
			object obj = default;
			while (true)
			{
				ZoneMyidolWearMedalResp zoneMyidolWearMedalResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneMyidolWearMedalResp2 = zoneMyidolWearMedalResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneMyidolWearMedalResp2 = zoneMyidolWearMedalResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneMyidolWearMedalResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneMyidolWearMedalResp = zoneMyidolWearMedalResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneMyidolWearMedalResp3 = this;
					num = 2;
				}
				else
				{
					zoneMyidolWearMedalResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneMyidolWearMedalResp Clone()
		{
			return new ZoneMyidolWearMedalResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneMyidolWearMedalResp)(this)).Equals((ZoneMyidolWearMedalResp)(other as ZoneMyidolWearMedalResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneMyidolWearMedalResp other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!object.Equals(((ZoneMyidolWearMedalResp)(this)).RetInfo, ((ZoneMyidolWearMedalResp)(other)).RetInfo)) ? 5 : 0);
					break;
				case 3:
					num = ((other != this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_005d;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((ZoneMyidolWearMedalResp)(this)).RetInfo.GetHashCode();
						goto IL_005d;
					}
					IL_005d:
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
						goto __obf_state_1013_default;
			__obf_state_1013_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1013_2;
				}
				return;
			__obf_state_1013_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1013_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1013_0;
				}
				goto IL_0028;
			__obf_state_1013_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneMyidolWearMedalResp)(this)).RetInfo));
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_1013_1;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneMyidolWearMedalResp)(this)).RetInfo));
					goto IL_0040;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0040;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0040:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneMyidolWearMedalResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1014_default;
			__obf_state_1014_2:
				((ZoneMyidolWearMedalResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0046;
			__obf_state_1014_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1014_3;
				}
				goto IL_004e;
			__obf_state_1014_0:
				((RetInfo)(((ZoneMyidolWearMedalResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneMyidolWearMedalResp)(other)).RetInfo));
				goto IL_004e;
			__obf_state_1014_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1014_2;
				}
				goto IL_0046;
			__obf_state_1014_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0046:
				goto __obf_state_1014_0;
			IL_004e:
				goto __obf_state_1014_4;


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
					case 3:
						if (retInfo_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_003d;
					case 2:
						((ZoneMyidolWearMedalResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_003d;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 3);
						continue;
					case 5:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneMyidolWearMedalResp)(this)).RetInfo));
							break;
						}
						IL_003d:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
