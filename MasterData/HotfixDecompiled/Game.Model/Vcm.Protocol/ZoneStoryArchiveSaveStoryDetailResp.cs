namespace Vcm.Protocol
{
	public sealed class ZoneStoryArchiveSaveStoryDetailResp : IMessage<ZoneStoryArchiveSaveStoryDetailResp>, IMessage, IEquatable<ZoneStoryArchiveSaveStoryDetailResp>, IDeepCloneable<ZoneStoryArchiveSaveStoryDetailResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneStoryArchiveSaveStoryDetailResp> _parser = new MessageParser<ZoneStoryArchiveSaveStoryDetailResp>(() => new ZoneStoryArchiveSaveStoryDetailResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneStoryArchiveSaveStoryDetailResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneStoryArchiveSaveStoryDetailResp.Descriptor;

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
		public ZoneStoryArchiveSaveStoryDetailResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveSaveStoryDetailResp(ZoneStoryArchiveSaveStoryDetailResp other)
		{
			int num = 1;
			ZoneStoryArchiveSaveStoryDetailResp zoneStoryArchiveSaveStoryDetailResp3 = default;
			ZoneStoryArchiveSaveStoryDetailResp zoneStoryArchiveSaveStoryDetailResp = default;
			object obj = default;
			while (true)
			{
				ZoneStoryArchiveSaveStoryDetailResp zoneStoryArchiveSaveStoryDetailResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneStoryArchiveSaveStoryDetailResp2 = zoneStoryArchiveSaveStoryDetailResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					zoneStoryArchiveSaveStoryDetailResp2 = zoneStoryArchiveSaveStoryDetailResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 3:
					{
						zoneStoryArchiveSaveStoryDetailResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneStoryArchiveSaveStoryDetailResp = zoneStoryArchiveSaveStoryDetailResp2;
					num = 3;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneStoryArchiveSaveStoryDetailResp3 = this;
					num = 2;
				}
				else
				{
					zoneStoryArchiveSaveStoryDetailResp3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneStoryArchiveSaveStoryDetailResp Clone()
		{
			return new ZoneStoryArchiveSaveStoryDetailResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneStoryArchiveSaveStoryDetailResp)(this)).Equals((ZoneStoryArchiveSaveStoryDetailResp)(other as ZoneStoryArchiveSaveStoryDetailResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneStoryArchiveSaveStoryDetailResp other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 5 : 1);
					break;
				case 1:
					num = (object.Equals(((ZoneStoryArchiveSaveStoryDetailResp)(this)).RetInfo, ((ZoneStoryArchiveSaveStoryDetailResp)(other)).RetInfo) ? 4 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				case 0:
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
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((ZoneStoryArchiveSaveStoryDetailResp)(this)).RetInfo.GetHashCode();
					goto IL_001e;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_001e:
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
						goto __obf_state_1130_default;
			__obf_state_1130_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneStoryArchiveSaveStoryDetailResp)(this)).RetInfo));
				goto IL_001e;
			__obf_state_1130_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1130_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1130_0;
				}
				goto IL_001e;
			__obf_state_1130_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1130_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_1130_3;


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
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneStoryArchiveSaveStoryDetailResp)(this)).RetInfo))));
					goto IL_008d;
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
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 0;
							continue;
						}
						goto IL_008d;
					}
					IL_008d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneStoryArchiveSaveStoryDetailResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1131_default;
			__obf_state_1131_3:
				if (retInfo_ == null)
				{
					goto __obf_state_1131_4;
				}
				goto IL_002e;
			__obf_state_1131_0:
				((RetInfo)(((ZoneStoryArchiveSaveStoryDetailResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneStoryArchiveSaveStoryDetailResp)(other)).RetInfo));
				goto IL_003e;
			__obf_state_1131_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1131_3;
				}
				goto IL_003e;
			__obf_state_1131_4:
				((ZoneStoryArchiveSaveStoryDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_002e;
			__obf_state_1131_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002e:
				goto __obf_state_1131_0;
			IL_003e:
				goto __obf_state_1131_1;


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
					case 5:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_0032;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneStoryArchiveSaveStoryDetailResp)(this)).RetInfo));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						((ZoneStoryArchiveSaveStoryDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0032;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 2);
						continue;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0032:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
