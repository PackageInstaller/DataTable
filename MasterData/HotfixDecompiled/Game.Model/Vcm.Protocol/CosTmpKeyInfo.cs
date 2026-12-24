namespace Vcm.Protocol
{
	public sealed class CosTmpKeyInfo : IMessage<CosTmpKeyInfo>, IMessage, IEquatable<CosTmpKeyInfo>, IDeepCloneable<CosTmpKeyInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CosTmpKeyInfo> _parser = new MessageParser<CosTmpKeyInfo>(() => new CosTmpKeyInfo());

		private UnknownFieldSet _unknownFields;

		public const int TokenFieldNumber = 1;

		private string token_ = "";

		public const int TmpSecretIdFieldNumber = 2;

		private string tmpSecretId_ = "";

		public const int TmpSecretKeyFieldNumber = 3;

		private string tmpSecretKey_ = "";

		public const int ExpiredTimeFieldNumber = 4;

		private ulong expiredTime_;

		public const int NameFieldNumber = 11;

		private string name_ = "";

		public const int RegionFieldNumber = 12;

		private string region_ = "";

		public const int ActionFieldNumber = 13;

		private static readonly FieldCodec<string> _repeated_action_codec = FieldCodec.ForString(((uint)106));

		private readonly RepeatedField<string> action_ = new RepeatedField<string>();

		public const int PathFieldNumber = 14;

		private string path_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CosTmpKeyInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((636718449), (1286212231))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CosTmpKeyInfo.Descriptor;

		[DebuggerNonUserCode]
		public string Token
		{
			get
			{
				return token_;
			}
			set
			{
				token_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TmpSecretId
		{
			get
			{
				return tmpSecretId_;
			}
			set
			{
				tmpSecretId_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string TmpSecretKey
		{
			get
			{
				return tmpSecretKey_;
			}
			set
			{
				tmpSecretKey_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ulong ExpiredTime
		{
			get
			{
				return expiredTime_;
			}
			set
			{
				expiredTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Region
		{
			get
			{
				return region_;
			}
			set
			{
				region_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<string> Action => action_;

		[DebuggerNonUserCode]
		public string Path
		{
			get
			{
				return path_;
			}
			set
			{
				path_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CosTmpKeyInfo()
		{
		}

		[DebuggerNonUserCode]
		public CosTmpKeyInfo(CosTmpKeyInfo other)
			: this()
		{
			token_ = other.token_;
			tmpSecretId_ = other.tmpSecretId_;
			tmpSecretKey_ = other.tmpSecretKey_;
			expiredTime_ = other.expiredTime_;
			name_ = other.name_;
			region_ = other.region_;
			action_ = ((RepeatedField<string>)(other.action_)).Clone();
			path_ = other.path_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CosTmpKeyInfo Clone()
		{
			return new CosTmpKeyInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CosTmpKeyInfo)(this)).Equals((CosTmpKeyInfo)(other as CosTmpKeyInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CosTmpKeyInfo other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!(((CosTmpKeyInfo)(this)).TmpSecretKey != ((CosTmpKeyInfo)(other)).TmpSecretKey)) ? 13 : 7);
					break;
				case 11:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 13:
					num = ((((CosTmpKeyInfo)(this)).ExpiredTime != ((CosTmpKeyInfo)(other)).ExpiredTime) ? 17 : 10);
					break;
				case 16:
					return (byte)(0) != 0;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 14:
					num = (((RepeatedField<string>)(action_)).Equals((RepeatedField<string>)(other.action_)) ? 1 : 12);
					break;
				case 1:
					num = ((!(((CosTmpKeyInfo)(this)).Path != ((CosTmpKeyInfo)(other)).Path)) ? 9 : 16);
					break;
				case 6:
					num = ((((CosTmpKeyInfo)(this)).Token != ((CosTmpKeyInfo)(other)).Token) ? 18 : 19);
					break;
				case 0:
					num = ((other == this) ? 2 : 6);
					break;
				case 17:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((!(((CosTmpKeyInfo)(this)).TmpSecretId != ((CosTmpKeyInfo)(other)).TmpSecretId)) ? 4 : 11);
					break;
				case 5:
					num = ((!(((CosTmpKeyInfo)(this)).Region != ((CosTmpKeyInfo)(other)).Region)) ? 14 : 15);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((CosTmpKeyInfo)(this)).Name != ((CosTmpKeyInfo)(other)).Name) ? 8 : 5);
					break;
				case 9:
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
				case 15:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 8:
					num2 ^= ((CosTmpKeyInfo)(this)).Token.GetHashCode();
					goto IL_0200;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((CosTmpKeyInfo)(this)).Token.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0200;
				case 14:
					num2 ^= action_.GetHashCode();
					if (((CosTmpKeyInfo)(this)).Path.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004e;
				case 6:
					if (((CosTmpKeyInfo)(this)).Name.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01ea;
				case 0:
					num2 ^= ((CosTmpKeyInfo)(this)).Path.GetHashCode();
					goto IL_004e;
				case 2:
					if (((CosTmpKeyInfo)(this)).TmpSecretKey.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0140;
				case 13:
					num2 ^= ((CosTmpKeyInfo)(this)).ExpiredTime.GetHashCode();
					goto IL_012a;
				case 9:
					if (((CosTmpKeyInfo)(this)).Region.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ef;
				case 10:
					if (((CosTmpKeyInfo)(this)).ExpiredTime != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_012a;
				case 11:
					num2 = ExprUtility.Xor((num2), (((CosTmpKeyInfo)(this)).TmpSecretId.GetHashCode()));
					goto IL_01f5;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CosTmpKeyInfo)(this)).Region.GetHashCode()));
					goto IL_00ef;
				case 7:
					if (((CosTmpKeyInfo)(this)).TmpSecretId.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01f5;
				case 3:
					num2 ^= ((CosTmpKeyInfo)(this)).Name.GetHashCode();
					goto IL_01ea;
				case 12:
					{
						num2 ^= ((CosTmpKeyInfo)(this)).TmpSecretKey.GetHashCode();
						goto IL_0140;
					}
					IL_004e:
					num = 15;
					continue;
					IL_01f5:
					num = 2;
					continue;
					IL_00ef:
					num = 14;
					continue;
					IL_012a:
					num = 6;
					continue;
					IL_0140:
					num = 10;
					continue;
					IL_01ea:
					num = 9;
					continue;
					IL_0200:
					num = 7;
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
						goto __obf_state_287_default;
			__obf_state_287_0:
				if (((CosTmpKeyInfo)(this)).TmpSecretKey.Length != 0)
				{
					goto __obf_state_287_3;
				}
				goto IL_0141;
			__obf_state_287_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CosTmpKeyInfo)(this)).TmpSecretKey));
				goto IL_0141;
			__obf_state_287_1:
				if (((CosTmpKeyInfo)(this)).Region.Length != 0)
				{
					goto __obf_state_287_11;
				}
				goto IL_02c5;
			__obf_state_287_15:
				if (_unknownFields != null)
				{
					goto __obf_state_287_5;
				}
				return;
			__obf_state_287_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((CosTmpKeyInfo)(this)).ExpiredTime));
				goto IL_0136;
			__obf_state_287_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CosTmpKeyInfo)(this)).Region));
				goto IL_02c5;
			__obf_state_287_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CosTmpKeyInfo)(this)).Token));
				goto IL_028d;
			__obf_state_287_8:
				if (((CosTmpKeyInfo)(this)).ExpiredTime != 0L)
				{
					goto __obf_state_287_13;
				}
				goto IL_0136;
			__obf_state_287_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CosTmpKeyInfo)(this)).Name));
				goto IL_012b;
			__obf_state_287_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CosTmpKeyInfo)(this)).TmpSecretId));
				goto IL_0282;
			__obf_state_287_6:
				if (((CosTmpKeyInfo)(this)).Name.Length != 0)
				{
					goto __obf_state_287_7;
				}
				goto IL_012b;
			__obf_state_287_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_287_default:
				if (((CosTmpKeyInfo)(this)).Token.Length != 0)
				{
					goto __obf_state_287_14;
				}
				goto IL_028d;
			__obf_state_287_9:
				if (((CosTmpKeyInfo)(this)).TmpSecretId.Length != 0)
				{
					goto __obf_state_287_4;
				}
				goto IL_0282;
			__obf_state_287_10:
				((RepeatedField<string>)(action_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_action_codec));
				if (((CosTmpKeyInfo)(this)).Path.Length != 0)
				{
					goto __obf_state_287_2;
				}
				goto IL_02fe;
			__obf_state_287_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CosTmpKeyInfo)(this)).Path));
					goto IL_02fe;
				}
			IL_02fe:
				goto __obf_state_287_15;
			IL_0141:
				goto __obf_state_287_8;
			IL_02c5:
				goto __obf_state_287_10;
			IL_0282:
				goto __obf_state_287_0;
			IL_012b:
				goto __obf_state_287_1;
			IL_028d:
				goto __obf_state_287_9;
			IL_0136:
				goto __obf_state_287_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CosTmpKeyInfo)(this)).Path));
					goto IL_00fb;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeUInt64Size((((CosTmpKeyInfo)(this)).ExpiredTime))));
					goto IL_0111;
				case 14:
					if (((CosTmpKeyInfo)(this)).Name.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_011c;
				case 15:
					if (((CosTmpKeyInfo)(this)).Region.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0158;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CosTmpKeyInfo)(this)).Token));
					goto IL_00d9;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CosTmpKeyInfo)(this)).TmpSecretId));
					goto IL_02f3;
				case 8:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 9:
					if (((CosTmpKeyInfo)(this)).TmpSecretKey.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0234;
				case 4:
					if (((CosTmpKeyInfo)(this)).TmpSecretId.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02f3;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CosTmpKeyInfo)(this)).TmpSecretKey));
					goto IL_0234;
				default:
					num2 = 0;
					if (((CosTmpKeyInfo)(this)).Token.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d9;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((CosTmpKeyInfo)(this)).Region))))));
					goto IL_0158;
				case 11:
					num2 += ((RepeatedField<string>)(action_)).CalculateSize((FieldCodec<string>)(_repeated_action_codec));
					if (((CosTmpKeyInfo)(this)).Path.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00fb;
				case 7:
					if (((CosTmpKeyInfo)(this)).ExpiredTime != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0111;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CosTmpKeyInfo)(this)).Name));
					goto IL_011c;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0158:
					num = 11;
					continue;
					IL_00fb:
					num = 8;
					continue;
					IL_011c:
					num = 15;
					continue;
					IL_0234:
					num = 7;
					continue;
					IL_0111:
					num = 14;
					continue;
					IL_02f3:
					num = 9;
					continue;
					IL_00d9:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CosTmpKeyInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_288_default;
			__obf_state_288_0:
				((CosTmpKeyInfo)(this)).ExpiredTime = (((CosTmpKeyInfo)(other)).ExpiredTime);
				goto IL_0095;
			__obf_state_288_8:
				((CosTmpKeyInfo)(this)).Region = (string)(((CosTmpKeyInfo)(other)).Region);
				goto IL_0160;
			__obf_state_288_14:
				if (((CosTmpKeyInfo)(other)).Region.Length != 0)
				{
					goto __obf_state_288_8;
				}
				goto IL_0160;
			__obf_state_288_5:
				((RepeatedField<string>)(action_)).Add((IEnumerable<string>)(other.action_));
				if (((CosTmpKeyInfo)(other)).Path.Length != 0)
				{
					goto __obf_state_288_1;
				}
				goto IL_0072;
			__obf_state_288_3:
				((CosTmpKeyInfo)(this)).Token = (string)(((CosTmpKeyInfo)(other)).Token);
				goto IL_0221;
			__obf_state_288_10:
				if (((CosTmpKeyInfo)(other)).TmpSecretId.Length != 0)
				{
					goto __obf_state_288_4;
				}
				goto IL_01ac;
			__obf_state_288_9:
				((CosTmpKeyInfo)(this)).TmpSecretKey = (string)(((CosTmpKeyInfo)(other)).TmpSecretKey);
				goto IL_0052;
			__obf_state_288_1:
				((CosTmpKeyInfo)(this)).Path = (string)(((CosTmpKeyInfo)(other)).Path);
				goto IL_0072;
			__obf_state_288_11:
				((CosTmpKeyInfo)(this)).Name = (string)(((CosTmpKeyInfo)(other)).Name);
				goto IL_00be;
			__obf_state_288_13:
				if (((CosTmpKeyInfo)(other)).Name.Length != 0)
				{
					goto __obf_state_288_11;
				}
				goto IL_00be;
			__obf_state_288_default:
				if (((CosTmpKeyInfo)(other)).Token.Length != 0)
				{
					goto __obf_state_288_3;
				}
				goto IL_0221;
			__obf_state_288_7:
				if (((CosTmpKeyInfo)(other)).ExpiredTime != 0L)
				{
					goto __obf_state_288_0;
				}
				goto IL_0095;
			__obf_state_288_12:
				if (((CosTmpKeyInfo)(other)).TmpSecretKey.Length != 0)
				{
					goto __obf_state_288_9;
				}
				goto IL_0052;
			__obf_state_288_4:
				((CosTmpKeyInfo)(this)).TmpSecretId = (string)(((CosTmpKeyInfo)(other)).TmpSecretId);
				goto IL_01ac;
			__obf_state_288_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0072:
				goto __obf_state_288_2;
			IL_0095:
				goto __obf_state_288_13;
			IL_00be:
				goto __obf_state_288_14;
			IL_0052:
				goto __obf_state_288_7;
			IL_0160:
				goto __obf_state_288_5;
			IL_01ac:
				goto __obf_state_288_12;
			IL_0221:
				goto __obf_state_288_10;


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
					case 17:
						if (num2 != (uint)(114))
						{
							goto IL_01f8;
						}
						num = 19;
						continue;
					case 13:
						num = ((num2 != (uint)106) ? 17 : 12);
						continue;
					case 12:
						((RepeatedField<string>)(action_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_action_codec));
						break;
					case 16:
						num = ((num2 == (uint)(10)) ? 18 : 11);
						continue;
					case 9:
						((CosTmpKeyInfo)(this)).TmpSecretId = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						num = ((num2 > (uint)98) ? 13 : 1);
						continue;
					case 8:
						if (num2 != (uint)98)
						{
							goto IL_01f8;
						}
						num = 7;
						continue;
					case 1:
						num = ((num2 != (uint)90) ? 8 : 5);
						continue;
					case 19:
						((CosTmpKeyInfo)(this)).Path = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						((CosTmpKeyInfo)(this)).ExpiredTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 11:
						if (num2 == (uint)18)
						{
							num = 9;
							continue;
						}
						goto IL_01f8;
					case 15:
						if (num2 == (uint)32)
						{
							num = 3;
							continue;
						}
						goto IL_01f8;
					case 20:
						num = ((num2 > (uint)18) ? 6 : 16);
						continue;
					case 7:
						((CosTmpKeyInfo)(this)).Region = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 18:
						((CosTmpKeyInfo)(this)).Token = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 5:
						((CosTmpKeyInfo)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 != (uint)(26)) ? 15 : 14);
						continue;
					case 14:
						((CosTmpKeyInfo)(this)).TmpSecretKey = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						{
							num = ((num2 <= (uint)32) ? 20 : 0);
							continue;
						}
						IL_01f8:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
