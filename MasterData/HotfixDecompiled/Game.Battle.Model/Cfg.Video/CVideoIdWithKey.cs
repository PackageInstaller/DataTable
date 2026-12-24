namespace Cfg.Video
{
	public sealed class CVideoIdWithKey : IMessage<CVideoIdWithKey>, IMessage, IEquatable<CVideoIdWithKey>, IDeepCloneable<CVideoIdWithKey>, IBufferMessage
	{
		private static readonly MessageParser<CVideoIdWithKey> _parser = new MessageParser<CVideoIdWithKey>(() => new CVideoIdWithKey());

		private UnknownFieldSet _unknownFields;

		public const int VIDEOIDFieldNumber = 1;

		private int vIDEOID_;

		public const int SECRETKEYFieldNumber = 2;

		private string sECRETKEY_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CVideoIdWithKey> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVideoReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CVideoIdWithKey.Descriptor;

		[DebuggerNonUserCode]
		public int VIDEOID
		{
			get
			{
				return vIDEOID_;
			}
			set
			{
				vIDEOID_ = value;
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
		public CVideoIdWithKey()
		{
		}

		[DebuggerNonUserCode]
		public CVideoIdWithKey(CVideoIdWithKey other)
			: this()
		{
			vIDEOID_ = other.vIDEOID_;
			sECRETKEY_ = other.sECRETKEY_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CVideoIdWithKey Clone()
		{
			return new CVideoIdWithKey(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CVideoIdWithKey)(this)).Equals((CVideoIdWithKey)(other as CVideoIdWithKey));
		}

		[DebuggerNonUserCode]
		public bool Equals(CVideoIdWithKey other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 4);
					break;
				case 5:
					num = ((((CVideoIdWithKey)(this)).VIDEOID == ((CVideoIdWithKey)(other)).VIDEOID) ? 1 : 6);
					break;
				case 1:
					num = ((!(((CVideoIdWithKey)(this)).SECRETKEY != ((CVideoIdWithKey)(other)).SECRETKEY)) ? 3 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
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
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((CVideoIdWithKey)(this)).VIDEOID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e8;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CVideoIdWithKey)(this)).SECRETKEY.GetHashCode()));
					goto IL_008f;
				case 0:
					if (((CVideoIdWithKey)(this)).SECRETKEY.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_008f;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						num2 = ExprUtility.Xor((num2), (((CVideoIdWithKey)(this)).VIDEOID.GetHashCode()));
						goto IL_00e8;
					}
					IL_00e8:
					num = 0;
					continue;
					IL_008f:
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
			int num = 4;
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
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CVideoIdWithKey)(this)).VIDEOID));
					goto IL_0086;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CVideoIdWithKey)(this)).SECRETKEY));
					break;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((CVideoIdWithKey)(this)).VIDEOID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0086;
				case 5:
					{
						if (((CVideoIdWithKey)(this)).SECRETKEY.Length != 0)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0086:
					num = 5;
					continue;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CVideoIdWithKey)(this)).VIDEOID))));
					goto IL_0117;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((CVideoIdWithKey)(this)).SECRETKEY))));
					goto IL_012d;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((CVideoIdWithKey)(this)).SECRETKEY.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012d;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((CVideoIdWithKey)(this)).VIDEOID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0117;
					}
					IL_0117:
					num = 5;
					continue;
					IL_012d:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CVideoIdWithKey other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_37_default;
			__obf_state_37_0:
				if (((CVideoIdWithKey)(other)).SECRETKEY.Length != 0)
				{
					goto __obf_state_37_2;
				}
				goto IL_0027;
			__obf_state_37_default:
				if (((CVideoIdWithKey)(other)).VIDEOID != 0)
				{
					goto __obf_state_37_1;
				}
				goto IL_0052;
			__obf_state_37_2:
				((CVideoIdWithKey)(this)).SECRETKEY = (string)(((CVideoIdWithKey)(other)).SECRETKEY);
				goto IL_0027;
			__obf_state_37_1:
				((CVideoIdWithKey)(this)).VIDEOID = (((CVideoIdWithKey)(other)).VIDEOID);
				goto IL_0052;
			__obf_state_37_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0027:
				goto __obf_state_37_4;
			IL_0052:
				goto __obf_state_37_0;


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
						num = ((num2 != (uint)18) ? 1 : 2);
						continue;
					case 5:
						((CVideoIdWithKey)(this)).VIDEOID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((CVideoIdWithKey)(this)).SECRETKEY = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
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
