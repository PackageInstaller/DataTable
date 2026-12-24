namespace Cfg.Moviesecretkey
{
	public sealed class CPathWithKey : IMessage<CPathWithKey>, IMessage, IEquatable<CPathWithKey>, IDeepCloneable<CPathWithKey>, IBufferMessage
	{
		private static readonly MessageParser<CPathWithKey> _parser = new MessageParser<CPathWithKey>(() => new CPathWithKey());

		private UnknownFieldSet _unknownFields;

		public const int MOVIEPATHFieldNumber = 1;

		private string mOVIEPATH_ = "";

		public const int SECRETKEYFieldNumber = 2;

		private string sECRETKEY_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CPathWithKey> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMoviesecretkeyReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CPathWithKey.Descriptor;

		[DebuggerNonUserCode]
		public string MOVIEPATH
		{
			get
			{
				return mOVIEPATH_;
			}
			set
			{
				mOVIEPATH_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string SECRETKEY
		{
			get
			{
				return sECRETKEY_;
			}
			set
			{
				sECRETKEY_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CPathWithKey()
		{
		}

		[DebuggerNonUserCode]
		public CPathWithKey(CPathWithKey other)
			: this()
		{
			mOVIEPATH_ = other.mOVIEPATH_;
			sECRETKEY_ = other.sECRETKEY_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPathWithKey Clone()
		{
			return new CPathWithKey(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CPathWithKey)(this)).Equals((CPathWithKey)(other as CPathWithKey));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPathWithKey other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!(((CPathWithKey)(this)).MOVIEPATH != ((CPathWithKey)(other)).MOVIEPATH)) ? 2 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 1 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((CPathWithKey)(this)).SECRETKEY != ((CPathWithKey)(other)).SECRETKEY) ? 6 : 4);
					break;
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					num2 ^= ((CPathWithKey)(this)).MOVIEPATH.GetHashCode();
					goto IL_0078;
				case 2:
					num2 ^= ((CPathWithKey)(this)).SECRETKEY.GetHashCode();
					goto IL_0080;
				case 1:
					if (((CPathWithKey)(this)).SECRETKEY.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0080;
				default:
					{
						num2 = 1;
						if (((CPathWithKey)(this)).MOVIEPATH.Length != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0078;
					}
					IL_0080:
					num = 0;
					continue;
					IL_0078:
					num = 1;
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
						goto __obf_state_700_default;
			__obf_state_700_0:
				if (((CPathWithKey)(this)).SECRETKEY.Length != 0)
				{
					goto __obf_state_700_5;
				}
				goto IL_003d;
			__obf_state_700_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CPathWithKey)(this)).MOVIEPATH));
				goto IL_00c2;
			__obf_state_700_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CPathWithKey)(this)).SECRETKEY));
				goto IL_003d;
			__obf_state_700_default:
				if (((CPathWithKey)(this)).MOVIEPATH.Length != 0)
				{
					goto __obf_state_700_2;
				}
				goto IL_00c2;
			__obf_state_700_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_700_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_700_1;
					}
					return;
				}
			IL_003d:
				goto __obf_state_700_3;
			IL_00c2:
				goto __obf_state_700_0;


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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CPathWithKey)(this)).MOVIEPATH.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00cb;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CPathWithKey)(this)).SECRETKEY))));
					goto IL_0094;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CPathWithKey)(this)).MOVIEPATH));
					goto IL_00cb;
				case 0:
					{
						if (((CPathWithKey)(this)).SECRETKEY.Length != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0094;
					}
					IL_0094:
					num = 1;
					continue;
					IL_00cb:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPathWithKey other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_701_default;
			__obf_state_701_3:
				if (((CPathWithKey)(other)).SECRETKEY.Length != 0)
				{
					goto __obf_state_701_0;
				}
				goto IL_0080;
			__obf_state_701_1:
				((CPathWithKey)(this)).MOVIEPATH = (string)(((CPathWithKey)(other)).MOVIEPATH);
				goto IL_00a0;
			__obf_state_701_default:
				if (((CPathWithKey)(other)).MOVIEPATH.Length != 0)
				{
					goto __obf_state_701_1;
				}
				goto IL_00a0;
			__obf_state_701_0:
				((CPathWithKey)(this)).SECRETKEY = (string)(((CPathWithKey)(other)).SECRETKEY);
				goto IL_0080;
			__obf_state_701_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_701_2;
			IL_00a0:
				goto __obf_state_701_3;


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
					case 4:
						((CPathWithKey)(this)).MOVIEPATH = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						((CPathWithKey)(this)).SECRETKEY = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 0:
						num = ((num2 == (uint)18) ? 1 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
