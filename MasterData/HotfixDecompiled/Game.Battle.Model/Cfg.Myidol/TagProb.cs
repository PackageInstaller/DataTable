namespace Cfg.Myidol
{
	public sealed class TagProb : IMessage<TagProb>, IMessage, IEquatable<TagProb>, IDeepCloneable<TagProb>, IBufferMessage
	{
		private static readonly MessageParser<TagProb> _parser = new MessageParser<TagProb>(() => new TagProb());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ProbFieldNumber = 2;

		private int prob_;

		[DebuggerNonUserCode]
		public static MessageParser<TagProb> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Myidol.TagProb.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Prob
		{
			get
			{
				return prob_;
			}
			set
			{
				prob_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TagProb()
		{
		}

		[DebuggerNonUserCode]
		public TagProb(TagProb other)
			: this()
		{
			iD_ = other.iD_;
			prob_ = other.prob_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TagProb Clone()
		{
			return new TagProb(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Myidol.TagProb)(this)).Equals((Cfg.Myidol.TagProb)(other as TagProb));
		}

		[DebuggerNonUserCode]
		public bool Equals(TagProb other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 3 : 1);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((Cfg.Myidol.TagProb)(this)).Prob != ((Cfg.Myidol.TagProb)(other)).Prob) ? 7 : 4);
					break;
				case 1:
					num = ((((Cfg.Myidol.TagProb)(this)).ID == ((Cfg.Myidol.TagProb)(other)).ID) ? 5 : 6);
					break;
				case 3:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 4:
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
				case 1:
					num2 ^= ((Cfg.Myidol.TagProb)(this)).ID.GetHashCode();
					goto IL_00d4;
				default:
					num2 = 1;
					if (((Cfg.Myidol.TagProb)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d4;
				case 3:
					num2 ^= ((Cfg.Myidol.TagProb)(this)).Prob.GetHashCode();
					goto IL_0064;
				case 0:
					if (((Cfg.Myidol.TagProb)(this)).Prob != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0064;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00d4:
					num = 0;
					continue;
					IL_0064:
					num = 5;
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
						goto __obf_state_686_default;
			__obf_state_686_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.TagProb)(this)).ID));
				goto IL_0076;
			__obf_state_686_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.TagProb)(this)).Prob));
				goto IL_00b2;
			__obf_state_686_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_686_default:
				if (((Cfg.Myidol.TagProb)(this)).ID != 0)
				{
					goto __obf_state_686_1;
				}
				goto IL_0076;
			__obf_state_686_0:
				if (_unknownFields != null)
				{
					goto __obf_state_686_4;
				}
				return;
			__obf_state_686_2:
				{
					if (((Cfg.Myidol.TagProb)(this)).Prob != 0)
					{
						goto __obf_state_686_3;
					}
					goto IL_00b2;
				}
			IL_00b2:
				goto __obf_state_686_0;
			IL_0076:
				goto __obf_state_686_2;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.TagProb)(this)).Prob));
					goto IL_0029;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Myidol.TagProb)(this)).Prob != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0029;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.TagProb)(this)).ID))));
					goto IL_0057;
				default:
					num2 = 0;
					if (((Cfg.Myidol.TagProb)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0057;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0029:
					num = 5;
					continue;
					IL_0057:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TagProb other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_687_default;
			__obf_state_687_default:
				if (((Cfg.Myidol.TagProb)(other)).ID != 0)
				{
					goto __obf_state_687_1;
				}
				goto IL_003f;
			__obf_state_687_1:
				((Cfg.Myidol.TagProb)(this)).ID = (((Cfg.Myidol.TagProb)(other)).ID);
				goto IL_003f;
			__obf_state_687_2:
				((Cfg.Myidol.TagProb)(this)).Prob = (((Cfg.Myidol.TagProb)(other)).Prob);
				goto IL_0037;
			__obf_state_687_0:
				if (((Cfg.Myidol.TagProb)(other)).Prob != 0)
				{
					goto __obf_state_687_2;
				}
				goto IL_0037;
			__obf_state_687_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003f:
				goto __obf_state_687_0;
			IL_0037:
				goto __obf_state_687_4;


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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					case 5:
						((Cfg.Myidol.TagProb)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Myidol.TagProb)(this)).Prob = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
