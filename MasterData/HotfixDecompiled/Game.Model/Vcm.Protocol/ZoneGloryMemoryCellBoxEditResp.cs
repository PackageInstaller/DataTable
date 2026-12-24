namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryCellBoxEditResp : IMessage<ZoneGloryMemoryCellBoxEditResp>, IMessage, IEquatable<ZoneGloryMemoryCellBoxEditResp>, IDeepCloneable<ZoneGloryMemoryCellBoxEditResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryCellBoxEditResp> _parser = new MessageParser<ZoneGloryMemoryCellBoxEditResp>(() => new ZoneGloryMemoryCellBoxEditResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryCellBoxEditResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[26];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryCellBoxEditResp.Descriptor;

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
		public ZoneGloryMemoryCellBoxEditResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCellBoxEditResp(ZoneGloryMemoryCellBoxEditResp other)
		{
			int num = 3;
			ZoneGloryMemoryCellBoxEditResp zoneGloryMemoryCellBoxEditResp3 = default;
			ZoneGloryMemoryCellBoxEditResp zoneGloryMemoryCellBoxEditResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemoryCellBoxEditResp zoneGloryMemoryCellBoxEditResp2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneGloryMemoryCellBoxEditResp2 = zoneGloryMemoryCellBoxEditResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 2:
					zoneGloryMemoryCellBoxEditResp2 = zoneGloryMemoryCellBoxEditResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneGloryMemoryCellBoxEditResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemoryCellBoxEditResp = zoneGloryMemoryCellBoxEditResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneGloryMemoryCellBoxEditResp3 = this;
					num = 2;
				}
				else
				{
					zoneGloryMemoryCellBoxEditResp3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCellBoxEditResp Clone()
		{
			return new ZoneGloryMemoryCellBoxEditResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryCellBoxEditResp)(this)).Equals((ZoneGloryMemoryCellBoxEditResp)(other as ZoneGloryMemoryCellBoxEditResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryCellBoxEditResp other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!object.Equals(((ZoneGloryMemoryCellBoxEditResp)(this)).RetInfo, ((ZoneGloryMemoryCellBoxEditResp)(other)).RetInfo)) ? 0 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 1 : 4);
					break;
				case 4:
					return (byte)(1) != 0;
				case 2:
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
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0063;
				case 1:
					num2 ^= ((ZoneGloryMemoryCellBoxEditResp)(this)).RetInfo.GetHashCode();
					goto IL_0063;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0063:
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
			int num = 0;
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
					return;
				default:
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemoryCellBoxEditResp)(this)).RetInfo));
					break;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemoryCellBoxEditResp)(this)).RetInfo))));
					goto IL_0026;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0026:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryCellBoxEditResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_934_default;
			__obf_state_934_1:
				if (retInfo_ == null)
				{
					goto __obf_state_934_3;
				}
				goto IL_0082;
			__obf_state_934_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_934_1;
				}
				goto IL_0098;
			__obf_state_934_0:
				((RetInfo)(((ZoneGloryMemoryCellBoxEditResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemoryCellBoxEditResp)(other)).RetInfo));
				goto IL_0098;
			__obf_state_934_3:
				((ZoneGloryMemoryCellBoxEditResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0082;
			__obf_state_934_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0082:
				goto __obf_state_934_0;
			IL_0098:
				goto __obf_state_934_2;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 1);
						continue;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemoryCellBoxEditResp)(this)).RetInfo));
						break;
					case 0:
						if (retInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_00c6;
					case 5:
						{
							((ZoneGloryMemoryCellBoxEditResp)(this)).RetInfo = (RetInfo)(new RetInfo());
							goto IL_00c6;
						}
						IL_00c6:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
