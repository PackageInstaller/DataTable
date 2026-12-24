namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCellBoxCalTaskResp : IMessage<ZoneCultivateCellBoxCalTaskResp>, IMessage, IEquatable<ZoneCultivateCellBoxCalTaskResp>, IDeepCloneable<ZoneCultivateCellBoxCalTaskResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCellBoxCalTaskResp> _parser = new MessageParser<ZoneCultivateCellBoxCalTaskResp>(() => new ZoneCultivateCellBoxCalTaskResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCellBoxCalTaskResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[93];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCellBoxCalTaskResp.Descriptor;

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
		public ZoneCultivateCellBoxCalTaskResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxCalTaskResp(ZoneCultivateCellBoxCalTaskResp other)
		{
			int num = 3;
			ZoneCultivateCellBoxCalTaskResp zoneCultivateCellBoxCalTaskResp3 = default;
			ZoneCultivateCellBoxCalTaskResp zoneCultivateCellBoxCalTaskResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateCellBoxCalTaskResp zoneCultivateCellBoxCalTaskResp2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneCultivateCellBoxCalTaskResp2 = zoneCultivateCellBoxCalTaskResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 1:
					zoneCultivateCellBoxCalTaskResp2 = zoneCultivateCellBoxCalTaskResp3;
					obj2 = null;
					goto IL_0060;
				case 0:
					{
						zoneCultivateCellBoxCalTaskResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateCellBoxCalTaskResp = zoneCultivateCellBoxCalTaskResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateCellBoxCalTaskResp3 = this;
					num = 1;
				}
				else
				{
					zoneCultivateCellBoxCalTaskResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCellBoxCalTaskResp Clone()
		{
			return new ZoneCultivateCellBoxCalTaskResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCellBoxCalTaskResp)(this)).Equals((ZoneCultivateCellBoxCalTaskResp)(other as ZoneCultivateCellBoxCalTaskResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCellBoxCalTaskResp other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other != this) ? 4 : 0);
					break;
				case 4:
					num = ((!object.Equals(((ZoneCultivateCellBoxCalTaskResp)(this)).RetInfo, ((ZoneCultivateCellBoxCalTaskResp)(other)).RetInfo)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0057;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= ((ZoneCultivateCellBoxCalTaskResp)(this)).RetInfo.GetHashCode();
						goto IL_0057;
					}
					IL_0057:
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
						goto __obf_state_746_default;
			__obf_state_746_default:
				if (retInfo_ != null)
				{
					goto __obf_state_746_1;
				}
				goto IL_0083;
			__obf_state_746_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateCellBoxCalTaskResp)(this)).RetInfo));
				goto IL_0083;
			__obf_state_746_2:
				if (_unknownFields != null)
				{
					goto __obf_state_746_3;
				}
				return;
			__obf_state_746_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0083:
				goto __obf_state_746_2;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0063;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateCellBoxCalTaskResp)(this)).RetInfo))));
						goto IL_0063;
					}
					IL_0063:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCellBoxCalTaskResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_747_default;
			__obf_state_747_1:
				if (retInfo_ == null)
				{
					goto __obf_state_747_3;
				}
				goto IL_0066;
			__obf_state_747_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_747_1;
				}
				goto IL_0090;
			__obf_state_747_3:
				((ZoneCultivateCellBoxCalTaskResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0066;
			__obf_state_747_4:
				((RetInfo)(((ZoneCultivateCellBoxCalTaskResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateCellBoxCalTaskResp)(other)).RetInfo));
				goto IL_0090;
			__obf_state_747_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0066:
				goto __obf_state_747_4;
			IL_0090:
				goto __obf_state_747_0;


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
					default:
						num = ((num2 != (uint)(10)) ? 5 : 4);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateCellBoxCalTaskResp)(this)).RetInfo));
						break;
					case 3:
						((ZoneCultivateCellBoxCalTaskResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0073;
					case 4:
						if (retInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0073;
					case 5:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0073:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
