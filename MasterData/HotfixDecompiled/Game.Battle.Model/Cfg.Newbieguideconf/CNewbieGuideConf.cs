namespace Cfg.Newbieguideconf
{
	public sealed class CNewbieGuideConf : IMessage<CNewbieGuideConf>, IMessage, IEquatable<CNewbieGuideConf>, IDeepCloneable<CNewbieGuideConf>, IBufferMessage
	{
		private static readonly MessageParser<CNewbieGuideConf> _parser = new MessageParser<CNewbieGuideConf>(() => new CNewbieGuideConf());

		private UnknownFieldSet _unknownFields;

		public const int GuideIdFieldNumber = 1;

		private int guideId_;

		public const int BitSetFieldNumber = 2;

		private int bitSet_;

		public const int DescFieldNumber = 3;

		private string desc_ = "";

		public const int PriorityFieldNumber = 4;

		private int priority_;

		public const int MutexGroupFieldNumber = 5;

		private int mutexGroup_;

		[DebuggerNonUserCode]
		public static MessageParser<CNewbieGuideConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.CNewbieGuideConf.Descriptor;

		[DebuggerNonUserCode]
		public int GuideId
		{
			get
			{
				return guideId_;
			}
			set
			{
				guideId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BitSet
		{
			get
			{
				return bitSet_;
			}
			set
			{
				bitSet_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MutexGroup
		{
			get
			{
				return mutexGroup_;
			}
			set
			{
				mutexGroup_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CNewbieGuideConf()
		{
		}

		[DebuggerNonUserCode]
		public CNewbieGuideConf(CNewbieGuideConf other)
			: this()
		{
			guideId_ = other.guideId_;
			bitSet_ = other.bitSet_;
			desc_ = other.desc_;
			priority_ = other.priority_;
			mutexGroup_ = other.mutexGroup_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CNewbieGuideConf Clone()
		{
			return new CNewbieGuideConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Equals((Cfg.Newbieguideconf.CNewbieGuideConf)(other as CNewbieGuideConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CNewbieGuideConf other)
		{
			int num = ((other != null) ? 10 : 0);
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((other != this) ? 6 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup != ((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).MutexGroup) ? 4 : 9);
					break;
				case 6:
					num = ((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId != ((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).GuideId) ? 2 : 12);
					break;
				case 12:
					num = ((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet == ((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).BitSet) ? 5 : 11);
					break;
				case 7:
					return (byte)(1) != 0;
				case 3:
					num = ((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority == ((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).Priority) ? 1 : 13);
					break;
				case 5:
					num = ((!(((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc != ((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).Desc)) ? 3 : 8);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01ac;
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup.GetHashCode();
					goto IL_0114;
				case 8:
					num2 ^= ((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority.GetHashCode();
					goto IL_006b;
				case 1:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority != 0)
					{
						num = 8;
						continue;
					}
					goto IL_006b;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId.GetHashCode()));
					goto IL_007b;
				case 0:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_007b;
				case 3:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0140;
				case 2:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0114;
				case 6:
					num2 ^= ((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc.GetHashCode();
					goto IL_01ac;
				case 5:
					{
						num2 ^= ((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet.GetHashCode();
						goto IL_0140;
					}
					IL_0114:
					num = 0;
					continue;
					IL_0140:
					num = 10;
					continue;
					IL_007b:
					num = 3;
					continue;
					IL_01ac:
					num = 1;
					continue;
					IL_006b:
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
			int num = 11;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					return;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority));
					break;
				case 2:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup != 0)
					{
						num = 0;
						continue;
					}
					goto IL_014e;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc));
					goto IL_01fc;
				case 3:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0198;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet));
					goto IL_0198;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId));
					goto IL_016e;
				case 10:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority != 0)
					{
						num = 5;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01fc;
				default:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_016e;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup));
					goto IL_014e;
				case 9:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_014e:
					num = 1;
					continue;
					IL_016e:
					num = 3;
					continue;
					IL_0198:
					num = 8;
					continue;
					IL_01fc:
					num = 10;
					continue;
				}
				num = 2;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId))));
					goto IL_018f;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc))));
					goto IL_00c9;
				case 9:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0041;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_018f;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet));
					goto IL_0041;
				case 0:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00be;
				case 1:
					if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup != 0)
					{
						num = 4;
						continue;
					}
					goto IL_022a;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup))));
					goto IL_022a;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority));
					goto IL_00be;
				case 11:
					{
						if (((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc.Length != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00c9;
					}
					IL_00c9:
					num = 0;
					continue;
					IL_022a:
					num = 8;
					continue;
					IL_00be:
					num = 1;
					continue;
					IL_018f:
					num = 9;
					continue;
					IL_0041:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CNewbieGuideConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_671_default;
			__obf_state_671_default:
				if (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).GuideId != 0)
				{
					goto __obf_state_671_4;
				}
				goto IL_004c;
			__obf_state_671_8:
				((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc = (string)(((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).Desc);
				goto IL_00ab;
			__obf_state_671_0:
				((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority = (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).Priority);
				goto IL_005c;
			__obf_state_671_9:
				if (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).Priority != 0)
				{
					goto __obf_state_671_0;
				}
				goto IL_005c;
			__obf_state_671_7:
				((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup = (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).MutexGroup);
				goto IL_016d;
			__obf_state_671_3:
				if (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).MutexGroup != 0)
				{
					goto __obf_state_671_7;
				}
				goto IL_016d;
			__obf_state_671_2:
				if (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).BitSet != 0)
				{
					goto __obf_state_671_5;
				}
				goto IL_00e3;
			__obf_state_671_10:
				if (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).Desc.Length != 0)
				{
					goto __obf_state_671_8;
				}
				goto IL_00ab;
			__obf_state_671_4:
				((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId = (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).GuideId);
				goto IL_004c;
			__obf_state_671_5:
				((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet = (((Cfg.Newbieguideconf.CNewbieGuideConf)(other)).BitSet);
				goto IL_00e3;
			__obf_state_671_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ab:
				goto __obf_state_671_9;
			IL_00e3:
				goto __obf_state_671_10;
			IL_016d:
				goto __obf_state_671_6;
			IL_004c:
				goto __obf_state_671_2;
			IL_005c:
				goto __obf_state_671_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 11:
						if (num2 != (uint)(40))
						{
							goto IL_015e;
						}
						num = 3;
						continue;
					case 0:
						num = ((num2 != (uint)8) ? 8 : 1);
						continue;
					case 1:
						((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).GuideId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						num = ((num2 == (uint)(26)) ? 10 : 4);
						continue;
					case 8:
						if (num2 != (uint)16)
						{
							goto IL_015e;
						}
						num = 12;
						continue;
					default:
						num = ((num2 > (uint)16) ? 9 : 0);
						continue;
					case 12:
						((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).BitSet = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).MutexGroup = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						num = ((num2 != (uint)32) ? 11 : 6);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 6:
						{
							((Cfg.Newbieguideconf.CNewbieGuideConf)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_015e:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
